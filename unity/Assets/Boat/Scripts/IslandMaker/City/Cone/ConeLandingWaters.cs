using UnityEngine;
using static ConePen;

// The waterside and the waters of the cone's landing quarter (ConeLandingWorks): the quay and its mole, the boats, the landing, the fountains, the Cold Spring and the hot pools stepping down the rock.
public static class ConeLandingWaters
{
    internal static void Quay(SettlementPlan plan)
    {
        for (int k = 0; k < 12; k++)
        {
            float a = -27f + 4.5f * k, b = a + 4.5f, mid = (a + b) * 0.5f;
            int seed = k;
            ConeSpot.Put(plan, "quay", 300f, mid, ConeLandingGround.Landing, q =>
            {
                q.p.Wall(new ConeWallForm { from = q.On(300f, a, -4.2f), along = (q.On(300f, b) - q.On(300f, a)).normalized, length = Vector3.Distance(q.On(300f, a), q.On(300f, b)), high = 4.2f, thick = 0.9f, batter = 0.35f, course = 0.7f, stone = 1.7f, tones = ConePen.Lavas, seed = 900 + seed, lined = false });
                if (Mathf.Abs(mid) > 3.6f) q.p.Block(Clinker, q.On(300f, a, 0f) + V(0.05f, 0f, 0.05f), q.On(299f, b, 0.2f), 0.02f, 0.05f, Sheen);
                if (seed % 2 == 0 && Mathf.Abs(mid) > 5f)
                {
                    q.p.Turned(q.On(298.2f, mid), new[] { new Vector2(0.26f, 0f), new Vector2(0.2f, 0.45f), new Vector2(0.32f, 0.62f), new Vector2(0.28f, 0.78f), new Vector2(0f, 0.82f) }, 10, Clinker);
                    q.p.Solid(SolidShape.Round, CityLooks.Rope, q.On(298.2f, mid, 0.2f), V(0.56f, 0.12f, 0.56f));
                }
                if (seed % 3 == 1) q.p.Lamp(q.On(298.6f, a + 1f), 1.35f, seed);
            });
        }
        for (int k = 0; k < 9; k++)
        {
            float r1 = 300f + 42f * k / 9f, r2 = 300f + 42f * (k + 1f) / 9f, half = ConeLanding.MoleHalf;
            int seed = k;
            ConeSpot.Put(plan, "mole", (r1 + r2) * 0.5f, 0f, ConeLanding.MoleHigh, q =>
            {
                float l = r2 - r1;
                foreach (float e in new[] { -1f, 1f })
                    q.p.Wall(new ConeWallForm { from = V(e * half, -4.6f, e > 0f ? -l * 0.5f : l * 0.5f), along = V(0f, 0f, e), face = V(e, 0f, 0f), length = l, high = 4.6f, thick = 0.9f, batter = 0.5f, course = 0.75f, stone = 1.8f, seed = 930 + seed * 2 + (int)e, lined = false });
                for (int i = 0; i < 5; i++)
                    for (int j = 0; j < 4; j++) q.p.Poly(ConePen.Pick(ConePen.Lavas, seed, i * 5 + j, 9001), Vector3.up, V(-half + 2f * half * i / 5f, 0f, -l * 0.5f + l * j / 4f), V(-half + 2f * half * (i + 1) / 5f, 0f, -l * 0.5f + l * j / 4f), V(-half + 2f * half * (i + 1) / 5f, 0f, -l * 0.5f + l * (j + 1) / 4f), V(-half + 2f * half * i / 5f, 0f, -l * 0.5f + l * (j + 1) / 4f));
                q.p.Lamp(V(seed % 2 == 0 ? -half + 0.35f : half - 0.35f, 0f, 0f), 1.2f, seed, seed == 8 ? ConePen.Ruby : ConePen.Amber);
                q.p.Solid(SolidShape.Round, Clinker, V(seed % 2 == 0 ? half - 0.4f : -half + 0.4f, 0.3f, 0.6f), V(0.4f, 0.6f, 0.4f));
                if (seed == 8) q.p.Wall(new ConeWallForm { from = V(-half, -4.6f, -l * 0.5f), length = half * 2f, high = 4.6f, thick = 0.9f, batter = 0.5f, course = 0.75f, stone = 1.8f, seed = 951, lined = false });
            });
        }
        ConeSpot.Put(plan, "quay steps", 300f, 0f, ConeLanding.MoleHigh, q => q.p.Steps(V(0f, 0f, -0.2f), Vector3.forward, ConeLandingGround.Landing - ConeLanding.MoleHigh, 4, 1.4f, 6.4f, k => ConePen.Pick(ConePen.Clinkers, k, 3), 0.8f, true));
        Boat(plan, 318f, -6.6f, 8f, 9.5f, 1, true);
        Boat(plan, 329f, 24f, 200f, 11.5f, 2, true);
        Boat(plan, 312f, 7.2f, 176f, 6.5f, 3, false);
        Boat(plan, 306.5f, -15f, 96f, 6.8f, 4, false);
        Boat(plan, 306f, 18f, 84f, 7.6f, 5, true);
        Boat(plan, 336f, -26f, 40f, 6.4f, 6, true);
        Boat(plan, 299f, -36f, 12f, 6f, 7, false, true);
        Boat(plan, 300.5f, -41.5f, -9f, 5.4f, 8, false, true);
    }

