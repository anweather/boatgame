using System.Collections;
using System.Globalization;
using UnityEngine;

// How one comes to a place of the list (TownInWorld): the evening and the sky held as one arrives, the quay one is stood on and the raft moored there, and the wait till all of it stands.
public sealed partial class TownInWorld
{
    static void SkyWakes(Sky sky)
    {
        if (mountain != null) sky.Raise(mountain.Result);
        if (StartsHere) HoldTheEvening(sky);
    }

    static (float km, float bearing, float size)? StormAsked()
    {
        var said = After(StormFlag)?.Split('@', ':') ?? new string[0];
        float Of(int k) => float.Parse(said[k], CultureInfo.InvariantCulture);
        return said.Length == 3 ? (Of(0), Of(1), Of(2)) : null;
    }

    static TalkSign? SignHeld() => !StartsHere ? null : StormAsked() != null ? TalkSign.Storm : TalkSign.Fair;

    static void HoldTheEvening(Sky sky)
    {
        int seed = sky.seed;
        var weather = overTheCloud ? CloudUnderOne : QuayStart.FairEvening;
        if (StormAsked() is { } storm)
        {
            float b = storm.bearing * Mathf.Deg2Rad;
            var from = middle + new Vector2(Mathf.Sin(b), Mathf.Cos(b)) * (storm.km * 1000f);
            sky.held = (at, into) =>
            {
                WeatherCells.Hold(seed, at, weather, into);
                Storms.Hold(seed, from, storm.size, into);
            };
            sky.driveSea = false;
            return;
        }
        QuayStart.Hold(sky, weather);
    }

    IEnumerator Start()
    {
        if (!StartsHere) yield break;
        Arriving = true;
        float hour = Pace.Settings.startHour;
        while (Crews.Here == null || !SeaInScene.Handed.Here) yield return null;
        SeaInScene.Handed.InScene.weather = QuayStart.QuietSea;
        yield return Standing();
        StartPlace.Eye = null;
        if (lift != null && !RopeInPlay.BeginsThere && TownUpon.Stand(Corner) == null) lift.Take(Crews.Here);
        QuayStart.Moor(transform, start.post, start.berth, start.berthYaw);
        if (theSky.Here) theSky.ShiftHour(QuayStart.HoursTo(hour, theSky.Hour));
    }

    public IEnumerator ToTheQuay()
    {
        if (!QuayStart.Goes) yield break;
        yield return Standing();
        QuayStart.Moor(transform, start.post, start.berth, start.berthYaw);
    }

    IEnumerator Standing()
    {
        Arriving = true;
        var (stand, yaw) = StartsHere && TownUpon.Stand(Corner) is { } upon ? upon : (Corner + start.stand, start.yaw);
        yield return QuayStart.Stand(stand, yaw, () => Laid && TownUpon.Laid, "TOWN");
        Arriving = false;
    }

    bool Raised()
    {
        if (Islands.Instance == null) return false;
        foreach (var b in Islands.Instance.Raised)
            if (b.plan.made == isle) return b.Stands;
        return false;
    }
}
