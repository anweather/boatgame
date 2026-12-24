using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// The trails to a view in the sailing world (D36, -trails-to-views, off): on each ordinary island that has one (ViewTrails, fixed with its planting) its start, its stop, the stumps, the seat and what is seen from there are made on a low worker as the island is raised and drawn as any small place is (SmallPlaceShown); the near isle's are part of its village. Somebody of the crew who keeps by a seat Stays seconds has what it gives away drawn on the crew's chart (PlacesTold.Seen). With the switch off none of this is begun.
public sealed class TrailsInWorld : MonoBehaviour
{
    public const float LookEvery = 0.5f, Within = 2.6f, Stays = 3f;
    public const int SightMost = 24000;

    sealed class Isle
    {
        public ViewTrail trail;
        public RaisedIsland raised;
        public Task<SmallPlace> making;
        public SmallPlaceShown shown;
        public float stayed;
        public bool seen;
    }

    readonly Dictionary<RaisedIsland, Isle> isles = new();
    readonly List<RaisedIsland> gone = new();
    float nextLook, nearStayed;
    bool nearSeen;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!TrailsToViews.On) return;
        var go = new GameObject("Trails to a view");
        DontDestroyOnLoad(go);
        go.AddComponent<TrailsInWorld>();
        Debug.Log("TRAILS lead to a view");
    }

    void Update()
    {
        using var cost = Cost.Of("TrailsInWorld.Update");
        var raised = Islands.Instance;
        if (raised == null) return;
        foreach (var isle in isles.Values)
        {
            Made(isle);
            if (isle.shown != null) isle.shown.ShowAll(raised.ShowsNear(isle.raised.plan));
        }
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LookEvery);
        Look(raised);
    }

    void Look(Islands raised)
    {
        gone.Clear();
        foreach (var b in isles.Keys)
            if (b.root == null || !Holds(raised, b)) gone.Add(b);
        foreach (var b in gone)
        {
            if (isles[b].shown != null) Destroy(isles[b].shown.gameObject);
            isles.Remove(b);
        }
        foreach (var b in raised.Raised)
        {
            if (b.root == null || b.plan.planted == null || isles.ContainsKey(b) || ViewTrails.On(b.plan) is not { } trail) continue;
            var plan = b.plan;
            isles[b] = new Isle { trail = trail, raised = b, making = LowWork.OutOfSight(() => TrailLaid.Place(trail, p => plan.made.Shape(p, out _, out _, out _), SightMost)) };
        }
        foreach (var isle in isles.Values)
        {
            var t = isle.trail;
            Watch(isle.raised.plan.centre + t.seat, isle.raised.plan.centre + t.at, TrailLaid.SeenAs(t.goal), ref isle.stayed, ref isle.seen);
        }
        if (!NearIsleLaid.On) return;
        var site = NearIsle.Isle.site;
        Watch(IslandPlan.NearIsleCentre + site.ToIsland(NearIsleTrail.Seat), IslandPlan.NearIsleCentre + site.ToIsland(NearIsleTrail.RaftAt), SeenFar.Mast, ref nearStayed, ref nearSeen);
    }

    static bool Holds(Islands raised, RaisedIsland which)
    {
        foreach (var b in raised.Raised)
            if (b == which) return true;
        return false;
    }

    static void Watch(Vector2 seat, Vector2 at, SeenFar what, ref float stayed, ref bool seen)
    {
        if (seen) return;
        bool by = Camera.main != null && By(Camera.main.transform.position, seat);
        if (!by)
            foreach (var c in Crews.Shared)
                if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && By(c.Eyes, seat)) by = true;
        stayed = by ? stayed + LookEvery : 0f;
        if (stayed < Stays) return;
        seen = true;
        PlacesTold.Seen?.Invoke(World.Of(at), what);
    }

    static bool By(Vector3 eye, Vector2 seat) => World.Distance(new Vector2(eye.x, eye.z), seat) < Within;

    void Made(Isle isle)
    {
        if (isle.making == null || !isle.making.IsCompleted) return;
        var done = isle.making;
        isle.making = null;
        if (done.IsFaulted)
        {
            Debug.LogException(done.Exception);
            return;
        }
        var go = new GameObject("Trail to a view");
        go.transform.SetParent(transform, false);
        var centre = isle.raised.plan.centre;
        go.transform.position = new Vector3(centre.x, 0f, centre.y);
        isle.shown = go.AddComponent<SmallPlaceShown>();
        isle.shown.Begin(done.Result, () => SkyInScene.Handed is { Here: true } sky ? sky.HourAt(GameClock.World, centre) : 12f);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "TRAIL {0}", isle.trail.Line()));
    }
}
