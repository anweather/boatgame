using UnityEngine;

// The white grid on the salt pans (C31; the design's A.3): walls of cut salt crust with salt-pillar corners, gypsum panes for windows, date-palm beams, flat roofs, saltbush shade mats and the pink of the brine's pigment; the courtyard house with its windcatcher, the stepped salt store, the salting house, the dike-crossing market, the brine boiler, the glass kiln, the dike gatehouse and the windcatcher; and its furniture, salt-block benches, palm-rope string beds, low palm tables, salt crocks and palm chests, gypsum-paned lanterns, a salt-block bread oven, stalls under pink awnings, the well's sweep, a brine trough, and its signs: a salted fish hung from a palm bracket over a board whose letters are painted in pink.
public static class SaltKit
{
    const string Id = "salt";
    const string Block = "salt.saltblock", Pillar = "salt.pillar", Gypsum = "salt.gypsum", Sand = "salt.saltsand", Palm = "salt.datepalm", Bush = "salt.saltbush", Pink = "salt.pink";
    const float Thick = 0.5f, Inset = 0.3f;

    public static readonly KitCity City = new KitCity(Id, "salt", "city", "the white grid", "letters painted in the brine's pink on a whitened board",
        new[]
        {
            new KitType("courtyard house", BuildingRole.House, false, 12f, 12f, House, "one floor of salt block round a court, a flat roof, a slatted windcatcher turned to the wind, gypsum windows"),
            new KitType("salt store", BuildingRole.Great, true, 30f, 30f, Store, "the great building: a white mass stepped like a ziggurat for loading, the city's landmark, its hall of salt inside"),
            new KitType("dike market", BuildingRole.Market, true, 16f, 16f, Market, "the square where the great dikes cross: saltbush shade mats on palm posts over the stalls"),
            new KitType("salting house", BuildingRole.Shop, true, 8f, 16f, SaltingHouse, "a long shed where the catch is packed in salt: barrels, tables, a counter at the door"),
            new KitType("glass kiln", BuildingRole.Shop, true, 8f, 8f, Kiln, "a dome of salt block burning glasswort, the glassblower's bench before it"),
            new KitType("brine boiler", BuildingRole.Works, false, 8f, 6f, Boiler, "a fire under a shallow pan on salt-block walls, smoking under a palm frame"),
            new KitType("dike gatehouse", BuildingRole.Street, false, 6f, 4f, Gatehouse, "a low arch over a great dike's crossing, a flat roof with a parapet"),
            new KitType("windcatcher", BuildingRole.Street, false, 3f, 3f, Windcatcher, "a tall square tower slatted at the top, catching the wind down into a cistern"),
        },
        new[]
        {
            new KitType("salt bench", BuildingRole.Furniture, false, 1.6f, 0.5f, Bench, "a bench of three cut salt blocks against a wall; sit"),
            new KitType("string bed", BuildingRole.Furniture, false, 2f, 1f, Bed, "a palm frame strung with palm rope on four legs, cool to lie on; lie"),
            new KitType("palm table", BuildingRole.Furniture, false, 1.2f, 0.8f, Table, "a low table of palm boards, eaten at from cushions"),
            new KitType("salt crock", BuildingRole.Furniture, false, 0.6f, 0.6f, Crock, "a lidded jar cut from a salt pillar: the store"),
            new KitType("gypsum lantern", BuildingRole.Furniture, false, 0.4f, 0.4f, Lantern, "a palm frame paned with gypsum, an amber light"),
            new KitType("salt oven", BuildingRole.Furniture, false, 1.2f, 1.2f, Oven, "a bread oven of salt blocks with its fire mouth"),
            new KitType("pink stall", BuildingRole.Furniture, false, 2.2f, 1.4f, Stall, "a palm counter under a pink awning, salt in white heaps"),
            new KitType("well sweep", BuildingRole.Furniture, false, 3f, 1.4f, Sweep, "a salt-block well-head with a palm sweep and its bucket rope"),
            new KitType("brine trough", BuildingRole.Furniture, false, 1.6f, 0.6f, Trough, "a trough cut in salt where the pans' brine is drawn"),
            new KitType("barrel", BuildingRole.Furniture, false, 0.7f, 0.7f, Barrel, "a palm-staved barrel of salted fish"),
            new KitType("sign", BuildingRole.Furniture, false, 1.4f, 0.5f, SignPiece, "a salted fish hung from a palm bracket over a pink-lettered board"),
        });

