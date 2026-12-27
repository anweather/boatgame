using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Profiling;

// A great city's frames from where it costs most (-city-stand): flown to its main street's middle, 300 m off the quay's end and the market, at noon or the hour -city-stand-hour asks for, once its people and its rooms are made; each place's frames, garbage, people in view and our own costs over StandFor seconds (CITY STAND).
public static class CityStandMeasured
{
    public const string Flag = "-city-stand";
    const string HourFlag = "-city-stand-hour", ShotsFlag = "-city-stand-shots", OnlyFlag = "-city-stand-only";
    const float StandFor = 20f, Settles = 40f, FartherOff = 1200f, ShotSettles = 8f, ReadyWithin = 120f, OffTheQuay = 300f, EyesAt = 1.7f, OverTheSea = 4f, DeckUnder = 5f, OverWater = 1f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static void ToTheHour(float ahead = 0f)
    {
        var sky = SkyInScene.Handed;
        if (sky.Here) sky.ShiftHour(Mathf.Repeat(SwitchValue.Number(HourFlag, CityWalk.StandHour) - ahead * 24f / (float)GameDay.Seconds - sky.Hour, 24f));
    }

    public static void FlyTo(Vector3 eye, Vector3 at)
    {
        var s = Sailor.Mine;
        s.Fly(true);
        var look = at - eye;
        s.Strand(eye - Vector3.up * s.standHeight, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
        s.TestLook(() => at);
    }

    public static IEnumerator All(CityScene c)
    {
        float sea = SeaInScene.Handed.Level;
        ToTheHour();
        float until = GameClock.Time + ReadyWithin;
        while (GameClock.Time < until && (CityFaces.People == null || !CityFaces.People.Ready)) yield return null;
        while (GameClock.Time < until && (CityIndoorsShown.Instance == null || !CityIndoorsShown.Instance.Ready)) yield return null;
        if (CityScene.Weighs) Debug.Log("CITY WEIGHED with its people, doors and rooms, " + c.Plan.name + "'s meshes: " + CityWeighed.Of(c.transform) + "; " + CityWeighed.Memory());
        bool pictures = SwitchValue.After(ShotsFlag) != null;
        foreach (var (name, eye, at) in pictures ? System.Array.Empty<(string, Vector3, Vector3)>() : Places(c, sea))
        {
            if (!Asked(name)) continue;
            if (Sailor.Mine == null) yield break;
            FlyTo(eye, at);
            for (var settle = MeasurerWait.Game(Settles); settle.MoveNext();) yield return settle.Current;
            for (var stand = Stand(c, name); stand.MoveNext();) yield return stand.Current;
        }
        if (SwitchValue.After(ShotsFlag) is { } folder)
            for (var shots = Shots(c, folder); shots.MoveNext();) yield return shots.Current;
        Debug.Log("CITY STAND done");
    }

    static bool Asked(string name)
    {
        string only = SwitchValue.After(OnlyFlag);
        return only == null || System.Array.Exists(only.Split(','), name.StartsWith);
    }

    static IEnumerator Shots(CityScene c, string folder)
    {
        System.IO.Directory.CreateDirectory(folder);
        CityAbove.HoldFair(SkyInScene.Handed.InScene);
        foreach (var place in System.Linq.Enumerable.Concat(CityStreetEyes.Squares(c.Plan, c.Squares), CityStreetEyes.Of(c.Plan, c.GroundLocal)))
        {
            if (!Asked(place.name)) continue;
            if (Sailor.Mine == null) yield break;
            FlyTo(Standing(c, place.eye) + Vector3.up * place.up, Standing(c, place.at) + Vector3.up * place.down);
            ToTheHour(ShotSettles);
            for (var settle = MeasurerWait.Game(ShotSettles); settle.MoveNext();) yield return settle.Current;
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(folder, place.name + ".png"));
            for (int k = 0; k < 5; k++) yield return null;
            Debug.Log(string.Format(Inv, "CITY STAND SHOT {0}: the eye at {1:0.0},{2:0.0}, {3:0.0} m up", place.name, place.eye.x, place.eye.y, place.up));
        }
        foreach (var (name, eye, at) in Places(c, SeaInScene.Handed.Level))
        {
            if (!Asked(name)) continue;
            FlyTo(eye, at);
            ToTheHour(ShotSettles);
            for (var settle = MeasurerWait.Game(ShotSettles); settle.MoveNext();) yield return settle.Current;
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(folder, name + ".png"));
            for (int k = 0; k < 5; k++) yield return null;
        }
    }

    static Vector3 Standing(CityScene c, Vector2 at)
    {
        var on = c.World(new Vector3(at.x, c.GroundLocal(at), at.y));
        float sea = SeaInScene.Handed.Level;
        if (on.y > sea) return on;
        on.y = Physics.Raycast(new Vector3(on.x, sea + DeckUnder, on.z), Vector3.down, out var deck, DeckUnder, ~0, QueryTriggerInteraction.Ignore) ? deck.point.y : sea + OverWater;
        return on;
    }

    static (string name, Vector3 eye, Vector3 at)[] Places(CityScene c, float sea)
    {
        var p = c.Plan;
        var main = (p.Main ?? p.streets[0]).way.points;
        var here = main[main.Count / 2];
        var ahead = main[Mathf.Min(main.Count - 1, main.Count / 2 + 3)];
        var offshore = p.quayEnd + p.seaward * OffTheQuay;
        var marketSide = p.market - (p.market - p.quay).normalized * p.marketRadius * 0.8f;
        var shore = CityStreetEyes.ShoreSquare(p);
        var inland = (p.market - p.quay).normalized;
        var haho = CityStreetEyes.HahoStone(p);
        Vector3 Over(Vector2 at, float high) => c.World(new Vector3(at.x, c.GroundLocal(at) + high, at.y));
        return new[]
        {
            ("main street", Over(new Vector2(here.x, here.z), EyesAt), Over(new Vector2(ahead.x, ahead.z), EyesAt)),
            ("the sea 300 m off", c.World(new Vector3(offshore.x, sea + OverTheSea, offshore.y)), c.World(new Vector3(p.centre.x, sea + 10f, p.centre.y))),
            ("the sea 1500 m off", c.World(new Vector3(offshore.x, sea + OverTheSea, offshore.y) + new Vector3(p.seaward.x, 0f, p.seaward.y) * FartherOff), c.World(new Vector3(p.centre.x, sea + 10f, p.centre.y))),
            ("the market", Over(marketSide, EyesAt), Over(p.market, 1.2f)),
            ("the shore square", Over(shore.at - inland * (shore.radius - 2f), EyesAt), Over(shore.at + inland * shore.radius, EyesAt)),
            ("Haho Stone", Over(haho.at + (p.market - haho.at).normalized * (haho.radius - 1f), EyesAt), Over(haho.at, 1.2f)),
        };
    }

    static IEnumerator Stand(CityScene c, string name)
    {
        var ms = new List<float>();
        Cost.WeighsGarbage = true;
        Cost.Report();
        int collectionsFrom = System.GC.CollectionCount(0), collectionsWas = collectionsFrom, counted = 0;
        long heapWas = Profiler.GetMonoUsedSizeLong(), made = 0L;
        float until = GameClock.Time + StandFor;
        while (GameClock.Time < until)
        {
            yield return null;
            ms.Add(GameClock.FrameTookSeconds * 1000f);
            long heap = Profiler.GetMonoUsedSizeLong();
            int collections = System.GC.CollectionCount(0);
            if (collections == collectionsWas)
            {
                made += System.Math.Max(0L, heap - heapWas);
                counted++;
            }
            (heapWas, collectionsWas) = (heap, collections);
        }
        ms.Sort();
        Debug.Log(string.Format(Inv, "CITY STAND {0}: {1} frames in {2:0} s, the middle {3:0.0} ms ({4:0} fps), the 99th percentile {5:0.0} ms, the worst {6:0.0} ms, over 16.6 ms {7:0.0}%", name, ms.Count, StandFor, ms[ms.Count / 2], 1000f / ms[ms.Count / 2], ms[(int)(ms.Count * 0.99f)], ms[ms.Count - 1], 100f * ms.FindAll(x => x > 16.6f).Count / ms.Count));
        var costs = Cost.Report().Split('\n');
        Cost.WeighsGarbage = false;
        Debug.Log(string.Format(Inv, "CITY STAND {0}'s heap: {1:0.0} KB of garbage a frame (the heap's growth over {2} frames with no collection), {3} collections in {4:0} s; {5}", name, made / 1024.0 / System.Math.Max(1, counted), counted, System.GC.CollectionCount(0) - collectionsFrom, StandFor, CityWeighed.Heap()));
        var people = c.People;
        if (people != null) Debug.Log(string.Format(Inv, "CITY STAND {0}'s people at {1:0.0} h: {2} in view of {3} drawn ({4} near, {5} far), at most {6}", name, SkyInScene.Handed.Here ? SkyInScene.Handed.Hour : -1f, people.InView(Camera.main), people.shown, people.near, people.far, CityPeople.Most));
        Debug.Log("CITY STAND " + name + "'s costs: " + string.Join("\n", costs, 0, Mathf.Min(costs.Length, 15)));
    }
}
