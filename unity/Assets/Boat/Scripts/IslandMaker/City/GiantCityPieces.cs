using UnityEngine;
using static GiantCityParts;

// The furniture of the city on the giant's back, each piece on pads and tied down: hammocks, chests, stools, tables, lamps, the fire basket, stalls, the girth post, water skins, signs, the lashing frame and the turning drum.
public static class GiantCityPieces
{
    public static void Padded(KitRecipe r, System.Action<KitRecipe> make, float frontage, float depth)
    {
        var inner = new KitRecipe(r.city, r.type, r.role, false, frontage, depth, r.seed);
        make(inner);
        r.Place(inner, r.frontage * 0.5f, r.depth * 0.5f, 0f, 0f);
        r.placed.Clear();
    }

    public static void Hammock(KitRecipe r)
    {
        Pole(r, new Vector3(0.35f, 0f, 0.5f), 1.6f);
        Pole(r, new Vector3(2.65f, 0f, 0.5f), 1.6f);
        KitParts.Beam(r, Rope, new Vector3(0.35f, 1.4f, 0.5f), new Vector3(0.8f, 0.8f, 0.5f), 0.03f);
        KitParts.Beam(r, Rope, new Vector3(2.65f, 1.4f, 0.5f), new Vector3(2.2f, 0.8f, 0.5f), 0.03f);
        KitParts.Arch(r, Weed, null, 0.8f, 2.2f, 0.5f, 0.8f, 0.8f, 0f, -0.25f, 0.05f);
        r.Rest(new Vector3(1.5f, 0.6f, 0.5f), 90f, true);
    }

    public static void Chest(KitRecipe r)
    {
        Pad(r, new Vector3(0.45f, 0f, 0.4f));
        r.Begin(KitPart.Panel, Weed);
        r.Add(SolidShape.Box, Weed, new Vector3(0.32f, 0.25f, 0.35f), new Vector3(0.35f, 0.25f, 0.4f), Quaternion.Euler(0f, 12f, 0f));
        r.Add(SolidShape.Round, Scale, new Vector3(0.6f, 0.24f, 0.45f), new Vector3(0.3f, 0.24f, 0.3f), Quaternion.identity);
        r.Begin(KitPart.Panel, Rope);
        r.Add(SolidShape.Dome, Rope, new Vector3(0.45f, 0.29f, 0.4f), new Vector3(0.72f, 0.42f, 0.62f), Quaternion.identity);
        foreach (var c in new[] { new Vector3(0.08f, 0f, 0.08f), new Vector3(0.82f, 0f, 0.08f), new Vector3(0.08f, 0f, 0.72f), new Vector3(0.82f, 0f, 0.72f) })
        {
            Pad(r, c);
            KitParts.Beam(r, Rope, c + Vector3.up * 0.15f, new Vector3(0.45f, 0.35f, 0.4f) + (c - new Vector3(0.45f, 0f, 0.4f)) * 0.5f, 0.02f);
        }
    }

    public static void Stool(KitRecipe r)
    {
        foreach (var f in new[] { new Vector3(0.08f, 0f, 0.1f), new Vector3(0.82f, 0f, 0.1f), new Vector3(0.45f, 0f, 0.85f) })
        {
            Pad(r, f);
            KitParts.Beam(r, Thicket, f + Vector3.up * 0.12f, new Vector3(0.45f, 1.9f, 0.45f), 0.06f);
        }
        KitParts.Lashing(r, new Vector3(0.45f, 1.85f, 0.45f), 0.12f);
        KitParts.Beam(r, Rope, new Vector3(0.45f, 1.85f, 0.45f), new Vector3(0.25f, 0.46f, 0.42f), 0.02f);
        KitParts.Beam(r, Rope, new Vector3(0.45f, 1.85f, 0.45f), new Vector3(0.65f, 0.46f, 0.42f), 0.02f);
        KitParts.Plank(r, Thicket, new Vector3(0.2f, 0.42f, 0.28f), new Vector3(0.7f, 0.46f, 0.58f));
        r.Rest(new Vector3(0.45f, 0.46f, 0.42f), 180f, RestPose.Slung);
    }

