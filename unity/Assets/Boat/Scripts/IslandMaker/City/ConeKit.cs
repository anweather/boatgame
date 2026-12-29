using System.Collections.Generic;
using UnityEngine;

// The terraced cone (C31, its own recipes C36; the design's A.2): dressed ropy-lava walls with clinker corners below, light pumice storeys above, ohia beams, flat roofs walked on behind lava parapets, tree-fern rafters and pioneer-fern awnings. Its building types each a recipe of its own: the terrace house with its red ohia in a lava trough and the fern hut of clinker under a fern lean-to; the fire temple's stepped platform and court; the black-sand slip, the yard that holds the ship on lava keel blocks and ohia shores with its fern shed, its stacks, its steam box and its sheer legs; the forge vaulted into the terrace face, the bath house, the plume watchtower, the obsidian works' walled yard and kiln, the pumice store's drying loft, the fish landing's staging; the shops (the knapper's open front and stall, the sulphur seller raised on its vault, the bakery behind its dome oven, the fishmonger's open hall, the inn with its stair to the roof walk); the ash field behind its stair-street gate; the obsidian market, the stair street and its gate; and its furniture, lava benches, pumice beds under fern, lava tables, ohia chests, pumice oil lamps, the lava oven, the knappers' stalls, an anvil, a quench tub, a goat's tether stone, and its signs: a thing hung from an ohia bracket over a board whose letters are burnt in with a hot iron.
public static class ConeKit
{
    internal const string Id = "cone";
    internal const string Lava = "cone.lava", Clinker = "cone.clinker", Pumice = "cone.pumice", Ohia = "cone.ohia", TreeFern = "cone.treefern", Fern = "cone.fern", Sulphur = "cone.sulphur", Obsidian = "cone.obsidian";
    const float Thick = 0.5f, Inset = 0.3f;

