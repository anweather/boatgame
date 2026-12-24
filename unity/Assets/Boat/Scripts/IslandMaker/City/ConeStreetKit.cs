using System.Collections.Generic;
using UnityEngine;
using static ConeKit;

// What stands along the terraced cone's streets and in its obsidian market (docs/design/cities/cone/furniture.md): the kit's own sulphur torch, step seat, knapper's stall, tether stone and standing counter named for the street, and what the kit had none of, cut from the terraces' own rock in four variations: a well ringed in lava under an ohia beam, a goats' trough and a low step to sit on.
public static class ConeStreetKit
{
    const string Well = "lava well", Trough = "goats' trough", Step = "terrace step";

    static readonly KitType[] Pieces =
    {
        KitType.Street(Well, 1.8f, 1.8f, LavaWell, "a ring of lava blocks round the spring's shaft, a tub on a rope from an ohia beam over it", "in the middle of the obsidian market"),
        KitType.Street(Trough, 1.6f, 0.6f, GoatsTrough, "a block of ropy lava hollowed for water, low enough for the stair's goats", "round the obsidian market"),
        KitType.Street(Step, 1.5f, 0.45f, TerraceStep, "a long lava block with a pumice top, as a step cut in a terrace; sit", "either side of the inn's counters"),
    };

    static readonly Dictionary<string, string> Named = new()
    {
        ["lamp post"] = "pumice lamp", ["inn lamp"] = "pumice lamp", ["bench"] = "lava bench", ["bollard"] = "tether stone", ["stall"] = "knapper's stall", ["trough"] = Trough, ["well-head"] = Well,
        ["inn table"] = "lava table", ["inn bench"] = Step,
    };

    static readonly Dictionary<string, Vector3> Flames = new() { ["pumice lamp"] = new Vector3(0.51f, 1.56f, 0.3f), ["lava table"] = new Vector3(0.7f, 1.1f, 0.33f) };

    public static KitCity Filled(KitCity c)
    {
        c.stair = KitStair.Stone(Lava, Pumice, Lava);
        return c.InTheStreet(Pieces, Named, Flames);
    }

    static void LavaWell(KitRecipe r)
    {
        int n = r.variant.age;
        StreetParts.Ring(r, Lava, new Vector3(0.9f, 0f, 0.9f), 0.62f, 0.26f, 0.72f, n == 1 ? 9 : 11, n == 2 ? 2 : 3);
        foreach (float x in new[] { 0.12f, 1.68f })
        {
            KitBuildings.Slab(r, KitPart.Footing, n == 1 ? Clinker : Lava, new Vector3(x - 0.12f, 0f, 0.76f), new Vector3(x + 0.12f, 0.3f, 1.04f));
            KitParts.Post(r, Ohia, new Vector3(x, 0.3f, 0.9f), n == 2 ? 1.75f : 1.55f, 0.12f);
        }
        float beam = n == 2 ? 2f : 1.8f;
        KitParts.Beam(r, Ohia, new Vector3(0.02f, beam, 0.9f), new Vector3(1.78f, beam, 0.9f), 0.13f);
        KitParts.Lashing(r, new Vector3(0.9f, beam, 0.9f), 0.14f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.9f, beam, 0.9f), new Vector3(0.9f, 1f, 0.9f), 0.02f, false);
        KitParts.Tub(r, Ohia, new Vector3(0.9f, 0.76f, 0.9f), 0.3f, 0.26f);
        if (n == 3)
        {
            r.Begin(KitPart.Panel, Fern);
            r.Add(SolidShape.Box, Fern, new Vector3(0.9f, 1.98f, 0.9f), new Vector3(1.7f, 0.05f, 1f), Quaternion.Euler(-14f, 0f, 0f));
        }
    }

    static void GoatsTrough(KitRecipe r)
    {
        int n = r.variant.age;
        float high = n == 1 ? 0.38f : 0.46f;
        StreetParts.Basin(r, Lava, new Vector3(0.02f, 0f, 0.04f), new Vector3(1.58f, high, 0.56f), n == 2 ? 0.14f : 0.1f);
        if (n == 1) KitBuildings.Slab(r, KitPart.Footing, Clinker, new Vector3(0f, 0f, 0f), new Vector3(1.6f, 0.1f, 0.6f));
        if (n == 2) KitBuildings.Slab(r, KitPart.Wall, Lava, new Vector3(0.74f, 0f, 0.16f), new Vector3(0.86f, high, 0.44f));
        if (n == 3)
        {
            KitBuildings.Slab(r, KitPart.Post, Lava, new Vector3(1.3f, 0f, 0.44f), new Vector3(1.56f, 0.82f, 0.6f));
            KitParts.Lashing(r, new Vector3(1.43f, 0.66f, 0.52f), 0.2f);
        }
    }

    static void TerraceStep(KitRecipe r)
    {
        int n = r.variant.age;
        KitBuildings.Slab(r, KitPart.Stair, Lava, new Vector3(0f, 0f, 0.02f), new Vector3(1.5f, 0.38f, 0.43f));
        if (n == 1)
            foreach (float x in new[] { 0.02f, 0.77f })
                KitBuildings.Slab(r, KitPart.Panel, Pumice, new Vector3(x, 0.38f, 0.02f), new Vector3(x + 0.71f, 0.44f, 0.43f));
        else KitBuildings.Slab(r, KitPart.Panel, Pumice, new Vector3(0.02f, 0.38f, 0f), new Vector3(1.48f, 0.44f, 0.45f));
        if (n == 2) KitParts.Panel(r, Fern, new Vector3(0.2f, 0.44f, 0.04f), new Vector3(1.3f, 0.48f, 0.41f));
        if (n == 3) KitBuildings.Slab(r, KitPart.Stair, Lava, new Vector3(0f, 0.38f, 0f), new Vector3(0.16f, 0.6f, 0.45f));
        r.Rest(new Vector3(0.8f, n == 2 ? 0.48f : 0.44f, 0.2f), 180f, false, 2);
    }
}
