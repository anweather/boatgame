using UnityEngine;
using static HulkCityHulls;

// The city of lashed hulks' furniture and what stands on its decks and boardwalks: berths, sea chests, coils, the capstan table, lanterns, net racks, the hatch stall, the galley stove, thwart benches, water casks, signs, the bilge pump and the fender bitts.
public static class HulkCityPieces
{
    public static void Boardwalk(KitRecipe r)
    {
        float y = Longship.depth + 0.6f;
        KitParts.Bridge(r, Worn, Rope, Tar, 0.2f, r.frontage - 0.2f, 0.2f, r.depth - 0.4f, y, 0.05f, 0.06f);
        r.hinge = new KitHinge(new Vector3(0.3f, y, r.depth * 0.5f), Vector3.forward, new Vector3(r.frontage - 0.3f, y, r.depth * 0.5f));
        r.Block(SolidShape.Box, Worn, new Vector3(0.2f, y - 0.1f, 0.2f), new Vector3(r.frontage - 0.2f, y, r.depth - 0.2f));
    }

    public static KitRecipe Span(float frontage, float depth, float high)
    {
        const float thick = 0.08f, float_ = 0.55f;
        float plank = CityFloors.On ? 0.32f : 1.5f;
        var r = KitRecipe.Made(HulkKit.Id, "boardwalk", frontage, depth);
        int planks = Mathf.Max(1, Mathf.RoundToInt(frontage / plank));
        float each = frontage / planks;
        r.Begin(KitPart.Decking, Worn);
        int seed = CityFloors.On ? Mathf.RoundToInt(frontage * 37f + high * 113f) : 0;
        for (int k = 0; k < planks; k++)
        {
            float U(int j) => seed == 0 ? 0f : Seeded.Unit(seed, k, j);
            r.Box(seed == 0 ? Worn : HulkDecks.Toned(U(3)), new Vector3(k * each + 0.02f, high - thick, -0.09f * U(1)), new Vector3((k + 1) * each - 0.02f, high - 0.012f * U(4), depth + 0.09f * U(2)));
        }
        r.Begin(KitPart.Beam, Worn);
        foreach (float z in new[] { depth * 0.18f, depth * 0.82f }) r.Box(Worn, new Vector3(0f, high - thick - 0.18f, z - 0.08f), new Vector3(frontage, high - thick, z + 0.08f));
        r.Begin(KitPart.Tub, Tar);
        r.Box(Tar, new Vector3(frontage * 0.5f - 0.5f, -0.4f, depth * 0.08f), new Vector3(frontage * 0.5f + 0.5f, float_, depth * 0.92f));
        foreach (float z in new[] { depth * 0.18f, depth * 0.82f }) r.Box(Worn, new Vector3(frontage * 0.5f - 0.09f, float_, z - 0.09f), new Vector3(frontage * 0.5f + 0.09f, high - thick - 0.18f, z + 0.09f));
        r.Block(SolidShape.Box, Worn, new Vector3(0f, high - 0.3f, 0f), new Vector3(frontage, high, depth));
        return r;
    }

    public static void Gangway(KitRecipe r)
    {
        float top = Longship.depth + 0.6f, foot = 0.4f;
        KitParts.Stair(r, Worn, null, new Vector3(0.15f, foot, 0.1f), r.frontage - 0.3f, r.depth - 0.2f, foot, top, true);
        KitParts.Beam(r, Rope, new Vector3(0.1f, foot + 0.9f, 0.1f), new Vector3(0.1f, top + 0.9f, r.depth - 0.1f), 0.03f);
        r.hinge = new KitHinge(new Vector3(r.frontage * 0.5f, top, r.depth - 0.1f), Vector3.right, new Vector3(r.frontage * 0.5f, foot, 0.1f));
        r.Block(SolidShape.Prism, Worn, new Vector3(0.1f, 0f, 0.1f), new Vector3(r.frontage - 0.1f, top, r.depth - 0.1f), 90f);
    }

    public static void Pile(KitRecipe r)
    {
        float c = r.frontage * 0.5f;
        KitParts.Post(r, Tar, new Vector3(c, 0f, c), 3.2f, 0.4f);
        for (int k = 0; k < 3; k++) KitParts.Lashing(r, new Vector3(c, 1.8f + k * 0.25f, c), 0.4f);
        r.Block(SolidShape.Round, Tar, new Vector3(c - 0.2f, 0f, c - 0.2f), new Vector3(c + 0.2f, 3.2f, c + 0.2f));
    }

