using UnityEngine;
using static ChalkCityParts;

// The chalk city on the downs (C31; the design's A.1): flint walls laced with chalk, oak and thatch, sarsens at the corners. This file is its catalog: every kind of building, piece of furniture and thing before a house, each with its size, what it is for and what it tells, and the method that makes it, which stands in the ChalkCity file named for it.
public static class ChalkKit
{
    public const string Id = "chalk";
    public const string FieldWallName = "field wall", YardWallName = "flint yard wall";
    public const float FieldStep = 2f, FieldWide = 0.6f, FieldHigh = 0.7f, FieldSunk = 0.45f;

    static readonly KitCloth[] Greys = { new(Wool), new(Wool, 0.7f), new(Wool, 0.45f) }, Undyed = { new(Wool, 1f, new Color(0.84f, 0.78f, 0.65f)), new(Wool) };
    static readonly KitCloth[] Dyed = { Undyed[0], Undyed[1], new(Wool, 1f, new Color(0.43f, 0.35f, 0.28f)), new(Wool, 1f, new Color(0.57f, 0.37f, 0.31f)), new(Wool, 1f, new Color(0.66f, 0.57f, 0.35f)), new(Wool, 1f, new Color(0.36f, 0.43f, 0.5f)) };

    static readonly SquareStuff BesideTheStreet = new() { city = Id, post = CityLooks.RoughOak, board = CityLooks.AgedOak, stone = Flint, rock = CityLooks.SarsenFoot, pale = Chalk, clay = CityLooks.ThrownClay, weave = CityLooks.HomeStraw, rim = CityLooks.OldThatch };

