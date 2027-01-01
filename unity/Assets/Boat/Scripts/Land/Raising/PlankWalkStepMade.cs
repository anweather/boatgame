using System.Collections.Generic;
using UnityEngine;

// A plank walk on an island that has one (703, -plank-walks), the half the core holds: laid on the island's rock as that is worked out (BrokenCliffsStep, PlankHewn), its boards, beams, chain and bell and the hewn stair up to it as pieces in three forms, and what one stands on, made on a worker once the rock stands; an island without one makes nothing.
public sealed partial class PlankWalkStep : RaisingStep
{
    public sealed partial class Made
    {
        public PlankHewn hewn;
        public PlankPieces[] near, middle;
        public PlankPieces far;
        public Vector3[] middles;
        public PlankSolid solid;
        public Vector3 bell, rope;
        public List<Vector3> chain;
        public Color rock;
    }

    public const float DrawnWithin = 3200f, NearWithin = 34f, MiddleWithin = 150f, StepsWithin = 260f;
    public const float ChainEvery = 0.2f;

    public override int MakeOrder => 27;
    public override int RaiseOrder => 57;
    public override int DrawRound => 1;

    public static IRockHewn Hewn(RaisedIsland island)
    {
        if (PlankPlaces.Of(island.plan, island.worldSeed) is not { } place) return null;
        return island.Of<Made>().hewn = new PlankHewn(place);
    }

    public override void Make(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.hewn?.walk is not { } walk) return;
        var stair = g.hewn.stair;
        g.rock = island.Of<BrokenCliffsStep.Made>().look.old;
        int n = PlankShape.Stretches(walk);
        (g.near, g.middle, g.middles) = (new PlankPieces[n + PlankShape.Flights], new PlankPieces[n + PlankShape.Flights], new Vector3[n + PlankShape.Flights]);
        for (int k = 0; k < n; k++)
        {
            (g.near[k], g.middle[k]) = (PlankShape.Near(walk, k), PlankShape.Middle(walk, k));
            float along = Mathf.Min((k + 0.5f) * PlankShape.Stretch, walk.length);
            g.middles[k] = walk.line.Place(along, walk.Up(along), walk.Outer(along));
        }
        var flights = PlankShape.Stair(stair);
        for (int k = 0; k < flights.Length; k++)
        {
            float along = stair.from * (1f - (k + 0.5f) / flights.Length);
            (g.near[n + k], g.middle[n + k], g.middles[n + k]) = (flights[k], PlankShape.StairFarther(stair, k), walk.line.Place(along, stair.Up(along), stair.Outer(along)));
        }
        g.far = PlankShape.Far(walk);
        g.solid = new PlankSolid(walk, stair);
        if (island.Of<BrokenCliffsStep.Made>().rock is IslandCliffs cliffs)
        {
            var known = new Dictionary<(int, int, int, int), float>();
            foreach (var p in g.near) Shade(p, cliffs.open, known);
            foreach (var p in g.middle) Shade(p, cliffs.open, known);
        }
        g.bell = walk.bell;
        g.rope = PlankShape.RopeEnd(walk);
        g.chain = Chain(walk);
    }

    const float ShadeEvery = 0.4f;

    static void Shade(PlankPieces p, CliffOpen open, Dictionary<(int, int, int, int), float> known)
    {
        var eye = new CliffOpen.Eye();
        for (int k = 0; k < p.at.Count; k++)
        {
            Vector3 a = p.at[k], n = p.normal[k];
            int faces = Mathf.Abs(n.y) > 0.7f ? n.y > 0f ? 0 : 1 : (Mathf.Abs(n.x) > Mathf.Abs(n.z) ? 2 : 4) + ((Mathf.Abs(n.x) > Mathf.Abs(n.z) ? n.x : n.z) > 0f ? 0 : 1);
            var key = (Mathf.FloorToInt(a.x / ShadeEvery), Mathf.FloorToInt(a.y / ShadeEvery), Mathf.FloorToInt(a.z / ShadeEvery), faces);
            if (!known.TryGetValue(key, out float lies)) known[key] = lies = open.At(a, n, eye);
            var more = p.more[k];
            more.w = lies;
            p.more[k] = more;
        }
    }

    static List<Vector3> Chain(PlankWalk walk)
    {
        var all = new List<Vector3>();
        for (int k = 0; k + 1 < walk.pins.Count; k++)
        {
            int parts = Mathf.Max(1, Mathf.CeilToInt((walk.pins[k + 1].along - walk.pins[k].along) / ChainEvery));
            for (int n = 0; n < parts; n++) all.Add(walk.ChainAt(k, n / (float)parts));
        }
        return all;
    }

    public static Vector3 OnTheChain(List<Vector3> chain, Vector3 from)
    {
        var best = Vector3.one * float.MaxValue;
        float least = float.MaxValue;
        for (int k = 0; k + 1 < chain.Count; k++)
        {
            Vector3 a = chain[k], way = chain[k + 1] - a;
            var p = a + way * Mathf.Clamp01(Vector3.Dot(from - a, way) / Mathf.Max(way.sqrMagnitude, 1e-6f));
            float d = (p - from).sqrMagnitude;
            if (d < least) (least, best) = (d, p);
        }
        return best;
    }
}
