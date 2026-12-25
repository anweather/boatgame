// The one good rock (#1759): a block cut and broken by our own breaking rock (RockTree, WornRock, RockSkin of #1661), ten times its size while it is made, its sides unlike one another: a flat slab above, a long bent ridge below, a corner broken off in steps at one end, the beds showing at the other, a leaning face and a hacked one along its length. Then three coarser forms of it. Every length here is in the rock's own metres, about 3.4 by 2 by 2.3.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class RockForm
{
    public Vector3[] at, ways;
    public int[] tris;
    public float[] open;
    public int Triangles => tris.Length / 3;
}

public sealed class OneRock
{
    public const float Ten = 10f;
    public static readonly int[] Fineness = { 1600, 420, 140, 56 };

    static readonly float[] Steps = { 0.55f, 0.8f, 1.4f, 2.2f };

    public readonly RockForm[] forms;
    public readonly Vector3[] within;
    public readonly float volume, round;
    public readonly int blocks, broken;

    static readonly RockKind Kind = new()
    {
        name = "one rock", hardLeast = 2.6f, hardMost = 7.5f, softLeast = 0.5f, softMost = 1.1f, hard = 0.95f, soft = 0.3f, tilt = 4f, tiltFrom = 60f,
        strikes = new[] { 12f, 81f, 131f }, lean = new[] { 9f, -7f, 5f }, apart = new[] { 7.5f, 9f, 16f }, masterApart = 22f, acrossApart = 9f, bedShare = 0.5f, leastPiece = 1.1f, stray = 8f, uneven = 1.1f,
        holds = 1f, breaks = 0.5f, rubs = 0.68f, rough = 0.9f,
    };

    readonly struct Side
    {
        public readonly Vector3 n;
        public readonly float d;

        public Side(float x, float y, float z, float d)
        {
            n = new Vector3(x, y, z).normalized;
            this.d = d;
        }
    }

    readonly struct Spec
    {
        public readonly Side[] sides;
        public readonly (Side a, Side b)[] steps;

        public Spec(Side[] sides, (Side a, Side b)[] steps)
        {
            this.sides = sides;
            this.steps = steps;
        }
    }

    static readonly Spec[] Rocks =
    {
        new(new Side[]
        {
            new(0.24f, 1f, -0.12f, 8.4f),
            new(-0.45f, 0.86f, 0.3f, 12.6f),
            new(0.08f, -0.66f, 0.75f, 9.4f),
            new(-0.1f, -0.7f, -0.72f, 8.4f),
            new(0.94f, 0.22f, 0.26f, 15.8f),
            new(0.62f, -0.18f, -0.76f, 14f),
            new(0.72f, 0.5f, 0.48f, 14.4f),
            new(-0.98f, 0.1f, -0.16f, 16.6f),
            new(0.1f, 0.16f, 0.98f, 10.6f),
            new(-0.52f, -0.1f, 0.85f, 14.4f),
            new(-0.12f, 0.3f, -0.95f, 11f),
        }, new[]
        {
            (new Side(0.95f, 0.1f, 0.28f, 8.2f), new Side(-0.06f, 1f, 0.08f, 2.4f)),
            (new Side(0.9f, 0.08f, 0.42f, 12.2f), new Side(-0.04f, 1f, 0.03f, -2.8f)),
            (new Side(0.5f, 0.1f, 0.86f, 9.6f), new Side(-0.05f, 1f, 0.12f, 0.2f)),
            (new Side(-0.97f, 0.12f, 0.2f, 13.4f), new Side(0.05f, 1f, -0.06f, 1.6f)),
            (new Side(-0.98f, -0.05f, -0.16f, 11.8f), new Side(0.03f, 1f, -0.05f, 5.4f)),
            (new Side(-0.95f, 0.02f, 0.3f, 14.6f), new Side(-0.06f, -1f, 0.04f, 3.2f)),
            (new Side(0.1f, -0.08f, -1f, 7.6f), new Side(0.98f, 0.05f, 0.1f, 1.5f)),
            (new Side(-0.1f, -0.98f, 0.1f, 7.2f), new Side(-0.9f, 0.1f, -0.4f, 4.5f)),
        }),
        new(new Side[]
        {
            new(0.2f, 1f, 0.12f, 7.4f),
            new(-0.3f, 0.9f, -0.42f, 9f),
            new(0.02f, -1f, 0.08f, 7.4f),
            new(0.7f, -0.6f, 0.35f, 13f),
            new(1f, 0.08f, -0.1f, 13f),
            new(0.5f, 0.3f, 0.82f, 13f),
            new(-0.86f, 0.4f, 0.3f, 13.6f),
            new(-0.78f, -0.3f, -0.55f, 14f),
            new(0.02f, 0.1f, 1f, 12.4f),
            new(0.25f, -0.05f, -0.97f, 13f),
        }, new[]
        {
            (new Side(0.2f, 0.1f, 0.97f, 8.4f), new Side(0.06f, 1f, 0.02f, 1.2f)),
            (new Side(0.96f, 0.1f, 0.2f, 8.8f), new Side(0.02f, -1f, 0.1f, 1.4f)),
            (new Side(-0.9f, 0.12f, 0.4f, 9.4f), new Side(-0.05f, 1f, 0.06f, 3f)),
        }),
    };

