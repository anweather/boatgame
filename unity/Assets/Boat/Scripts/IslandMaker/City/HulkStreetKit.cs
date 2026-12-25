using System.Collections.Generic;
using UnityEngine;
using static HulkCityHulls;

// What stands along the walkways of the city of lashed hulks (docs/design/cities/hulks/furniture.md): the kit's own hatch stall, thwart bench, water cask and capstan table named for the street, and what the kit had none of, each a ship's thing first, in four variations: a lantern swung open-framed from a yard, tarred bitts, a cask sawn in half for a trough, the ladder hooked over every hull's side and the tarred pile in the shallows.
public static class HulkStreetKit
{
    const string Lantern = "lantern yard", Bitt = "tarred bitt", Cask = "half cask", Ladder = "hull ladder", Pile = "tarred pile";

    static readonly KitType[] Pieces =
    {
        KitType.Street(Lantern, 1f, 0.5f, LanternYard, "a lantern swung from a short yard on a post, its frame open to the walkway and a scrap of oiled sail over it", "along the major walkways"),
        KitType.Street(Bitt, 0.6f, 0.5f, TarredBitt, "a bitt off a wreck stood on the quay, a hawser turned round it", "along the quay"),
        KitType.Street(Cask, 1.3f, 0.7f, HalfCask, "a cask sawn along its length and laid in chocks, rain water in it", "round the market"),
        KitType.Street(Ladder, 0.6f, 0.4f, HullLadder, "a ladder of two spars and worn rungs hooked over a hull's side", "at every hull's door"),
        KitType.Street(Pile, 0.7f, 0.7f, TarredPile, "a tarred pile driven in the shallows and wrapped in rope, the one thing in the city that does not move", "along the major walkways"),
    };

    static readonly Dictionary<string, string> Named = new()
    {
        ["lamp post"] = Lantern, ["inn lamp"] = Lantern, ["bench"] = "thwart bench", ["inn bench"] = "thwart bench", ["bollard"] = Bitt, ["stall"] = "hatch stall", ["trough"] = Cask,
        ["well-head"] = "water cask", ["inn table"] = "capstan table", ["ladder"] = Ladder, ["mooring pile"] = Pile,
    };

    static readonly Dictionary<string, Vector3> Flames = new() { [Lantern] = new Vector3(0.72f, 1.58f, 0.25f), ["capstan table"] = new Vector3(0.7f, 0.84f, 0.7f) };

    public static KitCity Filled(KitCity c) => c.InTheStreet(Pieces, Named, Flames);

    static void LanternYard(KitRecipe r)
    {
        int n = r.variant.age;
        const float x = 0.14f, z = 0.25f, hung = 0.72f, foot = 1.46f, head = 1.76f;
        KitParts.Post(r, n == 1 ? Tar : Worn, new Vector3(x, 0f, z), 2.05f, 0.12f);
        KitParts.Beam(r, Fresh, new Vector3(x - 0.04f, 1.9f, z), new Vector3(hung + (n == 2 ? 0.2f : 0.1f), 2.12f, z), 0.06f);
        KitParts.Lashing(r, new Vector3(x, 1.92f, z), 0.13f);
        KitParts.Beam(r, Rope, new Vector3(hung, 2.08f, z), new Vector3(hung, head + 0.08f, z), 0.02f, false);
        foreach (float a in new[] { -0.09f, 0.09f })
            foreach (float b in new[] { -0.09f, 0.09f })
                KitParts.Beam(r, Worn, new Vector3(hung + a, foot, z + b), new Vector3(hung + a, head, z + b), 0.02f, false);
        KitParts.Plank(r, Worn, new Vector3(hung - 0.11f, foot - 0.03f, z - 0.11f), new Vector3(hung + 0.11f, foot, z + 0.11f));
        r.Begin(KitPart.Pitch, HulkCityHulls.Canvas);
        r.Add(SolidShape.Pyramid, HulkCityHulls.Canvas, new Vector3(hung, head + 0.05f, z), new Vector3(0.28f, 0.12f, 0.28f), Quaternion.identity);
        if (n == 2) KitParts.Beam(r, Rope, new Vector3(hung + 0.18f, 2.13f, z), new Vector3(x, 0.9f, z), 0.015f, false);
        if (n == 3)
            for (int k = 0; k < 3; k++) KitParts.Lashing(r, new Vector3(x, 0.8f + k * 0.08f, z), 0.13f);
    }

