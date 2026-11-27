using System.Collections.Generic;
using UnityEngine;

// A scripted walk through the city in its own scene (C38; tools/measure/city/city.mjs --walk): the player walks a list of points on the ground (the core's route, CityNetwork.Route), looking at the next and moving ahead until within Reached of it; counts the metres walked over the ground, the samples off the streets (not on the city's bare ground, IslandPlan.bare: CityBare) and in the water (swimming), and stops as stuck when it has moved under StuckUnder in StuckFor seconds. A game started with -city-walk walks the city's route (RouteOf: from the quay by the core's route to the place farthest from the market and on to the place farthest from that) once it has arrived, and logs the end with the slowest frame since arriving (CITY WALK). One started with -city-stand instead stands (flown) on the main street's middle and 300 m off the quay's end, StandFor seconds each after StandSettle, and logs each one's frames (CITY STAND).
public class CityWalk : MonoBehaviour
{
    public const float Reached = 1.6f, StuckFor = 6f, StuckUnder = 0.5f, SampleEvery = 0.5f;

    public static CityWalk Current { get; private set; }

    public List<Vector3> way = new();
    public int next;
    public float walked, seconds;
    public int samples, offStreet, wet;
    public bool Done { get; private set; }
    public bool Stuck { get; private set; }
    public Vector3 StuckAt { get; private set; }

    Vector3 last, anchor;
    float anchorSince, nextSample;
    bool begun;

    public const string Flag = "-city-walk";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        var args = System.Environment.GetCommandLineArgs();
        if (System.Array.IndexOf(args, Flag) < 0 && System.Array.IndexOf(args, StandFlag) < 0) return;
        CityScene.Ready -= OnReady;
        CityScene.Ready += OnReady;
    }

    public const string StandFlag = "-city-stand";
    public const float StandFor = 20f, StandSettle = 5f;

    static void OnReady(CityScene city)
    {
        if (!city.Arrived || Current != null) return;
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), StandFlag) >= 0)
        {
            Begin(new List<Vector3>()).StartCoroutine(Stands(city));
            return;
        }
        var walk = Begin(RouteOf(city));
        walk.logs = true;
        Debug.Log("CITY WALK begun: " + walk.way.Count + " points");
    }

    public static List<Vector3> RouteOf(CityScene c)
    {
        var p = c.Plan;
        var net = new CityNetwork(p);
        var (a, b, _) = net.Farthest();
        var route = net.Route(net.Nearest(p.quay), a);
        var ab = net.Route(a, b);
        for (int k = 1; k < ab.Count; k++) route.Add(ab[k]);
        var way = new List<Vector3>();
        var (qf, _) = CityPaving.QuayLine(p);
        way.Add(c.World(new Vector3(qf.x, c.GroundLocal(qf), qf.y)));
        foreach (var r in route) way.Add(c.World(new Vector3(r.x, c.GroundLocal(r), r.y)));
        return way;
    }

    bool logs;

    static System.Collections.IEnumerator Stands(CityScene c)
    {
        var p = c.Plan;
        float sea = Sea.Instance != null ? Sea.Instance.level : 0f;
        var main = p.Main ?? p.streets[0];
        var mp = main.way.points[main.way.points.Count / 2];
        var mp2 = main.way.points[Mathf.Min(main.way.points.Count - 1, main.way.points.Count / 2 + 3)];
        var e2 = p.quayEnd + p.seaward * 300f;
        var stands = new (string name, Vector3 eye, Vector3 at)[]
        {
            ("main street", c.World(new Vector3(mp.x, c.GroundLocal(new Vector2(mp.x, mp.z)) + 1.7f, mp.z)), c.World(new Vector3(mp2.x, c.GroundLocal(new Vector2(mp2.x, mp2.z)) + 1.7f, mp2.z))),
            ("the sea 300 m off", c.World(new Vector3(e2.x, sea + 4f, e2.y)), c.World(new Vector3(p.centre.x, sea + 10f, p.centre.y))),
        };
        foreach (var (name, eye, at) in stands)
        {
            var s = Sailor.Mine;
            if (s == null) yield break;
            s.Fly(true);
            var look = at - eye;
            s.Strand(eye - Vector3.up * s.standHeight, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
            s.TestLook(() => at);
            float until = GameClock.Time + StandSettle;
            while (GameClock.Time < until) yield return null;
            var ms = new List<float>();
            until = GameClock.Time + StandFor;
            while (GameClock.Time < until)
            {
                yield return null;
                ms.Add(GameClock.FrameTookSeconds * 1000f);
            }
            ms.Sort();
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY STAND {0}: {1} frames in {2:0} s, the middle {3:0.0} ms ({4:0} fps), the 99th percentile {5:0.0} ms, the worst {6:0.0} ms, over 16.6 ms {7:0.0}%", name, ms.Count, StandFor, ms[ms.Count / 2], 1000f / ms[ms.Count / 2], ms[(int)(ms.Count * 0.99f)], ms[ms.Count - 1], 100f * ms.FindAll(x => x > 16.6f).Count / ms.Count));
        }
        Debug.Log("CITY STAND done");
    }

    public static CityWalk Begin(List<Vector3> way)
    {
        if (Current != null) Destroy(Current.gameObject);
        var go = new GameObject("City walk");
        Current = go.AddComponent<CityWalk>();
        Current.way = way;
        return Current;
    }

    void OnDestroy()
    {
        if (Current == this) Current = null;
        var s = Sailor.Mine;
        if (s != null)
        {
            s.TestMove(Vector2.zero);
            s.TestLook(() => null);
        }
    }

    void Update()
    {
        using var cost = Cost.Of("CityWalk.Update");
        var s = Sailor.Mine;
        var city = CityScene.Instance;
        if (s == null || city == null || Done || Stuck || way.Count == 0) return;
        var feet = s.transform.position;
        if (!begun)
        {
            begun = true;
            last = anchor = feet;
            anchorSince = GameClock.Time;
        }
        var flat = new Vector2(feet.x - last.x, feet.z - last.z);
        walked += flat.magnitude;
        seconds += GameClock.Step;
        last = feet;
        while (next < way.Count && new Vector2(way[next].x - feet.x, way[next].z - feet.z).magnitude < Reached) next++;
        if (next >= way.Count)
        {
            Done = true;
            s.TestMove(Vector2.zero);
            if (logs) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY WALK reached the end: {0:0} m walked, off the streets {1} of {2} half-seconds, in the water {3}; the slowest frame since arriving: {4}; frames over 16.6 ms since the start {5}", walked, offStreet, samples, wet, city.SlowestSince, city.FramesOver));
            return;
        }
        var target = way[next];
        s.TestLook(() => target + Vector3.up * 1.6f);
        s.TestMove(Vector2.up);
        if (GameClock.Reached(nextSample))
        {
            nextSample = GameClock.Next(SampleEvery);
            samples++;
            if (s.Swimming) wet++;
            if (city.Island.bare == null || !city.Island.bare(new Vector2(feet.x - city.Centre.x, feet.z - city.Centre.y))) offStreet++;
        }
        if ((feet - anchor).magnitude > StuckUnder)
        {
            anchor = feet;
            anchorSince = GameClock.Time;
        }
        else if (GameClock.Time - anchorSince > StuckFor)
        {
            Stuck = true;
            StuckAt = feet;
            s.TestMove(Vector2.zero);
            if (logs) Debug.Log("CITY WALK stuck at " + feet + " after " + walked.ToString("0") + " m");
        }
    }
}
