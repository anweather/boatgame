using UnityEngine;
using static ChalkOutdoors;

// The chalk quarter's open places: the market's house, stalls, well and folds, the greens' play things, the wool hall's yard, the pasture with its sheep, and the white horse on the hill.
public static class ChalkGreens
{
    public static void Horse(ChalkLaid l)
    {
        var skin = ChalkHorse.Skin((x, z) => l.ground(x, z));
        var at = new Vector3(ChalkHorse.At.x, 0f, ChalkHorse.At.y);
        var r = new KitRecipe("chalk", "white horse", BuildingRole.Street, true, 1f, 1f, 1);
        var g = new Grown(r).Of(White);
        foreach (var s in skin.grown)
        {
            foreach (var v in s.vertices) g.vertices.Add(v - at);
            g.normals.AddRange(s.normals);
            g.triangles.AddRange(s.triangles);
        }
        l.all.Add((r, at, 0f));
    }

    public static void MarketPlace(ChalkLaid l)
    {
        var s = l.plan.Square(ChalkQuarter.MarketHill);
        Vector2 P(float x, float z) => s.at + new Vector2(x, z);
        l.Piece("market house", new Vector3(s.at.x + 3.4f, s.Level(P(8f, 2f)), s.at.y - 1.6f), 0f, r =>
        {
            MarketHouse(r);
        });
        l.Stand(ChalkThings.Bales(31, 3, 2, 2), P(10.2f, 2.9f), 0f);
        l.Stand(ChalkThings.Bench(32, "wool grader", 2.4f), P(6f, 0.4f), 0f);
        l.Stand(ChalkThings.Heap(33, "scales"), P(7.8f, 1.8f), 0f);
        l.Stand(ChalkThings.Heap(34, "fleeces"), P(5f, 3f), 0f);
        l.Piece("well-head", l.On(P(-5.4f, 1.6f)), 0f, r =>
        {
            WellHead(r);
        });
        l.Piece("standing sarsen", l.On(P(-1.4f, -4.8f)), 20f, r =>
        {
            var g = new Grown(r);
            float[] wide = { 1.02f, 0.94f, 1f, 1.08f, 0.96f, 0.6f, 0.04f };
            g.Sheet(8, 6, (i, j) =>
            {
                float a = 6.2832f * (i + 0.5f) / 8f, t = Mathf.Min(1f, j / 5f), square = 1f / Mathf.Max(Mathf.Abs(Mathf.Cos(a)), Mathf.Abs(Mathf.Sin(a))) * 0.86f, lump = 1f + 0.13f * (U(i * 7 + j * 3, 9072) - 0.5f);
                return new Vector3(Mathf.Cos(a) * 0.86f * wide[j] * square * lump + 0.24f * t, -0.3f + 3.5f * t + (j >= 5 ? 0.42f * Mathf.Cos(a) * wide[j] : 0f), Mathf.Sin(a) * 0.36f * wide[j] * square * lump);
            }, (i, j) => U(i * 5 + j, 9073) < 0.8f ? Sarsen : ChalkParts.OldLime, true);
        });
        (float x, float z, float turn, string trade, string awning)[] stalls = { (-10.4f, -5f, 235f, "cheesemonger", Blue), (-12f, 5.6f, 300f, "tailor", Pale), (-3f, 10f, 0f, "glover", Gold), (2.6f, 9.6f, 10f, "herb woman", Blue), (5.4f, -9.6f, 170f, "baker", Pale), (-5.6f, -10.2f, 195f, "tailor", Wool) };
        int n = 0;
        foreach (var (x, z, turn, trade, awning) in stalls)
        {
            int k = n++;
            l.Stand(ChalkThings.Piece("wool stall", 2.8f, 1.7f, 50 + k, r =>
            {
                r.Box(Oak, new Vector3(0.1f, 0.78f, 0.1f), new Vector3(2.7f, 0.86f, 0.95f));
                r.Box(k % 2 == 0 ? Pale : Wool, new Vector3(0.14f, 0.3f, 0.07f), new Vector3(2.66f, 0.8f, 0.1f));
                foreach (float a in new[] { 0.06f, 2.74f })
                {
                    ChalkParts.Bar(r, Ash, new Vector3(a, -0.2f, 0.08f), new Vector3(a, 2.25f, 0.02f), 0.08f);
                    ChalkParts.Bar(r, Ash, new Vector3(a, -0.2f, 1.6f), new Vector3(a, 2.75f, 1.62f), 0.08f);
                }
                var g = new Grown(r);
                ChalkParts.TwoSided(g, 6, 3, (i, j) => { float t = Mathf.Min(1f, j / 2f), a = -0.15f + 3.1f * i / 6f; return j == 3 ? new Vector3(a, 1.98f + (i % 2 == 0 ? 0f : 0.1f), -0.3f) : new Vector3(a, Mathf.Lerp(2.8f, 2.24f, t) - 0.12f * Mathf.Sin(Mathf.PI * i / 6f) - 0.06f * Mathf.Sin(Mathf.PI * t), Mathf.Lerp(1.8f, -0.28f, t)); }, awning);
                ChalkThings.Wares(r, trade, 0.2f, 2.6f, 0.86f, 0.5f, 50 + k);
                ChalkParts.Basket(r, new Vector3(0.4f, 0f, 1.3f), 0.5f, 0.4f, Wool);
                ChalkParts.Lamp(r, new Vector3(1.4f, 2.3f, 0.3f), 0.25f, 0.8f);
            }), P(x, z), turn);
        }
        l.Piece("hurdle fold", l.On(P(-9.6f, -0.6f)), 12f, r =>
        {
            ChalkThings.Hurdles(r, 3.4f, 2.6f, 1.05f);
            r.Box(Straw, new Vector3(0.1f, 0f, 0.1f), new Vector3(3.3f, 0.05f, 2.5f));
            for (int k = 0; k < 5; k++) Sheep(r, new Vector3(0.6f + 0.62f * k - (k > 2 ? 1.5f : 0f), 0f, k > 2 ? 1.9f : 0.75f), 40f + 63f * k, k);
        });
        l.Piece("cart", l.On(P(-13.4f, -1.4f)), 105f, Cart);
        l.Stand(Bench(), P(-2.8f, 1.2f), 90f);
        l.Stand(Bench(), P(1.4f, -6.6f), 200f);
    }

