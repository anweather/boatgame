using UnityEngine;

// The white grid on the salt pans (C31; the design's A.3): walls of cut salt crust with salt-pillar corners, gypsum panes for windows, date-palm beams, flat roofs, saltbush shade mats and the pink of the brine's pigment; every type of the white grid's plan by its own name (C36): the courtyard house with its windcatcher, the pan-worker's row house under its mat, the stepped salt store, the dike-crossing market, the mending slip that holds the ship under a saltbush shade beside its palm logs and wreck plank, the long salting house, the glass kiln's dome, the brine boiler, the salter's vault, the dyer's yard of hung cloth, the glassblower's paned front, the date seller's frond roof, the inn round its court, the buttressed salt barn, the burial ground of salt cists behind the dike gatehouse's arch and the fish landing's staging, and the street's dike gatehouse and windcatcher; and its furniture, salt-block benches, palm-rope string beds, low palm tables, salt crocks and palm chests, gypsum-paned lanterns, a salt-block bread oven, stalls under pink awnings, the well's sweep, a brine trough, and its signs: a salted fish hung from a palm bracket over a board whose letters are painted in pink.
public static class SaltKit
{
    const string Id = "salt";
    const string Block = "salt.saltblock", Pillar = "salt.pillar", Gypsum = "salt.gypsum", Sand = "salt.saltsand", Palm = "salt.datepalm", Bush = "salt.saltbush", Pink = "salt.pink";
    const float Thick = 0.5f, Inset = 0.3f;

