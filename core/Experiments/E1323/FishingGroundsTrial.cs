using System;
using System.Collections.Generic;
using UnityEngine;

// FishingGrounds as it is, with one change for experiment #1323: in the open sea each kind's share is scaled by the gathering where the square lies (near a stream's edge, off an island's down-current end, past a channel current's outflow), times one scale that keeps the open sea's count of fishing grounds as it was. The square's place, depth and kind order are the game's, kept per square, so only the keep-or-not changes when the scale does.
public sealed class FishingGroundsTrial
{
    sealed class Site
    {
        public int id;
        public Vector2 at, edgeAt;
        public float depth, edgeDepth, gather;
        public bool edge, open;
        public List<LineFishKind> kinds;
    }

    public readonly int seed;
    public readonly IFishingWater water;
    public readonly FishingGrounds plain;
    readonly Func<Vector2, float> gatherAt;
    readonly IReadOnlyList<string> openFish;
    readonly Dictionary<long, Site> sites = new();
    readonly Dictionary<IReadOnlyList<string>, List<LineFishKind>> kindsOf = new();
    public float scale = 1f;

    public FishingGroundsTrial(int seed, IFishingWater water, IReadOnlyList<string> openFish, Func<Vector2, float> gatherAt)
    {
        this.seed = seed;
        this.water = water;
        this.openFish = openFish;
        this.gatherAt = gatherAt;
        plain = new FishingGrounds(seed, water);
    }

    bool OpenSea(IReadOnlyList<string> names)
    {
        if (names.Count != openFish.Count) return false;
        for (int k = 0; k < names.Count; k++)
            if (names[k] != openFish[k]) return false;
        return true;
    }

    Site SiteOf(int i, int j)
    {
        long key = ((long)i << 32) ^ (uint)j;
        if (sites.TryGetValue(key, out var s)) return s;
        sites[key] = s = MakeSite(i, j);
        return s;
    }

    Site MakeSite(int i, int j)
    {
        const float cell = FishingGrounds.Cell;
        int id = FishingGrounds.CellId(i, j);
        var at = new Vector2((i + 0.2f + 0.6f * Seeded.Unit(seed, id, 1)) * cell, (j + 0.2f + 0.6f * Seeded.Unit(seed, id, 2)) * cell);
        float depth = plain.Depth(at);
        if (depth <= 0.5f) return null;
        var names = water.Fish(at);
        if (names == null || names.Count == 0) return null;
        if (!kindsOf.TryGetValue(names, out var kinds)) kindsOf[names] = kinds = LineFishKind.OnALine(names);
        if (kinds.Count == 0) return null;
        bool edge = EdgeNear(at, out var edgeAt);
        bool open = OpenSea(names);
        return new Site { id = id, at = at, depth = depth, edge = edge, edgeAt = edgeAt, edgeDepth = plain.Depth(edgeAt), kinds = kinds, open = open, gather = open ? gatherAt(at) : 1f };
    }

    public bool IsOpen(int i, int j) => SiteOf(i, j) is { open: true };

    public LineShoal In(int i, int j)
    {
        var s = SiteOf(i, j);
        if (s == null) return null;
        float weight = s.open ? scale * s.gather : 1f;
        int first = (int)(Seeded.Unit(seed, s.id, 3) * s.kinds.Count);
        for (int n = 0; n < s.kinds.Count; n++)
        {
            var kind = s.kinds[(first + n) % s.kinds.Count];
            var where = kind.ways.edge ? s.edgeAt : s.at;
            float d = kind.ways.edge ? s.edgeDepth : s.depth;
            if (!kind.Suits(d, s.edge)) continue;
            if (Seeded.Unit(seed, s.id, 10 + Array.IndexOf(LineFishKind.All, kind)) >= kind.ways.share * weight) continue;
            return new LineShoal { id = s.id, seed = seed, kind = kind, at = where, radius = kind.ways.radius, bed = d };
        }
        return null;
    }

    bool EdgeNear(Vector2 at, out Vector2 edge)
    {
        edge = at;
        for (float r = 0f; r <= FishingGrounds.Cell * 0.5f; r += 8f)
        {
            int around = r == 0f ? 1 : 8;
            for (int k = 0; k < around; k++)
            {
                float a = k * Mathf.PI * 0.25f;
                var p = at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
                if (!plain.DropOff(p)) continue;
                edge = p;
                return true;
            }
        }
        return false;
    }
}
