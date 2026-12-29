using System.Collections.Generic;
using UnityEngine;
using static CapKit;

// What stands along the paths and rope bridges of the town in the caps (docs/design/cities/cap/furniture.md): the kit's own glow post, shelf bench, parasol stall, tuff basin, mushroom table, pouffe and lantern cap named for the street, and what the kit had none of, grown and not hewn, in four variations: a cut stem on the quay to moor to.
public static class CapStreetKit
{
    const string Stem = "cut stem";

    static readonly KitType[] Pieces =
    {
        KitType.Street(Stem, 0.6f, 0.6f, CutStem, "a cap's stem cut off at the hip on a tuff foot, a shelf fungus grown round it that keeps the rope from slipping", "along the quay"),
    };

    static readonly KitType[] AmongCaps =
    {
        KitType.Street("lantern stalk", 0.6f, 0.6f, LanternStalk, "a bent stalk as high as a door with a lantern cap hung from its tip, amber after dark", "along the streets and round the market"),
        KitType.Street("goods in a heap", 1.8f, 1.2f, Heap, "three baskets of small caps, a sack and loose puffballs, set down where they are sold", "in the market"),
        KitType.Street("spore stall", 2.4f, 1.8f, SporeStall, "a thick plate of shelf fungus on two heaps of tuff under a young cap on its stalk, its goods laid out by kind, a basket or two and at most one small sack beside it, two lantern caps hung from the rim", "in the market"),
        KitType.Street("young cap", 0.9f, 0.9f, YoungCap, "a cap no older than the market, twice a person's height: its shade is a stall's roof", "in the market"),
        KitType.Street("little caps", 1.4f, 1.4f, LittleCaps, "what comes up of itself where it is damp: small caps in a crowd, knee high to breast high, one or two of them alight", "by the doors"),
    };

    static readonly Dictionary<string, string> Named = new()
    {
        ["lamp post"] = "glow post", ["lantern"] = "glow post", ["inn lamp"] = "lantern cap", ["bench"] = "shelf bench", ["bollard"] = Stem, ["stall"] = "parasol stall", ["trough"] = "tuff basin",
        ["well-head"] = "tuff basin", ["inn table"] = "mushroom table", ["inn bench"] = "puffball pouffe",
    };

    static readonly Dictionary<string, Vector3> Flames = new() { ["glow post"] = new Vector3(0.25f, 2.24f, 0.25f), ["lantern stalk"] = new Vector3(0.3f, 2.2f, -0.12f), ["lantern cap"] = new Vector3(0.2f, 1.46f, 0.22f), ["mushroom table"] = new Vector3(0.5f, 0.88f, 0.5f) };

    public static KitCity Filled(KitCity c)
    {
        c.grownFurniture = AmongCaps;
        return c.InTheStreet(Pieces, Named, Flames);
    }

    static void LanternStalk(KitRecipe r)
    {
        var g = new Grown(r) { at = new Vector3(0.3f, 0f, 0.3f), thrifty = true };
        g.Tube(new[] { new Vector3(0f, -0.15f, 0f), new Vector3(0.03f, 1.3f, 0.04f), new Vector3(0f, 2.3f, -0.06f), new Vector3(0f, 2.62f, -0.4f) }, t => 0.1f - 0.05f * t, 6, (_, k) => k < 2 ? CityLooks.CapFoot : Flesh);
        g.thrifty = false;
        CapCityBark.Lantern(r, new Grown(r), new Vector3(0.3f, 2.62f, -0.12f), 0.32f, 0.27f);
        r.Begin(KitPart.Tub, CapGrowth.Lantern);
        r.Add(SolidShape.Dome, CapGrowth.Lantern, new Vector3(0.3f, 2.24f, -0.12f), Vector3.one * 0.2f, Quaternion.identity);
    }