    public static readonly KitCity City = new KitCity(Id, "salt", "city", "the white grid", "letters painted in the brine's pink on a whitened board",
        new[]
        {
            new KitType("courtyard house", BuildingRole.House, false, 12f, 12f, House, "one floor of salt block round a court, a flat roof, a slatted windcatcher turned to the wind, gypsum windows"),
            new KitType("pan-worker's row house", BuildingRole.PoorHouse, false, 6f, 8f, RowHouse, "one low room of plain salt block in a row at the pans' edge, no court and no tower, a saltbush mat on palm poles shading the step where the family sits"),
            new KitType("salt store", BuildingRole.Great, true, 30f, 30f, Store, "the great building: a white mass stepped like a ziggurat for loading, the city's landmark, its hall of salt inside"),
            new KitType("dike market", BuildingRole.Market, true, 16f, 16f, Market, "the square where the great dikes cross: saltbush shade mats on palm posts over the stalls"),
            new KitType("salting house", BuildingRole.Works, true, 10f, 30f, SaltingHouse, "a long shed on the water where the catch is packed in salt: barrels, tables, a counter at the door") { zone = CityZone.Waterfront, trade = "salter", water = true },
            new KitType("brine boiler", BuildingRole.Works, false, 8f, 10f, Boiler, "a fire under a shallow pan on salt-block walls, smoking under a palm frame") { trade = "salter", smoky = true },
            new KitType("glass kiln", BuildingRole.Works, true, 8f, 8f, Kiln, "a dome of salt block burning glasswort, the glassblower's bench before it") { trade = "glassmaker", smoky = true },
            new KitType("mending slip", BuildingRole.Shipyard, false, CityThemes.YardWide, CityThemes.YardDeep, MendingSlip, "the yard that holds the ship: a slip of salt sand and two plank ways from the street down to the water, salt-block keel blocks and palm shores under her, a saltbush shade on palm posts over her, palm logs and the plank and frames the wrecks give stacked beside, a salt-block tool store and a palm capstan to haul her up"),
            new KitType("salter", BuildingRole.Shop, true, 10f, 10f, Salter, "the salt shop under a barrel vault of salt block, which wants no timber, behind a square front: a counter window, salt in heaps by grade on a ledge, a palm weighing beam with its two pans, barrels along the wall") { sign = "a barrel", word = "salt shop" },
            new KitType("dyer", BuildingRole.Shop, true, 10f, 10f, Dyer, "a shop room at the street and behind it a walled yard open to the sun: dye vats of the pink, and pink cloth hung high over the walls to dry in the wind between tall palm poles") { sign = "a pink cloth", word = "dye shop" },
            new KitType("glassblower", BuildingRole.Shop, true, 8f, 8f, Glassblower, "a small shop set back under a pink awning, its front a window of gypsum panes, shelves of glass inside, the lamp oven at the back under a tall round flue of salt clay") { sign = "a glass", word = "glass shop" },
            new KitType("date seller", BuildingRole.Shop, true, 8f, 8f, DateSeller, "a booth of low salt-block walls under a hipped roof of palm fronds on four palm posts, baskets of dates on mats") { sign = "a palm", word = "date shop" },
            new KitType("inn", BuildingRole.Shop, true, 12f, 12f, Inn, "a courtyard house turned out to the street: a gate in a blank front, rooms of string beds round the open court, a meal at low tables by the well, a stair to the upper rooms and the roof") { zone = CityZone.Waterfront, sign = "a tankard", word = "inn" },
            new KitType("salt barn", BuildingRole.Store, false, 10f, 16f, SaltBarn, "two floors of salt block buttressed with salt pillars, a cart door below and a loading door above it under a palm hoist beam, vents high up") { floors = 2 },
            new KitType("burial ground", BuildingRole.Sacred, false, 24f, 24f, BurialGround, "the dead laid in salt: a low white wall round straight rows of salt-crust cists each with its pillar, the washing platform with its brine trough in the middle, date palms for shade, the dike gatehouse its gate"),
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, FishLanding, "palm staging on posts from the beach into the shallows: a gutting board and a brine trough on its planks, mullet hung on a rack, a saltbush shade, mooring posts at the water end") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true },
            new KitType("dike gatehouse", BuildingRole.Street, false, 6f, 4f, Gatehouse, "a low arch over a great dike's crossing, a flat roof with a parapet"),
            new KitType("windcatcher", BuildingRole.Street, false, 3f, 3f, Windcatcher, "a tall square tower slatted at the top, catching the wind down into a cistern"),
            new KitType("cistern tower", BuildingRole.Works, false, 6f, 8f, CisternTower, "the quarter's own great windcatcher, a tower of salt block slatted at its head and banded in the brine's pink, taking the wind down to the cistern under it; the pan-workers draw their water at its foot") { floors = 4, laid = false },
            new KitType("workshop", BuildingRole.Works, false, 12f, 12f, Workshop, "a salt-block workshop open to the street under a flat roof of salt sand, a palm-wood bench along its front, saltbush stock racked inside and a pink salt crystal tub by the bench"),
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "salt bench", 1.6f, 0.9f, Bench, "floor cushions: a saltbush mat with two pink cushions and a long bolster against the wall, sat on cross-legged in the shade; sit"),
            KitType.Piece(FurnitureKind.Bed, "string bed", 2f, 1f, Bed, "a roof cot: a palm frame strung with palm rope on four legs, carried up to sleep in the night's cool; lie"),
            KitType.Piece(FurnitureKind.Table, "palm table", 1f, 1f, Table, "a round palm-fibre tray on a low crossed stand, eaten from sitting on the floor"),
            KitType.Piece(FurnitureKind.Store, "salt crock", 0.6f, 0.6f, Crock, "a lidded jar cut from a salt pillar, its food packed in salt: the store"),
            KitType.Piece(FurnitureKind.Store, "barrel", 0.7f, 0.7f, Barrel, "a palm-staved barrel of salted fish"),
            KitType.Piece(FurnitureKind.Lamp, "gypsum lantern", 1f, 0.4f, Lantern, "a lamp-window: a salt-block wall piece paned with gypsum, the lamp on a shelf behind it, the pane its shade"),
            KitType.Piece(FurnitureKind.Hearth, "salt oven", 1.2f, 1.2f, Oven, "a tall tapering jar oven of salt clay on a salt-block step, its fire mouth at the foot: bread is slapped on its inside"),
            KitType.Piece(FurnitureKind.MarketStall, "pink stall", 2.2f, 1.4f, Stall, "salt in white heaps on a saltbush mat on the ground, a pink shade cloth pitched from two palm poles up to the wall"),
            KitType.Piece(FurnitureKind.Water, "well sweep", 3f, 1.4f, Sweep, "a salt-block well-head with a palm sweep and its bucket rope"),
            KitType.Piece("", "brine trough", 1.6f, 0.6f, Trough, "a trough cut in salt where the pans' brine is drawn",
                "on the dikes between the pans and in the salting house", "dip a pail in with one hand and carry the brine to a pan or the brine clock"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.1f, 0.3f, SignPiece, "a palm pole with a crossbar standing in the street, a salted fish hung from the bar, a pink-lettered board on the pole"),
            KitType.Piece("", "brine clock", 1.2f, 0.8f, BrineClock, "three salt pans one above another on a palm stand, brine dripping from each to the next, a gypsum plate beside marked with the hours the crust has grown to",
                "in the market square and the salting house's court", "read the hour on the gypsum by the crust's line; at dawn lift the full lowest pan with both hands and pour it into the top one"),
            KitType.Piece("", "salt-cone rack", 1.8f, 0.6f, ConeRack, "a palm lattice of three shelves of moulded salt cones drying in the wind",
                "on the salt store's terraces and along the dikes by the boiler", "take a cone in a hand to buy or carry; set a wet one on a shelf to dry"),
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
        for (float z = 4f; z < d - 1f; z += 1.4f)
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
        float top = GateArch(r, 0f, r.frontage, r.depth);
        r.Block(SolidShape.Box, Block, new Vector3(0.2f, 0f, 0.3f), new Vector3(r.frontage - 0.2f, top, r.depth - 0.3f));
    }

    static float GateArch(KitRecipe r, float x0, float w, float d)
    {
        float rise = (w - 1.2f) * 0.4f, roof = 2.2f + rise + 0.4f;
        KitParts.Arch(r, Block, Pillar, x0 + 0.6f, x0 + w - 0.6f, d * 0.5f, d - 0.6f, 0f, 2.2f, rise, 0.8f);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(x0 + 0.2f, roof, 0.3f), w - 0.4f, d - 0.6f, 0.3f, 0.8f, 0.3f);
        return roof + 1.1f;
    }

    static void Windcatcher(KitRecipe r)
    {
        float c = r.frontage * 0.5f;
        KitParts.Tower(r, Block, Palm, new Vector3(c, 0f, c), 2.6f, 2.6f, 10f, TowerHead.Slats, 2f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(c - 1.4f, 10f, c - 1.4f), 2.8f, 2.8f, 0.25f, 0f, 0f);
        r.Block(SolidShape.Box, Block, new Vector3(c - 1.3f, 0f, c - 1.3f), new Vector3(c + 1.3f, 10.25f, c + 1.3f));
    }

    static void CisternTower(KitRecipe r)
    {
        float c = r.frontage * 0.5f, z = r.depth - 2.8f, wide = 3.4f, high = 17f;
        KitBuildings.Slab(r, KitPart.Footing, Sand, new Vector3(c - 2.6f, 0f, z - 2.6f), new Vector3(c + 2.6f, 0.6f, z + 2.6f));
        KitParts.Stair(r, Block, null, new Vector3(c - 0.7f, 0f, z - 3.8f), 1.4f, 1.2f, 0f, 0.6f, true);
        KitParts.Tower(r, Block, Palm, new Vector3(c, 0.6f, z), wide, wide, high, TowerHead.Slats, 3f);
        foreach (float y in new[] { 5f, 9.5f })
            KitBuildings.Slab(r, KitPart.Wall, Pink, new Vector3(c - wide * 0.5f - 0.06f, y, z - wide * 0.5f - 0.06f), new Vector3(c + wide * 0.5f + 0.06f, y + 0.6f, z + wide * 0.5f + 0.06f));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(c - 0.45f, 0.6f, z - wide * 0.5f - 0.04f), new Vector3(c + 0.45f, 2.6f, z - wide * 0.5f));
        r.Door(c, 0.9f, 2f, 0.2f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(c - wide * 0.5f - 0.2f, 0.6f + high, z - wide * 0.5f - 0.2f), wide + 0.4f, wide + 0.4f, 0.3f, 0f, 0f);
        r.Block(SolidShape.Box, Block, new Vector3(c - wide * 0.5f, 0f, z - wide * 0.5f), new Vector3(c + wide * 0.5f, high + 0.9f, z + wide * 0.5f));
    }

    static void MendingSlip(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, mid = w * 0.5f;
        var needs = ShipBerth.Needs;
        float beam = needs.x + 0.4f, lift = 0.6f;
        float z0 = Mathf.Max(6f, d * 0.15f), length = Mathf.Min(d - z0 - 0.5f, Mathf.Max(needs.z + 0.4f, d * 0.7f));
        var lo = new Vector3(mid - beam * 0.5f, lift, z0);
        var hi = new Vector3(mid + beam * 0.5f, lift + needs.y + 0.1f, z0 + length);
        r.ShipOn(lo, hi);
        KitParts.Floor(r, Sand, new Vector3(lo.x - 0.6f, 0f, 0.4f), new Vector3(hi.x + 0.6f, 0.05f, d));
        foreach (float x in new[] { mid - 1.6f, mid + 1.6f }) KitParts.Plank(r, CityLooks.WornPlank, new Vector3(x - 0.15f, 0.05f, 1f), new Vector3(x + 0.15f, 0.15f, d - 0.05f));
        for (float z = z0 + 1f; z < hi.z - 0.6f; z += 3f)
            KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(mid - 0.4f, 0.15f, z), new Vector3(mid + 0.4f, lift, z + 0.6f));
        for (float z = z0 + 4f; z < hi.z - 3f; z += 5f)
            foreach (int side in new[] { -1, 1 })
            {
                float edge = side < 0 ? lo.x - 0.15f : hi.x + 0.15f;
                var foot = new Vector3(edge + side * 1.3f, 0.2f, z);
                KitBuildings.Slab(r, KitPart.Footing, Block, foot - new Vector3(0.25f, 0.2f, 0.25f), foot + new Vector3(0.25f, 0f, 0.25f));
                KitParts.Beam(r, Palm, foot, new Vector3(edge + side * 0.1f, 3.2f, z), 0.14f);
            }
        float roof = hi.y + 0.5f, left = lo.x - 1.9f, right = hi.x + 1.9f;
        int bays = Mathf.Max(3, Mathf.RoundToInt(length / 6f));
        for (int i = 0; i <= bays; i++)
        {
            float z = z0 + length * i / bays;
            KitParts.Post(r, Palm, new Vector3(left, 0f, z), roof, 0.25f);
            KitParts.Post(r, Palm, new Vector3(right, 0f, z), roof, 0.25f);
            KitParts.Beam(r, Palm, new Vector3(left, roof, z), new Vector3(right, roof, z), 0.18f);
        }
        KitParts.Beam(r, Palm, new Vector3(left, roof, z0), new Vector3(left, roof, z0 + length), 0.18f);
        KitParts.Beam(r, Palm, new Vector3(right, roof, z0), new Vector3(right, roof, z0 + length), 0.18f);
        KitParts.Screen(r, null, Bush, new Vector3(left - 0.2f, roof + 0.1f, z0), true, right - left + 0.4f, 0.06f, bays, 1, length);
        for (int k = 0; k < 5; k++)
        {
            float x = 0.6f + (k < 3 ? k * 0.4f : 0.2f + (k - 3) * 0.4f), y = k < 3 ? 0.18f : 0.5f;
            KitParts.Beam(r, Palm, new Vector3(x, y, z0 + 1f), new Vector3(x, y, z0 + 9f), 0.35f);
        }
        for (int k = 0; k < 6; k++)
        {
            float y = k * 0.12f;
            KitParts.Plank(r, k % 2 == 0 ? CityLooks.WornPlank : CityLooks.Tarred, new Vector3(right + 0.4f, y, z0 + 2f), new Vector3(w - 0.3f, y + 0.1f, z0 + 8f));
        }
        for (int k = 0; k < 3; k++)
        {
            float z = z0 + 10f + k * 1.2f;
            KitParts.Beam(r, CityLooks.Tarred, new Vector3(right + 0.4f, 0.1f, z), new Vector3(w - 0.4f, 1.4f, z + 0.4f), 0.16f);
        }
        float hut = lo.x - 0.6f;
        KitBuildings.Shell(r, Block, Pillar, null, 0.3f, 0.3f, hut - 0.3f, 4.5f, 2.6f, 0.4f, 0f, new[] { new KitOpening((hut - 0.3f) * 0.5f - 0.5f, 1f, 2f) });
        KitParts.FlatRoof(r, Sand, null, new Vector3(0.3f, 2.6f, 0.3f), hut - 0.3f, 4.5f, 0.2f, 0f, 0f);
        var capstan = new Vector3(hi.x + 1.5f, 0f, 2.5f);
        KitParts.Tub(r, Palm, capstan, 0.8f, 1f);
        KitParts.Beam(r, Palm, capstan + new Vector3(-0.9f, 0.9f, 0f), capstan + new Vector3(0.9f, 0.9f, 0f), 0.08f, false);
        KitParts.Beam(r, Palm, capstan + new Vector3(0f, 0.9f, -0.9f), capstan + new Vector3(0f, 0.9f, 0.9f), 0.08f, false);
        KitParts.Beam(r, CityLooks.Rope, capstan + new Vector3(-0.4f, 0.5f, 0.2f), new Vector3(mid + 0.3f, 0.3f, z0 - 0.1f), 0.04f);
        r.Door(mid, 4f, 3f, 0f, 0f);
        r.Block(SolidShape.Box, Bush, new Vector3(left - 0.2f, roof - 0.1f, z0), new Vector3(right + 0.2f, roof + 0.2f, z0 + length));
        r.Block(SolidShape.Box, Block, new Vector3(0.3f, 0f, 0.3f), new Vector3(hut, 2.8f, 4.8f));
    }

    static void RowHouse(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - 0.2f, d = r.depth, porch = 1.6f, high = v.tall == 1 ? 2.8f : 2.5f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        float window = door < w * 0.5f ? w - 1.5f : 0.7f;
        var front = new[] { new KitOpening(door - KitBuildings.DoorWide * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh), new KitOpening(window, 0.6f, 0.5f, 1.6f) };
        KitBuildings.Shell(r, Block, null, null, 0.1f, porch, w, d - porch - 0.1f, high, 0.4f, 0f, front);
        r.Door(0.1f + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, porch);
        KitParts.FlatRoof(r, Sand, null, new Vector3(0.1f, high, porch), w, d - porch - 0.1f, 0.2f, 0f, 0f);
        foreach (float x in new[] { 0.35f, w - 0.15f }) KitParts.Post(r, Palm, new Vector3(x, 0f, 0.3f), 2.2f, 0.14f);
        KitParts.Beam(r, Palm, new Vector3(0.35f, 2.2f, 0.3f), new Vector3(w - 0.15f, 2.2f, 0.3f), 0.1f);
        KitParts.Screen(r, null, Bush, new Vector3(0.2f, 2.25f, 0.2f), true, w - 0.2f, 0.05f, 2, 1, porch - 0.2f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), door < w * 0.5f ? w - 1.1f : 1.2f, porch - 0.5f, 180f, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt crock"), door < w * 0.5f ? 0.1f + door + 1f : 0.1f + door - 1f, porch - 0.4f, 0f, 0f);
        if (v.extra == 1) r.Place(KitBuildings.Furniture(Id, "string bed"), 0.1f + w * 0.5f, porch + (d - porch) * 0.6f, 90f, high + 0.2f);
        r.Block(SolidShape.Box, Block, new Vector3(0.1f, 0f, porch), new Vector3(0.1f + w, high + 0.2f, d - 0.1f));
        r.Block(SolidShape.Box, Bush, new Vector3(0.2f, 2.2f, 0.2f), new Vector3(w, 2.3f, porch));
    }

    static void Salter(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, spring = 1.6f, rise = Mathf.Min(3f, w * 0.3f), face = spring + rise + 0.6f, arcade = 0.9f;
        float a1 = w * 0.5f, a2 = w - 0.6f, door = w * 0.28f, back = d - 0.8f;
        KitParts.Arch(r, Block, Pillar, 0.5f, w - 0.5f, (arcade + back) * 0.5f, back - arcade, 0f, spring, rise, 0.6f);
        var front = new[] { new KitOpening(door - 0.2f - 0.7f, 1.4f, 2.2f), new KitOpening(a1 + 0.1f, w * 0.5f - 1.4f, 1.1f, 0.9f) };
        KitParts.Wall(r, Block, Pillar, null, new Vector3(0.2f, 0f, 0.3f), true, w - 0.4f, face, 0.6f, 0f, front);
        KitParts.Wall(r, Block, Pillar, null, new Vector3(0.2f, 0f, back), true, w - 0.4f, spring + rise + 0.3f, 0.5f, 0f, new KitOpening(w * 0.5f - 0.5f, 0.6f, 0.6f, spring + 0.6f));
        r.Door(door, 1.4f, 2.2f, 0.3f);
        KitBuildings.Sign(r, Palm, Palm, Palm, new Vector3(w - 1.5f, 2.9f, 0.15f), 1f, SolidShape.Round, new Vector3(0.35f, 0.45f, 0.35f));
        r.sign = "a barrel";
        KitBuildings.Inner(r, Sand, null, 0.2f, 0.3f, w - 0.4f, d - 0.6f, 0.6f, spring);
        KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(0.9f, 0f, d - 1.6f), new Vector3(w - 0.9f, 0.5f, d - 0.8f));
        r.Begin(KitPart.Tub, Sand);
        for (float x = 1.5f; x < w - 1.2f; x += 1.4f)
            r.Add(SolidShape.Cone, Sand, new Vector3(x, 0.85f, d - 1.2f), new Vector3(1f, 0.7f, 0.7f), Quaternion.identity);
        KitBuildings.Slab(r, KitPart.Plank, Block, new Vector3(a1 + 0.3f, 0f, arcade + 0.7f), new Vector3(a2 - 0.6f, 0.9f, arcade + 1.2f));
        var beam = new Vector3(w * 0.68f, 0f, d * 0.6f);
        KitParts.Post(r, Palm, beam, 2.2f, 0.14f);
        KitParts.Beam(r, Palm, beam + new Vector3(-0.8f, 2.1f, 0f), beam + new Vector3(0.8f, 2.1f, 0f), 0.07f, false);
        foreach (float s in new[] { -0.7f, 0.7f })
        {
            KitParts.Beam(r, CityLooks.Rope, beam + new Vector3(s, 2.1f, 0f), beam + new Vector3(s, 2.1f - 0.9f, 0f), 0.02f);
            KitParts.Tub(r, Palm, beam + new Vector3(s, 1.15f, 0f), 0.4f, 0.06f);
        }
        var barrel = KitBuildings.Furniture(Id, "barrel");
        for (float z = arcade + 1.5f; z < d - 2.4f; z += 0.9f) r.Place(barrel, 1.2f, z, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), w * 0.35f + 0.6f, d * 0.6f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(0.2f, 0f, 0.3f), new Vector3(w - 0.2f, spring, d - 0.3f));
        r.Block(SolidShape.Prism, Block, new Vector3(0.2f, spring, 0.3f), new Vector3(w - 0.2f, face, d - 0.3f));
    }

    static void Dyer(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, shop = Mathf.Max(4f, d * 0.4f), high = 3f, yard = 1.6f;
        float door = w * 0.5f;
        var front = KitBuildings.Front(r, w - 0.6f, door - 0.3f, 2);
        var back = new[] { new KitOpening(door - 0.3f - 0.8f, 1.6f, 2.2f) };
        KitBuildings.Shell(r, Block, Pillar, null, 0.3f, 0.3f, w - 0.6f, shop, high, Thick, 0f, front, back);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(0.3f, high, 0.3f), w - 0.6f, shop, 0.2f, 0.4f, 0.2f);
        r.Door(door, KitBuildings.DoorWide, KitBuildings.DoorHigh, 0.3f);
        KitBuildings.Sign(r, Palm, Palm, Pink, new Vector3(0.5f, 2.7f, 0.15f), 1f, SolidShape.Box, new Vector3(0.4f, 0.6f, 0.04f));
        r.sign = "a pink cloth";
        KitParts.Wall(r, Block, null, null, new Vector3(0.3f, 0f, d - 0.7f), true, w - 0.6f, yard, 0.4f, 0f);
        KitParts.Wall(r, Block, null, null, new Vector3(0.3f, 0f, 0.3f + shop), false, d - shop - 1f, yard, 0.4f, 0f);
        KitParts.Wall(r, Block, null, null, new Vector3(w - 0.7f, 0f, 0.3f + shop), false, d - shop - 1f, yard, 0.4f, 0f);
        r.Inside = true;
        KitParts.Floor(r, Sand, new Vector3(0.8f, 0f, 0.8f), new Vector3(w - 0.8f, 0.05f, d - 0.7f));
        KitParts.Plank(r, Palm, new Vector3(0.8f, 1.2f, shop - 0.1f), new Vector3(door - 1.2f, 1.25f, shop + 0.2f));
        r.Begin(KitPart.Panel, Pink);
        for (float x = 1f; x < door - 1.3f; x += 0.5f) r.Add(SolidShape.Round, Pink, new Vector3(x + 0.2f, 1.4f, shop + 0.05f), new Vector3(0.3f, 0.3f, 0.3f), Quaternion.Euler(0f, 0f, 90f));
        r.Place(KitBuildings.Furniture(Id, "palm table"), w - 2f, 1.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), w - 2f, shop - 0.4f, 180f);
        float vats = 0.3f + shop + 1.4f;
        foreach (float x in new[] { 1.6f, w - 1.6f })
        {
            KitParts.Tub(r, Block, new Vector3(x, 0f, vats), 1.1f, 0.8f);
            KitBuildings.Slab(r, KitPart.Panel, Pink, new Vector3(x - 0.4f, 0.8f, vats - 0.4f), new Vector3(x + 0.4f, 0.83f, vats + 0.4f));
        }
        float z1 = vats + 1.2f, z2 = d - 1.3f;
        foreach (float x in new[] { 1.2f, w - 1.2f })
            foreach (float z in new[] { z1, z2 })
                KitParts.Post(r, Palm, new Vector3(x, 0f, z), 6.2f, 0.16f);
        foreach (float z in new[] { z1, z2 })
        {
            KitParts.Beam(r, Palm, new Vector3(1.2f, 6.1f, z), new Vector3(w - 1.2f, 6.1f, z), 0.08f);
            for (float x = 1.6f; x < w - 1.6f; x += 1.5f)
                KitParts.Panel(r, Pink, new Vector3(x, 3.4f, z - 0.02f), new Vector3(x + 1.2f, 6.05f, z + 0.02f));
        }
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(0.3f, 0f, 0.3f), new Vector3(w - 0.3f, high + 0.6f, 0.3f + shop));
        r.Block(SolidShape.Box, Pink, new Vector3(1.2f, 3.4f, z1), new Vector3(w - 1.2f, 6.2f, z2));
    }

    static void Glassblower(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, set = 1.4f, high = 3.2f, inner = w - 0.6f;
        float door = 0.3f + 1.2f;
        var front = new[] { new KitOpening(door - 0.3f - KitBuildings.DoorWide * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh), new KitOpening(2.4f, inner - 3f, 1.8f, 0.6f) };
        KitBuildings.Shell(r, Block, Pillar, null, 0.3f, set, inner, d - set - 0.3f, high, Thick, 0f, front);
        KitParts.Screen(r, Palm, Gypsum, new Vector3(0.3f + 2.4f, 0.6f, set + 0.2f), true, inner - 3f, 1.8f, 4, 2, 0.1f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(0.3f, high, set), inner, d - set - 0.3f, 0.2f, 0f, 0f);
        KitParts.Tub(r, Sand, new Vector3(w * 0.7f, high, d - 1.4f), 1f, 2.6f);
        foreach (float x in new[] { 0.4f, w - 0.4f }) KitParts.Post(r, Palm, new Vector3(x, 0f, 0.2f), 2.5f, 0.1f);
        r.Begin(KitPart.Panel, Pink);
        r.Add(SolidShape.Box, Pink, new Vector3(w * 0.5f, 2.65f, 0.8f), new Vector3(w - 0.6f, 0.03f, 1.3f), Quaternion.Euler(-12f, 0f, 0f));
        r.Door(door, KitBuildings.DoorWide, KitBuildings.DoorHigh, set);
        KitBuildings.Sign(r, Palm, Palm, Gypsum, new Vector3(w - 1.4f, 2.3f, 0.15f), 1f, SolidShape.Cone, new Vector3(0.2f, 0.3f, 0.2f));
        r.sign = "a glass";
        KitBuildings.Inner(r, Sand, Block, 0.3f, set, inner, d - set - 0.3f, Thick, high);
        r.Place(KitBuildings.Furniture(Id, "salt oven"), w * 0.7f, d - 1.4f, 180f);
        for (int k = 0; k < 2; k++)
        {
            float y = 0.9f + k * 0.6f;
            KitParts.Plank(r, Palm, new Vector3(0.8f, y, set + 1.4f), new Vector3(1.2f, y + 0.04f, d - 1f));
            r.Begin(KitPart.Tub, Gypsum);
            for (float z = set + 1.6f; z < d - 1.2f; z += 0.4f) r.Add(SolidShape.Round, Gypsum, new Vector3(1f, y + 0.16f, z), new Vector3(0.14f, 0.28f, 0.14f), Quaternion.identity);
        }
        r.Place(KitBuildings.Furniture(Id, "salt bench"), w * 0.5f, set + 2.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt crock"), w - 1f, set + 1.2f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(0.3f, 0f, set), new Vector3(w - 0.3f, high + 0.2f, d - 0.3f));
        r.Block(SolidShape.Round, Sand, new Vector3(w * 0.7f - 0.5f, high, d - 1.9f), new Vector3(w * 0.7f + 0.5f, high + 2.6f, d - 0.9f));
    }

    static void DateSeller(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, wall = 1.1f, eaves = 3f, gap = 1.8f;
        var front = new[] { new KitOpening((w - 0.6f) * 0.5f - gap * 0.5f, gap, wall) };
        KitBuildings.Shell(r, Block, null, null, 0.3f, 0.3f, w - 0.6f, d - 0.6f, wall, 0.4f, 0f, front);
        foreach (float x in new[] { 0.5f, w - 0.5f })
            foreach (float z in new[] { 0.5f, d - 0.5f })
                KitParts.Post(r, Palm, new Vector3(x, wall, z), eaves - wall, 0.2f);
        KitParts.Beam(r, Palm, new Vector3(0.5f, eaves, 0.5f), new Vector3(w - 0.5f, eaves, 0.5f), 0.14f);
        KitParts.Beam(r, Palm, new Vector3(0.5f, eaves, d - 0.5f), new Vector3(w - 0.5f, eaves, d - 0.5f), 0.14f);
        KitParts.Pitch(r, Bush, new Vector3(w * 0.5f, eaves, d * 0.5f), w - 0.1f, d - 0.1f, 1.9f, false);
        r.Door(w * 0.5f, gap, 2.6f, 0.3f);
        KitBuildings.Sign(r, Palm, Palm, Palm, new Vector3(0.6f, 2.7f, 0.15f), 1f, SolidShape.Cone, new Vector3(0.4f, 0.5f, 0.1f));
        r.sign = "a palm";
        KitBuildings.Inner(r, Sand, null, 0.3f, 0.3f, w - 0.6f, d - 0.6f, 0.4f, wall);
        KitBuildings.Slab(r, KitPart.Floor, Bush, new Vector3(0.8f, 0.05f, d - 2.2f), new Vector3(w - 0.8f, 0.08f, d - 0.8f));
        foreach (float x in new[] { 1.4f, 2.6f, w - 2.6f, w - 1.4f })
        {
            KitParts.Tub(r, Bush, new Vector3(x, 0.08f, d - 1.4f), 0.7f, 0.45f);
            r.Begin(KitPart.Tub, Palm);
            r.Add(SolidShape.Dome, Palm, new Vector3(x, 0.63f, d - 1.4f), new Vector3(0.6f, 0.2f, 0.6f), Quaternion.identity);
        }
        KitParts.Beam(r, CityLooks.Rope, new Vector3(w * 0.5f, eaves, d * 0.5f), new Vector3(w * 0.5f, 2.3f, d * 0.5f), 0.02f);
        r.Begin(KitPart.Panel, Palm);
        r.Add(SolidShape.Cone, Palm, new Vector3(w * 0.5f, 2.05f, d * 0.5f), new Vector3(0.4f, 0.5f, 0.4f), Quaternion.Euler(180f, 0f, 0f));
        r.Place(KitBuildings.Furniture(Id, "palm table"), 1.6f, d * 0.45f, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), w - 1.6f, d * 0.45f, 270f);
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(0.3f, 0f, 0.3f), new Vector3(w - 0.3f, eaves, d - 0.3f));
        r.Block(SolidShape.Pyramid, Bush, new Vector3(0.05f, eaves, 0.05f), new Vector3(w - 0.05f, eaves + 1.9f, d - 0.05f));
    }

    static void Inn(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, high = 3.2f, upper = 2.6f, wing = Mathf.Max(3.5f, w * 0.3f), back = Mathf.Max(4f, d * 0.33f);
        float gate = 2f, mid = w * 0.5f, x0 = 0.3f, z0 = 0.3f, ww = w - 0.6f, dd = d - 0.6f;
        float wingIn = x0 + wing, wingOut = w - 0.3f - wing, backIn = d - 0.3f - back;
        var front = new[] { new KitOpening(mid - x0 - gate * 0.5f, gate, 2.6f), new KitOpening(1.2f, 0.6f, 0.5f, 1.8f), new KitOpening(ww - 1.8f, 0.6f, 0.5f, 1.8f) };
        KitBuildings.Shell(r, Block, Pillar, null, x0, z0, ww, dd, high, Thick, 0f, front);
        r.Door(mid, gate, 2.6f, z0);
        float run = backIn - z0 - Thick;
        var wingDoors = new[] { new KitOpening(run * 0.25f - 0.6f, 1.2f, 2.2f), new KitOpening(run * 0.7f - 0.6f, 1.2f, 2.2f) };
        KitParts.Wall(r, Block, null, null, new Vector3(wingIn - Thick, 0f, z0 + Thick), false, run, high, Thick, 0f, wingDoors);
        KitParts.Wall(r, Block, null, null, new Vector3(wingOut, 0f, z0 + Thick), false, run, high, Thick, 0f, wingDoors);
        KitParts.Wall(r, Block, Pillar, null, new Vector3(x0, 0f, backIn), true, ww, high, Thick, 0f, new KitOpening(mid - x0 - 0.7f, 1.4f, 2.2f), new KitOpening(1.4f, 1f, 2.1f), new KitOpening(ww - 2.4f, 1f, 2.1f));
        KitParts.FlatRoof(r, Sand, Block, new Vector3(x0, high, z0), wing, backIn - z0, 0.2f, 0.6f, 0.2f);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(wingOut, high, z0), wing, backIn - z0, 0.2f, 0.6f, 0.2f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(x0, high, backIn), ww, back, 0.2f, 0f, 0f);
        float up = high + 0.2f;
        var upperFront = new[] { new KitOpening(ww * 0.25f, 0.8f, 1f, 0.9f), new KitOpening(ww * 0.5f - 0.5f, 1f, 2f), new KitOpening(ww * 0.75f - 0.8f, 0.8f, 1f, 0.9f) };
        KitParts.Wall(r, Block, Pillar, null, new Vector3(x0, up, backIn), true, ww, upper, Thick, 0f, upperFront);
        KitParts.Wall(r, Block, Pillar, null, new Vector3(x0, up, d - 0.3f - Thick), true, ww, upper, Thick, 0f);
        KitParts.Wall(r, Block, null, null, new Vector3(x0, up, backIn + Thick), false, back - Thick * 2f, upper, Thick, 0f);
        KitParts.Wall(r, Block, null, null, new Vector3(w - 0.3f - Thick, up, backIn + Thick), false, back - Thick * 2f, upper, Thick, 0f);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(x0, up + upper, backIn), ww, back, 0.2f, 0.6f, 0.2f);
        KitBuildings.Sign(r, Palm, Palm, Palm, new Vector3(w - 1.8f, 2.9f, 0.15f), 1f, SolidShape.Round, new Vector3(0.25f, 0.3f, 0.25f));
        r.sign = "a tankard";
        KitBuildings.Inner(r, Sand, null, x0, z0, ww, dd, Thick, high);
        KitParts.Stair(r, Block, null, new Vector3(wingIn + 0.1f, 0f, z0 + Thick + 0.6f), 0.9f, Mathf.Min(run - 1.4f, 4.4f), 0f, high + 0.2f, true);
        var bed = KitBuildings.Furniture(Id, "string bed");
        foreach (float x in new[] { x0 + Thick + 0.7f, w - 0.3f - Thick - 0.7f })
        {
            r.Place(bed, x, z0 + Thick + run * 0.45f, 90f);
            if (run > 6f) r.Place(bed, x, z0 + Thick + run - 1.2f, 90f);
        }
        r.Place(KitBuildings.Furniture(Id, "well sweep"), mid + 0.4f, backIn - 1.4f, 0f);
        r.Place(KitBuildings.Furniture(Id, "palm table"), mid + 1f, z0 + Thick + 2.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), mid + 1f, z0 + Thick + 3.4f, 180f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), x0 + 2f, d - 1.6f, 180f);
        r.Place(KitBuildings.Furniture(Id, "salt oven"), w - 1.6f, d - 1.6f, 180f);
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(x0, 0f, z0), new Vector3(w - 0.3f, high + 0.8f, d - 0.3f));
        r.Block(SolidShape.Box, Block, new Vector3(x0, high, backIn), new Vector3(w - 0.3f, up + upper + 0.8f, d - 0.3f));
    }

    static void SaltBarn(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, high = 6.4f, x0 = 0.9f, z0 = 1.2f, ww = w - 1.8f, dd = d - 1.5f, mid = w * 0.5f;
        var front = new[] { new KitOpening(mid - x0 - 1.2f, 2.4f, 2.6f), new KitOpening(mid - x0 - 0.8f, 1.6f, 1.6f, 3.6f) };
        var side = new System.Collections.Generic.List<KitOpening>();
        for (float z = 1.5f; z < dd - 2.5f; z += 3f) side.Add(new KitOpening(z, 0.5f, 0.3f, 5.6f));
        KitBuildings.Shell(r, Block, Pillar, Pillar, x0, z0, ww, dd, high, 0.6f, 0.6f, front, null, side.ToArray(), side.ToArray());
        KitParts.FlatRoof(r, Sand, Block, new Vector3(x0, high, z0), ww, dd, 0.3f, 0.4f, 0.25f);
        r.Door(mid, 2.4f, 2.6f, z0);
        for (float z = z0 + 1.5f; z < z0 + dd - 1f; z += Mathf.Max(3f, dd / 4f))
        {
            KitParts.Tower(r, Pillar, null, new Vector3(0.6f, 0f, z), 0.6f, 0.9f, high - 1f, TowerHead.None, 0f);
            KitParts.Tower(r, Pillar, null, new Vector3(w - 0.6f, 0f, z), 0.6f, 0.9f, high - 1f, TowerHead.None, 0f);
        }
        KitParts.Beam(r, Palm, new Vector3(mid, 5.8f, z0 + 0.8f), new Vector3(mid, 5.8f, 0.3f), 0.2f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(mid, 5.7f, 0.45f), new Vector3(mid, 3.2f, 0.45f), 0.03f);
        KitParts.Tub(r, Bush, new Vector3(mid, 2.6f, 0.55f), 0.5f, 0.6f);
        r.Block(SolidShape.Box, Block, new Vector3(0.3f, 0f, z0), new Vector3(w - 0.3f, high + 0.7f, z0 + dd));
    }

    static void BurialGround(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, mid = w * 0.5f, wall = 1.2f, gate = 6f, gateDeep = 4f;
        float g0 = mid - gate * 0.5f;
        KitParts.Wall(r, Block, Pillar, null, new Vector3(0.3f, 0f, 1.6f), true, g0 - 0.3f, wall, 0.4f, 0f);
        KitParts.Wall(r, Block, Pillar, null, new Vector3(g0 + gate, 0f, 1.6f), true, w - 0.3f - g0 - gate, wall, 0.4f, 0f);
        KitParts.Wall(r, Block, Pillar, null, new Vector3(0.3f, 0f, d - 0.7f), true, w - 0.6f, wall, 0.4f, 0f);
        KitParts.Wall(r, Block, null, null, new Vector3(0.3f, 0f, 2f), false, d - 2.7f, wall, 0.4f, 0f);
        KitParts.Wall(r, Block, null, null, new Vector3(w - 0.7f, 0f, 2f), false, d - 2.7f, wall, 0.4f, 0f);
        float top = GateArch(r, g0, gate, gateDeep);
        r.Door(mid, gate - 2.4f, 2.2f, 0.3f, 0f);
        float pc = d * 0.55f, half = Mathf.Min(w, d) * 0.14f;
        KitBuildings.Slab(r, KitPart.Floor, Block, new Vector3(mid - half, 0f, pc - half), new Vector3(mid + half, 0.5f, pc + half));
        KitParts.Stair(r, Block, null, new Vector3(mid - 0.8f, 0f, pc - half - 0.9f), 1.6f, 0.9f, 0f, 0.5f, true);
        r.Place(KitBuildings.Furniture(Id, "brine trough"), mid, pc + 0.4f, 0f, 0.5f);
        r.Begin(KitPart.Floor, Sand);
        r.Box(Sand, new Vector3(mid - 0.6f, 0.5f, pc - 0.6f), new Vector3(mid + 0.6f, 0.58f, pc - 0.2f));
        for (float x = 2f; x < w - 2.4f; x += 2f)
        {
            if (Mathf.Abs(x + 0.45f - mid) < 1.8f) continue;
            for (float z = gateDeep + 1.6f; z < d - 3.2f; z += 3.2f)
            {
                if (Mathf.Abs(x + 0.45f - mid) < half + 1f && Mathf.Abs(z + 1.1f - pc) < half + 1.6f) continue;
                KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(x, 0f, z), new Vector3(x + 0.9f, 0.4f, z + 2.2f));
                KitBuildings.Slab(r, KitPart.Panel, Pillar, new Vector3(x + 0.25f, 0f, z + 2.2f), new Vector3(x + 0.65f, 1.1f, z + 2.45f));
            }
        }
        foreach (var at in new[] { new Vector3(1.4f, 0f, d - 1.6f), new Vector3(w - 1.4f, 0f, d - 1.6f), new Vector3(1.4f, 0f, 3.2f), new Vector3(w - 1.4f, 0f, 3.2f) })
        {
            KitParts.Post(r, Palm, at, 5.5f, 0.3f);
            r.Begin(KitPart.Panel, Bush);
            r.Add(SolidShape.Dome, Bush, at + new Vector3(0f, 5.6f, 0f), new Vector3(2.2f, 0.9f, 2.2f), Quaternion.identity);
        }
        r.Block(SolidShape.Box, Block, new Vector3(0.3f, 0f, 1.6f), new Vector3(w - 0.3f, wall, d - 0.3f));
        r.Block(SolidShape.Box, Block, new Vector3(g0 + 0.2f, 0f, 0.3f), new Vector3(g0 + gate - 0.2f, top, gateDeep - 0.3f));
    }

    static void FishLanding(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, deck = 0.6f, x0 = 0.4f, x1 = w - 0.4f, z0 = 1f;
        KitParts.Stair(r, Palm, null, new Vector3(w * 0.5f - 1f, 0f, 0f), 2f, z0, 0f, deck, true);
        for (float z = z0 + 0.3f; z < d - 0.2f; z += 2.5f)
            foreach (float x in new[] { x0 + 0.2f, x1 - 0.2f })
                KitParts.Post(r, Palm, new Vector3(x, 0f, z), deck - 0.06f, 0.2f);
        KitParts.Decking(r, Palm, new Vector3(x0, deck - 0.06f, z0), x1 - x0, d - z0 - 0.2f, 0.06f, 0.45f, true);
        r.floor = deck;
        foreach (float x in new[] { x0 + 0.2f, x1 - 0.2f }) KitParts.Post(r, Palm, new Vector3(x, 0f, d - 0.4f), deck + 1.4f, 0.24f);
        KitBuildings.Legs(r, Palm, x0 + 0.3f, z0 + 2.2f, x0 + 0.3f + 0.7f, z0 + 2.2f + 1.6f, deck + 0.85f, 0.08f);
        KitParts.Plank(r, CityLooks.WornPlank, new Vector3(x0 + 0.2f, deck + 0.85f, z0 + 2.1f), new Vector3(x0 + 1.1f, deck + 0.92f, z0 + 3.9f));
        r.Place(KitBuildings.Furniture(Id, "brine trough"), x1 - 0.4f, z0 + 3f, 90f);
        float rz = d * 0.65f;
        foreach (float x in new[] { x0 + 0.3f, x1 - 0.3f }) KitParts.Post(r, Palm, new Vector3(x, deck, rz), 2f, 0.12f);
        KitParts.Beam(r, Palm, new Vector3(x0 + 0.3f, deck + 1.95f, rz), new Vector3(x1 - 0.3f, deck + 1.95f, rz), 0.07f);
        r.Begin(KitPart.Panel, Sand);
        for (float x = x0 + 0.7f; x < x1 - 0.5f; x += 0.45f)
            r.Add(SolidShape.Prism, Sand, new Vector3(x, deck + 1.6f, rz), new Vector3(0.18f, 0.55f, 0.05f), Quaternion.identity);
        foreach (float x in new[] { x0 + 0.2f, x1 - 0.2f })
            foreach (float z in new[] { z0 + 1.5f, z0 + 4.5f })
                KitParts.Post(r, Palm, new Vector3(x, deck, z), 2.3f, 0.12f);
        KitParts.Screen(r, null, Bush, new Vector3(x0, deck + 2.3f, z0 + 1.3f), true, x1 - x0, 0.05f, 2, 1, 3.4f);
        KitParts.Tub(r, Bush, new Vector3(w * 0.5f + 0.5f, deck, d - 1.6f), 0.6f, 0.5f);
        r.Door(w * 0.5f, 2f, 2.2f, 0f, 0f);
        r.Block(SolidShape.Box, Palm, new Vector3(x0, 0f, z0), new Vector3(x1, deck, d - 0.2f));
        r.Block(SolidShape.Box, Bush, new Vector3(x0, deck + 2.3f, z0 + 1.3f), new Vector3(x1, deck + 2.4f, z0 + 4.7f));
    }

    static void Bench(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Floor, Bush, new Vector3(0f, 0f, 0f), new Vector3(1.6f, 0.03f, 0.9f));
        KitBuildings.Slab(r, KitPart.Panel, Pink, new Vector3(0.15f, 0.03f, 0.1f), new Vector3(0.75f, 0.15f, 0.6f));
        KitBuildings.Slab(r, KitPart.Panel, Pink, new Vector3(0.85f, 0.03f, 0.1f), new Vector3(1.45f, 0.15f, 0.6f));
        r.Begin(KitPart.Panel, Pink);
        r.Add(SolidShape.Round, Pink, new Vector3(0.8f, 0.17f, 0.76f), new Vector3(0.28f, 1.5f, 0.28f), Quaternion.Euler(0f, 0f, 90f));
        r.Rest(new Vector3(0.8f, 0.15f, 0.35f), 180f, RestPose.Floor, 2);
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
        KitParts.Beam(r, Palm, new Vector3(0.2f, 0f, 0.35f), new Vector3(0.8f, 0.3f, 0.35f), 0.05f);
        KitParts.Beam(r, Palm, new Vector3(0.8f, 0f, 0.35f), new Vector3(0.2f, 0.3f, 0.35f), 0.05f);
        KitParts.Beam(r, Palm, new Vector3(0.2f, 0f, 0.65f), new Vector3(0.8f, 0.3f, 0.65f), 0.05f);
        KitParts.Beam(r, Palm, new Vector3(0.8f, 0f, 0.65f), new Vector3(0.2f, 0.3f, 0.65f), 0.05f);
        r.Begin(KitPart.Plank, Palm);
        r.Add(SolidShape.Round, Palm, new Vector3(0.5f, 0.32f, 0.5f), new Vector3(0.95f, 0.04f, 0.95f), Quaternion.identity);
        KitParts.Lashing(r, new Vector3(0.5f, 0.15f, 0.5f), 0.06f, false);
    }

    static void Crock(KitRecipe r)
    {
        KitParts.Tub(r, Pillar, new Vector3(0.3f, 0f, 0.3f), 0.5f, 0.7f);
        r.Begin(KitPart.Tub, Pillar);
        r.Add(SolidShape.Cone, Pillar, new Vector3(0.3f, 0.78f, 0.3f), new Vector3(0.5f, 0.16f, 0.5f), Quaternion.identity);
    }

    static void Lantern(KitRecipe r)
    {
        KitParts.Wall(r, Block, null, null, new Vector3(0f, 0f, 0.05f), true, 1f, 1.5f, 0.3f, 0f, new KitOpening(0.3f, 0.4f, 0.5f, 0.8f));
        KitParts.Screen(r, Palm, Gypsum, new Vector3(0.3f, 0.8f, 0.1f), true, 0.4f, 0.5f, 2, 2, 0.04f);
        KitParts.Plank(r, Palm, new Vector3(0.3f, 0.8f, 0.25f), new Vector3(0.7f, 0.84f, 0.4f));
    }

    static void Oven(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(0.1f, 0f, 0.1f), new Vector3(1.1f, 0.2f, 1.1f));
        r.Begin(KitPart.Tower, Sand);
        r.Add(SolidShape.Cone, Sand, new Vector3(0.6f, 0.75f, 0.6f), new Vector3(0.85f, 1.1f, 0.85f), Quaternion.identity);
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(0.45f, 0.22f, 0.16f), new Vector3(0.75f, 0.42f, 0.2f));
    }

    static void Stall(KitRecipe r)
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

    static void SignPiece(KitRecipe r)
    {
        KitParts.Post(r, Palm, new Vector3(0.15f, 0f, 0.15f), 2.1f, 0.1f);
        KitParts.Beam(r, Palm, new Vector3(0.1f, 2f, 0.15f), new Vector3(1.05f, 2f, 0.15f), 0.06f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.9f, 2f, 0.15f), new Vector3(0.9f, 1.65f, 0.15f), 0.02f);
        r.Begin(KitPart.Panel, Sand);
        r.Add(SolidShape.Prism, Sand, new Vector3(0.9f, 1.5f, 0.15f), new Vector3(0.2f, 0.32f, 0.06f), Quaternion.identity);
        KitParts.Plank(r, Palm, new Vector3(0.22f, 1.05f, 0.1f), new Vector3(0.8f, 1.4f, 0.16f));
    }

    static void BrineClock(KitRecipe r)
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

    static void ConeRack(KitRecipe r)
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

    static void Workshop(KitRecipe r) => KitWorkshop.Make(r, new WorkshopOf { wall = Block, corner = Pillar, plinth = null, roof = Sand, frame = Palm, bench = Palm, stock = Bush, trade = Pink, kind = WorkshopRoof.Flat, high = 3.2f, awning = 2.2f, tradeShape = SolidShape.Round, tradeSize = new Vector3(1.2f, 0.9f, 1.2f) });
}
