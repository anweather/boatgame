using System;
using System.Collections.Generic;
using UnityEngine;

// The parts the stilt city's landing quarter is made of (docs/design/studies/city-from-ground/quarters/stilt/), each laid into a building kit recipe from the city's own stuff: a red mangrove stilt, dark and oyster-crusted under the high water's line, some with their prop roots left on; a deck of black mangrove planks; a roof of folded nipa in courses over a sagging ridge whose ends lean out like a canoe's stem, and a round or square one that flares to its eave; a daubed wall limed with burnt shell, worn back to the mud at its foot, with its openings and its propped shutters; the canoe, the lamp of wax in a shell, and the goods, nets and cloths of the place. Heights are the recipe's own; a part that meets the tide is told the sea's height in them.
public static class StiltParts
{
    public const string Mangrove = "stilt.mangrove", Black = "stilt.blackwood", Nipa = "stilt.nipa", Mud = "stilt.mud", Shell = "stilt.shell", Tannin = "stilt.tannin", Wax = "stilt.wax";
    public const string GreyNipa = "stilt.greynipa", OldNipa = "stilt.oldnipa", GreyPole = "stilt.greypole", Leaf = "stilt.leaf", Young = "stilt.youngleaf", Limed = CityLooks.OldLimewash, Mat = CityLooks.OldPlait, Pale = CityLooks.OldPlank;
    public const float Board = 0.17f, PlankWide = 0.29f;

