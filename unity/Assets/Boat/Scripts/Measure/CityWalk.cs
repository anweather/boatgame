using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// A scripted walk through a great city (C38; tools/measure/city/city.mjs --walk): the player walks a list of points on the ground (RouteOf: from the quay by the core's route to the place farthest from the market and on to the place farthest from that), looking at the next and moving ahead until within Reached of it (or the walk's own reach: a terrace stair's way is followed to TerraceFlights.WayReach, C91); counts the metres walked over the ground, the samples off the streets (not on the city's bare ground, IslandPlan.bare: CityBare) and in the water (swimming), and stops as stuck when it has moved under StuckUnder in StuckFor seconds. A walk that logs says its end with the slowest frame since arriving (CITY WALK). It is also what the city's other measurers run on (CityWalkAsked).
public class CityWalk : MonoBehaviour
{
    public const float Reached = 1.6f, StandHour = 12f, LooksOver = 1.6f, BeforeTheDoor = CityDoorHand.Before, InPast = CityDoorHand.PastIt;
    const float StuckFor = 6f, StuckUnder = 0.5f, SampleEvery = 0.5f;

    public static CityWalk Current { get; private set; }

    public List<Vector3> way = new();
    public float reach = Reached;
    public int next;
    public float walked, seconds;
    public int samples, offStreet, wet;
    public bool Done { get; private set; }
    public bool Stuck { get; private set; }
    public Vector3 StuckAt { get; private set; }

    Vector3 last, anchor;
    float anchorSince, nextSample;
    bool begun, logs;

    public static bool walkingIn => CityWalkIn.Walking;
    public static int walkedIn => CityWalkIn.Walked;
    public static int walkedInFailed => CityWalkIn.Failed;
    public static IReadOnlyList<string> walkedInSaid => CityWalkIn.Said;
    public static HashSet<string> onlyKinds { get => CityWalkIn.OnlyKinds; set => CityWalkIn.OnlyKinds = value; }

    public static IEnumerator WalkInto(CityScene c) => CityWalkIn.All(c);

    public static IEnumerator PushByHand(CityIndoorsShown doors, int doorway) => CityDoorHand.Push(doors, doorway);

    public static void HoldFair(Sky sky) => CityAbove.HoldFair(sky);

    public static IslandPlan IslandOf(CityScene c)
    {
        var near = new List<IslandPlan>();
        IslandPlan.Near(c.seed, c.Centre, 1f, near);
        return near.Find(p => (p.centre - c.Centre).sqrMagnitude < 1f && p.made != null);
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
        foreach (var r in c.Blocks.RoundTheMarket(route)) way.Add(c.World(new Vector3(r.x, c.GroundLocal(r), r.y)));
        return way;
    }

    public static string Ahead(Sailor s, Vector3 target)
    {
        var feet = s.transform.position;
        var way = new Vector3(target.x - feet.x, 0f, target.z - feet.z).normalized;
        var said = new List<string>();
        foreach (var h in Physics.SphereCastAll(feet + Vector3.up * s.standHeight, Sailor.AfootRound, way, 0.5f, ~0, QueryTriggerInteraction.Ignore))
            said.Add(string.Format(CultureInfo.InvariantCulture, "at the eyes {0}/{1} {2:0.00} m", h.collider.transform.parent != null ? h.collider.transform.parent.name : "", h.collider.name, h.distance));
        if (Physics.Raycast(feet + way * 0.1f + Vector3.up * 3f, Vector3.down, out var g, 6f, ~0, QueryTriggerInteraction.Ignore))
            said.Add(string.Format(CultureInfo.InvariantCulture, "the ground 0.1 m ahead {0}/{1} {2:0.00} m over the feet", g.collider.transform.parent != null ? g.collider.transform.parent.name : "", g.collider.name, g.point.y - feet.y));
        return string.Join("; ", said);
    }

    public static CityWalk Begin(List<Vector3> way)
    {
        if (Current != null) Destroy(Current.gameObject);
        var go = new GameObject("City walk");
        Current = go.AddComponent<CityWalk>();
        Current.way = way;
        return Current;
    }

    public static CityWalk Logged(List<Vector3> way)
    {
        var walk = Begin(way);
        walk.logs = true;
        return walk;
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
        while (next < way.Count && new Vector2(way[next].x - feet.x, way[next].z - feet.z).magnitude < reach) next++;
        if (next >= way.Count)
        {
            Done = true;
            s.TestMove(Vector2.zero);
            if (logs) Debug.Log(string.Format(CultureInfo.InvariantCulture, "CITY WALK reached the end: {0:0} m walked, off the streets {1} of {2} half-seconds, in the water {3}; the slowest frame since arriving: {4}; frames over 16.6 ms since the start {5}", walked, offStreet, samples, wet, city.SlowestSince, city.FramesOver));
            return;
        }
        var target = way[next];
        s.TestLook(() => target + Vector3.up * LooksOver);
        s.TestMove(Vector2.up);
        if (GameClock.Reached(nextSample))
        {
            nextSample = GameClock.Next(SampleEvery);
            samples++;
            if (s.Swimming) wet++;
            var isle = IslandOf(city);
            if (isle == null || isle.bare == null || !isle.bare(new Vector2(feet.x - city.Centre.x, feet.z - city.Centre.y))) offStreet++;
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
            if (logs) Debug.Log("CITY WALK stuck at " + feet + " after " + walked.ToString("0") + " m, before point " + next + " of " + way.Count + " at " + target + ": " + Ahead(s, target));
        }
    }
}
