using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The crown's pinnacles (CrownRock) as a solid, how far inside the rock or out in the air any place lies, so that the peak's own rock (PeakRock) takes them in and the game raises, streams and draws the wall and what stands on it as one stone: each stack's tops on a grid and its sides by the way round and the height, worked out once; and where on them people walk. The crown's own metres.
public static class CrownSolid
{
    public const float Grain = 0.3f, Across = 0.5f, Tall = 0.5f, Past = 3f, Cell = 4f, Nothing = -1000f;

    sealed class Stack
    {
        public readonly CrownStack of;
        public readonly float reach;
        readonly float highest;
        readonly int wide, columns, rows;
        readonly float[] tops, sides;
        readonly Vector2 from;

        public Stack(CrownPlan plan, CrownStack of)
        {
            this.of = of;
            float half = of.round * of.stretch * 1.15f + 1f;
            wide = Mathf.CeilToInt(2f * half / Grain) + 2;
            from = of.at - Vector2.one * half;
            tops = new float[wide * wide];
            LowWork.For(0, wide, j =>
            {
                for (int i = 0; i < wide; i++)
                {
                    var off = from + new Vector2(i, j) * Grain - of.at;
                    float far = off.magnitude;
                    var way = far > 1e-3f ? off / far : Vector2.up;
                    tops[j * wide + i] = PeakCrown.TopOf(plan, of, of.at + way * Mathf.Min(far, of.Rim(way) - 0.05f));
                }
            });
            highest = tops.Max();
            columns = Mathf.CeilToInt(2f * Mathf.PI * of.round * Mathf.Sqrt(of.stretch) / Across);
            rows = Mathf.CeilToInt((highest - CrownRock.Foot) / Tall) + 1;
            sides = new float[(columns + 1) * (rows + 1)];
            var ways = Enumerable.Range(0, columns).Select(i => of.Way(360f * i / columns)).ToArray();
            var edge = ways.Select(w => Top(of.at + w * (of.Rim(w) - 0.05f))).ToArray();
            int beside = Mathf.CeilToInt(8.6f / Across);
            var cuts = plan.cuts[of.name];
            LowWork.For(0, columns, i =>
            {
                float nominal = float.MinValue, rim = of.Rim(ways[i]) - 0.05f;
                for (int k = -beside; k <= beside; k++) nominal = Mathf.Max(nominal, edge[(i + k + columns) % columns]);
                for (int j = 0; j <= rows; j++)
                {
                    float level = CrownRock.Foot + j * Tall;
                    sides[j * (columns + 1) + i] = CrownRock.Cut(of, ways[i], level, level >= edge[i] ? rim : CrownRock.SideAt(of, ways[i], nominal - level, level), cuts);
                }
            });
            for (int j = 0; j <= rows; j++) sides[j * (columns + 1) + columns] = sides[j * (columns + 1)];
            reach = sides.Max() + Past;
        }

        public float Top(Vector2 at)
        {
            float u = Mathf.Clamp((at.x - from.x) / Grain, 0f, wide - 1.001f), v = Mathf.Clamp((at.y - from.y) / Grain, 0f, wide - 1.001f);
            int i = (int)u, j = (int)v, k = j * wide + i;
            return Mathf.Lerp(Mathf.Lerp(tops[k], tops[k + 1], u - i), Mathf.Lerp(tops[k + wide], tops[k + wide + 1], u - i), v - j);
        }

        public float Side(Vector2 off, float level)
        {
            float a = Mathf.Atan2(off.x, off.y) / (2f * Mathf.PI), u = (a < 0f ? a + 1f : a) * columns, v = Mathf.Clamp((level - CrownRock.Foot) / Tall, 0f, rows - 0.001f);
            int i = Mathf.Min((int)u, columns - 1), j = (int)v, k = j * (columns + 1) + i;
            return Mathf.Lerp(Mathf.Lerp(sides[k], sides[k + 1], u - i), Mathf.Lerp(sides[k + columns + 1], sides[k + columns + 2], u - i), v - j);
        }

