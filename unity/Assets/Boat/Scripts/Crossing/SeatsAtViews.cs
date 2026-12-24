using System.Collections.Generic;
using UnityEngine;

// The seat at the view of an island where nobody lives (-somebody-knows, with -island-plants, which knows the view): a log on two stones that faces the shore the island's people would tell of if it had any (KnownShores.From), so whoever sits down on it (ViewSeats) looks straight at the next one. Laid when the island is raised and that shore is known, a little back from the view's middle, and turned only while nobody is within StaysWithin.
public sealed class SeatsAtViews : MonoBehaviour
{
    public const float LooksEvery = 1.5f, BackFromTheView = 0.7f, StaysWithin = 90f, Near = 8f, Sinks = 0.04f;

    sealed class Seat
    {
        public Transform root;
        public RaisedIsland isle;
        public long to;
        public Vector3 at;
        public float facing;
    }

    readonly Dictionary<RaisedIsland, Seat> seats = new();
    readonly List<RaisedIsland> gone = new();
    readonly List<TownWalk.Rest> near = new();
    KitMesh log;
    float nextLook;

    void OnEnable() => ViewSeats.Near = At;

    void OnDisable()
    {
        if (ViewSeats.Near == At) ViewSeats.Near = null;
    }

    IReadOnlyList<TownWalk.Rest> At(Vector3 place)
    {
        near.Clear();
        foreach (var s in seats.Values)
            if ((s.at - place).sqrMagnitude < Near * Near) near.Add(new TownWalk.Rest(s.at + Vector3.up * HalfWayShapes.SeatHigh, s.facing, false, 2));
        return near;
    }

    void Update()
    {
        using var cost = Cost.Of("SeatsAtViews.Update");
        var knows = SomebodyKnows.Instance;
        if (knows == null || knows.Isles == null || Islands.Instance == null || !GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        gone.Clear();
        foreach (var k in seats.Keys) gone.Add(k);
        foreach (var b in Islands.Instance.Raised)
        {
            if (b.root == null || b.plan.planted?.view is not { } view) continue;
            gone.Remove(b);
            long key = Chart.KeyOf(World.Of(b.plan.centre));
            if (knows.book.From(key) is not { } told || knows.Isles.Of(key) is not { } isle) continue;
            bool laid = seats.TryGetValue(b, out var s);
            if (laid && s.to == told.to || laid && SomebodyBy(s.at) || !laid && isle.lived != false) continue;
            Lay(b, view, told);
        }
        foreach (var b in gone)
        {
            if (seats[b].root != null) Destroy(seats[b].root.gameObject);
            seats.Remove(b);
        }
    }

    static bool SomebodyBy(Vector3 at)
    {
        if (Crews.Here != null && (Crews.Here.transform.position - at).magnitude < StaysWithin) return true;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && (c.Feet - at).magnitude < StaysWithin) return true;
        return false;
    }

    void Lay(RaisedIsland b, Vector2 view, ShoreTold told)
    {
        if (!seats.TryGetValue(b, out var s)) seats[b] = s = new Seat { isle = b };
        if (s.root == null)
        {
            log ??= KitMesh.Of(HalfWayShapes.Seat(3));
            s.root = KitDrawn.Draw(b.root.transform, "The seat at the view", log, true);
        }
        var way = KnownHere.Way(told).normalized;
        var xz = b.plan.centre + view - way * BackFromTheView;
        s.to = told.to;
        s.at = new Vector3(xz.x, b.plan.Standing(xz) - Sinks, xz.y);
        s.facing = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
        s.root.SetPositionAndRotation(s.at, Quaternion.Euler(0f, s.facing, 0f));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SHORES the seat at the view looks {0:0} degrees, to a shore not walked", s.facing));
    }
}
