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

    static readonly Dictionary<string, string> Named = new()
    {
        ["lamp post"] = "glow post", ["lantern"] = "glow post", ["inn lamp"] = "lantern cap", ["bench"] = "shelf bench", ["bollard"] = Stem, ["stall"] = "parasol stall", ["trough"] = "tuff basin",
        ["well-head"] = "tuff basin", ["inn table"] = "mushroom table", ["inn bench"] = "puffball pouffe",
    };

    static readonly Dictionary<string, Vector3> Flames = new() { ["glow post"] = new Vector3(0.25f, 2.24f, 0.25f), ["lantern cap"] = new Vector3(0.2f, 1.46f, 0.22f), ["mushroom table"] = new Vector3(0.5f, 0.88f, 0.5f) };

    public static KitCity Filled(KitCity c) => c.InTheStreet(Pieces, Named, Flames);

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