    public static readonly KitCity City = new KitCity(Id, "downs", "city", "the chalk city", "letters cut into a chalk block, the cuts filled with flint so they read black",
        new[]
        {
            new KitType("flint house", BuildingRole.House, false, 7f, 12f, ChalkCityHouses.FlintHouse, "two floors of flint on a sarsen plinth, chalk corners, steep straw thatch with its gable to the street") { floors = 2 },
            new KitType("lean-to cottage", BuildingRole.PoorHouse, false, 5f, 7f, ChalkCityHouses.LeanToCottage, "one low room of flint with its thatch's eaves to the street and no chimney, a hurdle lean-to at its back for the fuel and the pig"),
            new KitType("wool hall", BuildingRole.Great, true, 14f, 40f, ChalkCityHouses.WoolHall, "the great building: a long flint hall with chalk bands and a louvre on its thatch, the market's covered half"),
            new KitType("market house", BuildingRole.Market, true, 12f, 8f, ChalkCityHouses.MarketHouse, "an open oak frame on sarsen pads under a hipped thatch, stalls beneath"),
            new KitType("shipyard slip", BuildingRole.Shipyard, false, CityThemes.YardWide, CityThemes.YardDeep, ChalkCityWorks.ShipyardSlip, "the yard that holds the ship: a chalk slip with oak ground ways down to the water, keel blocks and bilge shores under her, an open oak frame thatched over her, oak baulks and plank stacked by the street, and ash sheer legs over the harbour, the tallest thing on the shore"),
            new KitType("tithe barn", BuildingRole.Works, false, 10f, 30f, ChalkCityWorks.TitheBarn, "oak aisles under a thatch that comes down nearly to the ground; the grain store") { trade = "grower" },
            new KitType("loom hall", BuildingRole.Works, true, 10f, 28f, ChalkCityWorks.LoomHall, "a long low flint hall roofed as a row of thatched cross gables, tall windows down its north side for the weavers' even light") { trade = "weaver" },
            new KitType("windmill", BuildingRole.Works, false, 12f, 12f, ChalkCityWorks.Windmill, "a post mill: an oak body on a trestle and sarsen piers, four cloth sails") { floors = 3, trade = "miller", noisy = true },
            new KitType("tannery", BuildingRole.Works, false, 10f, 14f, ChalkCityWorks.Tannery, "a yard in a low flint wall: chalk-lined tan pits either side of the path, and at its back an open thatched shed of oak posts where the hides and fleeces hang from ash rails to dry") { trade = "tanner", smoky = true },
            new KitType("tar shed", BuildingRole.Works, false, 8f, 12f, ChalkCityWorks.TarShed, "a round flint kiln capped in chalk in the yard where tar is run from oak billets, tarred barrels by the way in, and a flint shed open at the front, roofed in oak boards not thatch, its copper under a tall chalk stack") { trade = "shipwright", smoky = true, noisy = true },
            new KitType("bakery", BuildingRole.Shop, true, 8f, 12f, ChalkCityShops.Bakery, "a flint house of a floor and a half with its eaves to the street, a low flint bakehouse wing behind it ending in the domed chalk oven under its own stack, ash faggots stacked beside the wing") { floors = 2, sign = "a loaf", word = "bakery" },
            new KitType("chandlery", BuildingRole.Shop, true, 8f, 14f, ChalkCityShops.Chandlery, "a tall flint store of three floors behind a forecourt of rope coils, tarred barrels and oars, its loft doors stacked over the door and an oak hoist beam out of its gable") { floors = 2, sign = "a sail", word = "chandlery" },
            new KitType("smithy", BuildingRole.Shop, true, 9f, 12f, ChalkCityShops.Smithy, "open to the street on oak posts, its back half walled in flint, a chalk forge and hood under a tall stack, the anvil on an oak stump, low eaves of thatch") { sign = "a hammer", word = "smithy", trade = "smith", noisy = true },
            new KitType("fishmonger", BuildingRole.Shop, true, 7f, 10f, ChalkCityShops.Fishmonger, "one low flint room set back under a thatched pentice, its hatch's shutter let down onto brackets as the stall, a chalk slab inside to keep the fish cold") { sign = "a fish", word = "fish shop" },
            new KitType("inn", BuildingRole.Shop, true, 12f, 18f, ChalkCityHouses.Inn, "a two-floored flint range along the street with its eaves to it, a one-floored wing back along the yard with the beds, and the well in the yard") { floors = 2, zone = CityZone.Waterfront, sign = "a tankard", word = "inn" },
            new KitType("cider house", BuildingRole.Shop, true, 8f, 12f, ChalkCityWorks.CiderHouse, "a house with its whole front open as a shop: a press, cheese on shelves, a counter; behind it the casks of the year lying on oak racks in the yard") { sign = "an apple", word = "cider house" },
            new KitType("warehouse", BuildingRole.Store, false, 10f, 16f, ChalkCityWorks.Warehouse, "an oak-boarded store of two floors raised on sarsen staddle stones against the damp and the rats, sarsen steps up to its double door and a loft door over it, under a straw roof") { floors = 2 },
            new KitType("burial ground", BuildingRole.Sacred, false, 24f, 24f, ChalkCityWorks.BurialGround, "a square in a low flint wall entered under a lych-gate (the market house's frame, small), graves in rows either side of the path with chalk headstones, a sarsen-stepped chalk cross, and the old ones' barrow at the back"),
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, ChalkCityWorks.FishLanding, "an oak stage on posts from the street out over the beach to the water, steps up to it, the gutting table and straw baskets on it, a capstan and a net rack of ash poles on the shingle beside it") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true },
            new KitType("workshop", BuildingRole.Works, false, 7f, 12f, ChalkCityWorks.Workshop, "an open-fronted flint workshop under a deep straw awning on oak posts, an oak bench at the street edge, ash stock racked along its wall and a wool bale by the bench") { floors = 2 },
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "oak settle", 1.6f, 0.6f, ChalkCityPieces.Settle, "a high-backed oak seat for two by the hearth, its sides and back against the draught; sit"),
            KitType.Piece(FurnitureKind.Bed, "box bed", 2.1f, 1.3f, ChalkCityPieces.BoxBed, "a bed shut in an oak cupboard against the winter, straw under wool, its doors drawn to; lie"),
            KitType.Piece(FurnitureKind.Table, "trestle table", 2f, 0.8f, ChalkCityPieces.Table, "an oak board on two splayed ash trestles, taken down after the meal"),
            KitType.Piece(FurnitureKind.Store, "oak chest", 1f, 0.5f, ChalkCityPieces.Chest, "an oak hutch: a chest standing on four tall stiles at knee height, clear of the damp floor and the mice"),
            KitType.Piece(FurnitureKind.Lamp, "chalk cresset", 0.4f, 0.4f, ChalkCityPieces.Cresset, "a waist-high chalk pillar on a sarsen foot, four cups of tallow cut in its top"),
            KitType.Piece(FurnitureKind.Hearth, "flint hearth", 1.8f, 1f, ChalkCityPieces.Hearth, "a wide sarsen hearthstone, a flint fireback, an oak bressummer over it and an ash spit on sarsen firedogs"),
            KitType.Piece(FurnitureKind.MarketStall, "wool stall", 2.4f, 1.4f, ChalkCityPieces.Stall, "a trestle counter under a wool awning on ash poles: market day's stall"),
            KitType.Piece(FurnitureKind.Water, "well-head", 1.8f, 1.8f, ChalkCityPieces.WellHead, "a sarsen ring with an oak windlass and its rope"),
            KitType.Piece("", "mounting block", 1.4f, 0.6f, ChalkCityPieces.MountingBlock, "two sarsen steps by a door, a seat for the street; sit"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.4f, 0.5f, ChalkCityPieces.SignPiece, "a fleece hung from an oak bracket on the wall over a chalk name board"),
            KitType.Piece("", "oak loom", 1.8f, 1.6f, ChalkCityPieces.MakeLoom, "an upright oak loom on ash rails, its warp and its cloth, the weaver's bench before it; sit"),
            KitType.Piece("", "cider press", 1.4f, 1.2f, ChalkCityPieces.MakePress, "the cider screw: an oak frame, a great oak screw through its head turned by an ash bar, pressing a cheese of apples on a sarsen bed into a tub",
                "in the cider house and in the orchards' yards at the town's edge", "push the bar round with both hands to drive the screw down; the juice runs into the tub, a cup dipped in it with a hand"),
            KitType.Piece("", "cheese shelves", 1.6f, 0.5f, ChalkCityPieces.MakeShelves, "oak shelves of wheels between chalk-block ends"),
            KitType.Piece("", "wool press", 2.6f, 0.9f, ChalkCityPieces.WoolPress, "a slatted oak box a fleece is trodden into, pressed by a long oak lever on a post, weighted with a sarsen: the bale for the ships",
                "in the wool hall's back aisle, the tithe barn and the shipyard slip where bales are loaded", "drop a fleece in with both hands, then pull the lever down and hang on it; a pressed bale lifts out to be carried"),
            KitType.Piece("", "hurdle fold", 2.2f, 2.2f, ChalkCityPieces.HurdleFold, "a square fold of four woven ash hurdles, one left as the gate, where sheep wait to be sold or shorn",
                "in the market square on market days, by the wool hall's doors and on the downs' edge of the town", "lift the gate hurdle with both hands to let the sheep in or out, and stand it back"),
            KitType.Piece("", "water butt", 0.8f, 0.8f, ChalkCityPieces.WaterButt, "a tarred oak cask on end under the eaves, hooped in rope, catching the rain off the thatch"),
            KitType.Piece("", "washing line", 4f, 0.2f, ChalkCityPieces.WashingLine, "a rope between two ash props with wool and linen pegged out to dry"),
            KitType.Piece("", "works shed", 3f, 2.5f, ChalkCityPieces.WorksShed, "an oak-boarded shed open at the front under a straw thatch, where a works keeps its tools and stock"),
            KitType.Piece("", "woodpile", 2f, 0.8f, ChalkCityPieces.Woodpile, "ash billets stacked between oak stakes against a wall, the works' fuel"),
            KitType.Piece("", "handcart", 1.2f, 2.2f, ChalkCityPieces.Handcart, "an oak tray on two spoked wheels with ash shafts, left by a works' door"),
            KitType.Piece("", "fish rack", 3f, 1f, ChalkCityPieces.FishRack, "ash poles in a row with rails across, split fish hung on them to dry in the wind off the sea"),
            KitType.Piece("", "net poles", 2.5f, 0.5f, ChalkCityPieces.NetPoles, "two ash poles and a rail, a net hung over it to dry and be mended"),
            KitType.Piece("", "boat drawn up", 1.4f, 4.5f, ChalkCityPieces.BoatDrawnUp, "a tarred rowing boat drawn up on the shingle above the tide, its thwart and oars in her"),
            KitType.Piece("", "cresset post", 0.8f, 0.6f, ChalkCityPieces.CressetPost, "a chalk cresset on its sarsen foot under a little straw hood on two oak posts, along the major roads and by the inn"),
            KitType.Piece("", "sarsen bench", 1.6f, 0.45f, ChalkCityPieces.SarsenBench, "an oak board on two sarsen blocks by the street; sit"),
            KitType.Piece("", "oak form", 1.6f, 0.4f, ChalkCityPieces.OakForm, "a plain oak bench on splayed ash legs, set out by the inn's tables; sit"),
            KitType.Piece("", "fire ring", 1f, 1f, ChalkCityPieces.FireRing, "a ring of flint nodules round a sarsen hearthstone, ash logs laid crossed in it, by the inn's door"),
            KitType.Piece("", "sarsen trough", 1.6f, 0.6f, ChalkCityPieces.SarsenTrough, "a sarsen hollowed into a trough, the water dark in it"),
            KitType.Piece("", "oak bollard", 0.4f, 0.4f, ChalkCityPieces.OakBollard, "an oak post on the quay, its head tarred and a rope's turn worn into it, where a boat is tied"),
            KitType.Piece("", "standing sarsen", 1.4f, 0.9f, ChalkCityPieces.StandingSarsen, "a great grey sarsen stood on end in a square, packed at its foot with chalk"),
            Sized(KitType.Piece("", "flint yard wall", 2f, 0.5f, ChalkCityFronts.FlintYardWall, "a wall of knapped flint on a sarsen course with chalk piers and a chalk coping, head high, between yards")),
            KitType.Piece("", "quickset hedge", 2f, 0.9f, ChalkCityFronts.QuicksetHedge, "a hawthorn hedge laid on ash stakes, thick and shoulder high"),
            KitType.Piece("", "chalk step", 2f, 0.6f, ChalkCityFronts.ChalkStep, "a kerb of squared chalk blocks on a sarsen course with a flint edge, a step where the ground drops"),
            Sized(KitType.Piece("", "wheat tuft", 0.6f, 0.6f, ChalkCityFronts.WheatTuft, "a stand of wheat, knee to waist high")),
            Sized(KitType.Piece("", "cabbages", 0.9f, 0.9f, ChalkCityFronts.Cabbages, "a clump of cabbage leaves round a head, grown in rows in a garden")),
            Sized(KitType.Piece("", "hurdle fence", 4f, 0.4f, ChalkCityFronts.HurdleFence, "woven ash hurdles between oak stakes along a yard's edge")),
            KitType.Piece("", "dung heap", 2.6f, 1.8f, ChalkCityFronts.DungHeap, "a low heap of old straw and dung behind the houses, chalk lumps thrown on it"),
            KitType.Piece("", "oak seesaw", 3f, 0.6f, ChalkCityFronts.OakSeesaw, "an oak plank over a sarsen, a child at each end; sit"),
        })
    {
        paving = new PavingSubstance(SubstanceKind.Chalk, PavingLaying.Flags),
        floors = KitFloors.AllFlags,
        beside = (kind, seed) => StreetBeside.Make(BesideTheStreet, kind, seed),
        earthwork = new("chalk.chalk", CityLooks.OldChalk, CityLooks.GreyChalk, "chalk.flint", "chalk.sarsen", CityLooks.OldChalk, CityLooks.ChalkCut, "chalk.chalk", CityLooks.OldChalk, CityLooks.GreyChalk, CityLooks.ChalkCut, "chalk.flint", CityLooks.LipTurf) { face = CityLooks.ChalkCourse, step = CityLooks.ChalkStep },
        settlementPieces = new System.Collections.Generic.Dictionary<SettlementRole, string>
        {
            [SettlementRole.Landing] = "fish landing",
            [SettlementRole.YardWall] = "flint yard wall",
            [SettlementRole.Crop] = "wheat tuft",
            [SettlementRole.Greens] = "cabbages",
            [SettlementRole.Fence] = "hurdle fence",
            [SettlementRole.Midden] = "dung heap",
            [SettlementRole.Rack] = "fish rack",
            [SettlementRole.Line] = "washing line",
            [SettlementRole.Tools] = "net poles",
            [SettlementRole.Chest] = "oak chest",
            [SettlementRole.Boat] = "boat drawn up",
        },
        fieldWall = ChalkCityFronts.FieldWall,
        villagePlay = "oak seesaw",
        doorLamp = "chalk cresset",
        dress = ChalkCityDress.Of,
        leaded = true,
        streetWall = CityLooks.KnappedDark,
        bareGround = CityLooks.GreyChalk,
        sides = ChalkCitySides.Lay,
        following = new System.Collections.Generic.Dictionary<string, System.Func<float, float, int, KitRecipe>> { [YardWallName] = ChalkCityFronts.YardWallAlong },
        waiting = new[] { "flint house", "lean-to cottage", "shipyard slip", "tithe barn", "loom hall", "tannery", "tar shed", "bakery", "chandlery", "smithy", "cider house", "warehouse", "burial ground" },
        people = CommandLine.Has(KitBuildings.WaitingFlag) ? new KitPeople(Ash, Dyed, Flint, Chalk, 3) : new KitPeople(Ash, Greys, Flint, Chalk),
        streetPieces = new System.Collections.Generic.Dictionary<string, string>
        {
            ["well-head"] = "well-head",
            ["water butt"] = "water butt",
            ["washing line"] = "washing line",
            ["shed"] = "works shed",
            ["woodpile"] = "woodpile",
            ["handcart"] = "handcart",
            ["fish rack"] = "fish rack",
            ["net rack"] = "net poles",
            ["boat drawn up"] = "boat drawn up",
            ["stall"] = "wool stall",
            ["lamp post"] = "cresset post",
            ["inn lamp"] = "cresset post",
            ["bench"] = "sarsen bench",
            ["inn bench"] = "oak form",
            ["inn table"] = "trestle table",
            ["inn fire"] = "fire ring",
            ["trough"] = "sarsen trough",
            ["bollard"] = "oak bollard",
            [CitySquares.Stone] = "standing sarsen",
            ["flint yard wall"] = "flint yard wall",
            ["quickset hedge"] = "quickset hedge",
            ["chalk step"] = "chalk step",
        },
        stair = KitStair.Stone(Flint, Chalk, Chalk),
        squares = new SquareKit(ChalkSquares.Make) { dress = ChalkSquares.Dressed },
    };

    static KitType Sized(KitType t)
    {
        t.sized = true;
        return t;
    }
}