    public static readonly KitCity City = ConeStreetKit.Filled(new KitCity(Id, "cone", "calderatown", "the terraced cone", "letters burnt into an ohia board with a hot iron",
        new[]
        {
            new KitType("terrace house", BuildingRole.House, false, 6f, 10f, House, "a lava floor and a pumice floor backed into the terrace, a flat roof walked on, a red ohia in a lava trough at the door") { floors = 2 },
            new KitType("fern hut", BuildingRole.PoorHouse, false, 4f, 6f, FernHut, "one room of dry clinker walls against the terrace face, a pioneer-fern lean-to on tree-fern rafters rising to the face, a warm-rock bed under it"),
            new KitType("fire temple", BuildingRole.Great, true, 24f, 24f, Temple, "the great building: three lava courses stepped up to a court open to the plume, a fire kept on it, tall pumice pillars round"),
            new KitType("black-sand slip", BuildingRole.Shipyard, false, CityThemes.YardWide, CityThemes.YardDeep, Slip, "the yard on the black sand: a lava slip on tree-fern rollers from the street down to the water, the ship on lava keel blocks and ohia shores, a fern shed at the street, ohia, plank and pumice floats stacked beside her, a steam box for bending plank over a vent, sheer legs at the water"),
            new KitType("obsidian market", BuildingRole.Market, true, 16f, 12f, Market, "the widest terrace: knapping floors and stalls under fern awnings on ohia posts"),
            new KitType("forge", BuildingRole.Works, false, 6f, 12f, Forge, "a lava barrel vault into the terrace face, glowing at night, its clinker chimney up through the face; a yard before it under a fern awning, the anvil and the quench tub") { trade = "smith", smoky = true, noisy = true },
            new KitType("bath house", BuildingRole.Works, false, 14f, 18f, Bath, "pumice walls and roof over a hot spring's pool, lava benches round it, a steam cooker in its court, a steam vent on top"),
            new KitType("plume watchtower", BuildingRole.Works, false, 5f, 5f, Watchtower, "a slim pumice tower at the rim on a lava plinth, open at the top where the fire-keepers read the plume") { floors = 4 },
            new KitType("obsidian works", BuildingRole.Works, false, 12f, 16f, ObsidianWorks, "the knappers' yard: a low lava wall round heaps of obsidian cores, a clinker kiln where the cores are heated, pumice grinding slabs, and a fern lean-to along the face where they sit to knap") { trade = "knapper", smoky = true, noisy = true },
            new KitType("knapper", BuildingRole.Shop, true, 6f, 10f, Knapper, "a low lava shop open across its front, a fern awning on ohia posts over the street and the knapper's stepped stall under it, blades laid on the steps") { sign = "a blade", word = "blade shop" },
            new KitType("sulphur seller", BuildingRole.Shop, true, 6f, 10f, SulphurSeller, "a pumice shop raised on a lava vault where the sulphur is kept, up a lava stair from the street above the fumes that lie low, a lava parapet round its roof") { sign = "a flame", word = "sulphur shop" },
            new KitType("bakery", BuildingRole.Shop, true, 6f, 10f, Bakery, "a lava hall set back behind its great dome oven at the street, the oven's clinker flue standing tall, bread sold under a fern awning beside its mouth") { floors = 2, sign = "a loaf", word = "bakery" },
            new KitType("fishmonger", BuildingRole.Shop, true, 6f, 10f, Fishmonger, "an open hall on ohia posts against a lava back wall, a fern roof falling to the face, a lava counter across the street front, a steam cooker and a tuna tub within") { sign = "a fish", word = "fish shop" },
            new KitType("inn", BuildingRole.Shop, true, 10f, 14f, Inn, "a lava floor and a pumice floor, a lava stair up its side to the roof walk where crews sleep under a fern awning in the plume's glow") { floors = 2, zone = CityZone.Waterfront, sign = "a tankard", word = "inn" },
            new KitType("pumice store", BuildingRole.Store, false, 10f, 16f, PumiceStore, "a lava storey with a wide door, and on it an open ohia drying loft under a fern roof where the pumice off the rafts dries in stacks") { floors = 2 },
            new KitType("ash field", BuildingRole.Sacred, false, 24f, 24f, AshField, "the dead's ground behind a stair-street gate: rows of ash mounds each with its burnt ohia board, a clinker wall round, a lava path to the plume vane on its round platform"),
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, FishLanding, "an ohia staging on tree-fern legs wading out from the beach, a lava stair up to it, a gutting counter under a fern shade, a gallows for the tuna at the water end") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true },
            new KitType("stair-street gate", BuildingRole.Street, false, 6f, 2f, Gate, "a lava arch on clinker feet over the stair street, every tenth terrace"),
            new KitType("stair street", BuildingRole.Street, false, 3f, 12f, StairStreet, "a flight of lava steps between clinker cheeks, climbing a terrace"),
            new KitType("workshop", BuildingRole.Works, false, 6f, 10f, Workshop, "a lava-walled workshop open to the terrace under a flat lava roof walked on, an ohia bench at its front, tree-fern stock racked inside and a block of obsidian by the bench") { floors = 2 },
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
        })
    {
        paving = new PavingSubstance(SubstanceKind.Lava, PavingLaying.Flags),
        floors = KitFloors.FlaggedMain,
        earthwork = new("cone.lava", "cone.clinker", CityLooks.Mossed, "cone.pumice", "cone.lava", "cone.clinker", "cone.obsidian", "cone.clinker", "cone.lava", CityLooks.CliffDeep, "cone.obsidian", "cone.pumice", "cone.fern") { face = CityLooks.RustCourse, tread = CityLooks.LavaRust, nose = CityLooks.AshStone },
        braced = true,
        dyes = new Color[] { new(0.55f, 0.32f, 0.25f), new(0.65f, 0.58f, 0.32f), new(0.27f, 0.26f, 0.27f) },
        dress = (r, street, house) => SevenCitiesDress.Cone.Of(r, street, house),
        streetWall = CityLooks.BlackCourse,
        underFloor = Lava,
        waiting = new[] { "terrace house", "fern hut", "fire temple", "black-sand slip", "obsidian market", "forge", "bath house", "plume watchtower", "obsidian works", "knapper", "sulphur seller", "bakery", "pumice store", "ash field" },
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

    const float PillarWide = 0.9f, PillarHigh = 11.8f;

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
            float x = c0 + 0.6f + (cw - 1.2f) * i / 4f;
            foreach (float z in new[] { c0 + 0.6f, c0 + cd * 0.5f })
            {
                KitParts.Tower(r, Pumice, Lava, new Vector3(x, top, z), PillarWide, PillarWide, PillarHigh, TowerHead.Cap, 0.4f, 1.3f);
                r.Block(SolidShape.Box, Pumice, new Vector3(x - PillarWide * 0.5f, top, z - PillarWide * 0.5f), new Vector3(x + PillarWide * 0.5f, top + PillarHigh, z + PillarWide * 0.5f));
            }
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
        float w = r.frontage, d = r.depth, yard = Mathf.Min(4f, d * 0.35f), back = 0.5f;
        float x0 = 0.75f, x1 = w - 0.75f, feet = 1.4f, rise = (x1 - x0) * 0.5f, len = d - yard - back, top = feet + rise + 0.5f;
        KitParts.Arch(r, Lava, Clinker, x0, x1, yard + len * 0.5f, len, 0f, feet, rise, 0.5f);
        KitParts.Wall(r, Lava, Clinker, null, new Vector3(0.3f, 0f, d - back), true, w - 0.6f, top, back - 0.05f, 0f);
        KitParts.Tower(r, Clinker, null, new Vector3(w * 0.5f, 0f, d - back - 0.5f), 0.9f, 0.9f, top + 2.4f, TowerHead.None, 0f);
        KitParts.Wall(r, Lava, null, null, new Vector3(0f, 0f, 0.2f), false, yard - 0.2f, 1f, 0.35f, 0f);
        KitParts.Wall(r, Lava, null, null, new Vector3(w - 0.35f, 0f, 0.2f), false, yard - 0.2f, 1f, 0.35f, 0f);
        foreach (float x in new[] { 0.6f, w - 0.6f })
            foreach (float z in new[] { 0.5f, yard - 0.2f }) KitParts.Post(r, Ohia, new Vector3(x, 1f, z), 1.7f, 0.12f);
        KitParts.Panel(r, Fern, new Vector3(0.4f, 2.7f, 0.3f), new Vector3(w - 0.4f, 2.8f, yard + 0.3f));
        r.Door(w * 0.5f, 2f, 2.4f, 0.3f);
        r.Inside = true;
        KitParts.Floor(r, Clinker, new Vector3(x0 + 0.25f, 0f, yard), new Vector3(x1 - 0.25f, 0.05f, d - back));
        r.Place(KitBuildings.Furniture(Id, "lava oven"), w * 0.5f, d - back - 1.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "anvil"), w * 0.5f, yard * 0.65f, 0f);
        r.Place(KitBuildings.Furniture(Id, "quench tub"), 1.1f, yard * 0.65f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Lava, new Vector3(0.5f, 0f, yard), new Vector3(w - 0.5f, top, d));
        r.Block(SolidShape.Box, Clinker, new Vector3(w * 0.5f - 0.45f, top, d - back - 0.95f), new Vector3(w * 0.5f + 0.45f, top + 2.4f, d - back - 0.05f));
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
        r.Place(KitBuildings.Furniture(Id, "steam cooker"), Inset + 1.4f, Inset + 1.6f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Pumice, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high + 0.8f, Inset + d));
    }

    static void Watchtower(KitRecipe r)
    {
        float c = r.frontage * 0.5f;
        KitBuildings.Slab(r, KitPart.Footing, Lava, new Vector3(c - 1.6f, 0f, c - 1.6f), new Vector3(c + 1.6f, 0.6f, c + 1.6f));
        KitParts.Stair(r, Lava, null, new Vector3(c - 0.6f, 0f, 0.3f), 1.2f, c - 1.9f, 0f, 0.6f, true);
        KitParts.Tower(r, Pumice, Lava, new Vector3(c, 0.6f, c), 2.2f, 2.2f, 11f, TowerHead.Open, 2f);
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(c - 0.45f, 0.6f, c - 1.13f), new Vector3(c + 0.45f, 2.6f, c - 1.09f));
        r.Door(c, 0.9f, 2f, 0.2f);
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

    static void Slip(KitRecipe r)
    {
        float w = r.frontage, d = r.depth;
        var need = ShipBerth.Needs;
        float keel = 0.6f, x0 = (w - need.x) * 0.5f, x1 = x0 + need.x, z0 = Mathf.Max(5f, (d - need.z) * 0.4f), z1 = z0 + need.z, mid = w * 0.5f;
        r.ShipOn(new Vector3(x0, keel, z0), new Vector3(x1, keel + need.y, z1));
        KitParts.Floor(r, Lava, new Vector3(x0 - 0.6f, 0f, 0.3f), new Vector3(x1 + 0.6f, 0.08f, d - 0.2f));
        for (float z = z0 - 3f; z < d - 0.6f; z += 2.4f) KitParts.Beam(r, TreeFern, new Vector3(x0 + 0.3f, 0.18f, z), new Vector3(x1 - 0.3f, 0.18f, z), 0.2f);
        for (float z = z0 + 0.4f; z < z1 - 0.6f; z += 1.8f) KitBuildings.Slab(r, KitPart.Footing, Lava, new Vector3(mid - 0.4f, 0.28f, z), new Vector3(mid + 0.4f, keel, z + 0.5f));
        foreach (float f in new[] { 0.12f, 0.4f, 0.68f, 0.9f })
        {
            float z = z0 + need.z * f;
            KitParts.Beam(r, Ohia, new Vector3(x0 - 2.1f, 0f, z), new Vector3(x0 - 0.25f, 2.9f, z), 0.15f);
            KitParts.Beam(r, Ohia, new Vector3(x1 + 2.1f, 0f, z), new Vector3(x1 + 0.25f, 2.9f, z), 0.15f);
        }
        float side = Mathf.Min(x0 - 0.4f, 1.9f);
        for (int k = 0; k < 3; k++)
            KitParts.Beam(r, Ohia, new Vector3(0.35f + (k + 0.5f) * side / 3f, 0.16f, z0 + need.z * 0.17f), new Vector3(0.35f + (k + 0.5f) * side / 3f, 0.16f, z0 + need.z * 0.37f), 0.3f);
        KitParts.Beam(r, Ohia, new Vector3(0.35f + side / 3f, 0.44f, z0 + need.z * 0.18f), new Vector3(0.35f + side / 3f, 0.44f, z0 + need.z * 0.36f), 0.28f);
        for (int k = 0; k < 4; k++)
            KitParts.Plank(r, Ohia, new Vector3(w - 0.3f - side, k * 0.12f, z0 + need.z * 0.17f), new Vector3(w - 0.3f, k * 0.12f + 0.1f, z0 + need.z * 0.37f));
        for (int k = 0; k < 3; k++)
            KitBuildings.Slab(r, KitPart.Footing, Pumice, new Vector3(0.35f, k * 0.45f, z0 + need.z * 0.44f + k * 0.2f), new Vector3(0.35f + side, k * 0.45f + 0.42f, z0 + need.z * 0.64f - k * 0.2f));
        KitBuildings.Slab(r, KitPart.Wall, Lava, new Vector3(w - 0.3f - side, 0f, z0 + need.z * 0.44f), new Vector3(w - 0.3f, 0.9f, z0 + need.z * 0.62f));
        KitParts.Post(r, Clinker, new Vector3(w - 0.3f - side * 0.5f, 0.9f, z0 + need.z * 0.6f), 1.2f, 0.3f);
        float shed = z0 - 0.6f;
        foreach (float x in new[] { 0.4f, w - 0.4f })
            foreach (float z in new[] { 0.4f, shed - 0.2f }) KitParts.Post(r, Ohia, new Vector3(x, 0f, z), 3.2f, 0.18f);
        for (int k = 0; k <= 4; k++)
        {
            float x = 0.4f + (w - 0.8f) * k / 4f;
            KitParts.Beam(r, TreeFern, new Vector3(x, 3.15f, 0.25f), new Vector3(x, 3.15f, shed), 0.1f);
        }
        KitParts.Panel(r, Fern, new Vector3(0.2f, 3.2f, 0.2f), new Vector3(w - 0.2f, 3.32f, shed + 0.1f));
        r.Place(KitBuildings.Furniture(Id, "lava table"), 1.4f, shed * 0.6f, 90f);
        r.Place(KitBuildings.Furniture(Id, "ohia chest"), w - 1f, shed * 0.6f, 0f);
        float apex = keel + need.y + 2.6f, zs = (z1 + d) * 0.5f;
        KitParts.Beam(r, Ohia, new Vector3(x0 - 1f, 0f, zs), new Vector3(mid, apex, zs), 0.22f);
        KitParts.Beam(r, Ohia, new Vector3(x1 + 1f, 0f, zs), new Vector3(mid, apex, zs), 0.22f);
        KitParts.Lashing(r, new Vector3(mid, apex - 0.2f, zs), 0.25f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(mid, apex - 0.2f, zs), new Vector3(mid, keel + need.y + 0.4f, zs), 0.04f);
        r.Door(mid, 3f, 2.6f, 0.3f);
        r.Block(SolidShape.Box, Fern, new Vector3(0.2f, 0f, 0.2f), new Vector3(w - 0.2f, 3.3f, shed + 0.1f));
        r.Block(SolidShape.Box, Lava, new Vector3(x0 - 0.6f, 0f, shed + 0.1f), new Vector3(x1 + 0.6f, 0.3f, d - 0.2f));
        r.Block(SolidShape.Prism, Ohia, new Vector3(x0 - 1f, 0f, zs - 0.3f), new Vector3(x1 + 1f, apex, zs + 0.3f));
    }

    static void FernHut(KitRecipe r)
    {
        var v = r.variant;
        float x0 = 0.2f, z0 = 0.2f, w = r.frontage - 0.4f, d = Mathf.Min(r.depth - 0.4f, 5f), t = 0.35f, front = 2.2f, back = 3f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        KitParts.Wall(r, Clinker, null, null, new Vector3(x0, 0f, z0), true, w, front, t, 0f, new KitOpening(door - 0.55f, 1.1f, 2f));
        KitParts.Wall(r, Lava, null, null, new Vector3(x0, 0f, z0 + d - t), true, w, back, t, 0f);
        KitParts.Wall(r, Clinker, null, null, new Vector3(x0, 0f, z0 + t), false, d - t * 2f, front, t, 0f);
        KitParts.Wall(r, Clinker, null, null, new Vector3(x0 + w - t, 0f, z0 + t), false, d - t * 2f, front, t, 0f);
        float a = Mathf.Atan2(back - front, d) * Mathf.Rad2Deg, len = Mathf.Sqrt(d * d + (back - front) * (back - front));
        foreach (float x in new[] { x0 + 0.3f, x0 + w * 0.5f, x0 + w - 0.3f })
            KitParts.Beam(r, TreeFern, new Vector3(x, front, z0 + 0.05f), new Vector3(x, back, z0 + d - 0.05f), 0.1f);
        r.Begin(KitPart.Panel, Fern);
        r.Add(SolidShape.Box, Fern, new Vector3(x0 + w * 0.5f, (front + back) * 0.5f + 0.1f, z0 + d * 0.5f), new Vector3(w + 0.2f, 0.12f, len - 0.1f), Quaternion.Euler(-a, 0f, 0f));
        r.Door(x0 + door, 1.1f, 2f, z0);
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "pumice bed"), x0 + w * 0.5f, z0 + d - t - 0.55f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Clinker, new Vector3(x0, 0f, z0), new Vector3(x0 + w, front, z0 + d));
        r.Block(SolidShape.Box, Fern, new Vector3(x0, front, z0), new Vector3(x0 + w, back, z0 + d));
    }

    static void ObsidianWorks(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, gate = 2.4f, shed = Mathf.Min(5f, d * 0.3f), back = d - 0.3f;
        KitBuildings.Shell(r, Lava, Clinker, null, 0.3f, 0.3f, w - 0.6f, d - 0.6f, 1.2f, 0.4f, 0f, new[] { new KitOpening((w - 0.6f - gate) * 0.5f, gate, 1.2f) });
        r.Door(w * 0.5f, gate, 2.1f, 0.3f);
        float hi = 3.4f, lo = 2.4f, z0 = back - shed;
        for (int k = 0; k <= 3; k++) KitParts.Post(r, Ohia, new Vector3(0.9f + (w - 1.8f) * k / 3f, 0f, z0 + 0.2f), lo, 0.16f);
        float a = Mathf.Atan2(hi - lo, shed) * Mathf.Rad2Deg, len = Mathf.Sqrt(shed * shed + (hi - lo) * (hi - lo));
        r.Begin(KitPart.Panel, Fern);
        r.Add(SolidShape.Box, Fern, new Vector3(w * 0.5f, (hi + lo) * 0.5f + 0.06f, z0 + shed * 0.5f), new Vector3(w - 1f, 0.1f, len), Quaternion.Euler(-a, 0f, 0f));
        KitParts.Wall(r, Lava, null, null, new Vector3(0.7f, 1.2f, back - 0.4f), true, w - 1.4f, hi - 1.2f, 0.4f, 0f);
        var bench = KitBuildings.Furniture(Id, "lava bench");
        for (float x = 2.2f; x < w - 1.5f; x += 3.2f) r.Place(bench, x, back - 0.85f, 0f);
        r.Begin(KitPart.Footing, Obsidian);
        foreach (var (fx, fz, s) in new[] { (0.25f, 0.45f, 1.4f), (0.72f, 0.4f, 1.1f), (0.3f, 0.2f, 0.9f) })
            r.Add(SolidShape.Pyramid, Obsidian, new Vector3(w * fx, s * 0.35f, d * fz), new Vector3(s * 1.3f, s * 0.7f, s), Quaternion.Euler(0f, 30f * fx, 0f));
        float kx = w * 0.75f, kz = d * 0.22f;
        KitParts.Footing(r, Clinker, new Vector3(kx, 0f, kz), 0.9f, 0.4f, 11, 8);
        r.Begin(KitPart.Tower, Lava);
        r.Add(SolidShape.Dome, Lava, new Vector3(kx, 0.6f, kz), new Vector3(1.5f, 1.2f, 1.5f), Quaternion.identity);
        KitParts.Post(r, Clinker, new Vector3(kx, 1.1f, kz), 1.4f, 0.3f);
        for (int k = 0; k < 2; k++) KitBuildings.Slab(r, KitPart.Wall, Pumice, new Vector3(w * 0.42f + k * 1.6f, 0f, d * 0.58f), new Vector3(w * 0.42f + k * 1.6f + 1.2f, 0.7f, d * 0.58f + 0.6f));
        r.Block(SolidShape.Box, Lava, new Vector3(0.3f, 0f, 0.3f), new Vector3(w - 0.3f, 1.2f, d - 0.3f));
        r.Block(SolidShape.Box, Fern, new Vector3(0.5f, 0f, z0), new Vector3(w - 0.5f, hi, back));
    }

    static void ShopSign(KitRecipe r, string word, string thing, SolidShape shape, Vector3 size, float x, float y, float z)
    {
        KitBuildings.Sign(r, Ohia, Ohia, thing, new Vector3(x, y, z), x > r.frontage * 0.5f ? -1f : 1f, shape, size);
        r.sign = word;
    }

    static void Knapper(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, z0 = 1.6f, d = r.depth - z0 - Inset, high = 2.5f;
        KitBuildings.Shell(r, Lava, Clinker, null, Inset, z0, w, d, high, Thick, 0f, new[] { new KitOpening(0.6f, w - 1.2f, 2.4f) });
        KitParts.FlatRoof(r, Lava, null, new Vector3(Inset, high, z0), w, d, 0.3f, 0f, 0f);
        r.Door(Inset + w * 0.6f, 2f, 2.4f, z0);
        foreach (float x in new[] { 0.4f, r.frontage - 0.4f }) KitParts.Post(r, Ohia, new Vector3(x, 0f, 0.3f), 2.35f, 0.12f);
        KitParts.Panel(r, Fern, new Vector3(0.2f, 2.35f, 0.1f), new Vector3(r.frontage - 0.2f, 2.45f, z0 + 0.2f));
        r.Place(KitBuildings.Furniture(Id, "knapper's stall"), Inset + 1.2f, 0.8f, 180f);
        ShopSign(r, "a blade", Obsidian, SolidShape.Pyramid, new Vector3(0.12f, 0.4f, 0.04f), r.frontage - 0.5f, 2.25f, 0.15f);
        KitBuildings.Inner(r, Lava, null, Inset, z0, w, d, Thick, high);
        r.Place(KitBuildings.Furniture(Id, "lava table"), Inset + w - 0.9f, z0 + d * 0.5f, 270f);
        r.Place(KitBuildings.Furniture(Id, "ohia chest"), Inset + 1f, z0 + d - 1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lava bench"), Inset + 1f, z0 + d * 0.45f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Box, Lava, new Vector3(Inset, 0f, z0), new Vector3(Inset + w, high + 0.3f, z0 + d));
        r.Block(SolidShape.Box, Fern, new Vector3(0.2f, 0f, 0.1f), new Vector3(r.frontage - 0.2f, 2.45f, z0));
    }

    static void SulphurSeller(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, zv = 2f, d = r.depth - zv - Inset, under = 1.5f, z1 = zv + 1.2f, high = 2.6f, dd = r.depth - z1 - Inset;
        KitBuildings.Shell(r, Lava, Clinker, null, Inset, zv, w, d, under, Thick, 0f, new[] { new KitOpening(w - 1.6f, 0.9f, 0.5f, 0.6f) });
        KitParts.FlatRoof(r, Lava, null, new Vector3(Inset, under - 0.2f, zv), w, d, 0.2f, 0f, 0f);
        KitParts.Stair(r, Lava, Clinker, new Vector3(0.5f, 0f, 0.1f), 1.1f, zv - 0.1f, 0f, under, true);
        r.floor = under;
        KitBuildings.Shell(r, Pumice, null, null, Inset, z1, w, dd, high, 0.4f, 0f, new[] { new KitOpening(0.4f, KitBuildings.DoorWide, KitBuildings.DoorHigh), new KitOpening(w - 1.6f, 0.9f, 1f, 0.9f) });
        r.Door(Inset + 0.4f + KitBuildings.DoorWide * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z1);
        KitParts.FlatRoof(r, Lava, Lava, new Vector3(Inset, under + high, z1), w, dd, 0.25f, 0.5f, 0.25f);
        ShopSign(r, "a flame", Sulphur, SolidShape.Cone, new Vector3(0.25f, 0.4f, 0.25f), Inset + w - 0.1f, under + 2.4f, z1 + 0.15f);
        KitBuildings.Inner(r, Pumice, null, Inset, z1, w, dd, 0.4f, high);
        r.Place(KitBuildings.Furniture(Id, "lava table"), Inset + w * 0.55f, z1 + dd * 0.45f, 0f);
        KitBuildings.Slab(r, KitPart.Wall, Lava, new Vector3(Inset + 0.5f, under, z1 + dd - 1.3f), new Vector3(Inset + w - 0.5f, under + 0.6f, z1 + dd - 0.4f));
        KitParts.Footing(r, Sulphur, new Vector3(Inset + w * 0.5f, under + 0.6f, z1 + dd - 0.85f), 0.4f, 0.35f, 5, 6);
        r.Place(KitBuildings.Furniture(Id, "pumice lamp"), Inset + 0.8f, z1 + dd - 2.2f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Lava, new Vector3(Inset, 0f, zv), new Vector3(Inset + w, under, r.depth - Inset));
        r.Block(SolidShape.Box, Pumice, new Vector3(Inset, under, z1), new Vector3(Inset + w, under + high + 0.75f, r.depth - Inset));
        r.Block(SolidShape.Prism, Lava, new Vector3(0.3f, 0f, 0.1f), new Vector3(1.8f, under, zv), 90f);
    }

    static void Bakery(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, z0 = 3f, d = r.depth - z0 - Inset, high = 3.2f, ow = 2.6f;
        KitBuildings.Shell(r, Lava, Clinker, null, Inset, z0, w, d, high, Thick, 0f, new[] { new KitOpening(w - 2.2f, KitBuildings.DoorWide, KitBuildings.DoorHigh), new KitOpening(0.9f, 1.2f, 0.6f, 0.4f) });
        KitParts.FlatRoof(r, Lava, Lava, new Vector3(Inset, high, z0), w, d, 0.3f, 0.6f, 0.25f);
        r.Door(Inset + w - 2.2f + KitBuildings.DoorWide * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        r.Begin(KitPart.Tower, Lava);
        r.Add(SolidShape.Dome, Lava, new Vector3(Inset + ow * 0.5f, 1.1f, z0 - 1.1f), new Vector3(ow, 2.2f, 2.4f), Quaternion.identity);
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(Inset + ow * 0.5f - 0.4f, 0.4f, z0 - 2.33f), new Vector3(Inset + ow * 0.5f + 0.4f, 1f, z0 - 2.28f));
        KitParts.Footing(r, Clinker, new Vector3(Inset + ow * 0.5f, 0f, z0 - 1.1f), 1.2f, 0.3f, 7, 7);
        KitParts.Tower(r, Clinker, null, new Vector3(Inset + ow * 0.5f, 0f, z0 + 0.4f), 0.8f, 0.8f, high + 3f, TowerHead.None, 0f);
        float ax = Inset + ow + 0.3f;
        foreach (float z in new[] { 0.4f, z0 - 0.2f }) KitParts.Post(r, Ohia, new Vector3(r.frontage - 0.4f, 0f, z), 2.5f, 0.1f);
        KitParts.Panel(r, Fern, new Vector3(ax, 2.5f, 0.2f), new Vector3(r.frontage - 0.2f, 2.6f, z0));
        ShopSign(r, "a loaf", Ohia, SolidShape.Dome, new Vector3(0.4f, 0.22f, 0.25f), r.frontage - 0.5f, 2.4f, 0.15f);
        KitBuildings.Inner(r, Lava, null, Inset, z0, w, d, Thick, high);
        r.Place(KitBuildings.Furniture(Id, "lava table"), Inset + w * 0.5f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "ohia chest"), Inset + 1f, z0 + d - 1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "ohia chest"), Inset + 2f, z0 + d - 1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lava bench"), Inset + w - 0.9f, z0 + d - 1.4f, 270f);
        r.Inside = false;
        r.Block(SolidShape.Box, Lava, new Vector3(Inset, 0f, z0), new Vector3(Inset + w, high + 0.9f, z0 + d));
        r.Block(SolidShape.Dome, Lava, new Vector3(Inset, 0f, z0 - 2.3f), new Vector3(Inset + ow, 2.2f, z0 + 0.1f));
        r.Block(SolidShape.Box, Clinker, new Vector3(Inset + ow * 0.5f - 0.4f, 0f, z0), new Vector3(Inset + ow * 0.5f + 0.4f, high + 3f, z0 + 0.8f));
    }

    static void Fishmonger(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, back = 0.5f, front = 4.6f, rear = 2.6f, z1 = d - back;
        KitParts.Wall(r, Lava, Clinker, null, new Vector3(0.2f, 0f, z1), true, w - 0.4f, rear + 0.3f, back - 0.1f, 0f);
        foreach (float x in new[] { 0.35f, w * 0.5f, w - 0.35f })
        {
            KitParts.Post(r, Ohia, new Vector3(x, 0f, 1.4f), front - 0.1f, 0.16f);
            KitParts.Post(r, Ohia, new Vector3(x, 0f, d * 0.55f), Mathf.Lerp(front, rear, (d * 0.55f - 1.4f) / (z1 - 1.4f)) - 0.1f, 0.16f);
        }
        float a = Mathf.Atan2(front - rear, z1 - 1.2f) * Mathf.Rad2Deg, len = Mathf.Sqrt((z1 - 1.2f) * (z1 - 1.2f) + (front - rear) * (front - rear));
        r.Begin(KitPart.Panel, Fern);
        r.Add(SolidShape.Box, Fern, new Vector3(w * 0.5f, (front + rear) * 0.5f + 0.05f, (z1 + 1.2f) * 0.5f), new Vector3(w - 0.3f, 0.1f, len), Quaternion.Euler(a, 0f, 0f));
        KitBuildings.Slab(r, KitPart.Wall, Lava, new Vector3(0.3f, 0f, 0.4f), new Vector3(w - 1.7f, 0.9f, 1.2f));
        KitBuildings.Slab(r, KitPart.Plank, Ohia, new Vector3(0.25f, 0.9f, 0.35f), new Vector3(w - 1.65f, 0.96f, 1.25f));
        r.Door(w - 0.85f, KitBuildings.DoorWide, KitBuildings.DoorHigh, 0.4f);
        foreach (float z in new[] { 2.2f, 3.4f })
        {
            KitParts.Beam(r, Ohia, new Vector3(0.35f, 3.6f, z), new Vector3(w - 0.35f, 3.6f, z), 0.08f);
            r.Begin(KitPart.Panel, Pumice);
            for (float x = 1f; x < w - 0.8f; x += 1.1f) r.Add(SolidShape.Prism, Pumice, new Vector3(x, 3f, z), new Vector3(0.3f, 1.1f, 0.25f), Quaternion.Euler(0f, 0f, 180f));
        }
        ShopSign(r, "a fish", Pumice, SolidShape.Prism, new Vector3(0.45f, 0.2f, 0.06f), 0.45f, 3.2f, 1.25f);
        r.Inside = true;
        KitParts.Floor(r, Lava, new Vector3(0.3f, 0f, 1.25f), new Vector3(w - 0.3f, 0.05f, z1));
        r.Place(KitBuildings.Furniture(Id, "steam cooker"), 1.1f, z1 - 0.9f, 0f);
        KitParts.Tub(r, Ohia, new Vector3(w - 1f, 0f, z1 - 1f), 1f, 0.7f);
        r.Place(KitBuildings.Furniture(Id, "lava table"), w * 0.5f, d * 0.5f, 90f);
        r.Place(KitBuildings.Furniture(Id, "lava bench"), 0.85f, d * 0.45f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Box, Fern, new Vector3(0.2f, rear, 1.2f), new Vector3(w - 0.2f, front, z1));
        r.Block(SolidShape.Box, Lava, new Vector3(0.2f, 0f, z1), new Vector3(w - 0.2f, rear + 0.3f, d - 0.1f));
    }

    static void Inn(KitRecipe r)
    {
        float sx = 1.5f, x0 = sx + 0.1f, w = r.frontage - x0 - Inset, z0 = 0.6f, d = r.depth - z0 - Inset, low = 2.8f, up = 2.6f, top = low + up;
        KitBuildings.Shell(r, Lava, Clinker, null, x0, z0, w, d, low, Thick, 0f, KitBuildings.Front(r, w, w * 0.5f, 3, 0.9f));
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        float run = low / KitParts.Riser * 0.28f;
        KitParts.Stair(r, Lava, null, new Vector3(0.2f, 0f, z0 + 0.4f), sx - 0.3f, run, 0f, low, true);
        KitBuildings.Slab(r, KitPart.Floor, Lava, new Vector3(0.2f, 0f, z0 + 0.4f + run), new Vector3(x0, low, z0 + run + 1.6f));
        r.floor = low;
        KitBuildings.Shell(r, Pumice, null, null, x0, z0, w, d, up, 0.4f, 0f, new[] { new KitOpening(0.8f, 0.8f, 1.1f, 0.8f), new KitOpening(w * 0.5f - 0.4f, 0.8f, 1.1f, 0.8f), new KitOpening(w - 1.6f, 0.8f, 1.1f, 0.8f) }, null, new[] { new KitOpening(run, KitBuildings.DoorWide, KitBuildings.DoorHigh) });
        r.floor = 0f;
        KitParts.FlatRoof(r, Lava, Lava, new Vector3(x0, top, z0), w, d, 0.25f, 0.9f, 0.25f);
        float ay = top + 0.25f, az = z0 + d * 0.5f;
        foreach (float x in new[] { x0 + 0.5f, x0 + w - 0.5f })
            foreach (float z in new[] { az, z0 + d - 0.5f }) KitParts.Post(r, Ohia, new Vector3(x, ay, z), 2.2f, 0.14f);
        for (float x = x0 + 0.4f; x < x0 + w; x += 1.5f) KitParts.Beam(r, TreeFern, new Vector3(x, ay + 2.2f, az - 0.1f), new Vector3(x, ay + 2.2f, z0 + d - 0.4f), 0.08f);
        KitParts.Panel(r, Fern, new Vector3(x0 + 0.3f, ay + 2.25f, az - 0.2f), new Vector3(x0 + w - 0.3f, ay + 2.35f, z0 + d - 0.3f));
        var bed = KitBuildings.Furniture(Id, "pumice bed");
        r.Place(bed, x0 + 1.6f, az + 1.2f, 0f, ay);
        r.Place(bed, x0 + w - 1.6f, az + 1.2f, 0f, ay);
        ShopSign(r, "a tankard", Ohia, SolidShape.Round, new Vector3(0.3f, 0.35f, 0.3f), x0 + w - 0.2f, 2.6f, z0 + 0.15f);
        KitBuildings.Inner(r, Lava, Pumice, x0, z0, w, d, Thick, low);
        var bench = KitBuildings.Furniture(Id, "lava bench");
        var table = KitBuildings.Furniture(Id, "lava table");
        r.Place(table, x0 + w * 0.3f, z0 + d * 0.45f, 0f);
        r.Place(table, x0 + w * 0.7f, z0 + d * 0.45f, 0f);
        r.Place(bench, x0 + 1.4f, z0 + d - 0.95f, 180f);
        r.Place(bench, x0 + w - 1.4f, z0 + d - 0.95f, 180f);
        r.Place(KitBuildings.Furniture(Id, "lava oven"), x0 + w * 0.5f, z0 + d - 1.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "pumice lamp"), x0 + 0.9f, z0 + 1.2f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Lava, new Vector3(x0, 0f, z0), new Vector3(x0 + w, low, z0 + d));
        r.Block(SolidShape.Box, Pumice, new Vector3(x0, low, z0), new Vector3(x0 + w, top + 1.15f, z0 + d));
        r.Block(SolidShape.Box, Fern, new Vector3(x0, top + 1.15f, az), new Vector3(x0 + w, ay + 2.35f, z0 + d));
    }

    static void PumiceStore(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, low = 3f, loft = 2.4f, door = 2.4f;
        KitBuildings.Shell(r, Lava, Clinker, null, Inset, Inset, w, d, low, Thick, 0.4f, new[] { new KitOpening((w - door) * 0.5f, door, 2.6f) });
        r.Door(Inset + w * 0.5f, door, 2.6f, Inset);
        KitParts.FlatRoof(r, Lava, null, new Vector3(Inset, low, Inset), w, d, 0.3f, 0f, 0f);
        float y = low + 0.3f;
        for (int i = 0; i <= 2; i++)
            for (int j = 0; j <= 3; j++)
                if (i != 1 || j == 0 || j == 3) KitParts.Post(r, Ohia, new Vector3(Inset + 0.3f + (w - 0.6f) * i / 2f, y, Inset + 0.3f + (d - 0.6f) * j / 3f), loft, 0.18f);
        KitParts.Pitch(r, Fern, new Vector3(Inset + w * 0.5f, y + loft, Inset + d * 0.5f), w + 0.4f, d + 0.4f, 2.2f, false);
        for (int j = 0; j < 3; j++)
            foreach (float x in new[] { Inset + 0.7f, Inset + w * 0.5f + 0.4f })
                KitBuildings.Slab(r, KitPart.Footing, Pumice, new Vector3(x, y, Inset + 0.8f + (d - 1.6f) * j / 3f), new Vector3(x + w * 0.5f - 1.1f, y + 0.9f + 0.3f * j, Inset + 0.8f + (d - 1.6f) * (j + 0.8f) / 3f));
        KitParts.Beam(r, Ohia, new Vector3(Inset + w * 0.5f, y + loft - 0.2f, Inset + 0.3f), new Vector3(Inset + w * 0.5f, y + loft - 0.2f, 0.05f), 0.16f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(Inset + w * 0.5f, y + loft - 0.25f, 0.1f), new Vector3(Inset + w * 0.5f, low - 0.2f, 0.1f), 0.03f);
        r.Block(SolidShape.Box, Lava, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, y, Inset + d));
        r.Block(SolidShape.Thatch, Fern, new Vector3(Inset - 0.2f, y, Inset - 0.2f), new Vector3(Inset + w + 0.2f, y + loft + 2.2f, Inset + d + 0.2f));
    }

    static void AshField(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, gw = 6f, gd = 2f, mid = w * 0.5f, cz = d * 0.55f;
        r.Place(KitBuildings.Make(Id, "stair-street gate", gw, gd, r.seed), mid, gd * 0.5f, 0f);
        r.Door(mid, 2.4f, 2.4f, 0.3f);
        KitParts.Wall(r, Clinker, null, null, new Vector3(0.2f, 0f, 0.2f), true, mid - gw * 0.5f - 0.2f, 0.8f, 0.4f, 0f);
        KitParts.Wall(r, Clinker, null, null, new Vector3(mid + gw * 0.5f, 0f, 0.2f), true, mid - gw * 0.5f - 0.2f, 0.8f, 0.4f, 0f);
        KitParts.Wall(r, Clinker, null, null, new Vector3(0.2f, 0f, d - 0.6f), true, w - 0.4f, 0.8f, 0.4f, 0f);
        KitParts.Wall(r, Clinker, null, null, new Vector3(0.2f, 0f, 0.6f), false, d - 1.2f, 0.8f, 0.4f, 0f);
        KitParts.Wall(r, Clinker, null, null, new Vector3(w - 0.6f, 0f, 0.6f), false, d - 1.2f, 0.8f, 0.4f, 0f);
        KitParts.Floor(r, Lava, new Vector3(mid - 1f, 0f, gd), new Vector3(mid + 1f, 0.08f, cz - 2.4f));
        KitParts.RoundFloor(r, Lava, new Vector3(mid, 0f, cz), 2.6f, 0.4f);
        r.Place(KitBuildings.Furniture(Id, "plume vane"), mid, cz, 0f, 0.4f);
        r.Begin(KitPart.Footing, Pumice);
        var graves = new List<Vector3>();
        for (float z = gd + 2f; z < d - 2.4f; z += 3.2f)
            for (float x = 2f; x < w - 1.5f; x += 2.6f)
            {
                if (Mathf.Abs(x - mid) < 2f || (Mathf.Abs(x - mid) < 3.6f && Mathf.Abs(z + 0.9f - cz) < 3.8f)) continue;
                r.Add(SolidShape.Dome, Pumice, new Vector3(x, 0.25f, z + 0.9f), new Vector3(1f, 0.5f, 1.8f), Quaternion.identity);
                graves.Add(new Vector3(x, 0f, z));
            }
        foreach (var g in graves) KitParts.Plank(r, Ohia, new Vector3(g.x - 0.25f, 0f, g.z - 0.05f), new Vector3(g.x + 0.25f, 0.9f, g.z + 0.05f));
        r.Block(SolidShape.Box, Clinker, new Vector3(0.2f, 0f, 0.2f), new Vector3(w - 0.2f, 0.8f, d - 0.2f));
        r.Block(SolidShape.Box, Lava, new Vector3(mid - gw * 0.5f + 0.2f, 0f, 0.2f), new Vector3(mid + gw * 0.5f - 0.2f, 5.6f, gd - 0.2f));
    }

    static void FishLanding(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, deck = 0.9f, z0 = 2.4f, x0 = 0.5f, x1 = w - 0.5f, zg = d - 1f;
        KitParts.Stair(r, Lava, Clinker, new Vector3(w * 0.5f - 0.8f, 0f, 0.6f), 1.6f, z0 - 0.6f, 0f, deck, true);
        for (float z = z0 + 0.2f; z < d; z += 2.4f)
            foreach (float x in new[] { x0 + 0.15f, x1 - 0.15f }) KitParts.Post(r, TreeFern, new Vector3(x, 0f, Mathf.Min(z, d - 0.3f)), deck - 0.08f, 0.22f);
        KitParts.Decking(r, Ohia, new Vector3(x0, deck - 0.08f, z0), x1 - x0, d - z0 - 0.1f, 0.08f, 0.3f, true);
        foreach (float x in new[] { x0 + 0.15f, x1 - 0.15f })
            foreach (float z in new[] { z0 + 0.2f, z0 + 3.2f }) KitParts.Post(r, Ohia, new Vector3(x, deck, z), 2.3f, 0.12f);
        KitParts.Panel(r, Fern, new Vector3(x0 - 0.1f, deck + 2.3f, z0), new Vector3(x1 + 0.1f, deck + 2.4f, z0 + 3.4f));
        r.Place(KitBuildings.Furniture(Id, "lava table"), x0 + 0.5f, z0 + 1.7f, 90f, deck);
        foreach (float x in new[] { x0 + 0.2f, x1 - 0.2f }) KitParts.Post(r, Ohia, new Vector3(x, deck, zg), 2.8f, 0.14f);
        KitParts.Beam(r, Ohia, new Vector3(x0 + 0.1f, deck + 2.7f, zg), new Vector3(x1 - 0.1f, deck + 2.7f, zg), 0.12f, false);
        foreach (float x in new[] { w * 0.35f, w * 0.65f }) KitParts.Beam(r, CityLooks.Rope, new Vector3(x, deck + 2.65f, zg), new Vector3(x, deck + 1.6f, zg), 0.03f);
        KitParts.Lashing(r, new Vector3(x1 - 0.15f, deck + 0.3f, d - 0.3f), 0.22f);
        r.Door(w * 0.5f, 1.6f, 2.1f, 0.3f);
        r.Block(SolidShape.Box, Ohia, new Vector3(x0, 0f, z0), new Vector3(x1, deck, d));
        r.Block(SolidShape.Box, Fern, new Vector3(x0, deck, z0), new Vector3(x1, deck + 2.4f, z0 + 3.4f));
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

    static void Workshop(KitRecipe r) => KitWorkshop.Make(r, new WorkshopOf { wall = Lava, corner = Clinker, plinth = null, roof = Lava, frame = Ohia, bench = Ohia, stock = TreeFern, trade = Obsidian, kind = WorkshopRoof.Flat, high = 2.8f, tradeShape = SolidShape.Cone, tradeSize = new Vector3(0.8f, 1.1f, 0.8f) });
}
