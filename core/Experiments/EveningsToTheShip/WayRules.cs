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
    public bool yardKeeps, slowRaft, notTheirOwn, game, inPieces, soldForTheRaft, villageBuilds, saltless, cityCalls, backForThePiece, playsOn, tales, halfWay, curious, everyOther, greedyHeeds, gift, trust;
    public int jobsAWork, bringsWorth, bringsStanding, tallyMilli, tallyMost = 200, tallyStanding, giftFirst = VillageGift.BeforeTheKeel, giftNext = VillageGift.BetweenPieces, giftEach = VillageGift.FromEach, giftMost = VillageGift.Most, heardKm = 1000, goesHomeMinutes = 100000;
    public int homeAsksAStanding, homeStandingMost = 4, runShareMilli;

    public int CoinsInAll => pieces.Sum(p => p.coins);

    static readonly EveningRules Played = new() { shipOnly = true, marketCapsPay = false };
    static readonly EveningRules FirstMends = Played;
    static readonly EveningRules TradeShip = new() { shipOnly = true, marketCapsPay = false, homeLane = true };
    static readonly TriedThing[] AllThings = { TriedThing.WovenSail, TriedThing.Rack, TriedThing.Shelter, TriedThing.Leeboard };

    static readonly EveningRules Capped = new() { shipOnly = true, marketCapsPay = true };

    static EveningRules At(int coins) => new() { shipOnly = true, marketCapsPay = true, price = new ShipPrice { coins = coins } };

    static readonly EveningRules FiveGold = At(500);

    static readonly TriedThing[] RackAndShelter = { TriedThing.Rack, TriedThing.Shelter };

    public static readonly WayRules AsBuilt = new() { name = "as built" };

    public static readonly WayRules[] Tried =
    {
        AsBuilt,
        new() { name = "the raft as slow as the first study had her", slowRaft = true },
        new() { name = "the first study's mends (in the game since #1640 to #1643, so as built)", rules = FirstMends },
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
        new() { name = "all five, the ship at 8 gold", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = At(800) },
        new() { name = "all five, the ship at 10 gold", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = At(1000) },
        new() { name = "all five, the ship at 12 gold", game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = At(1200) },
    };
}
