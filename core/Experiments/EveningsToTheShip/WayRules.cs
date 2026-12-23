// The rules one crew's way to the ship is played by, beside the evening's own (EveningRules): what the village sells for the raft (each thing's price, what it does to her speed, her hold and how far she dares sail), the ship's price whole or in pieces laid one after another at the city's yard, whether the yard keeps her timber, resin and cloth to sell, whether work at home counts toward standing at the city, and whether the village sends a load to the city's market with the raft; and the mends tried, each one changed rule, then together; and last the game's own rules since #1654 to #1658 in the switches' place (game: the Shipyard's quote, pieces and slip, RaftThings, the fetch's pay), one added at a time.
using System;
using System.Collections.Generic;
using System.Linq;

public sealed class TriedThing
{
    public string name;
    public int coins, flax;
    public bool sail, board, oar;
    public float reachKm, holdKg;

    public static readonly TriedThing WovenSail = new() { name = "a woven sail off the village's loom", flax = 12, sail = true };
    public static readonly TriedThing SteeringOar = new() { name = "a steering oar", coins = 30, oar = true };
    public static readonly TriedThing Leeboard = new() { name = "a leeboard", coins = 40, board = true };
    public static readonly TriedThing Rack = new() { name = "a cargo rack", coins = 60, holdKg = 420f };
    public static readonly TriedThing Shelter = new() { name = "a shelter with a water cask", coins = 90, flax = 6, reachKm = 14f };
}

public sealed class TriedPiece
{
    public string name;
    public int coins, timber, resin, sailcloth, standing;

    public int Of(string good) => good == ShipPrice.Timber ? timber : good == ShipPrice.Resin ? resin : good == ShipPrice.Sailcloth ? sailcloth : 0;

    public static TriedPiece[] Whole(ShipPrice p) => new[] { new TriedPiece { name = "the whole ship", coins = p.coins, timber = p.timber, resin = p.resin, sailcloth = p.sails * p.clothASail, standing = p.standing } };

    public static readonly TriedPiece[] Five =
    {
        new() { name = "her keel", coins = 100, timber = 3, standing = 1 },
        new() { name = "her ribs", coins = 120, timber = 3, standing = 2 },
        new() { name = "her planking", coins = 140, timber = 2, resin = 6, standing = 3 },
        new() { name = "her mast and yard", coins = 120, timber = 2, standing = 4 },
        new() { name = "her sails", coins = 120, sailcloth = 9, standing = 5 },
    };
}

public sealed class WayRules
{
    public string name;
    public EveningRules rules = Played;
    public TriedThing[] things = Array.Empty<TriedThing>();
    public TriedPiece[] pieces = TriedPiece.Whole(ShipPrice.Default);
    public bool yardKeeps, slowRaft, nearVillage, notTheirOwn, game, inPieces, soldForTheRaft, villageBuilds, saltless, cityCalls, backForThePiece;
    public int jobsAWork;
    public TownWay towns;
    public int homeAsksAStanding, homeStandingMost = 4, runShareMilli;

    public int CoinsInAll => pieces.Sum(p => p.coins);

    static readonly string[] NoRuleYet = { "raise", "hunt", "weather" };
    static readonly AskPace LongerRace = new() { raceTimes = 2f };
    static readonly EveningRules Played = new() { shipOnly = true };
    static readonly EveningRules FirstMends = new() { shipOnly = true, stormsStopTheHurry = true, notOffered = NoRuleYet, withinReach = true, pace = LongerRace };
    static readonly EveningRules TradeShip = new() { shipOnly = true, homeLane = true };
    static readonly TriedThing[] AllThings = { TriedThing.WovenSail, TriedThing.Rack, TriedThing.Shelter, TriedThing.Leeboard };

    static readonly EveningRules Capped = new() { shipOnly = true, marketCapsPay = true };

    static readonly EveningRules FiveGold = new() { shipOnly = true, marketCapsPay = true, price = new ShipPrice { coins = 500 } };

    static readonly ShipPrice Yardless = new() { coins = 0, timber = 0, resin = 0, sails = 0, standing = 0, shares = Array.Empty<PieceShare>() };

