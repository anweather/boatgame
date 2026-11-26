using UnityEngine;

// The terraced cone (C31; the design's A.2): dressed ropy-lava walls with clinker corners below, light pumice storeys above, ohia beams, flat roofs walked on behind lava parapets, tree-fern rafters and pioneer-fern awnings; the terrace house with its red ohia in a lava trough, the fire temple's stepped platform and court, the forge vaulted into the terrace face, the bath house, the obsidian market, the plume watchtower, the stair street and its gate; and its furniture, lava benches, pumice beds under fern, lava tables, ohia chests, pumice oil lamps, the lava oven, the knappers' stalls, an anvil, a quench tub, a goat's tether stone, and its signs: an obsidian blade hung from an ohia bracket over a board whose letters are burnt in with a hot iron.
public static class ConeKit
{
    const string Id = "cone";
    const string Lava = "cone.lava", Clinker = "cone.clinker", Pumice = "cone.pumice", Ohia = "cone.ohia", TreeFern = "cone.treefern", Fern = "cone.fern", Sulphur = "cone.sulphur", Obsidian = "cone.obsidian";
    const float Thick = 0.5f, Inset = 0.3f;

    public static readonly KitCity City = new KitCity(Id, "cone", "calderatown", "the terraced cone", "letters burnt into an ohia board with a hot iron",
        new[]
        {
            new KitType("terrace house", BuildingRole.House, false, 6f, 10f, House, "a lava floor and a pumice floor backed into the terrace, a flat roof walked on, a red ohia in a lava trough at the door"),
            new KitType("fire temple", BuildingRole.Great, true, 22f, 22f, Temple, "the great building: three lava courses stepped up to a court open to the plume, a fire kept on it, pumice pillars round"),
            new KitType("obsidian market", BuildingRole.Market, true, 16f, 12f, Market, "the widest terrace: knapping floors and stalls under fern awnings on ohia posts"),
            new KitType("forge", BuildingRole.Shop, true, 6f, 10f, Forge, "a lava vault into the terrace face, glowing at night: the forge, the anvil, the quench tub"),
            new KitType("bath house", BuildingRole.Shop, true, 10f, 12f, Bath, "pumice walls and roof over a hot spring's pool, lava benches round it, a steam vent on top"),
            new KitType("plume watchtower", BuildingRole.Street, false, 4f, 4f, Watchtower, "a slim pumice tower at the rim, open at the top where the fire-keepers read the plume"),
            new KitType("stair-street gate", BuildingRole.Street, false, 6f, 2f, Gate, "a lava arch on clinker feet over the stair street, every tenth terrace"),
            new KitType("stair street", BuildingRole.Street, false, 3f, 12f, StairStreet, "a flight of lava steps between clinker cheeks, climbing a terrace"),
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "lava bench", 1.8f, 0.9f, Bench, "a seat cut as steps in the terrace's lava: a foot step, the seat, the terrace wall behind for a back, warm from the ground; sit"),
            KitType.Piece(FurnitureKind.Bed, "pumice bed", 2f, 1f, Bed, "a warm-rock bed: a lava platform with a fire mouth at its foot and a clinker flue at its head, a mattress of dry pioneer fern on it; lie"),
            KitType.Piece(FurnitureKind.Table, "lava table", 1.4f, 0.65f, Table, "a standing counter: a lava block as high as a hip with an ohia board overhanging it, eaten at on one's feet"),
            KitType.Piece(FurnitureKind.Store, "ohia chest", 0.9f, 0.9f, Chest, "a pumice jar sunk in a block of lava where the rock keeps it cool, only its neck and its lava lid showing"),
            KitType.Piece(FurnitureKind.Lamp, "pumice lamp", 0.6f, 0.6f, Lamp, "a sulphur-tipped ohia torch leaned in a cairn of clinker"),
            KitType.Piece(FurnitureKind.Hearth, "lava oven", 1.4f, 1.4f, Oven, "an oven built into the terrace wall: a lava dome against the wall, its mouth on the room, its flue up through the terrace above"),
            KitType.Piece(FurnitureKind.MarketStall, "knapper's stall", 2f, 1.4f, Stall, "obsidian laid out on three lava steps rising from the street, a fern lean-to over them on two ohia posts"),
            KitType.Piece("", "anvil", 0.6f, 0.4f, Anvil, "a lava block on a tree-fern stump"),
            KitType.Piece("", "quench tub", 0.7f, 0.7f, Quench, "an ohia tub of water by the forge"),
            KitType.Piece("", "ohia trough", 1.2f, 0.6f, Trough, "a lava trough by a door with a red-blossomed ohia in it"),
            KitType.Piece(FurnitureKind.Tie, "tether stone", 0.5f, 0.5f, Tether, "a lava block with a rope ring where the stair's goats wait"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1f, 0.3f, SignPiece, "a burnt ohia board standing on a lava post at the stair's turn, an obsidian blade set on its top"),
            KitType.Piece("", "ash rake", 1.6f, 0.6f, AshRake, "long-tined ohia rakes standing in a rack of two posts and a bar, for the ash that falls on roofs and stairs",
                "at the foot of every terrace stair and on the terrace houses' flat roofs", "take a rake in both hands and pull the fallen ash off a roof or a stair into the gutter; stand it back in the rack"),
            KitType.Piece("", "plume vane", 1f, 1f, PlumeVane, "a tall ohia mast on a lava plinth flying a long fern streamer on a swinging yard: it shows which way the plume and its ash will drift",
                "in the fire temple's court and at the end of every terrace", "look up at it: the streamer points where the ash will fall, the warning before a fall; a hand on its rope turns the yard to read a gust"),
            KitType.Piece("", "steam cooker", 1.4f, 1f, SteamCooker, "a clinker ring round a steaming vent with a lava lid on an ohia lever: food is cooked in the cone's own steam",
                "in the bath house's court and on the terraces where a vent breaks through", "push the lever down with one hand to lift the lid, lower a bundle of food in with the other, let the lid fall"),
        });

    static void House(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, d = Mathf.Min(r.depth - Inset * 2f, 8f), low = 2.6f, upper = v.tall == 1 ? 2.6f : 0f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        KitBuildings.Shell(r, Lava, Clinker, null, Inset, Inset, w, d, low, Thick, 0f, KitBuildings.Front(r, w, door, 2, 0.9f));
        r.Door(Inset + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        float top = low;
        if (upper > 0f)
        {
            r.floor = low;
            KitBuildings.Shell(r, Pumice, null, null, Inset, Inset, w, d, upper, 0.4f, 0f, new[] { new KitOpening(0.8f, 0.8f, 1.1f, 0.8f), new KitOpening(w - 1.6f, 0.8f, 1.1f, 0.8f) });
            r.floor = 0f;
            top += upper;
        }
        for (float x = Inset + 0.5f; x < Inset + w; x += 1.2f) KitParts.Beam(r, Ohia, new Vector3(x, top - 0.1f, Inset), new Vector3(x, top - 0.1f, Inset + 0.35f), 0.15f, false);
        KitParts.FlatRoof(r, Lava, Lava, new Vector3(Inset, top, Inset), w, d, 0.25f, 0.9f, 0.25f);
        if (v.extra == 1)
        {
            float x0 = Inset + 0.4f, z0 = Inset + d * 0.5f;
            KitParts.Post(r, Ohia, new Vector3(x0, top + 0.25f, z0), 2f, 0.12f);
            KitParts.Post(r, Ohia, new Vector3(x0 + 2f, top + 0.25f, z0), 2f, 0.12f);
            KitParts.Post(r, Ohia, new Vector3(x0, top + 0.25f, z0 + 2f), 2f, 0.12f);
            KitParts.Post(r, Ohia, new Vector3(x0 + 2f, top + 0.25f, z0 + 2f), 2f, 0.12f);
            KitParts.Panel(r, Fern, new Vector3(x0 - 0.1f, top + 2.25f, z0 - 0.1f), new Vector3(x0 + 2.1f, top + 2.35f, z0 + 2.1f));
        }
        r.Place(KitBuildings.Furniture(Id, "ohia trough"), Inset + (v.door == 0 ? w - 0.8f : 0.8f), 0.35f + 0f, 0f, 0f);
        r.Block(SolidShape.Box, Lava, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, low, Inset + d));
        if (upper > 0f) r.Block(SolidShape.Box, Pumice, new Vector3(Inset, low, Inset), new Vector3(Inset + w, top, Inset + d));
        r.Block(SolidShape.Box, Lava, new Vector3(Inset, top, Inset), new Vector3(Inset + w, top + 0.9f, Inset + d));
    }

    static void Temple(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, step = 1.2f, inset = 1.6f;
        for (int k = 0; k < 3; k++)
        {
            float o = inset * k + 0.2f;
            KitBuildings.Slab(r, KitPart.Floor, Lava, new Vector3(o, k * step, o), new Vector3(w - o, (k + 1) * step, d - o));
        }
        float top = 3f * step, c0 = inset * 2f + 0.2f;
        KitParts.Stair(r, Lava, Clinker, new Vector3(w * 0.5f - 1.5f, 0f, 0.4f), 3f, c0 - 0.4f, 0f, top, true);
        r.floor = top;
        r.Door(w * 0.5f, 3f, 3f, c0);
        float cw = w - c0 * 2f, cd = d - c0 * 2f;
        KitParts.Wall(r, Lava, Clinker, null, new Vector3(c0, top, d - c0 - 0.6f), true, cw, 4.5f, 0.6f, 0f);
        for (int i = 0; i <= 4; i++)
        {
            float x = c0 + 0.4f + (cw - 0.8f) * i / 4f;
            KitParts.Tower(r, Pumice, Lava, new Vector3(x, top, c0 + 0.4f), 0.6f, 0.6f, 3.6f, TowerHead.Cap, 0.3f, 1.3f);
            KitParts.Tower(r, Pumice, Lava, new Vector3(x, top, c0 + cd * 0.5f), 0.6f, 0.6f, 3.6f, TowerHead.Cap, 0.3f, 1.3f);
        }
        KitBuildings.Inner(r, Obsidian, null, c0 - 0.3f, c0 - 0.3f, cw + 0.6f, cd + 0.6f, 0.3f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lava oven"), w * 0.5f, c0 + cd * 0.7f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lava bench"), c0 + 1.6f, c0 + cd * 0.75f, 90f);
        r.Place(KitBuildings.Furniture(Id, "lava bench"), w - c0 - 1.6f, c0 + cd * 0.75f, 270f);
        r.Place(KitBuildings.Furniture(Id, "pumice lamp"), c0 + 1f, c0 + cd - 1.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "pumice lamp"), w - c0 - 1f, c0 + cd - 1.2f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Pyramid, Lava, new Vector3(0.2f, 0f, 0.2f), new Vector3(w - 0.2f, top * 1.6f, d - 0.2f));
    }

    static void Market(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f;
        KitParts.Floor(r, Lava, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.1f, z0 + d));
        r.floor = 0.1f;
        r.Door(x0 + w * 0.5f, 3f, 2.6f, z0);
        foreach (float zz in new[] { z0 + 2f, z0 + d - 2f })
        {
            for (float x = x0 + 0.3f; x <= x0 + w; x += 4f)
            {
                KitParts.Post(r, Ohia, new Vector3(x, 0.1f, zz - 1.4f), 2.6f, 0.15f);
                KitParts.Post(r, Ohia, new Vector3(x, 0.1f, zz + 1.4f), 2.6f, 0.15f);
            }
            KitParts.Panel(r, Fern, new Vector3(x0, 2.7f, zz - 1.6f), new Vector3(x0 + w, 2.8f, zz + 1.6f));
            for (float x = x0 + 0.3f; x < x0 + w; x += 0.9f) KitParts.Beam(r, TreeFern, new Vector3(x, 2.65f, zz - 1.6f), new Vector3(x, 2.65f, zz + 1.6f), 0.08f);
        }
        r.Inside = true;
        var stall = KitBuildings.Furniture(Id, "knapper's stall");
        for (float x = x0 + 2f; x < x0 + w - 1.5f; x += 4f)
        {
            r.Place(stall, x, z0 + 1.8f, 180f);
            r.Place(stall, x, z0 + d - 1.8f, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "tether stone"), x0 + w - 0.6f, z0 + d * 0.5f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Fern, new Vector3(x0, 2.5f, z0), new Vector3(x0 + w, 2.8f, z0 + d));
        r.Block(SolidShape.Box, Lava, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.1f, z0 + d));
    }

    static void Forge(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = Mathf.Min(r.depth - Inset * 2f, 8f), high = 3.4f;
        var front = new[] { new KitOpening(0.6f, w - 1.2f, 2.8f) };
        KitBuildings.Shell(r, Lava, Clinker, null, Inset, Inset, w, d, high, Thick, 0f, front);
        KitParts.Arch(r, Clinker, null, Inset + 0.6f, Inset + w - 0.6f, Inset - 0.0f + 0.25f, 0.5f, 2.2f, 0f, 1f, 0.35f);
        r.Door(Inset + w * 0.5f, w - 1.2f, 2.8f, Inset);
        KitParts.FlatRoof(r, Lava, null, new Vector3(Inset, high, Inset), w, d, 0.3f, 0f, 0f);
        KitParts.Tower(r, Clinker, null, new Vector3(Inset + w - 0.7f, high, Inset + d - 0.7f), 0.8f, 0.8f, 2f, TowerHead.None, 0f);
        KitBuildings.Sign(r, Ohia, Ohia, Obsidian, new Vector3(Inset + 0.1f, 2.9f, 0.15f), 1f, SolidShape.Pyramid, new Vector3(0.12f, 0.4f, 0.04f));
        r.sign = "an obsidian blade";
        KitBuildings.Inner(r, Lava, null, Inset, Inset, w, d, Thick, high);
        r.Place(KitBuildings.Furniture(Id, "lava oven"), Inset + w - 1.3f, Inset + d - 1.3f, 180f);
        r.Place(KitBuildings.Furniture(Id, "anvil"), Inset + w * 0.5f, Inset + d * 0.55f, 0f);
        r.Place(KitBuildings.Furniture(Id, "quench tub"), Inset + 1f, Inset + d - 1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lava bench"), Inset + 0.9f, Inset + d * 0.5f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Box, Lava, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high + 0.3f, Inset + d));
    }

    static void Bath(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 3.2f;
        KitBuildings.Shell(r, Pumice, Lava, Lava, Inset, Inset, w, d, high, Thick, 0.6f, KitBuildings.Front(r, w, w * 0.5f, 2, 1.4f));
        r.Door(Inset + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        KitParts.FlatRoof(r, Pumice, Lava, new Vector3(Inset, high, Inset), w, d, 0.3f, 0.5f, 0.3f);
        KitParts.Tower(r, Pumice, Pumice, new Vector3(Inset + w * 0.5f, high + 0.3f, Inset + d * 0.6f), 1.6f, 1.6f, 1.8f, TowerHead.Slats, 1.2f);
        KitBuildings.Sign(r, Ohia, Ohia, Pumice, new Vector3(Inset + 0.1f, 2.7f, 0.15f), 1f, SolidShape.Dome, new Vector3(0.35f, 0.25f, 0.3f));
        r.sign = "a pumice stone, the bather's scourer";
        KitBuildings.Inner(r, Lava, Pumice, Inset, Inset, w, d, Thick, high);
        float pw = w - 4.4f, pd = d - 5.2f;
        KitParts.Wall(r, Lava, null, null, new Vector3(Inset + 2.2f, r.floor, Inset + 3f), true, pw, 0.35f, 0.25f, 0f);
        KitParts.Wall(r, Lava, null, null, new Vector3(Inset + 2.2f, r.floor, Inset + 3f + pd - 0.25f), true, pw, 0.35f, 0.25f, 0f);
        KitParts.Wall(r, Lava, null, null, new Vector3(Inset + 2.2f, r.floor, Inset + 3.25f), false, pd - 0.5f, 0.35f, 0.25f, 0f);
        KitParts.Wall(r, Lava, null, null, new Vector3(Inset + 2.2f + pw - 0.25f, r.floor, Inset + 3.25f), false, pd - 0.5f, 0.35f, 0.25f, 0f);
        var bench = KitBuildings.Furniture(Id, "lava bench");
        r.Place(bench, Inset + 0.8f, Inset + d * 0.5f, 90f);
        r.Place(bench, Inset + w - 0.8f, Inset + d * 0.5f, 270f);
        r.Place(bench, Inset + w * 0.5f, Inset + d - 0.8f, 180f);
        r.Place(KitBuildings.Furniture(Id, "pumice lamp"), Inset + 0.8f, Inset + d - 0.8f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Pumice, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high + 0.8f, Inset + d));
    }

    static void Watchtower(KitRecipe r)
    {
        float c = r.frontage * 0.5f;
        KitBuildings.Slab(r, KitPart.Footing, Lava, new Vector3(c - 1.6f, 0f, c - 1.6f), new Vector3(c + 1.6f, 0.6f, c + 1.6f));
        KitParts.Tower(r, Pumice, Lava, new Vector3(c, 0.6f, c), 2.2f, 2.2f, 11f, TowerHead.Open, 2f);
        KitParts.Footing(r, Sulphur, new Vector3(c, 11.6f - 1.85f, c), 0.35f, 0.2f, 9, 5);
        KitParts.FlatRoof(r, Lava, null, new Vector3(c - 1.3f, 11.6f, c - 1.3f), 2.6f, 2.6f, 0.2f, 0f, 0f);
        r.Block(SolidShape.Box, Pumice, new Vector3(c - 1.1f, 0f, c - 1.1f), new Vector3(c + 1.1f, 11.8f, c + 1.1f));
    }

    static void Gate(KitRecipe r)
    {
        float w = r.frontage;
        KitParts.Arch(r, Lava, Clinker, 0.6f, w - 0.6f, r.depth * 0.5f, r.depth - 0.4f, 0f, 2.6f, (w - 1.2f) * 0.5f, 0.7f);
        KitParts.FlatRoof(r, Lava, null, new Vector3(0.2f, 2.6f + (w - 1.2f) * 0.5f + 0.3f, 0.2f), w - 0.4f, r.depth - 0.4f, 0.4f, 0f, 0f);
        r.Block(SolidShape.Box, Lava, new Vector3(0.2f, 0f, 0.2f), new Vector3(w - 0.2f, 2.6f + (w - 1.2f) * 0.5f + 0.7f, r.depth - 0.2f));
    }

    static void StairStreet(KitRecipe r)
    {
        float w = r.frontage - 0.6f;
        KitParts.Stair(r, Lava, Clinker, new Vector3(0.3f, 0f, 0f), w, r.depth, 0f, r.depth / 3f, true);
        r.Block(SolidShape.Prism, Lava, new Vector3(0.1f, 0f, 0f), new Vector3(r.frontage - 0.1f, r.depth / 3f, r.depth), 90f);
    }

    static void Bench(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Stair, Lava, new Vector3(0f, 0f, 0f), new Vector3(1.8f, 0.18f, 0.35f));
        KitBuildings.Slab(r, KitPart.Stair, Lava, new Vector3(0f, 0f, 0.35f), new Vector3(1.8f, 0.45f, 0.78f));
        KitBuildings.Slab(r, KitPart.Wall, Lava, new Vector3(0f, 0f, 0.78f), new Vector3(1.8f, 1.05f, 0.9f));
        KitBuildings.Slab(r, KitPart.Panel, Pumice, new Vector3(0.1f, 0.45f, 0.4f), new Vector3(1.7f, 0.5f, 0.74f));
        r.Rest(new Vector3(0.9f, 0.5f, 0.55f), 180f, false, 2);
    }

    static void Bed(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Lava, new Vector3(0f, 0f, 0f), new Vector3(2f, 0.35f, 1f));
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(1.99f, 0.05f, 0.3f), new Vector3(2f, 0.28f, 0.7f));
        KitBuildings.Slab(r, KitPart.Footing, Pumice, new Vector3(0f, 0.35f, 0f), new Vector3(0.4f, 0.6f, 1f));
        KitBuildings.Slab(r, KitPart.Floor, Fern, new Vector3(0.4f, 0.35f, 0.05f), new Vector3(1.95f, 0.47f, 0.95f));
        r.Begin(KitPart.Post, Clinker);
        r.Add(SolidShape.Cone, Clinker, new Vector3(1.85f, 0.75f, 0.85f), new Vector3(0.26f, 0.8f, 0.26f), Quaternion.identity);
        r.Rest(new Vector3(1.1f, 0.47f, 0.5f), 90f, true);
    }

    static void Table(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Lava, new Vector3(0.1f, 0f, 0.25f), new Vector3(1.3f, 0.95f, 0.65f));
        KitBuildings.Slab(r, KitPart.Plank, Ohia, new Vector3(0f, 0.95f, 0f), new Vector3(1.4f, 1.01f, 0.65f));
    }

    static void Chest(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Lava, new Vector3(0.05f, 0f, 0.05f), new Vector3(0.85f, 0.4f, 0.85f));
        KitParts.Tub(r, Pumice, new Vector3(0.45f, 0.4f, 0.45f), 0.36f, 0.12f);
        r.Begin(KitPart.Plank, Lava);
        r.Add(SolidShape.Round, Lava, new Vector3(0.45f, 0.55f, 0.45f), new Vector3(0.46f, 0.06f, 0.46f), Quaternion.identity);
        KitParts.Post(r, Pumice, new Vector3(0.45f, 0.58f, 0.45f), 0.1f, 0.08f);
    }

    static void Lamp(KitRecipe r)
    {
        KitParts.Footing(r, Clinker, new Vector3(0.3f, 0f, 0.3f), 0.15f, 0.16f, 3, 4);
        KitParts.Beam(r, Ohia, new Vector3(0.3f, 0f, 0.3f), new Vector3(0.48f, 1.35f, 0.3f), 0.06f);
        r.Begin(KitPart.Tub, Sulphur);
        r.Add(SolidShape.Cone, Sulphur, new Vector3(0.49f, 1.44f, 0.3f), new Vector3(0.1f, 0.18f, 0.1f), Quaternion.Euler(0f, 0f, -8f));
    }

    static void Oven(KitRecipe r)
    {
        KitParts.Wall(r, Lava, null, null, new Vector3(0f, 0f, 0.95f), true, 1.4f, 1.2f, 0.45f, 0f);
        r.Begin(KitPart.Tower, Lava);
        r.Add(SolidShape.Dome, Lava, new Vector3(0.7f, 0.5f, 0.75f), new Vector3(1.2f, 1f, 1f), Quaternion.identity);
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(0.5f, 0.1f, 0.26f), new Vector3(0.9f, 0.45f, 0.3f));
        KitParts.Footing(r, Clinker, new Vector3(0.7f, 0f, 0.38f), 0.25f, 0.18f, 2, 5);
        KitParts.Post(r, Clinker, new Vector3(0.7f, 1.2f, 1.17f), 0.9f, 0.2f);
    }

    static void Stall(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Stair, Lava, new Vector3(0.1f, 0f, 0.05f), new Vector3(1.9f, 0.35f, 0.5f));
        KitBuildings.Slab(r, KitPart.Stair, Lava, new Vector3(0.1f, 0f, 0.5f), new Vector3(1.9f, 0.65f, 0.85f));
        KitBuildings.Slab(r, KitPart.Stair, Lava, new Vector3(0.1f, 0f, 0.85f), new Vector3(1.9f, 0.95f, 1.2f));
        KitBuildings.Slab(r, KitPart.Plank, Obsidian, new Vector3(0.3f, 0.65f, 0.55f), new Vector3(1.7f, 0.67f, 0.8f));
        KitBuildings.Slab(r, KitPart.Plank, Obsidian, new Vector3(0.3f, 0.35f, 0.1f), new Vector3(1.7f, 0.37f, 0.4f));
        KitParts.Post(r, Ohia, new Vector3(0.1f, 0f, 1.3f), 2.3f, 0.08f);
        KitParts.Post(r, Ohia, new Vector3(1.9f, 0f, 1.3f), 2.3f, 0.08f);
        r.Begin(KitPart.Panel, Fern);
        r.Add(SolidShape.Box, Fern, new Vector3(1f, 2.05f, 0.75f), new Vector3(2f, 0.04f, 1.25f), Quaternion.Euler(-28f, 0f, 0f));
    }

    static void Anvil(KitRecipe r)
    {
        KitParts.Post(r, TreeFern, new Vector3(0.3f, 0f, 0.2f), 0.5f, 0.35f);
        KitBuildings.Slab(r, KitPart.Footing, Lava, new Vector3(0.05f, 0.5f, 0.05f), new Vector3(0.55f, 0.8f, 0.35f));
    }

    static void Quench(KitRecipe r) => KitParts.Tub(r, Ohia, new Vector3(0.35f, 0f, 0.35f), 0.65f, 0.6f);

    static void Trough(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Lava, new Vector3(0f, 0f, 0f), new Vector3(1.2f, 0.5f, 0.6f));
        KitParts.Post(r, Ohia, new Vector3(0.6f, 0.5f, 0.3f), 1f, 0.08f);
        r.Begin(KitPart.Pitch, Ohia);
        r.Add(SolidShape.Dome, Ohia, new Vector3(0.6f, 1.6f, 0.3f), new Vector3(1.1f, 0.8f, 0.55f), Quaternion.identity);
    }

    static void Tether(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Lava, new Vector3(0.05f, 0f, 0.05f), new Vector3(0.45f, 0.7f, 0.45f));
        KitParts.Lashing(r, new Vector3(0.25f, 0.55f, 0.25f), 0.4f);
    }

    static void SignPiece(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Post, Lava, new Vector3(0.38f, 0f, 0.05f), new Vector3(0.62f, 1.1f, 0.25f));
        KitParts.Plank(r, Ohia, new Vector3(0.05f, 1.1f, 0.12f), new Vector3(0.95f, 1.55f, 0.18f));
        r.Begin(KitPart.Panel, Obsidian);
        r.Add(SolidShape.Pyramid, Obsidian, new Vector3(0.5f, 1.75f, 0.15f), new Vector3(0.14f, 0.4f, 0.05f), Quaternion.identity);
    }

    static void AshRake(KitRecipe r)
    {
        KitParts.Post(r, Ohia, new Vector3(0.1f, 0f, 0.5f), 1.5f, 0.08f);
        KitParts.Post(r, Ohia, new Vector3(1.5f, 0f, 0.5f), 1.5f, 0.08f);
        KitParts.Beam(r, Ohia, new Vector3(0.05f, 1.4f, 0.5f), new Vector3(1.55f, 1.4f, 0.5f), 0.06f);
        foreach (float x in new[] { 0.4f, 0.8f, 1.2f })
        {
            KitParts.Beam(r, Ohia, new Vector3(x, 0f, 0.1f), new Vector3(x, 1.75f, 0.48f), 0.04f);
            KitBuildings.Slab(r, KitPart.Plank, Ohia, new Vector3(x - 0.18f, 1.72f, 0.44f), new Vector3(x + 0.18f, 1.8f, 0.5f));
        }
        KitParts.Lashing(r, new Vector3(0.8f, 1.4f, 0.5f), 0.07f, false);
    }

    static void PlumeVane(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Lava, new Vector3(0.2f, 0f, 0.2f), new Vector3(0.8f, 0.5f, 0.8f));
        KitParts.Post(r, Ohia, new Vector3(0.5f, 0.5f, 0.5f), 4f, 0.12f);
        KitParts.Beam(r, Ohia, new Vector3(0.1f, 4.3f, 0.5f), new Vector3(0.9f, 4.3f, 0.5f), 0.05f);
        r.Begin(KitPart.Panel, Fern);
        r.Add(SolidShape.Box, Fern, new Vector3(0.82f, 3.7f, 0.5f), new Vector3(0.08f, 1.2f, 0.02f), Quaternion.Euler(0f, 0f, 12f));
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.12f, 4.28f, 0.5f), new Vector3(0.45f, 1f, 0.5f), 0.02f);
    }

    static void SteamCooker(KitRecipe r)
    {
        KitParts.Footing(r, Clinker, new Vector3(0.5f, 0f, 0.5f), 0.35f, 0.24f, 9, 7);
        r.Begin(KitPart.Plank, Lava);
        r.Add(SolidShape.Round, Lava, new Vector3(0.5f, 0.3f, 0.5f), new Vector3(0.6f, 0.08f, 0.6f), Quaternion.identity);
        KitParts.Beam(r, Ohia, new Vector3(1.25f, 0f, 0.8f), new Vector3(1.25f, 0.8f, 0.8f), 0.1f);
        KitParts.Beam(r, Ohia, new Vector3(0.5f, 0.36f, 0.5f), new Vector3(1.38f, 0.85f, 0.85f), 0.06f);
        KitParts.Lashing(r, new Vector3(1.25f, 0.78f, 0.8f), 0.1f);
    }
}