    public static int Many => Rocks.Length;

    public OneRock(int which = 0, int seed = 1759)
    {
        var spec = Rocks[which];
        float Whole(Vector3 p)
        {
            float f = -1e9f;
            foreach (var s in spec.sides) f = Shaping.Most(f, Vector3.Dot(s.n, p) - s.d, 0.7f);
            foreach (var (a, b) in spec.steps) f = Shaping.Most(f, Mathf.Min(Vector3.Dot(a.n, p) - a.d, Vector3.Dot(b.n, p) - b.d), 0.25f);
            return f + 0.35f * RockNoise.At(p.x / 7f + 0.3f * p.y, p.z / 7f - 0.2f * p.y, seed);
        }
        Vector3 lo = new(-24f, -18f, -18f), hi = new(24f, 18f, 18f);
        var tree = new RockTree(Kind, seed + which, lo, hi, 20f, Whole);
        var worn = new WornRock(tree, Whole, 0.7f, 0.5f);
        blocks = tree.leaves.Count;
        broken = spec.steps.Length;
        BrokenBody fine = new(tree, null, worn.Wall), plain = new(null, null, Whole);
        forms = Fineness.Select((most, k) =>
        {
            var skin = new RockSkin(k < 2 ? fine : plain).Made(lo, hi, Steps[k]);
            var (at, tris) = Largest(skin.at, skin.tris);
            for (int v = 0; v < at.Count; v++) at[v] /= Ten;
            var (p, t) = FewerFaces.To(at.ToArray(), tris.ToArray(), most);
            return Formed(p, t);
        }).ToArray();
        within = Inside(forms[0], 640, out volume);
        round = forms[0].at.Max(p => p.magnitude);
    }

    static (List<Vector3>, List<int>) Largest(List<Vector3> at, List<int> tris)
    {
        var up = Enumerable.Range(0, at.Count).ToArray();
        int Root(int k)
        {
            while (up[k] != k) k = up[k] = up[up[k]];
            return k;
        }
        for (int k = 0; k < tris.Count; k += 3)
        {
            up[Root(tris[k + 1])] = Root(tris[k]);
            up[Root(tris[k + 2])] = Root(tris[k]);
        }
        int best = Enumerable.Range(0, tris.Count / 3).GroupBy(t => Root(tris[3 * t])).OrderByDescending(g => g.Count()).First().Key;
        var place = new Dictionary<int, int>();
        var p = new List<Vector3>();
        var kept = new List<int>();
        for (int k = 0; k < tris.Count; k++)
        {
            if (Root(tris[k]) != best) continue;
            if (!place.TryGetValue(tris[k], out int v))
            {
                place[tris[k]] = v = p.Count;
                p.Add(at[tris[k]]);
            }
            kept.Add(v);
        }
        return (p, kept);
    }

