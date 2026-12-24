using UnityEngine;
using static ConePen;

// The market and the works' yards of the cone's landing quarter (ConeLandingWorks): the stalls and their tree, the goats, what stands in the yards.
public static class ConeLandingMarket
{
    public static void Stall(ConePen p, int seed, float wide = 2.6f)
    {
        string[] cloths = { CityLooks.FlameDeep, CityLooks.Saffron, Fern, CityLooks.Indigo, CityLooks.Linen, CityLooks.Madder };
        string a = ConePen.Pick(cloths, seed, 1), b = seed % 2 == 0 ? CityLooks.Linen : Fern;
        float half = wide * 0.5f;
        foreach (float x in new[] { -half, half }) foreach (float z in new[] { -0.95f, 0.85f }) p.Bar(Ohia, V(x, 0f, z), V(x, z < 0f ? 2.1f : 2.6f, z), 0.1f, SolidShape.Round);
        p.Cloth(a, V(-half - 0.25f, 2.08f, -1.25f), V(half + 0.25f, 2.08f, -1.25f), V(half + 0.25f, 2.65f, 1f), V(-half - 0.25f, 2.65f, 1f), 0.16f, 6, 4, b);
        for (int k = 0; k < 3; k++) p.Block(Lava, V(-half + 0.1f, 0f, -0.75f + 0.36f * k), V(half - 0.1f, 0.32f + 0.26f * k, -0.39f + 0.36f * k), 0.02f, 0.01f, k == 2 ? Ohia : Sheen);
        for (int row = 0; row < 3; row++)
            for (int k = 0; k < 9; k++)
            {
                var at = V(-half + 0.35f + (wide - 0.7f) * k / 8f, 0.32f + 0.26f * row, -0.57f + 0.36f * row);
                switch (seed % 6)
                {
                    case 0: p.Bottle(at, 0.14f + 0.06f * U(seed, k + row * 9, 9071), 0.22f + 0.24f * U(seed, k + row * 9, 9073), ConePen.Glasses[(k + row) % 5]); break;
                    case 1: p.Jar(at, 0.2f, 0.2f + 0.1f * U(seed, k + row * 9, 9075), ConePen.Pick(new[] { Rust, Ash, Clinker, Pumice }, seed, k + row * 9), 7); break;
                    case 2: if (k % 2 == 0) p.Solid(SolidShape.Dome, k % 4 == 0 ? CityLooks.Saffron : CityLooks.LeafLight, at + V(0f, 0.09f, 0f), V(0.4f, 0.2f, 0.3f)); break;
                    case 3: if (k % 3 == 0) ConeWorkrooms.Tuna(p, at + V(0.1f, 0.1f, 0f), 0.6f, 80f, 0f); break;
                    case 4: p.Solid(SolidShape.Prism, ConePen.Obsidian, at + V(0f, 0.03f, 0f), V(0.08f, 0.32f, 0.03f), 15f * k, 82f); break;
                    default: p.Ball(at + V(0f, 0.11f, 0f), 0.2f + 0.06f * U(seed, k + row * 9, 9077), ConePen.Glasses[(k * 2 + row) % 5], 8); break;
                }
            }
        p.Lantern(V(half - 0.3f, 1.62f, -1.05f), 0.28f, seed % 3 == 0 ? ConePen.Ruby : ConePen.Amber);
        ConeWorkrooms.Crate(p, V(half + 0.6f, 0f, 0.5f), seed);
    }

