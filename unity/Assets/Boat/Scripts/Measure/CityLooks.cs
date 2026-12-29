using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// A great city looked at as a player sees it (-city-looks <folder>, #1794): at noon from the sea, from the quay and back at it from its end, at every place of CityStreetEyes, the great house, the slip, its named streets and its towns, all at eye height on whatever the feet stand on there; then its first sight, market and main street again at dusk.
public static class CityLooks
{
    public const string Flag = "-city-looks";
    const float AfterDark = 21f, Noon = 12f, Dusk = 18.3f, Settles = 6f, ReadyWithin = 120f, Back = 24f, OverTheSea = 3f;
    const int NamedMost = 9;

    static readonly string[] AtDusk = { "quay", "sea-300m", "market1", "main0" };

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static IEnumerator Pictures(CityScene c, string folder)
    {
        Directory.CreateDirectory(folder);
        CityAbove.HoldFair(SkyInScene.Handed.InScene);
        float until = GameClock.Time + ReadyWithin;
        while (GameClock.Time < until && (CityFaces.People == null || !CityFaces.People.Ready || CityIndoorsShown.Instance == null || !CityIndoorsShown.Instance.Ready)) yield return null;
        var eyes = Eyes(c);
        foreach (var (hour, of, when) in new[] { (Noon, eyes, ""), (Dusk, eyes.Where(e => AtDusk.Contains(e.name)).ToList(), "dusk "), (AfterDark, eyes.Where(e => AtDusk.Contains(e.name)).ToList(), "night ") })
            foreach (var (name, eye, at) in of)
            {
                if (Sailor.Mine == null) yield break;
                CityStandMeasured.FlyTo(eye, at);
                SkyInScene.Handed.ShiftHour(Mathf.Repeat(hour - Settles * 24f / (float)GameDay.Seconds - SkyInScene.Handed.Hour, 24f));
                yield return MeasurerWait.Game(Settles);
                ScreenCapture.CaptureScreenshot(Path.Combine(folder, when + name + ".png"));
                for (int k = 0; k < 5; k++) yield return null;
                Debug.Log(string.Format(Inv, "CITY LOOK {0}{1}: the eye at {2:0.0}, {3:0.0}, {4:0.0}", when, name, eye.x, eye.y, eye.z));
            }
        Debug.Log("CITY LOOKS done");
    }

    static float Floor(CityScene c, Vector2 at)
    {
        float ground = Mathf.Max(c.GroundLocal(at), SeaInScene.Handed.Level);
        return c.Underfoot != null && c.Underfoot.On(at, out float boards) ? Mathf.Max(ground, boards) : ground;
    }

    static List<(string name, Vector3 eye, Vector3 at)> Eyes(CityScene c)
    {
        var p = c.Plan;
        float sea = SeaInScene.Handed.Level;
        var eyes = new List<(string, Vector3, Vector3)>();
        Vector3 Over(Vector2 at, float high) => c.World(new Vector3(at.x, Floor(c, at) + high, at.y));
        Vector3 OverSea(float off) => c.World(new Vector3(p.quayEnd.x + p.seaward.x * off, sea + OverTheSea, p.quayEnd.y + p.seaward.y * off));
        var middle = Over(p.centre, 4f);
        eyes.Add(("sea-300m", OverSea(300f), middle));
        eyes.Add(("sea-100m", OverSea(100f), middle));
        eyes.Add(("quay", c.QuayMiddle() + Vector3.up * CityStreetEyes.Up, Over(p.market, 2f)));
        eyes.Add(("quay-end", Over(p.quayEnd, CityStreetEyes.Up), middle));
        foreach (var e in CityStreetEyes.Of(p)) eyes.Add((e.name, Over(e.eye, e.up), Over(e.at, e.down)));
        if (p.great != null) eyes.Add(("great-house", Over(p.great.at + p.great.front.normalized * (p.great.depth * 0.5f + Back), CityStreetEyes.Up), Over(p.great.at, 5f)));
        if (p.slip != null) eyes.Add(("slip", Over(p.slip.head - p.slip.along.normalized * Back, CityStreetEyes.Up), Over(p.slip.foot, 1f)));
        void Street(string name, CityStreet s, float share)
        {
            var at = CityStreetEyes.On(s, share, out var way);
            eyes.Add((name, Over(at, CityStreetEyes.Up), Over(at + way * CityStreetEyes.Ahead, CityStreetEyes.Down)));
        }
        foreach (var s in p.streets.Where(s => !string.IsNullOrEmpty(s.name)).OrderByDescending(s => s.Length).Take(NamedMost)) Street("street-" + Plain(s.name), s, 0.4f);
        foreach (var town in p.plots.GroupBy(k => k.quarter).Where(g => !string.IsNullOrEmpty(g.Key)))
        {
            var heart = town.Aggregate(Vector2.zero, (sum, k) => sum + k.at) / town.Count();
            var by = p.streets.OrderBy(s => (CityStreetEyes.On(s, 0.4f, out _) - heart).sqrMagnitude).First();
            Street("town-" + Plain(town.Key), by, 0.4f);
        }
        return eyes;
    }

    static string Plain(string name) => new(name.ToLowerInvariant().Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray());
}
