using UnityEngine;
using static RookeryKit;

// Where the cliff city works and stores (RookeryKit): the slip in its cave, the guano store, the rope lift, the egg cellar, the net loft, the rock store, the fish landing.
public static class RookeryWorkBuildings
{
    const string Id = "rookery";
    const float Inset = 0.3f;

    internal static void CaveSlip(KitRecipe r)
    {
        var ship = ShipBerth.Needs;
        float wide = r.frontage, deep = r.depth, cx = wide * 0.5f, keel = 0.6f, side = 0.8f;
        float sx0 = cx - ship.x * 0.5f - 0.1f, sx1 = cx + ship.x * 0.5f + 0.1f, sz1 = deep - 0.6f, sz0 = sz1 - ship.z - 0.4f, top = keel + ship.y + 0.2f;
        float cave = Mathf.Max(deep * 0.5f, sz0 + 6f), roof = top + 0.6f, rock = roof + 2.4f;
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(0f, 0f, 0.3f), true, wide, roof, 0.6f, 0.4f,
            new KitOpening(cx - 0.7f, 1.4f, 2.4f), new KitOpening(2.2f, 1.2f, 1.6f, 3.6f), new KitOpening(wide - 3.4f, 1.2f, 1.6f, 3.6f));
        r.Door(cx, 1.4f, 2.4f, 0.3f);
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, 0f, 0.9f), new Vector3(side, rock, cave));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(wide - side, 0f, 0.9f), new Vector3(wide, rock, cave));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, roof, 0.3f), new Vector3(wide, rock, cave));
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0f, 0f, cave), new Vector3(0.4f, 1f, deep));
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(wide - 0.4f, 0f, cave), new Vector3(wide, 1f, deep));
        KitParts.Floor(r, Basalt, new Vector3(sx0 - 0.6f, 0f, 0.9f), new Vector3(sx1 + 0.6f, 0.1f, deep));
        KitParts.Plank(r, CityLooks.FreshPlank, new Vector3(cx - 1.3f, 0.1f, sz0 - 1f), new Vector3(cx - 0.9f, 0.3f, deep));
        KitParts.Plank(r, CityLooks.FreshPlank, new Vector3(cx + 0.9f, 0.1f, sz0 - 1f), new Vector3(cx + 1.3f, 0.3f, deep));
        for (float z = sz0 + 0.5f; z < sz1 - 0.6f; z += 2.4f)
            KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(cx - 0.45f, 0.1f, z), new Vector3(cx + 0.45f, keel, z + 0.6f));
        for (int k = 0; k < 5; k++)
        {
            float z = sz0 + 2f + k * (sz1 - sz0 - 4f) / 4f;
            KitParts.Beam(r, Scrub, new Vector3(sx0 - 1.7f, 0.1f, z), new Vector3(sx0 - 0.15f, 3.2f, z), 0.14f);
            KitParts.Beam(r, Scrub, new Vector3(sx1 + 1.7f, 0.1f, z), new Vector3(sx1 + 0.15f, 3.2f, z), 0.14f);
        }
        var windlass = KitBuildings.Furniture(Id, "windlass");
        r.Place(windlass, 2f, 2.4f, 0f, 0f);
        r.Place(windlass, wide - 2f, 2.4f, 0f, 0f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(2f, 0.7f, 2.9f), new Vector3(cx - 0.3f, 0.5f, sz0 - 0.3f), 0.03f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(wide - 2f, 0.7f, 2.9f), new Vector3(cx + 0.3f, 0.5f, sz0 - 0.3f), 0.03f);
        r.Place(KitBuildings.Furniture(Id, "oil bowl"), side + 0.4f, cave - 1.5f, 0f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil bowl"), wide - side - 0.4f, cave - 1.5f, 0f, 0f);
        float stack = sx0 - 1.9f;
        KitParts.Beam(r, Scrub, new Vector3(0.6f, 0.1f, cave + 1.5f), new Vector3(stack, 0.1f, cave + 1.5f), 0.12f, false);
        KitParts.Beam(r, Scrub, new Vector3(0.6f, 0.1f, cave + 6.5f), new Vector3(stack, 0.1f, cave + 6.5f), 0.12f, false);
        for (int k = 0; k < 4; k++)
            KitParts.Plank(r, CityLooks.FreshPlank, new Vector3(0.6f, 0.17f + k * 0.22f, cave + 1f), new Vector3(stack, 0.37f + k * 0.22f, cave + 7f));
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(wide - 1.2f, 0f, cave + 2f), 0.7f, 0.9f);
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(wide - 1.2f, 0f, cave + 3f), 0.7f, 0.9f);
        KitParts.Beam(r, Scrub, new Vector3(wide - 1.1f, 0.15f, cave + 4.5f), new Vector3(wide - 1.1f, 0.15f, cave + 10f), 0.3f);
        r.ShipOn(new Vector3(sx0, keel, sz0), new Vector3(sx1, top, sz1));
        r.Block(SolidShape.Box, Guano, new Vector3(0f, 0f, 0.3f), new Vector3(wide, rock, cave));
        r.Block(SolidShape.Box, Basalt, new Vector3(sx0 - 0.6f, 0f, cave), new Vector3(sx1 + 0.6f, 1f, deep));
    }

    internal static void GuanoStore(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1.8f, d = r.depth - z0 - Inset, high = 3.4f;
        KitParts.Wall(r, Basalt, Guano, null, new Vector3(x0, 0f, z0), true, w, high, 0.6f, 0f, new KitOpening(w * 0.5f - 1.4f, 2.8f, 2.6f));
        r.Door(x0 + w * 0.5f, 2.8f, 2.6f, z0);
        RookeryKit.Cave(r, x0, z0, w, d, high);
        KitParts.Floor(r, Burrow, new Vector3(x0, 0f, Inset), new Vector3(x0 + w, 0.06f, z0));
        r.Begin(KitPart.Floor, Guano);
        r.Add(SolidShape.Dome, Guano, new Vector3(x0 + 1.3f, 0.43f, 1.05f), new Vector3(2f, 0.75f, 1.2f), Quaternion.identity);
        r.Begin(KitPart.Panel, CityLooks.Cloth);
        for (int k = 0; k < 4; k++)
        {
            float x = x0 + w - 1.6f + (k % 2) * 0.7f, y = 0.06f + (k / 2) * 0.4f;
            r.Box(CityLooks.Cloth, new Vector3(x, y, 0.5f + (k / 2) * 0.2f), new Vector3(x + 0.6f, y + 0.4f, 1.4f));
        }
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 1.5f, z0 + d));
    }

    internal static void RopeLiftHouse(KitRecipe r)
    {
        float c = r.frontage * 0.5f, high = 12f, back = r.depth, mid = r.depth * 0.45f, face = 3.4f;
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, 0f, back - 0.3f), new Vector3(r.frontage, face, back));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0.2f, 0f, back - 1.5f), new Vector3(0.6f, 2.2f, back - 1.1f));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(r.frontage - 0.6f, 0f, back - 1.5f), new Vector3(r.frontage - 0.2f, 2.2f, back - 1.1f));
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(0.2f, 2.2f, back - 1.5f), new Vector3(r.frontage - 0.2f, 2.45f, back - 0.3f));
        foreach (var f in new[] { new Vector3(0.3f, 0f, mid), new Vector3(r.frontage - 0.3f, 0f, mid), new Vector3(c, face, back - 0.15f) })
            KitParts.Beam(r, Scrub, f, new Vector3(c, high, mid), 0.2f);
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(c - 0.9f, high - 1.3f, mid - 0.9f), new Vector3(c + 0.9f, high - 1.1f, mid + 0.9f));
        r.Begin(KitPart.Pitch, Tussock);
        r.Add(SolidShape.Dome, Tussock, new Vector3(c, high + 0.4f, mid), new Vector3(2.4f, 1.2f, 2.4f), Quaternion.identity);
        KitParts.Lashing(r, new Vector3(c, high - 0.1f, mid), 0.3f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(c, high - 0.2f, mid), new Vector3(c, 1.4f, mid), 0.03f);
        r.Begin(KitPart.Tub, Scrub);
        r.Add(SolidShape.Round, Scrub, new Vector3(c, 1f, mid), new Vector3(1f, 0.8f, 1f), Quaternion.identity);
        r.Place(KitBuildings.Furniture(Id, "windlass"), c, back - 0.8f, 180f, 0f);
        KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(0.1f, 0f, 0.1f), new Vector3(r.frontage - 0.1f, 0.12f, back - 1.5f));
        r.Door(c, 1.6f, 2.4f, 0.4f);
        r.Block(SolidShape.Pyramid, Scrub, new Vector3(0.3f, 0f, mid - 0.6f), new Vector3(r.frontage - 0.3f, high, back - 0.3f));
        r.Block(SolidShape.Cone, Tussock, new Vector3(c - 1.2f, high - 0.2f, mid - 1.2f), new Vector3(c + 1.2f, high + 1f, mid + 1.2f));
        r.Block(SolidShape.Box, Guano, new Vector3(0f, 0f, back - 1.5f), new Vector3(r.frontage, face, back));
    }

    internal static void EggCellar(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1.3f, d = r.depth - z0 - Inset, high = 2f;
        KitBuildings.Shell(r, Guano, Basalt, null, x0, z0, w, d, high, 0.45f, 0f, new[] { new KitOpening(w * 0.5f - 0.45f, 0.9f, 1.8f) });
        r.Door(x0 + w * 0.5f, 0.9f, 1.8f, z0);
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, 0f, z0 + d), new Vector3(r.frontage, 4.6f, r.depth));
        r.Begin(KitPart.Pitch, Tussock);
        r.Add(SolidShape.Dome, Tussock, new Vector3(x0 + w * 0.5f, high + 0.55f, z0 + d * 0.5f), new Vector3(w + 0.3f, 1.1f, d + 0.3f), Quaternion.identity);
        var cleit = KitBuildings.Furniture(Id, "cleit");
        r.Place(cleit, x0 + 0.9f, 0.75f, 0f, 0f);
        r.Place(cleit, x0 + w - 0.9f, 0.75f, 0f, 0f);
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, r.depth));
        r.Block(SolidShape.Dome, Tussock, new Vector3(x0 - 0.15f, high, z0 - 0.15f), new Vector3(x0 + w + 0.15f, high + 1.1f, z0 + d + 0.15f));
    }

    internal static void NetLoft(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 0.9f, d = r.depth - z0 - Inset, low = 2.8f, loft = 3.05f, top = 5.45f, cx = x0 + w * 0.5f;
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(x0, 0f, z0), true, w, low, 0.5f, 0.4f, KitBuildings.Front(r, w, w * 0.5f, 2, 1f));
        r.Door(cx, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0 + d - 0.4f), new Vector3(x0 + w, 6.4f, z0 + d));
        RookeryKit.Rock(r, x0, z0 + 0.5f, w, d - 0.9f, low);
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(x0 - 0.1f, low, z0), new Vector3(x0 + w + 0.1f, loft, z0 + d - 0.4f));
        foreach (float x in new[] { x0 + 0.2f, x0 + w - 0.2f })
            foreach (float z in new[] { z0 + 0.2f, z0 + d - 0.6f })
                KitParts.Post(r, Scrub, new Vector3(x, loft, z), top - loft, 0.1f);
        KitParts.Beam(r, Scrub, new Vector3(x0, top - 0.05f, z0 + 0.2f), new Vector3(x0 + w, top - 0.05f, z0 + 0.2f), 0.08f);
        KitParts.Panel(r, CityLooks.Rope, new Vector3(x0 + 0.3f, 3.4f, z0 + 0.18f), new Vector3(cx - 0.2f, top - 0.15f, z0 + 0.22f));
        KitParts.Panel(r, CityLooks.Rope, new Vector3(cx + 0.3f, 3.9f, z0 + 0.18f), new Vector3(x0 + w - 0.3f, top - 0.15f, z0 + 0.22f));
        r.Begin(KitPart.Pitch, Tussock);
        r.Add(SolidShape.Box, Tussock, new Vector3(cx, top + 0.15f, z0 + (d - 0.4f) * 0.5f), new Vector3(w + 0.2f, 0.15f, d - 0.5f), Quaternion.Euler(-8f, 0f, 0f), 400);
        KitParts.Beam(r, Scrub, new Vector3(cx, 5.1f, z0 + 0.4f), new Vector3(cx, 5.1f, 0.15f), 0.1f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, 5.05f, 0.2f), new Vector3(cx, 3.4f, 0.2f), 0.03f);
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, loft, z0 + d));
        r.Block(SolidShape.Box, Scrub, new Vector3(x0, loft, z0), new Vector3(x0 + w, top + 0.3f, z0 + d));
    }

    internal static void RockStore(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1.4f, d = r.depth - z0 - Inset, high = 6.6f, cx = x0 + w * 0.5f;
        var front = new[] { new KitOpening(w * 0.5f - 1.2f, 2.4f, 2.6f), new KitOpening(w * 0.5f - 0.7f, 1.4f, 1.8f, 3.6f), new KitOpening(1.2f, 0.8f, 1f, 3.8f), new KitOpening(w - 2f, 0.8f, 1f, 3.8f) };
        KitParts.Wall(r, Guano, Basalt, Basalt, new Vector3(x0, 0f, z0), true, w, high, 0.6f, 0.4f, front);
        r.Door(cx, 2.4f, 2.6f, z0);
        RookeryKit.Cave(r, x0, z0, w, d, high);
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0, 0f, z0 + 0.6f), new Vector3(x0 + 0.6f, high, z0 + d - 0.4f));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(x0 + w - 0.6f, 0f, z0 + 0.6f), new Vector3(x0 + w, high, z0 + d - 0.4f));
        KitBuildings.Slab(r, KitPart.FlatRoof, Basalt, new Vector3(cx - 1.2f, 3.45f, z0 - 0.9f), new Vector3(cx + 1.2f, 3.6f, z0));
        KitParts.Beam(r, Scrub, new Vector3(cx, 5.8f, z0 + 0.4f), new Vector3(cx, 5.8f, 0.3f), 0.14f);
        KitParts.Lashing(r, new Vector3(cx, 5.8f, 0.4f), 0.14f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, 5.75f, 0.4f), new Vector3(cx, 3.8f, 0.4f), 0.03f);
        r.Place(KitBuildings.Furniture(Id, "cleit"), x0 + 1f, 0.8f, 0f, 0f);
        r.Block(SolidShape.Box, Guano, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 1.5f, z0 + d));
        r.Block(SolidShape.Box, Basalt, new Vector3(cx - 1.2f, 3.45f, z0 - 0.9f), new Vector3(cx + 1.2f, 3.6f, z0));
    }

    internal static void FishLanding(KitRecipe r)
    {
        float wide = r.frontage, deep = r.depth, rack0 = deep * 0.55f, rack1 = deep * 0.8f;
        KitParts.Floor(r, Basalt, new Vector3(0.3f, 0f, 0.3f), new Vector3(wide - 0.3f, 0.15f, deep));
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0.3f, 0f, 2.5f), new Vector3(0.6f, 0.5f, deep));
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(wide - 0.6f, 0f, 2.5f), new Vector3(wide - 0.3f, 0.5f, deep));
        r.Door(1.8f, 1.4f, 2.2f, 0.3f, 0.15f);
        r.Place(KitBuildings.Furniture(Id, "windlass"), wide - 1.4f, 1.2f, 0f, 0.15f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(wide - 1.4f, 0.85f, 1.7f), new Vector3(wide * 0.5f, 0.3f, rack1), 0.03f);
        KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(0.8f, 0.15f, deep * 0.32f), new Vector3(1.2f, 0.8f, deep * 0.32f + 0.7f));
        KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(2.4f, 0.15f, deep * 0.32f), new Vector3(2.8f, 0.8f, deep * 0.32f + 0.7f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0.7f, 0.8f, deep * 0.32f - 0.05f), new Vector3(2.9f, 0.92f, deep * 0.32f + 0.75f));
        for (int k = 0; k < 3; k++) KitParts.Tub(r, Scrub, new Vector3(3.5f + k * 0.55f, 0.15f, deep * 0.32f + 0.35f), 0.45f, 0.45f);
        foreach (float x in new[] { 1f, wide - 1f })
            foreach (float z in new[] { rack0, rack1 })
                KitParts.Post(r, Scrub, new Vector3(x, 0.15f, z), 2.2f, 0.1f);
        foreach (float z in new[] { rack0, rack1 })
            KitParts.Beam(r, Scrub, new Vector3(0.95f, 2.3f, z), new Vector3(wide - 0.95f, 2.3f, z), 0.08f);
        for (float x = 1.6f; x < wide - 1.2f; x += 0.9f)
            KitParts.Beam(r, CityLooks.Rope, new Vector3(x, 2.25f, rack0), new Vector3(x, 2.25f, rack1), 0.02f);
        r.Block(SolidShape.Box, Basalt, new Vector3(0.3f, 0f, 0.3f), new Vector3(wide - 0.3f, 0.5f, deep));
        r.Block(SolidShape.Box, Scrub, new Vector3(0.95f, 0.15f, rack0), new Vector3(wide - 0.95f, 2.35f, rack1));
    }
}
