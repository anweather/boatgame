using System;
using System.Collections.Generic;
using UnityEngine;

// The cone's stair house as a building kit recipe: a black lava storey under a pale pumice one, its back the terrace's rock, its flat roof the street of the terrace above (walked on to from there, a low wall round its three open sides); its front one of four (a full wall with glass, a loggia of arches, a round glass bay, a balcony), its ground floor closed with a door and a bottle-end window or open in one or three great arches for a shop or the inn; within, a real stair along one wall to the floor above, the stove in the back corner with its flue going up through both floors and the roof; and the bubble hut of the poor, a dome of clinker like a burst lava bubble with a throat for a door. What stands inside is ConeRooms'.
public static class ConeHouseKit
{
    public const float Storey = 2.75f, Slab = 0.22f, Top = ConeLandingGround.Rise, StairWide = 0.92f, StairFoot = 2.3f, StairRun = 3.5f, WellFrom = 2.95f, DoorWide = 1.1f, DoorHigh = 2.12f, Thick = 0.42f;
    public const int Treads = 14;
    static readonly string[] Bands = { ConePen.Rust, CityLooks.Indigo, CityLooks.Madder, ConePen.Rust, CityLooks.SpringWater };
    static readonly string[] RockTones = { ConePen.Clinker, ConePen.Sheen, ConePen.Rust, ConePen.Clinker, CityLooks.Dulled };

    public static bool Shop(ConeHome h) => h.terrace == 2 && h.trade != ConeTrade.Innkeeper;

    public static float DoorAt(ConeHome h) => h.trade == ConeTrade.Innkeeper ? h.wide * 0.5f : Shop(h) ? h.wide * 0.6f : h.wide > 9f ? h.wide * 0.5f : h.wide * 0.66f;

    public static float DoorOf(ConeHome h) => Shop(h) ? 2.7f : h.trade == ConeTrade.Innkeeper ? 2.8f : DoorWide;

    public static float SetBack(ConeHome h) => h.front switch { ConeFront.Loggia => 1.75f, ConeFront.Balcony => 1.65f, _ => 0f };

    public static void House(KitRecipe r, ConeHome h, int seed)
    {
        var p = new ConePen(r);
        float w = h.wide, d = h.deep;
        bool rich = h.terrace == 6, inn = h.trade == ConeTrade.Innkeeper;
        var pale = rich ? new[] { ConePen.Pumice, ConePen.Pumice, ConePen.Warm, ConePen.Pumice } : ConePen.Pumices;
        string glass = ConePen.Glasses[seed % 5], trim = seed % 3 == 0 ? ConePen.Rust : seed % 3 == 1 ? ConePen.Warm : ConePen.Ash;
        Lower(p, h, seed, trim, glass);
        Upper(p, h, seed, pale, glass);
        foreach (int side in new[] { 0, 1 })
            p.Wall(new ConeWallForm
            {
                from = side == 0 ? new Vector3(0f, 0f, d) : new Vector3(w, 0f, 0f), along = side == 0 ? Vector3.back : Vector3.forward, face = side == 0 ? Vector3.left : Vector3.right,
                length = d, high = Top, batter = 0.16f, stone = 1.5f, course = 0.46f, above = pale, aboveFrom = Storey, thick = Thick, seed = seed * 7 + side, lineHigh = Top - 0.3f,
            });
        Rock(p, w, d, seed);
        Floors(p, h, seed);
        Roof(p, h, seed);
        Stair(p);
        Outside(p, h, seed, glass);
        float door = DoorAt(h), half = DoorOf(h) * 0.5f, body = KitRecipe.Body, back = SetBack(h);
        r.Door(door, half * 2f, DoorHigh, 0f, 0f);
        r.Threshold(new Vector3(door - half + 0.1f, 0f, 0f), new Vector3(door + half - 0.1f, DoorHigh, Thick + body), 0f);
        r.Room(new Vector3(Thick + body, 0f, Thick + body), new Vector3(w - Thick - body, 2.4f, d - body - 0.1f));
        r.Room(new Vector3(Thick + body, Storey, back + Thick + body), new Vector3(w - Thick - body, Storey + 2.4f, d - body - 0.1f));
        r.Block(SolidShape.Box, ConePen.Lava, Vector3.zero, new Vector3(w, Storey, d));
        r.Block(SolidShape.Box, ConePen.Pumice, new Vector3(0f, Storey, back), new Vector3(w, Top, d));
        ConeRooms.House(p, h, seed);
        _ = inn;
    }

