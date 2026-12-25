using UnityEngine;
using static ConePen;

// What stands between the buildings of the cone's landing quarter, as building kit pieces laid by their place on the mountain: the quay and its mole, the great stair's flights with their lamps and their run of water, the lesser stairs, the walls of great stones that hold each terrace, the low walls along the edges, the paving, the gate at the stair's foot and its arches, the market's stalls and tree, the works' yards, the fountains and the Cold Spring, the hot pools stepping down the rock, the greens with their swings and pumice heaps, the wind rose under the great vane where everyone looks up, the standing stones, the crater's lake of fire, boats, and what is hung overhead. Each part of it is drawn in a file of its own: ConeLandingStairs, ConeLandingTerraces, ConeLandingMarket, ConeLandingWaters, ConeLandingHeights.
public static class ConeLandingWorks
{
    public static void Lay(SettlementPlan plan)
    {
        ConeLandingWaters.Quay(plan);
        foreach (var f in ConeLanding.Flights) ConeLandingStairs.Flight(plan, f);
        ConeLandingStairs.LongFlight(plan);
        for (int k = 0; k < ConeLandingGround.Terraces; k++)
        {
            ConeLandingTerraces.Paved(plan, k);
            ConeLandingTerraces.Faces(plan, k);
            if (k > 0) ConeLandingTerraces.Edges(plan, k);
        }
        ConeLandingStairs.Ramps(plan);
        ConeLandingStairs.Gates(plan);
        ConeLandingWaters.Landing(plan);
        ConeLandingMarket.Yards(plan);
        ConeLandingMarket.Market(plan);
        foreach (var w in ConeLanding.Waters) ConeLandingWaters.Water(plan, w.name, w.terrace, w.r, w.s);
        ConeLandingWaters.Springs(plan);
        ConeLandingHeights.LookUp(plan);
        ConeLandingHeights.Greens(plan);
        ConeLandingHeights.Overhead(plan);
        ConeLandingHeights.Stones(plan);
        ConeLandingHeights.Rim(plan);
        Planted(plan);
        Clutter(plan);
    }

    internal static readonly string[] HighStreet = { CityLooks.Rubble, CityLooks.Dulled, Ash, CityLooks.Rubble, Sheen, CityLooks.Dulled }, MarketFloor = { CityLooks.Dulled, Sheen, CityLooks.Rubble, Rust, CityLooks.Dulled, Ash };

    public static readonly (float r, float s, float turn, int kind)[] Stalls =
    {
        (238f, -26f, 0f, 0), (238f, -20.5f, 0f, 1), (238.2f, -14.8f, 0f, 2), (229f, -27f, 180f, 3), (229f, -21f, 180f, 4), (229f, -15.2f, 180f, 5), (238.5f, 9f, 0f, 6), (229.3f, 9.5f, 180f, 8), (241.5f, 29f, 0f, 7), (231f, 33f, 180f, 10), (240f, 36.5f, 0f, 11),
    };

    static void Planted(SettlementPlan plan)
    {
        int n = 0;
        for (int i = 0; i < 46; i++)
            for (int j = 0; j < 14; j++)
            {
                float s = -172f + 7.6f * (i + 0.8f * U(i, j, 9151)), r = 146f + 11.5f * (j + 0.8f * U(i, j, 9153));
                bool town = r > 150f && ConeLandingGround.Kept(s) > 0f && Mathf.Abs(s) < 70f;
                if (town || r < 158f && Mathf.Abs(s) < 9f || r > ConeLandingGround.Shore(s / r) - 14f || U(i, j, 9155) > (r > 210f ? 0.62f : 0.36f)) continue;
                if (Mathf.Abs(r - ConeLanding.StreetMiddle(2) - 14f * (Mathf.Abs(s) - 60f) / 90f) < 3.2f) continue;
                var at = ConeLandingGround.At(r, s);
                int seed = 300 + n++;
                bool tree = U(i, j, 9157) < 0.6f;
                ConeSpot.Put(plan, tree ? "ohia" : "ferns", r, s, ConeLandingGround.HeightAt(at.x, at.y), q =>
                {
                    if (tree) q.p.OhiaTree(Vector3.zero, 3.6f + 3f * U(seed, 1, 9159), seed, 0.3f + 0.35f * U(seed, 2, 9159));
                    else for (int k = 0; k < 6; k++) { var o = ConePen.Way(60f * k + 40f * U(seed, k, 9161)) * (1.7f * U(seed, k, 9163)); q.p.FernPlant(V(o.x, q.Ground(o), o.z), 0.8f + 0.7f * U(seed, k, 9165), seed + k); }
                });
            }
        for (int k = 0; k < 34; k++)
        {
            float e = k % 2 == 0 ? -1f : 1f, r = 103f + 1.4f * k, s = e * (7.5f + 16f * U(k, 1, 9167));
            var at = ConeLandingGround.At(r, s);
            int seed = 700 + k;
            ConeSpot.Put(plan, k % 3 == 0 ? "ohia" : "ferns", r, s, ConeLandingGround.HeightAt(at.x, at.y), q =>
            {
                if (seed % 3 == 1) q.p.OhiaTree(Vector3.zero, 2.2f + 1.4f * U(seed, 1, 9169), seed, 0.6f);
                else for (int j = 0; j < 4; j++) { var o = ConePen.Way(90f * j) * (1.2f * U(seed, j, 9171)); q.p.FernPlant(V(o.x, q.Ground(o), o.z), 0.6f + 0.5f * U(seed, j, 9173), seed + j); }
            });
        }
    }

