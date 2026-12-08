using UnityEngine;

// The chalk city on the green downs (C31; the design's A.1): knapped flint walls with chalk-block corners on sarsen plinths, oak frames, ash poles, steep straw thatch with its gable to the street; every building type of its theme by its own name and shape (C36): the flint house on its plot and the lean-to cottage, the wool hall over the market, the market house, the shipyard slip that holds the ship under its thatched frame and sheer legs, the tithe barn, the loom hall under its row of cross gables, the post mill, the tannery's pit yard, the tar shed and its kiln, the bakery and its oven wing, the chandlery behind its forecourt, the open smithy, the fishmonger's stall under its pentice, the inn and its wing, the cider house and its casks, the warehouse on staddle stones, the burial ground behind its lych-gate and the fish landing's stage; and its furniture, oak settles, box beds stuffed with straw under wool, trestle tables, chests, chalk cresset lamps, flint hearths, wool-awned stalls, a sarsen well-head and mounting block, and its signs: a thing hung from an oak bracket over a board whose letters are cut into chalk and filled with flint. Its face so far (C113): its fish landing a country hamlet's landing; its sarsen well-head the street's and the market's wells (C117, its streetPieces); and, as every kit's but bone's (C116), no plain shapes; and since C139a a plain piece of its own for every part it never had, so nothing in Tonos is the missing look: its street's stalls (the wool stall), cresset posts, sarsen benches, oak bollards, standing sarsens, sarsen troughs and the inn's oak forms, trestle tables and fire ring; its quarters' edges (C126: the flint yard wall, the quickset hedge, the chalk step); its country settlements' pieces by role (the yard wall, wheat, cabbages, hurdle fence, dung heap and the rest) and the village green's oak seesaw; its field wall of flint with a chalk coping; its door lamp the chalk cresset; and its people in undyed and dark wool.
public static class ChalkKit
{
    const string Id = "chalk";
    const string Flint = "chalk.flint", Chalk = "chalk.chalk", Sarsen = "chalk.sarsen", Oak = "chalk.oak", Ash = "chalk.ash", Straw = "chalk.straw", Wool = "chalk.wool", Hedge = "chalk.hedge", Greens = "chalk.greens";
    public const string FieldWallName = "field wall";
    public const float FieldStep = 2f, FieldWide = 0.6f, FieldHigh = 0.7f, FieldSunk = 0.25f;
    const float Plinth = 0.5f, Thick = KitBuildings.WallThick, Inset = 0.3f;
    public const float WoolHallWalls = 6f, WoolHallBand = 1.6f, BandHigh = 0.3f, BandProud = 0.04f;