    static void Lower(ConePen p, ConeHome h, int seed, string trim, string glass)
    {
        float w = h.wide, door = DoorAt(h);
        var f = new ConeWallForm { length = w, high = Storey, seed = seed, tones = h.terrace <= 1 ? ConePen.Clinkers : ConePen.Lavas, lineHigh = Storey - Slab };
        if (h.trade == ConeTrade.Innkeeper)
            foreach (float x in new[] { w * 0.19f, w * 0.5f, w * 0.81f }) f.holes.Add(new ConeHole { at = x, wide = 2.8f, high = 2.42f, trim = ConePen.Warm, border = 0.2f });
        else
        {
            f.holes.Add(new ConeHole { at = door, wide = DoorOf(h), high = Shop(h) ? 2.4f : DoorHigh, trim = trim, border = 0.2f });
            if (w > 9f)
            {
                f.holes.Add(new ConeHole { at = w * 0.2f, sill = 0.95f, wide = 1.1f, high = 1.2f, glass = glass, trim = trim });
                f.holes.Add(new ConeHole { at = w * 0.82f, sill = 0.95f, wide = 1.1f, high = 1.2f, glass = glass, trim = trim });
            }
            else f.holes.Add(new ConeHole { at = Shop(h) ? w * 0.16f : w * 0.27f, sill = 0.95f, wide = Shop(h) ? 0.8f : 1.05f, high = Shop(h) ? 0.95f : 1.15f, glass = glass, trim = trim });
        }
        p.Wall(f);
    }

    static void Upper(ConePen p, ConeHome h, int seed, string[] pale, string glass)
    {
        float w = h.wide, back = SetBack(h), high = Top - Storey - (back > 0f ? 0f : 0.02f);
        string trim = seed % 2 == 0 ? ConePen.Rust : ConePen.Lava;
        ConeWallForm Form(float z) => new() { from = new Vector3(0f, Storey, z), length = w, high = high, seed = seed + 31, tones = pale, batter = z > 0f ? 0f : 0.06f, bandLook = Bands[seed % Bands.Length], band = high - 0.2f, course = 0.42f, stone = 0.75f, lineHigh = high - 0.3f, innerLow = ConePen.Warm };
        var main = Form(back);
        int n = Mathf.Max(2, Mathf.RoundToInt(w / 2.6f));
        if (h.front == ConeFront.Bay)
        {
            float x = w * 0.5f;
            main.holes.Add(new ConeHole { at = x, wide = 1.9f, high = 2.15f, trim = ConePen.Warm, border = 0.12f });
            if (w > 6f) foreach (float s in new[] { -1f, 1f }) main.holes.Add(new ConeHole { at = x + s * w * 0.35f, sill = 0.8f, wide = 0.7f, high = 1.2f, glass = glass, trim = trim });
            p.Wall(main);
            Bay(p, x, seed, glass, h.terrace);
            return;
        }
        if (back > 0f)
        {
            float x = DoorAt(h) > w * 0.55f && w < 9f ? w * 0.66f : w * 0.5f;
            main.holes.Add(new ConeHole { at = x, wide = 1f, high = 2.08f, trim = trim });
            main.holes.Add(new ConeHole { at = x - 1.75f, sill = 0.75f, wide = 0.95f, high = 1.2f, glass = glass, trim = trim });
            if (w - x > 2.6f) main.holes.Add(new ConeHole { at = x + 1.75f, sill = 0.75f, wide = 0.95f, high = 1.2f, glass = glass, trim = trim });
            p.Wall(main);
            Before(p, h, seed, pale, n);
            return;
        }
        for (int k = 0; k < n; k++) main.holes.Add(new ConeHole { at = w * (k + 0.5f) / n, sill = 0.7f, wide = 0.85f + 0.25f * ConePen.U(seed, k, 8501), high = 1.35f, glass = k % 2 == 0 ? glass : ConePen.Glasses[(seed + k) % 5], trim = trim });
        p.Wall(main);
    }