    static readonly ShipPrice HullOnly = new() { coins = 360, timber = 8, resin = 6, sails = 0, standing = 3, shares = ShipPieces.Five.Take(3).ToArray() };

    static WayRules FromTowns(string name, ShipPrice atTheYard, TownWay towns) => new() { name = name, game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = new EveningRules { shipOnly = true, marketCapsPay = true, price = atTheYard }, towns = towns };

    static WayRules WithTheNearVillage(WayRules r)
    {
        r.nearVillage = true;
        return r;
    }

    static WayRules GoingBack(WayRules r)
    {
        r.backForThePiece = true;
        return r;
    }

    static WayRules TheGames(string name, ShipPrice price, TownWay towns)
    {
        towns.coins = price.partCoins;
        return FromTowns(name, price, towns);
    }

    static readonly TriedThing[] RackAndShelter = { TriedThing.Rack, TriedThing.Shelter };

    public static readonly WayRules AsBuilt = new() { name = "as built" };

    public static readonly WayRules[] Tried =
    {
        AsBuilt,
        new() { name = "the raft as slow as the first study had her", slowRaft = true },
        new() { name = "the first study's mends (storms stop the hurry, no undoable asks)", rules = FirstMends },
        new() { name = "the loom's woven sail", things = new[] { TriedThing.WovenSail } },
        new() { name = "a steering oar", things = new[] { TriedThing.SteeringOar } },
        new() { name = "a leeboard", things = new[] { TriedThing.Leeboard } },
        new() { name = "a shelter", things = new[] { TriedThing.Shelter } },
        new() { name = "a cargo rack", things = new[] { TriedThing.Rack } },
        new() { name = "sail, rack, shelter and leeboard", things = AllThings },
        new() { name = "the yard sells her timber, resin and cloth", yardKeeps = true },
        new() { name = "the ship in five pieces", pieces = TriedPiece.Five },
        new() { name = "work at home counts at the city", homeAsksAStanding = 2 },
        new() { name = "a cargo run to the city, half the crew's", runShareMilli = 500 },
        new() { name = "a trade ship calls at the village", rules = TradeShip },
        new() { name = "rack and shelter, and the ship in five pieces of the crew's own timber", things = RackAndShelter, pieces = TriedPiece.Five },
        new() { name = "the yard sells her goods, and the ship in five pieces", yardKeeps = true, pieces = TriedPiece.Five },
        new() { name = "that, with rack and shelter", yardKeeps = true, pieces = TriedPiece.Five, things = RackAndShelter },
        new() { name = "that, with the first study's mends and the cargo run", yardKeeps = true, pieces = TriedPiece.Five, things = RackAndShelter, rules = FirstMends, runShareMilli = 500 },
        new() { name = "no one asks for what their own market sells", notTheirOwn = true },
        new() { name = "the yard sells her goods, five pieces, rack and shelter, and no one asks for what their own market sells", notTheirOwn = true, yardKeeps = true, pieces = TriedPiece.Five, things = RackAndShelter },
        new() { name = "the game: the yard sells (#1654)", game = true },
        new() { name = "and the five pieces (#1655)", game = true, inPieces = true },
        new() { name = "and the rack and shelter (#1656)", game = true, inPieces = true, soldForTheRaft = true },
        new() { name = "and a fetch pays what the market charges (#1658): all five", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = Capped },
        new() { name = "all five, and the village raises its own works with goods its board asks for", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = Capped, villageBuilds = true },
        new() { name = "that, and the smokehouse wants no salt", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = Capped, villageBuilds = true, saltless = true },
        new() { name = "all five, and a parcel for the city hangs at home every day", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = Capped, cityCalls = true },
        new() { name = "all five, with both", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = Capped, villageBuilds = true, saltless = true, cityCalls = true },
        new() { name = "all five, and two jobs at home count once at the city", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = Capped, homeAsksAStanding = 2 },
        new() { name = "all five, the village's works without salt, and two jobs at home count once at the city", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = Capped, villageBuilds = true, saltless = true, homeAsksAStanding = 2 },
        new() { name = "all five, and every five jobs for the village raise its next work", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = Capped, jobsAWork = 5 },
        new() { name = "all five, and a crew that can pay for the next piece goes back to the yard", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = Capped, backForThePiece = true },
        new() { name = "all five, the ship at 5 gold, not 6", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = FiveGold },
        new() { name = "all five, the village's works by jobs, and back for the next piece", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = Capped, jobsAWork = 5, backForThePiece = true },
        FromTowns("the same price at the city only, five shares", Yardless, new TownWay { parts = 5, coins = 153, alikeCount = true, cityOnly = true, cityMakesItsOwn = false }),
        FromTowns("any town's part counts: five, two alike or not", Yardless, new TownWay { parts = 5, coins = 153, alikeCount = true }),
        FromTowns("the same, and crews that sail on for a part", Yardless, new TownWay { parts = 5, coins = 153, alikeCount = true, seeks = true }),
        FromTowns("each town's own part: four of nine", Yardless, new TownWay { parts = 4, coins = 191 }),
        FromTowns("the same, and crews that sail on for a part", Yardless, new TownWay { parts = 4, coins = 191, seeks = true }),
        FromTowns("the hull at the yard, four different parts only from elsewhere", HullOnly, new TownWay { parts = 4, coins = 68, plain = false, cityMakesItsOwn = false, standingBefore = 3, seeks = true }),
        FromTowns("the hull at the yard, plain parts too, at half as much again", HullOnly, new TownWay { parts = 4, coins = 68, plainMilli = 1500, standingBefore = 3 }),
        FromTowns("the same, and crews that sail on for a part", HullOnly, new TownWay { parts = 4, coins = 68, plainMilli = 1500, standingBefore = 3, seeks = true }),
        TheGames("the game's: the keel at the yard, then her pieces there or any town's part", new ShipPrice { fromTowns = true }, new TownWay { game = true }),
        TheGames("the same, and crews that sail on for a part", new ShipPrice { fromTowns = true }, new TownWay { game = true, seeks = true }),
        TheGames("the game's, two alike not counted", new ShipPrice { fromTowns = true, twoAlikeCount = false }, new TownWay { game = true }),
        TheGames("the same, and crews that sail on for a part", new ShipPrice { fromTowns = true, twoAlikeCount = false }, new TownWay { game = true, seeks = true }),
        TheGames("the game's, a town's part at 190", new ShipPrice { fromTowns = true, partCoins = 190 }, new TownWay { game = true }),
        TheGames("the game's, a town's part at 130", new ShipPrice { fromTowns = true, partCoins = 130 }, new TownWay { game = true }),
        new() { name = "all five, with the near village in the sea (D61)", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = Capped, nearVillage = true },
        WithTheNearVillage(TheGames("the game's, with the near village in the sea", new ShipPrice { fromTowns = true }, new TownWay { game = true })),
        WithTheNearVillage(TheGames("the same, and crews that sail on for a part", new ShipPrice { fromTowns = true }, new TownWay { game = true, seeks = true })),
        TheGames("the game's at 130, and crews that sail on for a part", new ShipPrice { fromTowns = true, partCoins = 130 }, new TownWay { game = true, seeks = true }),
        TheGames("the game's at 100", new ShipPrice { fromTowns = true, partCoins = 100 }, new TownWay { game = true }),
        TheGames("the game's at 100, and crews that sail on for a part", new ShipPrice { fromTowns = true, partCoins = 100 }, new TownWay { game = true, seeks = true }),
        TheGames("the game's, no job wanted first", new ShipPrice { fromTowns = true, partStanding = 0 }, new TownWay { game = true }),
        TheGames("the same, and crews that sail on for a part", new ShipPrice { fromTowns = true, partStanding = 0 }, new TownWay { game = true, seeks = true }),
        GoingBack(TheGames("the game's, and a crew that can pay for the next piece goes back to the yard", new ShipPrice { fromTowns = true }, new TownWay { game = true })),
    };
}
