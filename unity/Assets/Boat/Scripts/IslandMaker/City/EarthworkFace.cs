using System.Collections.Generic;
using UnityEngine;

// A stretch of a cut in the hill's own rock where a square or a street was dug into it, as a kit recipe (#1783, briefs 491 and 495): one clean face leaning back by SquareShelf.Lean, every bed of it a little proud of the one over it, the beds at one height all round (they are the hill's, BedFoot) and its roughness running on from one stretch into the next (Ragged, by how far along its run it begins); a line of flints over every second bed where the rock has them, few marks of the picks while it is new, a lip of turf hanging over it and rubble at its foot. A new, kept one is pale; an old one stained, with green on its beds; a forsaken one has slipped in places. From afar its beds are painted (Painted), farther it is one plain box. Its x runs along the stretch, z into the hill from its foot, y up from its foot; ground is its foot's own height. EarthworksLaid (City/Look) stands them.
public static class EarthworkFace
{
    public const string Name = "cut face";
    public const float Proud = 0.22f, LipBack = 0.9f, LipOver = 0.16f, LipSteepest = 0.9f;

    static float U(int seed, int k) => Seeded.Unit(seed, 49100 + k);

    public static KitRecipe Make(string kit, EarthworkLooks looks, float length, IReadOnlyList<float> heights, float ground, float from, EarthworkWear wear, int seed, Vector2 ends = default)
    {
        if (looks.onEarth && looks.boarded != null) return EarthworkFaceBoarded.Make(kit, looks, length, heights, from, wear, seed, ends);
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
        Beds(Skin, looks, length, heights, highest, ground, from, wear, seed);
        Lip(Skin(looks.turf), length, heights, from);
        Talus(r, Skin(looks.rockOld), looks, length, heights, from, wear, seed);
        Painted(r, looks, length, heights, highest, ground);
        Mitre(r, length, 0f, ends);
        r.block.Add(new KitSolid(SolidShape.Box, looks.rock, -1, new Vector3(length * 0.5f, highest * 0.5f, highest * SquareShelf.Lean * 0.5f), new Vector3(length, highest, 0.6f), Quaternion.Euler(Mathf.Atan(SquareShelf.Lean) * Mathf.Rad2Deg, 0f, 0f), 0, 0f, BoneForm.Plain));
        r.Shut("a bare face cut in the hill: not entered");
        return r;
    }

    public const float BedEvery = 0.62f, FlintHigh = 0.1f, Column = 0.8f;
    public const int FlintsEvery = 2;

    public static float BedFoot(int bed) => bed * BedEvery + 0.42f * Seeded.Unit(4911, bed);

    static bool Flinted(int bed) => bed % FlintsEvery == 0;

    static float Out(float along, int bed, float rough) => Proud + (Seeded.Unit(4912, bed) - 0.5f) * 0.05f + (Ragged(along * 0.55f + bed * 17.3f) - 0.5f) * rough;