    static void Before(ConePen p, ConeHome h, int seed, string[] pale, int n)
    {
        float w = h.wide, back = SetBack(h);
        for (int k = 0; k < Mathf.RoundToInt(w); k++) p.Poly(ConePen.Pick(ConePen.Ashes, seed, k, 8503), Vector3.up, new Vector3(w * k / Mathf.Round(w), Storey + 0.02f, 0.02f), new Vector3(w * (k + 1) / Mathf.Round(w), Storey + 0.02f, 0.02f), new Vector3(w * (k + 1) / Mathf.Round(w), Storey + 0.02f, back), new Vector3(w * k / Mathf.Round(w), Storey + 0.02f, back));
        if (h.front == ConeFront.Balcony)
        {
            Low(p, new Vector3(0f, Storey, 0f), new Vector3(w, Storey + 0.85f, 0.26f), pale, seed);
            p.Poly(ConePen.Pumice, Vector3.up, new Vector3(0f, Top, back - 0.02f), new Vector3(w, Top, back - 0.02f), new Vector3(w, Top, back + 0.1f), new Vector3(0f, Top, back + 0.1f));
            foreach (float x in new[] { 0.3f, w - 0.3f }) p.Bar(ConePen.Ohia, new Vector3(x, Storey + 0.8f, 0.16f), new Vector3(x, Storey + 2.25f, 0.16f), 0.09f);
            p.Cloth(seed % 2 == 0 ? CityLooks.FlameDeep : CityLooks.Saffron, new Vector3(0.2f, Storey + 2.25f, 0.05f), new Vector3(w - 0.2f, Storey + 2.25f, 0.05f), new Vector3(w - 0.2f, Top - 0.1f, back), new Vector3(0.2f, Top - 0.1f, back), 0.12f, 6, 2, CityLooks.Linen);
            for (int k = 0; k < 3; k++) p.Jar(new Vector3(0.7f + 0.55f * k, Storey + 0.02f, 0.55f), 0.34f + 0.1f * ConePen.U(seed, k, 8505), 0.5f, k == 1 ? ConePen.Rust : ConePen.Ash, 8);
            p.Clump(new Vector3(w - 0.8f, Storey + 1.05f, 0.4f), new Vector3(0.5f, 0.35f, 0.35f), seed + 3, 0.5f);
            return;
        }
        var f = new ConeWallForm { from = new Vector3(0f, Storey, 0f), length = w, high = Top - Storey, seed = seed + 37, tones = pale, batter = 0.06f, thick = 0.3f, lined = false, course = 0.42f, stone = 0.7f };
        for (int k = 0; k < n; k++) f.holes.Add(new ConeHole { at = w * (k + 0.5f) / n, sill = 0.78f, wide = w / n - 0.62f, high = 1.5f, trim = ConePen.Warm, border = 0.1f });
        p.Wall(f);
        p.Poly(ConePen.Pumice, Vector3.forward, new Vector3(0f, Storey + 2.3f, 0.3f), new Vector3(w, Storey + 2.3f, 0.3f), new Vector3(w, Top - 0.2f, 0.3f), new Vector3(0f, Top - 0.2f, 0.3f));
        p.Poly(ConePen.Warm, Vector3.forward, new Vector3(0f, Storey, 0.3f), new Vector3(w, Storey, 0.3f), new Vector3(w, Storey + 0.7f, 0.3f), new Vector3(0f, Storey + 0.7f, 0.3f));
        p.As(GrownShown.Whole, () => { for (int k = 0; k < n; k++) p.Float(new Vector3(w * (k + 0.5f) / n, Storey + 2.2f, 0.15f), 0.12f, 0.24f, ConePen.Pick(ConePen.Glasses, seed, k, 8507), k % 2 == 0); });
    }

    static void Bay(ConePen p, float x, int seed, string glass, int terrace)
    {
        const float reach = 1.18f;
        var foot = new Vector3(x, 0f, 0f);
        p.Lathe(foot, new[] { new Vector2(0.12f, 1.85f), new Vector2(0.5f, 2.15f), new Vector2(reach, Storey - 0.1f), new Vector2(reach + 0.06f, Storey - 0.1f), new Vector2(reach + 0.06f, Storey + 0.05f), new Vector2(reach, Storey + 0.05f), new Vector2(reach, Storey + 0.62f), new Vector2(reach + 0.05f, Storey + 0.62f), new Vector2(reach + 0.05f, Storey + 0.7f) }, 9, (_, j) => j < 2 ? ConePen.Lava : j < 5 ? ConePen.Ohia : j == 5 ? ConePen.Pumice : ConePen.Ohia, 90f, 270f);
        p.Lathe(foot, new[] { new Vector2(reach, Storey + 0.7f), new Vector2(reach, Storey + 1.35f), new Vector2(reach, Storey + 1.95f) }, 9, (i, j) => (i + j) % 3 == 0 ? glass : (i * 2 + j) % 4 == 0 ? ConePen.Glasses[(seed + 2) % 5] : ConePen.Clear, 90f, 270f);
        p.In(() =>
        {
            p.Lathe(foot, new[] { new Vector2(reach - 0.03f, Storey + 0.7f), new Vector2(reach - 0.03f, Storey + 1.35f), new Vector2(reach - 0.03f, Storey + 1.95f) }, 9, (i, j) => (i + j) % 3 == 0 ? glass : (i * 2 + j) % 4 == 0 ? ConePen.Glasses[(seed + 2) % 5] : ConePen.Clear, 90f, 270f, true);
            p.Lathe(foot, new[] { new Vector2(reach - 0.05f, Storey), new Vector2(reach - 0.05f, Storey + 0.7f) }, 9, (_, _) => ConePen.Warm, 90f, 270f, true);
            p.Lathe(foot, new[] { new Vector2(0.05f, Storey + 0.03f), new Vector2(reach, Storey + 0.02f) }, 9, (_, _) => ConePen.Ohia, 90f, 270f, true);
            p.Lathe(foot, new[] { new Vector2(reach, Storey + 1.95f), new Vector2(0.72f, Storey + 2.5f), new Vector2(0.05f, Storey + 2.7f) }, 9, (_, _) => ConePen.Warm, 90f, 270f, true);
        });
        for (int k = 0; k <= 9; k++) p.Bar(ConePen.Ohia, foot + ConePen.Way(90f + 20f * k) * reach + Vector3.up * (Storey + 0.7f), foot + ConePen.Way(90f + 20f * k) * reach + Vector3.up * (Storey + 1.95f), 0.06f);
        p.Lathe(foot, new[] { new Vector2(reach + 0.14f, Storey + 1.93f), new Vector2(reach + 0.14f, Storey + 2.05f), new Vector2(reach * 0.8f, Storey + 2.5f), new Vector2(reach * 0.4f, Storey + 2.82f), new Vector2(0.02f, Storey + 2.95f) }, 9, (_, j) => j == 0 ? ConePen.Ohia : terrace % 2 == 0 ? ConePen.Rust : ConePen.Clinker, 90f, 270f);
    }

