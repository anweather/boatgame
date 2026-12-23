using System;
using System.Collections.Generic;
using UnityEngine;

// Where a thing can stand on a ground it has never seen (S09): the ground handed read once on a metre grid, and the best place for a round of ground by how level it is and how near where it is wanted, over the height the sea reaches, off fresh water and off all that is laid already or keeps its own ground. Plain sums in a fixed order, so the same ground gives the same places.
public sealed class SpotFinder
{
    public const string Taken = "taken";
    public const float FallCosts = 3f, FarCosts = 0.06f, Banned = 2.5f, EasyGrade = 0.3f;

    public readonly ISettlementGround ground;
    readonly Dictionary<long, float> heights = new();
    readonly Dictionary<long, bool> fresh = new();
    readonly List<(Vector2 at, float round)> rounds = new();
    readonly List<(Vector2 a, Vector2 b, float half)> lanes = new();
    readonly bool marksTaken;

    public SpotFinder(ISettlementGround ground)
    {
        this.ground = ground;
        marksTaken = ground.Marks.Has(Taken);
    }

    static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

    public float Height(Vector2 p)
    {
        int x = Mathf.RoundToInt(p.x), z = Mathf.RoundToInt(p.y);
        long k = Key(x, z);
        if (!heights.TryGetValue(k, out float h)) heights[k] = h = ground.Height(x, z);
        return h;
    }

    public bool FreshWater(Vector2 p)
    {
        int x = Mathf.RoundToInt(p.x * 0.5f) * 2, z = Mathf.RoundToInt(p.y * 0.5f) * 2;
        long k = Key(x, z);
        if (!fresh.TryGetValue(k, out bool wet)) fresh[k] = wet = ground.Height(x, z) > ground.Water && (ground.Wet(x, z) || ground.Look(x, z).bed > 0.5f);
        return wet;
    }

    public Vector2[] Trail(Vector2 a, Vector2 b)
    {
        float run = (b - a).magnitude, last = Height(a);
        bool easy = true;
        for (float t = 2f; t <= run && easy; t += 2f)
        {
            var p = Vector2.Lerp(a, b, t / run);
            float h = Height(p);
            easy = Mathf.Abs(h - last) <= EasyGrade * 2f && !FreshWater(p);
            last = h;
        }
        if (easy) return null;
        var way = WayFinder.Find(p => FreshWater(p) ? -1f : Height(p), a, b, WayKind.Path, 3f);
        return way?.points.ConvertAll(p => new Vector2(p.x, p.z)).ToArray();
    }

    public void Hold(Vector2 at, float round) => rounds.Add((at, round));

    public void HoldLane(Vector2 a, Vector2 b, float half) => lanes.Add((a, b, half));

    public bool Free(Vector2 at, float round)
    {
        foreach (var r in rounds)
            if ((r.at - at).sqrMagnitude < (r.round + round) * (r.round + round)) return false;
        foreach (var (a, b, half) in lanes)
            if (HomeWay.Segment(at, a, b) < half + round) return false;
        return !marksTaken || ground.Marks.FieldAt(Taken, at.x, at.y) > round;
    }

    public bool Stands(Vector2 at, float round, float lowest, float highest, out float fall)
    {
        fall = 0f;
        float middle = Height(at), lo = middle, hi = middle;
        if (middle < lowest || middle > highest || FreshWater(at)) return false;
        for (int k = 0; k < 12; k++)
        {
            var p = at + HomeVillageSite.Compass(k * 30f) * (k % 2 == 0 ? round : round * 0.6f);
            float h = Height(p);
            if (h < lowest || k % 2 == 0 && FreshWater(p)) return false;
            lo = Mathf.Min(lo, h);
            hi = Mathf.Max(hi, h);
        }
        fall = hi - lo;
        return true;
    }

    public sealed class Want
    {
        public Vector2 wish, around;
        public float round, within, lowest, highest = 60f, mostFall, gap, from;
        public List<Vector2> banned;
        public Func<Vector2, float> also;
    }

    public bool Find(Want w, out Vector2 best)
    {
        best = default;
        float least = float.MaxValue;
        int reach = Mathf.CeilToInt(w.within);
        for (int dz = -reach; dz <= reach; dz += 2)
            for (int dx = -reach; dx <= reach; dx += 2)
            {
                var at = new Vector2(Mathf.Round(w.around.x) + dx, Mathf.Round(w.around.y) + dz);
                float out_ = (at - w.around).magnitude;
                if (out_ > w.within || out_ < w.from) continue;
                float cost = (at - w.wish).magnitude * FarCosts;
                if (cost >= least || w.banned != null && w.banned.Exists(b => (b - at).sqrMagnitude < Banned * Banned) || !Free(at, w.round + w.gap)) continue;
                if (!Stands(at, w.round, w.lowest, w.highest, out float fall) || fall > w.mostFall) continue;
                cost += fall * FallCosts;
                if (cost >= least) continue;
                if (w.also != null) cost += w.also(at);
                if (cost >= least) continue;
                least = cost;
                best = at;
            }
        return least < float.MaxValue;
    }
}