    static void House(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = v.tall == 1 ? 3.6f : 3f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        var front = new[] { new KitOpening(door - KitBuildings.DoorWide * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh) };
        KitBuildings.Shell(r, Block, Pillar, null, Inset, Inset, w, d, high, Thick, 0f, front);
        r.Door(Inset + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        float court = Mathf.Min(w, d) * 0.4f, cx = Inset + w * 0.5f - court * 0.5f, cz = Inset + d * 0.5f - court * 0.5f;
        float ring = (w - court) * 0.5f - Thick;
        KitParts.FlatRoof(r, Sand, Block, new Vector3(Inset, high, Inset), w, cz - Inset, 0.25f, 0.6f, 0.2f);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(Inset, high, cz + court), w, Inset + d - cz - court, 0.25f, 0.6f, 0.2f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(Inset, high, cz), cx - Inset, court, 0.25f, 0f, 0f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(cx + court, high, cz), Inset + w - cx - court, court, 0.25f, 0f, 0f);
        KitParts.Screen(r, Palm, Gypsum, new Vector3(cx, 0f, cz - 0.1f), true, court, 2.2f, 3, 2);
        KitParts.Screen(r, Palm, Gypsum, new Vector3(cx, 0f, cz + court), true, court, 2.2f, 3, 2);
        float wx = v.door == 2 ? Inset + 1.6f : Inset + w - 1.6f;
        float tower = v.tall == 1 ? 6f : 4.5f;
        KitParts.Tower(r, Block, Palm, new Vector3(wx, high, Inset + d - 1.6f), 2.4f, 2.4f, tower, TowerHead.Slats, 1.5f);
        if (v.extra == 1) KitParts.Screen(r, Palm, Bush, new Vector3(Inset + 0.4f, high + 0.25f, Inset + 0.4f), true, 3f, 1.4f, 4, 1);
        r.Block(SolidShape.Box, Block, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high + 0.85f, Inset + d));
        r.Block(SolidShape.Box, Block, new Vector3(wx - 1.2f, high, Inset + d - 2.8f), new Vector3(wx + 1.2f, high + tower, Inset + d - 0.4f));
    }

    static void Store(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, step = 3f;
        int courses = 5;
        for (int k = 0; k < courses; k++)
        {
            float o = 0.3f + k * 2.6f;
            if (k == 0)
            {
                float hw = w - o * 2f;
                var front = new[] { new KitOpening(hw * 0.5f - 2f, 4f, 3.2f) };
                KitBuildings.Shell(r, Block, Pillar, null, o, o, hw, d - o * 2f, step, 0.8f, 0f, front);
                KitParts.FlatRoof(r, Sand, null, new Vector3(o, step, o), hw, d - o * 2f, 0.3f, 0f, 0f);
            }
            else KitBuildings.Slab(r, KitPart.Wall, Block, new Vector3(o, k * step, o), new Vector3(w - o, (k + 1) * step, d - o));
        }
        KitParts.Stair(r, Block, Pillar, new Vector3(w - 2.2f, step, 3f), 1.6f, 6f, step, step * 2f, true);
        r.Door(w * 0.5f, 4f, 3.2f, 0.3f);
        KitBuildings.Inner(r, Sand, Block, 0.3f, 0.3f, w - 0.6f, d - 0.6f, 0.8f, step);
        for (float x = 4f; x < w - 4f; x += 4.5f)
            for (float z = 6f; z < d - 3f; z += 6f)
                KitParts.Tower(r, Pillar, null, new Vector3(x, 0f, z), 0.7f, 0.7f, step, TowerHead.None, 0f);
        var crock = KitBuildings.Furniture(Id, "salt crock");
        for (float z = 4f; z < d - 3f; z += 1.2f)
        {
            r.Place(crock, 2f, z, 0f);
            r.Place(crock, w - 2f, z, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "palm table"), w * 0.5f, 3.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), w * 0.5f, d - 1.8f, 180f);
        r.Place(KitBuildings.Furniture(Id, "gypsum lantern"), w * 0.5f + 1.4f, d - 1.8f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Pyramid, Block, new Vector3(0.3f, 0f, 0.3f), new Vector3(w - 0.3f, courses * step * 1.3f, d - 0.3f));
    }

    static void Market(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f, high = 3f;
        KitParts.Floor(r, Sand, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
        r.floor = 0.08f;
        r.Door(x0 + w * 0.5f, 3f, high, z0);
        for (float x = x0; x <= x0 + w + 0.01f; x += w / 4f)
            for (float z = z0; z <= z0 + d + 0.01f; z += d / 4f)
            {
                if (Mathf.Abs(x - (x0 + w * 0.5f)) < 0.5f && z < z0 + 0.5f) continue;
                KitParts.Post(r, Palm, new Vector3(x, 0.08f, z), high, 0.25f);
            }
        for (float z = z0; z <= z0 + d + 0.01f; z += d / 4f) KitParts.Beam(r, Palm, new Vector3(x0, high, z), new Vector3(x0 + w, high, z), 0.18f);
        KitParts.Screen(r, null, Bush, new Vector3(x0, high + 0.1f, z0), true, w, 0.08f, 6, 1, d);
        r.Inside = true;
        var stall = KitBuildings.Furniture(Id, "pink stall");
        for (float x = x0 + 2f; x < x0 + w - 1.5f; x += 4f)
        {
            r.Place(stall, x, z0 + 2f, 180f);
            r.Place(stall, x, z0 + d - 2f, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "well sweep"), x0 + w * 0.5f, z0 + d * 0.5f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Bush, new Vector3(x0, high, z0), new Vector3(x0 + w, high + 0.2f, z0 + d));
        r.Block(SolidShape.Box, Sand, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
    }

    static void SaltingHouse(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 3.4f;
        var front = new[] { new KitOpening(w * 0.5f - 1.2f, 2.4f, 2.6f), new KitOpening(0.7f, 0.8f, 0.8f, 1.4f) };
        var side = new System.Collections.Generic.List<KitOpening>();
        for (float z = 1.5f; z < d - 2f; z += 3f) side.Add(new KitOpening(z, 1.2f, 0.6f, 2.2f));
        KitBuildings.Shell(r, Block, Pillar, null, Inset, Inset, w, d, high, Thick, 0f, front, null, side.ToArray(), side.ToArray());
        r.Door(Inset + w * 0.5f, 2.4f, 2.6f, Inset);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(Inset, high, Inset), w, d, 0.25f, 0.5f, 0.2f);
        KitBuildings.Sign(r, Palm, Palm, Sand, new Vector3(Inset + 0.1f, 3f, 0.15f), 1f, SolidShape.Prism, new Vector3(0.6f, 0.2f, 0.06f));
        r.sign = "a salted fish";
        KitBuildings.Inner(r, Sand, Block, Inset, Inset, w, d, Thick, high);
        var barrel = KitBuildings.Furniture(Id, "barrel");
        for (float z = 4f; z < d - 1f; z += 1f)
        {
            r.Place(barrel, Inset + 1f, Inset + z, 0f);
            r.Place(barrel, Inset + w - 1f, Inset + z, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "palm table"), Inset + w * 0.5f, Inset + d * 0.55f, 90f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), Inset + w * 0.5f, Inset + d - 1f, 180f);
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high + 0.75f, Inset + d));
    }

    static void Kiln(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 2.6f;
        KitBuildings.Shell(r, Block, Pillar, null, Inset, Inset, w, d, high, Thick, 0f, new[] { new KitOpening(w * 0.5f - 0.7f, 1.4f, 2.2f) });
        r.Door(Inset + w * 0.5f, 1.4f, 2.2f, Inset);
        KitParts.Tower(r, Block, Block, new Vector3(Inset + w * 0.5f, high, Inset + d * 0.5f), w, d, w * 0.45f, TowerHead.Dome, w * 0.45f);
        KitParts.Tower(r, Pillar, null, new Vector3(Inset + w * 0.5f, high + w * 0.4f, Inset + d * 0.5f), 0.6f, 0.6f, 1.4f, TowerHead.None, 0f);
        KitBuildings.Sign(r, Palm, Palm, Gypsum, new Vector3(Inset + 0.1f, 2.4f, 0.15f), 1f, SolidShape.Dome, new Vector3(0.25f, 0.35f, 0.25f));
        r.sign = "a glass flask";
        KitBuildings.Inner(r, Sand, Block, Inset, Inset, w, d, Thick, high);
        r.Place(KitBuildings.Furniture(Id, "salt oven"), Inset + w * 0.5f, Inset + d - 1.3f, 180f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), Inset + 1.4f, Inset + d * 0.45f, 90f);
        r.Place(KitBuildings.Furniture(Id, "salt crock"), Inset + w - 0.9f, Inset + 1.4f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Dome, Block, new Vector3(Inset, high, Inset), new Vector3(Inset + w, high + w * 0.45f, Inset + d));
    }

    static void Boiler(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f;
        KitParts.Wall(r, Block, Pillar, null, new Vector3(x0 + 1f, 0f, z0 + 1f), true, w - 2f, 0.9f, 0.4f, 0f, new KitOpening(1f, 0.8f, 0.6f));
        KitParts.Wall(r, Block, Pillar, null, new Vector3(x0 + 1f, 0f, z0 + d - 1.4f), true, w - 2f, 0.9f, 0.4f, 0f);
        KitParts.Tub(r, Block, new Vector3(x0 + w * 0.5f, 0.9f, z0 + d * 0.5f), Mathf.Min(w, d) - 2.4f, 0.2f);
        foreach (float x in new[] { x0, x0 + w })
            foreach (float z in new[] { z0, z0 + d })
                KitParts.Post(r, Palm, new Vector3(x, 0f, z), 3.6f, 0.2f);
        KitParts.Beam(r, Palm, new Vector3(x0, 3.6f, z0), new Vector3(x0 + w, 3.6f, z0), 0.18f);
        KitParts.Beam(r, Palm, new Vector3(x0, 3.6f, z0 + d), new Vector3(x0 + w, 3.6f, z0 + d), 0.18f);
        KitParts.Screen(r, null, Bush, new Vector3(x0, 3.7f, z0), true, w, 0.06f, 4, 1, d);
        r.Door(x0 + w * 0.5f, w - 2f, 3.5f, z0);
        r.Block(SolidShape.Box, Bush, new Vector3(x0, 3.6f, z0), new Vector3(x0 + w, 3.8f, z0 + d));
        r.Block(SolidShape.Box, Block, new Vector3(x0 + 1f, 0f, z0 + 1f), new Vector3(x0 + w - 1f, 1.1f, z0 + d - 1f));
    }

    static void Gatehouse(KitRecipe r)
    {
        float w = r.frontage, d = r.depth;
        KitParts.Arch(r, Block, Pillar, 0.6f, w - 0.6f, d * 0.5f, d - 0.6f, 0f, 2.2f, (w - 1.2f) * 0.4f, 0.8f);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(0.2f, 2.2f + (w - 1.2f) * 0.4f + 0.4f, 0.3f), w - 0.4f, d - 0.6f, 0.3f, 0.8f, 0.3f);
        r.Block(SolidShape.Box, Block, new Vector3(0.2f, 0f, 0.3f), new Vector3(w - 0.2f, 2.2f + (w - 1.2f) * 0.4f + 1.5f, d - 0.3f));
    }

    static void Windcatcher(KitRecipe r)
    {
        float c = r.frontage * 0.5f;
        KitParts.Tower(r, Block, Palm, new Vector3(c, 0f, c), 2.6f, 2.6f, 10f, TowerHead.Slats, 2f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(c - 1.4f, 10f, c - 1.4f), 2.8f, 2.8f, 0.25f, 0f, 0f);
        r.Block(SolidShape.Box, Block, new Vector3(c - 1.3f, 0f, c - 1.3f), new Vector3(c + 1.3f, 10.25f, c + 1.3f));
    }

    static void Bench(KitRecipe r)
    {
        for (int i = 0; i < 3; i++) KitBuildings.Slab(r, KitPart.Wall, Block, new Vector3(i * 0.53f, 0f, 0f), new Vector3(i * 0.53f + 0.52f, 0.42f, 0.5f));
        r.Rest(new Vector3(0.8f, 0.42f, 0.25f), 180f, false, 2);
    }

    static void Bed(KitRecipe r)
    {
        KitBuildings.Legs(r, Palm, 0.08f, 0.08f, 1.92f, 0.92f, 0.45f, 0.1f);
        KitParts.Beam(r, Palm, new Vector3(0f, 0.45f, 0.08f), new Vector3(2f, 0.45f, 0.08f), 0.08f);
        KitParts.Beam(r, Palm, new Vector3(0f, 0.45f, 0.92f), new Vector3(2f, 0.45f, 0.92f), 0.08f);
        KitParts.Panel(r, CityLooks.Rope, new Vector3(0.1f, 0.44f, 0.12f), new Vector3(1.9f, 0.47f, 0.88f));
        r.Rest(new Vector3(1f, 0.47f, 0.5f), 90f, true);
    }

    static void Table(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Palm, new Vector3(0f, 0.36f, 0f), new Vector3(1.2f, 0.42f, 0.8f));
        KitBuildings.Legs(r, Palm, 0.1f, 0.1f, 1.1f, 0.7f, 0.36f, 0.08f);
    }

    static void Crock(KitRecipe r)
    {
        KitParts.Tub(r, Pillar, new Vector3(0.3f, 0f, 0.3f), 0.5f, 0.7f);
        r.Begin(KitPart.Tub, Pillar);
        r.Add(SolidShape.Cone, Pillar, new Vector3(0.3f, 0.78f, 0.3f), new Vector3(0.5f, 0.16f, 0.5f), Quaternion.identity);
    }

    static void Lantern(KitRecipe r)
    {
        KitParts.Post(r, Palm, new Vector3(0.2f, 0f, 0.2f), 1.2f, 0.06f);
        KitParts.Screen(r, Palm, Gypsum, new Vector3(0.05f, 1.2f, 0.05f), true, 0.3f, 0.36f, 1, 1, 0.3f);
        r.Begin(KitPart.Tower, Palm);
        r.Add(SolidShape.Pyramid, Palm, new Vector3(0.2f, 1.64f, 0.2f), new Vector3(0.36f, 0.16f, 0.36f), Quaternion.identity);
    }

    static void Oven(KitRecipe r)
    {
        KitParts.Tower(r, Block, Block, new Vector3(0.6f, 0f, 0.6f), 1.1f, 1.1f, 1.2f, TowerHead.Dome, 0.5f);
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(0.4f, 0.2f, 0.03f), new Vector3(0.8f, 0.55f, 0.06f));
    }

    static void Stall(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Palm, new Vector3(0.1f, 0.8f, 0.1f), new Vector3(2.1f, 0.86f, 0.8f));
        KitBuildings.Legs(r, Palm, 0.2f, 0.2f, 2f, 0.7f, 0.8f, 0.08f);
        KitParts.Post(r, Palm, new Vector3(0.1f, 0f, 1.3f), 2.3f, 0.08f);
        KitParts.Post(r, Palm, new Vector3(2.1f, 0f, 1.3f), 2.3f, 0.08f);
        r.Begin(KitPart.Panel, Pink);
        r.Add(SolidShape.Box, Pink, new Vector3(1.1f, 2.1f, 0.7f), new Vector3(2.2f, 0.03f, 1.3f), Quaternion.Euler(-12f, 0f, 0f));
        r.Begin(KitPart.Pitch, Sand);
        r.Add(SolidShape.Cone, Sand, new Vector3(0.7f, 1f, 0.45f), new Vector3(0.5f, 0.28f, 0.5f), Quaternion.identity);
        r.Add(SolidShape.Cone, Sand, new Vector3(1.5f, 1f, 0.45f), new Vector3(0.5f, 0.28f, 0.5f), Quaternion.identity);
    }

    static void Sweep(KitRecipe r)
    {
        KitParts.Wall(r, Block, null, null, new Vector3(0.2f, 0f, 0.2f), true, 1f, 0.7f, 1f, 0f);
        KitParts.Post(r, Palm, new Vector3(1.9f, 0f, 0.7f), 2.2f, 0.18f);
        KitParts.Beam(r, Palm, new Vector3(0.6f, 3f, 0.7f), new Vector3(2.9f, 1.4f, 0.7f), 0.1f);
        KitParts.Lashing(r, new Vector3(1.9f, 2.1f, 0.7f), 0.2f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.7f, 3f, 0.7f), new Vector3(0.7f, 0.8f, 0.7f), 0.02f);
        KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(2.6f, 0.9f, 0.5f), new Vector3(3f, 1.3f, 0.9f));
    }

    static void Trough(KitRecipe r) => KitParts.Wall(r, Block, null, null, new Vector3(0f, 0f, 0f), true, 1.6f, 0.5f, 0.6f, 0f);

    static void Barrel(KitRecipe r) => KitParts.Tub(r, Palm, new Vector3(0.35f, 0f, 0.35f), 0.6f, 0.8f);

    static void SignPiece(KitRecipe r) => KitBuildings.Sign(r, Palm, Palm, Sand, new Vector3(0.1f, 1.2f, 0.15f), 1f, SolidShape.Prism, new Vector3(0.6f, 0.2f, 0.06f));
}
