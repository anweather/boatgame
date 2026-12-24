using System;
using UnityEngine;
using Hole = SaltParts.Hole;
using static SaltOutdoors;

// The white salt city's market: its square, the stalls under their awnings and the shade lane that leads to it.
public static class SaltMarket
{
    const string Glass = SaltParts.Glass;

    public static void StallOf(KitRecipe r, string goods, int seed) => Stall((_, _, _) => new SaltYard(r, -Land), 0f, 0f, 0f, goods, seed);

    static void Stall(Func<string, float, float, SaltYard> New, float x, float z, float turn, string goods, int seed)
    {
        var y = New("market stall", x, z);
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 L(float a, float up, float b) => y.W(x, Land + up, z) + by * new Vector3(a, 0f, b);
        void Solid(SolidShape s, string look, Vector3 at, Vector3 size) => y.r.Add(s, look, at, size, by);
        y.r.Begin(KitPart.Plank, Palm);
        foreach (float a in new[] { -1.3f, 1.3f })
        {
            SaltParts.Bar(y.r, Palm, L(a, 0f, 1f), L(a, 2.75f, 1f), 0.08f);
            SaltParts.Bar(y.r, Palm, L(a, 0f, -0.75f), L(a, 2.2f, -0.75f), 0.08f);
        }
        SaltParts.Awning(y.r, L(-1.6f, 2.8f, 1.1f), L(1.6f, 2.8f, 1.1f), L(1.6f, 2.15f, -1.25f), L(-1.6f, 2.15f, -1.25f), seed % 2 == 0 ? Pink : Deep, 0.22f, seed, seed % 3 == 0 ? Linen : null);
        Solid(SolidShape.Box, Block, L(-0.95f, 0.36f, -0.1f), new Vector3(0.34f, 0.72f, 0.8f));
        Solid(SolidShape.Box, Block, L(0.95f, 0.36f, -0.1f), new Vector3(0.34f, 0.72f, 0.8f));
        Solid(SolidShape.Box, Palm, L(0f, 0.76f, -0.1f), new Vector3(2.5f, 0.07f, 1f));
        for (int k = 0; k < 8; k++)
        {
            var at = L(-0.98f + 0.28f * k, 0.8f, -0.32f + 0.42f * (k % 2));
            switch (goods)
            {
                case "salt": SaltParts.Cone(y.r, at, 0.3f, 0.28f + 0.2f * U(seed, k, 8831)); break;
                case "cloth": Solid(SolidShape.Box, k % 3 == 0 ? Rose : k % 3 == 1 ? Pink : Deep, at + Vector3.up * 0.1f, new Vector3(0.25f, 0.2f, 0.4f)); break;
                case "glass": Solid(SolidShape.Round, k % 3 == 0 ? Pink : Glass, at + Vector3.up * 0.14f, new Vector3(0.12f, 0.28f, 0.12f)); break;
                case "dates": SaltParts.Basket(y.r, at, 0.32f, 0.2f, CityLooks.DarkWood, seed + k); break;
                case "shrimp": SaltParts.Basket(y.r, at, 0.34f, 0.16f, k % 2 == 0 ? Pink : Deep, seed + k); break;
                default: Solid(SolidShape.Dome, CityLooks.OchreBoard, at + Vector3.up * 0.05f, new Vector3(0.27f, 0.12f, 0.24f)); break;
            }
        }
        SaltParts.Basket(y.r, L(-1.75f, 0f, -0.4f), 0.62f, 0.4f, goods == "dates" ? CityLooks.DarkWood : goods == "salt" ? Pillar : null, seed);
        SaltParts.Lantern(y.r, L(0f, 1.95f, -1.05f), 0.28f, true);
    }