    static void MarketHouse(KitRecipe r)
    {
        const float w = 9.4f, d = 6.6f, up = 3.1f;
        foreach (float x in new[] { 0.3f, w / 3f, w * 2f / 3f, w - 0.3f })
            foreach (float z in new[] { 0.3f, d - 0.3f })
            {
                r.Box(Sarsen, new Vector3(x - 0.36f, -0.7f, z - 0.36f), new Vector3(x + 0.36f, 0.36f, z + 0.36f));
                r.Box(Oak, new Vector3(x - 0.16f, 0.36f, z - 0.16f), new Vector3(x + 0.16f, up, z + 0.16f));
                foreach (int e in new[] { -1, 1 }) if (x + e * 0.8f > 0f && x + e * 0.8f < w) ChalkParts.Slat(r, Dark, new Vector3(x, up - 0.95f, z), new Vector3(x + e * 0.8f, up - 0.12f, z), 0.12f, 0.18f, Vector3.forward);
            }
        foreach (float z in new[] { 0.3f, d - 0.3f }) r.Box(Dark, new Vector3(0f, up - 0.12f, z - 0.17f), new Vector3(w, up + 0.16f, z + 0.17f));
        foreach (float x in new[] { 0.3f, w * 0.5f, w - 0.3f }) r.Box(Dark, new Vector3(x - 0.15f, up - 0.1f, 0f), new Vector3(x + 0.15f, up + 0.16f, d));
        var t = new ChalkParts.Thatch { alongZ = false, a0 = 0f, a1 = d, l0 = 0f, l1 = w, y = up + 0.1f, rise = 4.6f, over = 0.9f, before = 0.8f, after = 0.8f, hipBefore = 0.8f, hipAfter = 0.8f, hipRun = 2.6f, thick = 0.42f, age = 0.25f };
        t.Lay(r, 41, false);
        ChalkParts.Lamp(r, new Vector3(w * 0.5f, up, d * 0.5f), 0.4f, 1.5f);
    }

