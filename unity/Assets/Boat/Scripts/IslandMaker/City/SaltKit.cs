using UnityEngine;

// The white grid on the salt (C31; the design's A.3): walls of cut salt block, gypsum plaster, date palm and wind towers. This file is its catalog: every kind of building and piece of furniture, each with its size, what it is for and what it tells, and the method that makes it, which stands in the SaltCity file named for it.
public static class SaltKit
{
    public const string Id = "salt";

    public static readonly KitCity City = SaltStreetKit.Filled(new KitCity(Id, "salt", "city", "the white grid", "letters painted in the brine's pink on a whitened board",
        new[]
        {
            new KitType("courtyard house", BuildingRole.House, false, 12f, 12f, SaltCityBuildings.House, "one floor of salt block round a court, a flat roof, a slatted windcatcher turned to the wind, gypsum windows"),
            new KitType("pan-worker's row house", BuildingRole.PoorHouse, false, 6f, 8f, SaltCityBuildings.RowHouse, "one low room of plain salt block in a row at the pans' edge, no court and no tower, a saltbush mat on palm poles shading the step where the family sits"),
            new KitType("salt store", BuildingRole.Great, true, 30f, 30f, SaltCityBuildings.Store, "the great building: a white mass stepped like a ziggurat for loading, the city's landmark, its hall of salt inside"),
            new KitType("dike market", BuildingRole.Market, true, 16f, 16f, HeapMarket.Make, "the square where the great dikes cross: the salt heaped in the middle, and round it cloths and saltbush mats on palm posts over goods on the ground"),
            new KitType("salting house", BuildingRole.Works, true, 10f, 30f, SaltCityBuildings.SaltingHouse, "a long shed on the water where the catch is packed in salt: barrels, tables, a counter at the door") { zone = CityZone.Waterfront, trade = "salter", water = true },
            new KitType("brine boiler", BuildingRole.Works, false, 8f, 10f, SaltCityBuildings.Boiler, "a fire under a shallow pan on salt-block walls, smoking under a palm frame") { trade = "salter", smoky = true },
            new KitType("glass kiln", BuildingRole.Works, true, 8f, 8f, SaltCityBuildings.Kiln, "a dome of salt block burning glasswort, the glassblower's bench before it") { trade = "glassmaker", smoky = true },
            new KitType("mending slip", BuildingRole.Shipyard, false, CityThemes.YardWide, CityThemes.YardDeep, SaltCityBuildings.MendingSlip, "the yard that holds the ship: a slip of salt sand and two plank ways from the street down to the water, salt-block keel blocks and palm shores under her, a saltbush shade on palm posts over her, palm logs and the plank and frames the wrecks give stacked beside, a salt-block tool store and a palm capstan to haul her up"),
            new KitType("salter", BuildingRole.Shop, true, 10f, 10f, SaltCityShops.Salter, "the salt shop under a barrel vault of salt block, which wants no timber, behind a square front: a counter window, salt in heaps by grade on a ledge, a palm weighing beam with its two pans, barrels along the wall") { sign = "a barrel", word = "salt shop" },
            new KitType("dyer", BuildingRole.Shop, true, 10f, 10f, SaltCityShops.Dyer, "a shop room at the street and behind it a walled yard open to the sun: dye vats of the pink, and pink cloth hung high over the walls to dry in the wind between tall palm poles") { sign = "a pink cloth", word = "dye shop" },
            new KitType("glassblower", BuildingRole.Shop, true, 8f, 8f, SaltCityShops.Glassblower, "a small shop set back under a pink awning, its front a window of gypsum panes, shelves of glass inside, the lamp oven at the back under a tall round flue of salt clay") { sign = "a glass", word = "glass shop" },
            new KitType("date seller", BuildingRole.Shop, true, 8f, 8f, SaltCityShops.DateSeller, "a booth of low salt-block walls under a hipped roof of palm fronds on four palm posts, baskets of dates on mats") { sign = "a palm", word = "date shop" },
            new KitType("inn", BuildingRole.Shop, true, 12f, 12f, SaltCityShops.Inn, "a courtyard house turned out to the street: a gate in a blank front, rooms of string beds round the open court, a meal at low tables by the well, a stair to the upper rooms and the roof") { zone = CityZone.Waterfront, sign = "a tankard", word = "inn" },
            new KitType("salt barn", BuildingRole.Store, false, 10f, 16f, SaltCityBuildings.SaltBarn, "two floors of salt block buttressed with salt pillars, a cart door below and a loading door above it under a palm hoist beam, vents high up") { floors = 2 },
            new KitType("burial ground", BuildingRole.Sacred, false, 24f, 24f, SaltCityBuildings.BurialGround, "the dead laid in salt: a low white wall round straight rows of salt-crust cists each with its pillar, the washing platform with its brine trough in the middle, date palms for shade, the dike gatehouse its gate"),
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, SaltCityBuildings.FishLanding, "palm staging on posts from the beach into the shallows: a gutting board and a brine trough on its planks, mullet hung on a rack, a saltbush shade, mooring posts at the water end") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true },
            new KitType("dike gatehouse", BuildingRole.Street, false, 6f, 4f, SaltCityBuildings.Gatehouse, "a low arch over a great dike's crossing, a flat roof with a parapet"),
            new KitType("windcatcher", BuildingRole.Street, false, 3f, 3f, SaltCityBuildings.Windcatcher, "a tall square tower slatted at the top, catching the wind down into a cistern"),
            new KitType("cistern tower", BuildingRole.Works, false, 6f, 8f, SaltCityBuildings.CisternTower, "the quarter's own great windcatcher, a tower of salt block slatted at its head and banded in the brine's pink, taking the wind down to the cistern under it; the pan-workers draw their water at its foot") { floors = 4, laid = false },
            new KitType("workshop", BuildingRole.Works, false, 12f, 12f, SaltCityBuildings.Workshop, "a salt-block workshop open to the street under a flat roof of salt sand, a palm-wood bench along its front, saltbush stock racked inside and a pink salt crystal tub by the bench"),
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "salt bench", 1.6f, 0.9f, SaltCityPieces.Bench, "floor cushions: a saltbush mat with two pink cushions and a long bolster against the wall, sat on cross-legged in the shade; sit"),
            KitType.Piece(FurnitureKind.Bed, "string bed", 2f, 1f, SaltCityPieces.Bed, "a roof cot: a palm frame strung with palm rope on four legs, carried up to sleep in the night's cool; lie"),
            KitType.Piece(FurnitureKind.Table, "palm table", 1f, 1f, SaltCityPieces.Table, "a round palm-fibre tray on a low crossed stand, eaten from sitting on the floor"),
            KitType.Piece(FurnitureKind.Store, "salt crock", 0.6f, 0.6f, SaltCityPieces.Crock, "a lidded jar cut from a salt pillar, its food packed in salt: the store"),
            KitType.Piece(FurnitureKind.Store, "barrel", 0.7f, 0.7f, SaltCityPieces.Barrel, "a palm-staved barrel of salted fish"),
            KitType.Piece(FurnitureKind.Lamp, "gypsum lantern", 1f, 0.4f, SaltCityPieces.Lantern, "a lamp-window: a salt-block wall piece paned with gypsum, the lamp on a shelf behind it, the pane its shade"),
            KitType.Piece(FurnitureKind.Hearth, "salt oven", 1.2f, 1.2f, SaltCityPieces.Oven, "a tall tapering jar oven of salt clay on a salt-block step, its fire mouth at the foot: bread is slapped on its inside"),
            KitType.Piece(FurnitureKind.MarketStall, "pink stall", 2.2f, 1.4f, SaltCityPieces.Stall, "salt in white heaps on a saltbush mat on the ground, a pink shade cloth pitched from two palm poles up to the wall"),
            KitType.Piece(FurnitureKind.Water, "well sweep", 3f, 1.4f, SaltCityPieces.Sweep, "a salt-block well-head with a palm sweep and its bucket rope"),
            KitType.Piece("", "brine trough", 1.6f, 0.6f, SaltCityPieces.Trough, "a trough cut in salt where the pans' brine is drawn",
                "on the dikes between the pans and in the salting house", "dip a pail in with one hand and carry the brine to a pan or the brine clock"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.1f, 0.3f, SaltCityPieces.SignPiece, "a palm pole with a crossbar standing in the street, a salted fish hung from the bar, a pink-lettered board on the pole"),
            KitType.Piece("", "brine clock", 1.2f, 0.8f, SaltCityPieces.BrineClock, "three salt pans one above another on a palm stand, brine dripping from each to the next, a gypsum plate beside marked with the hours the crust has grown to",
                "in the market square and the salting house's court", "read the hour on the gypsum by the crust's line; at dawn lift the full lowest pan with both hands and pour it into the top one"),
            KitType.Piece("", "salt-cone rack", 1.8f, 0.6f, SaltCityPieces.ConeRack, "a palm lattice of three shelves of moulded salt cones drying in the wind",
                "on the salt store's terraces and along the dikes by the boiler", "take a cone in a hand to buy or carry; set a wet one on a shelf to dry"),
            KitType.Street("raker's hut", 3.14f, 2.92f, SaltPanThings.Hut, "three low walls of salt block under a sloped saltbush roof, open toward the pan, a bench and a water jar in it, the rakes against its side", "on a dike where nobody lives"),
            KitType.Street("windpump", 3.3f, 3f, SaltPanThings.Windpump, "a wheel of six cloth sails on a palm tower, lifting the tide into the first bed", "on a dike where nobody lives"),
            KitType.Street("sluice", 1.5f, 0.8f, SaltPanThings.Sluice, "a board between two blocks of salt, lifted by its handle to let brine from one pan to the next", "in the edge of a dike"),
            KitType.Street("rake rail", 2.2f, 0.7f, SaltPanThings.RakeRail, "long wooden rakes stood along a palm rail", "along the dikes"),
            KitType.Street("raked salt", 2.4f, 1.4f, SaltPanThings.Heap, "the day's salt in two heaps, the board that smooths them stuck beside", "along the dikes"),
        })
    {
        paving = new PavingSubstance(SubstanceKind.SaltCrust, PavingLaying.Flags),
        floors = KitFloors.FlaggedMain,
        earthwork = new("salt.saltblock", "salt.oldblock", CityLooks.CliffWorn, "salt.roseblock", "salt.oldblock", "salt.saltblock", CityLooks.CliffBare, "salt.oldblock", "salt.saltblock", CityLooks.CliffStreak, CityLooks.CliffBare, "salt.roseblock", "salt.saltsand") { face = CityLooks.SaltCourse },
        braced = true,
        dyes = new Color[] { new(0.66f, 0.43f, 0.43f), new(0.38f, 0.42f, 0.45f), new(0.63f, 0.54f, 0.39f) },
        dress = (r, street, house) => SevenCitiesDress.Salt.Of(r, street, house),
        streetWall = CityLooks.SaltCourse,
        underFloor = "salt.saltblock",
        brine = SaltParts.Pans,
        brineHeap = "salt.saltsand",
        waiting = new[] { "courtyard house", "pan-worker's row house", "salt store", "dike market", "salting house", "brine boiler", "glass kiln", "mending slip", "salter", "dyer", "glassblower", "date seller", "salt barn", "burial ground", "cistern tower" },
    });
}