    internal static void Market(SettlementPlan plan)
    {
        foreach (var (r, s, turn, kind) in ConeLandingWorks.Stalls) ConeSpot.Put(plan, "stall", r, s, ConeLandingGround.Level(2), q => q.p.Moved(Vector3.zero, turn, () => Stall(q.p, kind)));
        ConeSpot.Put(plan, "market tree", 234.5f, 21f, ConeLandingGround.Level(2), q =>
        {
            for (int k = 0; k < 14; k++)
            {
                float a0 = 360f * k / 14f, a1 = 360f * (k + 1f) / 14f;
                Vector3 P(float a, float reach, float y) => ConePen.Way(a) * reach + Vector3.up * y;
                string look = ConePen.Pick(ConePen.Lavas, k, 5, 9081);
                q.p.Poly(look, ConePen.Way((a0 + a1) * 0.5f), P(a0, 2.7f, 0f), P(a1, 2.7f, 0f), P(a1, 2.6f, 0.46f), P(a0, 2.6f, 0.46f));
                q.p.Poly(k % 3 == 0 ? Rust : Ash, Vector3.up, P(a0, 2.6f, 0.46f), P(a1, 2.6f, 0.46f), P(a1, 1.7f, 0.46f), P(a0, 1.7f, 0.46f));
                q.p.Poly(CityLooks.Soot, Vector3.up, P(a0, 1.7f, 0.45f), P(a1, 1.7f, 0.45f), P(0f, 0f, 0.5f));
            }
            q.p.OhiaTree(V(0f, 0.3f, 0f), 10.5f, 77, 0.62f);
            for (int k = 0; k < 7; k++) q.p.Float(ConePen.Way(51f * k) * 2.6f + V(0f, 6.2f + 0.4f * (k % 3), 0f), 1f + 0.5f * U(77, k, 9083), 0.42f, ConePen.Glasses[k % 5], true);
        });
        foreach (var (r, s) in new[] { (235f, -39f), (236.5f, -44f) })
            ConeSpot.Put(plan, "knapping floor", r, s, ConeLandingGround.Level(2), q =>
            {
                q.p.Lathe(Vector3.zero, new[] { new Vector2(1.7f, 0.03f), new Vector2(0.02f, 0.035f) }, 12, (i, _) => i % 3 == 0 ? ConePen.Obsidian : CityLooks.Soot);
                for (int k = 0; k < 34; k++) q.p.Solid(SolidShape.Pyramid, ConePen.Obsidian, ConePen.Way(137f * k) * (1.6f * Mathf.Sqrt(k / 34f)) + V(0f, 0.05f, 0f), V(0.1f, 0.08f, 0.16f), 40f * k, 60f);
                foreach (float a in new[] { 40f, 170f, 290f }) q.p.Block(Sheen, ConePen.Way(a) * 1.5f + V(-0.25f, 0f, -0.25f), ConePen.Way(a) * 1.5f + V(0.25f, 0.4f, 0.25f), 0.04f, 0.04f, Ash);
                q.p.Block(ConePen.Obsidian, V(-0.35f, 0f, -0.3f), V(0.3f, 0.7f, 0.3f), 0.14f, 0.1f);
            });
        foreach (var (r, s, turn) in new[] { (243.5f, -5.2f, 90f), (243.5f, 5.2f, -90f), (226.5f, 4.6f, -90f), (244.8f, -33f, 180f), (244.8f, 20.5f, 180f) })
            ConeSpot.Put(plan, "bench", r, s, ConeLandingGround.Level(2), q => q.p.Moved(Vector3.zero, turn, () =>
            {
                q.p.Block(Sheen, V(-1.1f, 0f, -0.3f), V(1.1f, 0.43f, 0.25f), 0.03f, 0.03f, Ash);
                q.p.r.Rest(q.p.at + q.p.turn * V(0f, 0.43f, -0.05f), KitRest.Bearing(q.p.turn, 180f), RestPose.Seat, 3);
                q.p.Block(Lava, V(-1.1f, 0f, 0.25f), V(1.1f, 0.9f, 0.45f), 0.05f, 0.04f);
            }));
        foreach (float r in new[] { 241.5f, 234f, 227f }) foreach (float e in new[] { -1f, 1f }) ConeSpot.Put(plan, "stair lamp", r, e * 3.9f, ConeLandingGround.Level(2), q => { q.p.Block(Lava, V(-0.32f, 0f, -0.32f), V(0.32f, 1.3f, 0.32f), 0.12f, 0.12f, Rust); q.p.Lantern(V(0f, 1.3f, 0f), 0.46f, ConePen.Amber); });
        for (int k = 0; k < 8; k++)
        {
            float s = k < 4 ? -30f + 6.6f * k : 7.5f + 9f * (k - 4);
            int seed = k;
            ConeSpot.Put(plan, "market lines", 233.5f, s, ConeLandingGround.Level(2), q =>
            {
                foreach (float z in new[] { -7.6f, 7.6f }) { q.p.Bar(Ohia, V(0f, 0f, z), V(0f, 4.5f, z), 0.16f, SolidShape.Round); q.p.Block(Lava, V(-0.25f, 0f, z - 0.25f), V(0.25f, 0.4f, z + 0.25f), 0.05f, 0.05f); }
                q.p.Floats(V(0f, 4.4f, -7.6f), V(0f, 4.4f, 7.6f), 0.75f, 13, 200 + seed, 0.32f, 0.5f);
                if (seed is not 3 and not 7) q.p.Floats(V(0f, 4.4f, -7.6f), V(seed < 4 ? 6.6f : 9f, 4.4f, 7.6f), 0.95f, 13, 230 + seed, 0.28f, 0.35f);
            });
        }
    }