    public static void Table(KitRecipe r)
    {
        foreach (float x in new[] { 0.05f, 1.35f })
        {
            KitParts.Beam(r, Thicket, new Vector3(x, 0f, 0.05f), new Vector3(x, 1.5f, 0.4f), 0.05f);
            KitParts.Beam(r, Thicket, new Vector3(x, 0f, 0.75f), new Vector3(x, 1.5f, 0.4f), 0.05f);
        }
        KitParts.Beam(r, Thicket, new Vector3(0.05f, 1.5f, 0.4f), new Vector3(1.35f, 1.5f, 0.4f), 0.06f);
        KitParts.Screen(r, Thicket, Thicket, new Vector3(0.2f, 0.7f, 0.1f), true, 1f, 0.04f, 5, 1, 0.6f);
        KitParts.Beam(r, Rope, new Vector3(0.25f, 1.48f, 0.4f), new Vector3(0.25f, 0.74f, 0.4f), 0.02f);
        KitParts.Beam(r, Rope, new Vector3(1.15f, 1.48f, 0.4f), new Vector3(1.15f, 0.74f, 0.4f), 0.02f);
    }

    public static void Lamp(KitRecipe r)
    {
        foreach (var f in new[] { new Vector3(0.08f, 0f, 0.1f), new Vector3(0.72f, 0f, 0.1f), new Vector3(0.4f, 0f, 0.72f) })
            KitParts.Beam(r, Thicket, f, new Vector3(0.4f, 1.6f, 0.32f), 0.04f);
        KitParts.Lashing(r, new Vector3(0.4f, 1.56f, 0.32f), 0.08f);
        KitParts.Beam(r, Rope, new Vector3(0.4f, 1.55f, 0.32f), new Vector3(0.4f, 1.05f, 0.32f), 0.015f);
        r.Begin(KitPart.Tub, Pearl);
        r.Add(SolidShape.Dome, Pearl, new Vector3(0.4f, 1f, 0.32f), new Vector3(0.18f, 0.1f, 0.18f), Quaternion.Euler(180f, 0f, 0f));
    }

    public static void FireBasket(KitRecipe r)
    {
        foreach (float x in new[] { 0.1f, 1.3f })
        {
            Pad(r, new Vector3(x, 0f, 0.12f));
            Pad(r, new Vector3(x, 0f, 0.88f));
            KitParts.Beam(r, Thicket, new Vector3(x, 0.12f, 0.12f), new Vector3(x, 1.5f, 0.5f), 0.06f);
            KitParts.Beam(r, Thicket, new Vector3(x, 0.12f, 0.88f), new Vector3(x, 1.5f, 0.5f), 0.06f);
            KitParts.Lashing(r, new Vector3(x, 1.45f, 0.5f), 0.1f);
        }
        KitParts.Beam(r, Thicket, new Vector3(0.05f, 1.5f, 0.5f), new Vector3(1.35f, 1.5f, 0.5f), 0.06f);
        KitParts.Beam(r, Rope, new Vector3(0.7f, 1.48f, 0.5f), new Vector3(0.7f, 0.75f, 0.5f), 0.02f);
        r.Begin(KitPart.Tub, Scale);
        r.Add(SolidShape.Dome, Scale, new Vector3(0.7f, 0.6f, 0.5f), new Vector3(0.5f, 0.3f, 0.5f), Quaternion.Euler(180f, 0f, 0f));
        Pad(r, new Vector3(0.7f, 0f, 0.5f));
        r.Begin(KitPart.Plank, Scale);
        r.Add(SolidShape.Round, Scale, new Vector3(0.7f, 0.2f, 0.5f), new Vector3(0.8f, 0.04f, 0.7f), Quaternion.identity);
    }

    public static void Stall(KitRecipe r)
    {
        foreach (float x in new[] { 0.1f, 2.1f })
        {
            KitParts.Beam(r, Thicket, new Vector3(x, 0f, 0.1f), new Vector3(x, 1.9f, 0.6f), 0.05f);
            KitParts.Beam(r, Thicket, new Vector3(x, 0f, 1.1f), new Vector3(x, 1.9f, 0.6f), 0.05f);
            KitParts.Lashing(r, new Vector3(x, 1.85f, 0.6f), 0.08f);
        }
        KitParts.Beam(r, Thicket, new Vector3(0.1f, 1.9f, 0.6f), new Vector3(2.1f, 1.9f, 0.6f), 0.06f);
        KitParts.Screen(r, Thicket, Weed, new Vector3(0.3f, 0.85f, 0.3f), true, 1.6f, 0.04f, 4, 1, 0.6f);
        KitParts.Beam(r, Rope, new Vector3(0.35f, 1.88f, 0.6f), new Vector3(0.35f, 0.89f, 0.6f), 0.02f);
        KitParts.Beam(r, Rope, new Vector3(1.85f, 1.88f, 0.6f), new Vector3(1.85f, 0.89f, 0.6f), 0.02f);
    }

