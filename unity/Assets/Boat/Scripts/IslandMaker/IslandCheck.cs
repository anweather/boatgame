using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

// What makes an island fit to play (D26): at least one landing, a beach a boat can come in to straight from the open sea, with nothing shoaler than a boat's draft on the way until the last stretch; some land; no land running off its own grid. The island maker rolls again until a recipe passes, so every island in the world has its beach. The landings found last are held as long as what shapes the ground is the same; an island whose streets are laid is always asked anew, but while it is settled round a city that stands there already (WhileItsStreetsStand), when only works, rivers and ways change.
public sealed class Landing
{
    public float bearing, arc;
    public Vector2 shore;
}

public static class IslandCheck
{
    public const float BearingStep = 3f, MarchStep = 2f, Draft = 0.8f, LastStretch = 40f, InlandLook = 10f, HighestBeach = 2.8f, MostlyRock = 900f;

    [ThreadStatic] static LandingsHeld held;

    public static T WhileItsStreetsStand<T>(IslandShape shape, Func<T> settle)
    {
        if (!shape.StreetsLaid) return settle();
        held = new LandingsHeld { stands = shape };
        try { return settle(); }
        finally { held = null; }
    }

    public static List<Landing> Landings(IslandShape shape)
    {
        if (held != null && held.Holds(shape)) return new List<Landing>(held.found);
        var found = Landings(shape.Height, p => shape.GroundAt(p), shape.recipe.Reach, GridRows.Each);
        held = LandingsHeld.Of(shape, found, held?.stands);
        return new List<Landing>(found);
    }

    sealed class LandingsHeld
    {
        public List<Landing> found;
        public IslandShape stands;
        WeakReference<IslandShape> of;
        float[] laid;

        public static LandingsHeld Of(IslandShape shape, List<Landing> found, IslandShape stands) => shape.StreetsLaid && shape != stands ? new LandingsHeld { stands = stands } : new LandingsHeld { stands = stands, found = found, of = new WeakReference<IslandShape>(shape), laid = Laid(shape) };

        public bool Holds(IslandShape shape)
        {
            if (found == null || shape.StreetsLaid && shape != stands || !of.TryGetTarget(out var was) || was != shape) return false;
            return new ReadOnlySpan<float>(laid).SequenceEqual(Laid(shape));
        }

        static float[] Laid(IslandShape shape)
        {
            var all = new List<float> { shape.recipe.Reach, shape.works.Count, shape.rivers.Count, shape.ways.Count };
            if (shape.mark != null) all.AddRange(new[] { (float)shape.mark.kind, shape.mark.at.x, shape.mark.at.y, shape.mark.axis.x, shape.mark.axis.y, shape.mark.radius, shape.mark.height, shape.mark.ground });
            foreach (var w in shape.works) all.AddRange(new[] { (float)w.kind, w.at.x, w.at.y, w.to.x, w.to.y, w.radius, w.rim, w.level, w.depth, w.terrace, w.shore, w.terraces, w.seed >> 16, w.seed & 0xffff });
            foreach (var r in shape.rivers)
            {
                all.Add(r.plan.river.Count);
                all.Add(r.plan.falls);
                foreach (var p in r.plan.river) all.AddRange(new[] { p.at.x, p.at.y, p.bed, p.halfWidth, p.wall });
            }
            foreach (var w in shape.ways)
            {
                all.AddRange(new[] { (float)w.kind, w.laid ? 1f : 0f, w.halfWidth, w.points.Count });
                foreach (var p in w.points)
                {
                    all.Add(p.x);
                    all.Add(p.y);
                    all.Add(p.z);
                }
            }
            return all.ToArray();
        }
    }

    static void InTurn(int many, Action<int> one)
    {
        for (int k = 0; k < many; k++) one(k);
    }

    public static List<Landing> Landings(Func<Vector2, float> height, Func<Vector2, IslandGround> ground, float from) => Landings(height, ground, from, InTurn);

