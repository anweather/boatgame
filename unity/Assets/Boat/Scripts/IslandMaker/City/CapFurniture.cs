using UnityEngine;
using static CapKit;

// The cap town's furniture and what stands along its paths (CapKit).
public static class CapFurniture
{
    internal static void Pouffe(KitRecipe r)
    {
        r.Begin(KitPart.Floor, Puff);
        r.Add(SolidShape.Dome, Puff, new Vector3(0.3f, 0.21f, 0.3f), new Vector3(0.58f, 0.42f, 0.58f), Quaternion.identity);
        r.Rest(new Vector3(0.3f, 0.42f, 0.3f), 180f, false);
    }

    internal static void ShelfBench(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Tuff, new Vector3(0f, 0f, 0.3f), new Vector3(1.6f, 1f, 0.5f));
        r.Begin(KitPart.Plank, Shelf);
        r.Add(SolidShape.Dome, Shelf, new Vector3(0.8f, 0.42f, 0.3f), new Vector3(1.5f, 0.12f, 0.6f), Quaternion.identity);
        r.Rest(new Vector3(0.8f, 0.48f, 0.2f), 180f, false, 2);
    }

    internal static void Bed(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(0.3f, 0f, 0.3f), new Vector3(0.6f, 0.12f, 0.9f));
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(1.4f, 0f, 0.3f), new Vector3(1.7f, 0.12f, 0.9f));
        r.Begin(KitPart.Tub, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(1f, 0.36f, 0.6f), new Vector3(2f, 0.5f, 1.2f), Quaternion.Euler(180f, 0f, 0f));
        r.Begin(KitPart.Floor, Puff);
        r.Add(SolidShape.Round, Puff, new Vector3(1f, 0.55f, 0.6f), new Vector3(1.7f, 0.08f, 0.95f), Quaternion.identity);
        KitParts.Panel(r, Dye, new Vector3(0.7f, 0.59f, 0.25f), new Vector3(1.6f, 0.62f, 0.95f));
        r.Rest(new Vector3(1f, 0.62f, 0.6f), 90f, true);
    }

    internal static void Table(KitRecipe r)
    {
        KitParts.Post(r, Flesh, new Vector3(0.5f, 0f, 0.5f), 0.66f, 0.25f);
        r.Begin(KitPart.Plank, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(0.5f, 0.74f, 0.5f), new Vector3(1f, 0.16f, 1f), Quaternion.identity);
    }

    internal static void Niche(KitRecipe r)
    {
        KitParts.Wall(r, Tuff, null, null, new Vector3(0f, 0f, 0f), true, 1f, 1.6f, 0.5f, 0f, new KitOpening(0.15f, 0.7f, 0.45f, 0.2f), new KitOpening(0.15f, 0.7f, 0.45f, 0.9f));
        KitBuildings.Slab(r, KitPart.Tub, Lantern, new Vector3(0.3f, 0.9f, 0.1f), new Vector3(0.5f, 1.05f, 0.3f));
    }

    internal static void LanternCap(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(0.1f, 0f, 0.1f), new Vector3(0.5f, 0.12f, 0.5f));
        var stalks = new[] { (new Vector3(0.2f, 0.12f, 0.22f), 1.3f, 0.24f), (new Vector3(0.4f, 0.12f, 0.25f), 0.9f, 0.2f), (new Vector3(0.3f, 0.12f, 0.42f), 0.55f, 0.16f) };
        foreach (var (foot, high, cap) in stalks)
        {
            KitParts.Post(r, Shelf, foot, high, 0.04f);
            r.Begin(KitPart.Tub, Lantern);
            r.Add(SolidShape.Dome, Lantern, foot + new Vector3(0f, high + cap * 0.3f, 0f), new Vector3(cap, cap * 0.6f, cap), Quaternion.identity);
        }
    }

    internal static void Stove(KitRecipe r)
    {
        foreach (var p in new[] { new Vector3(0.3f, 0f, 0.3f), new Vector3(0.9f, 0f, 0.3f), new Vector3(0.6f, 0f, 0.75f) })
            KitParts.Post(r, Tuff, p, 0.35f, 0.12f);
        r.Begin(KitPart.Tub, Tuff);
        r.Add(SolidShape.Dome, Tuff, new Vector3(0.6f, 0.5f, 0.45f), new Vector3(0.8f, 0.3f, 0.8f), Quaternion.Euler(180f, 0f, 0f));
        KitParts.Post(r, Tuff, new Vector3(0.6f, 0f, 0.9f), 2.6f, 0.14f);
        r.Begin(KitPart.Tower, Tuff);
        r.Add(SolidShape.Cone, Tuff, new Vector3(0.6f, 1.75f, 0.5f), new Vector3(1f, 0.5f, 0.9f), Quaternion.identity);
    }

    internal static void Stall(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(0.2f, 0f, 0.3f), new Vector3(0.5f, 0.8f, 0.9f));
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(1.5f, 0f, 0.3f), new Vector3(1.8f, 0.8f, 0.9f));
        KitParts.Plank(r, Shelf, new Vector3(0.1f, 0.8f, 0.2f), new Vector3(1.9f, 0.86f, 1f));
        KitParts.Tower(r, Flesh, SkinOf(r), new Vector3(1f, 0f, 1.4f), 0.14f, 0.14f, 2.6f, TowerHead.Dome, 0.5f, 13f);
    }

    internal static void GlowPost(KitRecipe r)
    {
        KitParts.Post(r, Flesh, new Vector3(0.25f, 0f, 0.25f), 2.2f, 0.12f);
        KitParts.Screen(r, Shelf, Glow, new Vector3(0.1f, 2.05f, 0.1f), true, 0.3f, 0.35f, 2, 1, 0.3f);
        r.Begin(KitPart.Pitch, Shelf);
        r.Add(SolidShape.Dome, Shelf, new Vector3(0.25f, 2.46f, 0.25f), new Vector3(0.44f, 0.12f, 0.44f), Quaternion.identity);
        KitParts.Beam(r, Shelf, new Vector3(0.25f, 1.1f, 0.25f), new Vector3(0.45f, 1.1f, 0.25f), 0.03f);
        KitParts.Tub(r, Puff, new Vector3(0.42f, 1.12f, 0.25f), 0.12f, 0.08f);
    }

    internal static void Basin(KitRecipe r)
    {
        KitParts.Post(r, Tuff, new Vector3(0.5f, 0f, 0.5f), 0.5f, 0.22f);
        r.Begin(KitPart.Tub, Tuff);
        r.Add(SolidShape.Dome, Tuff, new Vector3(0.5f, 0.68f, 0.5f), new Vector3(0.9f, 0.36f, 0.9f), Quaternion.Euler(180f, 0f, 0f));
    }

    internal static void Quern(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(0.1f, 0f, 0.1f), new Vector3(0.7f, 0.5f, 0.7f));
        KitParts.Tub(r, Tuff, new Vector3(0.4f, 0.5f, 0.4f), 0.55f, 0.15f);
        KitParts.Post(r, Shelf, new Vector3(0.6f, 0.65f, 0.4f), 0.3f, 0.04f);
    }

    internal static void SignPiece(KitRecipe r)
    {
        KitParts.Post(r, Flesh, new Vector3(0.35f, 0f, 0.25f), 1.8f, 0.1f);
        r.Begin(KitPart.Pitch, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(0.35f, 1.95f, 0.25f), new Vector3(0.66f, 0.3f, 0.46f), Quaternion.identity);
        r.Begin(KitPart.Plank, Shelf);
        r.Add(SolidShape.Round, Shelf, new Vector3(0.35f, 1.2f, 0.25f), new Vector3(0.5f, 0.3f, 0.36f), Quaternion.identity);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.62f, 1.82f, 0.25f), new Vector3(0.62f, 1.6f, 0.25f), 0.015f);
        r.Begin(KitPart.Panel, Puff);
        r.Add(SolidShape.Dome, Puff, new Vector3(0.62f, 1.52f, 0.25f), new Vector3(0.14f, 0.12f, 0.12f), Quaternion.identity);
    }

    internal static void SporeSieve(KitRecipe r)
    {
        KitBuildings.Legs(r, Shelf, 0.1f, 0.1f, 1.1f, 0.9f, 0.9f, 0.06f);
        KitParts.Screen(r, Shelf, Dye, new Vector3(0.05f, 0.88f, 0.05f), true, 1.1f, 0.06f, 1, 1, 0.9f);
        KitParts.Tub(r, Tuff, new Vector3(0.6f, 0f, 0.5f), 0.7f, 0.3f);
    }
}
