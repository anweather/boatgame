// What the world's own switches do (B254), and the Debug page's time and storm actions with them (B249): the day moved on to the next of dawn, noon, dusk and night (the gong) or to an hour (the Debug page), the seed's next storm brought here in ten minutes, its signs first as any storm's (the shrine on the hill; WeatherAhead.StormIn), and the next calm brought here in a minute (the calm stone). The home waters have no storm of their own (homeShare 0): a storm called there opens them to the storms as anywhere else (HomeShare 1) until the calm stone closes them again. The host (or a lone player) does it and the hour and the weather go to every machine as they always do (NetWorld); a joiner's deed goes to the host (NetWorld.DeedRpc).
using System.Globalization;
using UnityEngine;

public static class WorldDeeds
{
    public const int HourRows = 500, StormRows = 600;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        MenuRows.Place(HourRows, true, add =>
        {
            if (!SkyInScene.Handed.Here) return;
            foreach (var (name, hour) in SwitchPlan.Hours)
            {
                float to = hour;
                add("Time: " + name, () => Do(Deed.TimeTo, to, default));
            }
        });
        MenuRows.Place(StormRows, true, add =>
        {
            var cam = Camera.main;
            if (cam == null || !SkyInScene.Handed.Here) return;
            var here = World.Of(new Vector2(cam.transform.position.x, cam.transform.position.z));
            add("A storm in 10 minutes", () => Do(Deed.Storm, 0f, here));
            add("Send the storm on", () => Do(Deed.Calm, 0f, here));
        });
    }

    static readonly ISky theSky = SkyInScene.Handed;

    public enum Deed { Gong, TimeTo, Storm, Calm }

    public static void Do(Deed deed, float hour, Vector2 place)
    {
        if (Shared.Crew)
        {
            Shared.Send.Deed((int)deed, hour, place);
            return;
        }
        Here(deed, hour, place);
    }

    public static bool Here(Deed deed, float hour, Vector2 place)
    {
        var sky = theSky.InScene;
        if (sky == null) return false;
        var inv = CultureInfo.InvariantCulture;
        switch (deed)
        {
            case Deed.Gong:
            {
                var (name, to) = SwitchPlan.Hours[SwitchPlan.Next(sky.hour)];
                float by = SwitchPlan.Forward(sky.hour, to);
                Shift(sky, by);
                Debug.Log(string.Format(inv, "DEED the gong: the day on {0:0.0} h to {1} ({2:0.0} h)", by, name, to));
                return true;
            }
            case Deed.TimeTo:
                Shift(sky, SwitchPlan.Nearest(sky.hour, hour));
                Debug.Log(string.Format(inv, "DEED the time to {0:0.0} h", hour));
                return true;
            case Deed.Storm:
            {
                bool comes = WeatherAhead.StormIn(sky.seed, place, SwitchPlan.StormSeconds);
                if (!comes && Pace.Settings[Storms.HomeShare] < SwitchPlan.HomeOpened)
                {
                    HomeShare(SwitchPlan.HomeOpened);
                    comes = WeatherAhead.StormIn(sky.seed, place, SwitchPlan.StormSeconds);
                }
                Debug.Log(string.Format(inv, "DEED a storm called at ({0:0}, {1:0}): {2}", place.x, place.y, comes ? "it comes in 10 minutes" : "none in the weather ahead"));
                return comes;
            }
            case Deed.Calm:
            {
                HomeShare(PaceSettings.Default[Storms.HomeShare]);
                bool comes = WeatherAhead.CalmIn(sky.seed, place, SwitchPlan.CalmSeconds);
                Debug.Log(string.Format(inv, "DEED the storm sent on from ({0:0}, {1:0}): {2}", place.x, place.y, comes ? "a calm in a minute" : "no calm in the weather ahead"));
                return comes;
            }
        }
        return false;
    }

    static void Shift(Sky sky, float by)
    {
        if (Shared.Together) sky.ShiftHourAt(by, SwitchPlan.DayMovesAt(GameClock.Now));
        else sky.ShiftHour(by);
    }

    static void HomeShare(float share)
    {
        var p = Pace.Settings;
        if (p[Storms.HomeShare] == share) return;
        p[Storms.HomeShare] = share;
        Pace.Use(p);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "DEED the home waters {0:0.##} as stormy as anywhere", share));
    }
}
