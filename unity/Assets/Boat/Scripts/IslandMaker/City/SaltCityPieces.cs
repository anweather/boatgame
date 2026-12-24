using UnityEngine;
using static SaltCityParts;

// The white grid's furniture and what stands in its streets: benches, beds, tables, crocks, lanterns, ovens, stalls, the sweep, troughs, barrels, signs, the brine clock and the cone rack.
public static class SaltCityPieces
{
    public static void Bench(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Floor, Bush, new Vector3(0f, 0f, 0f), new Vector3(1.6f, 0.03f, 0.9f));
        KitBuildings.Slab(r, KitPart.Panel, Pink, new Vector3(0.15f, 0.03f, 0.1f), new Vector3(0.75f, 0.15f, 0.6f));
        KitBuildings.Slab(r, KitPart.Panel, Pink, new Vector3(0.85f, 0.03f, 0.1f), new Vector3(1.45f, 0.15f, 0.6f));
        r.Begin(KitPart.Panel, Pink);
        r.Add(SolidShape.Round, Pink, new Vector3(0.8f, 0.17f, 0.76f), new Vector3(0.28f, 1.5f, 0.28f), Quaternion.Euler(0f, 0f, 90f));
        r.Rest(new Vector3(0.8f, 0.15f, 0.35f), 180f, RestPose.Floor, 2);
    }

    public static void Bed(KitRecipe r)
    {
        KitBuildings.Legs(r, Palm, 0.08f, 0.08f, 1.92f, 0.92f, 0.45f, 0.1f);
        KitParts.Beam(r, Palm, new Vector3(0f, 0.45f, 0.08f), new Vector3(2f, 0.45f, 0.08f), 0.08f);
        KitParts.Beam(r, Palm, new Vector3(0f, 0.45f, 0.92f), new Vector3(2f, 0.45f, 0.92f), 0.08f);
        KitParts.Panel(r, CityLooks.Rope, new Vector3(0.1f, 0.44f, 0.12f), new Vector3(1.9f, 0.47f, 0.88f));
        r.Rest(new Vector3(1f, 0.47f, 0.5f), 90f, true);
    }

    public static void Table(KitRecipe r)
    {
        KitParts.Beam(r, Palm, new Vector3(0.2f, 0f, 0.35f), new Vector3(0.8f, 0.3f, 0.35f), 0.05f);
        KitParts.Beam(r, Palm, new Vector3(0.8f, 0f, 0.35f), new Vector3(0.2f, 0.3f, 0.35f), 0.05f);
        KitParts.Beam(r, Palm, new Vector3(0.2f, 0f, 0.65f), new Vector3(0.8f, 0.3f, 0.65f), 0.05f);
        KitParts.Beam(r, Palm, new Vector3(0.8f, 0f, 0.65f), new Vector3(0.2f, 0.3f, 0.65f), 0.05f);
        r.Begin(KitPart.Plank, Palm);
        r.Add(SolidShape.Round, Palm, new Vector3(0.5f, 0.32f, 0.5f), new Vector3(0.95f, 0.04f, 0.95f), Quaternion.identity);
        KitParts.Lashing(r, new Vector3(0.5f, 0.15f, 0.5f), 0.06f, false);
    }

    public static void Crock(KitRecipe r)
    {
        KitParts.Tub(r, Pillar, new Vector3(0.3f, 0f, 0.3f), 0.5f, 0.7f);
        r.Begin(KitPart.Tub, Pillar);
        r.Add(SolidShape.Cone, Pillar, new Vector3(0.3f, 0.78f, 0.3f), new Vector3(0.5f, 0.16f, 0.5f), Quaternion.identity);
    }

    public static void Lantern(KitRecipe r)
    {
        KitParts.Wall(r, Block, null, null, new Vector3(0f, 0f, 0.05f), true, 1f, 1.5f, 0.3f, 0f, new KitOpening(0.3f, 0.4f, 0.5f, 0.8f));
        KitParts.Screen(r, Palm, Gypsum, new Vector3(0.3f, 0.8f, 0.1f), true, 0.4f, 0.5f, 2, 2, 0.04f);
        KitParts.Plank(r, Palm, new Vector3(0.3f, 0.8f, 0.25f), new Vector3(0.7f, 0.84f, 0.4f));
    }

    public static void Oven(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(0.1f, 0f, 0.1f), new Vector3(1.1f, 0.2f, 1.1f));
        r.Begin(KitPart.Tower, Sand);
        r.Add(SolidShape.Cone, Sand, new Vector3(0.6f, 0.75f, 0.6f), new Vector3(0.85f, 1.1f, 0.85f), Quaternion.identity);
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(0.45f, 0.22f, 0.16f), new Vector3(0.75f, 0.42f, 0.2f));
    }

    public static void Stall(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Floor, Bush, new Vector3(0.1f, 0f, 0.1f), new Vector3(2.1f, 0.03f, 1.1f));
        r.Begin(KitPart.Pitch, Sand);
        foreach (float x in new[] { 0.5f, 1.1f, 1.7f })
            r.Add(SolidShape.Cone, Sand, new Vector3(x, 0.2f, 0.6f), new Vector3(0.5f, 0.34f, 0.5f), Quaternion.identity);
        KitParts.Post(r, Palm, new Vector3(0.1f, 0f, 0.05f), 1.9f, 0.08f);
        KitParts.Post(r, Palm, new Vector3(2.1f, 0f, 0.05f), 1.9f, 0.08f);
        r.Begin(KitPart.Panel, Pink);
        r.Add(SolidShape.Box, Pink, new Vector3(1.1f, 2.2f, 0.7f), new Vector3(2.2f, 0.03f, 1.45f), Quaternion.Euler(20f, 0f, 0f));
    }

    public static void Sweep(KitRecipe r)
    {
        KitParts.Wall(r, Block, null, null, new Vector3(0.2f, 0f, 0.2f), true, 1f, 0.7f, 1f, 0f);
        KitParts.Post(r, Palm, new Vector3(1.9f, 0f, 0.7f), 2.2f, 0.18f);
        KitParts.Beam(r, Palm, new Vector3(0.6f, 3f, 0.7f), new Vector3(2.9f, 1.4f, 0.7f), 0.1f);
        KitParts.Lashing(r, new Vector3(1.9f, 2.1f, 0.7f), 0.2f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.7f, 3f, 0.7f), new Vector3(0.7f, 0.8f, 0.7f), 0.02f);
        KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(2.6f, 0.9f, 0.5f), new Vector3(3f, 1.3f, 0.9f));
    }

    public static void Trough(KitRecipe r) => KitParts.Wall(r, Block, null, null, new Vector3(0f, 0f, 0f), true, 1.6f, 0.5f, 0.6f, 0f);

    public static void Barrel(KitRecipe r) => KitParts.Tub(r, Palm, new Vector3(0.35f, 0f, 0.35f), 0.6f, 0.8f);

    public static void SignPiece(KitRecipe r)
    {
        KitParts.Post(r, Palm, new Vector3(0.15f, 0f, 0.15f), 2.1f, 0.1f);
        KitParts.Beam(r, Palm, new Vector3(0.1f, 2f, 0.15f), new Vector3(1.05f, 2f, 0.15f), 0.06f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.9f, 2f, 0.15f), new Vector3(0.9f, 1.65f, 0.15f), 0.02f);
        r.Begin(KitPart.Panel, Sand);
        r.Add(SolidShape.Prism, Sand, new Vector3(0.9f, 1.5f, 0.15f), new Vector3(0.2f, 0.32f, 0.06f), Quaternion.identity);
        KitParts.Plank(r, Palm, new Vector3(0.22f, 1.05f, 0.1f), new Vector3(0.8f, 1.4f, 0.16f));
    }

    public static void BrineClock(KitRecipe r)
    {
        KitBuildings.Legs(r, Palm, 0.1f, 0.1f, 0.7f, 0.7f, 1.4f, 0.06f);
        float[] at = { 1.3f, 0.85f, 0.4f };
        for (int k = 0; k < at.Length; k++)
        {
            float o = k * 0.06f;
            KitParts.Floor(r, Pillar, new Vector3(0.12f + o, at[k], 0.12f + o), new Vector3(0.68f - o, at[k] + 0.05f, 0.68f - o));
            KitBuildings.Slab(r, KitPart.Panel, Sand, new Vector3(0.18f + o, at[k] + 0.05f, 0.18f + o), new Vector3(0.62f - o, at[k] + 0.07f, 0.62f - o));
        }
        KitParts.Screen(r, Palm, Gypsum, new Vector3(0.8f, 0f, 0.35f), true, 0.35f, 1.4f, 1, 6, 0.06f);
    }

    public static void ConeRack(KitRecipe r)
    {
        KitParts.Screen(r, Palm, Palm, new Vector3(0.05f, 0f, 0.25f), true, 1.7f, 1.5f, 1, 3, 0.1f);
        for (int row = 0; row < 3; row++)
        {
            float y = 0.1f + row * 0.47f;
            KitParts.Plank(r, Palm, new Vector3(0.05f, y, 0.3f), new Vector3(1.75f, y + 0.04f, 0.6f));
            r.Begin(KitPart.Tub, Sand);
            for (int k = 0; k < 5; k++)
                r.Add(SolidShape.Cone, Sand, new Vector3(0.3f + k * 0.3f, y + 0.19f, 0.46f), new Vector3(0.2f, 0.3f, 0.2f), Quaternion.identity);
        }
    }
}