    static void WellHead(KitRecipe r)
    {
        r.Add(SolidShape.Round, Sarsen, new Vector3(0f, 0.08f, 0f), new Vector3(3.8f, 0.34f, 3.8f), Quaternion.identity);
        for (int k = 0; k < 10; k++)
        {
            float a = k * 0.628f;
            r.Add(SolidShape.Box, k % 2 == 0 ? Sarsen : White, new Vector3(Mathf.Cos(a) * 1f, 0.6f, Mathf.Sin(a) * 1f), new Vector3(0.32f, 0.9f, 0.68f), Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f));
        }
        r.Add(SolidShape.Round, ChalkParts.Spring, new Vector3(0f, 0.5f, 0f), new Vector3(1.75f, 0.2f, 1.75f), Quaternion.identity);
        foreach (float x in new[] { -1.15f, 1.15f }) ChalkParts.Bar(r, Dark, new Vector3(x, 0.1f, 0f), new Vector3(x, 2.7f, 0f), 0.2f, SolidShape.Box);
        ChalkParts.Bar(r, Oak, new Vector3(-1.2f, 1.9f, 0f), new Vector3(1.5f, 1.9f, 0f), 0.28f);
        r.Add(SolidShape.Round, Rope, new Vector3(0f, 1.9f, 0f), new Vector3(0.42f, 0.7f, 0.42f), Quaternion.Euler(0f, 0f, 90f));
        ChalkParts.Bar(r, Rope, new Vector3(0f, 1.8f, 0.14f), new Vector3(0f, 1.1f, 0.14f), 0.04f);
        r.Add(SolidShape.Round, Oak, new Vector3(0f, 0.95f, 0.14f), new Vector3(0.36f, 0.34f, 0.36f), Quaternion.identity);
        r.Add(SolidShape.Pyramid, Straw, new Vector3(0f, 3.2f, 0f), new Vector3(3.4f, 1.3f, 2.4f), Quaternion.identity);
    }

    public static void Sheep(KitRecipe r, Vector3 at, float turn, int k)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        void Add(SolidShape s, string look, Vector3 p, Vector3 size, float tip = 0f) => r.Add(s, look, at + by * p, size, by * Quaternion.Euler(tip, 0f, 0f));
        Add(SolidShape.Box, Wool, new Vector3(0f, 0.5f, 0f), new Vector3(0.38f, 0.34f, 0.72f));
        Add(SolidShape.Dome, Wool, new Vector3(0f, 0.66f, 0f), new Vector3(0.54f, 0.34f, 0.92f));
        Add(SolidShape.Box, k % 3 == 0 ? Flint : Linen, new Vector3(0f, k % 2 == 0 ? 0.8f : 0.5f, 0.52f), new Vector3(0.17f, 0.2f, 0.28f), k % 2 == 0 ? 10f : 50f);
        foreach (int s in new[] { -1, 1 }) foreach (float z in new[] { -0.24f, 0.24f }) Add(SolidShape.Box, Flint, new Vector3(0.13f * s, 0.17f, z), new Vector3(0.07f, 0.36f, 0.07f));
    }

    static void Cart(KitRecipe r)
    {
        r.Box(Oak, new Vector3(-0.75f, 0.72f, -1.3f), new Vector3(0.75f, 0.82f, 1.3f));
        foreach (float x in new[] { -0.75f, 0.69f }) r.Box(Grey, new Vector3(x, 0.82f, -1.3f), new Vector3(x + 0.06f, 1.25f, 1.3f));
        foreach (int s in new[] { -1, 1 })
        {
            r.Add(SolidShape.Round, Oak, new Vector3(s * 0.9f, 0.6f, 0f), new Vector3(1.2f, 0.1f, 1.2f), Quaternion.Euler(0f, 0f, 90f));
            r.Add(SolidShape.Round, Dark, new Vector3(s * 0.94f, 0.6f, 0f), new Vector3(0.95f, 0.08f, 0.95f), Quaternion.Euler(0f, 0f, 90f));
            ChalkParts.Bar(r, Ash, new Vector3(s * 0.5f, 0.76f, 1.2f), new Vector3(s * 0.45f, 0.2f, 3.1f), 0.09f, SolidShape.Box);
        }
        foreach (var (x, y, z) in new[] { (-0.3f, 0.82f, -0.7f), (0.32f, 0.82f, -0.2f), (-0.25f, 0.82f, 0.5f), (0.1f, 1.35f, -0.4f) }) ChalkParts.Sack(r, new Vector3(x, y, z), 0.75f, 0.7f, 0.7f, Wool, 30f * x, 4);
    }

    public static void Greens(ChalkLaid l)
    {
        var g = l.plan.Square(ChalkQuarter.ClothGreen);
        Vector2 P(float x, float z) => g.at + new Vector2(x, z);
        KitRecipe See() => ChalkThings.Piece("oak seesaw", 3.6f, 0.6f, 1, r =>
        {
            r.Box(Sarsen, new Vector3(1.5f, -0.1f, 0.05f), new Vector3(2.1f, 0.42f, 0.55f));
            ChalkParts.Slat(r, Oak, new Vector3(0f, 0.72f, 0.3f), new Vector3(3.6f, 0.2f, 0.3f), 0.34f, 0.08f, Vector3.up);
            foreach (float t in new[] { 0.14f, 0.86f }) ChalkParts.Bar(r, Ash, new Vector3(3.6f * t, Mathf.Lerp(0.72f, 0.2f, t), 0.3f), new Vector3(3.6f * t, Mathf.Lerp(0.72f, 0.2f, t) + 0.4f, 0.3f), 0.06f, SolidShape.Box);
        });
        l.Stand(See(), P(-3f, -5f), 25f);
        l.Piece("tree swing", l.On(P(3.4f, 5f)), 70f, r =>
        {
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) ChalkParts.Bar(r, Ash, new Vector3(s * 1.7f, -0.2f, e * 1.1f), new Vector3(s * 1.5f, 3.1f, 0f), 0.13f);
            ChalkParts.Bar(r, Ash, new Vector3(-1.8f, 3.1f, 0f), new Vector3(1.8f, 3.1f, 0f), 0.14f);
            foreach (float x in new[] { -0.75f, 0.75f })
            {
                foreach (float q in new[] { -0.24f, 0.24f }) ChalkParts.Bar(r, Rope, new Vector3(x + q, 3.05f, 0f), new Vector3(x + q, 0.62f, x * 0.5f), 0.035f, SolidShape.Box);
                r.Box(Oak, new Vector3(x - 0.3f, 0.56f, x * 0.5f - 0.13f), new Vector3(x + 0.3f, 0.62f, x * 0.5f + 0.13f));
            }
        });
        l.Piece("hurdle maze", l.On(P(-4.6f, 6f)), 10f, r =>
        {
            foreach (var (x, z, w, d) in new[] { (0f, 0f, 4.6f, 0f), (0f, 4.4f, 3.4f, 0f), (0f, 0f, 0f, 4.4f), (4.6f, 0f, 0f, 4.4f), (1.2f, 1.2f, 2.3f, 0f), (1.2f, 1.2f, 0f, 2.1f), (2.4f, 3.2f, 1.1f, 0f) })
            {
                Vector3 a = new(x - 2.3f, 0f, z - 2.2f), b = a + new Vector3(w, 0f, d);
                for (int j = 0; j < 3; j++) ChalkParts.Slat(r, j % 2 == 0 ? Ash : Grey, a + Vector3.up * (0.14f + 0.24f * j), b + Vector3.up * (0.14f + 0.24f * j), 0.12f, 0.05f, Vector3.Cross(b - a, Vector3.up));
                int n = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / 0.8f));
                for (int k = 0; k <= n; k++) { var p = Vector3.Lerp(a, b, (float)k / n); ChalkParts.Bar(r, Ash, p, p + Vector3.up * 0.82f, 0.06f, SolidShape.Box); }
            }
        });
        l.Stand(Bench(), P(4.6f, -3f), 100f);
        l.Stand(Bench(), P(-7.6f, 0f), 280f);
        for (int k = 0; k < 6; k++) { var p = P(5f - 1.1f * k, -9f + 0.5f * (k % 2)); l.Piece("stepping sarsen", l.On(p), 40f * k, r => r.Add(SolidShape.Dome, Sarsen, new Vector3(0f, 0.1f, 0f), new Vector3(0.7f, 0.5f, 0.6f), Quaternion.identity)); }
        l.Piece("grazing ewes", l.On(P(7f, 9f)), 0f, r => { for (int k = 0; k < 3; k++) Sheep(r, new Vector3(1.4f * k - 1.4f, 0.02f, 0.8f * (k % 2)), 70f + 80f * k, k * 2 + 1); });
        var c = l.plan.Square(ChalkQuarter.RowsGreen);
        l.Stand(See(), c.at + new Vector2(-3f, 0f), 340f);
        l.Piece("a toy ship", l.On(c.at + new Vector2(3.4f, 0.6f)), 60f, r =>
        {
            ChalkThings.Ship(r, new Vector3(0f, 0.15f, 0f), 5.6f);
            foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 4; k++) ChalkParts.Slat(r, k % 2 == 0 ? Oak : CityLooks.FreshPlank, new Vector3(-1.9f, 0.5f + 0.24f * k, e * 0.62f), new Vector3(1.9f, 0.5f + 0.24f * k, e * 0.62f), 0.2f, 0.05f, new Vector3(0f, 0f, e));
        });
        l.Stand(Bench(), c.at + new Vector2(0f, 4.6f), 0f);
        l.Stand(Bench(), c.at + new Vector2(-6.6f, -3f), 230f);
        foreach (var (at, turn, n) in new[] { (new Vector2(232f, 353f), 80f, 3), (new Vector2(273f, 352f), 100f, 2), (new Vector2(352f, 288f), 20f, 2) })
            l.Piece("washing", l.On(at), turn, r =>
            {
                for (int k = 0; k <= n; k++) ChalkParts.Bar(r, Ash, new Vector3(2.4f * k, -0.3f, 0f), new Vector3(2.4f * k, 2.1f, 0f), 0.09f);
                for (int k = 0; k < n; k++)
                {
                    ChalkParts.Bar(r, Rope, new Vector3(2.4f * k, 2.05f, 0f), new Vector3(2.4f * k + 2.4f, 2.05f, 0f), 0.03f, SolidShape.Box);
                    ChalkParts.Cloth(r, new[] { Linen, Pale, Wool, Blue }[k % 4], new Vector3(2.4f * k + 0.2f, 2.03f, 0f), new Vector3(2.4f * k + 1.3f, 2.03f, 0f), 1.2f, k, 0.2f, 3);
                    ChalkParts.Cloth(r, new[] { Gold, Linen, Blue, Wool }[k % 4], new Vector3(2.4f * k + 1.45f, 2.03f, 0f), new Vector3(2.4f * k + 2.1f, 2.03f, 0f), 0.8f, k + 7, 0.2f, 2);
                }
            });
    }

    static readonly (float x, float z, int count)[] Flocks = { (372f, 330f, 9), (398f, 312f, 6), (330f, 372f, 5), (288f, 414f, 8), (442f, 296f, 7), (232f, 288f, 6), (402f, 400f, 6), (300f, 474f, 7) };

    public static void Pasture(ChalkLaid l)
    {
        int n = 0;
        foreach (var (x, z, count) in Flocks)
            for (int k = 0; k < count; k++, n++)
            {
                float a = 6.283f * U(n, 9101), r = 7f * Mathf.Sqrt(U(n, 9102));
                var p = new Vector2(x + Mathf.Cos(a) * r, z + Mathf.Sin(a) * r);
                if (!l.plan.Free(p, 1f)) continue;
                int salt = n;
                l.Piece("a grazing ewe", l.On(p, 0.02f), 360f * U(n, 9103), q => Sheep(q, Vector3.zero, 0f, salt * 2 + (salt % 4 == 0 ? 0 : 1)));
            }
        foreach (var (x, z) in new[] { (384f, 296f), (300f, 426f), (218f, 276f), (424f, 420f) })
            l.Piece("hay rick", l.On(new Vector2(x, z), -0.1f), 20f * x, r =>
            {
                var g = new Grown(r);
                g.Sheet(10, 5, (i, j) => { float a = 0.6283f * i, t = j / 5f, wide = new[] { 1.7f, 1.95f, 2.05f, 1.7f, 0.9f, 0.05f }[j]; return new Vector3(Mathf.Cos(a) * wide, 4.4f * t, Mathf.Sin(a) * wide); }, (i, j) => (i * 3 + j) % 4 == 0 ? ChalkParts.OldStraw : CityLooks.HomeStraw, true);
                ChalkParts.Bar(r, Ash, new Vector3(1.4f, 0f, 1.4f), new Vector3(0.7f, 3.6f, 0.7f), 0.09f);
            });
    }

    public static void HallYard(ChalkLaid l)
    {
        var s = l.plan.Square(ChalkQuarter.HallYard);
        Vector2 P(float x, float z) => s.at + new Vector2(x, z);
        l.Piece("cart", l.On(P(4f, -6.4f)), 60f, Cart);
        l.Piece("hurdle fold", l.On(P(-8.8f, -1.6f)), 0f, r =>
        {
            ChalkThings.Hurdles(r, 3f, 3f, 1.05f);
            r.Box(Straw, new Vector3(0.1f, 0f, 0.1f), new Vector3(2.9f, 0.05f, 2.9f));
            for (int k = 0; k < 4; k++) Sheep(r, new Vector3(0.8f + 1.3f * (k % 2), 0f, 0.8f + 1.3f * (k / 2)), 80f * k, k);
        });
        l.Stand(ChalkThings.Bales(61, 3, 2, 2), P(9.4f, -7.4f), 300f);
        l.Stand(Bench(), P(-6.4f, 6.6f), 320f);
        l.Stand(Trough(2.2f), P(-3f, 9.4f), 0f);
        for (int k = 0; k < 2; k++)
        {
            int e = k == 0 ? -1 : 1;
            var at = l.plan.Named(ChalkQuarter.TheHall);
            var p = at.at + at.front * (at.deep * 0.5f + 2.6f) + at.Across * e * 5.4f;
            l.Piece("a banner of the hall", l.On(p), 0f, r =>
            {
                r.Box(Sarsen, new Vector3(-0.4f, -0.4f, -0.4f), new Vector3(0.4f, 0.4f, 0.4f));
                ChalkParts.Bar(r, Ash, Vector3.zero, new Vector3(0f, 9.4f, 0f), 0.2f);
                var g = new Grown(r);
                ChalkParts.TwoSided(g, 3, 6, (i, j) => new Vector3(0.16f + 1.1f * i / 3f + 0.1f * Mathf.Sin(j * 0.9f), 9.2f - 0.9f * j, 0.16f * Mathf.Sin(i * 1.3f + j)), k == 0 ? Red : Blue);
                ChalkParts.Bar(r, Ash, new Vector3(0f, 9.25f, 0f), new Vector3(1.4f, 9.25f, 0f), 0.08f);
            });
        }
    }
}
