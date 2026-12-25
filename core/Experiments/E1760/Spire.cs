// One rock spire standing in the sea (#1760): a plan of unlike flat sides that steps in and out from bed to bed, leans and narrows, is cut back at the waterline and broken by the game's own breaking rock (RockTree, WornRock, RockSkin of #1661): blocks fallen out of it, soft beds worn back. Middle water is nought, north is up, metres.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum SpireShape { Needle, Tower, Fin, Twin, Block, Stump, Arch }

public sealed class SpireSpec
{
    public SpireShape shape;
    public Vector2 at;
    public float high, round, turn, bed;
    public int seed;
}

public sealed class Spire
{
    public readonly SpireSpec spec;
    public readonly float reach;
    public readonly RockTree tree;
    readonly WornRock worn;
    readonly bool[] gone;
    readonly BrokenBody body;
    readonly (Vector2 n, float d, float[] steps)[] sides;
    readonly float[] levels;
    readonly Vector2 lean;
    readonly float stretch, cos, sin, foot;
    readonly Vector4[] crown;

    static readonly RockKind Kind = new()
    {
        name = "spire", hardLeast = 3.2f, hardMost = 11f, softLeast = 0.5f, softMost = 1.6f, hard = 0.95f, soft = 0.3f, tilt = 5f, tiltFrom = 70f,
        strikes = new[] { 10f, 78f, 129f }, lean = new[] { 6f, -5f, 4f }, apart = new[] { 3.6f, 4.8f, 8.5f }, masterApart = 17f, acrossApart = 7.5f, bedShare = 0.5f, leastPiece = 0.9f, stray = 7f, uneven = 1f,
        holds = 1f, breaks = 0.5f, rubs = 0.68f, rough = 1.3f,
    };

    public Spire(SpireSpec spec)
    {
        this.spec = spec;
        float turn = spec.turn * Mathf.Deg2Rad;
        (cos, sin) = (Mathf.Cos(turn), Mathf.Sin(turn));
        stretch = spec.shape switch { SpireShape.Fin => 1.75f, SpireShape.Arch => 1.9f, SpireShape.Twin => 1.4f, _ => 1f + 0.35f * U(1, 0) };
        lean = Way(360f * U(2, 0)) * (spec.shape == SpireShape.Needle ? 0.09f : 0.05f) * U(3, 0);
        foot = spec.bed - 3f;
        int many = 7 + (int)(U(4, 0) * 3f), tiers = Mathf.Clamp(Mathf.RoundToInt(spec.high / 13f), 2, 6);
        levels = Enumerable.Range(0, tiers).Select(k => spec.high * (k + 0.35f + 0.6f * U(5, k)) / tiers).ToArray();
        sides = Enumerable.Range(0, many).Select(k => (Way((k + 0.7f * (U(6, k) - 0.5f)) * 360f / many), spec.round * Mathf.Lerp(0.74f, 1.12f, U(7, k)), Enumerable.Range(0, tiers).Select(t => spec.round * (U(8 + k, t) < 0.55f ? Mathf.Lerp(0.02f, 0.26f, U(30 + k, t)) : -Mathf.Lerp(0f, 0.1f, U(50 + k, t)))).ToArray())).ToArray();
        crown = Enumerable.Range(0, 3).Select(k =>
        {
            var w = Way(120f * k + 100f * U(70, k));
            float tilt = Mathf.Lerp(0.1f, spec.shape is SpireShape.Needle ? 1.1f : 0.5f, U(71, k));
            var n = new Vector3(w.x * tilt, 1f, w.y * tilt).normalized;
            return new Vector4(n.x, n.y, n.z, n.y * spec.high * Mathf.Lerp(0.93f, 1.04f, U(72, k)));
        }).ToArray();
        reach = spec.round * stretch * 1.5f + 3f;
        var lo = new Vector3(-reach, foot, -reach);
        var hi = new Vector3(reach, spec.high * 1.05f + 2f, reach);
        tree = new RockTree(Kind, spec.seed, lo, hi, spec.turn, Whole);
        worn = new WornRock(tree, Whole, 1f, 0.62f);
        gone = new bool[tree.leaves.Count];
        System.Threading.Tasks.Parallel.For(0, gone.Length, k =>
        {
            tree.Block(k).Volume(out var c);
            float off = Whole(c);
            if (off < -3.4f || c.y < spec.bed) return;
            float fell = RockNoise.At(c.x / 8f, c.y / 12f + c.z / 8f, spec.seed) + 0.5f * RockNoise.At(c.x / 3.5f, c.y / 5f + c.z / 3.5f, spec.seed + 2), edge = c.y > spec.high * 0.85f ? 0.12f : 0f;
            gone[k] = fell + edge + 0.3f * (U(90, k) - 0.5f) > (spec.round < 9f ? 0.5f : 0.36f) - 0.1f * off;
        });
        body = new BrokenBody(tree, gone, worn.Wall);
    }