    static List<Landing> Landings(Func<Vector2, float> height, Func<Vector2, IslandGround> ground, float from, Action<int, Action<int>> each)
    {
        var found = new List<Landing>();
        int n = Mathf.RoundToInt(360f / BearingStep);
        var good = new bool[n];
        var shores = new Vector2[n];
        each(n, k => good[k] = Landable(height, ground, IslandShape.Compass(k * BearingStep), from, out shores[k]));
        int start = 0;
        while (start < n && good[start]) start++;
        if (start == n)
        {
            found.Add(new Landing { bearing = 0f, arc = 360f, shore = shores[0] });
            return found;
        }
        bool Good(int k) => good[((k % n) + n) % n];
        bool Bridged(int bad) => Good(bad + 1) && Good(bad + 2);
        for (int s = 0; s < n; s++)
        {
            int k = (start + s) % n;
            if (!good[k] || Good(k - 1) || (Good(k - 2) && Bridged(k - 1))) continue;
            int len = 0;
            while (len < n && (Good(k + len) || Bridged(k + len))) len++;
            if (len >= n) len = n - 1;
            int mid = (k + len / 2) % n;
            found.Add(new Landing { bearing = mid * BearingStep, arc = len * BearingStep, shore = shores[mid] });
        }
        if (found.Count == 0)
            for (int k = 0; k < n; k++)
                if (good[k])
                {
                    found.Add(new Landing { bearing = k * BearingStep, arc = 360f, shore = shores[k] });
                    break;
                }
        return found;
    }

    public static bool Landable(Func<Vector2, float> height, Func<Vector2, IslandGround> ground, Vector2 way, float from, out Vector2 shore)
    {
        shore = Vector2.zero;
        float shoalestBeforeLast = float.MinValue;
        var samples = new List<float>();
        float t = from;
        for (; t > 0f; t -= MarchStep)
        {
            float h = height(way * t);
            if (h > 0f) break;
            samples.Add(h);
        }
        if (t <= 0f) return false;
        shore = way * t;
        int last = Mathf.CeilToInt(LastStretch / MarchStep);
        for (int k = 0; k < samples.Count - last; k++) shoalestBeforeLast = Mathf.Max(shoalestBeforeLast, samples[k]);
        if (shoalestBeforeLast > -Draft) return false;
        var inland = way * (t - InlandLook);
        float up = height(inland);
        if (up > HighestBeach || up <= 0f) return false;
        var under = ground(way * (t - 2f));
        return under == IslandGround.Beach || under == IslandGround.Road;
    }

    public static List<string> Faults(IslandShape shape, IslandDraft draft)
    {
        var faults = new List<string>();
        if (Landings(shape).Count == 0) faults.Add("no landing: no beach a boat can reach from the open sea");
        if (draft.LandArea < MostlyRock) faults.Add($"too little land ({draft.LandArea:0} m2)");
        if (draft.LandAtTheEdge) faults.Add("land runs off the island's grid");
        return faults;
    }

    public static bool Fit(IslandShape shape) => Landings(shape).Count > 0 && LandEnough(shape, 97);

    static bool LandEnough(IslandShape shape, int cells)
    {
        float reach = shape.recipe.Reach, step = 2f * reach / (cells - 1);
        int land = 0, atTheEdge = 0;
        GridRows.Each(cells, j =>
        {
            int here = 0;
            for (int i = 0; i < cells && Volatile.Read(ref atTheEdge) == 0; i++)
            {
                float h = shape.Height(new Vector2(-reach + i * step, -reach + j * step), out float inland, out _);
                if (h > 0f && (i == 0 || j == 0 || i == cells - 1 || j == cells - 1)) Volatile.Write(ref atTheEdge, 1);
                if (h >= 0f || inland > 0f) here++;
            }
            Interlocked.Add(ref land, here);
        });
        return atTheEdge == 0 && land * (step * step) >= MostlyRock;
    }

    public static bool Fit(IslandShape shape, out List<string> faults)
    {
        faults = Faults(shape, new IslandDraft(shape, 97));
        return faults.Count == 0;
    }
}