    static void Boat(SettlementPlan plan, float r, float s, float turn, float long_, int seed, bool sail, bool ashore = false)
    {
        var at = ConeLandingGround.At(r, s);
        ConeSpot.Put(plan, "boat", r, s, ashore ? ConeLandingGround.HeightAt(at.x, at.y) + 0.05f : -0.18f, q => q.p.Moved(Vector3.zero, turn, () => Hull(q.p, long_, seed, sail, ashore)));
    }

    public static void Hull(ConePen p, float l, int seed, bool sail, bool ashore)
    {
        float w = l * 0.13f, high = 0.55f + l * 0.05f;
        Vector3 S(float t, float u)
        {
            float z = Mathf.Lerp(-l * 0.5f, l * 0.5f, t), open = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.03f + 0.94f * t))), 0.62f), a = Mathf.PI * u, sheer = high * (0.72f + 1.15f * Mathf.Pow(Mathf.Abs(t - 0.5f) * 2f, 2.6f));
            return V(-Mathf.Cos(a) * w * open, sheer - Mathf.Pow(Mathf.Max(0f, Mathf.Sin(a)), 0.7f) * (sheer + 0.32f * open), z * (1f + 0.05f * (sheer / high - 0.7f)));
        }
        var g = new Grown(p.r) { at = p.at, turn = p.turn };
        g.Leaf(8, 14, (i, j) => S(j / 14f, i / 8f), seed % 3 == 0 ? CityLooks.DarkWood : seed % 3 == 1 ? Clinker : Ohia, Ohia);
        foreach (int e in new[] { 0, 1 })
            for (int j = 0; j < 14; j++)
            {
                p.Bar(seed % 2 == 0 ? Rust : Pumice, S(j / 14f, e), S((j + 1) / 14f, e), 0.1f);
                if (j is > 3 and < 11 && j % 2 == 0) p.Ball(S(j / 14f, e) + V(e == 0 ? -0.12f : 0.12f, -0.12f, 0f), 0.24f, ConePen.Glasses[(j + seed) % 5], 6);
            }
        for (int k = 0; k < 3; k++) p.Bar(Ohia, V(-w * 0.9f, high * 0.62f, l * (-0.22f + 0.2f * k)), V(w * 0.9f, high * 0.62f, l * (-0.22f + 0.2f * k)), 0.14f);
        if (!ashore)
        {
            p.Bar(Ohia, V(0f, high * 0.7f, -l * 0.18f), V(w * 3.1f, high * 0.7f, -l * 0.18f), 0.1f, SolidShape.Round);
            p.Bar(Ohia, V(0f, high * 0.7f, l * 0.16f), V(w * 3.1f, high * 0.7f, l * 0.16f), 0.1f, SolidShape.Round);
            p.Block(Pumice, V(w * 3.1f - 0.2f, -0.15f, -l * 0.3f), V(w * 3.1f + 0.2f, 0.3f, l * 0.28f), 0.08f, 0.3f);
        }
        if (!sail) return;
        float mast = l * 0.85f;
        p.Bar(Ohia, V(0f, 0f, -l * 0.08f), V(0f, mast, -l * 0.04f), 0.16f, SolidShape.Round);
        string cloth = seed % 2 == 0 ? CityLooks.FlameDeep : CityLooks.Linen, mark = seed % 2 == 0 ? CityLooks.Linen : CityLooks.FlameDeep;
        if (seed % 5 == 1) { p.Bar(Ohia, V(-l * 0.22f, mast * 0.93f, -l * 0.05f), V(l * 0.22f, mast * 0.93f, -l * 0.05f), 0.1f); p.Solid(SolidShape.Round, cloth, V(0f, mast * 0.9f, -l * 0.07f), V(0.3f, l * 0.42f, 0.3f), 0f, 0f, 90f); return; }
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 5; j++)
            {
                Vector3 Q(int a, int b) { float u = a / 5f - 0.5f, v = b / 5f; return V(u * l * 0.46f * (1f - 0.25f * v), Mathf.Lerp(high + 0.9f, mast * 0.95f, v), -l * 0.05f - 0.55f * Mathf.Cos(u * 3f) * Mathf.Sin(Mathf.PI * (0.15f + 0.8f * v))); }
                p.Both(i == 2 && j > 0 || i is 1 or 3 && j == 1 ? mark : cloth, Q(i, j), Q(i + 1, j), Q(i + 1, j + 1), Q(i, j + 1));
            }
        p.Bar(CityLooks.Rope, V(0f, mast, -l * 0.04f), V(0f, high, l * 0.45f), 0.03f);
        p.Bar(CityLooks.Rope, V(0f, mast, -l * 0.04f), V(0f, high, -l * 0.45f), 0.03f);
    }

    internal static void Landing(SettlementPlan plan)
    {
        ConeSpot.Put(plan, "sheer legs", 296.5f, 15.5f, ConeLandingGround.Level(0), q =>
        {
            foreach (float e in new[] { -1.5f, 1.5f }) q.p.Bar(Ohia, V(e, 0f, 0f), V(0f, 7.6f, -3.4f), 0.24f, SolidShape.Round);
            q.p.Bar(CityLooks.Rope, V(0f, 7.5f, -3.4f), V(0f, 0.3f, 4.6f), 0.05f);
            q.p.Bar(CityLooks.Rope, V(0f, 7.5f, -3.4f), V(0f, 2.9f, -3.4f), 0.04f);
            ConeWorkrooms.Crate(q.p, V(0f, 2.3f, -3.4f), 5);
            q.p.Block(Lava, V(-0.5f, 0f, 4.2f), V(0.5f, 0.7f, 5f), 0.1f, 0.1f);
        });
        for (int k = 0; k < 9; k++)
        {
            int seed = k;
            ConeSpot.Put(plan, "cargo", 291f + 1.15f * (k % 3), 17.5f + 1.25f * (k / 3) + (k % 3) * 0.1f, ConeLandingGround.Level(0), q => { ConeWorkrooms.Crate(q.p, Vector3.zero, seed); if (seed % 3 == 0) ConeWorkrooms.Crate(q.p, V(0f, 0.6f, 0f), seed + 5); });
        }
        ConeSpot.Put(plan, "pumice heap", 284f, 24f, ConeLandingGround.Level(0), q =>
        {
            for (int k = 0; k < 40; k++) { float a = 137.5f * k, out_ = 2f * Mathf.Sqrt(k / 40f); q.p.Block(ConePen.Pick(ConePen.Pumices, k, 1), ConePen.Way(a) * out_ + V(-0.32f, 0.9f * (1f - out_ / 2.1f), -0.28f), ConePen.Way(a) * out_ + V(0.32f, 0.32f + 0.95f * (1f - out_ / 2.1f), 0.28f), 0.09f, 0.08f); }
        });
        foreach (var (r, s, seed) in new[] { (292f, -31f, 1), (292.5f, -40.5f, 2), (289f, -48f, 3) })
            ConeSpot.Put(plan, "net rack", r, s, ConeLandingGround.HeightAt(ConeLandingGround.At(r, s).x, ConeLandingGround.At(r, s).y), q =>
            {
                foreach (float e in new[] { -2.4f, 0f, 2.4f }) q.p.Bar(Ohia, V(e, -0.2f, 0f), V(e, 2.1f, 0f), 0.12f, SolidShape.Round);
                q.p.Bar(Ohia, V(-2.6f, 2.05f, 0f), V(2.6f, 2.05f, 0f), 0.09f, SolidShape.Round);
                if (seed == 2) for (int k = 0; k < 14; k++) q.p.Both(k % 3 == 0 ? CityLooks.Madder : CityLooks.Stockfish, V(-2.3f + 0.34f * k, 2f, 0f), V(-2.05f + 0.34f * k, 2f, 0f), V(-2.1f + 0.34f * k, 1.2f, 0.04f), V(-2.25f + 0.34f * k, 1.1f, 0.04f));
                else HomeParts.Net(q.p.r, V(-2.4f, 2.02f, 0.03f), V(2.4f, 2.02f, 0.03f), 1.4f, 0.15f, seed, 0.3f);
                for (int k = 0; k < 6; k++) q.p.Ball(V(-2.1f + 0.8f * k, 0.55f + 0.1f * (k % 2), 0.1f), 0.22f, ConePen.Glasses[k % 5], 7);
            });
        ConeSpot.Put(plan, "slip", 290f, -58f, 1.6f, q =>
        {
            for (int k = 0; k < 7; k++) q.p.Bar(ConePen.TreeFern, V(-1.8f, q.Ground(V(0f, 0f, 6f - 2.4f * k)) + 0.08f, 6f - 2.4f * k), V(1.8f, q.Ground(V(0f, 0f, 6f - 2.4f * k)) + 0.08f, 6f - 2.4f * k), 0.22f, SolidShape.Round);
            float up = q.Ground(Vector3.zero) + 0.75f;
            q.p.Bar(Ohia, V(0f, up, -4.6f), V(0f, up + 0.25f, 5f), 0.3f);
            for (int k = 0; k < 11; k++)
            {
                float z = -4.2f + 0.85f * k, wide = 1.45f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * (k + 1.2f) / 13.4f)), 0.6f);
                foreach (float e in new[] { -1f, 1f })
                {
                    q.p.Bar(Ohia, V(0f, up + 0.05f, z), V(e * wide * 0.8f, up + 0.42f, z), 0.12f);
                    q.p.Bar(Ohia, V(e * wide * 0.8f, up + 0.4f, z), V(e * wide, up + 1.5f, z), 0.11f);
                }
            }
            foreach (float e in new[] { -1f, 1f })
                for (int row = 0; row < 2; row++)
                    for (int k = 0; k < 10; k++)
                    {
                        float W(int j) => e * (1.45f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * (j + 1.2f) / 13.4f)), 0.6f) * 0.82f + 0.07f);
                        q.p.Both(CityLooks.FreshPlank, V(W(k), up + 0.4f + 0.3f * row, -4.2f + 0.85f * k), V(W(k + 1), up + 0.4f + 0.3f * row, -3.35f + 0.85f * k), V(W(k + 1) + e * 0.06f, up + 0.68f + 0.3f * row, -3.35f + 0.85f * k), V(W(k) + e * 0.06f, up + 0.68f + 0.3f * row, -4.2f + 0.85f * k));
                    }
            foreach (float e in new[] { -1f, 1f }) foreach (float z in new[] { -2.5f, 2f }) q.p.Bar(ConePen.TreeFern, V(e * 2.6f, up - 0.9f, z), V(e * 1.3f, up + 1f, z), 0.16f, SolidShape.Round);
            for (int k = 0; k < 6; k++) q.p.Block(CityLooks.FreshPlank, V(3.2f, up - 0.75f + 0.13f * k, -2.5f + 0.1f * k), V(4.1f, up - 0.65f + 0.13f * k, 2.5f));
        });
        foreach (var (r, s, turn, k) in new[] { (283f, 9.3f, 60f, 1), (281.8f, 7.6f, 100f, 2), (287f, 31f, -90f, 3) }) ConeSpot.Put(plan, "goat", r, s, ConeLandingGround.Level(0), q => ConeLandingMarket.Goat(q.p, Vector3.zero, turn, k, k != 2));
    }

    internal static void Water(SettlementPlan plan, string name, int k, float r, float s) => ConeSpot.Put(plan, name, r, s, ConeLandingGround.Level(k), q =>
    {
        if (k == 6 && s < -20f)
        {
            var p = q.p;
            for (int i = 0; i < 26; i++)
            {
                float a = Mathf.PI * i / 25f, x = -Mathf.Cos(a) * 3.1f, y = Mathf.Sin(a) * 3.6f;
                p.Solid(SolidShape.Dome, ConePen.Pick(ConePen.Clinkers, i, 3), V(x, y, 1.2f + 0.5f * U(i, 5, 9101)), V(1.7f, 1.5f, 2.4f), 50f * i, 20f * U(i, 6, 9101));
            }
            p.Lathe(V(0f, 0f, 1.9f), new[] { new Vector2(2.7f, 0f), new Vector2(2.5f, 2.2f), new Vector2(1.2f, 3.3f), new Vector2(0.05f, 3.5f) }, 14, (_, _) => CityLooks.Soot, 90f, -90f, true);
            p.Lathe(Vector3.zero, new[] { new Vector2(2.3f, 0f), new Vector2(2.3f, 0.6f), new Vector2(1.9f, 0.6f), new Vector2(1.9f, 0.42f) }, 18, (i, j) => ConePen.Pick(ConePen.Lavas, i, j));
            p.Lathe(Vector3.zero, new[] { new Vector2(1.95f, 0.45f), new Vector2(0.01f, 0.455f) }, 18, (_, _) => CityLooks.SpringWater);
            for (int i = 0; i < 6; i++) p.Poly(i % 2 == 0 ? ConePen.Clear : CityLooks.SpringWater, Vector3.back, V(-0.5f + 0.16f * i, 0.45f, 0.7f), V(-0.34f + 0.16f * i, 0.45f, 0.7f), V(-0.34f + 0.16f * i, 2.3f, 1.3f), V(-0.5f + 0.16f * i, 2.3f, 1.3f));
            for (int i = 0; i < 7; i++) p.FernPlant(V(-3.3f + 1.1f * i, i is 0 or 6 ? 0f : 2.9f + 0.8f * Mathf.Sin(i), i is 0 or 6 ? -0.2f : 0.6f), 0.95f, i);
            p.Lantern(V(2.5f, 0.55f, -0.6f), 0.34f, ConePen.Blue);
            return;
        }
        bool big = k is 0 or 2;
        float reach = big ? 1.75f : 1.05f;
        q.p.Lathe(Vector3.zero, new[] { new Vector2(reach + 0.35f, 0f), new Vector2(reach + 0.35f, 0.16f), new Vector2(reach, 0.16f), new Vector2(reach * 1.05f, 0.66f), new Vector2(reach * 0.86f, 0.66f), new Vector2(reach * 0.82f, 0.5f) }, 14, (i, j) => ConePen.Pick(j < 2 ? ConePen.Lavas : ConePen.Clinkers, i, j + k));
        q.p.Lathe(Vector3.zero, new[] { new Vector2(reach * 0.88f, 0.52f), new Vector2(0.01f, 0.525f) }, 14, (_, _) => CityLooks.SpringWater);
        q.p.Turned(Vector3.zero, new[] { new Vector2(0.26f, 0.4f), new Vector2(0.18f, 1f), new Vector2(0.3f, 1.35f), new Vector2(0.1f, 1.6f), new Vector2(0f, big ? 2.2f : 1.7f) }, 10, Pumice);
        for (int i = 0; i < 4; i++) q.p.Bar(ConePen.Clear, V(0f, 1.25f, 0f) + ConePen.Way(90f * i + 45f) * 0.25f, V(0f, 0.55f, 0f) + ConePen.Way(90f * i + 45f) * 0.62f, 0.06f);
        q.p.Lantern(V(0f, big ? 2.15f : 1.65f, 0f), 0.36f, ConePen.Blue);
        for (int i = 0; i < 2; i++) q.p.Jar(ConePen.Way(70f + 150f * i) * (reach + 0.62f), 0.36f, 0.5f, i == 0 ? Rust : Ash, 8);
    });

    internal static void Springs(SettlementPlan plan)
    {
        var steps = new[] { (0.1f, 0f, 5f, 1.1f), (-1.1f, -1.9f, 5.2f, 1.9f), (-2.3f, 1.3f, 6.2f, 2.7f), (-3.6f, -0.9f, 7.4f, 3.6f), (-4.75f, 0.6f, 9.2f, 4.6f) };
        ConeSpot.Put(plan, "hot pools", 213.9f, -43.5f, ConeLandingGround.Level(3), q =>
        {
            const int n = 26;
            for (int k = 0; k < steps.Length; k++)
            {
                var (y, x, wide, deep) = steps[k];
                float drop = k == steps.Length - 1 ? 5.55f + y : y - steps[k + 1].Item1 + 0.25f;
                Vector3 P(int i, float grow, float up)
                {
                    float a = Mathf.PI * i / n, lobes = 1f + 0.055f * Mathf.Sin(5f * a + 2f * k);
                    return V(x - Mathf.Cos(a) * (wide * 0.5f + grow) * lobes, y + up, 0.2f - Mathf.Sin(a) * (deep + grow) * lobes);
                }
                for (int i = 0; i < n; i++)
                {
                    var out_ = P(i, 1f, 0f) - P(i, 0f, 0f);
                    q.p.Poly(CityLooks.SpringWater, Vector3.up, V(x, y, 0.6f), P(i, -0.1f, 0f), P(i + 1, -0.1f, 0f));
                    q.p.Poly(Pumice, Vector3.up, P(i, 0.03f, 0.09f), P(i + 1, 0.03f, 0.09f), P(i + 1, -0.13f, 0.06f), P(i, -0.13f, 0.06f));
                    for (int j = 0; j < 3; j++)
                    {
                        float t0 = j / 3f, t1 = (j + 1) / 3f;
                        string look = U(k, i, 9197) < 0.3f ? ConePen.Warm : j == 2 && U(k, i, 9199) < 0.35f ? CityLooks.BreadCrust : CityLooks.Travertine;
                        q.p.Poly(look, out_ + Vector3.up * 0.2f, P(i, 0.03f + 0.3f * t0 * t0, 0.09f - drop * t0), P(i + 1, 0.03f + 0.3f * t0 * t0, 0.09f - drop * t0), P(i + 1, 0.03f + 0.3f * t1 * t1, 0.09f - drop * t1), P(i, 0.03f + 0.3f * t1 * t1, 0.09f - drop * t1));
                    }
                    if (i is 8 or 9 or 17) q.p.Poly(CityLooks.SpringWater, out_, P(i, 0.06f, 0.1f), P(i + 1, 0.06f, 0.1f), P(i + 1, 0.42f, 0.12f - drop), P(i, 0.42f, 0.12f - drop));
                }
            }
        });
        ConeSpot.Put(plan, "washing place", 219.8f, -46.5f, ConeLandingGround.Level(2), q =>
        {
            foreach (float e in new[] { -2.2f, 2.2f }) q.p.Bar(Ohia, V(e, 0f, 0f), V(e, 2.1f, 0f), 0.12f, SolidShape.Round);
            q.p.Washing(V(-2.2f, 2.05f, 0f), V(2.2f, 2.05f, 0f), 0.12f, 6, 9);
            q.p.Block(Sheen, V(-1.6f, 0f, 1f), V(1.6f, 0.4f, 1.7f), 0.05f, 0.05f, Ash);
        });
    }
}
