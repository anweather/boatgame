using UnityEngine;
using static CapKit;

// The cap town's shops and its inn (CapKit): lanterns, dyed cloth, spore flour, eels.
public static class CapShops
{
    const float Inset = 0.4f;

    internal static void LanternSeller(KitRecipe r)
    {
        float x0 = Inset, z0 = 0.8f, w = r.frontage - Inset * 2f, d = r.depth - z0 - Inset, high = 2.5f;
        KitBuildings.Shell(r, Flesh, null, Tuff, x0, z0, w, d, high, 0.4f, 0.3f, KitBuildings.Front(r, w, w * 0.5f, 2, 0.9f));
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        KitParts.FlatRoof(r, Shelf, Shelf, new Vector3(x0 - 0.15f, high, z0 - 0.15f), w + 0.3f, d + 0.3f, 0.15f, 0.2f, 0.12f);
        var stalk = new Vector3(x0 + w * 0.68f, high + 0.15f, z0 + d * 0.62f);
        KitParts.Tower(r, Flesh, Lantern, stalk, 0.35f, 0.35f, 3.6f, TowerHead.Dome, 1.1f, 6f);
        KitBuildings.Sign(r, Shelf, Shelf, Lantern, new Vector3(x0 + 0.2f, 2.4f, 0.35f), 1f, SolidShape.Dome, new Vector3(0.35f, 0.2f, 0.35f));
        r.sign = "a glowing cap";
        KitBuildings.Inner(r, Lilac, Glow, x0, z0, w, d, 0.4f, high);
        r.Place(CapKit.Piece("lantern cap"), x0 + 0.8f, z0 + d - 0.8f, 0f);
        r.Place(CapKit.Piece("lantern cap"), x0 + w - 0.8f, z0 + d - 0.8f, 0f);
        r.Place(CapKit.Piece("tuff niche"), x0 + w * 0.5f, z0 + d - 0.65f, 180f);
        r.Place(CapKit.Piece("shelf bench"), x0 + 0.7f, z0 + d * 0.45f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 0.35f, z0 + d));
        r.Block(SolidShape.Dome, Lantern, new Vector3(stalk.x - 1.05f, stalk.y + 2.5f, stalk.z - 1.05f), new Vector3(stalk.x + 1.05f, stalk.y + 3.6f, stalk.z + 1.05f));
    }

    internal static void Dyer(KitRecipe r)
    {
        float x0 = Inset, z0 = 0.9f, w = r.frontage - Inset * 2f, d = r.depth - z0 - Inset, high = 2.9f;
        KitBuildings.Shell(r, Flesh, Tuff, Tuff, x0, z0, w, d, high, 0.45f, 0.4f, KitBuildings.Front(r, w, w * 0.5f, 2, 0.9f));
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        KitParts.FlatRoof(r, Tuff, Tuff, new Vector3(x0, high, z0), w, d, 0.2f, 0f, 0f);
        float roof = high + 0.2f;
        foreach (float fz in new[] { 0.3f, 0.7f })
            KitParts.Screen(r, Shelf, Dye, new Vector3(x0 + 0.3f, roof, z0 + d * fz), true, w - 0.6f, 2.2f, 2, 1, 0.08f);
        foreach (float px in new[] { x0 + w * 0.5f - 1.05f, x0 + w * 0.5f + 1.05f }) KitParts.Post(r, Shelf, new Vector3(px, 0f, 0.15f), 2.25f, 0.08f);
        r.Begin(KitPart.Panel, CityLooks.Cloth);
        r.Add(SolidShape.Box, CityLooks.Cloth, new Vector3(x0 + w * 0.5f, 2.35f, 0.5f), new Vector3(2.2f, 0.03f, 0.8f), Quaternion.Euler(18f, 0f, 0f));
        KitBuildings.Sign(r, Shelf, Shelf, Dye, new Vector3(x0 + 0.1f, 2.6f, 0.35f), 1f, SolidShape.Box, new Vector3(0.4f, 0.6f, 0.03f));
        r.sign = "a cloth";
        KitBuildings.Inner(r, Lilac, null, x0, z0, w, d, 0.45f, 0f);
        r.Place(CapKit.Piece("mushroom table"), x0 + w * 0.5f, z0 + d * 0.55f, 0f);
        r.Place(CapKit.Piece("tuff niche"), x0 + 1f, z0 + d - 0.7f, 180f);
        r.Place(CapKit.Piece("tuff niche"), x0 + w - 1f, z0 + d - 0.7f, 180f);
        r.Place(CapKit.Piece("puffball pouffe"), x0 + 0.85f, z0 + d * 0.4f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, roof, z0 + d));
        r.Block(SolidShape.Box, Dye, new Vector3(x0 + 0.3f, roof, z0 + d * 0.3f), new Vector3(x0 + w - 0.3f, roof + 2.2f, z0 + d * 0.7f));
    }

    internal static void FlourSeller(KitRecipe r)
    {
        float x0 = Inset, z0 = 0.6f, w = r.frontage - 1.8f, d = r.depth - z0 - Inset, high = 2.2f;
        KitBuildings.Shell(r, Flesh, null, Tuff, x0, z0, w, d, high, 0.45f, 0.3f, new[] { new KitOpening(w * 0.5f - 0.55f, 1.1f, 2.1f) });
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        KitParts.Tower(r, Puff, Puff, new Vector3(x0 + w * 0.5f, high, z0 + d * 0.5f), w + 0.3f, d + 0.3f, 2.8f, TowerHead.Dome, 2.8f);
        float ox = x0 + w + 0.6f, oz = z0 + d * 0.55f;
        r.Begin(KitPart.Tub, Tuff);
        r.Add(SolidShape.Dome, Tuff, new Vector3(ox, 0.7f, oz), new Vector3(1.1f, 1.4f, 1.8f), Quaternion.identity);
        KitParts.Tower(r, Tuff, null, new Vector3(ox, 0f, oz + 0.7f), 0.5f, 0.5f, 4.6f, TowerHead.None, 0f);
        KitBuildings.Sign(r, Shelf, Shelf, Puff, new Vector3(x0 + 0.1f, 2.2f, 0.35f), 1f, SolidShape.Dome, new Vector3(0.45f, 0.25f, 0.3f));
        r.sign = "a loaf";
        KitBuildings.Inner(r, Lilac, null, x0, z0, w, d, 0.45f, 0f);
        r.Place(CapKit.Piece("quern"), x0 + 0.95f, z0 + d - 0.95f, 0f);
        r.Place(CapKit.Piece("spore sieve"), x0 + w - 1.05f, z0 + d - 0.95f, 180f);
        r.Place(CapKit.Piece("mushroom table"), x0 + 1f, z0 + 1.4f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Puff, new Vector3(x0 - 0.15f, high, z0 - 0.15f), new Vector3(x0 + w + 0.15f, high + 2.8f, z0 + d + 0.15f));
        r.Block(SolidShape.Box, Tuff, new Vector3(ox - 0.55f, 0f, oz - 0.9f), new Vector3(ox + 0.55f, 4.6f, oz + 0.95f));
    }

    internal static void EelSeller(KitRecipe r)
    {
        float x0 = Inset, z0 = 1.5f, w = r.frontage - Inset * 2f, d = r.depth - z0 - Inset, high = 2.3f, door = 1.1f;
        var front = new[] { new KitOpening(door - 0.55f, 1.1f, 2.1f), new KitOpening(door + 0.9f, w - door - 1.5f, 1f, 0.9f) };
        KitBuildings.Shell(r, Flesh, null, Tuff, x0, z0, w, d, high, 0.4f, 0.3f, front);
        r.Door(x0 + door, 1.1f, 2.1f, z0);
        r.Begin(KitPart.Plank, Shelf);
        r.Add(SolidShape.Box, Shelf, new Vector3(x0 + w * 0.5f, high + 0.6f, z0 + d * 0.5f - 0.4f), new Vector3(w + 0.3f, 0.12f, d + 1f), Quaternion.Euler(12f, 0f, 0f));
        KitParts.Tub(r, Tuff, new Vector3(x0 + w * 0.62f, 0f, 0.75f), 1.1f, 0.6f);
        float rx0 = x0 + w * 0.62f - 1.1f, rx1 = x0 + w - 0.15f;
        foreach (float px in new[] { rx0, rx1 }) KitParts.Post(r, Shelf, new Vector3(px, 0f, 0.25f), 2.4f, 0.1f);
        KitParts.Beam(r, Shelf, new Vector3(rx0, 2.3f, 0.25f), new Vector3(rx1, 2.3f, 0.25f), 0.07f);
        for (int i = 0; i < 4; i++)
        {
            r.Begin(KitPart.Panel, Puff);
            r.Add(SolidShape.Round, Puff, new Vector3(rx0 + (rx1 - rx0) * (i + 0.5f) / 4f, 1.9f, 0.25f), new Vector3(0.06f, 0.75f, 0.06f), Quaternion.identity);
        }
        KitBuildings.Sign(r, Shelf, Shelf, Puff, new Vector3(x0 + w - 0.1f, 2.6f, 0.3f), -1f, SolidShape.Round, new Vector3(0.08f, 0.5f, 0.08f));
        r.sign = "an eel";
        KitBuildings.Inner(r, Lilac, null, x0, z0, w, d, 0.4f, 0f);
        r.Place(CapKit.Piece("mushroom table"), x0 + w * 0.6f, z0 + 1.2f, 0f);
        r.Place(CapKit.Piece("tuff niche"), x0 + w - 0.9f, z0 + d - 0.65f, 180f);
        r.Place(CapKit.Piece("shelf bench"), x0 + 1.4f, z0 + d - 0.7f, 180f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 0.4f, z0 + d));
    }

    internal static void Inn(KitRecipe r)
    {
        float x0 = 1f, z0 = 0.8f, w = r.frontage - 2f, d = r.depth - 1.6f, high = 3f, cx = x0 + w * 0.5f, cz = z0 + d * 0.5f;
        var front = new[] { new KitOpening(w * 0.5f - 0.6f, 1.2f, 2.2f), new KitOpening(0.5f, 0.8f, 0.9f, 1f), new KitOpening(w - 1.3f, 0.8f, 0.9f, 1f) };
        KitBuildings.Shell(r, Flesh, Tuff, Tuff, x0, z0, w, d, high, 0.5f, 0.4f, front);
        r.Door(cx, 1.2f, 2.2f, z0);
        KitParts.Tower(r, Flesh, SkinOf(r), new Vector3(cx, high, cz), r.frontage - 0.4f, r.depth - 0.2f, 3.6f, TowerHead.Dome, 3.6f);
        KitParts.Stair(r, Shelf, null, new Vector3(x0 + w + 0.05f, 0f, z0 + 1.2f), r.frontage - x0 - w - 0.15f, 3.6f, 0f, high, true);
        KitBuildings.Sign(r, Shelf, Shelf, Tuff, new Vector3(x0 + 0.1f, 2.6f, 0.35f), -1f, SolidShape.Round, new Vector3(0.2f, 0.25f, 0.2f));
        r.sign = "a cup";
        KitBuildings.Inner(r, Lilac, Glow, x0, z0, w, d, 0.5f, high);
        KitParts.Tower(r, Tuff, SkinOf(r), new Vector3(cx, 0f, z0 + d * 0.62f), 0.8f, 0.8f, high + 6f, TowerHead.Dome, 1.2f, 3.5f);
        r.Place(CapKit.Piece("mushroom table"), x0 + 1.3f, z0 + d * 0.62f, 0f);
        r.Place(CapKit.Piece("puffball pouffe"), x0 + 1.3f, z0 + d * 0.62f - 0.9f, 0f);
        r.Place(CapKit.Piece("tuff stove"), x0 + w - 1.2f, z0 + d - 1.1f, 180f);
        r.Place(CapKit.Piece("shelf bench"), x0 + 1.5f, z0 + d - 0.85f, 180f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, SkinOf(r), new Vector3(0.2f, high, 0.1f), new Vector3(r.frontage - 0.2f, high + 3.6f, r.depth - 0.1f));
        r.Block(SolidShape.Dome, SkinOf(r), new Vector3(cx - 1.4f, high + 4.8f, z0 + d * 0.62f - 1.4f), new Vector3(cx + 1.4f, high + 6f, z0 + d * 0.62f + 1.4f));
    }
}