    const float Crease = 0.72f;

    static RockForm Formed(Vector3[] p, int[] t)
    {
        int m = t.Length / 3;
        var n = new Vector3[m];
        var round = new List<int>[p.Length];
        for (int k = 0; k < m; k++)
        {
            n[k] = Vector3.Cross(p[t[3 * k + 1]] - p[t[3 * k]], p[t[3 * k + 2]] - p[t[3 * k]]);
            for (int c = 0; c < 3; c++) (round[t[3 * k + c]] ??= new List<int>()).Add(k);
        }
        var at = new List<Vector3>();
        var ways = new List<Vector3>();
        var tris = new int[t.Length];
        var same = new Dictionary<(int, Vector3), int>();
        for (int k = 0; k < m; k++)
            for (int c = 0; c < 3; c++)
            {
                int v = t[3 * k + c];
                var own = n[k].normalized;
                var sum = Vector3.zero;
                foreach (int o in round[v]) if (Vector3.Dot(n[o].normalized, own) > Crease) sum += n[o];
                var way = (sum.normalized * 0.75f + own * 0.25f).normalized;
                way = new Vector3(Mathf.Round(way.x * 60f), Mathf.Round(way.y * 60f), Mathf.Round(way.z * 60f)) / 60f;
                if (!same.TryGetValue((v, way), out int id))
                {
                    same[(v, way)] = id = at.Count;
                    at.Add(p[v]);
                    ways.Add(way.normalized);
                }
                tris[3 * k + c] = id;
            }
        var form = new RockForm { at = at.ToArray(), ways = ways.ToArray(), tris = tris };
        form.open = Openness(form);
        return form;
    }

    static float[] Openness(RockForm f)
    {
        var rays = new Rays(f.at.ToList(), f.tris.ToList(), new List<int>(new int[f.Triangles]));
        const int Many = 48;
        return f.at.Select((p, v) =>
        {
            float sum = 0f, all = 0f;
            for (int k = 0; k < Many; k++)
            {
                float y = 1f - 2f * (k + 0.5f) / Many, a = 2.39996f * k, r = Mathf.Sqrt(1f - y * y);
                var d = new Vector3(r * Mathf.Cos(a), y, r * Mathf.Sin(a));
                float facing = Vector3.Dot(d, f.ways[v]), far = 0.9f;
                if (facing < 0.05f) continue;
                all += facing;
                if (rays.Hit(p + f.ways[v] * 0.02f, d, ref far) < 0) sum += facing;
                else sum += facing * 0.6f * far / 0.9f;
            }
            return all > 0f ? sum / all : 1f;
        }).ToArray();
    }

    static Vector3[] Inside(RockForm f, int many, out float volume)
    {
        var rays = new Rays(f.at.ToList(), f.tris.ToList(), new List<int>(new int[f.Triangles]));
        Vector3 lo = f.at.Aggregate(Vector3.Min), hi = f.at.Aggregate(Vector3.Max), d = hi - lo;
        var found = new List<Vector3>();
        int tried = 0;
        while (found.Count < many)
        {
            tried++;
            var p = lo + new Vector3(Seeded.Unit(5, 1, tried) * d.x, Seeded.Unit(5, 2, tried) * d.y, Seeded.Unit(5, 3, tried) * d.z);
            int crossed = 0;
            var o = p;
            float gone = 0f;
            for (; crossed < 40; crossed++)
            {
                float far = 100f;
                if (rays.Hit(o, new Vector3(0.0123f, 1f, 0.0171f).normalized, ref far) < 0) break;
                o += new Vector3(0.0123f, 1f, 0.0171f).normalized * (far + 1e-4f);
                gone += far;
            }
            if (crossed % 2 == 1) found.Add(p);
        }
        volume = d.x * d.y * d.z * many / tried;
        return found.ToArray();
    }
}