    public static void Goat(ConePen p, Vector3 foot, float turn, int seed, bool laden) => p.Moved(foot, turn, () =>
    {
        string coat = ConePen.Pick(new[] { CityLooks.Linen, Rust, CityLooks.DarkWood, Ash }, seed, 1);
        new Grown(p.r) { at = p.at, turn = p.turn }.Tube(new[] { V(0f, 0.62f, -0.48f), V(0f, 0.66f, -0.2f), V(0f, 0.63f, 0.2f), V(0f, 0.6f, 0.48f) }, t => 0.12f + 0.1f * Mathf.Sin(Mathf.PI * t), 8, (_, _) => coat);
        p.Bar(coat, V(0f, 0.68f, -0.42f), V(0f, 0.98f, -0.6f), 0.15f);
        p.Solid(SolidShape.Box, coat, V(0f, 1.02f, -0.7f), V(0.14f, 0.16f, 0.3f), 0f, 20f);
        foreach (float e in new[] { -1f, 1f })
        {
            p.Bar(Lava, V(0.05f * e, 1.1f, -0.6f), V(0.13f * e, 1.36f, -0.38f), 0.045f);
            foreach (float z in new[] { -0.36f, 0.38f }) p.Bar(coat, V(0.11f * e, 0.55f, z), V(0.11f * e, 0f, z + 0.03f), 0.075f);
            if (laden) p.Block(CityLooks.WornPlank, V(e > 0f ? 0.2f : -0.52f, 0.45f, -0.25f), V(e > 0f ? 0.52f : -0.2f, 0.82f, 0.28f));
        }
        if (laden) p.Solid(SolidShape.Box, CityLooks.FlameDeep, V(0f, 0.86f, 0f), V(0.5f, 0.05f, 0.5f));
        p.Solid(SolidShape.Cone, coat, V(0f, 0.72f, 0.56f), V(0.07f, 0.16f, 0.07f), 0f, 40f);
    });

    internal static void Yards(SettlementPlan plan)
    {
        for (int k = 0; k < 5; k++)
        {
            int seed = k;
            string glass = ConePen.Glasses[k];
            ConeSpot.Put(plan, "cullet heap", 265f, 6.4f + 2.6f * k, ConeLandingGround.Level(1), q =>
            {
                for (int i = 0; i < 26; i++) { float a = 137.5f * i, out_ = 0.95f * Mathf.Sqrt(i / 26f); q.p.Solid(SolidShape.Pyramid, glass, ConePen.Way(a) * out_ + V(0f, 0.1f + 0.55f * (1f - out_), 0f), V(0.32f, 0.3f, 0.22f), 57f * i, 40f * i); }
                q.p.As(GrownShown.Plain, () => q.p.Turned(Vector3.zero, new[] { new Vector2(1f, 0f), new Vector2(0f, 0.8f) }, 6, glass));
                _ = seed;
            });
        }
        ConeSpot.Put(plan, "float rack", 261.2f, 25.4f, ConeLandingGround.Level(1), q =>
        {
            foreach (float e in new[] { -2.2f, 2.2f }) q.p.Bar(Ohia, V(0f, 0f, e), V(0f, 2.9f, e), 0.14f, SolidShape.Round);
            foreach (float y in new[] { 1f, 1.9f, 2.8f }) { q.p.Bar(Ohia, V(0f, y, -2.4f), V(0f, y, 2.4f), 0.08f); for (int k = 0; k < 8; k++) q.p.Float(V(0f, y, -1.95f + 0.55f * k), 0.08f, 0.34f + 0.12f * U(k, (int)(y * 9f), 9091), ConePen.Glasses[(k + (int)(y * 3f)) % 5], k % 3 == 0); }
        });
        ConeSpot.Put(plan, "pot yard", 262.4f, 45f, ConeLandingGround.Level(1), q =>
        {
            for (int k = 0; k < 26; k++) q.p.Jar(V(-6f + 1.05f * (k % 13) + 0.2f * U(k, 1, 9093), 0.02f, -1.1f + 1.3f * (k / 13) + 0.3f * U(k, 2, 9093)), 0.42f + 0.4f * U(k, 3, 9093), 0.5f + 0.7f * U(k, 4, 9093), ConePen.Pick(new[] { Rust, Ash, Clinker, Rust, Pumice }, k, 5), 9);
        });
        ConeSpot.Put(plan, "clay pit", 262f, 36.4f, ConeLandingGround.Level(1), q =>
        {
            q.p.Lathe(Vector3.zero, new[] { new Vector2(1.6f, 0f), new Vector2(1.6f, 0.5f), new Vector2(1.3f, 0.5f), new Vector2(1.3f, 0.36f), new Vector2(0f, 0.37f) }, 14, (i, j) => j == 3 ? Rust : ConePen.Pick(ConePen.Lavas, i, j));
        });
        ConeSpot.Put(plan, "charcoal", 261.6f, 36.6f, ConeLandingGround.Level(1), q => { for (int k = 0; k < 14; k++) q.p.Solid(SolidShape.Dome, CityLooks.Soot, ConePen.Way(137f * k) * (0.9f * Mathf.Sqrt(k / 14f)) + V(0f, 0.2f, 0f), V(0.7f, 0.5f, 0.6f), 40f * k); });
        foreach (var (r, s, turn, k) in new[] { (262.6f, -3.8f, 200f, 4), (263.6f, 21.2f, 80f, 5) }) ConeSpot.Put(plan, "goat", r, s, ConeLandingGround.Level(1), q => Goat(q.p, Vector3.zero, turn, k, true));
    }
}
