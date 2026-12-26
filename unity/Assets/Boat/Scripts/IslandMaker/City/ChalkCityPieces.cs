using UnityEngine;
using static ChalkCityParts;

// The chalk city's furniture and what stands in its streets and works: settles, box beds, tables, chests, cressets, hearths, stalls, the well-head, washing lines, handcarts, boats drawn up, looms, presses, shelves and signs.
public static class ChalkCityPieces
{
    public static void Settle(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.05f, 0.42f, 0.05f), new Vector3(1.55f, 0.47f, 0.5f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0.05f, 0f, 0.48f), new Vector3(1.55f, 1.4f, 0.55f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0f, 0f, 0.05f), new Vector3(0.06f, 0.75f, 0.55f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(1.54f, 0f, 0.05f), new Vector3(1.6f, 0.75f, 0.55f));
        r.Rest(new Vector3(0.8f, 0.47f, 0.3f), 180f, false, 2);
    }

    public static void BoxBed(KitRecipe r)
    {
        const float high = 1.9f;
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0f, 0f, 1.24f), new Vector3(2.1f, high, 1.3f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0f, 0f, 0f), new Vector3(0.06f, high, 1.24f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(2.04f, 0f, 0f), new Vector3(2.1f, high, 1.24f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0f, high - 0.06f, 0f), new Vector3(2.1f, high, 1.24f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0.06f, 0f, 0f), new Vector3(2.04f, 0.5f, 0.06f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0.06f, 0.5f, 0f), new Vector3(0.55f, high - 0.06f, 0.06f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(1.55f, 0.5f, 0f), new Vector3(2.04f, high - 0.06f, 0.06f));
        KitBuildings.Slab(r, KitPart.Floor, Straw, new Vector3(0.06f, 0.15f, 0.06f), new Vector3(2.04f, 0.45f, 1.24f));
        KitBuildings.Slab(r, KitPart.Panel, Wool, new Vector3(0.5f, 0.45f, 0.06f), new Vector3(2.04f, 0.5f, 1.24f));
        r.Rest(new Vector3(1.05f, 0.5f, 0.65f), 90f, true);
    }

    public static void Table(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0f, 0.72f, 0f), new Vector3(2f, 0.78f, 0.8f));
        foreach (float x in new[] { 0.3f, 1.7f })
        {
            KitParts.Beam(r, Ash, new Vector3(x, 0f, 0.1f), new Vector3(x, 0.72f, 0.4f), 0.06f);
            KitParts.Beam(r, Ash, new Vector3(x, 0f, 0.7f), new Vector3(x, 0.72f, 0.4f), 0.06f);
        }
    }

    public static void Chest(KitRecipe r)
    {
        foreach (float x in new[] { 0.04f, 0.88f })
            foreach (float z in new[] { 0.04f, 0.38f })
                KitBuildings.Slab(r, KitPart.Post, Oak, new Vector3(x, 0f, z), new Vector3(x + 0.08f, 0.9f, z + 0.08f));
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.06f, 0.38f, 0.06f), new Vector3(0.94f, 0.82f, 0.44f));
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0f, 0.9f, 0f), new Vector3(1f, 0.95f, 0.5f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.02f, 0f, 0.02f), new Vector3(0.14f, 0.06f, 0.14f));
    }

    public static void Cresset(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.02f, 0f, 0.02f), new Vector3(0.38f, 0.12f, 0.38f));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(0.06f, 0.12f, 0.06f), new Vector3(0.34f, 0.95f, 0.34f));
        r.Begin(KitPart.Tub, Chalk);
        foreach (float x in new[] { 0.13f, 0.27f })
            foreach (float z in new[] { 0.13f, 0.27f })
                r.Add(SolidShape.Dome, Chalk, new Vector3(x, 0.98f, z), new Vector3(0.11f, 0.06f, 0.11f), Quaternion.Euler(180f, 0f, 0f));
    }

    public static void Hearth(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Floor, Sarsen, new Vector3(0f, 0f, 0f), new Vector3(1.8f, 0.08f, 0.9f));
        KitParts.Wall(r, Flint, null, null, new Vector3(0.1f, 0f, 0.75f), true, 1.6f, 1.8f, 0.25f, 0f);
        KitParts.Beam(r, Oak, new Vector3(0f, 1.3f, 0.5f), new Vector3(1.8f, 1.3f, 0.5f), 0.2f, false);
        KitParts.Footing(r, Sarsen, new Vector3(0.9f, 0.08f, 0.45f), 0.3f, 0.14f, 3, 5);
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.3f, 0.08f, 0.4f), new Vector3(0.42f, 0.6f, 0.5f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(1.38f, 0.08f, 0.4f), new Vector3(1.5f, 0.6f, 0.5f));
        KitParts.Beam(r, Ash, new Vector3(0.25f, 0.62f, 0.45f), new Vector3(1.55f, 0.62f, 0.45f), 0.04f);
    }

    public static void Stall(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.1f, 0.8f, 0.1f), new Vector3(2.3f, 0.86f, 0.9f));
        foreach (float x in new[] { 0.3f, 2.1f })
        {
            KitParts.Beam(r, Ash, new Vector3(x, 0f, 0.2f), new Vector3(x, 0.8f, 0.5f), 0.06f);
            KitParts.Beam(r, Ash, new Vector3(x, 0f, 0.8f), new Vector3(x, 0.8f, 0.5f), 0.06f);
        }
        KitParts.Post(r, Ash, new Vector3(0.1f, 0f, 1.25f), 2.2f, 0.07f);
        KitParts.Post(r, Ash, new Vector3(2.3f, 0f, 1.25f), 2.2f, 0.07f);
        KitParts.Post(r, Ash, new Vector3(0.1f, 0f, 0.05f), 1.9f, 0.07f);
        KitParts.Post(r, Ash, new Vector3(2.3f, 0f, 0.05f), 1.9f, 0.07f);
        r.Begin(KitPart.Panel, Wool);
        r.Add(SolidShape.Box, Wool, new Vector3(1.2f, 2.05f, 0.65f), new Vector3(2.35f, 0.03f, 1.3f), Quaternion.Euler(-13f, 0f, 0f));
    }

    public static void WellHead(KitRecipe r)
    {
        KitParts.Footing(r, Sarsen, new Vector3(0.9f, 0f, 0.9f), 0.65f, 0.4f, 5, 8);
        KitParts.Post(r, Oak, new Vector3(0.15f, 0f, 0.9f), 1.6f, 0.15f);
        KitParts.Post(r, Oak, new Vector3(1.65f, 0f, 0.9f), 1.6f, 0.15f);
        KitParts.Beam(r, Oak, new Vector3(0.1f, 1.3f, 0.9f), new Vector3(1.7f, 1.3f, 0.9f), 0.16f);
        KitParts.Lashing(r, new Vector3(0.9f, 1.3f, 0.9f), 0.17f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.9f, 0.3f, 0.9f), new Vector3(0.9f, 1.25f, 0.9f), 0.02f);
    }

    public static void WaterButt(KitRecipe r)
    {
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(0.4f, 0f, 0.4f), 0.7f, 0.95f);
        KitParts.Lashing(r, new Vector3(0.4f, 0.2f, 0.4f), 0.72f);
        KitParts.Lashing(r, new Vector3(0.4f, 0.75f, 0.4f), 0.72f);
    }

    public static void WashingLine(KitRecipe r)
    {
        KitParts.Post(r, Ash, new Vector3(0.1f, 0f, 0.1f), 1.9f, 0.08f);
        KitParts.Post(r, Ash, new Vector3(3.9f, 0f, 0.1f), 1.9f, 0.08f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.1f, 1.8f, 0.1f), new Vector3(3.9f, 1.8f, 0.1f), 0.02f);
        KitParts.Panel(r, Wool, new Vector3(0.5f, 1.05f, 0.08f), new Vector3(1.3f, 1.79f, 0.12f));
        KitParts.Panel(r, CityLooks.Cloth, new Vector3(1.6f, 1.25f, 0.08f), new Vector3(2.3f, 1.79f, 0.12f));
        KitParts.Panel(r, Wool, new Vector3(2.7f, 1.15f, 0.08f), new Vector3(3.5f, 1.79f, 0.12f));
    }

    public static void WorksShed(KitRecipe r)
    {
        const float high = 1.9f;
        foreach (float x in new[] { 0.1f, 2.9f })
            KitParts.Post(r, Oak, new Vector3(x, 0f, 0.1f), high, 0.14f);
        KitParts.Panel(r, Oak, new Vector3(0.05f, 0f, 2.3f), new Vector3(2.95f, high, 2.4f));
        KitParts.Panel(r, Oak, new Vector3(0.05f, 0f, 0.6f), new Vector3(0.15f, high, 2.3f));
        KitParts.Panel(r, Oak, new Vector3(2.85f, 0f, 0.6f), new Vector3(2.95f, high, 2.3f));
        KitParts.Beam(r, Oak, new Vector3(0.05f, high - 0.08f, 0.1f), new Vector3(2.95f, high - 0.08f, 0.1f), 0.14f, false);
        KitParts.Pitch(r, RoofStraw, new Vector3(1.5f, high, 1.25f), 3f, 2.5f, 0.8f, false);
        r.Block(SolidShape.Box, Oak, new Vector3(0.05f, 0f, 0.1f), new Vector3(2.95f, high, 2.4f));
    }

    public static void Woodpile(KitRecipe r)
    {
        const float log = 0.24f;
        foreach (float x in new[] { 0.08f, 1.92f })
            KitParts.Post(r, Oak, new Vector3(x, 0f, 0.4f), 1.2f, 0.1f);
        for (int row = 0; row < 4; row++)
        {
            float y = log * 0.5f + row * log * 0.9f;
            for (int i = 0; i < 3 - row / 2; i++)
                KitParts.Beam(r, Ash, new Vector3(0.15f, y, 0.13f + i * 0.22f + row % 2 * 0.1f), new Vector3(1.85f, y, 0.13f + i * 0.22f + row % 2 * 0.1f), log);
        }
    }

    public static void Handcart(KitRecipe r)
    {
        KitParts.Plank(r, Oak, new Vector3(0.15f, 0.5f, 0.1f), new Vector3(1.05f, 0.56f, 1.5f));
        KitParts.Panel(r, Oak, new Vector3(0.15f, 0.56f, 0.1f), new Vector3(0.2f, 0.85f, 1.5f));
        KitParts.Panel(r, Oak, new Vector3(1f, 0.56f, 0.1f), new Vector3(1.05f, 0.85f, 1.5f));
        KitParts.Panel(r, Oak, new Vector3(0.2f, 0.56f, 0.1f), new Vector3(1f, 0.85f, 0.15f));
        foreach (float x in new[] { 0.04f, 1.16f })
            KitParts.Beam(r, Oak, new Vector3(x - 0.04f, 0.4f, 0.8f), new Vector3(x + 0.04f, 0.4f, 0.8f), 0.8f);
        KitParts.Beam(r, Ash, new Vector3(0f, 0.4f, 0.8f), new Vector3(1.2f, 0.4f, 0.8f), 0.06f);
        foreach (float x in new[] { 0.3f, 0.9f })
            KitParts.Beam(r, Ash, new Vector3(x, 0.52f, 1.4f), new Vector3(x, 0.3f, 2.15f), 0.06f);
        KitParts.Post(r, Ash, new Vector3(0.6f, 0f, 1.45f), 0.5f, 0.06f);
    }

    public static void FishRack(KitRecipe r)
    {
        foreach (float x in new[] { 0.1f, 1.5f, 2.9f })
            KitParts.Post(r, Ash, new Vector3(x, 0f, 0.5f), 1.8f, 0.1f);
        foreach (float y in new[] { 1.2f, 1.7f })
            KitParts.Beam(r, Ash, new Vector3(0.05f, y, 0.5f), new Vector3(2.95f, y, 0.5f), 0.06f);
        for (int i = 0; i < 10; i++)
        {
            float x = 0.3f + i * 0.27f, y = i % 2 == 0 ? 1.7f : 1.2f;
            KitParts.Panel(r, Sarsen, new Vector3(x - 0.06f, y - 0.42f, 0.47f), new Vector3(x + 0.06f, y - 0.04f, 0.53f));
        }
    }

    public static void NetPoles(KitRecipe r)
    {
        foreach (float x in new[] { 0.1f, 2.4f })
            KitParts.Post(r, Ash, new Vector3(x, 0f, 0.25f), 2f, 0.1f);
        KitParts.Beam(r, Ash, new Vector3(0.05f, 1.95f, 0.25f), new Vector3(2.45f, 1.95f, 0.25f), 0.08f);
        KitParts.Screen(r, null, CityLooks.Rope, new Vector3(0.15f, 0.5f, 0.22f), true, 2.2f, 1.4f, 5, 3, 0.06f);
    }

    public static void BoatDrawnUp(KitRecipe r)
    {
        r.Begin(KitPart.Plank, CityLooks.Tarred);
        r.Add(SolidShape.Round, CityLooks.Tarred, new Vector3(0.7f, 0.3f, 2.25f), new Vector3(1.3f, 4.3f, 0.6f), Quaternion.Euler(90f, 0f, 0f));
        KitParts.Plank(r, CityLooks.WornPlank, new Vector3(0.25f, 0.58f, 0.6f), new Vector3(1.15f, 0.62f, 3.9f));
        KitParts.Plank(r, Oak, new Vector3(0.1f, 0.62f, 2.1f), new Vector3(1.3f, 0.7f, 2.4f));
        KitParts.Beam(r, Ash, new Vector3(0.4f, 0.72f, 1.2f), new Vector3(0.45f, 0.72f, 3.6f), 0.06f);
        KitParts.Beam(r, Ash, new Vector3(0.95f, 0.72f, 1.2f), new Vector3(1f, 0.72f, 3.6f), 0.06f);
    }

    public static void MountingBlock(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0f, 0f, 0f), new Vector3(1.4f, 0.45f, 0.6f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.8f, 0.45f, 0.1f), new Vector3(1.4f, 0.8f, 0.6f));
        r.Rest(new Vector3(0.4f, 0.45f, 0.3f), 180f, false);
    }

    public static void SignPiece(KitRecipe r) => KitBuildings.Sign(r, Oak, Chalk, Wool, new Vector3(0.1f, 1.2f, 0.15f), 1f, SolidShape.Dome, new Vector3(0.5f, 0.3f, 0.2f));

    public static void MakeLoom(KitRecipe r)
    {
        KitParts.Post(r, Oak, new Vector3(0.1f, 0f, 1.1f), 1.9f, 0.12f);
        KitParts.Post(r, Oak, new Vector3(1.7f, 0f, 1.1f), 1.9f, 0.12f);
        KitParts.Beam(r, Ash, new Vector3(0.1f, 1.8f, 1.1f), new Vector3(1.7f, 1.8f, 1.1f), 0.1f);
        KitParts.Beam(r, Ash, new Vector3(0.1f, 0.5f, 1.05f), new Vector3(1.7f, 0.5f, 1.05f), 0.1f);
        KitParts.Panel(r, CityLooks.Cloth, new Vector3(0.2f, 0.55f, 1.08f), new Vector3(1.6f, 1.75f, 1.1f));
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.4f, 0.42f, 0.25f), new Vector3(1.4f, 0.47f, 0.55f));
        KitBuildings.Legs(r, Oak, 0.5f, 0.3f, 1.3f, 0.5f, 0.42f, 0.05f);
        r.Rest(new Vector3(0.9f, 0.47f, 0.4f), 0f, false);
    }

    public static void MakePress(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Floor, Sarsen, new Vector3(0.1f, 0f, 0.3f), new Vector3(1.3f, 0.3f, 1.1f));
        KitParts.Post(r, Oak, new Vector3(0.15f, 0f, 0.6f), 2f, 0.2f);
        KitParts.Post(r, Oak, new Vector3(1.25f, 0f, 0.6f), 2f, 0.2f);
        KitParts.Beam(r, Oak, new Vector3(0.05f, 1.85f, 0.6f), new Vector3(1.35f, 1.85f, 0.6f), 0.28f, false);
        KitParts.Post(r, Oak, new Vector3(0.7f, 0.75f, 0.6f), 1.5f, 0.16f);
        KitParts.Beam(r, Ash, new Vector3(0.2f, 1.35f, 0.6f), new Vector3(1.2f, 1.35f, 0.6f), 0.05f);
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.35f, 0.65f, 0.3f), new Vector3(1.05f, 0.75f, 0.9f));
        KitBuildings.Slab(r, KitPart.Panel, Straw, new Vector3(0.38f, 0.3f, 0.33f), new Vector3(1.02f, 0.65f, 0.87f));
        KitParts.Tub(r, Oak, new Vector3(0.7f, 0f, 0.16f), 0.28f, 0.25f);
    }

    public static void MakeShelves(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(0f, 0f, 0f), new Vector3(0.2f, 1.8f, 0.5f));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(1.4f, 0f, 0f), new Vector3(1.6f, 1.8f, 0.5f));
        for (int k = 0; k < 4; k++)
        {
            float y = 0.3f + k * 0.45f;
            KitParts.Plank(r, Oak, new Vector3(0.2f, y, 0f), new Vector3(1.4f, y + 0.04f, 0.5f));
            KitParts.Tub(r, Oak, new Vector3(0.5f, y + 0.04f, 0.25f), 0.35f, 0.15f);
            KitParts.Tub(r, Oak, new Vector3(1.05f, y + 0.04f, 0.25f), 0.35f, 0.15f);
        }
    }

    public static void WoolPress(KitRecipe r)
    {
        KitParts.Screen(r, Oak, Oak, new Vector3(0.1f, 0f, 0.15f), true, 0.8f, 0.9f, 4, 1, 0.06f);
        KitParts.Screen(r, Oak, Oak, new Vector3(0.1f, 0f, 0.75f), true, 0.8f, 0.9f, 4, 1, 0.06f);
        KitParts.Screen(r, Oak, Oak, new Vector3(0.1f, 0f, 0.15f), false, 0.66f, 0.9f, 3, 1, 0.06f);
        KitParts.Screen(r, Oak, Oak, new Vector3(0.84f, 0f, 0.15f), false, 0.66f, 0.9f, 3, 1, 0.06f);
        KitBuildings.Slab(r, KitPart.Panel, Wool, new Vector3(0.18f, 0f, 0.23f), new Vector3(0.82f, 0.6f, 0.73f));
        KitParts.Post(r, Oak, new Vector3(0.1f, 0f, 0.48f), 1.5f, 0.2f);
        KitParts.Beam(r, Oak, new Vector3(0.1f, 1.35f, 0.48f), new Vector3(2.4f, 0.95f, 0.48f), 0.14f, false);
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.2f, 1.02f, 0.28f), new Vector3(0.8f, 1.1f, 0.68f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(2.2f, 0.55f, 0.33f), new Vector3(2.55f, 0.85f, 0.63f));
    }

    public static void HurdleFold(KitRecipe r)
    {
        const float s = 2.1f, high = 1f;
        KitParts.Screen(r, Ash, Ash, new Vector3(0.05f, 0f, 0.05f), true, s, high, 6, 2, 0.06f);
        KitParts.Screen(r, Ash, Ash, new Vector3(0.05f, 0f, s - 0.01f), true, s, high, 6, 2, 0.06f);
        KitParts.Screen(r, Ash, Ash, new Vector3(0.05f, 0f, 0.11f), false, s - 0.12f, high, 6, 2, 0.06f);
        KitParts.Screen(r, Ash, Ash, new Vector3(s - 0.01f, 0f, 0.11f), false, s * 0.5f, high, 3, 2, 0.06f);
        foreach (var p in new[] { new Vector3(0.08f, 0f, 0.08f), new Vector3(s, 0f, 0.08f), new Vector3(0.08f, 0f, s + 0.02f), new Vector3(s, 0f, s + 0.02f) })
            KitParts.Post(r, Oak, p, high + 0.2f, 0.08f);
        KitParts.Lashing(r, new Vector3(s, high * 0.7f, 0.08f), 0.08f);
    }

    public static void CressetPost(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.2f, 0f, 0.1f), new Vector3(0.6f, 0.12f, 0.5f));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(0.26f, 0.12f, 0.16f), new Vector3(0.54f, 0.85f, 0.44f));
        r.Begin(KitPart.Tub, Chalk);
        foreach (float x in new[] { 0.33f, 0.47f })
            foreach (float z in new[] { 0.23f, 0.37f })
                r.Add(SolidShape.Dome, Chalk, new Vector3(x, 0.88f, z), new Vector3(0.11f, 0.06f, 0.11f), Quaternion.Euler(180f, 0f, 0f));
        foreach (float x in new[] { 0.06f, 0.74f })
            KitParts.Post(r, Oak, new Vector3(x, 0f, 0.3f), 1.75f, 0.09f);
        KitParts.Beam(r, Oak, new Vector3(0.02f, 1.7f, 0.3f), new Vector3(0.78f, 1.7f, 0.3f), 0.1f, false);
        KitParts.Pitch(r, RoofStraw, new Vector3(0.4f, 1.74f, 0.3f), 0.78f, 0.58f, 0.3f, false);
    }

    public static void SarsenBench(KitRecipe r)
    {
        foreach (float x in new[] { 0.1f, 1.18f })
            KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(x, 0f, 0.04f), new Vector3(x + 0.32f, 0.38f, 0.41f));
        KitParts.Plank(r, Oak, new Vector3(0f, 0.38f, 0.02f), new Vector3(1.6f, 0.45f, 0.43f));
        r.Rest(new Vector3(0.8f, 0.45f, 0.22f), 180f, false, 2);
    }

    public static void OakForm(KitRecipe r)
    {
        KitParts.Plank(r, Oak, new Vector3(0f, 0.42f, 0.05f), new Vector3(1.6f, 0.47f, 0.35f));
        KitBuildings.Legs(r, Ash, 0.15f, 0.1f, 1.45f, 0.3f, 0.42f, 0.05f);
        r.Rest(new Vector3(0.8f, 0.47f, 0.2f), 180f, false, 2);
    }

    public static void FireRing(KitRecipe r)
    {
        KitParts.RoundFloor(r, Sarsen, new Vector3(0.5f, 0f, 0.5f), 0.34f, 0.06f);
        KitParts.Footing(r, Flint, new Vector3(0.5f, 0f, 0.5f), 0.4f, 0.16f, 3, 9);
        KitParts.Beam(r, Ash, new Vector3(0.25f, 0.12f, 0.35f), new Vector3(0.75f, 0.12f, 0.65f), 0.08f);
        KitParts.Beam(r, Ash, new Vector3(0.25f, 0.16f, 0.65f), new Vector3(0.75f, 0.16f, 0.35f), 0.08f);
    }

    public static void SarsenTrough(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0f, 0f, 0f), new Vector3(1.6f, 0.15f, 0.6f));
        KitBuildings.Slab(r, KitPart.Wall, Sarsen, new Vector3(0f, 0.15f, 0f), new Vector3(1.6f, 0.58f, 0.1f));
        KitBuildings.Slab(r, KitPart.Wall, Sarsen, new Vector3(0f, 0.15f, 0.5f), new Vector3(1.6f, 0.6f, 0.6f));
        KitBuildings.Slab(r, KitPart.Wall, Sarsen, new Vector3(0f, 0.15f, 0.1f), new Vector3(0.12f, 0.56f, 0.5f));
        KitBuildings.Slab(r, KitPart.Wall, Sarsen, new Vector3(1.48f, 0.15f, 0.1f), new Vector3(1.6f, 0.6f, 0.5f));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(0.12f, 0.15f, 0.1f), new Vector3(1.48f, 0.48f, 0.5f));
    }

    public static void OakBollard(KitRecipe r)
    {
        KitParts.Post(r, Oak, new Vector3(0.2f, 0f, 0.2f), 0.72f, 0.3f);
        KitParts.Lashing(r, new Vector3(0.2f, 0.5f, 0.2f), 0.3f);
        r.Begin(KitPart.Tub, CityLooks.Tarred);
        r.Add(SolidShape.Dome, CityLooks.Tarred, new Vector3(0.2f, 0.75f, 0.2f), new Vector3(0.32f, 0.1f, 0.32f), Quaternion.identity);
    }

    public static void StandingSarsen(KitRecipe r)
    {
        r.Begin(KitPart.Footing, Sarsen);
        r.Add(SolidShape.Box, Sarsen, new Vector3(0.72f, 1.55f, 0.45f), new Vector3(1.05f, 3.1f, 0.7f), Quaternion.Euler(2f, 7f, -3f));
        r.Add(SolidShape.Dome, Sarsen, new Vector3(0.74f, 3.05f, 0.45f), new Vector3(1f, 0.9f, 0.66f), Quaternion.Euler(0f, 7f, -4f));
        r.Add(SolidShape.Box, Sarsen, new Vector3(0.42f, 0.9f, 0.5f), new Vector3(0.45f, 1.8f, 0.6f), Quaternion.Euler(0f, 15f, 6f));
        KitParts.Footing(r, Chalk, new Vector3(0.7f, 0f, 0.45f), 0.28f, 0.2f, 11, 6);
    }
}
