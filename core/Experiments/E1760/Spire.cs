// One rock spire standing in the sea (#1760, its second round): one mass first, a leaning pillar of a few tall faces with grooves run down it and dulled edges, its foot worn back deep and smooth by the sea; then the breaks laid in it: the beds of the whole field (Strata), tilted one way, thick and thin, that show here and fade there, and a few great slabs fallen from it with small breakage at their edges, crisp only where the fall is fresh. Middle water is nought, north is up, metres.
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
    public Strata strata;
}

public sealed class Spire : IRockBody
{
    public readonly SpireSpec spec;
    public readonly float reach;
    public readonly List<Fall> falls = new();
    readonly List<Vector3> dropped = new();
    readonly (Vector2 n, float d, (float level, float back)[] steps)[] sides;
    readonly Vector2 lean;
    readonly float stretch, cos, sin, foot;
    readonly Vector4[] crown;

    public Spire(SpireSpec spec)
    {
        this.spec = spec;
        float turn = spec.turn * Mathf.Deg2Rad;
        (cos, sin) = (Mathf.Cos(turn), Mathf.Sin(turn));
        stretch = spec.shape switch { SpireShape.Fin => 1.75f, SpireShape.Arch => 1.9f, SpireShape.Twin => 1.4f, _ => 1f + 0.35f * U(1, 0) };
        lean = Way(360f * U(2, 0)) * (spec.shape == SpireShape.Needle ? 0.09f : 0.06f) * (0.4f + 0.6f * U(3, 0));
        foot = spec.bed - 3f;
        int many = 6 + (int)(U(4, 0) * 3f), tiers = Mathf.Clamp(Mathf.RoundToInt(spec.high / 17f), 1, 5);
        sides = Enumerable.Range(0, many).Select(k => (Way((k + 0.8f * (U(6, k) - 0.5f)) * 360f / many), spec.round * Mathf.Lerp(0.74f, 1.12f, U(7, k)), Enumerable.Range(0, tiers).Select(t =>
        {
            float about = spec.high * (t + 0.1f + 0.9f * U(200 + k, t)) / tiers;
            return (U(300 + k, t) < 0.55f ? spec.strata.Joint(spec.at, about) : about + spec.strata.Offset(spec.at), spec.round * (U(8 + k, t) < 0.5f ? Mathf.Lerp(0.05f, 0.34f, U(30 + k, t)) : -Mathf.Lerp(0f, 0.08f, U(50 + k, t))));
        }).ToArray())).ToArray();
        crown = Enumerable.Range(0, 3).Select(k =>
        {
            var w = Way(120f * k + 100f * U(70, k));
            float tilt = Mathf.Lerp(0.1f, spec.shape switch { SpireShape.Needle => 1.6f, SpireShape.Tower or SpireShape.Fin or SpireShape.Twin => 1.1f, _ => 0.5f }, U(71, k));
            var n = new Vector3(w.x * tilt, 1f, w.y * tilt).normalized;
            return new Vector4(n.x, n.y, n.z, n.y * spec.high * Mathf.Lerp(0.93f, 1.04f, U(72, k)));
        }).ToArray();
        reach = spec.round * stretch * 1.5f + 3f;
        Fell();
        dropped.AddRange(Hanging(0.7f, 0.35f).SelectMany(piece => piece));
        dropped.AddRange(Hanging(0.6f, 0.35f).SelectMany(piece => piece));
    }

    float U(int what, int k) => Seeded.Unit(spec.seed, 17700 + what, k);