    public static void MarketSquare(Func<string, float, float, SaltYard> New, SaltQuarterPlan p)
    {
        foreach (var (x, z, turn, goods, seed) in new[] { (230.4f, 211.4f, 90f, "cloth", 2), (234f, 214.6f, 0f, "shrimp", 11), (230.2f, 228.4f, 90f, "salt", 3), (233.6f, 230.6f, 0f, "dates", 4), (247f, 231.6f, 200f, "glass", 5), (251.4f, 233f, 180f, "bread", 13), (259.6f, 236f, 180f, "shrimp", 6), (246.2f, 206.4f, 20f, "bread", 9), (259.4f, 213f, -80f, "salt", 8) }) Stall(New, x, z, turn, goods, seed);
        foreach (var (x0, z0, wide, deep, seed) in new[] { (227.8f, 209.8f, 8.4f, 6.4f, 3), (228.4f, 226.4f, 7f, 5.6f, 4), (244.6f, 229.6f, 8.2f, 5.4f, 5) })
        {
            var y = New("shade mats on palm posts", x0 + wide * 0.5f, z0 + deep * 0.5f);
            y.r.Begin(KitPart.Post, Palm);
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 2; j++) SaltParts.Bar(y.r, i == 1 ? Grey : Palm, y.W(x0 + 0.2f + (wide - 0.4f) * i * 0.5f, Land, z0 + 0.2f + (deep - 0.4f) * j), y.W(x0 + 0.2f + (wide - 0.4f) * i * 0.5f + 0.1f * (i - 1), 5.1f + 0.35f * (i == 1 ? 1f : 0f), z0 + 0.2f + (deep - 0.4f) * j), 0.16f);
            for (int j = 0; j < 4; j++) SaltParts.Bar(y.r, Grey, y.W(x0 - 0.3f, 5.15f, z0 + 0.2f + (deep - 0.4f) * j / 3f), y.W(x0 + wide + 0.3f, 5.2f, z0 + 0.2f + (deep - 0.4f) * j / 3f), 0.1f);
            SaltParts.Matting(y.r, y.W(x0, 5.28f, z0), wide, deep, true, seed, seed == 4 ? Frond : Bush, 0.13f);
        }
        void Arcade(string name, float x, float z0, float z1, int n, int gate)
        {
            var y = New(name, x, (z0 + z1) * 0.5f);
            var f = new SaltWalling { seed = 91 + n, thick = 0.8f, batter = 0.01f, crust = 0.18f, proud = 0.04f };
            float each = (z1 - z0) / n;
            for (int k = 0; k < n; k++) f.With(new Hole(each * (k + 0.5f), Datum + Land - 0.1f, each - 0.9f, k == gate ? 4.3f : 3.5f, k == gate ? 1.9f : 1.6f));
            SaltWalls.Wall(y.r, y.W(x + 0.4f, 0f, z0), y.W(x + 0.4f, 0f, z1), Datum + Land - 0.2f, Datum + Land + 4.7f, Vector3.right, f);
            y.r.Begin(KitPart.Wall, Pillar);
            for (int k = 0; k <= n; k++)
            {
                float z = z0 + each * k;
                y.r.Add(SolidShape.Box, Pillar, y.W(x, Land + 4.95f, z), new Vector3(0.5f, 0.5f, 0.5f), Quaternion.identity);
                y.r.Add(SolidShape.Pyramid, Pillar, y.W(x, Land + 5.4f, z), new Vector3(0.6f, 0.45f, 0.6f), Quaternion.identity);
            }
            for (int k = 0; k < n; k++) SaltParts.Lantern(y.r, y.W(x - 0.02f, Land + (k == gate ? 3.75f : 2.95f), z0 + each * (k + 0.5f)), 0.36f, true);
        }
        Arcade("the market's arcade", 263.4f, 209.8f, 242.2f, 7, 3);
        var c = New("brine clock", 240.6f, 224.6f);
        SaltThings.Put(c.r, "the market's brine clock", 0f, Datum + Land + 0.45f, 0f, 200f, SaltTradeThings.Trade("brine clock", 5));
        c.Box(Old, 239.6f, Land, 223.8f, 241.6f, Land + 0.25f, 225.6f);
        c.Box(Pillar, 239.85f, Land + 0.25f, 224f, 241.35f, Land + 0.45f, 225.4f);
        foreach (var (x, z, along) in new[] { (246.6f, 226.8f, true), (258.4f, 218f, false), (236f, 207f, true), (228.6f, 219f, false) })
        {
            var b = New("salt bench", x, z);
            b.Box(Block, x - (along ? 1.1f : 0.28f), Land, z - (along ? 0.28f : 1.1f), x + (along ? 1.1f : 0.28f), Land + 0.42f, z + (along ? 0.28f : 1.1f));
            b.Box(Pink, x - (along ? 0.9f : 0.25f), Land + 0.42f, z - (along ? 0.25f : 0.9f), x + (along ? 0.2f : 0.25f), Land + 0.48f, z + (along ? 0.25f : 0.2f));
        }
        for (int k = 0; k < 3; k++)
        {
            float z = 210f + 11f * k;
            var y = New("streamers", 241f, z);
            Vector3 a = y.W(225.2f, 5.4f, z), b = k == 1 ? y.W(246.4f, 5.6f, 221f) : y.W(263f, 5.9f, k == 0 ? 211f : 236f);
            int n = 16;
            var s = new SaltParts.Shape(y.r, GrownShown.Whole);
            Vector3 At(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (1.1f * 4f * t * (1f - t));
            for (int i = 0; i < n; i++)
            {
                SaltParts.Bar(y.r, Rope, At(i / (float)n), At((i + 1f) / n), 0.022f);
                var m = At((i + 0.5f) / n);
                foreach (int side in new[] { -1, 1 }) s.Quad(i % 3 == 0 ? Deep : i % 3 == 1 ? Linen : Pink, m + Vector3.left * 0.2f, m + Vector3.right * 0.2f, m + new Vector3(0.05f, -0.6f, 0.06f), m + new Vector3(-0.05f, -0.6f, 0.06f), Vector3.forward * side);
            }
        }
    }

