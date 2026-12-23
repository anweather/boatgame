// The rules one crew's way to the ship is played by, beside the evening's own (EveningRules): what the village sells for the raft (each thing's price, what it does to her speed, her hold and how far she dares sail), the ship's price whole or in pieces laid one after another at the city's yard, whether the yard keeps her timber, resin and cloth to sell, whether work at home counts toward standing at the city, and whether the village sends a load to the city's market with the raft; and the mends tried, each one changed rule, then together.
using System;
using System.Collections.Generic;
using System.Linq;

public sealed class RaftThing
{
    public string name;
    public int coins, flax;
    public bool sail, board, oar;
    public float reachKm, holdKg;

    public static readonly RaftThing WovenSail = new() { name = "a woven sail off the village's loom", flax = 12, sail = true };
    public static readonly RaftThing SteeringOar = new() { name = "a steering oar", coins = 30, oar = true };
    public static readonly RaftThing Leeboard = new() { name = "a leeboard", coins = 40, board = true };
    public static readonly RaftThing Rack = new() { name = "a cargo rack", coins = 60, holdKg = 420f };
    public static readonly RaftThing Shelter = new() { name = "a shelter with a water cask", coins = 90, flax = 6, reachKm = 14f };
}

public sealed class ShipPiece
{
    public string name;
    public int coins, timber, resin, sailcloth, standing;

    public int Of(string good) => good == ShipPrice.Timber ? timber : good == ShipPrice.Resin ? resin : good == ShipPrice.Sailcloth ? sailcloth : 0;

    public static ShipPiece[] Whole(ShipPrice p) => new[] { new ShipPiece { name = "the whole ship", coins = p.coins, timber = p.timber, resin = p.resin, sailcloth = p.sails * p.clothASail, standing = p.standing } };

    public static readonly ShipPiece[] Five =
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
    public RaftThing[] things = Array.Empty<RaftThing>();
    public ShipPiece[] pieces = ShipPiece.Whole(ShipPrice.Default);
    public bool yardKeeps, slowRaft, notTheirOwn;
    public int homeAsksAStanding, homeStandingMost = 4, runShareMilli;

    public int CoinsInAll => pieces.Sum(p => p.coins);

    static readonly string[] NoRuleYet = { "raise", "hunt", "weather" };
    static readonly AskPace LongerRace = new() { raceTimes = 2f };
    static readonly EveningRules Played = new() { shipOnly = true };
    static readonly EveningRules FirstMends = new() { shipOnly = true, stormsStopTheHurry = true, notOffered = NoRuleYet, withinReach = true, pace = LongerRace };
    static readonly EveningRules TradeShip = new() { shipOnly = true, homeLane = true };
    static readonly RaftThing[] AllThings = { RaftThing.WovenSail, RaftThing.Rack, RaftThing.Shelter, RaftThing.Leeboard };

    static readonly RaftThing[] RackAndShelter = { RaftThing.Rack, RaftThing.Shelter };

    public static readonly WayRules AsBuilt = new() { name = "as built" };

    public static readonly WayRules[] Tried =
    {
        AsBuilt,
        new() { name = "the raft as slow as the first study had her", slowRaft = true },
        new() { name = "the first study's mends (storms stop the hurry, no undoable asks)", rules = FirstMends },
        new() { name = "the loom's woven sail", things = new[] { RaftThing.WovenSail } },
        new() { name = "a steering oar", things = new[] { RaftThing.SteeringOar } },
        new() { name = "a leeboard", things = new[] { RaftThing.Leeboard } },
        new() { name = "a shelter", things = new[] { RaftThing.Shelter } },
        new() { name = "a cargo rack", things = new[] { RaftThing.Rack } },
        new() { name = "sail, rack, shelter and leeboard", things = AllThings },
        new() { name = "the yard sells her timber, resin and cloth", yardKeeps = true },
        new() { name = "the ship in five pieces", pieces = ShipPiece.Five },
        new() { name = "work at home counts at the city", homeAsksAStanding = 2 },
        new() { name = "a cargo run to the city, half the crew's", runShareMilli = 500 },
        new() { name = "a trade ship calls at the village", rules = TradeShip },
        new() { name = "rack and shelter, and the ship in five pieces of the crew's own timber", things = RackAndShelter, pieces = ShipPiece.Five },
        new() { name = "the yard sells her goods, and the ship in five pieces", yardKeeps = true, pieces = ShipPiece.Five },
        new() { name = "that, with rack and shelter", yardKeeps = true, pieces = ShipPiece.Five, things = RackAndShelter },
        new() { name = "that, with the first study's mends and the cargo run", yardKeeps = true, pieces = ShipPiece.Five, things = RackAndShelter, rules = FirstMends, runShareMilli = 500 },
        new() { name = "no one asks for what their own market sells", notTheirOwn = true },
        new() { name = "the yard sells her goods, five pieces, rack and shelter, and no one asks for what their own market sells", notTheirOwn = true, yardKeeps = true, pieces = ShipPiece.Five, things = RackAndShelter },
    };
}