    static Vector2 Way(float a) => new(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad));

    float N(float x, float y, int salt) => RockNoise.At(x, y, spec.seed + salt);

    void Fell()
    {
        int great = 2 + Mathf.RoundToInt(spec.high * spec.round / 260f);
        for (int k = 0; k < great; k++)
        {
            float strike = spec.strata.Strike((int)(U(100, k) * 3f)) + (U(101, k) < 0.5f ? 180f : 0f) + 14f * (U(102, k) - 0.5f), level = Mathf.Lerp(5f, spec.high * 0.8f, U(103, k));
            var n = Way(strike);
            Vector2 side = new(-n.y, n.x), from = side * (spec.round * 0.9f * (U(104, k) - 0.5f)) + lean * level;
            float r = reach * 1.2f;
            while (r > 0f && Whole(new Vector3(from.x + n.x * r, level, from.y + n.y * r)) > 0f) r -= 0.25f;
            if (r < 2f) continue;
            var at = from + n * r;
            float wide = Mathf.Lerp(0.32f, 0.85f, U(105, k)) * Mathf.Min(spec.round, 13f), low = spec.strata.Joint(spec.at, level), high = low + Mathf.Lerp(0.8f, 2.6f, U(106, k)) * wide + 2f, deep = Mathf.Lerp(0.7f, 2.3f, U(107, k)) * Mathf.Clamp(spec.round / 11f, 0.45f, 1.2f);
            if (high - spec.strata.Offset(spec.at) > spec.high * (spec.shape == SpireShape.Needle ? 0.6f : 0.9f)) continue;
            float fresh = U(108, k) < 0.4f ? Mathf.Lerp(0.6f, 0.95f, U(109, k)) : 0f;
            falls.Add(new Fall(n, at, low, high, wide, deep, 9f * (U(110, k) - 0.5f), 0.16f * (U(111, k) - 0.35f), fresh));
            int small = spec.round < 9f ? (int)(2.5f * U(112, k)) : 3 + (int)(5f * U(112, k));
            for (int j = 0; j < small; j++)
            {
                int id = 40 * k + j;
                float big = Mathf.Lerp(0.5f, 2.1f, U(120, id) * U(121, id)), aside = (U(122, id) < 0.5f ? -1f : 1f) * wide * (0.42f + 0.16f * U(123, id)), up = U(124, id) < 0.6f ? low + (high - low) * 0.25f * U(125, id) : high - 0.5f * big;
                falls.Add(new Fall(Way(strike + 12f * (U(126, id) - 0.5f)), at + side * aside, up - big * 0.4f, up + big * (0.5f + 1.3f * U(127, id)), big * (0.9f + 0.7f * U(128, id)), deep * 0.35f + 0.3f * big, 12f * (U(129, id) - 0.5f), 0.2f * (U(130, id) - 0.5f), fresh * 0.8f));
            }
        }
    }

    float Pillar(Vector2 q, float y, float bed, float narrow, float high)
    {
        float up = Mathf.Clamp01(y / high), f = -1e9f, taper = narrow * (spec.shape switch
        {
            SpireShape.Needle => 1.12f - 0.7f * Mathf.Pow(up, 1.2f),
            SpireShape.Stump => 0.95f + 0.16f * up,
            SpireShape.Tower => 1.04f - 0.2f * up * up - 0.4f * Shaping.Between(0.68f, 1.02f, up),
            SpireShape.Fin or SpireShape.Twin => 1.05f - 0.24f * up - 0.32f * Shaping.Between(0.62f, 1.02f, up),
            _ => 1.04f - 0.26f * up,
        });
        foreach (var (n, d, steps) in sides)
        {
            float back = 0f, own = Vector2.Dot(n, q);
            foreach (var (level, by) in steps) back += by * Shaping.Between(level - 0.5f, level + 0.9f, bed);
            f = Shaping.Most(f, own - d * taper + back, 0.11f * spec.round + 0.5f);
        }
        return f;
    }

    float Grooves(Vector2 q, float y)
    {
        float r = q.magnitude;
        if (r < 0.5f) return 0f;
        var on = Way(Mathf.Atan2(q.y, q.x) * Mathf.Rad2Deg + 0.22f * y) * spec.round;
        float great = 1f - Mathf.Abs(N(on.x / 7.5f + y / 95f, on.y / 7.5f - y / 80f, 21)) * 4.6f, small = 1f - Mathf.Abs(N(on.x / 2.7f + y / 48f, on.y / 2.7f + y / 60f, 22)) * 2.6f;
        float some = Mathf.Clamp01(0.55f + 1.5f * N(on.x / 13f + y / 37f, on.y / 13f, 23)), size = Mathf.Clamp(spec.round / 11f, 0.4f, 1.3f) * (spec.shape == SpireShape.Twin ? 0.5f : 1f) * (1f - (spec.shape == SpireShape.Needle ? 0.8f : 0.45f) * Mathf.Clamp01(y / spec.high));
        return size * (3.4f * Shaping.Ease(great) * some + 0.5f * Shaping.Ease(small) * (0.3f + 0.7f * some)) - 0.35f * size;
    }

    public float Whole(Vector3 p)
    {
        float wide = 0.06f * spec.round + 0.6f;
        Vector2 o = new Vector2(p.x, p.z) - lean * Mathf.Max(0f, p.y) - new Vector2(RockNoise.At(p.y / 21f, 3f, spec.seed), RockNoise.At(p.y / 21f, 9f, spec.seed)) * wide * 1.4f;
        var q = new Vector2((o.x * cos + o.y * sin) / stretch, -o.x * sin + o.y * cos);
        float bed = spec.strata.Level(spec.at, p), f;
        if (spec.shape == SpireShape.Twin)
        {
            float gap = Shaping.Between(0.38f, 0.62f, p.y / spec.high);
            float a = Pillar(q - new Vector2(-0.34f * spec.round, 0f), p.y, bed, 0.68f, spec.high), b = Pillar(new Vector2(-q.y, q.x) - new Vector2(0f, 0.42f * spec.round), p.y, bed, 0.58f, spec.high * 0.8f);
            b = Mathf.Max(b, p.y - spec.high * 0.76f);
            f = Mathf.Lerp(Shaping.Least(a, b, 3f), Mathf.Min(a, b), gap);
        }
        else f = Pillar(q, p.y, bed, 1f, spec.high);
        if (f > 9f || f < -9f) return Topped(f, p, o);
        float sea = Mathf.Exp(-(p.y - 0.4f) * (p.y - 0.4f) / (p.y > 0.4f ? 9f : 3.2f)), calm = 1f - 0.85f * Shaping.Between(4.5f, 1.6f, p.y);
        float round = N(p.x / 9f, p.z / 9f, 5);
        f += Grooves(q, p.y) * calm;
        f += spec.strata.Worn(bed, Mathf.Clamp01(0.2f + 1.9f * N(p.x / 9f + p.y / 50f, p.z / 9f - p.y / 31f, 24))) * calm;
        f += sea * Mathf.Min(0.33f * spec.round + 1.3f, 5.2f) * (0.85f + 0.4f * round);
        f -= 0.55f * Mathf.Max(0f, -p.y - 1f);
        f += (0.5f * N(p.x / 6f + 0.05f * p.y, p.z / 6f - 0.04f * p.y, 0) + 0.3f * N(p.x / 2.6f + p.y / 7f, p.z / 2.6f + p.y / 5f, 1)) * calm;
        return Topped(f, p, o);
    }

    float Topped(float f, Vector3 p, Vector2 o)
    {
        foreach (var c in crown) f = Shaping.Most(f, c.x * p.x + c.y * p.y + c.z * p.z - c.w + 0.7f * N(p.x / 4.5f, p.z / 4.5f, 25), 1.5f);
        if (spec.shape == SpireShape.Arch) f = Shaping.Most(f, -Hole(o, p.y), 1.2f);
        return f;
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

    public float Off(Vector3 p)
    {
        float f = Whole(p);
        if (f > 1f || f < -6f) return f;
        float bed = spec.strata.Level(spec.at, p);
        foreach (var a in falls) f = a.Cut(f, p, bed);
        foreach (var c in dropped) if ((p - c).sqrMagnitude < 4f) f = Shaping.Most(f, 1.3f - (p - c).magnitude, 0.4f);
        return f;
    }

    public List<List<Vector3>> Hanging(float cell, float neck)
    {
        int n = Mathf.CeilToInt(2f * reach / cell), tall = Mathf.CeilToInt((spec.high * 1.05f + 6f) / cell);
        Vector3 At(int k) => new(k % n * cell - reach, k / n / n * cell - 4f, k / n % n * cell - reach);
        var left = Enumerable.Range(0, n * n * tall).Where(k => Off(At(k)) < -neck).ToHashSet();
        List<int> Joined(IEnumerable<int> from)
        {
            var piece = from.ToList();
            foreach (int k in piece) left.Remove(k);
            for (int i = 0; i < piece.Count; i++)
                foreach (int o in new[] { piece[i] - 1, piece[i] + 1, piece[i] - n, piece[i] + n, piece[i] - n * n, piece[i] + n * n }) if (left.Remove(o)) piece.Add(o);
            return piece;
        }
        Joined(left.Where(k => k < n * n).ToArray());
        var pieces = new List<List<Vector3>>();
        foreach (int k in left.OrderBy(k => k).ToArray()) if (left.Contains(k)) pieces.Add(Joined(new[] { k }).Select(At).ToList());
        return pieces;
    }

    float Fresh(Vector3 p)
    {
        float bed = spec.strata.Level(spec.at, p), most = 0f;
        foreach (var a in falls) if (a.fresh > most && Mathf.Abs(a.Off(p, bed)) < 0.22f) most = a.fresh;
        return most;
    }

    public void Grid(float step)
    {
    }

    public bool Solid(Vector3 p) => Off(p) < 0f;

    public Vector3 Slope(Vector3 p)
    {
        const float e = 0.06f;
        return new Vector3(Off(p + Vector3.right * e) - Off(p - Vector3.right * e), Off(p + Vector3.up * e) - Off(p - Vector3.up * e), Off(p + Vector3.forward * e) - Off(p - Vector3.forward * e)).normalized;
    }

    public Vector3 Side(Vector3 rock, Vector3 air, Vector3 at) => Slope(at);

    public bool Near(Vector3 middle, float reach) => Mathf.Abs(Off(middle)) < reach * 1.6f + 3f;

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
        var made = new RockSkin(this).Made(lo, hi, step);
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
                foreach (float far in new[] { 0.7f, 2f, 5f }) clear = Mathf.Min(clear, Mathf.Clamp01(0.5f + Off(p[v] + d * far) / (0.9f * far * facing + 0.2f) * 0.75f));
                sum += clear * facing;
                all += facing;
            }
            open[v] = sum / all;
        });
        var fresh = new float[p.Count];
        System.Threading.Tasks.Parallel.For(0, p.Count, v => fresh[v] = round[v] == null ? 0f : Fresh(p[v]));
        var s = new Skin { at = new(), ways = new(), look = new(), tris = new() };
        var same = new Dictionary<(int, Vector3), int>();
        for (int k = 0; k < m; k++)
            for (int c = 0; c < 3; c++)
            {
                int v = t[3 * k + c];
                float crease = fresh[v] > 0f ? 0.8f : 0.45f;
                var own = n[k].normalized;
                var sum = Vector3.zero;
                foreach (int o in round[v]) if (Vector3.Dot(n[o].normalized, own) > crease) sum += n[o];
                var way = (sum.normalized * 0.85f + own * 0.15f).normalized;
                way = new Vector3(Mathf.Round(way.x * 24f), Mathf.Round(way.y * 24f), Mathf.Round(way.z * 24f));
                if (!same.TryGetValue((v, way), out int id))
                {
                    same[(v, way)] = id = s.at.Count;
                    float bed = spec.strata.Level(spec.at, p[v]), tone = 0.5f + 0.5f * N(p[v].x / 9f + p[v].y / 23f, p[v].z / 9f, 26) + 0.35f * (spec.strata.Tone(bed) - 0.5f);
                    s.at.Add(p[v]);
                    s.ways.Add(way.normalized);
                    s.look.Add(new Color32((byte)(fresh[v] * 255f), (byte)(Mathf.Clamp01(tone) * 255f), 0, (byte)(Mathf.Clamp01(open[v]) * 255f)));
                }
                s.tris.Add(id);
            }
        return s;
    }
}
