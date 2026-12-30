// The sun's path cut into stretches of an hour, and for each what of a village's shade the sun meets first in it (602, SunMeets, ShadeCells), looked for from seven ways of it, 2.5 degrees apart, and from thirteen while the sun is low and a chink a finger wide throws a long streak, the ends shared with the next: a bit a triangle, so a stretch is handed over by leaving triangles out of a list. A light that comes from nowhere on the path, the moon's most often, is in no stretch, and all of the shade is thrown. Made a stretch at a time on a worker, from the one the sun stands in.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class SunStretches
{
    public const int Count = 12;
    public const float Rises = 6f, FromTheLine = 0.1f, Off = 3f, PastItsEnd = 0.3f, AtTheLine = 2f;

    public static int WaysOf(int stretch) => stretch is < 3 or >= Count - 3 ? 13 : 7;

    sealed class Stretch
    {
        public Vector3[] ways;
        public float ends;
        public (uint[] only, int triangles)[] kept;
    }

    readonly Stretch[] stretches = new Stretch[Count];
    List<SunMeets.Part>[] levels;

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
        for (int s = 0; s < Count; s++)
        {
            var ways = new Vector3[WaysOf(s)];
            for (int k = 0; k < ways.Length; k++) ways[k] = toSun(Rises + Mathf.Clamp(s + k / (ways.Length - 1f), FromTheLine, Count - FromTheLine)).normalized;
            stretches[s] = new Stretch { ways = ways, ends = Mathf.Cos((Vector3.Angle(ways[0], ways[^1]) + (s is 0 or Count - 1 ? AtTheLine : PastItsEnd)) * Mathf.Deg2Rad) };
        }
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
        foreach (var parts in levels)
            foreach (var met in SunMeets.First(parts, stretches[s].ways, parts == levels[^1] ? null : levels[^1])) kept.Add(Bits(met));
        stretches[s].kept = kept.ToArray();
    }

    public void Made()
    {
        levels = null;
        SunMeets.LetGo();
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
        for (int s = 0; s < Count; s++)
        {
            var one = stretches[s];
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
