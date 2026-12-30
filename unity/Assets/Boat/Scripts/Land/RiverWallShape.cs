// The shape of a wall of rock by a river (#1756, #1770): broken as the cliffs round it are, in piers of uneven width that stand out or lie back, each pier in beds of its own, each bed split into one to three blocks with a face, a ledge on top and two sides. The same blocks at every fineness, so nothing jumps as one comes near; close by its faces are dented. What stands over the ground behind goes back into it.
using System.Collections.Generic;
using UnityEngine;

public static class RiverWallShape
{
    public const float PierLeast = 2f, PierMost = 6.5f, BedLeast = 0.8f, BedMost = 6f, Deep = 1.7f, ShelfDeep = 3f, Sample = 0.5f, Under = 0.3f, StandsOut = 2.2f, Slants = 0.5f, Laps = 0.12f, LeansBack = 0.2f, Dent = 0.5f, DentDeep = 0.17f;

    public sealed class Told
    {
        public RiverPieces.Piece piece;
        public RiverWall wall;
        public Color rock;
        public int level;
        public Vector2[] line, outs;
        public float[] tops, feet;
        public float every, low, one, lip = float.MaxValue;

        public void Corner(Vector3 p, Vector3 n, float tone, float kind, float shade = 1f) => RiverWallShape.Corner(this, p, n, tone, kind, shade);

        public int Across => line.Length - 1;

        public float Long => Across * every;

        float On(float along, out int k)
        {
            float f = Mathf.Clamp(along / every, 0f, Across - 0.001f);
            k = (int)f;
            return f - k;
        }

        public float Top(float along)
        {
            float t = On(along, out int k);
            return Mathf.Lerp(tops[k], tops[k + 1], t);
        }

        public float Foot(float along)
        {
            float t = On(along, out int k);
            return Mathf.Lerp(feet[k], feet[k + 1], t);
        }

        public Vector2 At(float along, float out_)
        {
            float t = On(along, out int k);
            return Vector2.Lerp(line[k], line[k + 1], t) + Vector2.Lerp(outs[k], outs[k + 1], t) * out_;
        }
    }

    static readonly Vector3 Basalt = LayerPage.UnlikeFlows.colour;

    static Told Tell(RiverPieces.Piece piece, RiverWall wall, Color rock, int level)
    {
        var line = new List<Vector2>();
        for (int k = 1; k < wall.line.Count; k++)
        {
            int parts = Mathf.Max(1, Mathf.CeilToInt((wall.line[k] - wall.line[k - 1]).magnitude / Sample));
            for (int n = 0; n < parts; n++) line.Add(Vector2.Lerp(wall.line[k - 1], wall.line[k], n / (float)parts));
        }
        line.Add(wall.line[wall.line.Count - 1]);
        for (int round = 0; round < (wall.blocks < 1f ? 4 : 9); round++)
            for (int k = 1; k < line.Count - 1; k++) line[k] = line[k] * 0.5f + (line[k - 1] + line[k + 1]) * 0.25f;
        var told = new Told { piece = piece, wall = wall, rock = rock, level = level, line = line.ToArray(), one = wall.blocks, tops = new float[line.Count], feet = new float[line.Count], outs = new Vector2[line.Count] };
        float whole = 0f;
        for (int k = 1; k < line.Count; k++) whole += (line[k] - line[k - 1]).magnitude;
        told.every = whole / told.Across;
        GridRows.Each(line.Count, k =>
        {
            var way = (line[Mathf.Min(k + 2, told.Across)] - line[Mathf.Max(k - 2, 0)]).normalized;
            told.outs[k] = new Vector2(way.y, -way.x);
            told.feet[k] = wall.footAt != null ? wall.footAt(line[k]) : wall.foot;
            told.tops[k] = Mathf.Max(wall.top(line[k]), told.feet[k] + 0.1f);
        });
        told.low = Mathf.Min(told.feet);
        for (int k = 0; k < line.Count && wall.sprayTo > 0f; k++)
            if ((line[k] - wall.sprayFrom).magnitude < 4f) told.lip = Mathf.Min(told.lip, told.tops[k]);
        return told;
    }

    static float U(Told t, int a, int b, int what) => RiverNoise.Hash(t.wall.seed + 500 + what, a, b);

    public static void Into(RiverPieces.Piece piece, RiverWall wall, Color rock, int level)
    {
        var told = Tell(piece, wall, rock, level);
        if (wall.columned)
        {
            RiverColumns.Into(piece, told);
            return;
        }
        float along = 0f;
        for (int pier = 0; along < told.Long - 0.05f; pier++)
        {
            float wide = Mathf.Lerp(PierLeast, PierMost, U(told, pier, 0, 0) * U(told, pier, 1, 0) + 0.25f * U(told, pier, 2, 0)) * told.one, end = Mathf.Min(along + wide, told.Long);
            if (told.Long - end < PierLeast * 0.5f * told.one) end = told.Long;
            Pier(told, pier, along, end);
            along = end;
        }
    }