    static void Beds(System.Func<string, GrownSkin> skin, EarthworkLooks looks, float length, IReadOnlyList<float> heights, float highest, float ground, float from, EarthworkWear wear, int seed)
    {
        int first = Mathf.FloorToInt((ground - 0.4f) / BedEvery) - 1, columns = Mathf.Max(2, Mathf.RoundToInt(length / Column));
        float rough = Mathf.Lerp(0.1f, 0.24f, wear.age * (1.2f - wear.upkeep));
        for (int b = first; BedFoot(b) - ground < highest; b++)
        {
            float y0 = Mathf.Max(-0.2f, BedFoot(b) - ground), y1 = BedFoot(b + 1) - ground;
            if (y1 <= y0) continue;
            for (int k = 0; k < columns; k++)
            {
                float x0 = length * k / columns, x1 = length * (k + 1) / columns, h0 = EarthworkWall.At(heights, x0, length), h1 = EarthworkWall.At(heights, x1, length);
                if (y0 >= Mathf.Max(h0, h1)) continue;
                Vector3 P(float x, float y, float h, float back) => new(x, Mathf.Min(y, h), Mathf.Min(y, h) * SquareShelf.Lean - Out(from + x, b, rough) + back);
                float stained = Ragged((from + (x0 + x1) * 0.5f) * 0.23f + b * 3.1f + 200f);
                string look = stained < wear.Green * 0.5f ? looks.rockGrey : stained > 0.97f - wear.age * 0.12f * (1.2f - wear.upkeep) ? looks.rockOld : looks.rock;
                Vector3 a = P(x0, y0, h0, 0f), e = P(x0, y1, h0, 0.05f), c = P(x1, y1, h1, 0.05f), d = P(x1, y0, h1, 0f);
                Quad(skin(look), a, e, c, d);
                if (y1 < Mathf.Min(h0, h1)) Quad(skin(looks.rockOld), e, new Vector3(x0, y1, y1 * SquareShelf.Lean + 0.1f), new Vector3(x1, y1, y1 * SquareShelf.Lean + 0.1f), c);
                if (!looks.onEarth && wear.Green > 0.12f && U(seed, 60 + b * 13 + k) < wear.Green * 0.5f && y1 < Mathf.Min(h0, h1) - 0.2f) Tuft(skin(looks.turf), (e + c) * 0.5f, 0.6f, seed, b * 13 + k);
                Marks(skin(looks.mark), a, d, c, e, wear, seed, b * 13 + k);
            }
            if (looks.nodule == null || !Flinted(b) || y0 < 0.3f) continue;
            var flints = skin(looks.nodule);
            for (float n = 0.12f; n < length - 0.1f; n += Mathf.Lerp(0.24f, 0.6f, U(seed, 7000 + b * 5 + (int)(n * 40f))))
            {
                float wide = Mathf.Lerp(0.07f, 0.17f, U(seed, 7300 + b * 5 + (int)(n * 40f))), high = wide * 0.42f, y = y0 + 0.05f + 0.04f * U(seed, 7600 + (int)(n * 40f)), z = y * SquareShelf.Lean - Out(from + n, b, rough);
                if (y + high > EarthworkWall.At(heights, n, length)) continue;
                var tip = new Vector3(n, y, z - 0.05f);
                Vector3 left = new(n - wide, y - 0.01f, z + 0.03f), right = new(n + wide, y + 0.01f, z + 0.03f), top = new(n + wide * 0.2f, y + high, z + 0.04f), foot = new(n - wide * 0.1f, y - high, z + 0.02f);
                Tri(flints, left, top, tip);
                Tri(flints, top, right, tip);
                Tri(flints, right, foot, tip);
                Tri(flints, foot, left, tip);
            }
        }
    }

    static void Painted(KitRecipe r, EarthworkLooks looks, float length, IReadOnlyList<float> heights, float highest, float ground)
    {
        GrownSkin Band(string look)
        {
            var g = new GrownSkin(look, GrownShown.Plain, false);
            r.grown.Add(g);
            return g;
        }
        float h0 = heights[0], h1 = heights[heights.Count - 1];
        void Strip(GrownSkin g, float y0, float y1, float proud)
        {
            if (y0 >= Mathf.Max(h0, h1)) return;
            Vector3 P(float x, float y, float h) => new(x, Mathf.Min(y, h), Mathf.Min(y, h) * SquareShelf.Lean - Proud - proud);
            Quad(g, P(0f, y0, h0), P(0f, y1, h0), P(length, y1, h1), P(length, y0, h1));
        }
        Strip(Band(looks.rock), -0.2f, highest, 0f);
        var foot = Band(looks.rockOld);
        Quad(foot, new Vector3(0f, -0.06f, -0.7f - Proud), new Vector3(0f, Mathf.Min(h0, 0.35f), 0f), new Vector3(length, Mathf.Min(h1, 0.35f), 0f), new Vector3(length, -0.06f, -0.7f - Proud));
        if (Mathf.Abs(h1 - h0) <= LipSteepest * length) Quad(Band(looks.turf), new Vector3(0f, h0 - 0.2f, h0 * SquareShelf.Lean - Proud - LipOver), new Vector3(0f, h0 + 0.04f, h0 * SquareShelf.Lean + 0.4f), new Vector3(length, h1 + 0.04f, h1 * SquareShelf.Lean + 0.4f), new Vector3(length, h1 - 0.2f, h1 * SquareShelf.Lean - Proud - LipOver));
        if (looks.nodule == null) return;
        var flint = Band(looks.nodule);
        for (int b = Mathf.FloorToInt((ground - 0.4f) / BedEvery) - 1; BedFoot(b) - ground < highest; b++)
            if (Flinted(b) && BedFoot(b) - ground > 0.3f) Strip(flint, BedFoot(b) - ground + 0.03f, BedFoot(b) - ground + 0.03f + FlintHigh * 0.6f, 0.02f);
    }

