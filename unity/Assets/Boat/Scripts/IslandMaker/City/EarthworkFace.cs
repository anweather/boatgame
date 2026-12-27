using System.Collections.Generic;
using UnityEngine;

// A stretch of a cut in the hill's own rock where a square was dug into it, as a kit recipe (#1783, brief 491): leaning back by SquareShelf.Lean, its beds in broken blocks at one height all round (they are the hill's, BedFoot), a line of nodules where the rock has them, the marks of the picks, broken stone at its foot and a lip of turf hanging over it. A new, kept one is clean and pale; an old one greyer with green on its ledges; a forsaken one has slipped in places. Its x runs along the stretch, z into the hill from its foot, y up from its foot; ground is its foot's own height, from how far along its run it begins. EarthworksLaid (City/Look) stands them.
public static class EarthworkFace
{
    public const string Name = "cut face";
    public const float Proud = 0.22f, LipBack = 0.9f, LipOver = 0.16f;

    static float U(int seed, int k) => Seeded.Unit(seed, 49100 + k);

    public static KitRecipe Make(string kit, EarthworkLooks looks, float length, IReadOnlyList<float> heights, float ground, float from, EarthworkWear wear, int seed)
    {
        float highest = 0f;
        foreach (float h in heights) highest = Mathf.Max(highest, h);
        var r = new KitRecipe(kit, Name, BuildingRole.Street, true, length, highest * SquareShelf.Lean + LipBack, seed) { Bones = BoneForm.Plain };
        r.Begin(KitPart.Wall, looks.rock);
        var skins = new Dictionary<string, GrownSkin>();
        GrownSkin Skin(string look)
        {
            if (skins.TryGetValue(look, out var g)) return g;
            r.grown.Add(g = new GrownSkin(look, GrownShown.Whole, false));
            return skins[look] = g;
        }
        Beds(Skin, looks, length, heights, highest, ground, from, wear, seed, r);
        Lip(Skin(looks.turf), length, heights, from, wear);
        Talus(r, Skin(looks.rockOld), looks, length, heights, from, wear, seed);
        var plain = new GrownSkin(looks.rockOld, GrownShown.Plain, false);
        r.grown.Add(plain);
        for (int k = 0; k + 1 < heights.Count; k++)
        {
            float x0 = length * k / (heights.Count - 1), x1 = length * (k + 1) / (heights.Count - 1);
            Quad(plain, new Vector3(x0, -0.2f, -Proud), new Vector3(x0, heights[k], heights[k] * SquareShelf.Lean - Proud), new Vector3(x1, heights[k + 1], heights[k + 1] * SquareShelf.Lean - Proud), new Vector3(x1, -0.2f, -Proud));
        }
        r.block.Add(new KitSolid(SolidShape.Box, looks.rockOld, -1, new Vector3(length * 0.5f, highest * 0.5f, highest * SquareShelf.Lean * 0.5f), new Vector3(length, highest, 0.6f), Quaternion.Euler(Mathf.Atan(SquareShelf.Lean) * Mathf.Rad2Deg, 0f, 0f), 0));
        r.Shut("a bare face cut in the hill: not entered");
        return r;
    }

    public const float BedEvery = 0.62f;

    public static float BedFoot(int bed) => bed * BedEvery + 0.42f * Seeded.Unit(4911, bed);