    public static void ShadeLane(Func<string, float, float, SaltYard> New)
    {
        for (int k = 0; k < 8; k++)
        {
            float z = 160.6f + 5.6f * k;
            if (z is > 169f and < 175f || z is > 181f and < 186f) continue;
            float x0 = z > 184f ? 219.1f : 220.6f, x1 = z > 184f ? 221.1f : 222.6f, up = 4.2f + 0.5f * U(k, 1, 8841);
            var y = New("lane mats", (x0 + x1) * 0.5f, z);
            y.r.Begin(KitPart.Beam, Palm);
            foreach (float dz in new[] { -1.2f, 1.2f }) SaltParts.Bar(y.r, Palm, y.W(x0 - 0.2f, up, z + dz), y.W(x1 + 0.2f, up + 0.1f, z + dz), 0.09f);
            if (k % 3 == 2) SaltParts.Awning(y.r, y.W(x0, up + 0.06f, z - 1.6f), y.W(x1, up + 0.12f, z - 1.6f), y.W(x1, up + 0.12f, z + 1.6f), y.W(x0, up + 0.06f, z + 1.6f), k % 2 == 0 ? Pink : Deep, 0.3f, k);
            else SaltParts.Matting(y.r, y.W(x0 + 0.05f, up + 0.08f, z - 1.6f), x1 - x0 - 0.1f, 3.2f, false, k, k % 2 == 0 ? Bush : Frond, 0.16f);
        }
        var b = New("room over the lane", 221.6f, 172f);
        var south = new SaltWalling { seed = 5, thick = 0.25f, batter = 0f, crust = 0f, ends = false };
        south.With(new Hole(1f, Datum + 5f, 0.6f, 0.95f, 0.5f, SaltParts.HoleKind.Pane));
        SaltWalls.Wall(b.r, b.W(220.5f, 0f, 170.2f), b.W(222.7f, 0f, 170.2f), Datum + 4.05f, Datum + 6.9f, Vector3.back, south);
        var north = new SaltWalling { seed = 6, thick = 0.25f, batter = 0f, crust = 0f, ends = false };
        north.With(new Hole(1.1f, Datum + 5f, 0.6f, 0.95f, 0.5f, SaltParts.HoleKind.Pane));
        SaltWalls.Wall(b.r, b.W(220.5f, 0f, 173.6f), b.W(222.7f, 0f, 173.6f), Datum + 4.05f, Datum + 6.9f, Vector3.forward, north);
        b.Box(Sand, 220.5f, 4.05f, 170.2f, 222.7f, 4.3f, 173.6f);
        b.Box(Sand, 220.4f, 6.8f, 170.1f, 222.8f, 7f, 173.7f);
        b.r.Begin(KitPart.Beam, Palm);
        for (int k = 0; k < 5; k++) SaltParts.Bar(b.r, k % 2 == 0 ? Palm : Grey, b.W(220.3f, 3.98f, 170.5f + 0.7f * k), b.W(222.9f, 3.98f, 170.5f + 0.7f * k), 0.13f);
        SaltParts.Lantern(b.r, b.W(221.6f, 3.35f, 171.9f), 0.32f, true);
        foreach (var (z, x) in new[] { (178.6f, 221.6f), (192.6f, 220.1f), (201.4f, 220.1f) })
        {
            var w = New("washing", x, z);
            SaltParts.Washing(w.r, w.W(x - 1.05f, 5.3f, z), w.W(x + 1.05f, 5.4f, z + 0.4f), (int)z, Pink, Linen, Bush);
            var l = New("lane lamp", x, z + 1.4f);
            SaltParts.Bar(l.r, Rope, l.W(x - 1.05f, 3.9f, z + 1.4f), l.W(x + 1.05f, 3.9f, z + 1.4f), 0.02f);
            SaltParts.Lantern(l.r, l.W(x, 3.35f, z + 1.4f), 0.32f, true);
        }
    }
}