    static void Marks(GrownSkin g, Vector3 a, Vector3 d, Vector3 c, Vector3 e, EarthworkWear wear, int seed, int salt)
    {
        int marks = Mathf.RoundToInt(3.2f * (1f - wear.age) * U(seed, salt * 3 + 19000));
        for (int m = 0; m < marks; m++)
        {
            float u = (m + 0.2f + 0.6f * U(seed, salt * 3 + 20000 + m)) / marks, v0 = 0.2f + 0.3f * U(seed, salt * 3 + 20100 + m), v1 = v0 + 0.2f + 0.2f * U(seed, salt * 3 + 20200 + m);
            Vector3 On(float s, float t) => Vector3.Lerp(Vector3.Lerp(a, d, s), Vector3.Lerp(e, c, s), t) + new Vector3(0f, 0f, -0.008f);
            var low = On(u, v0);
            var high = On(Mathf.Clamp01(u + 0.12f), Mathf.Min(0.95f, v1));
            var w = new Vector3(0.006f, 0f, 0f);
            Quad(g, low - w, high - w * 0.5f, high + w * 0.5f, low + w);
        }
    }

    internal static void Mitre(KitRecipe r, float length, float line, Vector2 ends)
    {
        if (ends == Vector2.zero) return;
        foreach (var g in r.grown)
            for (int v = 0; v < g.vertices.Count; v++)
            {
                var p = g.vertices[v];
                p.x += (p.z - line) * Mathf.Lerp(ends.x, ends.y, p.x / Mathf.Max(length, 1e-3f));
                g.vertices[v] = p;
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

    internal static void Lip(GrownSkin g, float length, IReadOnlyList<float> heights, float from)
    {
        int n = Mathf.Max(2, Mathf.CeilToInt(length / 0.5f));
        for (int k = 0; k < n; k++)
        {
            float x0 = length * k / n, x1 = length * (k + 1) / n;
            if (Mathf.Abs(EarthworkWall.At(heights, x1, length) - EarthworkWall.At(heights, x0, length)) > LipSteepest * (x1 - x0)) continue;
            Vector3 Edge(float x, float hang) => new(x, EarthworkWall.At(heights, x, length) + 0.05f - hang, EarthworkWall.At(heights, x, length) * SquareShelf.Lean - Proud - LipOver * (0.35f + 0.9f * Ragged(from + x)) + hang * 0.25f);
            Vector3 Back(float x) => new(x, EarthworkWall.At(heights, x, length) + 0.03f, EarthworkWall.At(heights, x, length) * SquareShelf.Lean + LipBack - 0.25f);
            float d0 = 0.05f + 0.17f * Ragged((from + x0) * 1.7f + 40f), d1 = 0.05f + 0.17f * Ragged((from + x1) * 1.7f + 40f);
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
        int n = Mathf.Max(2, Mathf.CeilToInt(length / 0.75f));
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
        int stones = Mathf.RoundToInt(length * (slipped ? 4f : Mathf.Lerp(1f, 2.6f, wear.age * (1.2f - wear.upkeep))));
        for (int k = 0; k < stones; k++)
        {
            float x = 0.1f + (length - 0.2f) * U(seed, 8200 + k), size = Mathf.Lerp(0.09f, slipped ? 0.55f : 0.34f, Mathf.Pow(U(seed, 8300 + k), 2.2f)), t = Tall(x), v = U(seed, 8400 + k);
            float z = -Proud - (0.35f + t * 1.15f) * v * 1.15f, y = Mathf.Lerp(t, -0.06f, Mathf.Min(1f, v * 1.15f)) - 0.04f + size * 0.12f;
            string look = U(seed, 8500 + k) < 0.55f ? looks.rock : looks.nodule != null && U(seed, 8500 + k) > 0.92f ? looks.nodule : looks.rockOld;
            r.Add(SolidShape.Box, look, new Vector3(x, y, z), new Vector3(size, size * 0.7f, size * 0.85f), Quaternion.Euler(360f * U(seed, 8600 + k), 360f * U(seed, 8700 + k), 50f * U(seed, 8800 + k)));
        }
    }

    static void Tri(GrownSkin g, Vector3 a, Vector3 b, Vector3 c)
    {
        var n = Vector3.Cross(b - a, c - a);
        if (n.sqrMagnitude < 1e-10f) return;
        n = n.normalized;
        bool own = KitPaintings.Of(g.look) != null;
        foreach (var p in new[] { a, b, c })
        {
            g.triangles.Add(g.vertices.Count);
            if (own) GrownSkin.Lay(g.uvs, g.vertices.Count, new Vector2(p.x + p.z * 0.6f, p.y) / 2f);
            g.vertices.Add(p);
            g.normals.Add(n);
        }
    }

    public static void Quad(GrownSkin g, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        Tri(g, a, b, c);
        Tri(g, a, c, d);
    }
}
