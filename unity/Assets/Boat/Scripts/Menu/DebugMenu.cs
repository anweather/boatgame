using System.Collections.Generic;
using UnityEngine;

// The menu's Debug page (B249): a few plain actions, one press each (go to a place, a time of
// day, a storm in 10 minutes or sent on, the same deeds as the world's own switches: WorldDeeds, B254; a ship by the dock), and behind Advanced every job of the debug panel (F2) as a row a controller reaches
// with the stick and works with its buttons: the south button takes a row, left and right change its value.
public static class DebugMenu
{
    static readonly ISky theSky = SkyInScene.Handed;

    static readonly ISea theSea = SeaInScene.Handed;

    public sealed class Row
    {
        public string label;
        public System.Action take;
        public System.Action<int> side;
        public bool shuts;
    }

    static readonly List<Row> rows = new();

    static void Add(string label, System.Action take = null, System.Action<int> side = null, bool shuts = false) =>
        rows.Add(new Row { label = label, take = take, side = side, shuts = shuts });

    static void Add(PaceRow row, PaceSettings p) => Add(row.OnPage(p), null, row.Step);

    static string Shown(bool on) => on ? "shown" : "hidden";

    public const int ViewRows = 400;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows() => MenuRows.Place(ViewRows, true, add => add(Settings.ThirdPerson ? "First person" : "Third person", ThirdPersonToggled));

    static Vector2 Here(Camera cam) => World.Of(new Vector2(cam.transform.position.x, cam.transform.position.z));

    public static List<Row> Rows(System.Action advanced)
    {
        rows.Clear();
        foreach (var (_, together, placed) in MenuRows.Placed)
            if (together || !Shared.Together) placed((label, take) => Add(label, take, shuts: true));
        if (!Shared.Together)
            foreach (var row in MenuRows.Debug)
            {
                var (label, take) = row();
                if (label != null) Add(label, take, shuts: true);
            }
        Add("Advanced", advanced);
        return rows;
    }

    public static List<Row> AdvancedRows()
    {
        rows.Clear();
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var hud = Object.FindFirstObjectByType<HelmHud>();
        if (hud != null) Add("Debug panel: " + Shown(hud.show), () => hud.show = !hud.show, _ => hud.show = !hud.show);
        foreach (var row in MenuRows.Advanced)
        {
            var (label, take) = row();
            if (label != null) Add(label, take, _ => take());
        }
        Add(MadeIslandsRow, MadeIslandsToggled, _ => MadeIslandsToggled());
        Places();
        Clock(inv);
        Wind();
        PaceRows(inv);
        return rows;
    }

    public static string MadeIslandsRow => CommandLine.Has(SameWorld.MadeIslands) ? "Generated islands: on (" + AllNew.Without + " " + SameWorld.MadeIslands.Substring(1) + " starts without them)" : "Generated islands: " + (Settings.MadeIslandsKept ? "on" : "off") + " from the next start (now " + (IslandPlan.Source != null ? "on" : "off") + ")";

    public static void MadeIslandsToggled() => Settings.MadeIslandsKept = !Settings.MadeIslandsKept;

    public static void ThirdPersonToggled()
    {
        Settings.ThirdPerson = !Settings.ThirdPerson;
        Settings.Save();
    }

    static void Places()
    {
        var cast = Castaway.Instance;
        if (cast == null || !cast.CanSkip) return;
        foreach (var skip in SkipRow.All)
            if (skip.here(cast)) Add(skip.OnPage(cast), () => skip.go(cast), shuts: true);
    }

    static void TimeNormal()
    {
        GameClock.SpeedNormal();
        if (GameClock.SourceKind != GameClock.Kind.Host) GameClock.SetMultiplier(1f);
    }

    static void Clock(System.IFormatProvider inv)
    {
        Add(string.Format(inv, "Time x{0:0}{1}", GameClock.Speed, GameClock.SpeedHolder != null ? ", " + GameClock.SpeedHolder + "'s" : ""), GameClock.Faster, way => { if (way > 0) GameClock.Faster(); else TimeNormal(); });
        if (GameClock.SourceKind != GameClock.Kind.Host)
            Add(string.Format(inv, "Whole game x{0:0}", GameClock.Multiplier), GameClock.Quicker, way => { if (way > 0) GameClock.Quicker(); else GameClock.SetMultiplier(1f); });
        var sky = theSky;
        if (sky.Here)
            Add(string.Format(inv, "Hour {0:00}:{1:00}", (int)sky.Hour, (int)(sky.Hour % 1f * 60f)), null, way => sky.ShiftHour(way * 0.5f));
    }

    static void Wind()
    {
        var sea = theSea;
        var sky = theSky.InScene;
        if (!sea.Here) return;
        bool byHand = sky != null && !sky.driveSea;
        Add($"Wind strength {Mathf.Round(sea.Weather.windStrength):0}" + (byHand ? " (by hand)" : ""), () => { if (sky != null) sky.driveSea = true; }, way =>
        {
            var w = sea.Weather;
            w.windStrength = Mathf.Clamp(Mathf.Round(w.windStrength) + way, 0f, SeaWeather.MaxStrength);
            sea.InScene.weather = w;
            if (sky != null) sky.driveSea = false;
        });
        var to = sea.Weather.windToward;
        float from = Mathf.Repeat(Mathf.Atan2(-to.x, -to.y) * Mathf.Rad2Deg, 360f);
        Add($"Wind from {from:000}" + (byHand ? " (by hand)" : ""), () => { if (sky != null) sky.driveSea = true; }, way =>
        {
            var w = sea.Weather;
            float a = Mathf.Atan2(w.windToward.y, w.windToward.x) - way * 15f * Mathf.Deg2Rad;
            w.windToward = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            sea.InScene.weather = w;
            if (sky != null) sky.driveSea = false;
        });
    }

    static void PaceRows(System.IFormatProvider inv)
    {
        var p = Pace.Settings;
        if (GameClock.SourceKind == GameClock.Kind.Host)
        {
            Add(string.Format(inv, "Pace: the host's, a day {0:0.##} min", p.dayMinutes));
            return;
        }
        foreach (var row in PaceRow.Own) Add(row, p);
        foreach (var kind in WeatherKinds.All)
            foreach (var row in PaceRow.Of(kind)) Add(row, p);
        var cam = Camera.main;
        if (cam != null && theSky.Here)
            Add("A storm in 10 min", () => WorldDeeds.Do(WorldDeeds.Deed.Storm, 0f, Here(cam)));
        Add("Pace: the defaults", () => Pace.Use(PaceSettings.Default));
        Add("Pace: keep it", Pace.Keep);
    }
}