    public static float U(int seed, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

    public static float Between(float lo, float hi, float u) => lo + (hi - lo) * u;

    public static void Bar(KitRecipe r, string look, Vector3 a, Vector3 b, float thick, SolidShape shape = SolidShape.Round) => Slat(r, look, a, b, thick, thick, Vector3.up, shape);

    public static void Slat(KitRecipe r, string look, Vector3 a, Vector3 b, float wide, float thick, Vector3 up, SolidShape shape = SolidShape.Box)
    {
        var d = b - a;
        float l = d.magnitude;
        if (l < 1e-3f) return;
        var y = d / l;
        var n = up - y * Vector3.Dot(up, y);
        if (n.sqrMagnitude < 1e-5f) n = Vector3.right - y * y.x;
        if (n.sqrMagnitude < 1e-5f) n = Vector3.forward - y * y.z;
        r.Add(shape, look, (a + b) * 0.5f, new Vector3(wide, l, thick), Quaternion.LookRotation(n.normalized, y));
    }

    public static void Tile(KitRecipe r, string look, Vector3 low, Vector3 high, Vector3 along, float thick, float lift)
    {
        var up = high - low;
        float l = up.magnitude, w = along.magnitude;
        if (l < 1e-3f || w < 1e-3f) return;
        var x = along / w;
        var z = (up - x * Vector3.Dot(up, x)).normalized;
        var n = Vector3.Cross(z, x);
        if (n.y < 0f) n = -n;
        var tilted = (z * l - n * lift).normalized;
        var flat = Vector3.Cross(tilted, x);
        if (flat.y < 0f) flat = -flat;
        r.Add(SolidShape.Box, look, (low + high) * 0.5f + n * (lift * 0.5f), new Vector3(w, thick, l), Quaternion.LookRotation(tilted, flat));
    }

    static readonly float[] Rings = { -1.5f, 0.24f };

    public static void Stilt(KitRecipe r, Vector3 foot, Vector3 head, float thick, float sea, int seed, bool rooted = false, string look = Mangrove)
    {
        r.Begin(KitPart.Post, look);
        Tided(r, foot, head, thick * 1.06f, sea, seed, 7, GrownShown.Whole);
        Tided(r, foot, head, thick * 1.12f, sea, seed, 4, GrownShown.Plain);
        if (sea - foot.y > 0.2f && sea < head.y && U(seed, 0, 5104) < 0.6f)
        {
            float a = 6.283f * U(seed, 0, 5101), y = Between(sea - 0.5f, sea - 0.06f, U(seed, 0, 5102)), s = 0.12f + 0.08f * U(seed, 0, 5103);
            if (y > foot.y) r.Add(SolidShape.Box, Shell, Vector3.Lerp(foot, head, (y - foot.y) / (head.y - foot.y)) + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (thick * 0.55f), new Vector3(s, s * 0.8f, s * 0.6f), Quaternion.Euler(30f * U(seed, 0, 5105), a * Mathf.Rad2Deg, 25f));
        }
        if (!rooted) return;
        for (int k = 0; k < 3; k++)
        {
            float a = 6.283f * (k + 0.6f * U(seed, k, 5106)) / 3f, reach = 0.6f + 0.55f * U(seed, k, 5107), high = Mathf.Min(head.y - 0.3f, foot.y + 0.8f + 0.5f * U(seed, k, 5108));
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var from = Vector3.Lerp(foot, head, (high - foot.y) / (head.y - foot.y));
            var knee = from + way * (reach * 0.62f) + Vector3.down * ((high - foot.y) * 0.3f);
            new Grown(r) { painted = (i, j) => new Vector2((k + i / 5f) / TidePaint.Posts, TidePaint.PostUp(new[] { from.y, knee.y, foot.y }[j] - sea)) }.Tube(new[] { from, knee, new Vector3(foot.x + way.x * reach, foot.y, foot.z + way.z * reach) }, t => thick * (0.21f - 0.03f * t), 5, (_, _) => CityLooks.StiltPost, null, false);
        }
    }

    static void Tided(KitRecipe r, Vector3 foot, Vector3 head, float thick, float sea, int seed, int sides, GrownShown shown)
    {
        var ups = new List<float> { foot.y };
        foreach (float y in Rings)
            if (sea + y > foot.y + 0.05f && sea + y < head.y - 0.05f && (y > 0f || shown == GrownShown.Whole)) ups.Add(sea + y);
        ups.Add(head.y);
        var way = (head - foot).normalized;
        var x = Vector3.Cross(way, Vector3.forward).normalized;
        var z = Vector3.Cross(x, way);
        var p = new Vector3[sides + 1, ups.Count];
        var n = new Vector3[sides + 1, ups.Count];
        var uv = new Vector2[sides + 1, ups.Count];
        int post = (int)(U(seed, 9, 5109) * (TidePaint.Posts - 0.01f));
        for (int i = 0; i <= sides; i++)
            for (int j = 0; j < ups.Count; j++)
            {
                float a = 2f * Mathf.PI * (i % sides) / sides;
                n[i, j] = x * Mathf.Cos(a) + z * Mathf.Sin(a);
                p[i, j] = Vector3.Lerp(foot, head, (ups[j] - foot.y) / (head.y - foot.y)) + n[i, j] * (thick * 0.5f * (1.04f - 0.08f * j / (ups.Count - 1f)));
                uv[i, j] = new Vector2((post + i / (float)sides) / TidePaint.Posts, TidePaint.PostUp(ups[j] - sea));
            }
        new Grown(r) { shown = shown }.Of(CityLooks.StiltPost).Painted(p, n, uv);
    }

    public static string BoardLook(int seed, int k, float worn = 0.16f)
    {
        float pick = U(seed, k, 5111);
        return pick < worn ? Pale : pick < worn + 0.12f ? GreyPole : Black;
    }

    public static void Deck(KitRecipe r, float x0, float z0, float x1, float z1, float top, bool acrossX, int seed, float worn = 0.16f, float past = 0.07f)
    {
        r.Begin(KitPart.Decking, Black);
        string look = worn > 0.27f ? CityLooks.StiltBoardsPale : CityLooks.StiltBoards;
        var size = new Vector3(x1 - x0 + past, Board, z1 - z0);
        var at = new Vector3((x0 + x1) * 0.5f, top - Board * 0.5f, (z0 + z1) * 0.5f);
        if (acrossX) r.Add(SolidShape.Box, look, at, size, Quaternion.identity);
        else r.Add(SolidShape.Box, look, at, new Vector3(z1 - z0 + past, Board, x1 - x0), Quaternion.Euler(0f, 90f, 0f));
        float run = acrossX ? z1 - z0 : x1 - x0;
        for (float a = 0.4f + 1.6f * U(seed, 0, 5113); a < run - 0.3f; a += 1.4f + 2.2f * U(seed, (int)(a * 10f), 5114))
        {
            float p = 0.05f + past * U(seed, (int)(a * 10f), 5115), q = 0.05f + past * U(seed, (int)(a * 10f), 5116), y = top - 0.03f;
            string own = BoardLook(seed, (int)(a * 10f), worn);
            if (acrossX) r.Box(own, new Vector3(x0 - p, y - Board, z0 + a), new Vector3(x1 + q, y, z0 + a + PlankWide - 0.02f));
            else r.Box(own, new Vector3(x0 + a, y - Board, z0 - p), new Vector3(x0 + a + PlankWide - 0.02f, y, z1 + q));
        }
    }

    public static void Under(KitRecipe r, float x0, float z0, float x1, float z1, float top, Func<Vector2, float> below, float sea, int seed, float every = 2.4f, float thick = 0.21f, bool collars = false, float roots = 0.3f)
    {
        int nx = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / every)), nz = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / every)), n = 0;
        float lid = top - Board - 0.02f;
        for (int j = 0; j <= nz; j++)
        {
            float z = Mathf.Lerp(z0 + 0.12f, z1 - 0.12f, (float)j / nz);
            r.Begin(KitPart.Beam, Mangrove);
            Bar(r, Mangrove, new Vector3(x0 - 0.25f, lid - 0.1f, z), new Vector3(x1 + 0.25f, lid - 0.1f, z), 0.19f);
            for (int i = 0; i <= nx; i++, n++)
            {
                float x = Mathf.Lerp(x0 + 0.12f, x1 - 0.12f, (float)i / nx), lean = 0.16f * (U(seed, n, 5121) - 0.5f), out_ = i == 0 ? -0.12f : i == nx ? 0.12f : 0f;
                float g = below(new Vector2(x, z)) - 0.35f;
                bool edge = i == 0 || i == nx || j == 0 || j == nz;
                Stilt(r, new Vector3(x + out_ + lean, g, z + 0.16f * (U(seed, n, 5122) - 0.5f)), new Vector3(x, lid - 0.12f, z), thick * (0.9f + 0.25f * U(seed, n, 5123)), sea, seed * 7 + n, edge && U(seed, n, 5124) < roots);
                if (collars) r.Add(SolidShape.Cone, Shell, new Vector3(x, lid - 0.75f, z), new Vector3(0.75f, 0.24f, 0.75f), Quaternion.identity);
            }
        }
        if (nz > 0 && lid - below(new Vector2((x0 + x1) * 0.5f, z0)) > 1.4f)
            foreach (float x in new[] { x0 + 0.12f, x1 - 0.12f })
                for (int j = 0; j < nz; j += 2)
                {
                    float za = Mathf.Lerp(z0 + 0.12f, z1 - 0.12f, (float)j / nz), zb = Mathf.Lerp(z0 + 0.12f, z1 - 0.12f, (j + 1f) / nz);
                    Bar(r, Mangrove, new Vector3(x, lid - 0.25f, za), new Vector3(x, Mathf.Max(sea + 0.2f, below(new Vector2(x, zb)) + 0.4f), zb), 0.1f);
                }
    }

    public readonly struct Roof
    {
        public readonly bool alongZ;
        public readonly float a0, a1, l0, l1, y, rise, over, before, after, sag, prow, stern;

        public Roof(bool alongZ, float a0, float a1, float l0, float l1, float y, float rise, float over, float before, float after, float sag, float prow, float stern)
        {
            this.alongZ = alongZ;
            this.a0 = a0;
            this.a1 = a1;
            this.l0 = l0;
            this.l1 = l1;
            this.y = y;
            this.rise = rise;
            this.over = over;
            this.before = before;
            this.after = after;
            this.sag = sag;
            this.prow = prow;
            this.stern = stern;
        }

        static float Curve(float v) => 0.76f * v + 0.24f * v * v;

        public float Half => (a1 - a0) * 0.5f + over;

        float Scale => rise / (1f - Curve(over / Half));

        public float High(float v, float t)
        {
            float end = 2f * t - 1f, up = Scale * (1f + sag * (end < 0f ? 1f : 0.7f) * end * end * v);
            return y - Curve(over / Half) * Scale + Curve(v) * up;
        }

        public float Along(float v, float t)
        {
            float end = 2f * t - 1f;
            return Mathf.Lerp(l0 - before, l1 + after, t) + (end < 0f ? -prow * v * end * end : stern * v * end * end);
        }

        public Vector3 At(int side, float v, float t)
        {
            float a = (a0 + a1) * 0.5f + side * Half * (1f - v), l = Along(v, t);
            return alongZ ? new Vector3(a, High(v, t), l) : new Vector3(l, High(v, t), a);
        }

        public float HalfAt(float height, float t)
        {
            float lo = 0f, hi = 1f;
            for (int k = 0; k < 14; k++)
            {
                float mid = (lo + hi) * 0.5f;
                if (High(mid, t) < height) lo = mid;
                else hi = mid;
            }
            return Half * (1f - lo);
        }

        public float TAt(float l) => Mathf.Clamp01((l - l0 + before) / (l1 + after - l0 + before));
    }

    public static int AgeOf(string look) => look == OldNipa ? 2 : look == GreyNipa ? 1 : 0;

    const float Lift = 0.075f;

    public static void Leafed(KitRecipe r, string look, Vector3 low, Vector3 high, Vector3 along, int seed, int k) => Course(r, 1, i => (low + along * (i - 0.5f), high + along * (i - 0.5f)), _ => AgeOf(look), seed, k, GrownShown.Always);

    public static void Course(KitRecipe r, int parts, Func<int, (Vector3 low, Vector3 high)> at, Func<int, int> age, int seed, int k, GrownShown shown = GrownShown.Whole)
    {
        var skin = new Grown(r) { within = r.Within, shown = shown }.Of(CityLooks.StiltLeaf);
        float along = U(seed, k, 5241);
        for (int i = 0; i < parts; i++)
        {
            var (a, d) = at(i);
            var (b, c) = at(i + 1);
            float wide = ((b + c) - (a + d)).magnitude * 0.5f;
            var n = Vector3.Cross(d - a, b - a).normalized;
            if (n.y < 0f) n = -n;
            Vector3 la = a + n * Lift, lb = b + n * Lift;
            int row = (int)(3.99f * U(seed, k, 5243)), old = age(i);
            float u0 = along, u1 = along + wide / TidePaint.LeafRun;
            along = u1;
            Quad(skin, la, lb, c, d, n, new Vector2(u0, TidePaint.LeafUp(old, row, 0f)), new Vector2(u1, TidePaint.LeafUp(old, row, 0f)), new Vector2(u1, TidePaint.LeafUp(old, row, 1f)), new Vector2(u0, TidePaint.LeafUp(old, row, 1f)));
            var out_ = -(d + c - a - b).normalized;
            Quad(skin, a, b, lb, la, out_, new Vector2(u0, TidePaint.LeafUp(old, row, 0f)), new Vector2(u1, TidePaint.LeafUp(old, row, 0f)), new Vector2(u1, TidePaint.LeafUp(old, row, 0.12f)), new Vector2(u0, TidePaint.LeafUp(old, row, 0.12f)));
            Quad(skin, a, b, c, d, -n, new Vector2(u0, TidePaint.LeafUp(2, row, 0.1f)), new Vector2(u1, TidePaint.LeafUp(2, row, 0.1f)), new Vector2(u1, TidePaint.LeafUp(2, row, 0.9f)), new Vector2(u0, TidePaint.LeafUp(2, row, 0.9f)));
        }
    }

    public static void Slope(KitRecipe r, int parts, int courses, Func<int, float, Vector3> at, Func<int, float, int> age, int seed, bool closed = false)
    {
        var g = new Grown(r) { shown = GrownShown.Plain };
        var skin = g.Of(CityLooks.StiltLeaf);
        int bands = Mathf.Max(1, Mathf.CeilToInt(courses / (float)TidePaint.Courses));
        float along = U(seed, 7, 5241);
        for (int i = 0; i < parts; i++)
        {
            float wide = (at(i + 1, 0f) - at(i, 0f)).magnitude / TidePaint.LeafRun;
            for (int b = 0; b < bands; b++)
            {
                float v0 = (float)b / bands, v1 = (b + 1f) / bands;
                Vector3 p = at(i, v0), q = at(i + 1, v0), s = at(i + 1, v1), t = at(i, v1), n = Vector3.Cross(t - p + s - q, q - p + s - t).normalized;
                if (n.y < 0f) n = -n;
                float low = (age(i, (v0 + v1) * 0.5f) * TidePaint.Courses + 0.01f) / TidePaint.Rows, high = low + (TidePaint.Courses - 0.02f) / TidePaint.Rows;
                foreach (float side in new[] { 1f, -1f }) Quad(skin, p, q, s, t, n * side, new Vector2(along, low), new Vector2(along + wide, low), new Vector2(along + wide, high), new Vector2(along, high));
            }
            along += wide;
        }
    }

    static void Quad(GrownSkin s, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud) => s.Painted(new[,] { { a, d }, { b, c } }, new[,] { { n, n }, { n, n } }, new[,] { { ua, ud }, { ub, uc } });

    public static void Fringe(KitRecipe r, int teeth, Func<float, Vector3> along, Func<float, Vector3> out_, float least, float most, int age, int seed)
    {
        var skin = new Grown(r) { shown = GrownShown.Whole }.Of(CityLooks.StiltLeaf);
        float u = U(seed, 3, 5137), length = 0f;
        for (int i = 0; i < teeth; i++) length += (along((i + 1f) / teeth) - along((float)i / teeth)).magnitude;
        for (int i = 0; i < teeth; i++)
        {
            float t0 = (float)i / teeth, t1 = (i + 1f) / teeth, mid = t0 + (0.25f + 0.5f * U(seed, i, 5138)) / teeth, drop = Between(least, most, U(seed, i, 5139)), w = length / teeth / TidePaint.LeafRun;
            Vector3 a = along(t0) + out_(t0) * 0.02f, b = along(t1) + out_(t1) * 0.02f, tip = along(mid) + out_(mid) * (drop * 0.45f) + Vector3.down * drop, blunt = (b - a) * (0.16f + 0.2f * U(seed, i, 5140)), n = (out_(mid) + Vector3.up * 0.5f).normalized;
            float high = TidePaint.LeafUp(age, i % 3, 0.75f), low = TidePaint.LeafUp(age, i % 3, 0.35f), at = u + w * i;
            foreach (float side in new[] { 1f, -1f })
            {
                int first = skin.vertices.Count;
                foreach (var (p, uv) in new[] { (a, new Vector2(at, high)), (b, new Vector2(at + w, high)), (tip + blunt, new Vector2(at + w * 0.75f, low)), (tip - blunt, new Vector2(at + w * 0.25f, low)) })
                {
                    GrownSkin.Lay(skin.uvs, skin.vertices.Count, uv);
                    skin.vertices.Add(p);
                    skin.normals.Add(n * side);
                }
                bool turned = Vector3.Dot(Vector3.Cross(b - a, tip - a), n * side) < 0f;
                skin.triangles.AddRange(turned ? new[] { first, first + 2, first + 1, first, first + 3, first + 2 } : new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }
        }
    }

    public static string Thatched(int seed, float u, float v, int k, float age)
    {
        float patch = 0.5f + 0.42f * KitNoise.Noise(u * 0.5f + seed * 3.7f, v * 0.9f, 5131) + 0.5f * (U(seed, k, 5133) - 0.5f);
        return age < 0.45f ? (patch < 0.3f + age ? GreyNipa : Nipa) : patch < age - 0.12f ? OldNipa : GreyNipa;
    }

    public static void Gabled(KitRecipe r, Roof f, int seed, float age = 0.4f, bool horns = true, float course = 0.46f, float strip = 1.5f)
    {
        r.Begin(KitPart.ShingleRoof, Nipa);
        float slope = Vector3.Distance(f.At(1, 0f, 0.5f), f.At(1, 1f, 0.5f)), run = f.l1 - f.l0 + f.before + f.after;
        int rows = Mathf.Max(3, Mathf.RoundToInt(slope / course)), n = Mathf.Max(3, Mathf.RoundToInt(run / strip));
        for (int side = -1; side <= 1; side += 2)
            for (int c = 0; c < rows; c++)
            {
                float v0 = Mathf.Max(0f, (float)c / rows - 0.03f / slope * U(seed, c, 5135)), v1 = Mathf.Min(1f, (c + 1.12f) / rows);
                int own = side * 40 + c;
                Course(r, n, i => (f.At(side, v0, (float)i / n), f.At(side, v1, (float)i / n)), i => AgeOf(Thatched(seed + side, (i + 0.5f) / n * run, (float)c / rows * slope * 0.4f, own * 31 + i, age)), seed, own);
            }
        for (int side = -1; side <= 1; side += 2)
        {
            int hand = side, few = Mathf.Max(3, Mathf.RoundToInt(run / 3.2f));
            Slope(r, few, rows, (i, v) => f.At(hand, v, (float)i / few) + Vector3.up * (0.06f + 0.06f * v), (i, v) => AgeOf(Thatched(seed + hand, (i + 0.5f) / few * run, v * slope * 0.4f, hand * 7 + i, age)), seed + side);
        }
        for (int side = -1; side <= 1; side += 2)
        {
            int hand = side;
            var out_ = (f.At(side, 0f, 0.5f) - f.At(side, 0.1f, 0.5f)).normalized;
            Fringe(r, Mathf.RoundToInt(run / 0.13f), t => f.At(hand, 0.01f, t), _ => out_, 0.07f, 0.24f, age < 0.45f ? 1 : 2, seed * 3 + side);
        }
        int caps = Mathf.Max(3, Mathf.RoundToInt(run / 1.24f));
        for (int side = -1; side <= 1; side += 2)
        {
            int hand = side;
            Course(r, caps, i => (f.At(hand, 0.84f, (float)i / caps) + Vector3.up * 0.07f, f.At(hand, 1f, (float)i / caps) + Vector3.up * 0.13f), _ => age < 0.45f ? 1 : 2, seed + 91, side + 1);
        }
        for (int i = 0; i < caps; i++)
        {
            var top = f.At(1, 1f, (i + 0.5f) / caps) + Vector3.up * 0.2f;
            var across = f.alongZ ? Vector3.right : Vector3.forward;
            Bar(r, GreyPole, top - across * 0.42f + Vector3.down * 0.12f, top + across * 0.42f + Vector3.up * 0.1f, 0.06f);
        }
        r.Begin(KitPart.Beam, Mangrove);
        for (int end = 0; end < 2; end++)
            for (int side = -1; side <= 1; side += 2)
            {
                const int parts = 5;
                float t = end;
                for (int i = 0; i < parts; i++) Bar(r, Mangrove, f.At(side, (float)i / parts, t) + Vector3.up * 0.05f, f.At(side, (i + 1f) / parts, t) + Vector3.up * 0.05f, 0.14f);
                if (!horns) continue;
                var a = f.At(side, 0.9f, t);
                var b = f.At(side, 1f, t);
                Bar(r, Mangrove, b + Vector3.up * 0.05f, b + Vector3.up * 0.05f + (b - a).normalized * 0.75f + (f.alongZ ? Vector3.forward : Vector3.right) * (end == 0 ? -0.18f : 0.18f), 0.11f);
            }
    }

    public static void Gable(KitRecipe r, Roof f, float plane, float from, int seed, bool hole, string look = Mat, bool band = true)
    {
        r.Begin(KitPart.Panel, look);
        float t = f.TAt(plane), top = f.High(0.97f, t), row = 0.2f, mid = (f.a0 + f.a1) * 0.5f;
        int n = Mathf.Max(1, Mathf.CeilToInt((top - from) / row));
        void Strip(string l, float a, float b, float y0, float y1, float thick)
        {
            if (b - a < 0.03f) return;
            if (f.alongZ) r.Box(l, new Vector3(a, y0, plane - thick), new Vector3(b, y1, plane + thick));
            else r.Box(l, new Vector3(plane - thick, y0, a), new Vector3(plane + thick, y1, b));
        }
        var skin = new Grown(r).Of(CityLooks.StiltPlait);
        foreach (float face in new[] { -0.035f, 0.035f })
        {
            var p = new Vector3[4, n + 1];
            var normals = new Vector3[4, n + 1];
            var uv = new Vector2[4, n + 1];
            for (int k = 0; k <= n; k++)
            {
                float y = k == n ? top : from + k * row, half = Mathf.Max(0.01f, f.HalfAt(y, t) - 0.03f);
                for (int i = 0; i < 4; i++)
                {
                    float a = mid + (i == 0 ? -half : i == 3 ? half : Mathf.Min(half, 0.42f) * (i == 1 ? -1f : 1f));
                    p[i, k] = f.alongZ ? new Vector3(a, y, plane + face) : new Vector3(plane + face, y, a);
                    normals[i, k] = (f.alongZ ? Vector3.forward : Vector3.right) * Mathf.Sign(face);
                    uv[i, k] = new Vector2((a - f.a0) / 4.8f, (y - from) / 0.8f);
                }
            }
            skin.Painted(p, normals, uv, (i, k) => hole && i == 1 && k > 3 && k < 9 && f.HalfAt(from + (k + 0.35f) * row, t) - 0.03f > 0.7f);
        }
        if (band) Strip(Shell, mid - f.HalfAt(from + 0.14f, t) + 0.03f, mid + f.HalfAt(from + 0.14f, t) - 0.03f, from, from + 0.3f, 0.06f);
        Strip(GreyPole, mid - f.HalfAt(from, t), mid + f.HalfAt(from, t), from - 0.1f, from + 0.04f, 0.08f);
        if (!hole) return;
        float h0 = from + 4f * row, h1 = from + 9f * row;
        if (f.HalfAt(h1, t) < 0.7f) return;
        Strip(GreyPole, mid - 0.5f, mid + 0.5f, h0 - 0.04f, h0 + 0.05f, 0.08f);
        Strip(GreyPole, mid - 0.5f, mid + 0.5f, h1 - 0.02f, h1 + 0.07f, 0.08f);
        for (int k = -1; k <= 1; k++) Strip(GreyPole, mid + k * 0.21f - 0.03f, mid + k * 0.21f + 0.03f, h0, h1, 0.03f);
    }

    public static void Hat(KitRecipe r, Vector3 centre, Func<float, (float reach, float up)> line, int sides, float square, int seed, float age, float course = 0.5f, float strip = 0.95f, bool cap = true, int fringe = 0)
    {
        r.Begin(KitPart.ShingleRoof, Nipa);
        Vector3 On(float v, float a)
        {
            var (reach, up) = line(v);
            float c = Mathf.Cos(a), s = Mathf.Sin(a), box = 1f / Mathf.Max(Mathf.Abs(c), Mathf.Abs(s));
            return centre + new Vector3(c, 0f, s) * (reach * Mathf.Lerp(1f, box, square)) + Vector3.up * up;
        }
        float slope = 0f;
        for (int i = 0; i < 12; i++) slope += Vector3.Distance(On(i / 12f, 0f), On((i + 1f) / 12f, 0f));
        int rows = Mathf.Max(3, Mathf.RoundToInt(slope / course)), k = 0;
        float off = square > 0f ? Mathf.PI * 0.25f : 0f;
        for (int c = 0; c < rows; c++)
        {
            float v0 = (float)c / rows, v1 = Mathf.Min(1f, (c + 1.12f) / rows);
            float round = 2f * Mathf.PI * line(v0).reach;
            int n = square > 0f ? 4 * Mathf.Max(1, Mathf.RoundToInt(round / 4f / strip)) : Mathf.Max(sides, Mathf.RoundToInt(round / strip));
            float turn = off + (square > 0f ? 0f : (c % 2) * Mathf.PI / n);
            float A(int i) => turn + 2f * Mathf.PI * i / n;
            int first = k;
            Course(r, n, i => (On(v0, A(i)), On(v1, A(i))), i => AgeOf(Thatched(seed, A(i) * 2.2f, (float)c * course * 0.4f, first + i, age)), seed, 200 + c);
            k += n;
        }
        int few = square > 0f ? 4 * Mathf.Max(1, sides / 10) : Mathf.Max(8, sides / 2);
        Slope(r, few, rows, (i, v) => On(v, off + 2f * Mathf.PI * i / few) + Vector3.up * 0.06f, (i, v) => AgeOf(Thatched(seed, 6.283f * i / few * 2.2f, v * slope * 0.4f, i, age)), seed);
        if (fringe > 0) Fringe(r, fringe, t => On(0f, 2f * Mathf.PI * t), t => new Vector3(Mathf.Cos(2f * Mathf.PI * t), 0f, Mathf.Sin(2f * Mathf.PI * t)), 0.18f, 0.48f, 2, seed);
        if (!cap) return;
        var tip = On(1f, 0f);
        float at = line(1f).reach;
        r.Add(SolidShape.Cone, OldNipa, new Vector3(centre.x, tip.y + 0.35f, centre.z), new Vector3(at * 2f + 0.5f, 1f, at * 2f + 0.5f), Quaternion.identity);
    }

    public readonly struct Hole
    {
        public readonly float x, y, wide, high;

        public Hole(float middle, float y, float wide, float high)
        {
            x = middle - wide * 0.5f;
            this.y = y;
            this.wide = wide;
            this.high = high;
        }

        public float Middle => x + wide * 0.5f;
    }

    public static void Daubed(KitRecipe r, bool alongX, float a0, float a1, float plane, int outward, float foot, float top, string look, float worn, IReadOnlyList<Hole> holes, int seed, bool band = true)
    {
        const float t = 0.07f;
        void Piece(string l, float x0, float x1, float y0, float y1, float proud)
        {
            if (x1 - x0 < 0.02f || y1 - y0 < 0.02f) return;
            float inner = proud > 0f ? 0f : t, lo = plane + (outward < 0 ? -t - proud : -inner), hi = plane + (outward < 0 ? inner : t + proud);
            if (alongX) r.Box(l, new Vector3(x0, y0, lo), new Vector3(x1, y1, hi));
            else r.Box(l, new Vector3(lo, y0, x0), new Vector3(hi, y1, x1));
        }
        string laid = look == Limed && foot < 0.05f ? worn > 0f && worn < 0.3f ? CityLooks.StiltLimeFresh : worn > 0f ? CityLooks.StiltLime : look : look == CityLooks.Limewash && worn > 0f && foot < 0.05f ? CityLooks.StiltLimeFresh : look == Mud ? CityLooks.StiltMudWall : look;
        r.Begin(KitPart.Wall, look);
        var cuts = new List<float> { a0, a1 };
        foreach (var h in holes)
        {
            cuts.Add(h.x);
            cuts.Add(h.x + h.wide);
        }
        cuts.Sort();
        void Solid(string l, float y0, float y1, float proud, float from, float to)
        {
            for (int i = 1; i < cuts.Count; i++)
            {
                float x0 = Mathf.Max(from, cuts[i - 1]), x1 = Mathf.Min(to, cuts[i]), m = (x0 + x1) * 0.5f, y = y0;
                if (x1 - x0 < 0.02f) continue;
                foreach (var h in holes)
                {
                    if (m < h.x || m > h.x + h.wide) continue;
                    Piece(l, x0, x1, y, Mathf.Min(y1, h.y), proud);
                    y = Mathf.Max(y, h.y + h.high);
                }
                Piece(l, x0, x1, y, y1, proud);
            }
        }
        Solid(laid, foot, top, 0f, a0, a1);
        if (band) Solid(Shell, top - 0.3f, top - 0.04f, 0.045f, a0, a1);
    }

    public static void Framed(KitRecipe r, bool alongX, float plane, int outward, Hole h, bool shutter, float prop, int seed, string mat = Mat)
    {
        Vector3 P(float a, float y, float o) => alongX ? new Vector3(a, y, plane + outward * o) : new Vector3(plane + outward * o, y, a);
        r.Begin(KitPart.Beam, GreyPole);
        float x0 = h.x - 0.04f, x1 = h.x + h.wide + 0.04f, y0 = h.y, y1 = h.y + h.high;
        Slat(r, GreyPole, P(x0, y0 - 0.06f, 0.05f), P(x0, y1 + 0.1f, 0.05f), 0.11f, 0.2f, P(0f, 0f, 1f) - P(0f, 0f, 0f));
        Slat(r, GreyPole, P(x1, y0 - 0.06f, 0.05f), P(x1, y1 + 0.1f, 0.05f), 0.11f, 0.2f, P(0f, 0f, 1f) - P(0f, 0f, 0f));
        Slat(r, GreyPole, P(x0 - 0.18f, y1 + 0.06f, 0.05f), P(x1 + 0.18f, y1 + 0.06f, 0.05f), 0.13f, 0.22f, P(0f, 0f, 1f) - P(0f, 0f, 0f));
        if (h.y < 0.3f) return;
        r.Glow(SolidShape.Box, CityLooks.Glow, P(h.Middle, y0 + h.high * 0.5f, -0.1f), alongX ? new Vector3(h.wide, h.high, 0.02f) : new Vector3(0.02f, h.high, h.wide), Quaternion.identity);
        Slat(r, GreyPole, P(x0 - 0.12f, y0 - 0.04f, 0.07f), P(x1 + 0.12f, y0 - 0.04f, 0.07f), 0.09f, 0.26f, P(0f, 0f, 1f) - P(0f, 0f, 0f));
        int bars = Mathf.Max(2, Mathf.RoundToInt(h.wide / 0.22f));
        for (int k = 1; k < bars; k++) Bar(r, GreyPole, P(Mathf.Lerp(x0, x1, (float)k / bars), y0, 0f), P(Mathf.Lerp(x0, x1, (float)k / bars), y1, 0f), 0.05f);
        if (!shutter) return;
        float a = prop * Mathf.Deg2Rad, l = h.high + 0.12f;
        Vector3 top = P(h.Middle, y1 + 0.05f, 0.16f), foot = P(h.Middle, y1 + 0.05f - l * Mathf.Cos(a), 0.16f + l * Mathf.Sin(a));
        var normal = P(0f, Mathf.Sin(a), Mathf.Cos(a)) - P(0f, 0f, 0f);
        Slat(r, mat, top, foot, h.wide + 0.2f, 0.05f, normal);
        foreach (float s in new[] { -1f, 0f, 1f })
        {
            var shift = P(s * (h.wide * 0.5f + 0.06f), 0f, 0f) - P(0f, 0f, 0f);
            Bar(r, GreyPole, top + shift + normal * 0.045f, foot + shift + normal * 0.045f, 0.045f);
        }
        if (prop > 14f) Bar(r, GreyPole, P(h.x + h.wide * (U(seed, 1, 5171) < 0.5f ? 0.15f : 0.85f), y0, 0.12f), foot + (P(h.wide * 0.3f, 0f, 0f) - P(0f, 0f, 0f)), 0.04f);
    }

    public static void Canoe(KitRecipe r, Vector3 at, float turn, float length, int seed, bool eye = true, string look = Black, bool paddles = true, float roll = 0f, float wide = 1f)
    {
        r.Begin(KitPart.Tub, look);
        var by = Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(0f, 0f, roll);
        const int stations = 10;
        float beam = (0.40f + 0.05f * U(seed, 1, 5181)) * wide, deep = 0.44f * (0.4f + 0.6f * wide);
        Vector3 P(float s, float a, float h)
        {
            float e = 2f * s - 1f, full = Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(e), 2.6f)), 0.75f), keel = 0.36f * Mathf.Pow(Mathf.Abs(e), 5f), sheer = deep + 0.5f * Mathf.Pow(Mathf.Abs(e), 3.4f);
            return at + by * new Vector3(a * (beam * full * (0.62f + 0.38f * h) + 0.035f), Mathf.Lerp(keel, sheer, h), e * length * 0.5f);
        }
        var up = by * Vector3.up;
        var g = new Grown(r) { within = r.Within };
        string rail = U(seed, 2, 5182) < 0.25f ? Mangrove : look;
        var line = new[] { (-1f, 1f), (-1f, 0.5f), (-0.86f, 0f), (0.86f, 0f), (1f, 0.5f), (1f, 1f) };
        Vector3 Out(int i, int j) => P((float)i / stations, line[j].Item1, line[j].Item2);
        Vector3 In(int i, int j) => Vector3.Lerp(P((float)i / stations, line[j].Item1 * 0.88f, line[j].Item2), P((float)i / stations, line[j].Item1 * 0.88f, 1f), line[j].Item2 >= 1f ? 0f : 0.12f);
        string Of(int j) => j is 0 or 4 ? rail : look;
        g.Sheet(stations, 5, Out, (_, j) => Of(j), false, false);
        g.Sheet(stations, 5, In, (_, j) => Of(j), false, true);
        foreach (int e in new[] { 0, 5 }) RigShapes.Spread(g, stations, 1, (i, j) => j == 0 ? Out(i, e) : In(i, e), rail, up);
        foreach (float e in new[] { 0.02f, 0.98f }) Bar(r, look, P(e, 0f, 0f), P(e, 0f, 1f) + up * 0.14f, 0.11f);
        foreach (float s in new[] { 0.26f, 0.52f, 0.76f }) Slat(r, Pale, P(s, -1f, 0.86f), P(s, 1f, 0.86f), 0.2f, 0.045f, up);
        if (eye)
            foreach (float side in new[] { -1f, 1f }) r.Add(SolidShape.Round, Shell, P(0.89f, side * 1.12f, 0.72f), new Vector3(0.17f, 0.03f, 0.17f), by * Quaternion.Euler(0f, 0f, 90f));
        if (!paddles) return;
        Vector3 pa = P(0.3f, 0.25f, 0.95f), pb = P(0.62f, -0.3f, 0.95f);
        Bar(r, Mangrove, pa, pb, 0.045f);
        Slat(r, Mangrove, pb, pb + (pb - pa).normalized * 0.45f, 0.17f, 0.03f, up);
    }

    public static void Lamp(KitRecipe r, Vector3 hook, float drop, int seed)
    {
        var at = hook + Vector3.down * drop;
        r.Begin(KitPart.Lashing, CityLooks.Rope);
        Bar(r, CityLooks.Rope, hook, at + Vector3.up * 0.34f, 0.025f);
        r.Begin(KitPart.Tub, Wax);
        r.Add(SolidShape.Round, Wax, at + Vector3.up * 0.1f, new Vector3(0.17f, 0.24f, 0.17f), Quaternion.identity);
        r.Add(SolidShape.Cone, OldNipa, at + Vector3.up * 0.36f, new Vector3(0.52f, 0.24f, 0.52f), Quaternion.Euler(0f, 60f * U(seed, 1, 5191), 0f));
        r.Add(SolidShape.Round, Shell, at + Vector3.down * 0.04f, new Vector3(0.34f, 0.07f, 0.34f), Quaternion.identity);
        for (int k = 0; k < 4; k++)
        {
            float a = Mathf.PI * 0.5f * (k + 0.5f);
            var o = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.15f;
            Bar(r, Mangrove, at + o + Vector3.down * 0.02f, at + o + Vector3.up * 0.28f, 0.022f);
        }
        r.Glow(SolidShape.Round, CityLooks.Glow, at + Vector3.up * 0.1f, new Vector3(0.19f, 0.26f, 0.19f), Quaternion.identity);
    }

    public static void LampPost(KitRecipe r, Vector3 foot, float high, Vector3 toward, int seed)
    {
        KitParts.Post(r, GreyPole, foot, high, 0.15f);
        var arm = foot + Vector3.up * (high - 0.12f);
        var end = arm + toward.normalized * 0.75f + Vector3.up * 0.22f;
        Bar(r, GreyPole, arm - toward.normalized * 0.2f, end, 0.08f);
        Bar(r, GreyPole, foot + Vector3.up * (high - 0.65f), Vector3.Lerp(arm, end, 0.6f), 0.06f);
        r.Add(SolidShape.Round, Shell, foot + Vector3.up * (high * 0.62f), new Vector3(0.19f, 0.09f, 0.19f), Quaternion.identity);
        Lamp(r, end - toward.normalized * 0.05f, 0.55f, seed);
    }

    public static void Basket(KitRecipe r, Vector3 foot, float wide, float high, string with, int seed) => r.Handled(wide < HandWords.CarriedMost ? HandWords.Basket : null, () => SmallThings.Basket(new Grown(r) { shown = GrownShown.Whole, within = r.Within }, foot, wide, high, U(seed, 1, 5201) < 0.5f ? CityLooks.Plait : Mat, Mangrove, with));

    public static void Jar(KitRecipe r, Vector3 foot, float wide, float high, string look, string lid, int seed) => SmallThings.Jar(new Grown(r) { shown = GrownShown.Whole, within = r.Within }, foot, wide, high, look, lid, null, 7);

    public static void CrabPot(KitRecipe r, Vector3 at, float wide, float turn, int seed)
    {
        r.Begin(KitPart.Tub, Mat);
        var by = Quaternion.Euler(0f, turn, 0f);
        float high = wide * 0.62f;
        for (int k = 0; k < 3; k++) r.Add(SolidShape.Round, GreyPole, at + Vector3.up * (high * (0.08f + 0.42f * k)), new Vector3(wide * (1f - 0.12f * k), 0.045f, wide * (1f - 0.12f * k)), by);
        for (int k = 0; k < 8; k++)
        {
            float a = 6.283f * k / 8f;
            var o = by * new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (wide * 0.48f);
            Bar(r, CityLooks.Plait, at + o, at + o * 0.74f + Vector3.up * high, 0.04f);
        }
        r.Add(SolidShape.Cone, Mat, at + Vector3.up * (high * 0.8f), new Vector3(wide * 0.44f, high * 0.4f, wide * 0.44f), Quaternion.Euler(180f, 0f, 0f));
    }

    public static void Hung(KitRecipe r, Vector3 a, Vector3 b, float drop, string look, int seed, float sag = 0.16f, int across = 5)
    {
        r.Begin(KitPart.Panel, look);
        var d = b - a;
        float l = d.magnitude;
        var side = Vector3.Cross(Vector3.up, d / l);
        Vector3 P(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t));
        for (int k = 0; k < across; k++)
        {
            float t0 = (float)k / across, t1 = (k + 1f) / across, low = drop * (0.94f + 0.12f * U(seed, k, 5211)), swing = 0.07f * Mathf.Sin(k * 1.9f + seed);
            Vector3 p = P((t0 + t1) * 0.5f), q = p + Vector3.down * low + side * swing;
            Slat(r, look, p, q, l / across * 1.02f, 0.025f, side);
        }
    }

    public static void Canopy(KitRecipe r, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float sag, string look, int seed)
    {
        r.Begin(KitPart.Panel, look);
        const int n = 6, m = 4;
        Vector3 P(float u, float v) => Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v) + Vector3.down * (sag * 4f * Mathf.Min(u * (1f - u), v * (1f - v)) * 2f);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
            {
                float u0 = (float)i / n, u1 = (i + 1f) / n, v0 = (float)j / m, v1 = (j + 1f) / m;
                Vector3 p = (P(u0, v0) + P(u1, v0)) * 0.5f, q = (P(u0, v1) + P(u1, v1)) * 0.5f, x = P(u1, (v0 + v1) * 0.5f) - P(u0, (v0 + v1) * 0.5f), y = q - p;
                Slat(r, look, p - y * 0.02f, q + y * 0.02f, x.magnitude * 1.03f, 0.025f, Vector3.Cross(y, x));
            }
        foreach (var (e, f) in new[] { (a, b), (d, c) }) Line(r, e, f, 0.02f, 0.03f, 2);
    }

    public static void Pennant(KitRecipe r, Vector3 foot, float high, Vector2 wind, string look, int seed)
    {
        r.Begin(KitPart.Post, Mangrove);
        var top = foot + Vector3.up * high;
        Bar(r, Mangrove, foot, foot + Vector3.up * (high * 0.55f), 0.24f);
        Bar(r, Mangrove, foot + Vector3.up * (high * 0.55f), top, 0.15f);
        for (int k = 0; k < 4; k++) r.Add(SolidShape.Round, k % 2 == 0 ? Shell : Black, foot + Vector3.up * (high * 0.5f + 0.24f * k), new Vector3(0.36f, 0.12f, 0.36f), Quaternion.identity);
        r.Add(SolidShape.Cone, Shell, top + Vector3.up * 0.2f, new Vector3(0.26f, 0.5f, 0.26f), Quaternion.identity);
        var way = new Vector3(wind.x, 0f, wind.y).normalized;
        const int parts = 7;
        Vector3 P(int k) => top + Vector3.down * (0.45f + 0.26f * k + 0.05f * k * k) + way * (0.12f + 0.62f * k) + Vector3.Cross(Vector3.up, way) * (0.16f * Mathf.Sin(k * 1.3f + seed));
        for (int k = 0; k < parts; k++) Slat(r, look, P(k), P(k + 1), 0.8f * (1f - 0.8f * (k + 0.5f) / parts), 0.03f, Vector3.Cross(P(k + 1) - P(k), Vector3.up));
    }

    public static void Line(KitRecipe r, Vector3 a, Vector3 b, float sag, float thick = 0.028f, int parts = 6, string look = CityLooks.Rope)
    {
        r.Begin(KitPart.Lashing, look);
        Vector3 P(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t));
        for (int k = 0; k < parts; k++) Bar(r, look, P((float)k / parts), P((k + 1f) / parts), thick, SolidShape.Box);
    }

    public static void Netted(KitRecipe r, Vector3 a, Vector3 b, float drop, float sag, int seed, float mesh = 0.34f)
    {
        r.Begin(KitPart.Lashing, Tannin);
        Vector3 P(float t, float h) => Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t) + h * drop * (0.86f + 0.14f * Mathf.Sin(t * 9f + seed)));
        float l = Vector3.Distance(a, b);
        int n = Mathf.Max(3, Mathf.RoundToInt(l / mesh)), m = Mathf.Max(2, Mathf.RoundToInt(drop / mesh));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
            {
                float t0 = (float)i / n, t1 = (i + 1f) / n, h0 = (float)j / m, h1 = (j + 1f) / m;
                Bar(r, Tannin, P(t0, h0), P(t1, h1), 0.02f, SolidShape.Box);
                Bar(r, Tannin, P(t1, h0), P(t0, h1), 0.02f, SolidShape.Box);
            }
        for (int i = 0; i <= n; i += 2) r.Add(SolidShape.Round, U(seed, i, 5213) < 0.4f ? Shell : Pale, P((float)i / n, 0f), new Vector3(0.1f, 0.14f, 0.1f), Quaternion.Euler(0f, 0f, 90f));
    }

    public static void Fish(KitRecipe r, Vector3 hang, float size, float turn, string look)
    {
        r.Begin(KitPart.Panel, look);
        var by = Quaternion.Euler(0f, turn, 0f);
        int own = Mathf.RoundToInt(hang.x * 211f + hang.z * 97f);
        float open = 0.75f + 0.5f * U(own, 1, 5215), bow = 0.05f * (U(own, 2, 5215) - 0.5f), sway = 0.12f * (U(own, 3, 5215) - 0.5f);
        Vector3 At(float across, float down, float back) => hang + by * new Vector3(size * (across + sway * down), -size * down, size * (back + bow * Mathf.Sin(Mathf.PI * down)));
        var g = new Grown(r);
        g.Leaf(4, FishDown.Length - 1, (i, j) =>
        {
            float side = i / 2f - 1f, wide = FishWide[j] * open;
            return At(side * wide, FishDown[j], -0.32f * wide * Mathf.Abs(side) + (i is 1 or 3 ? 0.012f : 0f));
        }, look);
        g.Leaf(1, 3, (i, j) => At((i - 0.5f) * 0.045f, Mathf.Lerp(0.24f, 0.86f, j / 3f), 0.022f), CityLooks.Smoked);
        foreach (float side in new[] { -1f, 1f })
        {
            g.Leaf(1, 1, (i, j) => At(side * (j == 0 ? 0.018f : i == 0 ? 0.04f : 0.15f), j == 0 ? (i == 0 ? 0.17f : 0.15f) : i == 0 ? 0.035f : -0.03f, 0f), look);
            g.Leaf(1, 1, (i, j) => At(side * (FishWide[3] * open * 0.97f + (j == 0 ? 0f : 0.035f)), 0.46f + 0.1f * i + 0.05f * j, -0.32f * FishWide[3] * open - 0.012f * j), look);
        }
        r.Add(SolidShape.Round, CityLooks.Rope, At(0f, 0.12f, 0f), new Vector3(size * 0.07f, size * 0.035f, size * 0.07f), by);
        Bar(r, CityLooks.Rope, hang + Vector3.up * 0.01f, At(0f, 0.13f, 0f), 0.012f, SolidShape.Box);
    }

    static readonly float[] FishDown = { 0.14f, 0.24f, 0.36f, 0.5f, 0.64f, 0.78f, 0.9f, 0.98f }, FishWide = { 0.022f, 0.045f, 0.1f, 0.155f, 0.18f, 0.165f, 0.12f, 0.05f };

    public static void Rail(KitRecipe r, Vector3 a, Vector3 b, float high, int seed, int rails = 2)
    {
        r.Rail(a, b, high);
        float l = new Vector2(b.x - a.x, b.z - a.z).magnitude;
        int n = Mathf.Max(1, Mathf.RoundToInt(l / 1.9f));
        for (int k = 0; k <= n; k++)
        {
            var p = Vector3.Lerp(a, b, (float)k / n);
            KitParts.Post(r, GreyPole, p - Vector3.up * 0.2f, high + 0.24f + 0.08f * U(seed, k, 5221), 0.1f);
        }
        for (int j = 0; j < rails; j++)
        {
            var up = Vector3.up * (high * (1f - 0.46f * j));
            r.Begin(KitPart.Beam, GreyPole);
            Bar(r, GreyPole, a + up, b + up + Vector3.up * (0.05f * (U(seed, j, 5223) - 0.5f)), j == 0 ? 0.085f : 0.06f);
        }
    }

    public static void Ladder(KitRecipe r, Vector3 top, Vector3 foot, float wide, float sea, int seed)
    {
        r.Begin(KitPart.Stair, Black);
        r.Ladder(foot, top, wide);
        var d = foot - top;
        var side = Vector3.Cross(Vector3.up, new Vector3(d.x, 0f, d.z).normalized) * (wide * 0.5f);
        foreach (float s in new[] { -1f, 1f }) Bar(r, Mangrove, top + side * s + Vector3.up * 0.7f - d.normalized * 0.05f, foot + side * s, 0.1f);
        int n = Mathf.Max(2, Mathf.RoundToInt(Mathf.Abs(d.y) / 0.27f));
        for (int k = 1; k < n; k++)
        {
            var p = Vector3.Lerp(top, foot, (float)k / n);
            Slat(r, p.y < sea ? Black : BoardLook(seed, k, 0.4f), p - side * 1.05f, p + side * 1.05f, 0.2f, 0.05f, Vector3.up);
        }
        r.Begin(KitPart.Beam, Mangrove);
    }

    public static void Heron(KitRecipe r, Vector3 foot, float high, float turn, string look = Shell)
    {
        r.Begin(KitPart.Panel, look);
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 P(float x, float y) => foot + by * new Vector3(0f, y * high, x * high);
        foreach (float s in new[] { -0.02f, 0.05f }) Bar(r, Black, P(s, 0f), P(s + 0.02f, 0.42f), high * 0.022f);
        Slat(r, look, P(-0.2f, 0.4f), P(0.14f, 0.56f), high * 0.17f, high * 0.13f, Vector3.up, SolidShape.Round);
        Slat(r, Mat, P(-0.27f, 0.36f), P(-0.04f, 0.5f), high * 0.12f, high * 0.1f, Vector3.up);
        Bar(r, look, P(0.12f, 0.54f), P(0.06f, 0.72f), high * 0.055f);
        Bar(r, look, P(0.06f, 0.72f), P(0.15f, 0.9f), high * 0.048f);
        Bar(r, look, P(0.13f, 0.89f), P(0.21f, 0.93f), high * 0.07f);
        Bar(r, Wax, P(0.2f, 0.93f), P(0.42f, 0.89f), high * 0.026f);
        Bar(r, Black, P(0.14f, 0.94f), P(-0.02f, 0.9f), high * 0.018f);
    }

    public static void Lettered(KitRecipe r, Vector3 middle, Vector3 along, float wide, float high, int marks, int seed)
    {
        var x = along.normalized;
        var n = Vector3.Cross(x, Vector3.up);
        r.Begin(KitPart.Panel, Black);
        r.Add(SolidShape.Box, Black, middle, new Vector3(wide, high, 0.07f), Quaternion.LookRotation(n, Vector3.up));
        float each = wide * 0.86f / marks;
        for (int k = 0; k < marks; k++)
            for (int j = 0; j < 3; j++)
                foreach (float s in new[] { -1f, 1f })
                {
                    float a = -wide * 0.43f + each * (k + 0.5f), tilt = new[] { 0f, 90f, 38f, -38f }[(int)(3.99f * U(seed, k * 3 + j, 5231))];
                    var p = middle + x * (a + each * 0.2f * (U(seed, k * 3 + j, 5232) - 0.5f)) + Vector3.up * (high * 0.24f * (j - 1)) + n * (0.045f * s);
                    r.Add(SolidShape.Box, Shell, p, new Vector3(each * 0.12f + 0.012f, high * 0.32f, 0.02f), Quaternion.LookRotation(n, Vector3.up) * Quaternion.Euler(0f, 0f, tilt));
                }
    }
}