    public static readonly KitCity City = new KitCity(Id, "downs", "city", "the chalk city", "letters cut into a chalk block, the cuts filled with flint so they read black",
        new[]
        {
            new KitType("flint house", BuildingRole.House, false, 7f, 12f, FlintHouse, "two floors of flint on a sarsen plinth, chalk corners, steep straw thatch with its gable to the street") { floors = 2 },
            new KitType("lean-to cottage", BuildingRole.PoorHouse, false, 5f, 7f, LeanToCottage, "one low room of flint with its thatch's eaves to the street and no chimney, a hurdle lean-to at its back for the fuel and the pig"),
            new KitType("wool hall", BuildingRole.Great, true, 14f, 40f, WoolHall, "the great building: a long flint hall with chalk bands and a louvre on its thatch, the market's covered half"),
            new KitType("market house", BuildingRole.Market, true, 12f, 8f, MarketHouse, "an open oak frame on sarsen pads under a hipped thatch, stalls beneath"),
            new KitType("shipyard slip", BuildingRole.Shipyard, false, CityThemes.YardWide, CityThemes.YardDeep, ShipyardSlip, "the yard that holds the ship: a chalk slip with oak ground ways down to the water, keel blocks and bilge shores under her, an open oak frame thatched over her, oak baulks and plank stacked by the street, and ash sheer legs over the harbour, the tallest thing on the shore"),
            new KitType("tithe barn", BuildingRole.Works, false, 10f, 30f, TitheBarn, "oak aisles under a thatch that comes down nearly to the ground; the grain store") { trade = "grower" },
            new KitType("loom hall", BuildingRole.Works, true, 10f, 28f, LoomHall, "a long low flint hall roofed as a row of thatched cross gables, tall windows down its north side for the weavers' even light") { trade = "weaver" },
            new KitType("windmill", BuildingRole.Works, false, 12f, 12f, Windmill, "a post mill: an oak body on a trestle and sarsen piers, four cloth sails") { floors = 3, trade = "miller", noisy = true },
            new KitType("tannery", BuildingRole.Works, false, 10f, 14f, Tannery, "a yard in a low flint wall: chalk-lined tan pits either side of the path, and at its back an open thatched shed of oak posts where the hides and fleeces hang from ash rails to dry") { trade = "tanner", smoky = true },
            new KitType("tar shed", BuildingRole.Works, false, 8f, 12f, TarShed, "a round flint kiln capped in chalk in the yard where tar is run from oak billets, tarred barrels by the way in, and a flint shed open at the front, roofed in oak boards not thatch, its copper under a tall chalk stack") { trade = "shipwright", smoky = true, noisy = true },
            new KitType("bakery", BuildingRole.Shop, true, 8f, 12f, Bakery, "a flint house of a floor and a half with its eaves to the street, a low flint bakehouse wing behind it ending in the domed chalk oven under its own stack, ash faggots stacked beside the wing") { floors = 2, sign = "a loaf", word = "bakery" },
            new KitType("chandlery", BuildingRole.Shop, true, 8f, 14f, Chandlery, "a tall flint store of three floors behind a forecourt of rope coils, tarred barrels and oars, its loft doors stacked over the door and an oak hoist beam out of its gable") { floors = 2, sign = "a sail", word = "chandlery" },
            new KitType("smithy", BuildingRole.Shop, true, 9f, 12f, Smithy, "open to the street on oak posts, its back half walled in flint, a chalk forge and hood under a tall stack, the anvil on an oak stump, low eaves of thatch") { sign = "a hammer", word = "smithy", trade = "smith", noisy = true },
            new KitType("fishmonger", BuildingRole.Shop, true, 7f, 10f, Fishmonger, "one low flint room set back under a thatched pentice, its hatch's shutter let down onto brackets as the stall, a chalk slab inside to keep the fish cold") { sign = "a fish", word = "fish shop" },
            new KitType("inn", BuildingRole.Shop, true, 12f, 18f, Inn, "a two-floored flint range along the street with its eaves to it, a one-floored wing back along the yard with the beds, and the well in the yard") { floors = 2, zone = CityZone.Waterfront, sign = "a tankard", word = "inn" },
            new KitType("cider house", BuildingRole.Shop, true, 8f, 12f, CiderHouse, "a house with its whole front open as a shop: a press, cheese on shelves, a counter; behind it the casks of the year lying on oak racks in the yard") { sign = "an apple", word = "cider house" },
            new KitType("warehouse", BuildingRole.Store, false, 10f, 16f, Warehouse, "an oak-boarded store of two floors raised on sarsen staddle stones against the damp and the rats, sarsen steps up to its double door and a loft door over it, under a straw roof") { floors = 2 },
            new KitType("burial ground", BuildingRole.Sacred, false, 24f, 24f, BurialGround, "a square in a low flint wall entered under a lych-gate (the market house's frame, small), graves in rows either side of the path with chalk headstones, a sarsen-stepped chalk cross, and the old ones' barrow at the back"),
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, FishLanding, "an oak stage on posts from the street out over the beach to the water, steps up to it, the gutting table and straw baskets on it, a capstan and a net rack of ash poles on the shingle beside it") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true },
            new KitType("workshop", BuildingRole.Works, false, 7f, 12f, Workshop, "an open-fronted flint workshop under a deep straw awning on oak posts, an oak bench at the street edge, ash stock racked along its wall and a wool bale by the bench") { floors = 2 },
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Seat, "oak settle", 1.6f, 0.6f, Settle, "a high-backed oak seat for two by the hearth, its sides and back against the draught; sit"),
            KitType.Piece(FurnitureKind.Bed, "box bed", 2.1f, 1.3f, BoxBed, "a bed shut in an oak cupboard against the winter, straw under wool, its doors drawn to; lie"),
            KitType.Piece(FurnitureKind.Table, "trestle table", 2f, 0.8f, Table, "an oak board on two splayed ash trestles, taken down after the meal"),
            KitType.Piece(FurnitureKind.Store, "oak chest", 1f, 0.5f, Chest, "an oak hutch: a chest standing on four tall stiles at knee height, clear of the damp floor and the mice"),
            KitType.Piece(FurnitureKind.Lamp, "chalk cresset", 0.4f, 0.4f, Cresset, "a waist-high chalk pillar on a sarsen foot, four cups of tallow cut in its top"),
            KitType.Piece(FurnitureKind.Hearth, "flint hearth", 1.8f, 1f, Hearth, "a wide sarsen hearthstone, a flint fireback, an oak bressummer over it and an ash spit on sarsen firedogs"),
            KitType.Piece(FurnitureKind.MarketStall, "wool stall", 2.4f, 1.4f, Stall, "a trestle counter under a wool awning on ash poles: market day's stall"),
            KitType.Piece(FurnitureKind.Water, "well-head", 1.8f, 1.8f, WellHead, "a sarsen ring with an oak windlass and its rope"),
            KitType.Piece("", "mounting block", 1.4f, 0.6f, MountingBlock, "two sarsen steps by a door, a seat for the street; sit"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.4f, 0.5f, SignPiece, "a fleece hung from an oak bracket on the wall over a chalk name board"),
            KitType.Piece("", "oak loom", 1.8f, 1.6f, MakeLoom, "an upright oak loom on ash rails, its warp and its cloth, the weaver's bench before it; sit"),
            KitType.Piece("", "cider press", 1.4f, 1.2f, MakePress, "the cider screw: an oak frame, a great oak screw through its head turned by an ash bar, pressing a cheese of apples on a sarsen bed into a tub",
                "in the cider house and in the orchards' yards at the town's edge", "push the bar round with both hands to drive the screw down; the juice runs into the tub, a cup dipped in it with a hand"),
            KitType.Piece("", "cheese shelves", 1.6f, 0.5f, MakeShelves, "oak shelves of wheels between chalk-block ends"),
            KitType.Piece("", "wool press", 2.6f, 0.9f, WoolPress, "a slatted oak box a fleece is trodden into, pressed by a long oak lever on a post, weighted with a sarsen: the bale for the ships",
                "in the wool hall's back aisle, the tithe barn and the shipyard slip where bales are loaded", "drop a fleece in with both hands, then pull the lever down and hang on it; a pressed bale lifts out to be carried"),
            KitType.Piece("", "hurdle fold", 2.2f, 2.2f, HurdleFold, "a square fold of four woven ash hurdles, one left as the gate, where sheep wait to be sold or shorn",
                "in the market square on market days, by the wool hall's doors and on the downs' edge of the town", "lift the gate hurdle with both hands to let the sheep in or out, and stand it back"),
            KitType.Piece("", "water butt", 0.8f, 0.8f, WaterButt, "a tarred oak cask on end under the eaves, hooped in rope, catching the rain off the thatch"),
            KitType.Piece("", "washing line", 4f, 0.2f, WashingLine, "a rope between two ash props with wool and linen pegged out to dry"),
            KitType.Piece("", "works shed", 3f, 2.5f, WorksShed, "an oak-boarded shed open at the front under a straw thatch, where a works keeps its tools and stock"),
            KitType.Piece("", "woodpile", 2f, 0.8f, Woodpile, "ash billets stacked between oak stakes against a wall, the works' fuel"),
            KitType.Piece("", "handcart", 1.2f, 2.2f, Handcart, "an oak tray on two spoked wheels with ash shafts, left by a works' door"),
            KitType.Piece("", "fish rack", 3f, 1f, FishRack, "ash poles in a row with rails across, split fish hung on them to dry in the wind off the sea"),
            KitType.Piece("", "net poles", 2.5f, 0.5f, NetPoles, "two ash poles and a rail, a net hung over it to dry and be mended"),
            KitType.Piece("", "boat drawn up", 1.4f, 4.5f, BoatDrawnUp, "a tarred rowing boat drawn up on the shingle above the tide, its thwart and oars in her"),
            KitType.Piece("", "cresset post", 0.8f, 0.6f, CressetPost, "a chalk cresset on its sarsen foot under a little straw hood on two oak posts, along the major roads and by the inn"),
            KitType.Piece("", "sarsen bench", 1.6f, 0.45f, SarsenBench, "an oak board on two sarsen blocks by the street; sit"),
            KitType.Piece("", "oak form", 1.6f, 0.4f, OakForm, "a plain oak bench on splayed ash legs, set out by the inn's tables; sit"),
            KitType.Piece("", "fire ring", 1f, 1f, FireRing, "a ring of flint nodules round a sarsen hearthstone, ash logs laid crossed in it, by the inn's door"),
            KitType.Piece("", "sarsen trough", 1.6f, 0.6f, SarsenTrough, "a sarsen hollowed into a trough, the water dark in it"),
            KitType.Piece("", "oak bollard", 0.4f, 0.4f, OakBollard, "an oak post on the quay, its head tarred and a rope's turn worn into it, where a boat is tied"),
            KitType.Piece("", "standing sarsen", 1.4f, 0.9f, StandingSarsen, "a great grey sarsen stood on end in a square, packed at its foot with chalk"),
            Sized(KitType.Piece("", "flint yard wall", 2f, 0.5f, FlintYardWall, "a wall of knapped flint on a sarsen course with chalk piers and a chalk coping, head high, between yards")),
            KitType.Piece("", "quickset hedge", 2f, 0.9f, QuicksetHedge, "a hawthorn hedge laid on ash stakes, thick and shoulder high"),
            KitType.Piece("", "chalk step", 2f, 0.6f, ChalkStep, "a kerb of squared chalk blocks on a sarsen course with a flint edge, a step where the ground drops"),
            Sized(KitType.Piece("", "wheat tuft", 0.6f, 0.6f, WheatTuft, "a stand of wheat, knee to waist high")),
            Sized(KitType.Piece("", "cabbages", 0.9f, 0.9f, Cabbages, "a clump of cabbage leaves round a head, grown in rows in a garden")),
            Sized(KitType.Piece("", "hurdle fence", 4f, 0.4f, HurdleFence, "woven ash hurdles between oak stakes along a yard's edge")),
            KitType.Piece("", "dung heap", 2.6f, 1.8f, DungHeap, "a low heap of old straw and dung behind the houses, chalk lumps thrown on it"),
            KitType.Piece("", "oak seesaw", 3f, 0.6f, OakSeesaw, "an oak plank over a sarsen, a child at each end; sit"),
        })
    {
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
        fieldWall = FieldWall,
        villagePlay = "oak seesaw",
        doorLamp = "chalk cresset",
        people = new KitPeople(Ash, new[] { new KitCloth(Wool), new KitCloth(Wool, 0.7f), new KitCloth(Wool, 0.45f) }, Flint, Chalk),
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
    };

    static void FlintHouse(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, bd = Mathf.Min(r.depth - Inset * 2f, v.extra == 1 ? 9f : 10.5f);
        float high = v.tall == 1 ? KitBuildings.Storey * 2f : KitBuildings.Storey + 0.9f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        var front = KitBuildings.Front(r, w, door, 2, 0.9f, v.tall == 1 ? KitBuildings.Storey + 0.7f : -1f);
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, bd, high, Thick, Plinth, front);
        r.Door(Inset + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        if (v.tall == 1) KitParts.Beam(r, Oak, new Vector3(Inset + 0.1f, KitBuildings.Storey, Inset + 0.15f), new Vector3(Inset + w - 0.1f, KitBuildings.Storey, Inset + 0.15f), 0.25f, false);
        float rise = w * (0.75f + 0.08f * v.age);
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, bd + 0.4f, rise, true);
        float chimney = Inset + (v.door == 2 ? 0.6f : w - 0.6f);
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(chimney - 0.35f, 0f, Inset + bd * 0.5f - 0.45f), new Vector3(chimney + 0.35f, high + rise * 0.6f + 0.6f, Inset + bd * 0.5f + 0.45f));
        if (v.extra == 1)
        {
            float z0 = Inset + bd, ld = Mathf.Min(2.6f, r.depth - z0 - Inset);
            if (ld > 1.2f)
            {
                KitBuildings.Shell(r, Flint, null, Sarsen, Inset + 0.6f, z0, w - 1.2f, ld, 2.2f, 0.35f, 0.3f, null);
                KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset + 0.5f, 2.2f, z0), w - 1f, ld, 1.2f, false);
            }
        }
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + bd));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + bd + 0.2f));
    }

    static void WoolHall(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = WoolHallWalls;
        float door = w * 0.5f, doorWide = 3.2f;
        var front = new[] { new KitOpening(door - doorWide * 0.5f, doorWide, 4f), new KitOpening(1.2f, 1f, 1.6f, 4.4f), new KitOpening(w - 2.2f, 1f, 1.6f, 4.4f) };
        var sides = new System.Collections.Generic.List<KitOpening>();
        for (float z = 2f; z < d - 3f; z += 4f) sides.Add(new KitOpening(z, 1.1f, 3f, 1.9f));
        var side = sides.ToArray();
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, 0.6f, Plinth, front, null, side, side);
        ChalkBands(r, new Vector3(Inset, r.floor, Inset), true, w, high, front, -1f);
        ChalkBands(r, new Vector3(Inset, r.floor, Inset + d - 0.6f), true, w, high, new KitOpening[0], 1f);
        ChalkBands(r, new Vector3(Inset, r.floor, Inset + 0.6f), false, d - 1.2f, high, side, -1f);
        ChalkBands(r, new Vector3(Inset + w - 0.6f, r.floor, Inset + 0.6f), false, d - 1.2f, high, side, 1f);
        r.Door(Inset + door, doorWide, 4f, Inset);
        WhiteHorse(r, new Vector3(Inset + door, r.floor + 4.5f, Inset));
        float rise = w * (0.75f + 0.08f * v.age);
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, d + 0.4f, rise, true);
        KitParts.Tower(r, Oak, Oak, new Vector3(Inset + w * 0.5f, high + rise - 0.9f, Inset + d * 0.5f), 2.4f, 3.6f, 3f, TowerHead.Slats, 1.8f);
        KitBuildings.Inner(r, Chalk, Chalk, Inset, Inset, w, d, 0.6f, high);
        for (float z = 4f; z < d - 2f; z += 4f)
        {
            KitParts.Post(r, Oak, new Vector3(Inset + w * 0.3f, 0f, Inset + z), high, 0.35f);
            KitParts.Post(r, Oak, new Vector3(Inset + w * 0.7f, 0f, Inset + z), high, 0.35f);
        }
        var stall = KitBuildings.Furniture(Id, "wool stall");
        var chest = KitBuildings.Furniture(Id, "oak chest");
        for (float z = 5.5f; z < d - 4f; z += 4f)
        {
            r.Place(stall, Inset + 1.6f, Inset + z, 90f);
            r.Place(stall, Inset + w - 1.6f, Inset + z, 270f);
        }
        r.Place(chest, Inset + w * 0.5f, Inset + d - 1.2f, 180f);
        r.Place(KitBuildings.Furniture(Id, "oak settle"), Inset + w * 0.5f - 1.6f, Inset + d - 1.3f, 180f);
        r.Place(KitBuildings.Furniture(Id, "chalk cresset"), Inset + w * 0.5f + 1.4f, Inset + d - 1.2f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + d + 0.2f));
    }

    static void ChalkBands(KitRecipe r, Vector3 lo, bool alongX, float length, float high, KitOpening[] openings, float outward)
    {
        Vector3 a = alongX ? Vector3.right : Vector3.forward, n = alongX ? Vector3.forward : Vector3.right;
        var from = lo + n * (outward < 0f ? -BandProud : 0f);
        for (float y = WoolHallBand; y < high - 0.5f; y += WoolHallBand)
        {
            float x = 0f;
            var cuts = new System.Collections.Generic.List<KitOpening>();
            foreach (var o in openings)
            {
                float bottom = o.IsDoor ? 0f : o.sill;
                if (bottom < y + BandHigh && bottom + o.high > y) cuts.Add(o);
            }
            cuts.Sort((p, q) => p.at.CompareTo(q.at));
            foreach (var o in cuts)
            {
                if (o.at - x > 0.05f) KitParts.Wall(r, Chalk, null, null, from + a * x + Vector3.up * y, alongX, o.at - x, BandHigh, 0.6f + BandProud, 0f);
                x = Mathf.Max(x, o.at + o.wide);
            }
            if (length - x > 0.05f) KitParts.Wall(r, Chalk, null, null, from + a * x + Vector3.up * y, alongX, length - x, BandHigh, 0.6f + BandProud, 0f);
        }
    }

    static void WhiteHorse(KitRecipe r, Vector3 over)
    {
        r.Begin(KitPart.Panel, Oak);
        float z = over.z - 0.08f;
        r.Box(Oak, new Vector3(over.x - 1.3f, over.y, z), new Vector3(over.x + 1.3f, over.y + 1.3f, over.z));
        float f = z - 0.06f;
        void Piece(float x0, float y0, float x1, float y1) => r.Box(Chalk, new Vector3(over.x + x0, over.y + y0, f), new Vector3(over.x + x1, over.y + y1, z));
        Piece(-0.75f, 0.55f, 0.55f, 0.85f);
        Piece(0.45f, 0.75f, 0.65f, 1.05f);
        Piece(0.55f, 0.95f, 0.95f, 1.12f);
        Piece(-0.7f, 0.15f, -0.58f, 0.6f);
        Piece(-0.45f, 0.15f, -0.33f, 0.6f);
        Piece(0.2f, 0.15f, 0.32f, 0.6f);
        Piece(0.42f, 0.15f, 0.54f, 0.6f);
        Piece(-1.0f, 0.62f, -0.72f, 0.72f);
    }

    static void MarketHouse(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f, high = 3.2f;
        int cols = Mathf.Max(2, Mathf.RoundToInt(w / 3.5f)), rows = Mathf.Max(1, Mathf.RoundToInt(d / 3.5f));
        for (int i = 0; i <= cols; i++)
            for (int j = 0; j <= rows; j++)
            {
                var p = new Vector3(x0 + w * i / cols, 0f, z0 + d * j / rows);
                KitParts.Footing(r, Sarsen, p, 0.25f, 0.3f, i * 7 + j, 4);
                KitParts.Post(r, Oak, p + Vector3.up * 0.2f, high - 0.2f, 0.3f);
            }
        for (int j = 0; j <= rows; j++)
            KitParts.Beam(r, Oak, new Vector3(x0, high, z0 + d * j / rows), new Vector3(x0 + w, high, z0 + d * j / rows), 0.28f, false);
        KitParts.Pitch(r, Straw, new Vector3(x0 + w * 0.5f, high + 0.15f, z0 + d * 0.5f), w + 0.8f, d + 0.8f, w * 0.35f, false);
        r.Door(x0 + w * 0.5f, 2f, high, z0);
        KitBuildings.Inner(r, Chalk, null, x0 - 0.3f, z0 - 0.3f, w + 0.6f, d + 0.6f, 0.3f, 0f);
        var stall = KitBuildings.Furniture(Id, "wool stall");
        r.Place(stall, x0 + 1.6f, z0 + d * 0.5f, 90f);
        r.Place(stall, x0 + w - 1.6f, z0 + d * 0.5f, 270f);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), x0 + w * 0.5f, z0 + d - 0.8f, 180f);
        r.Inside = false;
        r.Block(SolidShape.Box, Oak, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Pyramid, Straw, new Vector3(x0 - 0.4f, high, z0 - 0.4f), new Vector3(x0 + w + 0.4f, high + w * 0.35f, z0 + d + 0.4f));
    }

    static void LoomHall(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 3.6f;
        var north = new System.Collections.Generic.List<KitOpening>();
        for (float z = 1f; z < d - 2f; z += 2.2f) north.Add(new KitOpening(z, 1f, 2.4f, 0.9f));
        var front = KitBuildings.Front(r, w, w * 0.5f, 2);
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, Thick, Plinth, front, null, north.ToArray());
        r.Door(Inset + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        int bays = Mathf.Max(3, Mathf.RoundToInt(d / 4f));
        float bay = (d + 0.4f) / bays, rise = bay * 0.6f;
        for (int i = 0; i < bays; i++)
            KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f + i * bay), w + 0.4f, bay, rise, false);
        KitBuildings.Sign(r, Oak, Chalk, CityLooks.Cloth, new Vector3(Inset + 0.3f, 2.9f, 0.2f), 1f, SolidShape.Box, new Vector3(0.45f, 0.6f, 0.04f));
        r.sign = "a length of woven cloth";
        KitBuildings.Inner(r, Chalk, Chalk, Inset, Inset, w, d, Thick, high);
        var loom = KitBuildings.Furniture(Id, "oak loom");
        for (float z = 3f; z < d - 2.5f; z += 3.2f) r.Place(loom, Inset + 1.6f, Inset + z, 90f);
        r.Place(KitBuildings.Furniture(Id, "oak chest"), Inset + w - 0.8f, Inset + d - 1f, 270f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Box, Straw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise * 0.5f, Inset + d + 0.2f));
    }

    static void CiderHouse(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = (r.depth - Inset * 2f) * 0.66f, high = KitBuildings.Storey + 0.9f;
        float shop = Mathf.Min(3.2f, w - 2f);
        var front = new[] { new KitOpening((w - shop) * 0.5f, shop, 2.4f) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, Thick, Plinth, front);
        r.Door(Inset + w * 0.5f, shop, 2.4f, Inset);
        float rise = w * 0.75f;
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, d + 0.4f, rise, true);
        KitBuildings.Sign(r, Oak, Chalk, Oak, new Vector3(Inset + 0.2f, 2.9f, 0.2f), 1f, SolidShape.Round, new Vector3(0.32f, 0.3f, 0.32f));
        r.sign = "an apple";
        KitBuildings.Inner(r, Chalk, Chalk, Inset, Inset, w, d, Thick, high);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), Inset + w * 0.5f, Inset + 2.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "cider press"), Inset + 1.4f, Inset + d - 1.4f, 90f);
        r.Place(KitBuildings.Furniture(Id, "cheese shelves"), Inset + w - 0.8f, Inset + d * 0.6f, 270f);
        r.Place(KitBuildings.Furniture(Id, "oak settle"), Inset + w * 0.5f + 0.4f, Inset + d - 0.8f, 180f);
        r.Inside = false;
        float yard = Inset + d + 0.7f;
        for (float z = yard; z + 0.45f < r.depth - 0.3f; z += 1.1f)
        {
            foreach (float rail in new[] { z - 0.3f, z + 0.3f })
                KitParts.Beam(r, Oak, new Vector3(Inset + 0.4f, 0.2f, rail), new Vector3(Inset + w - 0.4f, 0.2f, rail), 0.15f, false);
            for (float x = Inset + 0.5f; x + 0.9f < Inset + w - 0.4f; x += 1.05f)
                KitParts.Beam(r, Oak, new Vector3(x, 0.62f, z), new Vector3(x + 0.9f, 0.62f, z), 0.75f);
        }
        r.Block(SolidShape.Box, Oak, new Vector3(Inset, 0f, Inset + d), new Vector3(Inset + w, 1f, r.depth - Inset));
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + d + 0.2f));
    }

    static void TitheBarn(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 1.8f;
        var front = new[] { new KitOpening(w * 0.5f - 2f, 4f, high) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, 0.6f, Plinth, front);
        KitParts.Wall(r, Oak, null, null, new Vector3(Inset + w * 0.5f - 2f, high, Inset), true, 4f, 2.4f, 0.2f, 0f, new KitOpening(0.1f, 3.8f, 2.3f));
        r.Door(Inset + w * 0.5f, 4f, 4f, Inset);
        for (float z = 3f; z < d - 1f; z += 4f)
        {
            KitParts.Post(r, Oak, new Vector3(Inset + w * 0.25f, 0f, Inset + z), 5.2f, 0.4f);
            KitParts.Post(r, Oak, new Vector3(Inset + w * 0.75f, 0f, Inset + z), 5.2f, 0.4f);
        }
        float rise = w * 0.75f;
        KitParts.ShingleRoof(r, Straw, Oak, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, d + 0.4f, rise, true);
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + d + 0.2f));
    }

    static void Windmill(KitRecipe r)
    {
        float cx = r.frontage * 0.5f, cz = r.depth * 0.5f, lift = 0.8f * r.variant.tall;
        float post = 4.2f + lift, bw = 3.2f, bd = 4.6f, y0 = 5f + lift, bh = 4.8f, rise = 1.4f;
        for (int i = 0; i < 4; i++)
        {
            float a = Mathf.PI * 0.5f * i + Mathf.PI * 0.25f;
            var p = new Vector3(cx + Mathf.Cos(a) * 2.4f, 0f, cz + Mathf.Sin(a) * 2.4f);
            KitBuildings.Slab(r, KitPart.Footing, Sarsen, p - new Vector3(0.45f, 0f, 0.45f), p + new Vector3(0.45f, 1f, 0.45f));
            KitParts.Beam(r, Oak, p + Vector3.up * 1f, new Vector3(cx, post, cz), 0.3f, false);
        }
        KitParts.Beam(r, Oak, new Vector3(cx - 1.7f, 1.1f, cz - 1.7f), new Vector3(cx + 1.7f, 1.1f, cz + 1.7f), 0.35f, false);
        KitParts.Beam(r, Oak, new Vector3(cx - 1.7f, 1.1f, cz + 1.7f), new Vector3(cx + 1.7f, 1.1f, cz - 1.7f), 0.35f, false);
        KitParts.Post(r, Oak, new Vector3(cx, 1f, cz), y0 - 1f, 0.6f);
        float front = cz - bd * 0.5f, back = cz + bd * 0.5f;
        KitParts.Wall(r, Oak, null, null, new Vector3(cx - bw * 0.5f, y0, front), true, bw, bh, 0.15f, 0f, new KitOpening(bw * 0.5f - 0.4f, 0.8f, 1.8f));
        KitParts.Wall(r, Oak, null, null, new Vector3(cx - bw * 0.5f, y0, back - 0.15f), true, bw, bh, 0.15f, 0f);
        KitParts.Wall(r, Oak, null, null, new Vector3(cx - bw * 0.5f, y0, front + 0.15f), false, bd - 0.3f, bh, 0.15f, 0f);
        KitParts.Wall(r, Oak, null, null, new Vector3(cx + bw * 0.5f - 0.15f, y0, front + 0.15f), false, bd - 0.3f, bh, 0.15f, 0f);
        KitParts.ShingleRoof(r, Oak, Oak, new Vector3(cx - bw * 0.5f - 0.15f, y0 + bh, front - 0.15f), bw + 0.3f, bd + 0.3f, rise, true, 1f, 3);
        KitParts.Stair(r, Oak, null, new Vector3(cx - 0.45f, 0f, 0.1f), 0.9f, front - 0.1f, 0f, y0, true);
        r.Door(cx, 0.8f, 1.8f, front, y0);
        var hub = new Vector3(cx, y0 + bh * 0.72f, back + 0.5f);
        KitParts.Beam(r, Oak, new Vector3(cx, hub.y, back - 0.3f), hub + Vector3.forward * 0.2f, 0.4f);
        float reach = Mathf.Min(5.6f, Mathf.Min(cx, hub.y - 1.2f) - 0.3f), turn = 10f + 25f * r.variant.age;
        r.Begin(KitPart.Beam, CityLooks.SailLook);
        for (int i = 0; i < 4; i++)
        {
            float a = 90f * i + turn;
            var spin = Quaternion.Euler(0f, 0f, a);
            var dir = spin * Vector3.right;
            r.Add(SolidShape.Box, Ash, hub + dir * (reach * 0.5f), new Vector3(reach, 0.22f, 0.22f), spin);
            bool spread = r.variant.extra == 0 || i % 2 == 0;
            var cloth = spread ? CityLooks.SailLook : Ash;
            float wide = spread ? 1.6f : 0.5f;
            r.Add(SolidShape.Box, cloth, hub + dir * (reach * 0.6f) + Vector3.forward * 0.12f, new Vector3(reach * 0.75f, wide, spread ? 0.05f : 0.12f), spin);
            for (int k = 0; k < 3; k++)
                r.Add(SolidShape.Box, Ash, hub + dir * (reach * (0.3f + 0.3f * k)) + Vector3.forward * 0.16f, new Vector3(0.08f, 1.7f, 0.08f), spin);
        }
        r.Block(SolidShape.Box, Oak, new Vector3(cx - bw * 0.5f, y0, front), new Vector3(cx + bw * 0.5f, y0 + bh, back));
        r.Block(SolidShape.Prism, Oak, new Vector3(cx - bw * 0.5f, y0 + bh, front), new Vector3(cx + bw * 0.5f, y0 + bh + rise, back));
        r.Block(SolidShape.Box, CityLooks.SailLook, new Vector3(cx - reach, hub.y - reach, back + 0.3f), new Vector3(cx + reach, hub.y + reach, back + 0.9f));
    }

    static void ShipyardSlip(KitRecipe r)
    {
        var needs = KitRecipe.ShipNeeds;
        float cx = r.frontage * 0.5f, blocks = 0.9f, stern = r.depth - 2.2f, bow = stern - needs.z - 0.4f;
        var lo = new Vector3(cx - needs.x * 0.5f - 0.2f, blocks, bow);
        var hi = new Vector3(cx + needs.x * 0.5f + 0.2f, blocks + needs.y + 0.2f, stern);
        r.ShipOn(lo, hi);
        KitParts.Floor(r, Chalk, new Vector3(cx - 3f, 0f, 0.3f), new Vector3(cx + 3f, 0.05f, r.depth));
        foreach (float x in new[] { cx - 1.1f, cx + 1.1f })
            KitParts.Plank(r, Oak, new Vector3(x - 0.2f, 0.05f, 0.8f), new Vector3(x + 0.2f, 0.22f, r.depth - 0.05f));
        for (float z = bow + 0.8f; z < stern - 0.4f; z += 2.4f)
        {
            KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(cx - 1.4f, 0.22f, z - 0.25f), new Vector3(cx + 1.4f, 0.5f, z + 0.25f));
            KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(cx - 0.4f, 0.5f, z - 0.3f), new Vector3(cx + 0.4f, blocks, z + 0.3f));
        }
        for (float z = bow + 2f; z < stern - 1.5f; z += 4f)
            foreach (int side in new[] { -1, 1 })
            {
                float edge = side < 0 ? lo.x - 0.15f : hi.x + 0.15f;
                KitParts.Beam(r, Oak, new Vector3(edge + side * 1.5f, 0f, z), new Vector3(edge, 2.6f, z), 0.16f, false);
                KitParts.Beam(r, Oak, new Vector3(edge + side * 2.4f, 0f, z + 1f), new Vector3(edge, 4.6f, z + 1f), 0.16f, false);
            }
        float x0 = 0.6f, x1 = r.frontage - 0.6f, z0 = 0.6f, top = hi.y + 0.5f;
        int bays = Mathf.Max(4, Mathf.RoundToInt((stern - z0) / 4.5f));
        for (int i = 0; i <= bays; i++)
        {
            float z = z0 + (stern - z0) * i / bays;
            foreach (float x in new[] { x0, x1 })
            {
                KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(x - 0.3f, 0f, z - 0.3f), new Vector3(x + 0.3f, 0.3f, z + 0.3f));
                KitParts.Post(r, Oak, new Vector3(x, 0.3f, z), top - 0.3f, 0.35f);
            }
            KitParts.Beam(r, Oak, new Vector3(x0, top, z), new Vector3(x1, top, z), 0.3f, false);
        }
        foreach (float x in new[] { x0, x1 }) KitParts.Beam(r, Oak, new Vector3(x, top, z0), new Vector3(x, top, stern), 0.25f, false);
        float rise = (x1 - x0) * 0.42f;
        KitParts.ShingleRoof(r, Straw, null, new Vector3(x0 - 0.4f, top + 0.15f, z0 - 0.3f), x1 - x0 + 0.8f, stern - z0 + 0.6f, rise, true);
        float sz0 = 1.4f, sz1 = Mathf.Max(sz0 + 2f, bow - 0.8f);
        float a = x0 + 0.5f, b = lo.x - 0.5f;
        foreach (float z in new[] { sz0 + 0.3f, sz1 - 0.7f })
            KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(a, 0f, z), new Vector3(b, 0.1f, z + 0.4f));
        for (int k = 0; k < 3; k++)
            for (int n = 0; n < 3; n++)
            {
                float y = 0.1f + k * 0.45f;
                KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(a + n * (b - a) / 3f + 0.05f, y, sz0), new Vector3(a + (n + 1) * (b - a) / 3f - 0.05f, y + 0.4f, sz1));
            }
        a = hi.x + 0.5f;
        b = x1 - 0.5f;
        for (int k = 0; k < 6; k++)
        {
            float y = k * 0.18f;
            foreach (float z in new[] { sz0 + 0.3f, sz1 - 0.4f })
                KitBuildings.Slab(r, KitPart.Plank, Ash, new Vector3(a, y, z), new Vector3(b, y + 0.06f, z + 0.1f));
            KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(a, y + 0.06f, sz0), new Vector3(b, y + 0.16f, sz1));
        }
        r.Door(cx, 3f, 4f, 0.3f);
        float zl = r.depth - 1.1f, legs = Mathf.Min(5.5f, cx - 0.8f), peak = 15f;
        foreach (int side in new[] { -1, 1 })
        {
            var foot = new Vector3(cx + side * legs, 0f, zl);
            KitBuildings.Slab(r, KitPart.Footing, Sarsen, foot - new Vector3(0.45f, 0f, 0.45f), foot + new Vector3(0.45f, 0.35f, 0.45f));
            KitParts.Beam(r, Ash, foot + Vector3.up * 0.35f, new Vector3(cx, peak, zl), 0.35f);
        }
        KitParts.Lashing(r, new Vector3(cx, peak - 0.4f, zl), 0.4f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, peak - 0.5f, zl + 0.1f), new Vector3(cx, 0.4f, r.depth - 0.1f), 0.05f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, peak - 0.6f, zl), new Vector3(cx, top + 1f, zl), 0.05f);
        r.Block(SolidShape.Box, Oak, new Vector3(x0, 0f, z0), new Vector3(x1, top, stern));
        r.Block(SolidShape.Prism, Straw, new Vector3(x0 - 0.4f, top, z0 - 0.3f), new Vector3(x1 + 0.4f, top + rise, stern + 0.3f));
        r.Block(SolidShape.Prism, Ash, new Vector3(cx - legs, 0f, zl - 0.2f), new Vector3(cx + legs, peak, zl + 0.2f));
    }

    static void LeanToCottage(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, d = (r.depth - Inset * 2f) * 0.72f, high = 2.3f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        var front = KitBuildings.Front(r, w, door, 1, 0.8f);
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, 0.4f, 0.3f, front);
        r.Door(Inset + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        float rise = d * 0.5f;
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.3f, high, Inset - 0.25f), w + 0.6f, d + 0.5f, rise, false);
        float z0 = Inset + d, z1 = r.depth - 0.15f;
        float lx0 = Inset + 0.2f + (v.extra == 1 ? w * 0.35f : 0f), lx1 = lx0 + w * 0.65f - 0.2f;
        foreach (float x in new[] { lx0, lx1 }) KitParts.Post(r, Ash, new Vector3(x, 0f, z1 - 0.12f), 1.3f, 0.12f);
        Slope(r, Straw, lx0 - 0.1f, lx1 + 0.1f, high - 0.3f, z0, 1.3f, z1 - 0.05f);
        KitParts.Screen(r, Ash, Ash, new Vector3(lx0, 0f, z1 - 0.2f), true, lx1 - lx0, 1.1f, 4, 1, 0.06f);
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.3f, high, Inset - 0.25f), new Vector3(Inset + w + 0.3f, high + rise, Inset + d + 0.25f), 90f);
    }

    static void Slope(KitRecipe r, string look, float x0, float x1, float y0, float z0, float y1, float z1)
    {
        r.Begin(KitPart.Panel, look);
        var d = new Vector3(0f, y1 - y0, z1 - z0);
        r.Add(SolidShape.Box, look, new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, 0.1f, d.magnitude), Quaternion.FromToRotation(Vector3.forward, d.normalized));
    }

    static void Tannery(KitRecipe r)
    {
        float w = r.frontage - 0.4f, d = r.depth - 0.4f, wall = 1.4f, cx = r.frontage * 0.5f;
        KitBuildings.Shell(r, Flint, Chalk, null, 0.2f, 0.2f, w, d, wall, 0.4f, 0f, new[] { new KitOpening(w * 0.5f - 1.1f, 2.2f, wall) });
        r.Door(cx, 2.2f, 2.2f, 0.2f);
        float sd = Mathf.Min(5f, d * 0.36f), zs = r.depth - 0.2f - sd, eave = 2.6f, back = r.depth - 0.75f;
        int posts = Mathf.Max(3, Mathf.RoundToInt(w / 3f));
        for (int i = 0; i <= posts; i++)
        {
            float x = 0.65f + (r.frontage - 1.3f) * i / posts;
            KitParts.Post(r, Oak, new Vector3(x, 0f, zs), eave, 0.25f);
            KitParts.Post(r, Oak, new Vector3(x, 0f, back), eave, 0.25f);
        }
        foreach (float z in new[] { zs, back }) KitParts.Beam(r, Oak, new Vector3(0.6f, eave, z), new Vector3(r.frontage - 0.6f, eave, z), 0.22f, false);
        float rise = sd * 0.42f;
        KitParts.ShingleRoof(r, Straw, null, new Vector3(0.3f, eave + 0.1f, zs - 0.4f), r.frontage - 0.6f, r.depth - 0.25f - (zs - 0.4f), rise, false);
        foreach (float z in new[] { zs + sd * 0.35f, zs + sd * 0.7f })
        {
            KitParts.Beam(r, Ash, new Vector3(0.7f, 2.3f, z), new Vector3(r.frontage - 0.7f, 2.3f, z), 0.08f);
            for (float x = 1f; x < r.frontage - 1.9f; x += 1.5f)
                KitBuildings.Slab(r, KitPart.Panel, Wool, new Vector3(x, 1f, z - 0.03f), new Vector3(x + 1f, 2.25f, z + 0.03f));
        }
        float pz1 = zs - 0.6f, pw = (cx - 2.2f) * 0.5f, pd = 1.3f;
        for (float z = 1.4f; z + pd <= pz1; z += pd + 0.3f)
            foreach (float bank in new[] { 0.8f, cx + 1.2f })
                for (int n = 0; n < 2; n++)
                    Pit(r, bank + n * (pw + 0.2f), z, pw, pd);
        r.Block(SolidShape.Box, Flint, new Vector3(0.2f, 0f, 0.2f), new Vector3(r.frontage - 0.2f, wall, r.depth - 0.2f));
        r.Block(SolidShape.Prism, Straw, new Vector3(0.3f, eave, zs - 0.4f), new Vector3(r.frontage - 0.3f, eave + rise, r.depth - 0.25f), 90f);
    }

    static void Pit(KitRecipe r, float x, float z, float w, float d)
    {
        const float rim = 0.15f, high = 0.35f;
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(x, 0f, z), new Vector3(x + w, high, z + rim));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(x, 0f, z + d - rim), new Vector3(x + w, high, z + d));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(x, 0f, z + rim), new Vector3(x + rim, high, z + d - rim));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(x + w - rim, 0f, z + rim), new Vector3(x + w, high, z + d - rim));
        KitParts.Floor(r, Oak, new Vector3(x + rim, 0f, z + rim), new Vector3(x + w - rim, 0.25f, z + d - rim));
    }

    static void TarShed(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, zs = r.depth * 0.45f, sd = r.depth - Inset - zs, high = 2.6f, cx = r.frontage * 0.5f;
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, zs, w, sd, high, 0.5f, 0.4f, new[] { new KitOpening(0.7f, w - 1.4f, 2.3f) });
        float rise = sd * 0.4f;
        KitParts.ShingleRoof(r, Oak, Oak, new Vector3(Inset - 0.15f, high, zs - 0.15f), w + 0.3f, sd + 0.3f, rise, false);
        float back = zs + sd - 0.5f;
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(Inset + 0.5f, 0f, back - 0.6f), new Vector3(Inset + 1.7f, high + rise + 1.6f, back));
        KitParts.Post(r, Sarsen, new Vector3(Inset + 1.1f, 0f, back - 1.3f), 0.6f, 1.2f);
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(Inset + 1.1f, 0.6f, back - 1.3f), 0.9f, 0.6f);
        float kr = Mathf.Min(1.4f, zs * 0.3f), kx = Inset + 0.3f + kr, kz = zs * 0.5f;
        KitParts.Post(r, Flint, new Vector3(kx, 0f, kz), 1.4f, kr * 2f);
        r.Begin(KitPart.Wall, Chalk);
        r.Add(SolidShape.Dome, Chalk, new Vector3(kx, 1.9f, kz), new Vector3(kr * 2f, 1f, kr * 2f), Quaternion.identity);
        KitParts.Plank(r, Oak, new Vector3(kx + kr - 0.1f, 0f, kz - 0.15f), new Vector3(kx + kr + 0.8f, 0.25f, kz + 0.15f));
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(kx + kr + 1.05f, 0f, kz), 0.5f, 0.5f);
        float bx = Inset + w - 0.6f;
        for (int i = 0; i < 3; i++) KitParts.Tub(r, CityLooks.Tarred, new Vector3(bx, 0f, 1f + i * 0.9f), 0.8f, 0.9f);
        for (int i = 0; i < 2; i++) KitParts.Tub(r, CityLooks.Tarred, new Vector3(bx, 0.9f, 1.45f + i * 0.9f), 0.8f, 0.9f);
        for (int k = 0; k < 2; k++)
            for (int n = 0; n < 3 - k; n++)
            {
                float z = zs - 0.95f + n * 0.32f + k * 0.16f, y = 0.16f + k * 0.28f;
                KitParts.Beam(r, Oak, new Vector3(Inset + 0.3f, y, z), new Vector3(Inset + 3f, y, z), 0.3f);
            }
        r.Door(cx, 1.2f, 2.2f, 0.3f);
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, zs), new Vector3(Inset + w, high, zs + sd));
        r.Block(SolidShape.Prism, Oak, new Vector3(Inset - 0.15f, high, zs - 0.15f), new Vector3(Inset + w + 0.15f, high + rise, zs + sd + 0.15f), 90f);
        r.Block(SolidShape.Round, Flint, new Vector3(kx - kr, 0f, kz - kr), new Vector3(kx + kr, 2.4f, kz + kr));
    }

    static void Bakery(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = (r.depth - Inset * 2f) * 0.5f, high = 3.8f, low = 2.4f;
        float wx = Inset + w * 0.35f, ww = Inset + w - wx, wz = Inset + d, wd = (r.depth - Inset - wz) * 0.52f, ox = wx + ww * 0.5f;
        var front = KitBuildings.Front(r, w, w * 0.4f, 2, 0.9f);
        var back = new[] { new KitOpening(wx - Inset + ww * 0.5f - 0.6f, 1.2f, KitBuildings.DoorHigh) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, Thick, Plinth, front, back);
        r.Door(Inset + w * 0.4f, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        KitParts.Wall(r, Flint, null, Sarsen, new Vector3(wx, 0f, wz), false, wd - Thick, low, Thick, Plinth);
        KitParts.Wall(r, Flint, null, Sarsen, new Vector3(wx + ww - Thick, 0f, wz), false, wd - Thick, low, Thick, Plinth);
        KitParts.Wall(r, Flint, Chalk, Sarsen, new Vector3(wx, 0f, wz + wd - Thick), true, ww, low, Thick, Plinth, new KitOpening(ww * 0.5f - 0.45f, 0.9f, 0.8f, 0.9f));
        float rise = d * 0.6f, wrise = ww * 0.5f;
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, d + 0.4f, rise, false);
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(wx - 0.2f, low, wz), ww + 0.4f, wd + 0.2f, wrise, true);
        float zb = wz + wd, ob = Mathf.Min(2.8f, r.depth - zb - 0.3f);
        KitBuildings.Slab(r, KitPart.Footing, Flint, new Vector3(ox - 1.4f, 0f, zb), new Vector3(ox + 1.4f, 0.8f, zb + ob));
        r.Begin(KitPart.Wall, Chalk);
        r.Add(SolidShape.Dome, Chalk, new Vector3(ox, 1.45f, zb + ob * 0.5f), new Vector3(2.6f, 1.3f, ob - 0.2f), Quaternion.identity);
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(ox - 0.35f, 0.8f, zb), new Vector3(ox + 0.35f, high + rise + 1.2f, zb + 0.6f));
        for (int k = 0; k < 2; k++)
            for (int n = 0; n < 3 - k; n++)
            {
                float x = Inset + 0.35f + n * 0.45f + k * 0.22f, y = 0.22f + k * 0.4f;
                KitParts.Beam(r, Ash, new Vector3(x, y, wz + 0.3f), new Vector3(x, y, zb + ob - 0.2f), 0.42f);
            }
        KitBuildings.Sign(r, Oak, Chalk, Straw, new Vector3(Inset + 0.3f, 3.2f, 0.2f), 1f, SolidShape.Round, new Vector3(0.5f, 0.25f, 0.3f));
        r.sign = "a loaf";
        KitBuildings.Inner(r, Chalk, null, Inset, Inset, w, d, Thick, high);
        KitBuildings.Inner(r, Chalk, null, wx, wz - Thick, ww, wd + Thick, Thick, low);
        var chest = KitBuildings.Furniture(Id, "oak chest");
        r.Place(KitBuildings.Furniture(Id, "trestle table"), Inset + w - 1.6f, Inset + 1.8f, 0f);
        r.Place(chest, Inset + Thick + 0.7f, wz - Thick - 0.35f, 180f);
        r.Place(chest, ox - 1.2f, zb - Thick - 0.35f, 180f);
        r.Place(KitBuildings.Furniture(Id, "chalk cresset"), Inset + Thick + 0.4f, Inset + Thick + 0.4f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, wz));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, wz + 0.2f), 90f);
        r.Block(SolidShape.Dome, Chalk, new Vector3(ox - 1.4f, 0f, zb), new Vector3(ox + 1.4f, 2.1f, zb + ob));
    }

    static void Chandlery(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, fz = 1.4f, d = r.depth - Inset - fz, high = 6.2f, cx = Inset + w * 0.5f;
        float ww = KitBuildings.WindowWide, right = w - 0.9f - ww;
        var front = new[]
        {
            new KitOpening(w * 0.5f - 0.8f, 1.6f, 2.4f), new KitOpening(w * 0.5f - 0.6f, 1.2f, 1.5f, 3.4f),
            new KitOpening(0.9f, ww, KitBuildings.WindowHigh, 0.9f), new KitOpening(right, ww, KitBuildings.WindowHigh, 0.9f),
            new KitOpening(0.9f, ww, 1f, 3.6f), new KitOpening(right, ww, 1f, 3.6f),
        };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, fz, w, d, high, Thick, Plinth, front);
        r.Door(cx, 1.6f, 2.4f, fz);
        float rise = w * 0.62f, hy = high + 1.1f;
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, high, fz - 0.2f), w + 0.4f, d + 0.4f, rise, true);
        KitParts.Beam(r, Oak, new Vector3(cx, hy, fz + 0.8f), new Vector3(cx, hy, 0.15f), 0.25f, false);
        KitParts.Lashing(r, new Vector3(cx, hy - 0.15f, 0.35f), 0.08f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, hy - 0.2f, 0.35f), new Vector3(cx, 2.6f, 0.35f), 0.04f);
        KitParts.Tub(r, CityLooks.Rope, new Vector3(Inset + 0.6f, 0f, 0.7f), 0.9f, 0.35f);
        KitParts.Tub(r, CityLooks.Rope, new Vector3(Inset + 0.6f, 0.35f, 0.7f), 0.75f, 0.35f);
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(Inset + w - 0.6f, 0f, 0.7f), 0.75f, 0.9f);
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(Inset + w - 1.45f, 0f, 0.7f), 0.75f, 0.9f);
        foreach (float x in new[] { Inset + w - 2.4f, Inset + w - 2.05f })
            KitParts.Beam(r, Ash, new Vector3(x, 0f, fz - 0.6f), new Vector3(x + 0.1f, 3f, fz - 0.08f), 0.09f);
        KitBuildings.Sign(r, Oak, Chalk, CityLooks.SailLook, new Vector3(Inset + 0.3f, 3f, fz - 0.1f), 1f, SolidShape.Box, new Vector3(0.45f, 0.6f, 0.04f));
        r.sign = "a sail";
        KitBuildings.Inner(r, Chalk, Chalk, Inset, fz, w, d, Thick, KitBuildings.Storey);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), cx, fz + 2.4f, 0f);
        var chest = KitBuildings.Furniture(Id, "oak chest");
        for (float z = fz + 4f; z < fz + d - 1.5f; z += 2.2f) r.Place(chest, Inset + Thick + 0.35f, z, 90f);
        KitParts.Tub(r, CityLooks.Rope, new Vector3(Inset + w - Thick - 0.6f, 0f, fz + d - Thick - 0.6f), 0.9f, 0.4f);
        KitParts.Tub(r, CityLooks.Rope, new Vector3(Inset + w - Thick - 0.6f, 0f, fz + d - Thick - 1.6f), 0.9f, 0.4f);
        r.Place(KitBuildings.Furniture(Id, "chalk cresset"), Inset + w - Thick - 0.4f, fz + 3f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, fz), new Vector3(Inset + w, high, fz + d));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, fz - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, fz + d + 0.2f));
    }

    static void Smithy(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 2.6f, cx = Inset + w * 0.5f, half = d * 0.5f, back = Inset + d - Thick;
        KitParts.Wall(r, Flint, Chalk, Sarsen, new Vector3(Inset, 0f, back), true, w, high, Thick, Plinth);
        KitParts.Wall(r, Flint, null, Sarsen, new Vector3(Inset, 0f, Inset + half), false, half - Thick, high, Thick, Plinth);
        KitParts.Wall(r, Flint, null, Sarsen, new Vector3(Inset + w - Thick, 0f, Inset + half), false, half - Thick, high, Thick, Plinth);
        foreach (float x in new[] { Inset + 0.2f, Inset + w - 0.2f })
        {
            foreach (float z in new[] { Inset + 0.2f, Inset + half * 0.55f })
            {
                KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(x - 0.2f, 0f, z - 0.2f), new Vector3(x + 0.2f, 0.25f, z + 0.2f));
                KitParts.Post(r, Oak, new Vector3(x, 0.25f, z), high - 0.25f, 0.28f);
            }
            KitParts.Beam(r, Oak, new Vector3(x, high, Inset + 0.2f), new Vector3(x, high, Inset + half), 0.25f, false);
        }
        KitParts.Beam(r, Oak, new Vector3(Inset, high, Inset + 0.2f), new Vector3(Inset + w, high, Inset + 0.2f), 0.25f, false);
        float rise = w * 0.5f;
        KitParts.ShingleRoof(r, Straw, Oak, new Vector3(Inset - 0.25f, high, Inset - 0.3f), w + 0.5f, d + 0.6f, rise, true);
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(cx - 1f, 0f, back - 1.2f), new Vector3(cx + 1f, 0.8f, back));
        r.Begin(KitPart.Wall, Chalk);
        r.Add(SolidShape.Pyramid, Chalk, new Vector3(cx, 2.55f, back - 0.6f), new Vector3(2f, 1.1f, 1.2f), Quaternion.identity);
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(cx - 0.4f, 3.1f, back - 0.8f), new Vector3(cx + 0.4f, high + rise + 1.2f, back - 0.1f));
        KitBuildings.Slab(r, KitPart.Panel, Wool, new Vector3(cx + 1.05f, 0.45f, back - 1f), new Vector3(cx + 1.85f, 0.8f, back - 0.35f));
        KitParts.Post(r, Oak, new Vector3(cx, 0f, back - 2.6f), 0.55f, 0.6f);
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(cx - 0.35f, 0.55f, back - 2.75f), new Vector3(cx + 0.35f, 0.85f, back - 2.45f));
        KitParts.Tub(r, Oak, new Vector3(cx - 1.8f, 0f, back - 1.2f), 0.8f, 0.6f);
        KitParts.RoundFloor(r, Sarsen, new Vector3(Inset + w - 1.4f, 0f, Inset + half * 0.5f), 0.8f, 0.12f);
        r.Door(cx, 2.4f, 2.4f, Inset);
        KitBuildings.Sign(r, Oak, Chalk, Oak, new Vector3(Inset + 0.5f, 2.4f, 0.2f), 1f, SolidShape.Box, new Vector3(0.14f, 0.45f, 0.08f));
        r.sign = "a hammer";
        KitBuildings.Inner(r, Chalk, null, Inset, Inset, w, d, Thick, high);
        r.Place(KitBuildings.Furniture(Id, "oak chest"), Inset + Thick + 0.35f, back - 1.2f, 90f);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), Inset + w - Thick - 0.5f, Inset + half + 1.2f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset + half), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.25f, high, Inset - 0.3f), new Vector3(Inset + w + 0.25f, high + rise, Inset + d + 0.3f));
        r.Block(SolidShape.Box, Chalk, new Vector3(cx - 0.4f, 0f, back - 0.8f), new Vector3(cx + 0.4f, high + rise + 1.2f, back - 0.1f));
    }

    static void Fishmonger(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, z0 = r.depth * 0.36f, d = r.depth - Inset - z0, high = 2.5f;
        float hatch = Mathf.Min(2.4f, w - 2.8f), door = w - 1.8f;
        var front = new[] { new KitOpening(0.8f, hatch, 1.1f, 0.9f), new KitOpening(door, KitBuildings.DoorWide, KitBuildings.DoorHigh) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, z0, w, d, high, Thick, 0.4f, front);
        r.Door(Inset + door + KitBuildings.DoorWide * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        float rise = d * 0.45f;
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, high, z0 - 0.2f), w + 0.4f, d + 0.4f, rise, false);
        float sx0 = Inset + 0.3f, sx1 = Inset + door - 0.3f;
        foreach (float x in new[] { sx0, sx1 }) KitParts.Post(r, Ash, new Vector3(x, 0f, 0.35f), 2f, 0.12f);
        Slope(r, Straw, sx0 - 0.2f, sx1 + 0.2f, 2.45f, z0, 2f, 0.2f);
        foreach (float x in new[] { sx0 + 0.4f, sx1 - 0.7f }) KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(x, 0f, 0.9f), new Vector3(x + 0.3f, 0.8f, 1.5f));
        KitBuildings.Slab(r, KitPart.Plank, Chalk, new Vector3(sx0 + 0.2f, 0.8f, 0.8f), new Vector3(sx1 - 0.2f, 0.92f, 1.6f));
        r.Begin(KitPart.Panel, Flint);
        for (float x = sx0 + 0.6f; x < sx1 - 0.6f; x += 0.6f) r.Add(SolidShape.Round, Flint, new Vector3(x, 0.96f, 1.2f), new Vector3(0.16f, 0.08f, 0.5f), Quaternion.identity);
        KitParts.Tub(r, Oak, new Vector3(sx1 - 0.2f, 0f, z0 - 0.7f), 0.6f, 0.6f);
        KitBuildings.Sign(r, Oak, Chalk, Flint, new Vector3(Inset + w - 0.2f, 2.4f, z0 - 0.1f), -1f, SolidShape.Round, new Vector3(0.6f, 0.2f, 0.08f));
        r.sign = "a fish";
        KitBuildings.Inner(r, Chalk, Chalk, Inset, z0, w, d, Thick, high);
        KitParts.Tub(r, Oak, new Vector3(Inset + Thick + 0.5f, 0f, z0 + d - Thick - 0.6f), 0.7f, 0.7f);
        r.Place(KitBuildings.Furniture(Id, "oak chest"), Inset + w * 0.5f, z0 + d - Thick - 0.35f, 180f);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), Inset + 1.8f, z0 + Thick + 1.2f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, z0), new Vector3(Inset + w, high, z0 + d));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, z0 - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, z0 + d + 0.2f), 90f);
        r.Block(SolidShape.Box, Straw, new Vector3(sx0 - 0.2f, 0f, 0.2f), new Vector3(sx1 + 0.2f, 2.45f, z0));
    }

    static void Inn(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, rd = (r.depth - Inset * 2f) * 0.4f, high = 5.4f, low = 2.8f;
        float ww = w * 0.48f, wz = Inset + rd, wd = r.depth - Inset - wz;
        var front = KitBuildings.Front(r, w, w * 0.5f, 4, 0.9f, KitBuildings.Storey + 0.7f);
        var back = new[] { new KitOpening(ww * 0.5f - 0.7f, 1.4f, KitBuildings.DoorHigh) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, rd, high, Thick, Plinth, front, back);
        r.Door(Inset + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        KitParts.Wall(r, Flint, null, Sarsen, new Vector3(Inset, 0f, wz), false, wd - Thick, low, Thick, Plinth);
        KitParts.Wall(r, Flint, null, Sarsen, new Vector3(Inset + ww - Thick, 0f, wz), false, wd - Thick, low, Thick, Plinth, new KitOpening(wd * 0.5f, KitBuildings.WindowWide, KitBuildings.WindowHigh, 0.9f));
        KitParts.Wall(r, Flint, Chalk, Sarsen, new Vector3(Inset, 0f, r.depth - Inset - Thick), true, ww, low, Thick, Plinth);
        float rise = rd * 0.6f, wrise = ww * 0.6f;
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, rd + 0.4f, rise, false);
        KitParts.ShingleRoof(r, Straw, Flint, new Vector3(Inset - 0.2f, low, wz), ww + 0.4f, wd + 0.2f, wrise, true);
        float sx = Inset + w - 0.8f, sz = Inset + rd * 0.5f;
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(sx, 0f, sz - 0.5f), new Vector3(Inset + w, high + rise + 0.8f, sz + 0.5f));
        KitBuildings.Sign(r, Oak, Chalk, Oak, new Vector3(Inset + 0.3f, 3f, 0.2f), 1f, SolidShape.Round, new Vector3(0.3f, 0.4f, 0.3f));
        r.sign = "a tankard";
        KitBuildings.Inner(r, Chalk, null, Inset, Inset, w, rd, Thick, high);
        KitBuildings.Inner(r, Chalk, null, Inset, wz - Thick, ww, wd + Thick, Thick, low);
        var settle = KitBuildings.Furniture(Id, "oak settle");
        var table = KitBuildings.Furniture(Id, "trestle table");
        var chest = KitBuildings.Furniture(Id, "oak chest");
        r.Place(KitBuildings.Furniture(Id, "flint hearth"), sx - 0.5f, sz, 90f);
        r.Place(settle, sx - 2.6f, sz, 270f);
        r.Place(settle, Inset + w * 0.6f, wz - Thick - 0.35f, 0f);
        r.Place(table, Inset + 2.2f, sz, 0f);
        r.Place(table, Inset + w * 0.5f - 0.3f, sz + 0.4f, 0f);
        r.Place(KitBuildings.Furniture(Id, "chalk cresset"), Inset + Thick + 0.3f, Inset + Thick + 0.3f, 0f);
        r.Place(KitBuildings.Furniture(Id, "box bed"), Inset + ww * 0.5f, r.depth - Inset - Thick - 0.7f, 0f);
        r.Place(chest, Inset + Thick + 0.35f, wz + wd * 0.5f, 90f);
        r.Inside = false;
        r.Place(KitBuildings.Furniture(Id, "well-head"), Inset + ww + (w - ww) * 0.5f, wz + wd * 0.5f, 0f);
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, wz));
        r.Block(SolidShape.Prism, Straw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, wz + 0.2f), 90f);
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, wz), new Vector3(Inset + ww, low + wrise * 0.5f, r.depth - Inset));
    }

    static void Warehouse(KitRecipe r)
    {
        float x0 = 0.4f, x1 = r.frontage - 0.4f, z0 = 1.3f, z1 = r.depth - 0.4f, lift = 0.9f, high = 4.6f, cx = r.frontage * 0.5f, t = 0.15f;
        int nx = Mathf.Max(3, Mathf.RoundToInt((x1 - x0) / 2.6f)), nz = Mathf.Max(3, Mathf.RoundToInt((z1 - z0) / 2.6f));
        for (int i = 0; i <= nx; i++)
            for (int j = 0; j <= nz; j++)
            {
                var p = new Vector3(x0 + 0.35f + (x1 - x0 - 0.7f) * i / nx, 0f, z0 + 0.35f + (z1 - z0 - 0.7f) * j / nz);
                KitParts.Post(r, Sarsen, p, lift - 0.15f, 0.3f);
                KitParts.Post(r, Sarsen, p + Vector3.up * (lift - 0.15f), 0.15f, 0.7f);
            }
        KitParts.Floor(r, Oak, new Vector3(x0, lift, z0), new Vector3(x1, lift + 0.12f, z1));
        float y = lift + 0.12f, w = x1 - x0;
        var front = new[] { new KitOpening(w * 0.5f - 1f, 2f, 2.4f), new KitOpening(w * 0.5f - 0.7f, 1.4f, 1.3f, 2.9f) };
        KitParts.Wall(r, Oak, null, null, new Vector3(x0, y, z0), true, w, high, t, 0f, front);
        KitParts.Wall(r, Oak, null, null, new Vector3(x0, y, z1 - t), true, w, high, t, 0f);
        KitParts.Wall(r, Oak, null, null, new Vector3(x0, y, z0 + t), false, z1 - z0 - 2f * t, high, t, 0f);
        KitParts.Wall(r, Oak, null, null, new Vector3(x1 - t, y, z0 + t), false, z1 - z0 - 2f * t, high, t, 0f);
        float rise = w * 0.5f;
        KitParts.ShingleRoof(r, Straw, Oak, new Vector3(x0 - 0.3f, y + high, z0 - 0.3f), w + 0.6f, z1 - z0 + 0.6f, rise, true);
        KitParts.Stair(r, Sarsen, null, new Vector3(cx - 1f, 0f, 0.1f), 2f, z0 - 0.1f, 0f, y, true);
        r.Door(cx, 2f, 2.4f, z0, y);
        r.Block(SolidShape.Box, Oak, new Vector3(x0, 0f, z0), new Vector3(x1, y + high, z1));
        r.Block(SolidShape.Prism, Straw, new Vector3(x0 - 0.3f, y + high, z0 - 0.3f), new Vector3(x1 + 0.3f, y + high + rise, z1 + 0.3f));
    }

    static void BurialGround(KitRecipe r)
    {
        float cx = r.frontage * 0.5f, x0 = 0.4f, z0 = 0.4f, w = r.frontage - 0.8f, d = r.depth - 0.8f, wall = 1.1f, gate = 4.6f;
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, x0, z0, w, d, wall, 0.5f, 0.3f, new[] { new KitOpening(w * 0.5f - gate * 0.5f, gate, wall) });
        r.Place(KitBuildings.Make(Id, "market house", 3.4f, 5f, r.seed), cx, 1.9f, 90f);
        r.Door(cx, 2.4f, 2.4f, z0);
        float rows = r.depth - 9.5f;
        for (float z = 5f; z + 2.2f < rows; z += 3f)
            for (float x = 2f; x < cx - 2f; x += 1.8f)
            {
                Grave(r, x + 0.45f, z);
                Grave(r, r.frontage - x - 0.45f, z);
            }
        float zc = r.depth - 8f;
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(cx - 1f, 0f, zc - 1f), new Vector3(cx + 1f, 0.3f, zc + 1f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(cx - 0.6f, 0.3f, zc - 0.6f), new Vector3(cx + 0.6f, 0.6f, zc + 0.6f));
        KitBuildings.Slab(r, KitPart.Post, Chalk, new Vector3(cx - 0.18f, 0.6f, zc - 0.18f), new Vector3(cx + 0.18f, 3.8f, zc + 0.18f));
        KitBuildings.Slab(r, KitPart.Beam, Chalk, new Vector3(cx - 0.65f, 2.9f, zc - 0.14f), new Vector3(cx + 0.65f, 3.2f, zc + 0.14f));
        float br = Mathf.Min(3f, w * 0.15f);
        r.Begin(KitPart.Wall, Chalk);
        r.Add(SolidShape.Dome, Chalk, new Vector3(cx, 0.9f, r.depth - 4.2f), new Vector3(br * 2f, 1.8f, 5.6f), Quaternion.identity);
        r.Block(SolidShape.Box, Flint, new Vector3(x0, 0f, z0), new Vector3(x0 + w, wall, z0 + d));
        r.Block(SolidShape.Dome, Chalk, new Vector3(cx - br, 0f, r.depth - 7f), new Vector3(cx + br, 1.8f, r.depth - 1.4f));
        r.Block(SolidShape.Pyramid, Straw, new Vector3(cx - 2.4f, 3.2f, 0.3f), new Vector3(cx + 2.4f, 4.2f, 3.5f));
    }

    static void Grave(KitRecipe r, float x, float z)
    {
        KitBuildings.Slab(r, KitPart.Panel, Chalk, new Vector3(x - 0.3f, 0f, z), new Vector3(x + 0.3f, 0.75f, z + 0.12f));
        r.Begin(KitPart.Footing, Flint);
        r.Add(SolidShape.Prism, Flint, new Vector3(x, 0.15f, z + 1.2f), new Vector3(0.8f, 0.3f, 1.9f), Quaternion.identity);
    }

    static void FishLanding(KitRecipe r)
    {
        float x0 = 0.4f, dw = r.frontage * 0.6f, x1 = x0 + dw, z0 = 1.2f, z1 = r.depth - 0.1f, deck = 0.9f, mid = x0 + dw * 0.5f;
        for (float z = z0 + 0.2f; z < z1; z += 2f)
            foreach (float x in new[] { x0 + 0.15f, x1 - 0.15f })
                KitParts.Post(r, Oak, new Vector3(x, 0f, z), deck - 0.24f, 0.22f);
        foreach (float x in new[] { x0 + 0.15f, x1 - 0.15f })
            KitParts.Beam(r, Oak, new Vector3(x, deck - 0.18f, z0), new Vector3(x, deck - 0.18f, z1), 0.12f, false);
        KitParts.Decking(r, Oak, new Vector3(x0, deck - 0.12f, z0), dw, z1 - z0, 0.12f, 0.5f, true);
        KitParts.Stair(r, Oak, null, new Vector3(mid - 0.6f, 0f, 0.1f), 1.2f, z0 - 0.1f, 0f, deck, true);
        r.Door(mid, 1.2f, 2.2f, z0, deck);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), x0 + 0.6f, z0 + (z1 - z0) * 0.55f, 90f, deck);
        for (int i = 0; i < 3; i++) KitParts.Tub(r, Straw, new Vector3(x1 - 0.45f, deck, z0 + 2f + i * 0.8f), 0.6f, 0.45f);
        float bx = x1 + 0.4f, bw = r.frontage - 0.3f - bx, rx = bx + bw * 0.5f, ra = r.depth * 0.3f, rb = r.depth * 0.8f;
        foreach (float z in new[] { ra, rb }) KitParts.Post(r, Ash, new Vector3(rx, 0f, z), 2.2f, 0.12f);
        KitParts.Beam(r, Ash, new Vector3(rx, 2.1f, ra), new Vector3(rx, 2.1f, rb), 0.08f);
        KitParts.Screen(r, null, CityLooks.Rope, new Vector3(rx - 0.03f, 0.6f, ra + 0.1f), false, rb - ra - 0.2f, 1.45f, 4, 2, 0.06f);
        var cap = new Vector3(rx, 0f, 1.2f);
        float bar = Mathf.Min(0.7f, bw * 0.5f);
        KitParts.Post(r, Oak, cap, 0.9f, 0.55f);
        KitParts.Beam(r, Ash, cap + new Vector3(-bar, 0.75f, 0f), cap + new Vector3(bar, 0.75f, 0f), 0.08f);
        KitParts.Beam(r, Ash, cap + new Vector3(0f, 0.75f, -bar), cap + new Vector3(0f, 0.75f, bar), 0.08f);
        r.Block(SolidShape.Box, Oak, new Vector3(x0, 0f, z0), new Vector3(x1, deck, z1));
        r.Block(SolidShape.Box, Ash, new Vector3(bx, 0f, ra), new Vector3(bx + bw, 2.2f, rb));
    }

    static void Settle(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.05f, 0.42f, 0.05f), new Vector3(1.55f, 0.47f, 0.5f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0.05f, 0f, 0.48f), new Vector3(1.55f, 1.4f, 0.55f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0f, 0f, 0.05f), new Vector3(0.06f, 0.75f, 0.55f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(1.54f, 0f, 0.05f), new Vector3(1.6f, 0.75f, 0.55f));
        r.Rest(new Vector3(0.8f, 0.47f, 0.3f), 180f, false, 2);
    }

    static void BoxBed(KitRecipe r)
    {
        const float high = 1.9f;
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0f, 0f, 1.24f), new Vector3(2.1f, high, 1.3f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0f, 0f, 0f), new Vector3(0.06f, high, 1.24f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(2.04f, 0f, 0f), new Vector3(2.1f, high, 1.24f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0f, high - 0.06f, 0f), new Vector3(2.1f, high, 1.24f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0.06f, 0f, 0f), new Vector3(2.04f, 0.5f, 0.06f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(0.06f, 0.5f, 0f), new Vector3(0.55f, high - 0.06f, 0.06f));
        KitBuildings.Slab(r, KitPart.Panel, Oak, new Vector3(1.55f, 0.5f, 0f), new Vector3(2.04f, high - 0.06f, 0.06f));
        KitBuildings.Slab(r, KitPart.Floor, Straw, new Vector3(0.06f, 0.15f, 0.06f), new Vector3(2.04f, 0.45f, 1.24f));
        KitBuildings.Slab(r, KitPart.Panel, Wool, new Vector3(0.5f, 0.45f, 0.06f), new Vector3(2.04f, 0.5f, 1.24f));
        r.Rest(new Vector3(1.05f, 0.5f, 0.65f), 90f, true);
    }

    static void Table(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0f, 0.72f, 0f), new Vector3(2f, 0.78f, 0.8f));
        foreach (float x in new[] { 0.3f, 1.7f })
        {
            KitParts.Beam(r, Ash, new Vector3(x, 0f, 0.1f), new Vector3(x, 0.72f, 0.4f), 0.06f);
            KitParts.Beam(r, Ash, new Vector3(x, 0f, 0.7f), new Vector3(x, 0.72f, 0.4f), 0.06f);
        }
    }

    static void Chest(KitRecipe r)
    {
        foreach (float x in new[] { 0.04f, 0.88f })
            foreach (float z in new[] { 0.04f, 0.38f })
                KitBuildings.Slab(r, KitPart.Post, Oak, new Vector3(x, 0f, z), new Vector3(x + 0.08f, 0.9f, z + 0.08f));
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.06f, 0.38f, 0.06f), new Vector3(0.94f, 0.82f, 0.44f));
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0f, 0.9f, 0f), new Vector3(1f, 0.95f, 0.5f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.02f, 0f, 0.02f), new Vector3(0.14f, 0.06f, 0.14f));
    }

    static void Cresset(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.02f, 0f, 0.02f), new Vector3(0.38f, 0.12f, 0.38f));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(0.06f, 0.12f, 0.06f), new Vector3(0.34f, 0.95f, 0.34f));
        r.Begin(KitPart.Tub, Chalk);
        foreach (float x in new[] { 0.13f, 0.27f })
            foreach (float z in new[] { 0.13f, 0.27f })
                r.Add(SolidShape.Dome, Chalk, new Vector3(x, 0.98f, z), new Vector3(0.11f, 0.06f, 0.11f), Quaternion.Euler(180f, 0f, 0f));
    }

    static void Hearth(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Floor, Sarsen, new Vector3(0f, 0f, 0f), new Vector3(1.8f, 0.08f, 0.9f));
        KitParts.Wall(r, Flint, null, null, new Vector3(0.1f, 0f, 0.75f), true, 1.6f, 1.8f, 0.25f, 0f);
        KitParts.Beam(r, Oak, new Vector3(0f, 1.3f, 0.5f), new Vector3(1.8f, 1.3f, 0.5f), 0.2f, false);
        KitParts.Footing(r, Sarsen, new Vector3(0.9f, 0.08f, 0.45f), 0.3f, 0.14f, 3, 5);
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.3f, 0.08f, 0.4f), new Vector3(0.42f, 0.6f, 0.5f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(1.38f, 0.08f, 0.4f), new Vector3(1.5f, 0.6f, 0.5f));
        KitParts.Beam(r, Ash, new Vector3(0.25f, 0.62f, 0.45f), new Vector3(1.55f, 0.62f, 0.45f), 0.04f);
    }

    static void Stall(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.1f, 0.8f, 0.1f), new Vector3(2.3f, 0.86f, 0.9f));
        foreach (float x in new[] { 0.3f, 2.1f })
        {
            KitParts.Beam(r, Ash, new Vector3(x, 0f, 0.2f), new Vector3(x, 0.8f, 0.5f), 0.06f);
            KitParts.Beam(r, Ash, new Vector3(x, 0f, 0.8f), new Vector3(x, 0.8f, 0.5f), 0.06f);
        }
        KitParts.Post(r, Ash, new Vector3(0.1f, 0f, 1.25f), 2.2f, 0.07f);
        KitParts.Post(r, Ash, new Vector3(2.3f, 0f, 1.25f), 2.2f, 0.07f);
        KitParts.Post(r, Ash, new Vector3(0.1f, 0f, 0.05f), 1.9f, 0.07f);
        KitParts.Post(r, Ash, new Vector3(2.3f, 0f, 0.05f), 1.9f, 0.07f);
        r.Begin(KitPart.Panel, Wool);
        r.Add(SolidShape.Box, Wool, new Vector3(1.2f, 2.05f, 0.65f), new Vector3(2.35f, 0.03f, 1.3f), Quaternion.Euler(-13f, 0f, 0f));
    }

    static void WellHead(KitRecipe r)
    {
        KitParts.Footing(r, Sarsen, new Vector3(0.9f, 0f, 0.9f), 0.65f, 0.4f, 5, 8);
        KitParts.Post(r, Oak, new Vector3(0.15f, 0f, 0.9f), 1.6f, 0.15f);
        KitParts.Post(r, Oak, new Vector3(1.65f, 0f, 0.9f), 1.6f, 0.15f);
        KitParts.Beam(r, Oak, new Vector3(0.1f, 1.3f, 0.9f), new Vector3(1.7f, 1.3f, 0.9f), 0.16f);
        KitParts.Lashing(r, new Vector3(0.9f, 1.3f, 0.9f), 0.17f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.9f, 0.3f, 0.9f), new Vector3(0.9f, 1.25f, 0.9f), 0.02f);
    }

    static void WaterButt(KitRecipe r)
    {
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(0.4f, 0f, 0.4f), 0.7f, 0.95f);
        KitParts.Lashing(r, new Vector3(0.4f, 0.2f, 0.4f), 0.72f);
        KitParts.Lashing(r, new Vector3(0.4f, 0.75f, 0.4f), 0.72f);
    }

    static void WashingLine(KitRecipe r)
    {
        KitParts.Post(r, Ash, new Vector3(0.1f, 0f, 0.1f), 1.9f, 0.08f);
        KitParts.Post(r, Ash, new Vector3(3.9f, 0f, 0.1f), 1.9f, 0.08f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.1f, 1.8f, 0.1f), new Vector3(3.9f, 1.8f, 0.1f), 0.02f);
        KitParts.Panel(r, Wool, new Vector3(0.5f, 1.05f, 0.08f), new Vector3(1.3f, 1.79f, 0.12f));
        KitParts.Panel(r, CityLooks.Cloth, new Vector3(1.6f, 1.25f, 0.08f), new Vector3(2.3f, 1.79f, 0.12f));
        KitParts.Panel(r, Wool, new Vector3(2.7f, 1.15f, 0.08f), new Vector3(3.5f, 1.79f, 0.12f));
    }

    static void WorksShed(KitRecipe r)
    {
        const float high = 1.9f;
        foreach (float x in new[] { 0.1f, 2.9f })
            KitParts.Post(r, Oak, new Vector3(x, 0f, 0.1f), high, 0.14f);
        KitParts.Panel(r, Oak, new Vector3(0.05f, 0f, 2.3f), new Vector3(2.95f, high, 2.4f));
        KitParts.Panel(r, Oak, new Vector3(0.05f, 0f, 0.6f), new Vector3(0.15f, high, 2.3f));
        KitParts.Panel(r, Oak, new Vector3(2.85f, 0f, 0.6f), new Vector3(2.95f, high, 2.3f));
        KitParts.Beam(r, Oak, new Vector3(0.05f, high - 0.08f, 0.1f), new Vector3(2.95f, high - 0.08f, 0.1f), 0.14f, false);
        KitParts.Pitch(r, Straw, new Vector3(1.5f, high, 1.25f), 3f, 2.5f, 0.8f, false);
        r.Block(SolidShape.Box, Oak, new Vector3(0.05f, 0f, 0.1f), new Vector3(2.95f, high, 2.4f));
    }

    static void Woodpile(KitRecipe r)
    {
        const float log = 0.24f;
        foreach (float x in new[] { 0.08f, 1.92f })
            KitParts.Post(r, Oak, new Vector3(x, 0f, 0.4f), 1.2f, 0.1f);
        for (int row = 0; row < 4; row++)
        {
            float y = log * 0.5f + row * log * 0.9f;
            for (int i = 0; i < 3 - row / 2; i++)
                KitParts.Beam(r, Ash, new Vector3(0.15f, y, 0.13f + i * 0.22f + row % 2 * 0.1f), new Vector3(1.85f, y, 0.13f + i * 0.22f + row % 2 * 0.1f), log);
        }
    }

    static void Handcart(KitRecipe r)
    {
        KitParts.Plank(r, Oak, new Vector3(0.15f, 0.5f, 0.1f), new Vector3(1.05f, 0.56f, 1.5f));
        KitParts.Panel(r, Oak, new Vector3(0.15f, 0.56f, 0.1f), new Vector3(0.2f, 0.85f, 1.5f));
        KitParts.Panel(r, Oak, new Vector3(1f, 0.56f, 0.1f), new Vector3(1.05f, 0.85f, 1.5f));
        KitParts.Panel(r, Oak, new Vector3(0.2f, 0.56f, 0.1f), new Vector3(1f, 0.85f, 0.15f));
        foreach (float x in new[] { 0.04f, 1.16f })
            KitParts.Beam(r, Oak, new Vector3(x - 0.04f, 0.4f, 0.8f), new Vector3(x + 0.04f, 0.4f, 0.8f), 0.8f);
        KitParts.Beam(r, Ash, new Vector3(0f, 0.4f, 0.8f), new Vector3(1.2f, 0.4f, 0.8f), 0.06f);
        foreach (float x in new[] { 0.3f, 0.9f })
            KitParts.Beam(r, Ash, new Vector3(x, 0.52f, 1.4f), new Vector3(x, 0.3f, 2.15f), 0.06f);
        KitParts.Post(r, Ash, new Vector3(0.6f, 0f, 1.45f), 0.5f, 0.06f);
    }

    static void FishRack(KitRecipe r)
    {
        foreach (float x in new[] { 0.1f, 1.5f, 2.9f })
            KitParts.Post(r, Ash, new Vector3(x, 0f, 0.5f), 1.8f, 0.1f);
        foreach (float y in new[] { 1.2f, 1.7f })
            KitParts.Beam(r, Ash, new Vector3(0.05f, y, 0.5f), new Vector3(2.95f, y, 0.5f), 0.06f);
        for (int i = 0; i < 10; i++)
        {
            float x = 0.3f + i * 0.27f, y = i % 2 == 0 ? 1.7f : 1.2f;
            KitParts.Panel(r, Sarsen, new Vector3(x - 0.06f, y - 0.42f, 0.47f), new Vector3(x + 0.06f, y - 0.04f, 0.53f));
        }
    }

    static void NetPoles(KitRecipe r)
    {
        foreach (float x in new[] { 0.1f, 2.4f })
            KitParts.Post(r, Ash, new Vector3(x, 0f, 0.25f), 2f, 0.1f);
        KitParts.Beam(r, Ash, new Vector3(0.05f, 1.95f, 0.25f), new Vector3(2.45f, 1.95f, 0.25f), 0.08f);
        KitParts.Screen(r, null, CityLooks.Rope, new Vector3(0.15f, 0.5f, 0.22f), true, 2.2f, 1.4f, 5, 3, 0.06f);
    }

    static void BoatDrawnUp(KitRecipe r)
    {
        r.Begin(KitPart.Plank, CityLooks.Tarred);
        r.Add(SolidShape.Round, CityLooks.Tarred, new Vector3(0.7f, 0.3f, 2.25f), new Vector3(1.3f, 4.3f, 0.6f), Quaternion.Euler(90f, 0f, 0f));
        KitParts.Plank(r, CityLooks.WornPlank, new Vector3(0.25f, 0.58f, 0.6f), new Vector3(1.15f, 0.62f, 3.9f));
        KitParts.Plank(r, Oak, new Vector3(0.1f, 0.62f, 2.1f), new Vector3(1.3f, 0.7f, 2.4f));
        KitParts.Beam(r, Ash, new Vector3(0.4f, 0.72f, 1.2f), new Vector3(0.45f, 0.72f, 3.6f), 0.06f);
        KitParts.Beam(r, Ash, new Vector3(0.95f, 0.72f, 1.2f), new Vector3(1f, 0.72f, 3.6f), 0.06f);
    }

    static void MountingBlock(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0f, 0f, 0f), new Vector3(1.4f, 0.45f, 0.6f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.8f, 0.45f, 0.1f), new Vector3(1.4f, 0.8f, 0.6f));
        r.Rest(new Vector3(0.4f, 0.45f, 0.3f), 180f, false);
    }

    static void SignPiece(KitRecipe r) => KitBuildings.Sign(r, Oak, Chalk, Wool, new Vector3(0.1f, 1.2f, 0.15f), 1f, SolidShape.Dome, new Vector3(0.5f, 0.3f, 0.2f));

    static void MakeLoom(KitRecipe r)
    {
        KitParts.Post(r, Oak, new Vector3(0.1f, 0f, 1.1f), 1.9f, 0.12f);
        KitParts.Post(r, Oak, new Vector3(1.7f, 0f, 1.1f), 1.9f, 0.12f);
        KitParts.Beam(r, Ash, new Vector3(0.1f, 1.8f, 1.1f), new Vector3(1.7f, 1.8f, 1.1f), 0.1f);
        KitParts.Beam(r, Ash, new Vector3(0.1f, 0.5f, 1.05f), new Vector3(1.7f, 0.5f, 1.05f), 0.1f);
        KitParts.Panel(r, CityLooks.Cloth, new Vector3(0.2f, 0.55f, 1.08f), new Vector3(1.6f, 1.75f, 1.1f));
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.4f, 0.42f, 0.25f), new Vector3(1.4f, 0.47f, 0.55f));
        KitBuildings.Legs(r, Oak, 0.5f, 0.3f, 1.3f, 0.5f, 0.42f, 0.05f);
        r.Rest(new Vector3(0.9f, 0.47f, 0.4f), 0f, false);
    }

    static void MakePress(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Floor, Sarsen, new Vector3(0.1f, 0f, 0.3f), new Vector3(1.3f, 0.3f, 1.1f));
        KitParts.Post(r, Oak, new Vector3(0.15f, 0f, 0.6f), 2f, 0.2f);
        KitParts.Post(r, Oak, new Vector3(1.25f, 0f, 0.6f), 2f, 0.2f);
        KitParts.Beam(r, Oak, new Vector3(0.05f, 1.85f, 0.6f), new Vector3(1.35f, 1.85f, 0.6f), 0.28f, false);
        KitParts.Post(r, Oak, new Vector3(0.7f, 0.75f, 0.6f), 1.5f, 0.16f);
        KitParts.Beam(r, Ash, new Vector3(0.2f, 1.35f, 0.6f), new Vector3(1.2f, 1.35f, 0.6f), 0.05f);
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.35f, 0.65f, 0.3f), new Vector3(1.05f, 0.75f, 0.9f));
        KitBuildings.Slab(r, KitPart.Panel, Straw, new Vector3(0.38f, 0.3f, 0.33f), new Vector3(1.02f, 0.65f, 0.87f));
        KitParts.Tub(r, Oak, new Vector3(0.7f, 0f, 0.16f), 0.28f, 0.25f);
    }

    static void MakeShelves(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(0f, 0f, 0f), new Vector3(0.2f, 1.8f, 0.5f));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(1.4f, 0f, 0f), new Vector3(1.6f, 1.8f, 0.5f));
        for (int k = 0; k < 4; k++)
        {
            float y = 0.3f + k * 0.45f;
            KitParts.Plank(r, Oak, new Vector3(0.2f, y, 0f), new Vector3(1.4f, y + 0.04f, 0.5f));
            KitParts.Tub(r, Oak, new Vector3(0.5f, y + 0.04f, 0.25f), 0.35f, 0.15f);
            KitParts.Tub(r, Oak, new Vector3(1.05f, y + 0.04f, 0.25f), 0.35f, 0.15f);
        }
    }

    static void WoolPress(KitRecipe r)
    {
        KitParts.Screen(r, Oak, Oak, new Vector3(0.1f, 0f, 0.15f), true, 0.8f, 0.9f, 4, 1, 0.06f);
        KitParts.Screen(r, Oak, Oak, new Vector3(0.1f, 0f, 0.75f), true, 0.8f, 0.9f, 4, 1, 0.06f);
        KitParts.Screen(r, Oak, Oak, new Vector3(0.1f, 0f, 0.15f), false, 0.66f, 0.9f, 3, 1, 0.06f);
        KitParts.Screen(r, Oak, Oak, new Vector3(0.84f, 0f, 0.15f), false, 0.66f, 0.9f, 3, 1, 0.06f);
        KitBuildings.Slab(r, KitPart.Panel, Wool, new Vector3(0.18f, 0f, 0.23f), new Vector3(0.82f, 0.6f, 0.73f));
        KitParts.Post(r, Oak, new Vector3(0.1f, 0f, 0.48f), 1.5f, 0.2f);
        KitParts.Beam(r, Oak, new Vector3(0.1f, 1.35f, 0.48f), new Vector3(2.4f, 0.95f, 0.48f), 0.14f, false);
        KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(0.2f, 1.02f, 0.28f), new Vector3(0.8f, 1.1f, 0.68f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(2.2f, 0.55f, 0.33f), new Vector3(2.55f, 0.85f, 0.63f));
    }

    static void HurdleFold(KitRecipe r)
    {
        const float s = 2.1f, high = 1f;
        KitParts.Screen(r, Ash, Ash, new Vector3(0.05f, 0f, 0.05f), true, s, high, 6, 2, 0.06f);
        KitParts.Screen(r, Ash, Ash, new Vector3(0.05f, 0f, s - 0.01f), true, s, high, 6, 2, 0.06f);
        KitParts.Screen(r, Ash, Ash, new Vector3(0.05f, 0f, 0.11f), false, s - 0.12f, high, 6, 2, 0.06f);
        KitParts.Screen(r, Ash, Ash, new Vector3(s - 0.01f, 0f, 0.11f), false, s * 0.5f, high, 3, 2, 0.06f);
        foreach (var p in new[] { new Vector3(0.08f, 0f, 0.08f), new Vector3(s, 0f, 0.08f), new Vector3(0.08f, 0f, s + 0.02f), new Vector3(s, 0f, s + 0.02f) })
            KitParts.Post(r, Oak, p, high + 0.2f, 0.08f);
        KitParts.Lashing(r, new Vector3(s, high * 0.7f, 0.08f), 0.08f);
    }

    static KitType Sized(KitType t)
    {
        t.sized = true;
        return t;
    }

    static void CressetPost(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0.2f, 0f, 0.1f), new Vector3(0.6f, 0.12f, 0.5f));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(0.26f, 0.12f, 0.16f), new Vector3(0.54f, 0.85f, 0.44f));
        r.Begin(KitPart.Tub, Chalk);
        foreach (float x in new[] { 0.33f, 0.47f })
            foreach (float z in new[] { 0.23f, 0.37f })
                r.Add(SolidShape.Dome, Chalk, new Vector3(x, 0.88f, z), new Vector3(0.11f, 0.06f, 0.11f), Quaternion.Euler(180f, 0f, 0f));
        foreach (float x in new[] { 0.06f, 0.74f })
            KitParts.Post(r, Oak, new Vector3(x, 0f, 0.3f), 1.75f, 0.09f);
        KitParts.Beam(r, Oak, new Vector3(0.02f, 1.7f, 0.3f), new Vector3(0.78f, 1.7f, 0.3f), 0.1f, false);
        KitParts.Pitch(r, Straw, new Vector3(0.4f, 1.74f, 0.3f), 0.78f, 0.58f, 0.3f, false);
    }

    static void SarsenBench(KitRecipe r)
    {
        foreach (float x in new[] { 0.1f, 1.18f })
            KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(x, 0f, 0.04f), new Vector3(x + 0.32f, 0.38f, 0.41f));
        KitParts.Plank(r, Oak, new Vector3(0f, 0.38f, 0.02f), new Vector3(1.6f, 0.45f, 0.43f));
        r.Rest(new Vector3(0.8f, 0.45f, 0.22f), 180f, false, 2);
    }

    static void OakForm(KitRecipe r)
    {
        KitParts.Plank(r, Oak, new Vector3(0f, 0.42f, 0.05f), new Vector3(1.6f, 0.47f, 0.35f));
        KitBuildings.Legs(r, Ash, 0.15f, 0.1f, 1.45f, 0.3f, 0.42f, 0.05f);
        r.Rest(new Vector3(0.8f, 0.47f, 0.2f), 180f, false, 2);
    }

    static void FireRing(KitRecipe r)
    {
        KitParts.RoundFloor(r, Sarsen, new Vector3(0.5f, 0f, 0.5f), 0.34f, 0.06f);
        KitParts.Footing(r, Flint, new Vector3(0.5f, 0f, 0.5f), 0.4f, 0.16f, 3, 9);
        KitParts.Beam(r, Ash, new Vector3(0.25f, 0.12f, 0.35f), new Vector3(0.75f, 0.12f, 0.65f), 0.08f);
        KitParts.Beam(r, Ash, new Vector3(0.25f, 0.16f, 0.65f), new Vector3(0.75f, 0.16f, 0.35f), 0.08f);
    }

    static void SarsenTrough(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0f, 0f, 0f), new Vector3(1.6f, 0.15f, 0.6f));
        KitBuildings.Slab(r, KitPart.Wall, Sarsen, new Vector3(0f, 0.15f, 0f), new Vector3(1.6f, 0.58f, 0.1f));
        KitBuildings.Slab(r, KitPart.Wall, Sarsen, new Vector3(0f, 0.15f, 0.5f), new Vector3(1.6f, 0.6f, 0.6f));
        KitBuildings.Slab(r, KitPart.Wall, Sarsen, new Vector3(0f, 0.15f, 0.1f), new Vector3(0.12f, 0.56f, 0.5f));
        KitBuildings.Slab(r, KitPart.Wall, Sarsen, new Vector3(1.48f, 0.15f, 0.1f), new Vector3(1.6f, 0.6f, 0.5f));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(0.12f, 0.15f, 0.1f), new Vector3(1.48f, 0.48f, 0.5f));
    }

    static void OakBollard(KitRecipe r)
    {
        KitParts.Post(r, Oak, new Vector3(0.2f, 0f, 0.2f), 0.72f, 0.3f);
        KitParts.Lashing(r, new Vector3(0.2f, 0.5f, 0.2f), 0.3f);
        r.Begin(KitPart.Tub, CityLooks.Tarred);
        r.Add(SolidShape.Dome, CityLooks.Tarred, new Vector3(0.2f, 0.75f, 0.2f), new Vector3(0.32f, 0.1f, 0.32f), Quaternion.identity);
    }

    static void StandingSarsen(KitRecipe r)
    {
        r.Begin(KitPart.Footing, Sarsen);
        r.Add(SolidShape.Box, Sarsen, new Vector3(0.72f, 1.55f, 0.45f), new Vector3(1.05f, 3.1f, 0.7f), Quaternion.Euler(2f, 7f, -3f));
        r.Add(SolidShape.Dome, Sarsen, new Vector3(0.74f, 3.05f, 0.45f), new Vector3(1f, 0.9f, 0.66f), Quaternion.Euler(0f, 7f, -4f));
        r.Add(SolidShape.Box, Sarsen, new Vector3(0.42f, 0.9f, 0.5f), new Vector3(0.45f, 1.8f, 0.6f), Quaternion.Euler(0f, 15f, 6f));
        KitParts.Footing(r, Chalk, new Vector3(0.7f, 0f, 0.45f), 0.28f, 0.2f, 11, 6);
    }

    static void FlintYardWall(KitRecipe r)
    {
        float l = r.frontage, d = r.depth;
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0f, 0f, 0f), new Vector3(l, 0.28f, d));
        KitBuildings.Slab(r, KitPart.Wall, Flint, new Vector3(0f, 0.28f, 0.05f), new Vector3(l, 1.44f, d - 0.05f));
        for (float x = 0.2f; x < l; x += 2f)
            KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(Mathf.Max(0f, x - 0.2f), 0.28f, 0.02f), new Vector3(Mathf.Min(l, x + 0.2f), 1.44f, d - 0.02f));
        r.Begin(KitPart.Wall, Chalk);
        r.Add(SolidShape.Prism, Chalk, new Vector3(l * 0.5f, 1.52f, d * 0.5f), new Vector3(d, 0.16f, l), Quaternion.Euler(0f, 90f, 0f));
        r.Shut("a wall between yards: walked along, not entered");
    }

    static void QuicksetHedge(KitRecipe r)
    {
        foreach (float x in new[] { 0.3f, 1f, 1.7f })
            KitParts.Post(r, Ash, new Vector3(x, 0f, 0.45f), 0.5f, 0.07f);
        r.Begin(KitPart.Panel, Hedge);
        r.Add(SolidShape.Box, Hedge, new Vector3(1f, 0.8f, 0.45f), new Vector3(2.02f, 1.1f, 0.78f), Quaternion.identity);
        for (int i = 0; i < 3; i++)
            r.Add(SolidShape.Dome, Hedge, new Vector3(0.4f + i * 0.6f, 1.28f, 0.45f), new Vector3(0.78f, 0.44f, 0.84f - i % 2 * 0.06f), Quaternion.identity);
        r.Shut("a hedge between plots: walked along, not entered");
    }

    static void ChalkStep(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0f, 0f, 0f), new Vector3(2f, 0.12f, 0.6f));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(0f, 0.12f, 0.04f), new Vector3(0.98f, 0.36f, 0.6f));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(1.02f, 0.12f, 0.02f), new Vector3(2f, 0.35f, 0.6f));
        KitBuildings.Slab(r, KitPart.Plank, Flint, new Vector3(0f, 0.34f, 0f), new Vector3(2f, 0.4f, 0.12f));
    }

    static void WheatTuft(KitRecipe r)
    {
        r.Begin(KitPart.Panel, Straw);
        float high = Mathf.Lerp(0.5f, 0.85f, Seeded.Unit(r.seed, 300));
        int n = 7 + Mathf.FloorToInt(Seeded.Unit(r.seed, 301) * 5f);
        var foot = new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
        for (int i = 0; i < n; i++)
        {
            float a = Seeded.Unit(r.seed, 310 + i) * 360f, lean = Seeded.Unit(r.seed, 330 + i), h = high * Mathf.Lerp(0.7f, 1f, Seeded.Unit(r.seed, 350 + i));
            var turn = Quaternion.Euler(0f, a, 0f) * Quaternion.Euler(3f + lean * 9f, 0f, 0f);
            var at = foot + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, lean * 0.08f);
            r.Add(SolidShape.Pyramid, Straw, at + turn * new Vector3(0f, h * 0.5f, 0f), new Vector3(0.04f, h, 0.03f), turn);
            r.Add(SolidShape.Round, Straw, at + turn * new Vector3(0f, h * 0.9f, 0f), new Vector3(0.05f, h * 0.16f, 0.05f), turn);
        }
    }

    static void Cabbages(KitRecipe r)
    {
        r.Begin(KitPart.Panel, Greens);
        var foot = new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
        r.Add(SolidShape.Round, Greens, foot + Vector3.up * 0.14f, new Vector3(0.3f, 0.26f, 0.3f), Quaternion.identity);
        int n = 5 + Mathf.FloorToInt(Seeded.Unit(r.seed, 400) * 3f);
        for (int i = 0; i < n; i++)
        {
            float a = (i + Seeded.Unit(r.seed, 410 + i) * 0.6f) * 360f / n, lean = Mathf.Lerp(45f, 70f, Seeded.Unit(r.seed, 430 + i)), leaf = Mathf.Lerp(0.24f, 0.36f, Seeded.Unit(r.seed, 450 + i));
            var turn = Quaternion.Euler(0f, a, 0f) * Quaternion.Euler(lean, 0f, 0f);
            r.Add(SolidShape.Box, Greens, foot + turn * new Vector3(0f, leaf * 0.5f, 0f), new Vector3(leaf * 0.8f, leaf, 0.02f), turn);
        }
    }

    static void HurdleFence(KitRecipe r)
    {
        float z = r.depth * 0.5f, l = r.frontage;
        int panels = Mathf.Max(1, Mathf.RoundToInt(l / 2f));
        KitParts.Screen(r, Ash, Ash, new Vector3(0.05f, 0.05f, z - 0.03f), true, l - 0.1f, 0.95f, panels * 4, 2, 0.05f);
        for (int i = 0; i <= panels; i++)
            KitParts.Post(r, Oak, new Vector3(Mathf.Lerp(0.06f, l - 0.06f, i / (float)panels), 0f, z), 1.1f, 0.08f);
        r.Shut("a fence along a yard's edge: walked along, not entered");
    }

    static void DungHeap(KitRecipe r)
    {
        r.Begin(KitPart.Footing, Straw);
        r.Add(SolidShape.Dome, Straw, new Vector3(r.frontage * 0.5f, 0.32f, r.depth * 0.5f), new Vector3(r.frontage - 0.2f, 0.64f, r.depth - 0.2f), Quaternion.Euler(0f, 20f, 0f));
        KitParts.Footing(r, Chalk, new Vector3(r.frontage * 0.5f, 0.35f, r.depth * 0.5f), 0.55f, 0.2f, 5, 4);
        KitParts.Beam(r, Ash, new Vector3(r.frontage * 0.7f, 0.3f, r.depth * 0.3f), new Vector3(r.frontage * 0.75f, 1.4f, r.depth * 0.4f), 0.05f);
    }

    static void OakSeesaw(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(1.3f, 0f, 0.12f), new Vector3(1.7f, 0.38f, 0.48f));
        r.Begin(KitPart.Plank, Oak);
        r.Add(SolidShape.Box, Oak, new Vector3(1.5f, 0.6f, 0.3f), new Vector3(2.9f, 0.06f, 0.3f), Quaternion.Euler(0f, 0f, 9f));
        foreach (float x in new[] { 0.35f, 2.65f })
            KitParts.Post(r, Ash, new Vector3(x, x < 1.5f ? 0.45f : 0.7f, 0.3f), 0.35f, 0.04f);
        r.Rest(new Vector3(0.4f, 0.45f, 0.3f), 90f, false);
    }

    public static KitRecipe FieldWall(System.Collections.Generic.IReadOnlyList<float> rise, int seed)
    {
        var r = new KitRecipe(Id, FieldWallName, BuildingRole.Furniture, true, rise.Count * FieldStep, FieldWide, seed);
        r.Begin(KitPart.Wall, Flint);
        for (int k = 0; k < rise.Count; k++)
        {
            float h = FieldHigh * Mathf.Lerp(0.85f, 1.1f, Seeded.Unit(seed, 9800 + k));
            r.Add(SolidShape.Box, Flint, new Vector3((k + 0.5f) * FieldStep, rise[k] + (h - FieldSunk) * 0.5f, FieldWide * 0.5f), new Vector3(FieldStep + 0.04f, h + FieldSunk, FieldWide), Quaternion.identity);
            r.Add(SolidShape.Prism, Chalk, new Vector3((k + 0.5f) * FieldStep, rise[k] + h + 0.06f, FieldWide * 0.5f), new Vector3(FieldWide * 0.8f, 0.14f, FieldStep - 0.06f), Quaternion.Euler(0f, 90f, 0f));
        }
        r.Shut("a low flint wall in the open between fields: walked along or stepped over, not entered");
        return r;
    }

    static void Workshop(KitRecipe r) => KitWorkshop.Make(r, new WorkshopOf { wall = Flint, corner = Chalk, plinth = Sarsen, roof = Straw, frame = Oak, bench = Oak, stock = Ash, trade = Wool, kind = WorkshopRoof.Thatch, plinthHigh = 0.4f, rise = 2.2f, tradeShape = SolidShape.Box, tradeSize = new Vector3(1.1f, 0.8f, 0.8f) });
}