    static void Beds(System.Func<string, GrownSkin> skin, EarthworkLooks looks, float length, IReadOnlyList<float> heights, float highest, float ground, float from, EarthworkWear wear, int seed, KitRecipe r)
    {
        int first = Mathf.FloorToInt((ground - 0.4f) / BedEvery) - 1;
        float rough = Mathf.Lerp(0.07f, 0.2f, wear.age * (1.2f - wear.upkeep));
        for (int b = first; BedFoot(b) - ground < highest; b++)
        {
            float y0 = BedFoot(b) - ground, y1 = BedFoot(b + 1) - ground, jut = (Seeded.Unit(4912, b) - 0.5f) * 0.16f;
            if (y1 < -0.3f) continue;
            string bedLook = Seeded.Unit(4913, b) < 0.16f + wear.age * 0.4f * (1.2f - wear.upkeep) ? looks.rockOld : looks.rock;
            float x = 0f;
            for (int k = 0; x < length - 0.05f; k++)
            {
                int salt = (b - first) * 97 + k * 11;
                float wide = Mathf.Lerp(0.7f, 2.4f, U(seed, salt));
                if (length - x - wide < 0.6f) wide = length - x;
                float x0 = x, x1 = x + wide;
                x = x1;
                float h0 = EarthworkWall.At(heights, x0, length), h1 = EarthworkWall.At(heights, x1, length);
                if (y0 > Mathf.Max(h0, h1)) continue;
                float juts = Proud + jut + (U(seed, salt + 1) - 0.5f) * rough;
                if (wear.Forsaken && U(seed, salt + 2) < 0.2f) juts -= 0.25f;
                Vector3 P(float px, float py, float h, int s) => new(px, Mathf.Min(py, h), Mathf.Min(py, h) * SquareShelf.Lean - juts + (U(seed, salt + s) - 0.5f) * rough * 0.6f);
                Vector3 a = P(x0 + 0.004f, y0 + 0.004f, h0, 3), d = P(x1 - 0.004f, y0 + 0.004f, h1, 4), c = P(x1 - 0.004f, y1 - 0.004f, h1, 5), e = P(x0 + 0.004f, y1 - 0.004f, h0, 6);
                string look = U(seed, salt + 7) < wear.Green * 0.35f ? looks.rockGrey : U(seed, salt + 7) > 0.93f ? looks.rockOld : bedLook;
                var g = skin(look);
                var mid = (a + d + c + e) * 0.25f + new Vector3((U(seed, salt + 8) - 0.5f) * wide * 0.5f, 0f, -(U(seed, salt + 9) - 0.3f) * rough * 0.5f);
                Tri(g, a, e, mid);
                Tri(g, e, c, mid);
                Tri(g, c, d, mid);
                Tri(g, d, a, mid);
                var deep = new Vector3(0f, 0f, 0.55f);
                Quad(g, e, e + deep, c + deep, c);
                Quad(g, a + deep, e + deep, e, a);
                Quad(g, d, c, c + deep, d + deep);
                Quad(g, d, d + deep, a + deep, a);
                Marks(skin(looks.mark), a, d, c, e, mid, wear, seed, salt);
                if (wear.Green > 0.12f && U(seed, salt + 10) < wear.Green && y1 < Mathf.Min(h0, h1) - 0.2f) Tuft(skin(looks.turf), (e + c) * 0.5f, Mathf.Min(wide, 0.8f), seed, salt);
            }
            if (looks.nodule == null || Seeded.Unit(4914, b) > 0.3f || y0 < 0.15f) continue;
            for (float n = 0.1f; n < length; n += Mathf.Lerp(0.16f, 0.9f, U(seed, 7000 + b * 5 + (int)(n * 40f))))
            {
                float size = Mathf.Lerp(0.05f, 0.13f, U(seed, 7300 + b * 5 + (int)(n * 40f)));
                if (y0 + size > EarthworkWall.At(heights, n, length)) continue;
                r.Add(SolidShape.Smooth, looks.nodule, new Vector3(n, y0 + 0.02f, y0 * SquareShelf.Lean - Proud - jut - 0.01f), new Vector3(size * 1.5f, size, size), Quaternion.Euler(0f, 0f, 30f * (U(seed, 7600 + (int)(n * 40f)) - 0.5f)));
            }
        }
    }

    static void Marks(GrownSkin g, Vector3 a, Vector3 d, Vector3 c, Vector3 e, Vector3 mid, EarthworkWear wear, int seed, int salt)
    {
        int marks = Mathf.RoundToInt((d.x - a.x) * Mathf.Lerp(5.5f, 1.5f, wear.age));
        for (int m = 0; m < marks; m++)
        {
            float u = (m + 0.2f + 0.6f * U(seed, salt * 3 + 20000 + m)) / marks, v0 = 0.12f + 0.3f * U(seed, salt * 3 + 20100 + m), v1 = v0 + 0.25f + 0.25f * U(seed, salt * 3 + 20200 + m), slant = 0.1f;
            Vector3 On(float s, float t) => Vector3.Lerp(Vector3.Lerp(a, d, s), Vector3.Lerp(e, c, s), t) + new Vector3(0f, 0f, -0.012f - Mathf.Max(0f, Vector3.Lerp(Vector3.Lerp(a, d, 0.5f), Vector3.Lerp(e, c, 0.5f), 0.5f).z - mid.z) * (1f - 2f * Mathf.Max(Mathf.Abs(s - 0.5f), Mathf.Abs(t - 0.5f))));
            var low = On(u, v0);
            var high = On(Mathf.Clamp01(u + slant / Mathf.Max(0.3f, d.x - a.x)), Mathf.Min(0.95f, v1));
            var w = new Vector3(0.011f, 0f, 0f);
            Quad(g, low - w, high - w * 0.5f, high + w * 0.5f, low + w);
        }
    }

    static void Tuft(GrownSkin g, Vector3 at, float wide, int seed, int salt)
    {
        for (int k = 0; k < 5; k++)
        {
            float x = (U(seed, salt + 30000 + k) - 0.5f) * wide, tall = Mathf.Lerp(0.1f, 0.26f, U(seed, salt + 30010 + k)), half = 0.05f + 0.06f * U(seed, salt + 30020 + k);
            var foot = at + new Vector3(x, -0.01f, 0.08f);
            var tip = foot + new Vector3((U(seed, salt + 30030 + k) - 0.5f) * 0.1f, tall, -0.1f);
            Tri(g, foot + new Vector3(-half, 0f, 0f), tip, foot + new Vector3(half, 0f, 0f));
            Tri(g, foot + new Vector3(0f, 0f, -half), tip, foot + new Vector3(-half * 0.4f, 0f, half));
        }
    }