    public static void LanternMast(KitRecipe r)
    {
        float c = r.frontage * 0.5f, z = r.depth * 0.5f, deck = Longship.depth + 0.6f;
        KitParts.Decking(r, Worn, new Vector3(0.2f, deck - 0.1f, 0.1f), r.frontage - 0.4f, r.depth - 0.2f, 0.08f, 0.3f, false);
        KitParts.Post(r, Worn, new Vector3(c, deck, z), 6f, 0.25f);
        KitParts.Beam(r, Worn, new Vector3(0.3f, deck + 5.6f, z), new Vector3(r.frontage - 0.3f, deck + 5.6f, z), 0.12f);
        r.Begin(KitPart.Tub, HulkCityHulls.Canvas);
        foreach (float x in new[] { 0.4f, r.frontage - 0.4f })
            r.Add(SolidShape.Round, HulkCityHulls.Canvas, new Vector3(x, deck + 5.25f, z), new Vector3(0.2f, 0.3f, 0.2f), Quaternion.identity);
        r.waterline = Longship.depth * WaterShare + 0.6f;
        r.Block(SolidShape.Box, Worn, new Vector3(c - 0.15f, deck, z - 0.15f), new Vector3(c + 0.15f, deck + 6f, z + 0.15f));
    }

    public static void Berths(KitRecipe r)
    {
        foreach (float x in new[] { 0.06f, 2.14f })
            foreach (float z in new[] { 0.06f, 0.84f })
                KitParts.Post(r, Worn, new Vector3(x, 0f, z), 2f, 0.1f);
        foreach (float y in new[] { 0.35f, 1.3f })
        {
            KitParts.Decking(r, Worn, new Vector3(0.1f, y, 0.1f), 2f, 0.7f, 0.04f, 0.18f, true);
            KitParts.Plank(r, Fresh, new Vector3(0.1f, y, 0.04f), new Vector3(2.1f, y + 0.3f, 0.08f));
            KitBuildings.Slab(r, KitPart.Panel, HulkCityHulls.Canvas, new Vector3(0.15f, y + 0.04f, 0.12f), new Vector3(2.05f, y + 0.14f, 0.78f));
        }
        r.Rest(new Vector3(1.1f, 0.49f, 0.45f), 90f, true);
        r.Rest(new Vector3(1.1f, 1.44f, 0.45f), 90f, true);
    }