    float U(int what, int k) => Seeded.Unit(spec.seed, 17700 + what, k);

    static Vector2 Way(float a) => new(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad));

    float Pillar(Vector2 q, float y, float narrow, float high)
    {
        float up = Mathf.Clamp01(y / high), f = -1e9f, taper = narrow * (spec.shape switch
        {
            SpireShape.Needle => 1.12f - 0.62f * Mathf.Pow(up, 1.2f),
            SpireShape.Stump => 0.95f + 0.16f * up,
            SpireShape.Tower => 1.02f - 0.24f * up * up,
            _ => 1.04f - 0.26f * up,
        });
        float notch = Mathf.Min(0.2f * spec.round + 1f, 3f) * Mathf.Exp(-(y - 0.5f) * (y - 0.5f) / (y > 0.5f ? 11f : 3f)), spread = 0.55f * Mathf.Max(0f, -y - 1f);
        foreach (var (n, d, steps) in sides)
        {
            float back = 0f, own = Vector2.Dot(n, q);
            for (int t = 0; t < levels.Length; t++) back += steps[t] * Shaping.Between(levels[t] - 0.5f, levels[t] + 0.5f, y + 0.12f * own);
            f = Shaping.Most(f, own - d * taper + back + notch * (0.55f + 0.7f * Mathf.Abs(n.x * n.y + 0.3f * n.x)) - spread, 0.8f);
        }
        return f;
    }

    public float Whole(Vector3 p)
    {
        float wide = 0.06f * spec.round + 0.6f;
        Vector2 o = new Vector2(p.x, p.z) - lean * Mathf.Max(0f, p.y) - new Vector2(RockNoise.At(p.y / 21f, 3f, spec.seed), RockNoise.At(p.y / 21f, 9f, spec.seed)) * wide * 1.4f;
        var q = new Vector2((o.x * cos + o.y * sin) / stretch, -o.x * sin + o.y * cos);
        float f;
        if (spec.shape == SpireShape.Twin)
        {
            float gap = Shaping.Between(0.38f, 0.62f, p.y / spec.high);
            float a = Pillar(q - new Vector2(-0.34f * spec.round, 0f), p.y, 0.68f, spec.high), b = Pillar(new Vector2(-q.y, q.x) - new Vector2(0f, 0.42f * spec.round), p.y, 0.58f, spec.high * 0.8f);
            b = Mathf.Max(b, p.y - spec.high * 0.76f);
            f = Mathf.Lerp(Shaping.Most(-Shaping.Most(-a, -b, 3f), -99f, 1f), Mathf.Min(a, b), gap);
        }
        else f = Pillar(q, p.y, 1f, spec.high);
        foreach (var c in crown) f = Shaping.Most(f, c.x * p.x + c.y * p.y + c.z * p.z - c.w, 1.1f);
        if (spec.shape == SpireShape.Arch) f = Shaping.Most(f, -Hole(o, p.y), 0.9f);
        return f + 0.55f * RockNoise.At(p.x / 6f + 0.05f * p.y, p.z / 6f - 0.04f * p.y, spec.seed) + 0.5f * RockNoise.At(p.x / 2.6f, p.z / 2.6f + p.y / 19f, spec.seed + 1);
    }

    public const float HoleHalf = 6.2f, HoleHigh = 17f;

    float Hole(Vector2 o, float y)
    {
        float along = o.x * cos + o.y * sin - 0.14f * spec.round * stretch, wide = HoleHalf * (1f + 0.12f * RockNoise.At(y / 5f, 2f, spec.seed) + 0.1f * RockNoise.At((-o.x * sin + o.y * cos) / 7f, 5f, spec.seed)), top = HoleHigh + 2f * RockNoise.At(along / 4f, 7f, spec.seed) - 0.05f * (o.y * cos - o.x * sin);
        float side = Mathf.Abs(along + 0.06f * y) - wide, roof = y - top + 0.055f * along * along;
        return Shaping.Most(side, roof, 2.5f);
    }

    public Vector2 HoleWay => new(-sin, cos);

    public Vector2 HoleAt => spec.at + new Vector2(cos, sin) * (0.14f * spec.round * stretch);

    public float Off(Vector3 p) => worn.Wall(p);

    public struct Skin
    {
        public List<Vector3> at, ways;
        public List<Color32> look;
        public List<int> tris;
        public int Triangles => tris.Count / 3;
    }

    public Skin Drawn(float step)
    {
        Vector3 lo = new(-reach - 1f, foot, -reach - 1f), hi = new(reach + 1f, spec.high * 1.05f + 3f, reach + 1f);
        var made = new RockSkin(new BrokenBody(tree, gone, worn.Wall)).Made(lo, hi, step);
        var (at, tris) = Held(made.at, made.tris);
        return Finished(at, tris);
    }

    static (List<Vector3>, List<int>) Held(List<Vector3> at, List<int> tris)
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
        int most = Enumerable.Range(0, tris.Count / 3).GroupBy(t => Root(tris[3 * t])).OrderByDescending(g => g.Count()).First().Key;
        return (at, Enumerable.Range(0, tris.Count / 3).Where(t => Root(tris[3 * t]) == most).SelectMany(t => new[] { tris[3 * t], tris[3 * t + 1], tris[3 * t + 2] }).ToList());
    }

    Skin Finished(List<Vector3> p, List<int> t)
    {
        const float Crease = 0.74f;
        int m = t.Count / 3;
        var n = new Vector3[m];
        var round = new List<int>[p.Count];
        for (int k = 0; k < m; k++)
        {
            n[k] = Vector3.Cross(p[t[3 * k + 1]] - p[t[3 * k]], p[t[3 * k + 2]] - p[t[3 * k]]);
            for (int c = 0; c < 3; c++) (round[t[3 * k + c]] ??= new List<int>()).Add(k);
        }
        var open = new float[p.Count];
        System.Threading.Tasks.Parallel.For(0, p.Count, v =>
        {
            if (round[v] == null) return;
            var way = Vector3.zero;
            foreach (int k in round[v]) way += n[k];
            way = way.normalized;
            float sum = 0f, all = 0f;
            for (int k = 0; k < 9; k++)
            {
                float a = k * 2.4f, lie = k == 0 ? 0f : k < 5 ? 0.7f : 1.15f;
                Vector3 side = Vector3.Cross(way, Mathf.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right).normalized, other = Vector3.Cross(way, side), d = (way + (side * Mathf.Cos(a) + other * Mathf.Sin(a)) * lie).normalized;
                float clear = 1f, facing = Vector3.Dot(d, way);
                foreach (float far in new[] { 0.7f, 2f, 5f }) clear = Mathf.Min(clear, Mathf.Clamp01(0.5f + body_(p[v] + d * far) / (0.9f * far * facing + 0.2f) * 0.75f));
                sum += clear * facing;
                all += facing;
            }
            open[v] = sum / all;
        });
        var s = new Skin { at = new(), ways = new(), look = new(), tris = new() };
        var same = new Dictionary<(int, Vector3), int>();
        for (int k = 0; k < m; k++)
            for (int c = 0; c < 3; c++)
            {
                int v = t[3 * k + c];
                var own = n[k].normalized;
                var sum = Vector3.zero;
                foreach (int o in round[v]) if (Vector3.Dot(n[o].normalized, own) > Crease) sum += n[o];
                var way = (sum.normalized * 0.85f + own * 0.15f).normalized;
                way = new Vector3(Mathf.Round(way.x * 24f), Mathf.Round(way.y * 24f), Mathf.Round(way.z * 24f));
                if (!same.TryGetValue((v, way), out int id))
                {
                    same[(v, way)] = id = s.at.Count;
                    var inner = p[v] - own * 0.25f;
                    int leaf = tree.LeafAt(inner);
                    float scar = Mathf.Clamp01((-worn.Wall(p[v]) - 0.35f) / 1.2f) * (Seeded.Unit(spec.seed, 17799, tree.LeafAt(p[v] + own * 0.3f)) < 0.3f ? 0.75f : 0.18f) * (p[v].y > 2.5f ? 1f : 0f);
                    s.at.Add(p[v]);
                    s.ways.Add(way.normalized);
                    s.look.Add(new Color32((byte)(scar * 255f), (byte)(Seeded.Unit(spec.seed, 17798, leaf) * 255f), (byte)(tree.Soft(tree.Bed(leaf)) ? 128 : 0), (byte)(Mathf.Clamp01(open[v]) * 255f)));
                }
                s.tris.Add(id);
            }
        return s;
    }

    float body_(Vector3 p)
    {
        float f = worn.Wall(p);
        return f < 0f && !body.Solid(p) ? 0.6f : f;
    }

    public bool Solid(Vector3 p) => body.Solid(p);
}