    static void Lip(GrownSkin g, float length, IReadOnlyList<float> heights, float from, EarthworkWear wear)
    {
        int n = Mathf.Max(2, Mathf.CeilToInt(length / 0.32f));
        for (int k = 0; k < n; k++)
        {
            float x0 = length * k / n, x1 = length * (k + 1) / n;
            Vector3 Edge(float x, float hang) => new(x, EarthworkWall.At(heights, x, length) + 0.05f - hang, EarthworkWall.At(heights, x, length) * SquareShelf.Lean - Proud - LipOver * (0.35f + 0.9f * Ragged(from + x)) + hang * 0.25f);
            Vector3 Back(float x) => new(x, EarthworkWall.At(heights, x, length) + 0.03f, EarthworkWall.At(heights, x, length) * SquareShelf.Lean + LipBack - 0.25f);
            float d0 = 0.1f + 0.24f * Ragged((from + x0) * 1.7f + 40f), d1 = 0.1f + 0.24f * Ragged((from + x1) * 1.7f + 40f);
            Quad(g, Edge(x0, 0f), Back(x0), Back(x1), Edge(x1, 0f));
            Quad(g, Edge(x0, d0), Edge(x0, 0f), Edge(x1, 0f), Edge(x1, d1));
        }
    }

    public static float Ragged(float along)
    {
        int k = Mathf.FloorToInt(along * 2.2f);
        float t = along * 2.2f - k;
        return Mathf.Lerp(Seeded.Unit(4915, k), Seeded.Unit(4915, k + 1), t * t * (3f - 2f * t));
    }

    static void Talus(KitRecipe r, GrownSkin g, EarthworkLooks looks, float length, IReadOnlyList<float> heights, float from, EarthworkWear wear, int seed)
    {
        bool slipped = wear.Forsaken && Ragged(from * 0.12f + 90f) > 0.4f;
        int n = Mathf.Max(2, Mathf.CeilToInt(length / 0.45f));
        float Tall(float x) => Mathf.Min(EarthworkWall.At(heights, x, length) * 0.6f, (slipped ? 1.5f : 0.3f + 0.25f * wear.age) * (0.45f + 0.8f * Ragged((from + x) * 0.6f + 70f)));
        for (int k = 0; k < n; k++)
        {
            float x0 = length * k / n, x1 = length * (k + 1) / n, t0 = Tall(x0), t1 = Tall(x1), w0 = 0.35f + t0 * 1.15f, w1 = 0.35f + t1 * 1.15f;
            Vector3 a = new(x0, -0.06f, -w0 - Proud), b = new(x0, t0, t0 * SquareShelf.Lean - Proud + 0.1f), c = new(x1, t1, t1 * SquareShelf.Lean - Proud + 0.1f), d = new(x1, -0.06f, -w1 - Proud);
            var m = (a + b + c + d) * 0.25f + new Vector3(0f, (U(seed, 8000 + k) - 0.4f) * 0.14f, 0f);
            Tri(g, a, b, m);
            Tri(g, b, c, m);
            Tri(g, c, d, m);
            Tri(g, d, a, m);
        }
        int stones = Mathf.RoundToInt(length * (slipped ? 7f : Mathf.Lerp(1.6f, 4f, wear.age * (1.2f - wear.upkeep))));
        for (int k = 0; k < stones; k++)
        {
            float x = 0.1f + (length - 0.2f) * U(seed, 8200 + k), size = Mathf.Lerp(0.09f, slipped ? 0.55f : 0.34f, Mathf.Pow(U(seed, 8300 + k), 2.2f)), t = Tall(x), v = U(seed, 8400 + k);
            float z = -Proud - (0.35f + t * 1.15f) * v * 1.15f, y = Mathf.Max(0f, t * (1f - v)) + size * 0.25f;
            string look = U(seed, 8500 + k) < 0.55f ? looks.rock : looks.nodule != null && U(seed, 8500 + k) > 0.92f ? looks.nodule : looks.rockOld;
            r.Add(SolidShape.Box, look, new Vector3(x, y, z), new Vector3(size, size * 0.7f, size * 0.85f), Quaternion.Euler(360f * U(seed, 8600 + k), 360f * U(seed, 8700 + k), 50f * U(seed, 8800 + k)));
        }
    }

    static void Tri(GrownSkin g, Vector3 a, Vector3 b, Vector3 c)
    {
        var n = Vector3.Cross(b - a, c - a);
        if (n.sqrMagnitude < 1e-10f) return;
        n = n.normalized;
        foreach (var p in new[] { a, b, c })
        {
            g.triangles.Add(g.vertices.Count);
            GrownSkin.Lay(g.uvs, g.vertices.Count, new Vector2(p.x + p.z * 0.6f, p.y) / 2f);
            g.vertices.Add(p);
            g.normals.Add(n);
        }
    }

    internal static void Quad(GrownSkin g, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        Tri(g, a, b, c);
        Tri(g, a, c, d);
    }
}