    static void TarredBitt(KitRecipe r)
    {
        int n = r.variant.age;
        foreach (float x in n == 1 ? new[] { 0.14f, 0.46f } : new[] { 0.3f })
        {
            KitBuildings.Slab(r, KitPart.Post, Tar, new Vector3(x - 0.1f, 0f, 0.15f), new Vector3(x + 0.1f, n == 2 ? 0.9f : 0.78f, 0.35f));
            KitBuildings.Slab(r, KitPart.Post, Worn, new Vector3(x - 0.12f, n == 2 ? 0.9f : 0.78f, 0.13f), new Vector3(x + 0.12f, n == 2 ? 0.95f : 0.83f, 0.37f));
        }
        if (n != 2) KitParts.Beam(r, Tar, new Vector3(0.02f, 0.62f, 0.25f), new Vector3(0.58f, 0.62f, 0.25f), 0.09f);
        float wound = n == 1 ? 0.14f : 0.3f;
        for (int k = 0; k < (n == 3 ? 4 : 2); k++) KitParts.Lashing(r, new Vector3(wound, 0.26f + k * 0.08f, 0.25f), 0.26f);
    }

    static void HalfCask(KitRecipe r)
    {
        int n = r.variant.age;
        foreach (float x in new[] { 0.25f, 1.05f })
        {
            KitBuildings.Slab(r, KitPart.Footing, Worn, new Vector3(x - 0.06f, 0f, 0.05f), new Vector3(x + 0.06f, 0.24f, 0.17f));
            KitBuildings.Slab(r, KitPart.Footing, Worn, new Vector3(x - 0.06f, 0f, 0.53f), new Vector3(x + 0.06f, 0.24f, 0.65f));
        }
        r.Begin(KitPart.Tub, n == 1 ? Tar : Worn);
        r.Add(SolidShape.Dome, n == 1 ? Tar : Worn, new Vector3(0.65f, 0.27f, 0.35f), new Vector3(1.26f, 0.44f, 0.62f), Quaternion.Euler(180f, 0f, 0f));
        foreach (float z in new[] { 0.04f, 0.61f })
            KitParts.Plank(r, Fresh, new Vector3(0.1f, 0.45f, z), new Vector3(1.2f, 0.52f, z + 0.05f));
        foreach (float x in new[] { 0.08f, 1.17f })
            KitParts.Plank(r, Fresh, new Vector3(x, 0.45f, 0.09f), new Vector3(x + 0.05f, 0.52f, 0.61f));
        KitBuildings.Slab(r, KitPart.Floor, CityLooks.Opening, new Vector3(0.13f, 0.47f, 0.09f), new Vector3(1.17f, 0.495f, 0.61f));
        if (n == 2) KitParts.Beam(r, Rope, new Vector3(1.24f, 0.5f, 0.35f), new Vector3(1.26f, 0.02f, 0.5f), 0.03f, false);
        if (n == 3) KitParts.Tub(r, Worn, new Vector3(0.35f, 0.5f, 0.35f), 0.18f, 0.14f);
    }

    static void HullLadder(KitRecipe r)
    {
        int n = r.variant.age;
        float high = n == 2 ? 2.4f : 2.2f;
        foreach (float x in new[] { 0.08f, 0.52f })
        {
            KitParts.Beam(r, n == 1 ? Fresh : Worn, new Vector3(x, 0f, 0.06f), new Vector3(x, high, 0.28f), 0.07f);
            KitParts.Beam(r, Tar, new Vector3(x, high - 0.08f, 0.27f), new Vector3(x, high - 0.08f, 0.39f), 0.05f);
        }
        for (float y = 0.28f; y < high - 0.1f; y += 0.3f)
        {
            float z = Mathf.Lerp(0.06f, 0.28f, y / high);
            KitParts.Beam(r, n == 3 && y > 1f && y < 1.3f ? Fresh : Worn, new Vector3(0.05f, y, z), new Vector3(0.55f, y, z), 0.045f);
        }
    }

    static void TarredPile(KitRecipe r)
    {
        int n = r.variant.age;
        const float c = 0.35f;
        float high = n == 1 ? 2.8f : n == 2 ? 3.4f : 3.1f;
        KitParts.Post(r, Tar, new Vector3(c, 0f, c), high, 0.38f);
        for (int k = 0; k < (n == 3 ? 5 : 3); k++) KitParts.Lashing(r, new Vector3(c, 1.7f + k * 0.14f, c), 0.39f);
        KitParts.RoundFloor(r, Worn, new Vector3(c, high, c), 0.21f, 0.05f);
    }
}
