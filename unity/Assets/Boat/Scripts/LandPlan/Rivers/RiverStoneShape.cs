// The shapes of a river's stones and wood (#1756): a stone is a ball cut from an icosahedron, flattened and dented by its own seed as water rolls one; a trunk is a bent, tapered round with broken limbs and, where it fell from a bank, a plate of roots. Each corner told what it is, how high over the water, and where along its grain.
using System.Collections.Generic;
using UnityEngine;

public static class RiverStoneShape
{
    static readonly (Vector3[] at, int[] tris)[] balls = Balls();

    static (Vector3[], int[])[] Balls()
    {
        const float t = 1.618034f;
        var at = new List<Vector3> { new(-1, t, 0), new(1, t, 0), new(-1, -t, 0), new(1, -t, 0), new(0, -1, t), new(0, 1, t), new(0, -1, -t), new(0, 1, -t), new(t, 0, -1), new(t, 0, 1), new(-t, 0, -1), new(-t, 0, 1) };
        for (int k = 0; k < at.Count; k++) at[k] = at[k].normalized;
        var tris = new List<int> { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
        var all = new (Vector3[], int[])[3];
        all[0] = (at.ToArray(), tris.ToArray());
        for (int cut = 1; cut < all.Length; cut++)
        {
            var halves = new Dictionary<(int, int), int>();
            int Half(int a, int b)
            {
                var key = a < b ? (a, b) : (b, a);
                if (halves.TryGetValue(key, out int known)) return known;
                at.Add(((at[a] + at[b]) * 0.5f).normalized);
                return halves[key] = at.Count - 1;
            }
            var next = new List<int>();
            for (int k = 0; k < tris.Count; k += 3)
            {
                int a = tris[k], b = tris[k + 1], c = tris[k + 2], ab = Half(a, b), bc = Half(b, c), ca = Half(c, a);
                next.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
            }
            tris = next;
            all[cut] = (at.ToArray(), tris.ToArray());
        }
        return all;
    }

    static float Dent(Vector3 v, int salt)
    {
        float a = RiverNoise.At(salt, v.x * 1.3f + v.z * 0.7f, v.y * 1.3f - v.z * 0.9f), b = RiverNoise.At(salt + 5, v.z * 2.3f + v.y, v.x * 2.3f - v.y * 0.6f);
        return 1f + 0.2f * a + 0.09f * b;
    }

    const int Planes = 9;

    static float Split(Vector3 v, int salt, float sharp)
    {
        float least = 1.25f;
        for (int k = 0; k < Planes; k++)
        {
            float y = 1f - 2f * (k + 0.5f) / Planes, turn = (k * 0.381966f + 0.3f * RiverNoise.Hash(salt, k, 61)) * 6.2831853f, r = Mathf.Sqrt(1f - y * y);
            float on = v.x * r * Mathf.Cos(turn) + v.y * y + v.z * r * Mathf.Sin(turn), far = 0.7f + 0.24f * RiverNoise.Hash(salt, k, 62);
            if (on > 0.05f) least = RiverNoise.Least(least, far / on, 0.12f);
        }
        return Mathf.Lerp(1f, least * 1.12f, sharp);
    }

    public static void Into(RiverThings.Piece piece, in RiverLies s, int cut, Color rock)
    {
        var (ball, tris) = balls[cut];
        int from = piece.at.Count;
        float u = s.turn * 6.2831853f, co = Mathf.Cos(u), si = Mathf.Sin(u), tone = RiverNoise.Hash(s.salt, 3, 5), hue = RiverNoise.Hash(s.salt, 4, 5);
        var flat = RiverNoise.Hash(s.salt, 6, 5) * 0.35f + 0.6f;
        float sharp = Mathf.Lerp(0.45f, 1f, RiverNoise.Ease(0.3f, 1f, s.size.x));
        var at = new Vector3[ball.Length];
        for (int k = 0; k < ball.Length; k++)
        {
            var v = ball[k] * (Dent(ball[k], s.salt) * Split(ball[k], s.salt, sharp));
            if (s.stepping && v.y > 0.5f) v.y = 0.5f + (v.y - 0.5f) * 0.25f;
            else if (v.y > flat) v.y = flat + (v.y - flat) * 0.4f;
            v = new Vector3(v.x * s.size.x, v.y * s.size.y + v.x * s.tip * s.size.x * 0.5f, v.z * s.size.z) * 0.5f;
            at[k] = new Vector3(v.x * co - v.z * si, v.y, v.x * si + v.z * co) + s.at;
        }
        var normal = new Vector3[at.Length];
        for (int k = 0; k < tris.Length; k += 3)
        {
            var n = Vector3.Cross(at[tris[k + 1]] - at[tris[k]], at[tris[k + 2]] - at[tris[k]]);
            for (int c = 0; c < 3; c++) normal[tris[k + c]] += n;
        }
        var warm = new Color(0.52f, 0.43f, 0.32f);
        var c0 = Color.Lerp(Color.Lerp(Color.Lerp(rock, new Color(0.66f, 0.62f, 0.55f), 0.45f), new Color(0.72f, 0.69f, 0.63f), tone * 0.7f), hue > 0.72f ? warm : new Color(0.40f, 0.42f, 0.43f), hue > 0.72f ? 0.5f : hue * 0.7f).linear;
        for (int k = 0; k < at.Length; k++)
        {
            piece.at.Add(at[k]);
            piece.normal.Add(normal[k].normalized);
            piece.tint.Add(new Vector4(c0.r, c0.g, c0.b, RiverThings.Stone));
            piece.more.Add(new Vector4(at[k].y - s.level, tone, Mathf.Max(s.size.x, s.size.z), hue));
        }
        foreach (int k in tris) piece.tris.Add(from + k);
    }

    public static void Into(RiverThings.Piece piece, in RiverFall fall, int seed, Color rock, int level)
    {
        int rows = level == 0 ? 30 : level == 1 ? 15 : 6, across = level == 0 ? 56 : level == 1 ? 28 : 10, from = piece.at.Count;
        float high = fall.High + 1.6f, half = fall.half + 3.4f;
        var side = new Vector2(-fall.way.y, fall.way.x);
        var c = Color.Lerp(rock, new Color(0.55f, 0.52f, 0.46f), 0.35f).linear;
        var at = new Vector3[(rows + 1) * (across + 1)];
        for (int r = 0; r <= rows; r++)
            for (int a = 0; a <= across; a++)
            {
                float u = (a / (float)across * 2f - 1f) * half, off = Mathf.Abs(u) - fall.half, down = r / (float)rows * high, top = off > 0f ? Mathf.Min(off * 0.55f + 0.1f, 1.0f) : -0.12f;
                float joint = u / 0.9f + 0.6f * RiverNoise.Along(seed, down / 1.3f), bed = down / 0.62f + 0.5f * RiverNoise.Along(seed + 1, u / 1.7f);
                int j = Mathf.FloorToInt(joint), b = Mathf.FloorToInt(bed);
                float crack = Mathf.Min(Mathf.Min(joint - j, j + 1 - joint) * 0.9f, Mathf.Min(bed - b, b + 1 - bed) * 0.62f), block = 0.42f * RiverNoise.Hash(seed + 2, j, b) - 0.18f * RiverNoise.Ease(0.09f, 0f, crack) + 0.09f * RiverNoise.At(seed + 3, u / 0.35f, down / 0.35f);
                float leans = 0.1f + 0.16f * down + (off > 0f ? 0.42f * off : -0.2f * (1f - u * u / (fall.half * fall.half))), y = fall.top + top - down;
                var p = fall.at + side * u + fall.way * (leans + block - 0.25f - RiverNoise.Ease(0.35f, 0f, down) * 0.7f);
                at[r * (across + 1) + a] = new Vector3(p.x, y, p.y);
            }
        var normal = new Vector3[at.Length];
        for (int r = 0; r < rows; r++)
            for (int a = 0; a < across; a++)
            {
                int k = r * (across + 1) + a;
                foreach (var (x, y, z) in new[] { (k, k + 1, k + across + 1), (k + 1, k + across + 2, k + across + 1) })
                {
                    var n = Vector3.Cross(at[y] - at[x], at[z] - at[x]);
                    (normal[x], normal[y], normal[z]) = (normal[x] + n, normal[y] + n, normal[z] + n);
                    piece.tris.AddRange(new[] { from + x, from + y, from + z });
                }
            }
        for (int k = 0; k < at.Length; k++)
        {
            float u = Mathf.Abs((k % (across + 1)) / (float)across * 2f - 1f) * half, spray = RiverNoise.Ease(fall.half + 1.1f, fall.half + 0.1f, u), tone = RiverNoise.Hash(seed + 4, k % (across + 1) / 5, k / (across + 1) / 4);
            piece.at.Add(at[k]);
            piece.normal.Add(normal[k].normalized);
            piece.tint.Add(new Vector4(c.r, c.g, c.b, RiverThings.Stone));
            piece.more.Add(new Vector4(Mathf.Lerp(Mathf.Clamp(at[k].y - fall.foot, 0.02f, 2f), 0.02f, spray), 0.4f * tone, 1.4f, 0.3f));
        }
    }

    public static void Into(RiverThings.Piece piece, RiverWall wall, Color rock, int level)
    {
        float every = level == 0 ? 0.7f : level == 1 ? 1.2f : 3f;
        var line = new List<Vector2>();
        for (int k = 1; k < wall.line.Count; k++)
        {
            int parts = Mathf.CeilToInt((wall.line[k] - wall.line[k - 1]).magnitude / every);
            for (int n = 0; n < parts; n++) line.Add(Vector2.Lerp(wall.line[k - 1], wall.line[k], n / (float)parts));
        }
        for (int round = 0; round < (int)(5f / every); round++)
            for (int k = 1; k < line.Count - 1; k++) line[k] = line[k] * 0.5f + (line[k - 1] + line[k + 1]) * 0.25f;
        int rows = Mathf.CeilToInt(wall.high / every), cap = 5, across = line.Count - 1, from = piece.at.Count, seed = wall.seed;
        var at = new Vector3[(rows + cap + 1) * (across + 1)];
        GridRows.Each(across + 1, a =>
        {
            var way = (line[Mathf.Min(a + 2, across)] - line[Mathf.Max(a - 2, 0)]).normalized;
            var out_ = new Vector2(way.y, -way.x);
            float s = a * every, skyline = wall.high + 3.2f * RiverNoise.Along(seed, s / 13f) + 1.6f * RiverNoise.Along(seed + 1, s / 4.1f), bulge = 2.4f * RiverNoise.Along(seed + 2, s / 11f), hollow = (line[a] - wall.hollow).magnitude;
            for (int r = 0; r <= rows + cap; r++)
            {
                float h = Mathf.Min(r / (float)rows, 1f) * skyline, dip = h + 0.05f * s;
                float bed = dip / 3.1f + 0.35f * RiverNoise.Along(seed + 3, s / 9f), joint = s / 2.7f + 0.55f * RiverNoise.Along(seed + 4, h / 4f) + 0.4f * RiverNoise.Hash(seed + 5, Mathf.FloorToInt(bed), 1);
                int b = Mathf.FloorToInt(bed), j = Mathf.FloorToInt(joint);
                float fb = bed - b, fj = joint - j, crack = Mathf.Min(Mathf.Min(fj, 1f - fj) * 2.7f, Mathf.Min(fb, 1f - fb) * 3.1f);
                float block = 1.1f * RiverNoise.Hash(seed + 6, j, b) + 0.5f * RiverNoise.Hash(seed + 7, Mathf.FloorToInt(joint * 2.1f), Mathf.FloorToInt(bed * 2.4f)) - 0.55f * RiverNoise.Ease(0.34f, 0f, crack) + 0.22f * RiverNoise.At(seed + 8, s / 0.9f, h / 0.9f);
                float into = 0.115f * h + 0.55f * b * 0.5f - 0.35f * fb, cave = wall.hollowDeep * RiverNoise.Ease(wall.hollowWide, wall.hollowWide * 0.35f, hollow) * RiverNoise.Ease(wall.hollowHigh, wall.hollowHigh * 0.6f, h - 1.5f * RiverNoise.Along(seed + 9, s / 2.3f));
                float past = Mathf.Max(r - rows, 0) * 2.6f;
                var p = line[a] + out_ * (bulge + block - into - cave - past);
                at[r * (across + 1) + a] = new Vector3(p.x, wall.foot + h - 0.12f * past + (past > 0f ? 0.8f * RiverNoise.At(seed + 10, p.x / 3f, p.y / 3f) : 0f), p.y);
            }
        });
        var normal = new Vector3[at.Length];
        for (int r = 0; r < rows + cap; r++)
            for (int a = 0; a < across; a++)
            {
                int k = r * (across + 1) + a;
                foreach (var (x, y, z) in new[] { (k, k + across + 1, k + 1), (k + 1, k + across + 1, k + across + 2) })
                {
                    var n = Vector3.Cross(at[y] - at[x], at[z] - at[x]);
                    (normal[x], normal[y], normal[z]) = (normal[x] + n, normal[y] + n, normal[z] + n);
                    piece.tris.AddRange(new[] { from + x, from + y, from + z });
                }
            }
        for (int k = 0; k < at.Length; k++)
        {
            float s = k % (across + 1) * every, h = at[k].y - wall.foot, bed = (h + 0.05f * s) / 3.1f + 0.35f * RiverNoise.Along(seed + 3, s / 9f), tone = RiverNoise.Hash(seed + 11, Mathf.FloorToInt(bed), 3), streak = RiverNoise.Ease(0.15f, 0.6f, RiverNoise.Along(seed + 12, s / 1.7f) + 0.4f * RiverNoise.Along(seed + 13, h / 7f));
            var c = Color.Lerp(Color.Lerp(rock, new Color(0.60f, 0.56f, 0.49f), 0.25f + 0.5f * tone), new Color(0.27f, 0.27f, 0.25f), 0.45f * streak).linear;
            piece.at.Add(at[k]);
            piece.normal.Add(normal[k].normalized);
            piece.tint.Add(new Vector4(c.r, c.g, c.b, RiverThings.Stone));
            piece.more.Add(new Vector4(Mathf.Max(h - 1.2f, 0.3f), 0.4f * tone, 1.4f, 0.3f));
        }
    }

    public static void Into(RiverThings.Piece piece, in RiverTrunk t, int level)
    {
        bool great = t.thick > 0.2f;
        int rings = level == 0 ? great ? 16 : 5 : great ? 7 : 2, around = level == 0 ? great ? 12 : 6 : great ? 7 : 4;
        float length = (t.to - t.from).magnitude;
        Limb(piece, t, t.from, t.to, t.thick, t.thick * (great ? 0.55f : 0.45f), rings, around, great ? 0.06f * length : 0.05f * length, 0);
        if (!great || level > 1) return;
        var way = (t.to - t.from).normalized;
        var side = Vector3.Cross(way, Vector3.up).normalized;
        var up = Vector3.Cross(side, way);
        for (int n = 0; n < 8; n++)
        {
            float on = 0.42f + 0.55f * RiverNoise.Hash(t.salt, n, 41), turn = RiverNoise.Hash(t.salt, n, 42) * 6.2831853f, far = (0.35f + 0.95f * RiverNoise.Hash(t.salt, n, 43)) * (t.across ? 0.55f : 1f);
            var out_ = side * Mathf.Cos(turn) + up * Mathf.Sin(turn) + way * 0.55f;
            var foot = Vector3.Lerp(t.from, t.to, on);
            float thick = t.thick * Mathf.Lerp(0.13f, 0.3f, RiverNoise.Hash(t.salt, n, 44));
            Limb(piece, t, foot, foot + out_.normalized * (far + t.thick), thick, thick * 0.4f, level == 0 ? 4 : 2, level == 0 ? 6 : 4, 0.12f * far, n + 1);
        }
        if (!t.roots) return;
        for (int n = 0; n < 13; n++)
        {
            float turn = (n + 0.7f * RiverNoise.Hash(t.salt, n, 45)) / 13f * 6.2831853f, far = t.thick * (1.5f + 2.3f * RiverNoise.Hash(t.salt, n, 46));
            var out_ = (side * Mathf.Cos(turn) + up * Mathf.Sin(turn)) * far - way * (0.1f + 0.45f * far * RiverNoise.Hash(t.salt, n, 47));
            Limb(piece, t, t.from + way * 0.12f, t.from + out_, t.thick * 0.42f, 0.02f, level == 0 ? 5 : 2, level == 0 ? 6 : 4, 0.22f * far, n + 20);
        }
    }

    static void Limb(RiverThings.Piece piece, in RiverTrunk t, Vector3 a, Vector3 b, float thickA, float thickB, int rings, int around, float bows, int own)
    {
        int from = piece.at.Count;
        var way = (b - a).normalized;
        var side = Vector3.Cross(way, Mathf.Abs(way.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var up = Vector3.Cross(side, way);
        float length = (b - a).magnitude, turn = RiverNoise.Hash(t.salt, own, 48) * 6.2831853f, tone = RiverNoise.Hash(t.salt, own, 49);
        var bow = (side * Mathf.Cos(turn) + up * (0.4f * Mathf.Sin(turn))) * bows;
        for (int r = 0; r <= rings; r++)
        {
            float u = r / (float)rings, thick = Mathf.Lerp(thickA, thickB, u) * (1f + 0.1f * RiverNoise.Along(t.salt + own * 7, u * length * 1.4f)) * (own == 0 && t.roots ? 1f + 0.5f * RiverNoise.Ease(0.12f, 0f, u) : 1f);
            var middle = Vector3.Lerp(a, b, u) + bow * (4f * u * (1f - u));
            for (int k = 0; k <= around; k++)
            {
                float o = k / (float)around * 6.2831853f;
                var n = side * Mathf.Cos(o) + up * Mathf.Sin(o);
                float gnarl = 1f + 0.08f * RiverNoise.At(t.salt + own + 3, Mathf.Cos(o) * 1.6f + 5f, u * length * 0.9f + Mathf.Sin(o));
                var p = middle + n * (thick * gnarl);
                piece.at.Add(p);
                piece.normal.Add(n);
                piece.tint.Add(new Vector4(k / (float)around * thick * 6.28f, u * length, tone, RiverThings.Wood));
                piece.more.Add(new Vector4(p.y - t.level, tone, r == rings || r == 0 && !t.roots ? 1f : 0f, thick));
            }
        }
        for (int r = 0; r < rings; r++)
            for (int k = 0; k < around; k++)
            {
                int p = from + r * (around + 1) + k, q = p + around + 1;
                piece.tris.AddRange(new[] { p, q, p + 1, p + 1, q, q + 1 });
            }
        int tip = piece.at.Count;
        piece.at.Add(b + bow * 0f);
        piece.normal.Add(way);
        piece.tint.Add(new Vector4(0f, length, tone, RiverThings.Wood));
        piece.more.Add(new Vector4(b.y - t.level, tone, 2f, thickB));
        for (int k = 0; k < around; k++) piece.tris.AddRange(new[] { from + rings * (around + 1) + k, tip, from + rings * (around + 1) + k + 1 });
    }
}
