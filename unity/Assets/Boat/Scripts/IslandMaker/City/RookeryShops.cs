using UnityEngine;
using static RookeryKit;

// The cliff city's shops and its inn (RookeryKit): eggs, feathers, guano, fish.
public static class RookeryShops
{
    const string Id = "rookery";
    const float Inset = 0.3f;

    internal static void EggSeller(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, face = r.depth - 1.2f, high = 4.2f, shade = 2.3f;
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, face), new Vector3(x0 + w, high, r.depth - 0.1f));
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(x0 + w - 1.8f, 0f, face - 0.02f), new Vector3(x0 + w - 0.9f, 1.9f, face));
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(x0 - 0.1f, high, face - 0.3f), new Vector3(x0 + w + 0.1f, high + 0.2f, r.depth - 0.1f));
        KitParts.Post(r, Scrub, new Vector3(x0 + 0.15f, 0f, 0.45f), shade, 0.1f);
        KitParts.Post(r, Scrub, new Vector3(x0 + w - 0.15f, 0f, 0.45f), shade, 0.1f);
        KitParts.Beam(r, Scrub, new Vector3(x0 + 0.1f, shade, 0.45f), new Vector3(x0 + w - 0.1f, shade, 0.45f), 0.07f);
        r.Begin(KitPart.Pitch, Tussock);
        r.Add(SolidShape.Box, Tussock, new Vector3(x0 + w * 0.5f, shade + 0.25f, (face + 0.3f) * 0.5f), new Vector3(w, 0.15f, face - 0.3f), Quaternion.Euler(-6f, 0f, 0f), 400);
        r.Door(x0 + w * 0.5f, 1.6f, 2.1f, 0.3f);
        KitBuildings.Sign(r, Scrub, Basalt, Egg, new Vector3(x0 + 0.3f, 2.2f, Inset), 1f, SolidShape.Dome, new Vector3(0.24f, 0.3f, 0.24f));
        r.sign = "an egg";
        KitBuildings.Inner(r, Burrow, null, x0, 0.3f, w, face - 0.3f, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "egg stall"), x0 + 1.5f, face - 0.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + w - 0.6f, face - 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + 0.6f, 0.9f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, face), new Vector3(x0 + w, high + 0.2f, r.depth - 0.1f));
        r.Block(SolidShape.Box, Tussock, new Vector3(x0, shade - 0.1f, 0.3f), new Vector3(x0 + w, shade + 0.6f, face));
    }

    internal static void FeatherSeller(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1f, d = r.depth - z0 - Inset, high = 2.6f, roof = high + 0.25f, frame = 2.5f, door = 1f;
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(x0, 0f, z0), true, w, high, 0.5f, 0.4f, new KitOpening(door - KitBuildings.DoorWide * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh), new KitOpening(w - 2.4f, 1.6f, 1f, 1f));
        r.Door(x0 + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0 + d - 0.4f), new Vector3(x0 + w, high, z0 + d));
        RookeryKit.Rock(r, x0, z0 + 0.5f, w, d - 0.9f, high);
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(x0 - 0.1f, high, z0 - 0.4f), new Vector3(x0 + w + 0.1f, roof, z0 + d));
        foreach (float z in new[] { z0 + 0.5f, z0 + d - 0.6f })
        {
            KitParts.Post(r, Scrub, new Vector3(x0 + 0.2f, roof, z), frame, 0.08f);
            KitParts.Post(r, Scrub, new Vector3(x0 + w - 0.2f, roof, z), frame, 0.08f);
            KitParts.Beam(r, Scrub, new Vector3(x0 + 0.15f, roof + frame - 0.05f, z), new Vector3(x0 + w - 0.15f, roof + frame - 0.05f, z), 0.06f);
            KitParts.Panel(r, Feather, new Vector3(x0 + 0.35f, roof + frame - 0.9f, z - 0.03f), new Vector3(x0 + w - 0.35f, roof + frame - 0.12f, z + 0.03f));
        }
        KitBuildings.Sign(r, Scrub, Basalt, Feather, new Vector3(x0 + 0.1f, 2.4f, Inset), 1f, SolidShape.Prism, new Vector3(0.12f, 0.6f, 0.04f));
        r.sign = "a feather";
        KitBuildings.Inner(r, Burrow, null, x0, z0, w, d, 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "feather bed"), x0 + w - 1.4f, z0 + d - 0.95f, 0f);
        r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + 0.9f, z0 + d - 0.75f, 0f);
        r.Place(KitBuildings.Furniture(Id, "egg basket"), x0 + 1.6f, z0 + d - 0.75f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, roof, z0 + d));
        r.Block(SolidShape.Box, Feather, new Vector3(x0 + 0.2f, roof, z0 + 0.4f), new Vector3(x0 + w - 0.2f, roof + frame, z0 + d - 0.5f));
    }

    internal static void GuanoTrader(KitRecipe r)
    {
        float x0 = Inset, bw = 3.8f, z0 = 0.6f, d = r.depth - z0 - Inset, high = 2.8f, scale = x0 + bw + 1.1f;
        KitBuildings.Shell(r, Basalt, Guano, null, x0, z0, bw, d, high, 0.5f, 0f, new[] { new KitOpening(0.6f, 1.6f, 2.2f) });
        r.Door(x0 + 1.4f, 1.6f, 2.2f, z0);
        KitParts.FlatRoof(r, Basalt, Guano, new Vector3(x0 - 0.1f, high, z0 - 0.1f), bw + 0.2f, d + 0.2f, 0.2f, 0.3f, 0.2f);
        KitParts.Post(r, Scrub, new Vector3(scale, 0f, 1f), 2f, 0.1f);
        KitParts.Beam(r, Scrub, new Vector3(scale - 0.6f, 1.95f, 1f), new Vector3(scale + 0.6f, 1.95f, 1f), 0.06f);
        foreach (float x in new[] { scale - 0.55f, scale + 0.55f })
        {
            KitParts.Beam(r, CityLooks.Rope, new Vector3(x, 1.92f, 1f), new Vector3(x, 1.2f, 1f), 0.02f);
            KitParts.Tub(r, Scrub, new Vector3(x, 0.9f, 1f), 0.4f, 0.3f);
        }
        r.Begin(KitPart.Panel, CityLooks.Cloth);
        for (int k = 0; k < 5; k++)
        {
            float x = x0 + bw + 0.3f + (k % 2) * 0.65f, y = (k / 2) * 0.4f, z = 2f + (k / 2) * 0.15f;
            if (k == 4) x += 0.3f;
            r.Box(CityLooks.Cloth, new Vector3(x, y, z), new Vector3(x + 0.6f, y + 0.4f, z + 0.9f));
        }
        KitBuildings.Sign(r, Scrub, Basalt, CityLooks.Cloth, new Vector3(x0 + bw - 0.1f, 2.6f, z0 - 0.1f), -1f, SolidShape.Box, new Vector3(0.3f, 0.35f, 0.2f));
        r.sign = "a sack";
        KitBuildings.Inner(r, Burrow, null, x0, z0, bw, d, 0.5f, 0f);
        r.Begin(KitPart.Panel, CityLooks.Cloth);
        r.Box(CityLooks.Cloth, new Vector3(x0 + 0.55f, 0.05f, z0 + d - 1.3f), new Vector3(x0 + 1.15f, 0.45f, z0 + d - 0.55f));
        r.Place(KitBuildings.Furniture(Id, "basalt table"), x0 + bw - 1.2f, z0 + d - 1f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Basalt, new Vector3(x0, 0f, z0), new Vector3(x0 + bw, high + 0.5f, z0 + d));
        r.Block(SolidShape.Box, CityLooks.Cloth, new Vector3(x0 + bw + 0.3f, 0f, 0.9f), new Vector3(r.frontage - 0.05f, 2f, 3.2f));
    }

    internal static void Fishmonger(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1.2f, d = r.depth - z0 - Inset, high = 2.4f, pier = 0.7f, lintel = high + 0.35f, cx = x0 + w * 0.5f;
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + pier, high, z0 + 0.7f));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0 + w - pier, 0f, z0), new Vector3(x0 + w, high, z0 + 0.7f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(x0 - 0.1f, high, z0 - 0.2f), new Vector3(x0 + w + 0.1f, lintel, z0 + 0.8f));
        RookeryKit.Rock(r, x0, z0 + 0.7f, w, d - 1.1f, lintel);
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, lintel, z0), new Vector3(x0 + w, lintel + 0.6f, z0 + d - 0.4f));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0 + d - 0.4f), new Vector3(x0 + w, 5.5f, z0 + d));
        r.Door(cx, w - pier * 2f - 0.2f, high - 0.1f, z0);
        foreach (float x in new[] { x0 + 0.2f, x0 + w - 1.8f })
        {
            KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(x + 0.5f, 0f, 0.4f), new Vector3(x + 1.1f, 0.75f, 0.9f));
            KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(x, 0.75f, 0.3f), new Vector3(x + 1.6f, 0.88f, 1f));
        }
        KitParts.Tub(r, Scrub, new Vector3(x0 + 0.6f, 0.88f, 0.65f), 0.45f, 0.25f);
        KitParts.Tub(r, Scrub, new Vector3(x0 + w - 0.6f, 0.88f, 0.65f), 0.45f, 0.25f);
        KitBuildings.Sign(r, Scrub, Basalt, Guano, new Vector3(x0 + 0.3f, 2.3f, Inset), 1f, SolidShape.Prism, new Vector3(0.5f, 0.18f, 0.06f));
        r.sign = "a fish";
        KitBuildings.Inner(r, Burrow, null, x0, z0, w, d, 0.4f, 0f);
        r.Place(KitBuildings.Furniture(Id, "cistern"), x0 + w - 1.1f, z0 + d - 1.05f, 0f);
        r.Place(KitBuildings.Furniture(Id, "basalt table"), x0 + 1.2f, z0 + d - 0.85f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, lintel + 0.6f, z0 + d));
        r.Block(SolidShape.Box, Guano, new Vector3(x0, lintel + 0.6f, z0 + d - 0.4f), new Vector3(x0 + w, 5.5f, z0 + d));
    }

    internal static void Inn(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1.2f, d = r.depth - z0 - Inset, high = 5.8f, deck = 2.9f;
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(x0, 0f, z0), true, w, high, 0.5f, 0.4f, KitBuildings.Front(r, w, w * 0.5f, 3, 1f, 3.6f));
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        RookeryKit.Cave(r, x0, z0, w, d, high);
        RookeryKit.Rock(r, x0, z0 + 0.5f, w, d - 0.9f, high);
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(x0 - 0.1f, high, z0 - 0.4f), new Vector3(x0 + w + 0.1f, high + 0.25f, z0 + 0.5f));
        float landing = x0 + 4.5f;
        KitParts.Decking(r, Scrub, new Vector3(x0 + 0.4f, deck, 0.2f), landing - x0 - 0.4f, z0 - 0.2f, 0.08f, 0.3f, false);
        foreach (float x in new[] { x0 + 1.4f, x0 + 2.6f })
            KitParts.Beam(r, Scrub, new Vector3(x, deck - 0.6f, z0), new Vector3(x, deck, 0.35f), 0.08f);
        foreach (float x in new[] { x0 + 0.45f, landing - 0.05f })
            KitParts.Post(r, Scrub, new Vector3(x, deck + 0.08f, 0.25f), 0.9f, 0.06f);
        KitParts.Beam(r, Scrub, new Vector3(x0 + 0.4f, deck + 0.95f, 0.25f), new Vector3(landing, deck + 0.95f, 0.25f), 0.05f);
        KitParts.Stair(r, Basalt, Guano, new Vector3(landing, 0f, 0.3f), 0.8f, x0 + w - 0.3f - landing, 0f, deck + 0.08f, false, false);
        KitBuildings.Sign(r, Scrub, Basalt, Guano, new Vector3(x0 + 0.1f, 2.75f, Inset), 1f, SolidShape.Round, new Vector3(0.22f, 0.25f, 0.22f));
        r.sign = "a cup";
        KitBuildings.Inner(r, Burrow, null, x0, z0, w, d, 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "basalt hearth"), x0 + 1.4f, z0 + d - 0.95f, 180f);
        r.Place(KitBuildings.Furniture(Id, "basalt table"), x0 + w * 0.5f, z0 + d * 0.5f + 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "basalt seat"), x0 + w * 0.5f, z0 + d - 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "feather bed"), x0 + w - 1.5f, z0 + d - 0.95f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil bowl"), x0 + 0.8f, z0 + 0.9f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 1.5f, z0 + d));
        r.Block(SolidShape.Box, Scrub, new Vector3(x0 + 0.4f, 0f, 0.2f), new Vector3(x0 + w - 0.3f, deck + 1f, z0));
    }
}
