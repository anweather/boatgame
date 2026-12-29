using UnityEngine;
using static SaltCityParts;

// The salt city's market (docs/design/cities/salt/): the salt itself heaped in the open middle inside a curb of salt block, a great heap and four small ones by their grade, with a palm weighing beam over them; round it, bay by bay, cloths of pink, deep pink and linen and mats of saltbush stretched between palm posts, each hung a little lower outward so that it gives shade; and in the shade the goods on their mats on the ground: salt cones, dates in baskets, jars, folded cloth, salted fish.
public static class HeapMarket
{
    const int Bays = 4, Goods = 5;
    const float High = 3f, Lower = 0.45f, Sag = 0.22f, FloorUp = 0.08f, PostThick = 0.17f, Edge = 0.5f;
    const string Deep = "salt.deeppink", Rose = "salt.roseblock";
    static readonly string[] cloths = { Pink, CityLooks.Linen, Deep, CityLooks.BushMat };

    static float U(int seed, int k) => Seeded.Unit(seed, k, 1820);

    static bool Middle(int i, int j) => i is 1 or 2 && j is 1 or 2;

    public static void Make(KitRecipe r)
    {
        float w = r.frontage - Edge * 2f, d = r.depth - Edge * 2f, bw = w / Bays, bd = d / Bays;
        KitParts.Floor(r, Sand, new Vector3(Edge, 0f, Edge), new Vector3(Edge + w, FloorUp, Edge + d));
        r.floor = FloorUp;
        r.Door(Edge + w * 0.5f, 3f, High, Edge);
        Vector3 P(int i, int j) => new(Edge + bw * i, FloorUp + Top(i, j), Edge + bd * j);
        for (int i = 0; i <= Bays; i++)
            for (int j = 0; j <= Bays; j++)
                if (!(i == 2 && j is 0 or 2)) KitParts.Post(r, Palm, new Vector3(P(i, j).x, FloorUp, P(i, j).z), Top(i, j), PostThick);
        var g = new Grown(r);
        for (int i = 0; i < Bays; i++)
            for (int j = 0; j < Bays; j++)
            {
                if (Middle(i, j)) continue;
                int own = i * Bays + j;
                Cloth(g, P(i, j), P(i + 1, j), P(i, j + 1), P(i + 1, j + 1), cloths[(own * 3 + i) % cloths.Length]);
                r.Inside = true;
                Spread(r, new Vector3(Edge + bw * (i + 0.5f), FloorUp, Edge + bd * (j + 0.5f)), (own * 2 + j) % Goods, own);
                r.Inside = false;
            }
        Heaps(r, new Vector3(Edge + w * 0.5f, FloorUp, Edge + d * 0.5f));
        r.Block(SolidShape.Box, Pink, new Vector3(Edge, High - Lower, Edge), new Vector3(Edge + w, High - Lower + 0.1f, Edge + d * 0.25f));
        r.Block(SolidShape.Box, Bush, new Vector3(Edge, High - Lower, Edge + d * 0.75f), new Vector3(Edge + w, High - Lower + 0.1f, Edge + d));
        r.Block(SolidShape.Cone, Sand, new Vector3(Edge + w * 0.5f - 2f, 0f, Edge + d * 0.5f - 2f), new Vector3(Edge + w * 0.5f + 2f, 1.7f, Edge + d * 0.5f + 2f));
    }

    static float Top(int i, int j) => i is 0 or Bays || j is 0 or Bays ? High - Lower : High;

    static void Cloth(Grown g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, string look) => g.Leaf(5, 5, (i, j) =>
    {
        float x = i / 5f, z = j / 5f;
        return Vector3.Lerp(Vector3.Lerp(a, b, 0.02f + 0.96f * x), Vector3.Lerp(c, d, 0.02f + 0.96f * x), 0.02f + 0.96f * z) + Vector3.down * (Sag * 4f * (x * (1f - x) + z * (1f - z)) * 0.5f);
    }, look);