        public float Rock(Vector3 p, float least)
        {
            if (highest - p.y <= least) return least;
            var off = new Vector2(p.x - of.at.x, p.z - of.at.y);
            float far = off.magnitude;
            if (reach - Past - far <= least) return least;
            if (far > reach) return reach - Past - far;
            float under = Top(new Vector2(p.x, p.z)) - p.y;
            return under <= least ? least : Mathf.Max(least, Mathf.Min(under, Side(off, p.y) - far));
        }
    }

    static readonly Lazy<Stack[]> stacks = new(() => PeakCrown.Plan.stacks.Select(s => new Stack(PeakCrown.Plan, s)).ToArray());

    public static float Rock(Vector3 p)
    {
        if (p.y < CrownRock.Foot || p.x < 160f || p.x > 480f || p.z < 100f || p.z > 460f) return Nothing;
        float rock = Nothing;
        foreach (var s in stacks.Value) rock = s.Rock(p, rock);
        return rock;
    }

    public static bool On(Vector3 p)
    {
        if (p.y < 0f || p.x < 160f || p.x > 480f || p.z < 100f || p.z > 460f) return false;
        var at = new Vector2(p.x, p.z);
        foreach (var s in stacks.Value)
            if ((at - s.of.at).magnitude < s.reach && Mathf.Abs(s.Top(at) - p.y) < 1.5f) return true;
        return false;
    }

    public static IEnumerable<(string name, Vector3[] line, float half)> Ways()
    {
        var p = PeakCrown.Plan;
        foreach (var w in p.ways)
        {
            var h = w.door ? p.houses.First(x => w.name == $"to {x.name}") : null;
            var within = h == null ? default : h.Door - h.front * (h.kit == PeakKit.Watch ? 1.9f : 1.15f);
            yield return (w.name, h == null ? w.line : w.line.Append(new Vector3(within.x, h.floor + (h.kit == PeakKit.Watch ? 0.31f : PeakKit.FloorTop), within.y)).ToArray(), w.half);
        }
        foreach (var b in p.bridges) yield return (b.name, Enumerable.Range(0, 25).Select(k => b.At(k / 24f)).ToArray(), b.half);
        foreach (var s in p.stairs) yield return (s.name, Enumerable.Range(0, 97).Select(k => s.At(k / 96f)).ToArray(), s.wide * 0.5f);
    }

    const float Widest = 14f;

    static readonly Lazy<Dictionary<(int, int), List<(Vector3 a, Vector3 b, float half)>>> trodden = new(() =>
    {
        var by = new Dictionary<(int, int), List<(Vector3 a, Vector3 b, float half)>>();
        void Tread(Vector3 a, Vector3 b, float half)
        {
            Vector3 lo = Vector3.Min(a, b) - Vector3.one * Widest * 0.5f, hi = Vector3.Max(a, b) + Vector3.one * Widest * 0.5f;
            for (int i = Mathf.FloorToInt(lo.x / Cell); i <= Mathf.FloorToInt(hi.x / Cell); i++)
                for (int j = Mathf.FloorToInt(lo.z / Cell); j <= Mathf.FloorToInt(hi.z / Cell); j++)
                {
                    if (!by.TryGetValue((i, j), out var some)) by[(i, j)] = some = new();
                    some.Add((a, b, half));
                }
        }
        foreach (var (_, line, half) in Ways())
            for (int i = 1; i < line.Length; i++) Tread(line[i - 1], line[i], half);
        foreach (var h in PeakCrown.Plan.houses)
        {
            var at = new Vector3(h.at.x, h.floor, h.at.y);
            Tread(at, at + Vector3.right * 0.01f, Mathf.Min(2.6f, Mathf.Max(h.wide, h.deep) * 0.5f));
        }
        return by;
    });

    public static bool Walked(Vector3 p, float outTo, float under, float over)
    {
        if (!trodden.Value.TryGetValue((Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.z / Cell)), out var near)) return false;
        foreach (var (a, b, half) in near)
        {
            float dx = b.x - a.x, dz = b.z - a.z, t = Mathf.Clamp01(((p.x - a.x) * dx + (p.z - a.z) * dz) / Mathf.Max(1e-6f, dx * dx + dz * dz)), ex = a.x + dx * t - p.x, ez = a.z + dz * t - p.z, up = p.y - Mathf.Lerp(a.y, b.y, t);
            if (up > -under && up < over && ex * ex + ez * ez < (half + outTo) * (half + outTo)) return true;
        }
        return false;
    }
}