    public static void SeaChest(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Tar, new Vector3(0f, 0f, 0f), new Vector3(1f, 0.2f, 0.6f));
        KitBuildings.Slab(r, KitPart.Plank, Tar, new Vector3(0.05f, 0.2f, 0.05f), new Vector3(0.95f, 0.38f, 0.55f));
        KitBuildings.Slab(r, KitPart.Plank, Worn, new Vector3(0.1f, 0.38f, 0.1f), new Vector3(0.9f, 0.46f, 0.5f));
        KitParts.Arch(r, Rope, null, 0.15f, 0.45f, 0.01f, 0.02f, 0.2f, 0f, 0.1f, 0.02f, false);
        KitParts.Arch(r, Rope, null, 0.15f, 0.45f, 0.99f, 0.02f, 0.2f, 0f, 0.1f, 0.02f, false);
        r.Rest(new Vector3(0.5f, 0.46f, 0.3f), 180f, false, 2);
    }

    public static void RopeCoil(KitRecipe r)
    {
        r.Begin(KitPart.Lashing, Rope);
        r.Add(SolidShape.Round, Rope, new Vector3(0.35f, 0.08f, 0.35f), new Vector3(0.68f, 0.16f, 0.68f), Quaternion.identity);
        r.Add(SolidShape.Round, Rope, new Vector3(0.35f, 0.22f, 0.35f), new Vector3(0.6f, 0.12f, 0.6f), Quaternion.identity);
        KitParts.Beam(r, Rope, new Vector3(0.62f, 0.26f, 0.35f), new Vector3(0.7f, 0f, 0.6f), 0.04f);
        r.Rest(new Vector3(0.35f, 0.28f, 0.35f), 180f, RestPose.Floor);
    }

    public static void CapstanTable(KitRecipe r)
    {
        KitParts.Tub(r, Worn, new Vector3(0.7f, 0f, 0.7f), 0.6f, 0.68f);
        r.Begin(KitPart.Plank, Worn);
        r.Add(SolidShape.Round, Worn, new Vector3(0.7f, 0.72f, 0.7f), new Vector3(1.3f, 0.06f, 1.3f), Quaternion.identity);
        KitParts.Beam(r, Fresh, new Vector3(0.05f, 0.5f, 0.7f), new Vector3(1.35f, 0.5f, 0.7f), 0.06f);
        KitParts.Beam(r, Fresh, new Vector3(0.7f, 0.5f, 0.05f), new Vector3(0.7f, 0.5f, 1.35f), 0.06f);
    }

    public static void LanternHook(KitRecipe r)
    {
        KitParts.Post(r, Worn, new Vector3(0.1f, 0f, 0.2f), 1.9f, 0.1f);
        KitParts.Beam(r, Fresh, new Vector3(0.1f, 1.7f, 0.2f), new Vector3(0.95f, 2.15f, 0.2f), 0.05f);
        KitParts.Beam(r, Rope, new Vector3(0.9f, 2.12f, 0.2f), new Vector3(0.9f, 1.7f, 0.2f), 0.015f);
        r.Begin(KitPart.Tub, HulkCityHulls.Canvas);
        r.Add(SolidShape.Round, HulkCityHulls.Canvas, new Vector3(0.88f, 1.55f, 0.2f), new Vector3(0.2f, 0.3f, 0.2f), Quaternion.identity);
    }

    public static void NetRack(KitRecipe r)
    {
        KitParts.Post(r, Worn, new Vector3(0.1f, 0f, 0.3f), 1.8f, 0.1f);
        KitParts.Post(r, Worn, new Vector3(2.3f, 0f, 0.3f), 1.8f, 0.1f);
        KitParts.Beam(r, Worn, new Vector3(0.05f, 1.75f, 0.3f), new Vector3(2.35f, 1.75f, 0.3f), 0.08f);
        KitParts.Screen(r, null, Rope, new Vector3(0.2f, 0.4f, 0.27f), true, 2f, 1.3f, 8, 1, 0.06f);
    }

    public static void HatchStall(KitRecipe r)
    {
        KitParts.Tub(r, Worn, new Vector3(0.4f, 0f, 0.5f), 0.45f, 0.75f);
        KitParts.Tub(r, Worn, new Vector3(1.6f, 0f, 0.5f), 0.45f, 0.75f);
        KitParts.Screen(r, Worn, Worn, new Vector3(0.05f, 0.75f, 0.1f), true, 1.9f, 0.06f, 6, 1, 0.8f);
        KitParts.Post(r, Worn, new Vector3(1.92f, 0f, 1.05f), 2.4f, 0.1f);
        KitParts.Beam(r, Fresh, new Vector3(1.92f, 2.3f, 1.05f), new Vector3(0.1f, 1.9f, 0.6f), 0.05f);
        r.Begin(KitPart.Panel, HulkCityHulls.Canvas);
        r.Add(SolidShape.Box, HulkCityHulls.Canvas, new Vector3(1f, 1.75f, 0.85f), new Vector3(1.7f, 0.9f, 0.02f), Quaternion.Euler(0f, 14f, 12f));
    }

    public static void GalleyStove(KitRecipe r)
    {
        KitParts.Wall(r, Tar, null, null, new Vector3(0f, 0f, 0f), true, 1.2f, 0.3f, 0.9f, 0f);
        KitBuildings.Slab(r, KitPart.Floor, HulkCityHulls.Stone, new Vector3(0.08f, 0.3f, 0.08f), new Vector3(1.12f, 0.34f, 0.82f));
        KitParts.Footing(r, HulkCityHulls.Stone, new Vector3(0.6f, 0.34f, 0.45f), 0.22f, 0.14f, 5, 5);
        foreach (float x in new[] { 0.06f, 1.14f })
            foreach (float z in new[] { 0.06f, 0.84f })
                KitParts.Post(r, Worn, new Vector3(x, 0.3f, z), 1.1f, 0.06f);
        r.Begin(KitPart.ShingleRoof, Tar);
        r.Add(SolidShape.Prism, Tar, new Vector3(0.6f, 1.6f, 0.45f), new Vector3(1.2f, 0.4f, 0.9f), Quaternion.identity);
        KitParts.Post(r, Tar, new Vector3(0.6f, 1.75f, 0.45f), 0.6f, 0.14f);
    }

    public static void ThwartBench(KitRecipe r)
    {
        KitParts.Tub(r, Worn, new Vector3(0.3f, 0f, 0.25f), 0.4f, 0.4f);
        KitParts.Tub(r, Worn, new Vector3(1.5f, 0f, 0.25f), 0.4f, 0.4f);
        KitParts.Plank(r, Fresh, new Vector3(0f, 0.4f, 0.03f), new Vector3(1.8f, 0.45f, 0.47f));
        r.Rest(new Vector3(0.9f, 0.45f, 0.25f), 180f, false, 2);
    }

    public static void WaterCask(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Worn, new Vector3(0.1f, 0f, 0.15f), new Vector3(0.25f, 0.2f, 0.75f));
        KitBuildings.Slab(r, KitPart.Footing, Worn, new Vector3(0.65f, 0f, 0.15f), new Vector3(0.8f, 0.2f, 0.75f));
        r.Begin(KitPart.Tub, Worn);
        r.Add(SolidShape.Round, Worn, new Vector3(0.45f, 0.38f, 0.45f), new Vector3(0.55f, 0.8f, 0.55f), Quaternion.Euler(0f, 0f, 90f), KitCost.Of(SolidShape.Round) * 2);
        KitParts.Post(r, Worn, new Vector3(0.08f, 0f, 0.45f), 1.9f, 0.07f);
        KitParts.Post(r, Worn, new Vector3(0.82f, 0f, 0.45f), 1.9f, 0.07f);
        r.Begin(KitPart.Panel, HulkCityHulls.Canvas);
        r.Add(SolidShape.Cone, HulkCityHulls.Canvas, new Vector3(0.45f, 1.35f, 0.45f), new Vector3(0.8f, 0.7f, 0.8f), Quaternion.Euler(180f, 0f, 0f));
    }

    public static void SignPiece(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Post, Tar, new Vector3(0.05f, 0f, 0.15f), new Vector3(0.35f, 0.9f, 0.45f));
        KitParts.Beam(r, Fresh, new Vector3(0.2f, 0.85f, 0.3f), new Vector3(1.2f, 1.75f, 0.3f), 0.08f);
        r.Begin(KitPart.Panel, Fresh);
        r.Add(SolidShape.Dome, Fresh, new Vector3(1.2f, 1.85f, 0.3f), new Vector3(0.3f, 0.45f, 0.3f), Quaternion.Euler(0f, 0f, -40f));
        KitParts.Beam(r, Rope, new Vector3(0.6f, 1.2f, 0.3f), new Vector3(0.6f, 0.9f, 0.3f), 0.015f);
        KitParts.Beam(r, Rope, new Vector3(1f, 1.55f, 0.3f), new Vector3(1f, 0.9f, 0.3f), 0.015f);
        KitParts.Plank(r, Tar, new Vector3(0.5f, 0.55f, 0.27f), new Vector3(1.1f, 0.9f, 0.33f));
        KitParts.Panel(r, HulkCityHulls.Cloth, new Vector3(0.58f, 0.65f, 0.25f), new Vector3(1.02f, 0.8f, 0.27f));
    }

    public static void BilgePump(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Worn, new Vector3(0.9f, 0f, 0.1f), new Vector3(1.5f, 0.06f, 0.5f));
        KitBuildings.Slab(r, KitPart.Tower, Tar, new Vector3(1.08f, 0.06f, 0.18f), new Vector3(1.32f, 1.15f, 0.42f));
        KitParts.Beam(r, Fresh, new Vector3(1.2f, 1.1f, 0.3f), new Vector3(1.5f, 0.75f, 0.3f), 0.08f);
        KitParts.Beam(r, Worn, new Vector3(0.1f, 1.28f, 0.3f), new Vector3(2.3f, 1.28f, 0.3f), 0.09f);
        KitParts.Beam(r, Worn, new Vector3(0.12f, 1.28f, 0.05f), new Vector3(0.12f, 1.28f, 0.55f), 0.05f);
        KitParts.Beam(r, Worn, new Vector3(2.28f, 1.28f, 0.05f), new Vector3(2.28f, 1.28f, 0.55f), 0.05f);
        KitParts.Lashing(r, new Vector3(1.2f, 1.28f, 0.3f), 0.1f, false);
    }

    public static void FenderBitts(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Post, Tar, new Vector3(0.05f, 0f, 0.15f), new Vector3(0.3f, 0.75f, 0.4f));
        KitBuildings.Slab(r, KitPart.Post, Tar, new Vector3(1.3f, 0f, 0.15f), new Vector3(1.55f, 0.75f, 0.4f));
        KitParts.Beam(r, Rope, new Vector3(0.18f, 0.7f, 0.28f), new Vector3(0.45f, 0.35f, 0.1f), 0.02f);
        KitParts.Beam(r, Rope, new Vector3(1.42f, 0.7f, 0.28f), new Vector3(1.15f, 0.35f, 0.1f), 0.02f);
        r.Begin(KitPart.Lashing, Rope);
        r.Add(SolidShape.Round, Rope, new Vector3(0.8f, 0.3f, 0.15f), new Vector3(0.3f, 0.9f, 0.3f), Quaternion.Euler(0f, 0f, 90f));
    }
}