    static void Clutter(SettlementPlan plan)
    {
        foreach (var (k, s) in new[] { (3, -10.95f), (3, 11.55f), (3, 19.5f), (3, 34.6f), (4, -10.95f), (4, -38.2f), (4, -30f), (4, 27.9f), (4, 43.8f), (5, -10.95f), (5, 11.75f), (5, -36.4f), (5, 19.8f), (5, -28f), (1, -12.3f), (1, -19.3f), (0, -34f), (0, -41f) })
        {
            float r = ConeLandingGround.Backs[k] + (k < 2 ? 5.4f : 8.75f);
            int seed = k * 50 + (int)(s * 2f);
            ConeSpot.Put(plan, "doorstep things", r, s, ConeLandingGround.Level(k), q =>
            {
                q.p.As(GrownShown.Whole, () =>
                {
                    switch (Mathf.Abs(seed) % 4)
                    {
                        case 0: foreach (float x in new[] { -0.3f, 0.12f, 0.45f }) q.p.Bar(Ohia, V(x, 0f, -0.35f), V(x + 0.05f, 1.75f, 0.05f), 0.04f); for (int k2 = 0; k2 < 5; k2++) q.p.Bar(Ohia, V(-0.45f + 0.09f * k2, 0.05f, -0.42f), V(-0.45f + 0.09f * k2, 0.35f, -0.37f), 0.02f); break;
                        case 1: ConeWorkrooms.Crate(q.p, V(0f, 0f, -0.2f), seed + 200); break;
                        case 2: for (int i = 0; i < 4; i++) q.p.Jar(V(-0.35f + 0.33f * (i % 2), 0f, -0.45f + 0.35f * (i / 2)), 0.32f, 0.4f + 0.12f * i, i % 2 == 0 ? Rust : Ash, 8); break;
                        default: HomeParts.Basket(q.p.r, V(0f, 0f, -0.3f), 0.55f, 0.4f, seed % 2 == 0 ? CityLooks.LeafLight : CityLooks.Saffron, Mathf.Abs(seed)); break;
                    }
                });
            });
        }
        foreach (float s in new[] { -54f, -37.2f, -19.5f, 17.7f, 35.6f, 41f, 48f, 55f })
            ConeSpot.Put(plan, "high street bed", s is < -30f and > -40f ? 159.4f : s is 35.6f ? 162f : 156.2f, s, ConeLandingGround.Level(6), q =>
            {
                q.p.Block(Lava, V(-1.1f, 0f, -0.8f), V(1.1f, 0.5f, 0.8f), 0.05f, 0.05f, CityLooks.Soot);
                q.p.OhiaTree(V(-0.3f, 0.4f, 0f), 3.4f, 500 + (int)s, 0.6f);
                q.p.FernPlant(V(0.6f, 0.45f, -0.2f), 0.6f, (int)s);
                q.p.Block(Sheen, V(-1.1f, 0f, -1.45f), V(1.1f, 0.42f, -0.85f), 0.03f, 0.03f, Ash);
            });
        foreach (var (k, r, s, turn, g) in new[] { (3, 209f, 26.6f, 120f, 7), (2, 224.4f, 30.8f, 20f, 8), (5, 176f, 0.8f, 175f, 9) }) ConeSpot.Put(plan, "goat", r, s, ConeLandingGround.Level(k), q => ConeLandingMarket.Goat(q.p, Vector3.zero, turn, g, g != 7));
    }

    public static void Goat(ConePen p, Vector3 foot, float turn, int seed, bool laden) => ConeLandingMarket.Goat(p, foot, turn, seed, laden);

    public static void Stall(ConePen p, int seed, float wide = 2.6f) => ConeLandingMarket.Stall(p, seed, wide);

    public static void Hull(ConePen p, float l, int seed, bool sail, bool ashore) => ConeLandingWaters.Hull(p, l, seed, sail, ashore);

    public static void Standing(ConePen p, Vector3 foot, float high, int seed) => ConeLandingHeights.Standing(p, foot, high, seed);
}