    static void Heap(KitRecipe r)
    {
        var g = new Grown(r) { at = new Vector3(0.9f, 0f, 0.6f) };
        bool dyed = CapGrowth.U(r.seed, 1, 8641) < 0.3f;
        for (int k = 0; k < 3; k++) CapCityBark.Basket(g, new Vector3(-0.62f + 0.62f * k, -0.03f, 0.22f - 0.1f * (k % 2)), 0.23f + 0.06f * CapGrowth.U(r.seed, k, 8642), r.seed % 32 + k);
        CapCityBark.Sack(g, new Vector3(-0.3f, -0.03f, 0.5f), 0.2f, r.seed % 32, dyed ? CapGrowth.Dye : CapGrowth.Puff);
        for (int k = 0; k < 7; k++) CapGrowth.Boulder(g, new Vector3(-0.5f + 0.17f * k, 0.1f + 0.13f * (k % 3 == 1 ? 1f : 0f), -0.34f - 0.1f * (k % 2)), new Vector3(0.13f, 0.11f, 0.12f), 40f * k, k, k % 3 == 0 ? CityLooks.CapSkin : CapGrowth.Puff, 7, 3);
    }

    static void SporeStall(KitRecipe r)
    {
        var mid = new Vector3(1.2f, 0f, 0.9f);
        CapCityBark.Stall(r, new Grown(r) { at = mid }, r.seed % 64);
    }

    static void YoungCap(KitRecipe r)
    {
        float U(int k) => CapGrowth.U(r.seed, k, 8621);
        var g = new Grown(r) { at = new Vector3(0.45f, 0f, 0.45f) };
        float high = 4.6f + 2.4f * U(1), reach = 2.7f + 1.1f * U(2);
        var lean = new Vector3(0.7f * (U(3) - 0.5f), 0f, 0.7f * (U(4) - 0.5f));
        g.Tube(new[] { new Vector3(0f, -0.4f, 0f), new Vector3(0f, 0.3f, 0f), lean * 0.3f + Vector3.up * high * 0.5f, lean + Vector3.up * (high + 0.3f) }, t => 0.36f - 0.17f * t, 11, (_, k) => k < 1 ? CityLooks.CapFoot : Flesh, (a, t) => 1f + 0.06f * CapGrowth.Wave(a, r.seed, 3, 7));
        CapGrowth.Cap(g, new CapForm { at = lean + Vector3.up * high, reach = reach, high = reach * (0.42f + 0.14f * U(5)), droop = 0.12f * reach, inner = 0.2f, tilt = new Vector2(0.25f * (U(6) - 0.5f), 0.25f * (U(7) - 0.5f)), number = r.seed, sides = 24, rings = 8, gills = 28 });
        CapGrowth.Crowd(g, new Vector3(0.1f, 0f, 0.1f), 1f, 0.6f, 3, r.seed, (_, _) => 0f, 0.3f);
    }

    static void LittleCaps(KitRecipe r)
    {
        var g = new Grown(r) { at = new Vector3(0.7f, 0f, 0.7f) };
        CapGrowth.Crowd(g, Vector3.zero, 0.75f, 0.75f + 0.75f * CapGrowth.U(r.seed, 1, 8631), 6, r.seed, (_, _) => 0f, 0.3f);
    }

    static void CutStem(KitRecipe r)
    {
        int n = r.variant.age;
        float high = n == 1 ? 0.66f : n == 2 ? 0.9f : 0.78f;
        r.Begin(KitPart.Footing, Tuff);
        r.Add(SolidShape.Dome, Tuff, new Vector3(0.3f, 0.08f, 0.3f), new Vector3(0.58f, 0.18f, 0.58f), Quaternion.identity);
        KitParts.Post(r, Flesh, new Vector3(0.3f, 0f, 0.3f), high, 0.26f);
        r.Begin(KitPart.Plank, Shelf);
        r.Add(SolidShape.Dome, Shelf, new Vector3(0.3f, high - 0.12f, 0.3f), new Vector3(0.46f, 0.08f, 0.42f), Quaternion.identity);
        if (n >= 2) r.Add(SolidShape.Dome, Shelf, new Vector3(0.34f, high - 0.32f, 0.28f), new Vector3(0.38f, 0.07f, 0.4f), Quaternion.identity);
        for (int k = 0; k < (n == 3 ? 3 : 2); k++) KitParts.Lashing(r, new Vector3(0.3f, 0.26f + k * 0.07f, 0.3f), 0.27f);
        if (n != 1) return;
        r.Begin(KitPart.Tub, Glow);
        r.Add(SolidShape.Dome, Glow, new Vector3(0.3f, high, 0.3f), new Vector3(0.18f, 0.05f, 0.18f), Quaternion.identity);
    }
}
