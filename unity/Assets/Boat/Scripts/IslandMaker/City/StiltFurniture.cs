using UnityEngine;
using static StiltParts;

// The stilt city's furniture and what stands along its water (StiltKit).
public static class StiltFurniture
{
    const float DeckHeight = 2.2f;

    internal static void Stool(KitRecipe r)
    {
        KitParts.Arch(r, Mangrove, null, 0.05f, 0.55f, 0.3f, 0.06f, 0f, 0f, 0.36f, 0.06f);
        KitParts.Arch(r, Mangrove, null, 0.05f, 0.55f, 0.3f, 0.06f, 0f, 0f, 0.36f, 0.06f, false);
        r.Begin(KitPart.Plank, Mangrove);
        r.Add(SolidShape.Round, Mangrove, new Vector3(0.3f, 0.41f, 0.3f), new Vector3(0.36f, 0.06f, 0.36f), Quaternion.identity);
        r.Rest(new Vector3(0.3f, 0.44f, 0.3f), 180f, false);
    }

    internal static void Bed(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Floor, Nipa, new Vector3(0.1f, 0f, 0.2f), new Vector3(2.1f, 0.06f, 1.4f));
        KitBuildings.Slab(r, KitPart.Floor, Nipa, new Vector3(0.1f, 0f, 1.4f), new Vector3(2.1f, 0.14f, 1.55f));
        r.Begin(KitPart.Panel, Tannin);
        r.Add(SolidShape.Cone, Tannin, new Vector3(1.1f, 0.95f, 0.8f), new Vector3(2.1f, 1.9f, 1.5f), Quaternion.identity);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(1.1f, 1.9f, 0.8f), new Vector3(1.1f, 2.3f, 0.8f), 0.015f);
        r.Rest(new Vector3(1.1f, 0.06f, 0.8f), 90f, true);
    }

    internal static void Table(KitRecipe r)
    {
        KitParts.Decking(r, Black, new Vector3(0f, 0.28f, 0f), 1.2f, 0.8f, 0.05f, 0.2f, true);
        KitBuildings.Slab(r, KitPart.Panel, Black, new Vector3(0.1f, 0f, 0.05f), new Vector3(0.16f, 0.28f, 0.75f));
        KitBuildings.Slab(r, KitPart.Panel, Black, new Vector3(1.04f, 0f, 0.05f), new Vector3(1.1f, 0.28f, 0.75f));
    }

    internal static void HungShelf(KitRecipe r)
    {
        KitParts.Post(r, Mangrove, new Vector3(0.06f, 0f, 0.25f), 2f, 0.1f);
        KitParts.Post(r, Mangrove, new Vector3(1.14f, 0f, 0.25f), 2f, 0.1f);
        KitParts.Beam(r, Mangrove, new Vector3(0.02f, 1.95f, 0.25f), new Vector3(1.18f, 1.95f, 0.25f), 0.08f);
        foreach (float x in new[] { 0.25f, 0.95f })
            foreach (float z in new[] { 0.1f, 0.4f })
                KitParts.Beam(r, CityLooks.Rope, new Vector3(x, 1.92f, 0.25f), new Vector3(x, 1.2f, z), 0.015f);
        KitParts.Plank(r, Black, new Vector3(0.2f, 1.15f, 0.05f), new Vector3(1f, 1.2f, 0.45f));
        r.Begin(KitPart.Tub, Nipa);
        r.Add(SolidShape.Dome, Nipa, new Vector3(0.45f, 1.35f, 0.25f), new Vector3(0.3f, 0.3f, 0.3f), Quaternion.identity);
        KitParts.Panel(r, Tannin, new Vector3(0.65f, 1.2f, 0.12f), new Vector3(0.95f, 1.4f, 0.38f));
    }

    internal static void Candle(KitRecipe r)
    {
        KitParts.Post(r, Mangrove, new Vector3(0.15f, 0f, 0.15f), 0.9f, 0.05f);
        r.Begin(KitPart.Tub, Shell);
        r.Add(SolidShape.Dome, Shell, new Vector3(0.15f, 0.95f, 0.15f), new Vector3(0.22f, 0.1f, 0.22f), Quaternion.Euler(180f, 0f, 0f));
        KitParts.Post(r, Wax, new Vector3(0.15f, 0.95f, 0.15f), 0.18f, 0.05f);
    }

    internal static void Hearth(KitRecipe r)
    {
        KitBuildings.Legs(r, Mangrove, 0.1f, 0.1f, 0.8f, 0.8f, 0.3f, 0.08f);
        KitParts.Wall(r, Black, null, null, new Vector3(0.02f, 0.3f, 0.02f), true, 0.88f, 0.2f, 0.88f, 0f);
        KitBuildings.Slab(r, KitPart.Floor, Mud, new Vector3(0.06f, 0.5f, 0.06f), new Vector3(0.86f, 0.56f, 0.86f));
        KitParts.Footing(r, Shell, new Vector3(0.46f, 0.56f, 0.46f), 0.2f, 0.1f, 8, 5);
        KitParts.Post(r, Mangrove, new Vector3(1.1f, 0f, 0.46f), 1.8f, 0.09f);
        KitParts.Beam(r, Mangrove, new Vector3(1.1f, 1.7f, 0.46f), new Vector3(0.4f, 1.7f, 0.46f), 0.05f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.46f, 1.68f, 0.46f), new Vector3(0.46f, 1.05f, 0.46f), 0.015f);
        r.Begin(KitPart.Tub, Mud);
        r.Add(SolidShape.Dome, Mud, new Vector3(0.46f, 0.92f, 0.46f), new Vector3(0.3f, 0.2f, 0.3f), Quaternion.Euler(180f, 0f, 0f));
    }

    internal static void CanoeStall(KitRecipe r)
    {
        Dugout(r);
        KitParts.Plank(r, Black, new Vector3(1.5f, 0.5f, 0.14f), new Vector3(2.4f, 0.54f, 1.06f));
        var g = new Grown(r) { shown = GrownShown.Whole };
        for (int k = 0; k < 4; k++)
        {
            var at = new Vector3(k < 2 ? 0.95f + 0.4f * k : 2.6f + 0.42f * (k - 2), 0.16f, 0.6f);
            float own = Seeded.Unit(r.seed, k, 5201);
            if (own < 0.4f) SmallThings.Basket(g, at, 0.4f, 0.3f, Nipa, Mangrove, k % 2 == 0 ? CityLooks.Leaf : CityLooks.Saffron);
            else if (own < 0.7f) SmallThings.Jar(g, at, 0.34f, 0.42f, Shell, Mangrove);
            else SmallThings.Sack(g, at, 0.42f, 0.36f, 0.4f, CityLooks.Cloth, CityLooks.HempCord, 40f * own, k);
        }
        SmallThings.Basket(g, new Vector3(1.75f, 0.54f, 0.45f), 0.36f, 0.16f, Nipa, Mangrove, CityLooks.Saffron);
        SmallThings.Basket(g, new Vector3(2.15f, 0.54f, 0.72f), 0.38f, 0.16f, Nipa, Mangrove, CityLooks.Leaf);
    }

    internal static void Dugout(KitRecipe r)
    {
        StiltParts.Canoe(r, new Vector3(2f, 0.02f, 0.6f), 90f, 3.7f, r.seed % 9, true, Black, r.seed % 3 != 0, 0f, 1.12f);
        KitParts.Post(r, Mangrove, new Vector3(0.1f, 0f, 0.12f), 1.1f, 0.1f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.12f, 0.9f, 0.14f), new Vector3(0.3f, 0.66f, 0.55f), 0.02f);
    }

    internal static void MooringPost(KitRecipe r)
    {
        KitParts.Post(r, Mangrove, new Vector3(0.3f, 0f, 0.3f), 1.6f, 0.2f);
        KitParts.Beam(r, Mangrove, new Vector3(0.3f, 1.5f, 0.3f), new Vector3(0.55f, 1.5f, 0.3f), 0.05f);
        r.Begin(KitPart.Tub, Shell);
        r.Add(SolidShape.Cone, Shell, new Vector3(0.5f, 1.3f, 0.3f), new Vector3(0.16f, 0.25f, 0.16f), Quaternion.Euler(180f, 0f, 0f));
    }

    internal static void Barrel(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Black, new Vector3(0.1f, 0f, 0.1f), new Vector3(0.8f, 0.3f, 0.7f));
        KitParts.Tub(r, Mangrove, new Vector3(0.45f, 0.3f, 0.4f), 0.6f, 0.8f);
        KitParts.Post(r, Mangrove, new Vector3(0.92f, 0f, 0.4f), 2.1f, 0.07f);
        KitParts.Beam(r, Nipa, new Vector3(0.92f, 2.1f, 0.4f), new Vector3(0.5f, 1.2f, 0.4f), 0.1f, false);
    }

    internal static void SignPiece(KitRecipe r)
    {
        KitParts.Post(r, Mangrove, new Vector3(0.1f, 0f, 0.2f), 2.1f, 0.1f);
        KitParts.Post(r, Mangrove, new Vector3(1.3f, 0f, 0.2f), 2.1f, 0.1f);
        KitParts.Beam(r, Mangrove, new Vector3(0.05f, 2.05f, 0.2f), new Vector3(1.35f, 2.05f, 0.2f), 0.07f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.4f, 2.02f, 0.2f), new Vector3(0.4f, 1.75f, 0.2f), 0.015f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(1f, 2.02f, 0.2f), new Vector3(1f, 1.75f, 0.2f), 0.015f);
        KitParts.Plank(r, Black, new Vector3(0.3f, 1.4f, 0.17f), new Vector3(1.1f, 1.75f, 0.23f));
        KitParts.Panel(r, Shell, new Vector3(0.4f, 1.5f, 0.15f), new Vector3(1f, 1.65f, 0.17f));
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.7f, 1.4f, 0.2f), new Vector3(0.7f, 1.2f, 0.2f), 0.015f);
        r.Begin(KitPart.Panel, Tannin);
        r.Add(SolidShape.Dome, Tannin, new Vector3(0.7f, 1.1f, 0.2f), new Vector3(0.4f, 0.16f, 0.3f), Quaternion.identity);
    }

    internal static void TideStair(KitRecipe r)
    {
        KitParts.Stair(r, Black, null, new Vector3(0.15f, 0f, 0.1f), 0.9f, 1.3f, 0f, 1.1f, true);
        KitParts.Decking(r, Black, new Vector3(0.1f, 1.05f, 1.4f), 1f, 0.6f, 0.06f, 0.2f, true);
        KitParts.Stair(r, Black, null, new Vector3(0.15f, 1.1f, 2f), 0.9f, 0.95f, 1.1f, DeckHeight, true);
        foreach (var p in new[] { new Vector3(0.1f, 0f, 1.45f), new Vector3(1.1f, 0f, 1.45f), new Vector3(0.1f, 0f, 1.95f), new Vector3(1.1f, 0f, 1.95f) })
            KitParts.Post(r, Mangrove, p, 1.1f, 0.1f);
        KitParts.Post(r, Mangrove, new Vector3(1.1f, 0f, 0.15f), 1.6f, 0.14f);
        foreach (float y in new[] { 0.3f, 0.7f, 1.1f, 1.5f })
            KitParts.Panel(r, Shell, new Vector3(1.02f, y, 0.07f), new Vector3(1.18f, y + 0.05f, 0.23f));
    }

    internal static void CrabPot(KitRecipe r)
    {
        KitParts.Post(r, Mangrove, new Vector3(0.07f, 0f, 0.25f), 1.3f, 0.12f);
        KitParts.Post(r, Mangrove, new Vector3(1.33f, 0f, 0.25f), 1.3f, 0.12f);
        KitParts.Beam(r, Mangrove, new Vector3(0.02f, 1.25f, 0.25f), new Vector3(1.38f, 1.25f, 0.25f), 0.08f);
        foreach (float x in new[] { 0.4f, 0.7f, 1f })
        {
            KitParts.Beam(r, CityLooks.Rope, new Vector3(x, 1.22f, 0.25f), new Vector3(x, 0.45f, 0.25f), 0.015f, false);
            KitParts.Tub(r, Nipa, new Vector3(x, 0.2f, 0.25f), 0.26f, 0.25f);
        }
    }

    internal static void HiveLog(KitRecipe r)
    {
        KitParts.Post(r, Mangrove, new Vector3(0.1f, 0f, 0.3f), 2.2f, 0.12f);
        KitParts.Beam(r, Mangrove, new Vector3(0.1f, 2.1f, 0.3f), new Vector3(1.35f, 2.1f, 0.3f), 0.07f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.45f, 2.07f, 0.3f), new Vector3(0.45f, 1.75f, 0.3f), 0.015f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(1.15f, 2.07f, 0.3f), new Vector3(1.15f, 1.75f, 0.3f), 0.015f);
        r.Begin(KitPart.Tub, Mangrove);
        r.Add(SolidShape.Round, Mangrove, new Vector3(0.8f, 1.55f, 0.3f), new Vector3(0.4f, 1f, 0.4f), Quaternion.Euler(0f, 0f, 90f));
        r.Begin(KitPart.Plank, Wax);
        r.Add(SolidShape.Round, Wax, new Vector3(1.32f, 1.55f, 0.3f), new Vector3(0.38f, 0.04f, 0.38f), Quaternion.Euler(0f, 0f, 90f));
    }
}
