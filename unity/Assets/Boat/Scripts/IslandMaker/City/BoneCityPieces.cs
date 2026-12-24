using UnityEngine;
using static BoneCityParts;

// The bone city's furniture and what stands in its streets: vertebra stools, jawbone benches, rye beds in rib cradles, shoulder-blade tables, baleen chests, oil lamps in vertebra cups, the try-pot hearth, kelp stalls, a jaw over a lane, bollards, signs, a censer and a harpoon rack.
public static class BoneCityPieces
{
    public static void Stool(KitRecipe r)
    {
        r.Begin(KitPart.Footing, Vertebra);
        r.Add(SolidShape.Round, Vertebra, new Vector3(0.4f, 0.21f, 0.25f), new Vector3(0.45f, 0.42f, 0.45f), Quaternion.identity);
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0.02f, 0.3f, 0.18f), new Vector3(0.18f, 0.58f, 0.32f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0.62f, 0.3f, 0.18f), new Vector3(0.78f, 0.58f, 0.32f));
        r.Begin(KitPart.Post, Vertebra);
        r.Add(SolidShape.Pyramid, Vertebra, new Vector3(0.4f, 0.85f, 0.44f), new Vector3(0.16f, 0.9f, 0.1f), Quaternion.Euler(-8f, 0f, 0f));
        r.Rest(new Vector3(0.4f, 0.42f, 0.22f), 180f, false);
    }

    public static void JawBench(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0.05f, 0f, 0.1f), new Vector3(0.4f, 0.3f, 0.5f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(2f, 0f, 0.1f), new Vector3(2.35f, 0.3f, 0.5f));
        KitParts.Arch(r, Rib, null, 0.2f, 2.2f, 0.3f, 0.16f, 0.3f, 0f, 0.22f, 0.16f);
        r.Rest(new Vector3(0.85f, 0.6f, 0.3f), 90f, RestPose.Astride);
        r.Rest(new Vector3(1.55f, 0.6f, 0.3f), 90f, RestPose.Astride);
    }

    public static void Bed(KitRecipe r)
    {
        KitParts.Arch(r, Rib, null, 0.1f, 1.0f, 0.15f, 0.12f, 0.4f, 0f, -0.35f, 0.1f, false);
        KitParts.Arch(r, Rib, null, 0.1f, 1.0f, 1.95f, 0.12f, 0.4f, 0f, -0.35f, 0.1f, false);
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0.1f, 0f, 0.1f), new Vector3(0.4f, 0.12f, 1f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(1.7f, 0f, 0.1f), new Vector3(2f, 0.12f, 1f));
        KitParts.Screen(r, null, Baleen, new Vector3(0.1f, 0.12f, 0.1f), true, 1.9f, 0.04f, 8, 1, 0.9f);
        KitBuildings.Slab(r, KitPart.Floor, Rye, new Vector3(0.15f, 0.2f, 0.15f), new Vector3(1.95f, 0.4f, 0.95f));
        r.Rest(new Vector3(1.05f, 0.4f, 0.55f), 90f, true);
    }

    public static void Table(KitRecipe r)
    {
        KitParts.Arch(r, Rib, null, 0.15f, 1.25f, 0.5f, 0.1f, 0f, 0f, 0.62f, 0.09f);
        KitParts.Arch(r, Rib, null, 0.1f, 0.9f, 0.7f, 0.1f, 0f, 0f, 0.62f, 0.09f, false);
        r.Begin(KitPart.Plank, Rib);
        r.Add(SolidShape.Pyramid, Rib, new Vector3(0.7f, 0.72f, 0.5f), new Vector3(1.4f, 0.12f, 1f), Quaternion.identity);
    }

    public static void Chest(KitRecipe r)
    {
        KitParts.Beam(r, Rib, new Vector3(0f, 0.05f, 0.1f), new Vector3(0.9f, 0.05f, 0.1f), 0.08f);
        KitParts.Beam(r, Rib, new Vector3(0f, 0.05f, 0.5f), new Vector3(0.9f, 0.05f, 0.5f), 0.08f);
        KitParts.Screen(r, null, Baleen, new Vector3(0.05f, 0.1f, 0.05f), true, 0.8f, 0.5f, 5, 1, 0.5f);
    }

    public static void Lamp(KitRecipe r)
    {
        KitParts.Arch(r, Rib, Vertebra, 0.1f, 0.8f, 0.15f, 0.08f, 0f, 0.15f, 1.3f, 0.07f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.45f, 1.42f, 0.15f), new Vector3(0.45f, 1f, 0.15f), 0.015f);
        r.Begin(KitPart.Tub, Vertebra);
        r.Add(SolidShape.Dome, Vertebra, new Vector3(0.45f, 0.95f, 0.15f), new Vector3(0.22f, 0.1f, 0.22f), Quaternion.Euler(180f, 0f, 0f));
    }

    public static void TryPot(KitRecipe r)
    {
        KitParts.Footing(r, Shingle, new Vector3(0.7f, 0f, 0.7f), 0.55f, 0.25f, 4, 9);
        KitParts.Tub(r, Vertebra, new Vector3(0.7f, 0.3f, 0.7f), 0.9f, 0.55f);
        KitParts.Beam(r, Rib, new Vector3(0.05f, 0.9f, 0.7f), new Vector3(1.35f, 0.9f, 0.7f), 0.06f);
    }

    public static void Stall(KitRecipe r)
    {
        r.Bones = BoneForm.AlongY;
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0.2f, 0f, 0.2f), new Vector3(0.6f, 0.8f, 0.7f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(1.6f, 0f, 0.2f), new Vector3(2f, 0.8f, 0.7f));
        r.Bones = BoneForm.Plain;
        KitBuildings.Slab(r, KitPart.Plank, Rib, new Vector3(0.1f, 0.8f, 0.15f), new Vector3(2.1f, 0.88f, 0.8f));
        r.Bones = BoneForm.Fitted;
        KitParts.Arch(r, Rib, null, 0.1f, 2.1f, 1.2f, 0.1f, 0f, 0f, 2.1f, 0.1f, true, 3);
        KitParts.Panel(r, Kelp, new Vector3(0f, 2.05f, 0.1f), new Vector3(2.2f, 2.12f, 1.35f));
    }

    public static void JawGate(KitRecipe r) => KitParts.Arch(r, Rib, null, 0.3f, 2.7f, 0.3f, 0.3f, 0f, 0f, 3.2f, 0.25f);

    public static void Bollard(KitRecipe r)
    {
        KitParts.Post(r, Rib, new Vector3(0.2f, 0f, 0.2f), 0.8f, 0.16f);
        r.Begin(KitPart.Footing, Vertebra);
        r.Add(SolidShape.Round, Vertebra, new Vector3(0.2f, 0.92f, 0.2f), new Vector3(0.36f, 0.25f, 0.36f), Quaternion.identity);
    }

    public static void SignPiece(KitRecipe r)
    {
        KitParts.Arch(r, Rib, Vertebra, 0.1f, 1.2f, 0.15f, 0.1f, 0f, 0.2f, 1.6f, 0.09f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.45f, 1.7f, 0.15f), new Vector3(0.45f, 1.3f, 0.15f), 0.015f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.85f, 1.7f, 0.15f), new Vector3(0.85f, 1.3f, 0.15f), 0.015f);
        KitParts.Plank(r, Rib, new Vector3(0.3f, 1f, 0.12f), new Vector3(1f, 1.3f, 0.18f));
        r.Begin(KitPart.Panel, Rib);
        r.Add(SolidShape.Prism, Rib, new Vector3(0.65f, 1.96f, 0.15f), new Vector3(0.6f, 0.2f, 0.06f), Quaternion.identity);
    }

    public static void Censer(KitRecipe r)
    {
        foreach (var f in new[] { new Vector3(0.1f, 0f, 0.15f), new Vector3(0.9f, 0f, 0.15f), new Vector3(0.5f, 0f, 0.9f) })
            KitParts.Beam(r, Rib, f, new Vector3(0.5f, 1.9f, 0.4f), 0.07f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.5f, 1.85f, 0.4f), new Vector3(0.5f, 1.05f, 0.4f), 0.015f);
        r.Begin(KitPart.Tub, Vertebra);
        r.Add(SolidShape.Dome, Vertebra, new Vector3(0.5f, 0.95f, 0.4f), new Vector3(0.32f, 0.2f, 0.32f), Quaternion.Euler(180f, 0f, 0f));
        KitParts.Screen(r, null, Baleen, new Vector3(0.36f, 1.05f, 0.4f), true, 0.28f, 0.12f, 3, 1, 0.02f);
    }

    public static void HarpoonRack(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0f, 0f, 0.1f), new Vector3(0.35f, 0.45f, 0.5f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(1.45f, 0f, 0.1f), new Vector3(1.8f, 0.45f, 0.5f));
        KitParts.Beam(r, Rib, new Vector3(0.15f, 1.1f, 0.3f), new Vector3(1.65f, 1.1f, 0.3f), 0.08f);
        KitParts.Post(r, Rib, new Vector3(0.17f, 0.45f, 0.3f), 0.7f, 0.08f);
        KitParts.Post(r, Rib, new Vector3(1.63f, 0.45f, 0.3f), 0.7f, 0.08f);
        foreach (float x in new[] { 0.5f, 0.77f, 1.03f, 1.3f })
        {
            KitParts.Beam(r, Rib, new Vector3(x, 0f, 0.5f), new Vector3(x, 2.3f, 0.3f), 0.035f);
            r.Begin(KitPart.Post, Rib);
            r.Add(SolidShape.Pyramid, Rib, new Vector3(x, 2.4f, 0.29f), new Vector3(0.07f, 0.22f, 0.03f), Quaternion.identity);
        }
    }
}