    public static void Low(ConePen p, Vector3 lo, Vector3 hi, string[] tones, int seed)
    {
        bool alongX = hi.x - lo.x > hi.z - lo.z;
        float l = alongX ? hi.x - lo.x : hi.z - lo.z;
        int n = Mathf.Max(1, Mathf.RoundToInt(l / 0.95f));
        p.As(GrownShown.Whole, () =>
        {
            for (int k = 0; k < n; k++)
            {
                float a = l * k / n + (k > 0 ? 0.012f : 0f), b = l * (k + 1) / n, up = hi.y + 0.05f * ConePen.U(seed, k, 8511);
                p.Block(ConePen.Pick(tones, seed, k, 8513), alongX ? new Vector3(lo.x + a, lo.y, lo.z) : new Vector3(lo.x, lo.y, lo.z + a), alongX ? new Vector3(lo.x + b, up, hi.z) : new Vector3(hi.x, up, lo.z + b), alongX ? 0f : 0.05f, alongX ? 0.05f : 0f);
            }
        });
        p.As(GrownShown.Plain, () => p.Block(tones[0], lo, hi));
    }

    static void Rock(ConePen p, float w, float d, int seed) => p.In(() =>
    {
        int n = Mathf.RoundToInt((w - 2f * Thick) / 0.9f), rows = 7;
        Vector3 P(int i, int j) => new(Mathf.Lerp(Thick, w - Thick, (float)i / n), Top * j / rows, d - 0.12f - (i == 0 || i == n || j == 0 || j == rows ? 0f : 0.16f * ConePen.U(seed, i * 17 + j, 8521)));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < rows; j++)
            {
                string look = ConePen.Pick(RockTones, seed, i * 17 + j, 8523);
                p.Poly(look, Vector3.back, P(i, j), P(i + 1, j), P(i + 1, j + 1));
                p.Poly(look, Vector3.back, P(i, j), P(i + 1, j + 1), P(i, j + 1));
            }
    });

    static List<ConeCell> Around(float x0, float z0, float x1, float z1, float wz0, float wx1, float wz1) => new() { new(x0, z0, x1 - x0, wz0 - z0), new(x0, wz1, x1 - x0, z1 - wz1), new(wx1, wz0, x1 - wx1, wz1 - wz0) };

    static void Floors(ConePen p, ConeHome h, int seed)
    {
        float w = h.wide, d = h.deep, back = SetBack(h), x0 = Thick, x1 = w - Thick;
        p.In(() =>
        {
            int nx = Mathf.RoundToInt((x1 - x0) / 0.8f), nz = Mathf.RoundToInt(d / 0.8f);
            for (int i = 0; i < nx; i++)
                for (int k = 0; k < nz; k++) p.Poly(ConePen.Pick(ConePen.Slabs, seed, i * 23 + k, 8531), Vector3.up, new Vector3(Mathf.Lerp(x0, x1, (float)i / nx), 0.015f, Mathf.Lerp(Thick, d, (float)k / nz)), new Vector3(Mathf.Lerp(x0, x1, (i + 1f) / nx), 0.015f, Mathf.Lerp(Thick, d, (float)k / nz)), new Vector3(Mathf.Lerp(x0, x1, (i + 1f) / nx), 0.015f, Mathf.Lerp(Thick, d, (k + 1f) / nz)), new Vector3(Mathf.Lerp(x0, x1, (float)i / nx), 0.015f, Mathf.Lerp(Thick, d, (k + 1f) / nz)));
            float well = x0 + StairWide + 0.06f, end = StairFoot + StairRun, front = back > 0f ? back + 0.02f : Thick;
            foreach (var c in Around(x0, 0.02f, x1, d - 0.1f, WellFrom, well, end))
            {
                p.Poly(ConePen.Warm, Vector3.down, new Vector3(c.xMin, Storey - Slab, c.yMin), new Vector3(c.xMax, Storey - Slab, c.yMin), new Vector3(c.xMax, Storey - Slab, c.yMax), new Vector3(c.xMin, Storey - Slab, c.yMax));
                float from = Mathf.Max(c.yMin, front);
                int boards = Mathf.Max(1, Mathf.RoundToInt((c.yMax - from) / 0.34f));
                if (c.yMax > from) for (int k = 0; k < boards; k++) p.Poly(ConePen.U(seed, k, 8533) < 0.55f ? ConePen.Ohia : ConePen.U(seed, k, 8533) < 0.8f ? CityLooks.TreeBark : CityLooks.DarkWood, Vector3.up, new Vector3(c.xMin, Storey, Mathf.Lerp(from, c.yMax, (float)k / boards)), new Vector3(c.xMax, Storey, Mathf.Lerp(from, c.yMax, (float)k / boards)), new Vector3(c.xMax, Storey, Mathf.Lerp(from, c.yMax, (k + 1f) / boards)), new Vector3(c.xMin, Storey, Mathf.Lerp(from, c.yMax, (k + 1f) / boards)));
            }
            p.Poly(ConePen.Ohia, Vector3.left, new Vector3(well, Storey - Slab, WellFrom), new Vector3(well, Storey, WellFrom), new Vector3(well, Storey, end), new Vector3(well, Storey - Slab, end));
            p.Poly(ConePen.Ohia, Vector3.forward, new Vector3(x0, Storey - Slab, WellFrom), new Vector3(x0, Storey, WellFrom), new Vector3(well, Storey, WellFrom), new Vector3(well, Storey - Slab, WellFrom));
            p.Poly(ConePen.Ohia, Vector3.back, new Vector3(x0, Storey - Slab, end), new Vector3(x0, Storey, end), new Vector3(well, Storey, end), new Vector3(well, Storey - Slab, end));
            for (float z = 1.3f; z < d - 0.4f; z += 1.25f)
            {
                float from = z > WellFrom - 0.1f && z < end + 0.1f ? well : x0;
                p.Solid(SolidShape.Box, ConePen.Ohia, new Vector3((from + x1) * 0.5f, Storey - Slab - 0.05f, z), new Vector3(x1 - from, 0.12f, 0.15f));
                if (z > back + 0.6f) p.Solid(SolidShape.Box, ConePen.Ohia, new Vector3(w * 0.5f, Top - 0.35f, z), new Vector3(x1 - x0, 0.12f, 0.15f));
            }
            p.Poly(ConePen.Warm, Vector3.down, new Vector3(x0, Top - 0.3f, back), new Vector3(x1, Top - 0.3f, back), new Vector3(x1, Top - 0.3f, d), new Vector3(x0, Top - 0.3f, d));
            foreach (float z in new[] { WellFrom, (WellFrom + end) * 0.5f, end - 0.05f }) p.Solid(SolidShape.Box, ConePen.Ohia, new Vector3(well + 0.03f, Storey + 0.45f, z), new Vector3(0.07f, 0.9f, 0.07f));
            p.Bar(ConePen.Ohia, new Vector3(well + 0.03f, Storey + 0.9f, WellFrom), new Vector3(well + 0.03f, Storey + 0.9f, end - 0.05f), 0.07f);
            p.Bar(ConePen.Ohia, new Vector3(x0, Storey + 0.9f, WellFrom), new Vector3(well + 0.03f, Storey + 0.9f, WellFrom), 0.07f);
        });
    }

    static void Stair(ConePen p) => p.In(() =>
        p.Steps(new Vector3(Thick + StairWide * 0.5f + 0.01f, 0.015f, StairFoot), Vector3.forward, Storey - 0.015f, Treads, StairRun, StairWide, k => k % 5 == 3 ? CityLooks.TreeBark : ConePen.Ohia, 0.34f));

    static void Roof(ConePen p, ConeHome h, int seed)
    {
        float w = h.wide, d = h.deep + ConeLandingGround.Behind + 0.1f, front = h.front == ConeFront.Balcony ? SetBack(h) : 0f;
        int nx = Mathf.RoundToInt(w / 1.2f), nz = Mathf.RoundToInt((d - front) / 1.2f);
        p.As(GrownShown.Whole, () =>
        {
            for (int i = 0; i < nx; i++)
                for (int k = 0; k < nz; k++) p.Poly(ConePen.Pick(h.terrace == 6 ? ConePen.Slabs : ConePen.Lavas, seed, i * 29 + k, 8541), Vector3.up, new Vector3(w * i / nx, Top, front + (d - front) * k / nz), new Vector3(w * (i + 1) / nx, Top, front + (d - front) * k / nz), new Vector3(w * (i + 1) / nx, Top, front + (d - front) * (k + 1) / nz), new Vector3(w * i / nx, Top, front + (d - front) * (k + 1) / nz));
        });
        p.As(GrownShown.Plain, () => p.Poly(ConePen.Sheen, Vector3.up, new Vector3(0f, Top, front), new Vector3(w, Top, front), new Vector3(w, Top, d), new Vector3(0f, Top, d)));
        var tones = h.terrace == 6 ? ConePen.Pumices : ConePen.Lavas;
        Low(p, new Vector3(0f, Top - 0.05f, front), new Vector3(w, Top + 0.55f, front + 0.28f), tones, seed + 1);
        Low(p, new Vector3(0f, Top - 0.05f, front + 0.28f), new Vector3(0.26f, Top + 0.5f, h.deep - 0.15f), tones, seed + 2);
        Low(p, new Vector3(w - 0.26f, Top - 0.05f, front + 0.28f), new Vector3(w, Top + 0.5f, h.deep - 0.15f), tones, seed + 3);
        float cx = w - 1.15f, cz = h.deep - 1.05f;
        p.Block(ConePen.Clinker, new Vector3(cx - 0.45f, Top - 0.05f, cz - 0.42f), new Vector3(cx + 0.45f, Top + 1.45f, cz + 0.42f), 0.14f, 0.14f);
        p.Block(ConePen.Lava, new Vector3(cx - 0.4f, Top + 1.45f, cz - 0.36f), new Vector3(cx + 0.4f, Top + 1.6f, cz + 0.36f), 0f, 0f, CityLooks.Soot);
        p.As(GrownShown.Whole, () => ConeRooms.OnRoof(p, h, seed, front));
    }

    static void Outside(ConePen p, ConeHome h, int seed, string glass)
    {
        float w = h.wide, door = DoorAt(h), half = DoorOf(h) * 0.5f;
        if (Shop(h) || h.trade == ConeTrade.Innkeeper)
        {
            string cloth = h.trade switch { ConeTrade.Baker => CityLooks.Saffron, ConeTrade.Knapper => CityLooks.Linen, ConeTrade.SulphurSeller => CityLooks.FlameGold, ConeTrade.Innkeeper => CityLooks.FlameDeep, _ => CityLooks.Indigo };
            float lo = h.trade == ConeTrade.Innkeeper ? 0.3f : door - half - 0.4f, hi = h.trade == ConeTrade.Innkeeper ? w - 0.3f : door + half + 0.4f;
            p.Cloth(cloth, new Vector3(lo, 2.3f, -1.9f), new Vector3(hi, 2.3f, -1.9f), new Vector3(hi, 2.85f, -0.05f), new Vector3(lo, 2.85f, -0.05f), 0.14f, Mathf.RoundToInt((hi - lo) / 0.7f), 2, CityLooks.Linen);
            foreach (float x in new[] { lo + 0.1f, hi - 0.1f }) p.Bar(ConePen.Ohia, new Vector3(x, 0f, -1.85f), new Vector3(x, 2.32f, -1.85f), 0.1f, SolidShape.Round);
            p.Bar(ConePen.Ohia, new Vector3(lo, 2.3f, -1.87f), new Vector3(hi, 2.3f, -1.87f), 0.08f, SolidShape.Round);
            ConeShops.ShopFront(p, h, seed, lo, hi);
            return;
        }
        float tree = Mathf.Min(w - 0.55f, door + half + 0.72f), seat = w > 9f ? w * 0.2f : w * 0.27f;
        p.Block(ConePen.Lava, new Vector3(tree - 0.42f, 0f, -0.95f), new Vector3(tree + 0.42f, 0.5f, -0.3f), 0.04f, 0.04f, CityLooks.Soot);
        p.OhiaTree(new Vector3(tree, 0.45f, -0.6f), 1.7f + 0.5f * ConePen.U(seed, 1, 8551), seed, 0.55f);
        p.Block(ConePen.Sheen, new Vector3(seat - 0.85f, 0f, -0.85f), new Vector3(seat + 0.85f, 0.42f, -0.2f), 0.03f, 0.03f, ConePen.Ash);
        if (ConePen.U(seed, 2, 8551) < 0.5f) p.Solid(SolidShape.Box, ConePen.Pick(new[] { CityLooks.Saffron, CityLooks.FlameDeep, CityLooks.Indigo }, seed, 3), new Vector3(seat, 0.44f, -0.52f), new Vector3(1.1f, 0.04f, 0.42f));
        p.As(GrownShown.Whole, () =>
        {
            float side = seat + 1.1f < door - half - 0.3f ? seat + 1.05f : seat - 1.1f;
            if (side > 0.25f && Mathf.Abs(side - door) > half + 0.35f) p.Jar(new Vector3(side, 0f, -0.55f), 0.46f, 0.72f, ConePen.Pick(new[] { ConePen.Rust, ConePen.Ash, ConePen.Clinker }, seed, 4), 9);
            for (int k = 0; k < 5; k++) p.Float(new Vector3(door - half - 0.28f, 2.35f - 0.05f * k, -0.5f - 0.02f * k), 0.1f + 0.28f * k, 0.13f, ConePen.Glasses[(seed + k) % 5]);
            p.Bar(ConePen.Ohia, new Vector3(door - half - 0.28f, 2.38f, 0f), new Vector3(door - half - 0.28f, 2.38f, -0.65f), 0.06f);
        });
        p.In(() =>
        {
            float leaf = door + half + 0.04f;
            for (int k = 0; k < 4; k++) p.Block(k % 2 == 0 ? ConePen.Ohia : CityLooks.TreeBark, new Vector3(leaf + 0.24f * k, 0.03f, Thick + 0.02f), new Vector3(leaf + 0.24f * k + 0.225f, 1.98f, Thick + 0.08f));
            foreach (float y in new[] { 0.4f, 1.6f }) p.Block(ConePen.Obsidian, new Vector3(leaf, y, Thick + 0.08f), new Vector3(leaf + 0.95f, y + 0.09f, Thick + 0.1f));
        });
        p.Bar(ConePen.Obsidian, new Vector3(door, 2.62f, -0.15f), new Vector3(door, 2.62f, -0.55f), 0.05f);
        p.Lantern(new Vector3(door, 2.22f, -0.55f), 0.26f, ConePen.Amber);
        _ = glass;
    }

    public const float HutWall = 0.4f;

    public static void Hut(KitRecipe r, ConeHome h, int seed)
    {
        var p = new ConePen(r);
        float w = h.wide, d = h.deep, x = w * 0.5f, throat = 1.35f, middle = throat + (d - throat) * 0.5f, rx = w * 0.5f, rz = (d - throat) * 0.5f + 0.35f, high = 3.5f, half = DoorWide * 0.5f + 0.02f;
        const int sides = 22, rows = 7;
        float Bulge(float a, float up) => 1f + 0.05f * Mathf.Sin(3f * a + seed) + 0.03f * Mathf.Sin(7f * a + 2f * up);
        Vector3 On(int i, int j, float thick)
        {
            float a = 6.2832f * i / sides, u = 1.5708f * j / rows, y = Mathf.Sin(u), c = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(u)), 0.72f);
            return new Vector3(x + Mathf.Sin(a) * (rx - thick) * c * Bulge(a, y), y * (high - thick), middle + Mathf.Cos(a) * (rz - thick) * c * Bulge(a, y));
        }
        bool Mouth(Vector3 q) => Mathf.Abs(q.x - x) < half + 0.32f && q.y < 2.5f && q.z < middle;
        void Shell(float thick, Func<int, int, string> look, bool inside, int step)
        {
            for (int i = 0; i < sides; i += step)
                for (int j = 0; j < rows; j++)
                {
                    Vector3 a = On(i, j, thick), b = On((i + step) % sides, j, thick), c = On((i + step) % sides, j + 1, thick), e = On(i, j + 1, thick), m = (a + b + c + e) * 0.25f;
                    if (Mouth(m)) continue;
                    var out_ = m - new Vector3(x, 0.4f, middle);
                    p.Poly(look(i, j), inside ? -out_ : out_, a, b, c, e);
                }
        }
        p.As(GrownShown.Whole, () => Shell(0f, (i, j) => j > 5 ? CityLooks.LeafDeep : ConePen.Pick(j < 2 ? ConePen.Lavas : ConePen.Clinkers, seed, i * 11 + j, 8561), false, 1));
        p.As(GrownShown.Plain, () => Shell(0f, (_, j) => j > 2 ? ConePen.Rust : ConePen.Clinker, false, 2));
        p.In(() => Shell(HutWall, (i, j) => ConePen.U(seed, i * 11 + j, 8563) < 0.3f ? ConePen.Ash : ConePen.Warm, true, 1));
        var f = new ConeWallForm { from = new Vector3(x - 1.2f, 0f, 0.35f), length = 2.4f, high = 2.75f, thick = 0.3f, batter = 0.15f, tones = ConePen.Lavas, seed = seed, lined = false, stone = 0.6f };
        f.holes.Add(new ConeHole { at = 1.2f, wide = DoorWide, high = DoorHigh, trim = seed % 2 == 0 ? ConePen.Rust : ConePen.Warm, border = 0.18f });
        p.Wall(f);
        HutMouth(p, x, middle, rz, half, seed);
        HutLining(p, w, d, x, middle, rx, rz, half, seed);
        p.Block(ConePen.Clinker, new Vector3(x + 0.75f, 2.3f, middle + 0.5f), new Vector3(x + 1.45f, 4.1f, middle + 1.15f), 0.12f, 0.12f, CityLooks.Soot);
        foreach (float s in new[] { -1f, 1f })
        {
            var eye = new Vector3(x + s * rx * 0.86f, 1.75f, middle - rz * 0.32f);
            p.Ball(eye, 0.52f, ConePen.Glasses[(seed + (s > 0f ? 1 : 0)) % 5], 9);
        }
        p.Lantern(new Vector3(x, 2.3f, -0.02f), 0.22f, ConePen.Amber);
        p.Bar(ConePen.Ohia, new Vector3(x, 2.64f, 0.3f), new Vector3(x, 2.64f, -0.05f), 0.05f);
        p.Jar(new Vector3(x - 1.55f, 0f, 0.35f), 0.44f, 0.66f, ConePen.Ash, 8);
        r.Door(x, DoorWide, DoorHigh, 0.35f, 0f);
        r.Threshold(new Vector3(x - half + 0.1f, 0f, 0.2f), new Vector3(x + half - 0.1f, DoorHigh, middle - rz * 0.62f + 0.35f), 0.35f);
        r.Room(new Vector3(x - rx * 0.55f, 0f, middle - rz * 0.45f), new Vector3(x + rx * 0.55f, 2.2f, middle + rz * 0.55f));
        r.Block(SolidShape.Dome, ConePen.Clinker, new Vector3(0f, 0f, 0.6f), new Vector3(w, high, d));
        ConeRooms.Hut(p, h, seed, x, middle, rx - HutWall, rz - HutWall);
    }

    static void HutMouth(ConePen p, float x, float middle, float rz, float half, int seed)
    {
        for (int k = 0; k < 10; k++)
        {
            float a0 = Mathf.PI * k / 10f, a1 = Mathf.PI * (k + 1f) / 10f, deep = middle - rz * 0.62f;
            Vector3 Q(float a, float grow, float z) => new(x - Mathf.Cos(a) * (half + grow), 1.52f + Mathf.Sin(a) * (0.6f + grow), z);
            p.Poly(ConePen.Pick(ConePen.Lavas, seed, k, 8565), Vector3.up + new Vector3(-Mathf.Cos(a0), 0f, 0f), Q(a0, 0.65f, 0.4f), Q(a1, 0.65f, 0.4f), Q(a1, 0.65f, deep + 1.2f), Q(a0, 0.65f, deep + 1.2f));
            p.In(() => p.Poly(ConePen.Sheen, new Vector3(Mathf.Cos(a0), -1f, 0f), Q(a0, 0f, 0.6f), Q(a1, 0f, 0.6f), Q(a1, 0f, deep + 0.35f), Q(a0, 0f, deep + 0.35f)));
        }
        foreach (float s in new[] { -1f, 1f })
        {
            float deep = middle - rz * 0.62f;
            p.Poly(ConePen.Lava, Vector3.right * s, new Vector3(x + s * (half + 0.65f), 0f, 0.4f), new Vector3(x + s * (half + 0.65f), 1.52f, 0.4f), new Vector3(x + s * (half + 0.65f), 1.52f, deep + 0.8f), new Vector3(x + s * (half + 0.65f), 0f, deep + 0.8f));
            p.In(() => p.Poly(ConePen.Sheen, Vector3.left * s, new Vector3(x + s * half, 0f, 0.6f), new Vector3(x + s * half, 1.52f, 0.6f), new Vector3(x + s * half, 1.52f, deep + 0.35f), new Vector3(x + s * half, 0f, deep + 0.35f)));
        }
    }

    static void HutLining(ConePen p, float w, float d, float x, float middle, float rx, float rz, float half, int seed)
    {
        p.In(() =>
        {
            float deep = middle - rz * 0.62f + 0.35f;
            for (int k = 0; k < 10; k++)
            {
                float a0 = Mathf.PI * k / 10f, a1 = Mathf.PI * (k + 1f) / 10f;
                Vector3 Q(float a, float grow) => new(x - Mathf.Cos(a) * (half + grow), 1.52f + Mathf.Sin(a) * (0.6f + grow), deep);
                p.Poly(ConePen.Warm, Vector3.forward, Q(a0, 0f), Q(a1, 0f), Q(a1, 0.75f), Q(a0, 0.75f));
            }
            foreach (float s in new[] { -1f, 1f }) p.Poly(ConePen.Warm, Vector3.forward, new Vector3(x + s * half, 0f, deep), new Vector3(x + s * (half + 0.75f), 0f, deep), new Vector3(x + s * (half + 0.75f), 1.52f, deep), new Vector3(x + s * half, 1.52f, deep));
            for (int k = 0; k < 7; k++)
                for (int i = 0; i < 6; i++)
                {
                    Vector3 Q(int a, int b) { float px = Mathf.Lerp(0f, w, a / 6f), pz = Mathf.Lerp(0.3f, d, b / 7f); return new Vector3(px, 0.015f, pz); }
                    var m = (Q(i, k) + Q(i + 1, k + 1)) * 0.5f;
                    if (m.z > middle - rz * 0.5f ? new Vector2((m.x - x) / rx, (m.z - middle) / rz).magnitude < 1f : Mathf.Abs(m.x - x) < 0.95f) p.Poly(ConePen.Pick(ConePen.Slabs, seed, k * 7 + i, 8567), Vector3.up, Q(i, k), Q(i + 1, k), Q(i + 1, k + 1), Q(i, k + 1));
                }
        });
    }
}