    static void Spread(KitRecipe r, Vector3 at, int goods, int seed)
    {
        const float half = 1.05f, deep = 0.75f;
        KitBuildings.Slab(r, KitPart.Floor, seed % 3 == 0 ? CityLooks.Linen : CityLooks.BushMat, at + new Vector3(-half, 0f, -deep), at + new Vector3(half, 0.025f, deep));
        var g = new Grown(r) { shown = GrownShown.Whole };
        r.Begin(KitPart.Tub, Sand);
        for (int k = 0; k < 6; k++)
        {
            var p = at + new Vector3(-0.72f + 0.72f * (k % 3), 0.025f, k < 3 ? -0.36f : 0.36f);
            float own = U(seed, 3 + k);
            if (goods == 0) r.Add(SolidShape.Cone, k == 4 ? Rose : Sand, p + Vector3.up * 0.16f, new Vector3(0.48f, 0.32f + 0.08f * own, 0.48f), Quaternion.identity);
            else if (goods == 1) SmallThings.Basket(g, p, 0.5f, 0.24f + 0.12f * own, CityLooks.BushMat, Palm, k % 2 == 0 ? CityLooks.Saffron : Rose);
            else if (goods == 2) SmallThings.Jar(g, p, 0.34f, 0.36f + 0.26f * own, k % 2 == 0 ? Rose : Pillar, k % 2 == 0 ? Palm : CityLooks.BushMat);
            else if (goods == 3) for (int n = 0; n < 2 + (int)(own * 3f); n++) r.Add(SolidShape.Box, cloths[(k + n) % 3], p + Vector3.up * (0.045f + 0.09f * n), new Vector3(0.56f, 0.085f, 0.4f), Quaternion.Euler(0f, 8f * (U(seed, 20 + k + n) - 0.5f), 0f));
            else r.Add(SolidShape.Prism, Pillar, p + Vector3.up * 0.05f, new Vector3(0.16f, 0.08f, 0.52f), Quaternion.Euler(0f, 24f * (own - 0.5f), 0f));
        }
    }

    static void Heaps(KitRecipe r, Vector3 at)
    {
        const float half = 2.7f, thick = 0.34f, high = 0.36f;
        foreach (int s in new[] { -1, 1 })
        {
            r.Begin(KitPart.Footing, Block);
            r.Add(SolidShape.Box, Block, at + new Vector3(0f, high * 0.5f, s * half), new Vector3(half * 2f + thick, high, thick), Quaternion.identity);
            foreach (int e in new[] { -1, 1 }) r.Add(SolidShape.Box, Block, at + new Vector3(s * half, high * 0.5f, e * (half + 0.6f) * 0.5f), new Vector3(thick, high - 0.02f, half - 0.75f), Quaternion.identity);
        }
        r.Begin(KitPart.Tub, Sand);
        r.Add(SolidShape.Cone, Sand, at + new Vector3(0f, 0.85f, 0f), new Vector3(3.1f, 1.7f, 3.1f), Quaternion.identity);
        for (int k = 0; k < 4; k++)
        {
            var p = at + new Vector3(k % 2 == 0 ? -1.75f : 1.75f, 0f, k < 2 ? -1.75f : 1.75f);
            float big = 1.15f + 0.3f * U(k, 41);
            r.Add(SolidShape.Cone, k == 1 ? Rose : k == 2 ? Pillar : Sand, p + Vector3.up * big * 0.28f, new Vector3(big, big * 0.56f, big), Quaternion.identity);
        }
        ChalkParts.Bar(r, Palm, at + new Vector3(0.4f, 0.9f, 0.9f), at + new Vector3(1.05f, 1.75f, 1.65f), 0.05f);
        ChalkParts.Slat(r, Palm, at + new Vector3(0.12f, 0.62f, 0.58f), at + new Vector3(0.44f, 0.96f, 0.95f), 0.34f, 0.04f, Vector3.up);
    }
}
