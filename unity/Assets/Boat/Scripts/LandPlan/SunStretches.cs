// The sun's path cut into stretches of an hour, and for each what of a village's shade the sun meets first in it (602, SunMeets, ShadeCells), looked for from seven ways of it, 2.5 degrees apart, and from thirteen while the sun is low and a chink a finger wide throws a long streak, the ends shared with the next: a bit a triangle, so a stretch is handed over by leaving triangles out of a list. Made a stretch at a time on a worker, from the one the sun stands in. The moon goes by another path every night, but by a great circle through east and west as the sun does, so from where it stands its next hour is known (614, Ahead): looked for once the light is there, and the one after before it is needed; the shapes are kept for that in a quarter of their room (Packed). A light in no stretch yet has all of the shade thrown.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class SunStretches
{
    public const int Count = 12;
    public const float Rises = 6f, FromTheLine = 0.1f, Off = 1.7f, PastItsEnd = 0.3f, AtTheLine = 2f;
    public const float MoonFrom = 0.05f, MoonStep = 2.5f, MoonStepLow = 1.25f, LowUnder = 0.7f, AheadBy = 5f;
    const int MoonsKept = 2;

    public static int WaysOf(int stretch) => stretch is < 3 or >= Count - 3 ? 13 : 7;

    sealed class Stretch
    {
        public Vector3[] ways;
        public float ends;
        public (uint[] only, int triangles)[] kept;
    }

    readonly List<Stretch> stretches = new();
    readonly Vector3 east;
    List<SunMeets.Part>[] levels;
    Packed[][] packed;

    public SunStretches(IReadOnlyList<ShadeCells.Cell> cells, Func<float, Vector3> toSun)
    {
        levels = new List<SunMeets.Part>[ShadeCells.From.Length + 1];
        for (int l = 0; l < levels.Length; l++)
        {
            levels[l] = new List<SunMeets.Part>(cells.Count * 2);
            for (int c = 0; c < cells.Count; c++)
            {
                var shape = cells[c].shapes[l];
                levels[l].Add(new SunMeets.Part(shape.at, shape.ways, shape.tris, c));
                levels[l].Add(new SunMeets.Part(shape.at, shape.ways, shape.sheets, c));
            }
        }
        east = toSun(Rises).normalized;
        for (int s = 0; s < Count; s++)
        {
            var ways = new Vector3[WaysOf(s)];
            for (int k = 0; k < ways.Length; k++) ways[k] = toSun(Rises + Mathf.Clamp(s + k / (ways.Length - 1f), FromTheLine, Count - FromTheLine)).normalized;
            stretches.Add(Over(ways, s is 0 or Count - 1 ? AtTheLine : PastItsEnd));
        }
    }

    static Stretch Over(Vector3[] ways, float past) => new() { ways = ways, ends = Mathf.Cos((Vector3.Angle(ways[0], ways[^1]) + past) * Mathf.Deg2Rad) };

    public int Ahead(Vector3 toLight)
    {
        if (toLight.y < MoonFrom) return -1;
        int now = Of(toLight), last = stretches.Count - 1;
        if (now >= 0 && (now < Count || now < last || Vector3.Angle(toLight, stretches[now].ways[^1]) > AheadBy)) return -1;
        var from = now < 0 ? toLight.normalized : stretches[now].ways[^1];
        var on = (from * Vector3.Dot(east, from) - east).normalized;
        float step = from.y < LowUnder ? MoonStepLow : MoonStep;
        var ways = new Vector3[Mathf.RoundToInt(15f / step) + 1];
        for (int k = 0; k < ways.Length; k++) ways[k] = from * Mathf.Cos(k * step * Mathf.Deg2Rad) + on * Mathf.Sin(k * step * Mathf.Deg2Rad);
        stretches.Add(Over(ways, PastItsEnd));
        for (int s = Count; s < stretches.Count - MoonsKept; s++) stretches[s] = null;
        return stretches.Count - 1;
    }

    public static bool Has(uint[] only, int triangle) => (only[triangle >> 5] >> (triangle & 31) & 1u) != 0u;

    public int Next(Vector3 toLight)
    {
        int best = -1;
        float nearest = float.MinValue;
        for (int s = 0; s < Count; s++)
        {
            if (stretches[s].kept != null) continue;
            float near = Vector3.Dot(stretches[s].ways[0] + stretches[s].ways[^1], toLight);
            if (near <= nearest) continue;
            nearest = near;
            best = s;
        }
        return best;
    }

    public void Make(int s)
    {
        var kept = new List<(uint[], int)>();
        var one = stretches[s];
        var from = levels ?? Array.ConvertAll(packed, of => new List<SunMeets.Part>(Array.ConvertAll(of, part => part.Whole())));
        foreach (var parts in from)
            foreach (var met in SunMeets.First(parts, one.ways, parts == from[^1] ? null : from[^1])) kept.Add(Bits(met));
        one.kept = kept.ToArray();
    }

    public IEnumerable<Vector3[]> Ways => stretches.GetRange(0, Count).ConvertAll(s => s.ways);

    public IReadOnlyList<IReadOnlyList<SunMeets.Part>> Throwing => levels;

    public (uint[] only, int triangles)[] Told(int stretch) => stretches[stretch].kept;

    public void Taken((uint[] only, int triangles)[][] known)
    {
        for (int s = 0; s < Count; s++) stretches[s].kept = known[s];
    }

    public void Made()
    {
        packed ??= Array.ConvertAll(levels, parts => parts.ConvertAll(part => new Packed(part)).ToArray());
        levels = null;
        SunMeets.LetGo();
    }

    readonly struct Packed
    {
        readonly Vector3 lo, each;
        readonly ushort[] at;
        readonly uint[] open;
        readonly ushort[] few;
        readonly int[] many;
        readonly int square;

        public Packed(SunMeets.Part of)
        {
            square = of.square;
            var own = LandLevels.Own(of.tris, of.at.Length);
            bool fits = own.corners.Length <= ushort.MaxValue;
            few = fits ? Array.ConvertAll(own.tris, v => (ushort)v) : null;
            many = fits ? null : own.tris;
            Vector3 low = Vector3.one * float.MaxValue, high = Vector3.one * float.MinValue;
            foreach (int v in own.corners) (low, high) = (Vector3.Min(low, of.at[v]), Vector3.Max(high, of.at[v]));
            lo = low;
            each = own.corners.Length == 0 ? Vector3.zero : (high - low) / ushort.MaxValue;
            at = new ushort[own.corners.Length * 3];
            open = new uint[(own.corners.Length + 31) / 32];
            for (int c = 0; c < own.corners.Length; c++)
            {
                int v = own.corners[c];
                for (int k = 0; k < 3; k++) at[c * 3 + k] = each[k] <= 0f ? (ushort)0 : (ushort)Mathf.Clamp(Mathf.RoundToInt((of.at[v][k] - low[k]) / each[k]), 0, ushort.MaxValue);
                if (of.ways[v] == Vector3.zero) open[c >> 5] |= 1u << (c & 31);
            }
        }

        public SunMeets.Part Whole()
        {
            var stood = new Vector3[at.Length / 3];
            var ways = new Vector3[stood.Length];
            for (int v = 0; v < stood.Length; v++)
            {
                stood[v] = lo + new Vector3(at[v * 3] * each.x, at[v * 3 + 1] * each.y, at[v * 3 + 2] * each.z);
                ways[v] = Has(open, v) ? Vector3.zero : Vector3.up;
            }
            return new SunMeets.Part(stood, ways, many ?? Array.ConvertAll(few, v => (int)v), square);
        }
    }

    static (uint[], int) Bits(bool[] met)
    {
        var bits = new uint[(met.Length + 31) / 32];
        int many = 0;
        for (int t = 0; t < met.Length; t++)
        {
            if (!met[t]) continue;
            bits[t >> 5] |= 1u << (t & 31);
            many++;
        }
        return (bits, many);
    }

    public int Of(Vector3 toLight)
    {
        int best = -1;
        float nearest = float.MinValue;
        for (int s = 0; s < stretches.Count; s++)
        {
            var one = stretches[s];
            if (one == null) continue;
            float near = Vector3.Dot(one.ways[0] + one.ways[^1], toLight);
            if (one.kept == null || near <= nearest || !Holds(one, toLight)) continue;
            nearest = near;
            best = s;
        }
        return best;
    }

    static bool Holds(Stretch one, Vector3 toLight)
    {
        if (Vector3.Dot(one.ways[0], toLight) < one.ends || Vector3.Dot(one.ways[^1], toLight) < one.ends) return false;
        float near = Mathf.Cos(Off * Mathf.Deg2Rad);
        return Array.Exists(one.ways, way => Vector3.Dot(way, toLight) >= near);
    }

    public (uint[] only, int triangles) Kept(int stretch, int cells, int level, int cell, bool sheets) => stretch < 0 ? (null, 0) : stretches[stretch].kept[(level * cells + cell) * 2 + (sheets ? 1 : 0)];
}