    static void Pier(Told t, int pier, float from, float to)
    {
        float stands = StandsOut * (U(t, pier, 0, 1) - 0.42f) + 1.7f * RiverNoise.Along(t.wall.seed + 2, from / t.one / 11f), dips = 0.3f * (U(t, pier, 0, 2) - 0.5f);
        float foot = Mathf.Min(t.Foot(from), t.Foot(to)), up = foot - U(t, pier, 0, 3) * BedLeast * t.one, sky = Mathf.Max(t.Top(from), Mathf.Max(t.Top(to), t.Top((from + to) * 0.5f)));
        for (int bed = 0; up < sky - 0.04f; bed++)
        {
            float u = U(t, pier, bed, 4), high = Mathf.Lerp(BedLeast, BedMost, u * u) * t.one, wide = (to - from) / t.one;
            int blocks = Mathf.Clamp(1 + (int)(U(t, pier, bed, 5) * wide / 2.4f), 1, 3);
            float own = stands + 0.75f * (U(t, pier, bed, 6) - 0.5f), at = from;
            for (int n = 0; n < blocks; n++)
            {
                float next = n == blocks - 1 ? to : Mathf.Lerp(from, to, (n + 1f + 0.55f * (U(t, pier * 7 + n, bed, 7) - 0.5f)) / blocks);
                Block(t, pier * 7 + n, bed, at, next, up, high, own, dips);
                at = next;
            }
            up += high;
        }
    }

    static float Hollowed(Told t, Vector2 p, float over)
    {
        var w = t.wall;
        if (w.hollowDeep <= 0f) return 0f;
        float near = (p - w.hollow).magnitude;
        return w.hollowDeep * RiverNoise.Ease(w.hollowWide, w.hollowWide * 0.35f, near) * RiverNoise.Ease(w.hollowHigh, w.hollowHigh * 0.6f, over);
    }

    static void Block(Told t, int a, int bed, float from, float to, float up, float high, float own, float dips)
    {
        float middle = (from + to) * 0.5f, skyA = t.Top(from), skyB = t.Top(to), one = t.one;
        if (Mathf.Max(up, t.Foot(middle) - 0.6f) > Mathf.Max(skyA, skyB) - 0.04f || up + high < t.Foot(middle) - 0.2f) return;
        float over = (up - t.low) / one, back = LeansBack * (up + high * 0.5f - Mathf.Lerp(t.Foot(from), t.Foot(to), 0.5f)) / one * t.wall.leans;
        float face = (own + 0.8f * (U(t, a, bed, 8) - 0.5f) + (U(t, a, bed, 9) < 0.13f ? -0.7f : 0f) - back) * one - Hollowed(t, t.At(middle, 0f), over * one);
        float turnA = 0.4f * one * (U(t, a, bed, 10) - 0.5f), turnB = 0.4f * one * (U(t, a, bed, 11) - 0.5f), tips = 0.12f * high * U(t, a, bed, 12), tilt = dips * (to - from) + 0.5f * one * (U(t, a, bed, 13) - 0.5f);
        bool last = up + high > Mathf.Min(skyA, skyB) - 0.12f * one;
        float deep = (last ? ShelfDeep : Deep) * one, ragged = 0.3f * one * U(t, a, bed, 14);
        float topA = up + high - tilt * 0.5f, topB = up + high + tilt * 0.5f, low = up - 0.4f * one, slantA = Slants * one * (U(t, a, bed, 16) - 0.5f), slantB = Slants * one * (U(t, a, bed, 17) - 0.5f), lap = Laps * one;
        if (last) (topA, topB) = (Mathf.Max(Mathf.Min(topA, skyA + ragged), up + 0.05f), Mathf.Max(Mathf.Min(topB, skyB + ragged), up + 0.05f));
        Vector2 fa = t.At(from - lap + slantA, face + turnA), fb = t.At(to + lap + slantB, face + turnB), ta = t.At(from - lap - slantA, face + turnA - tips), tb = t.At(to + lap - slantB, face + turnB - tips), ba = t.At(from, face - deep), bb = t.At(to, face - deep);
        Vector3 lowA = new(fa.x, low, fa.y), lowB = new(fb.x, low, fb.y), highA = new(ta.x, topA, ta.y), highB = new(tb.x, topB, tb.y), backA = new(ba.x, topA, ba.y), backB = new(bb.x, topB, bb.y);
        if (last)
        {
            backA.y = Mathf.Min(topA + 0.12f * one, t.wall.under(ba) - Under);
            backB.y = Mathf.Min(topB + 0.12f * one, t.wall.under(bb) - Under);
        }
        float tone = U(t, a, bed, 15);
        var out_ = t.At(middle, 1f) - t.At(middle, 0f);
        var way = new Vector3(-out_.y, 0f, out_.x);
        var facing = new Vector3(out_.x, 0.1f, out_.y);
        Face(t, lowA, lowB, highB, highA, facing, tone);
        Quad(t, highA, highB, backB, backA, Vector3.up, tone);
        Vector3 deepA = new(ba.x, low, ba.y), deepB = new(bb.x, low, bb.y);
        Quad(t, lowA, highA, backA, deepA, -way, tone);
        Quad(t, lowB, highB, backB, deepB, way, tone);
        if (U(t, a, bed, 9) >= 0.13f && t.level < 2) Quad(t, lowA, lowB, deepB, deepA, Vector3.down, tone);
    }

