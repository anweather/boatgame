using UnityEngine;

// The city of lashed hulks (C31; the design's A.9): ships lashed side by side and lived in. This file is its catalog: every kind of building and piece of furniture, each with its size, what it is for and what it tells, and the method that makes it, which stands in the HulkCity file named for it.
public static class HulkKit
{
    public const string Id = "hulks";

    public static readonly KitCity City = HulkStreetKit.Filled(new KitCity(Id, "any", "shipgraveyard", "the city of lashed hulks", "letters painted white on a tarred board; the flagship's name carved across her stern",
        new[]
        {
            new KitType("middling hull", BuildingRole.House, false, 8f, 26f, HulkCityHomes.MiddlingHull, "a longship's hull patched and lashed on two piles, a deckhouse of worn planks along her waist under a tarred roof, a plank from the street to her stern") { floors = 2, berth = "longship" },
            new KitType("half-sunk hull", BuildingRole.PoorHouse, false, 7f, 20f, HulkCityHomes.HalfSunk, "the poor's: a longship sunk to her deck in the shallows, her stern broken, a sail spread over a ridge rope on what is left") { berth = "longship" },
            new KitType("small hull", BuildingRole.House, false, 7f, 4f, HulkCityHomes.SmallHull, "a canoe's hull turned over on trestles on a mud bank or a hulk's deck, a bed under it") { laid = false },
            new KitType("flagship", BuildingRole.Great, true, 14f, 50f, HulkCityHomes.Flagship, "the great building: the moored flagship cut down to her deck, her great cabin aft the hall under a railed poop, the market's stalls in her waist under two stump masts of lanterns, her bowsprit and two hawsers out to piles") { floors = 3, berth = "ship" },
            new KitType("breaking yard", BuildingRole.Shipyard, false, 16f, 50f, HulkCityHomes.BreakingYard, "the yard: a floating dock of four longship hulks moored two and two either side of the ship's room, her keel blocks on its sunk plank floor and her shores from their decks, a head deck at the street of salvaged plank, spars, rope and iron under sheer legs, a boom of baulks at the water end") { berth = "ship" },
            new KitType("great hull", BuildingRole.Store, false, 12f, 36f, HulkCityHomes.GreatHull, "the store: a great hull cut low and housed over its whole waist by a tarred shed, its cargo hatch and casks forward under a derrick, a lighter moored alongside") { floors = 2, berth = "ship" },
            new KitType("tar boiler", BuildingRole.Works, false, 6f, 10f, HulkCityTrades.TarBoiler, "the fore half of a broken longship, bulkheaded at the cut: a tar copper on a firebox of stones with a tall stack, a swape to ladle it, barrels of tar, a raft of casks lashed alongside") { smoky = true, berth = "longship" },
            new KitType("smokehouse", BuildingRole.Works, false, 6f, 10f, HulkCityTrades.Smokehouse, "the fore half of a broken longship under a tall tarred smoke tower with a slatted head, firewood aft and a rack of fish forward") { trade = "fisher", smoky = true, berth = "longship" },
            new KitType("net loft", BuildingRole.Works, false, 6f, 10f, HulkCityTrades.NetLoft, "a raft decked across two canoes, four posts carrying a loft floor and over it the fore half of a longship turned over as the roof, nets hung to dry along the loft's sides") { floors = 2, trade = "net maker", noisy = true, berth = "motor canoe" },
            new KitType("drowned bell", BuildingRole.Sacred, false, 10f, 10f, HulkCityHomes.DrownedBell, "the sacred water: a gate of two tarred piles at the street with the ship's bell hung under its yard, a plank walk to a ring of piles roped together round a sunk bow, her broken mast leaning") { berth = "longship" },
            new KitType("fish market", BuildingRole.Market, true, 12f, 16f, HulkCityHomes.FishMarket, "the market: two longships lashed side by side and decked across as one stage, hatch stalls along its edges under sails on posts"),
            new KitType("boardwalk", BuildingRole.Street, false, 6f, 1.6f, HulkCityPieces.Boardwalk, "a plank span between two hulls, hinged on one and resting on the other: the street that moves"),
            new KitType("gangway", BuildingRole.Street, false, 1.2f, 4f, HulkCityPieces.Gangway, "a cleated plank from the street up a hull's side, hinged at its top"),
            new KitType("mooring pile", BuildingRole.Street, false, 1f, 1f, HulkCityPieces.Pile, "a tarred pile driven in the shallows, lashed round with rope; it does not move"),
            new KitType("lantern mast", BuildingRole.Street, false, 3f, 1f, HulkCityPieces.LanternMast, "a stump mast on a hull with a yard of lanterns, lit at night along the streets"),
            new KitType("chandler", BuildingRole.Shop, true, 6f, 16f, HulkCityTrades.Chandler, "the chandlery: a longship under a tent of old sail from mast to mast, wider than her sides, lanterns hung from its ridge, nets and chests beneath") { sign = "a sail", word = "chandlery", berth = "longship" },
            new KitType("salvage seller", BuildingRole.Shop, true, 6f, 16f, HulkCityTrades.SalvageSeller, "the salvage hull: a longship with a low counter house aft, anchors and a heap of iron on her deck, sheer legs over her bow with an anchor in the tackle, a wreck's canoe sunk alongside") { sign = "an anchor", word = "salvage hull", berth = "longship" },
            new KitType("rope maker", BuildingRole.Shop, true, 6f, 16f, HulkCityTrades.RopeMaker, "the rope hull: a longship as a rope walk, spreader posts along her deck carrying the strands overhead from her stern to the twisting wheel at her bow and on to a tarred pile ahead, coils flaked on deck") { sign = "a knot", word = "rope hull", berth = "longship" },
            new KitType("fishmonger", BuildingRole.Shop, true, 6f, 16f, HulkCityTrades.Fishmonger, "the fish hull: a longship with drying racks along her sides and poles run out over the water hung with split fish, a counter under an awning at her stern") { sign = "a fish", word = "fish hull", berth = "longship" },
            new KitType("inn", BuildingRole.Shop, true, 8f, 26f, HulkCityHomes.Inn, "the inn: a longship with a sterncastle of two storeys, its upper oversailing her sides on knees, a lantern mast amidships and a sail over the tables on her foredeck") { floors = 2, zone = CityZone.Waterfront, sign = "a lantern", word = "inn", berth = "longship" },
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, HulkCityTrades.FishLanding, "a low stage on piles at the street with a gutting table and baskets, a ramp of planks down to the shore and two canoes drawn up on it") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true, berth = "motor canoe" },
            new KitType("workshop", BuildingRole.Works, false, 8f, 26f, HulkCityTrades.WorkshopHull, "a longship's hull opened as a workshop: her deck cleared for the work, a canvas awning on worn-plank posts over its middle, a bench along her side, salvaged plank racked under the awning, a tar pot on a stone hearth and sheer legs over her bow to lift what is worked") { floors = 2, berth = "longship" },
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Bed, "berths", 2.2f, 0.9f, HulkCityPieces.Berths, "berths in a hull: two plank bunks one over the other between four posts, each with its lee board so a sleeper stays in when the hulk works, a sailcloth mattress on each; lie"),
            KitType.Piece(FurnitureKind.Store, "sea chest", 1f, 0.6f, HulkCityPieces.SeaChest, "a tarred sea chest wider at its foot than its lid so it will not tip, rope beckets at its ends, a seat as well; sit"),
            KitType.Piece(FurnitureKind.Seat, "rope coil", 0.7f, 0.7f, HulkCityPieces.RopeCoil, "a hawser flaked down in a flat coil and sat on, as every hulk has one to spare; sit"),
            KitType.Piece(FurnitureKind.Table, "capstan table", 1.4f, 1.4f, HulkCityPieces.CapstanTable, "a capstan's drum with a round of planks laid on it and its bars still in their holes: the table"),
            KitType.Piece(FurnitureKind.Lamp, "lantern hook", 1f, 0.4f, HulkCityPieces.LanternHook, "a lantern swung from a short yard on a post, its glass of oiled sailcloth, swinging as the hulk works"),
            KitType.Piece("", "net rack", 2.4f, 0.6f, HulkCityPieces.NetRack, "two posts and a bar hung with net",
                "along every hulk's rail and on the flagship's deck by the fish market", "pull a net down with both hands to mend or to take out; hang a wet one up to dry"),
            KitType.Piece(FurnitureKind.MarketStall, "hatch stall", 2f, 1.2f, HulkCityPieces.HatchStall, "a hatch cover laid on two kegs, a scrap of sail hung from a boom on one post over it: the stall"),
            KitType.Piece(FurnitureKind.Hearth, "galley stove", 1.2f, 0.9f, HulkCityPieces.GalleyStove, "a ship's caboose: a fire on hearthstones in a tarred box of sand, under a tarred hood on four posts, its pipe up through the deck above"),
            KitType.Piece(FurnitureKind.Seat, "thwart bench", 1.8f, 0.5f, HulkCityPieces.ThwartBench, "a boat's thwart laid on two kegs; sit"),
            KitType.Piece(FurnitureKind.Water, "water cask", 0.9f, 0.9f, HulkCityPieces.WaterCask, "a cask lying in chocks under a funnel of sail on two posts that catches the rain"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.4f, 0.6f, HulkCityPieces.SignPiece, "a carved figurehead at the end of a spar run out slanting from a bitt, a tarred board with white letters hung under the spar"),
            KitType.Piece("", "bilge pump", 2.4f, 0.6f, HulkCityPieces.BilgePump, "a pump's barrel up through the deck with a long rocking beam across its head and a handle at each end: two must work it",
                "by every hulk's main hatch and amidships on the flagship", "take a handle with both hands while someone takes the other and rock it; a hulk lying low with water at her scuppers is the sign she needs it"),
            KitType.Piece("", "fender bitts", 1.6f, 0.6f, HulkCityPieces.FenderBitts, "two bitts at a hull's edge with a great rope fender hung between them on two lines, where two hulks grind together",
                "at both ends of every boardwalk and along the flagship's sides", "haul a line with both hands to raise or lower the fender to where the hulls touch, and make it fast on its bitt"),
        })
    {
        braced = true,
        dyes = new Color[] { new(0.52f, 0.29f, 0.26f), new(0.35f, 0.39f, 0.42f), new(0.58f, 0.5f, 0.34f) },
        dress = (r, street, house) => SevenCitiesDress.Hulks.Of(r, street, house),
        underFloor = HulkCityHulls.Tar,
        walkway = HulkCityPieces.Span,
        floors = new KitFloors(CityFloor.Worn, CityFloor.Worn, CityFloor.Decks, 0f),
        moored = HulkCityRigs.Moored,
        deck = HulkDecks.Make,
        walked = HulkDecks.Walked,
        lashing = (gap, high, seed) => HulkDecks.Lashed(gap, 0f, high, seed),
        waiting = new[] { "middling hull", "half-sunk hull", "small hull", "flagship", "breaking yard", "great hull", "tar boiler", "smokehouse", "net loft", "drowned bell", "fish market", "chandler", "salvage seller", "rope maker" },
    });

    public static readonly KitHullLines Ship = HulkCityHulls.Ship;
}