    public static void GirthPost(KitRecipe r)
    {
        Pole(r, new Vector3(0.4f, 0f, 0.4f), 0.9f);
        KitParts.Lashing(r, new Vector3(0.4f, 0.5f, 0.4f), 0.15f);
        r.Rest(new Vector3(0.4f, 0.9f, 0.52f), 180f, RestPose.Lean);
    }

    public static void WaterSkin(KitRecipe r)
    {
        foreach (var f in new[] { new Vector3(0.1f, 0f, 0.1f), new Vector3(0.7f, 0f, 0.1f), new Vector3(0.4f, 0f, 0.7f) })
            KitParts.Beam(r, Thicket, f, new Vector3(0.4f, 1.6f, 0.35f), 0.05f);
        KitParts.Lashing(r, new Vector3(0.4f, 1.55f, 0.35f), 0.12f);
        r.Begin(KitPart.Tub, Weed);
        r.Add(SolidShape.Dome, Weed, new Vector3(0.4f, 0.95f, 0.35f), new Vector3(0.4f, 0.5f, 0.35f), Quaternion.Euler(180f, 0f, 0f));
    }

    public static void SignPiece(KitRecipe r)
    {
        Pole(r, new Vector3(0.15f, 0f, 0.25f), 2.4f);
        KitParts.Beam(r, Thicket, new Vector3(0.1f, 2.2f, 0.25f), new Vector3(0.7f, 2.2f, 0.25f), 0.04f);
        KitParts.Panel(r, Weed, new Vector3(0.3f, 0.9f, 0.23f), new Vector3(0.65f, 2.18f, 0.27f));
        r.Begin(KitPart.Panel, Pearl);
        r.Add(SolidShape.Round, Pearl, new Vector3(0.15f, 2.5f, 0.25f), new Vector3(0.18f, 0.18f, 0.18f), Quaternion.identity);
    }

    public static void LashingFrame(KitRecipe r)
    {
        foreach (float x in new[] { 0.15f, 2.25f })
            foreach (float z in new[] { 0.2f, 1f })
                Pole(r, new Vector3(x, 0f, z), 1f);
        foreach (float y in new[] { 0.45f, 0.95f })
        {
            KitParts.Beam(r, Thicket, new Vector3(0.1f, y, 0.2f), new Vector3(2.3f, y, 0.2f), 0.06f);
            KitParts.Beam(r, Thicket, new Vector3(0.1f, y, 1f), new Vector3(2.3f, y, 1f), 0.06f);
        }
        foreach (float x in new[] { 0.6f, 1.2f, 1.8f })
            KitParts.Lashing(r, new Vector3(x, 0.95f, 0.2f), 0.07f, false);
    }

    public static void TurningDrum(KitRecipe r)
    {
        Pole(r, new Vector3(0.12f, 0f, 0.4f), 1.8f);
        Pole(r, new Vector3(1.08f, 0f, 0.4f), 1.8f);
        KitParts.Beam(r, Thicket, new Vector3(0.08f, 1.7f, 0.4f), new Vector3(1.12f, 1.7f, 0.4f), 0.05f);
        KitParts.Beam(r, Rope, new Vector3(0.4f, 1.68f, 0.4f), new Vector3(0.4f, 1.25f, 0.4f), 0.02f);
        KitParts.Beam(r, Rope, new Vector3(0.8f, 1.68f, 0.4f), new Vector3(0.8f, 1.25f, 0.4f), 0.02f);
        r.Begin(KitPart.Tub, Scale);
        r.Add(SolidShape.Round, Scale, new Vector3(0.6f, 0.95f, 0.4f), new Vector3(0.6f, 0.62f, 0.6f), Quaternion.Euler(90f, 0f, 0f), KitCost.Of(SolidShape.Round));
        KitParts.Beam(r, Rope, new Vector3(1.08f, 1.2f, 0.4f), new Vector3(1.08f, 0.7f, 0.55f), 0.015f);
        r.Begin(KitPart.Post, Pearl);
        r.Add(SolidShape.Round, Pearl, new Vector3(1.08f, 0.66f, 0.56f), new Vector3(0.1f, 0.1f, 0.1f), Quaternion.identity);
    }
}