    static void Face(Told t, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 toward, float tone)
    {
        int across = t.level > 0 ? 1 : Mathf.Clamp(Mathf.CeilToInt((b - a).magnitude / Dent), 1, 9), up = t.level > 0 ? 1 : Mathf.Clamp(Mathf.CeilToInt((d - a).magnitude / Dent), 1, 9);
        if (across == 1 && up == 1)
        {
            Quad(t, a, b, c, d, toward, tone);
            return;
        }
        toward = toward.normalized;
        var at = new Vector3[(across + 1) * (up + 1)];
        for (int k = 0; k < at.Length; k++)
        {
            int i = k % (across + 1), j = k / (across + 1);
            bool edge = i == 0 || j == 0 || i == across || j == up;
            float u = (i + (edge ? 0f : 0.7f * (Salted(t, a, k, 17) - 0.5f))) / across, v = (j + (edge ? 0f : 0.7f * (Salted(t, a, k, 18) - 0.5f))) / up;
            var p = Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v);
            at[k] = p + toward * (DentDeep * (RiverNoise.At(t.wall.seed + 520, p.x * 1.9f + p.y * 0.8f, p.z * 1.9f - p.y * 1.3f) + 0.5f * (Salted(t, a, k, 19) - 0.5f)) * (edge ? 0.35f : 1f));
        }
        for (int j = 0; j < up; j++)
            for (int i = 0; i < across; i++)
            {
                int k = j * (across + 1) + i;
                if (((i + j) & 1) == 0) Quad(t, at[k], at[k + 1], at[k + across + 2], at[k + across + 1], toward, tone);
                else Quad(t, at[k + 1], at[k + across + 2], at[k + across + 1], at[k], toward, tone);
            }
    }

    static float Salted(Told t, Vector3 a, int k, int what) => RiverNoise.Hash(t.wall.seed + 500 + what, (int)(a.x * 16f) * 31 + (int)(a.z * 16f), (int)(a.y * 16f) * 101 + k);

    static void Quad(Told t, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 toward, float tone)
    {
        Tri(t, a, b, c, toward, tone);
        Tri(t, a, c, d, toward, tone);
    }

    static void Tri(Told t, Vector3 a, Vector3 b, Vector3 c, Vector3 toward, float tone)
    {
        var n = Vector3.Cross(b - a, c - a);
        if (n.sqrMagnitude < 1e-8f) return;
        if (Vector3.Dot(n, toward) < 0f) (b, c, n) = (c, b, -n);
        n = n.normalized;
        foreach (var p in new[] { a, b, c })
        {
            t.piece.tris.Add(t.piece.at.Count);
            Corner(t, p, n, tone, RiverThings.Wall);
        }
    }

    static void Corner(Told t, Vector3 p, Vector3 n, float tone, float kind, float shade = 1f)
    {
        var wall = t.wall;
        float h = p.y - t.low, streak = RiverNoise.Ease(0.15f, 0.6f, RiverNoise.At(wall.seed + 12, p.x / (1.7f * t.one), p.z / (1.7f * t.one)) + 0.4f * RiverNoise.Along(wall.seed + 13, h / 7f));
        var c = Color.Lerp(Color.Lerp(t.rock, new Color(0.60f, 0.56f, 0.49f), 0.15f + 0.4f * tone), new Color(0.27f, 0.27f, 0.25f), 0.35f * streak).linear;
        float spray = wall.sprayTo > 0f ? RiverNoise.Ease(wall.sprayTo, wall.sprayTo * 0.3f, (new Vector2(p.x, p.z) - wall.sprayFrom).magnitude + (wall.columned ? 0f : 0.9f) * RiverNoise.At(wall.seed + 16, p.x / 1.3f + p.y, p.z / 1.3f)) : 0f;
        float over = wall.footAt != null ? Mathf.Clamp(p.y - wall.foot - 0.6f, 0.02f, 3f) : Mathf.Max(h / t.one - 1.2f, 0.3f);
        t.piece.at.Add(p);
        t.piece.normal.Add(n);
        t.piece.tint.Add(wall.columned ? new Vector4(Basalt.x * shade, Basalt.y * shade, Basalt.z * shade, kind) : new Vector4(c.r, c.g, c.b, kind));
        t.piece.more.Add(new Vector4(over, 0.4f * tone, 1.4f + spray, 0.3f));
    }
}
