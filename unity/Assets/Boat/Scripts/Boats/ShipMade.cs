using System;
using System.Collections.Generic;
using UnityEngine;

// The ship made as a home (task #1655's ship, brief 93): the same ship as ShipPlan's, drawn again as a place a crew lives in, beside the plain look (ShipParts, ShipLook) and shown in its place by the flag -ship-made. A dress (ShipDress) says which ship it is: her age (new from the yard, lived in after her voyages, the night before the last voyage), how far she is built on the slip, her name, whose berth is whose, the keepsakes she carries from the cities she has called at (each kind of city names its own, CityKind.keepsake), whether her sails are set and how her yards are braced. From a dress it hands out building kit recipes in the hull's frame, one for each thing that moves or goes by itself (the hull and all that stands on it, what lies in her rooms, the wheel, the stays by the masts that hold them, each mast, its pennant, yards and sails); played, she leaves out what the game itself puts aboard (the peg, the chart on its lectern, the charm board, her anchor). Nothing here moves a deck, a door, a handle, a rail or a number she sails by: every place is asked of ShipPlan and ShipParts, and ShipMadeTests hold it.
public enum ShipAge { New, LivedIn, LastNight }

public enum ShipStage { Keel, Ribs, Planks, DeckAndMasts, SailsAndName }

public readonly struct CrewBerth
{
    public readonly string who, blanket;
    public readonly int bed;
    public readonly bool high;

    public CrewBerth(string who, int bed, bool high, string blanket)
    {
        this.who = who;
        this.bed = bed;
        this.high = high;
        this.blanket = blanket;
    }
}

public readonly struct ShipKeepsake
{
    public readonly string gift, what, where;
    public readonly Vector3 at;

    public ShipKeepsake(string gift, string what, string where, Vector3 at)
    {
        this.gift = gift;
        this.what = what;
        this.where = where;
        this.at = at;
    }
}

public sealed class ShipDress
{
    public ShipAge age = ShipAge.LivedIn;
    public ShipStage stage = ShipStage.SailsAndName;
    public string name = "GREYLAG";
    public CrewBerth[] berths = ShipMade.Berths;
    public string[] keepsakes = Array.ConvertAll(ShipMade.Keepsakes, k => k.gift);
    public bool sailsSet = true, oarsDrawn = true, oarsOut, hammocksSlung, played;
    public float braced;
    public bool onSlip, unlaid, wedge;
    public int done, more, only = -1, greyed;

    public bool InsideSeen => stage < ShipStage.DeckAndMasts;

    public bool Has(string gift) => age != ShipAge.New && Array.IndexOf(keepsakes, gift) >= 0;

    public bool Built(ShipStage by) => stage >= by;

    public bool Worn => age != ShipAge.New;
}

public sealed class ShipMadePiece
{
    public readonly string name;
    public readonly KitRecipe recipe;
    public readonly int mast;
    public readonly bool turns, sail;
    public bool flies;
    public int[] heldBy = Array.Empty<int>();

    public ShipMadePiece(string name, KitRecipe recipe, int mast = -1, bool turns = false, bool sail = false)
    {
        this.name = name;
        this.recipe = recipe;
        this.mast = mast;
        this.turns = turns;
        this.sail = sail;
    }

    public int Triangles(bool within)
    {
        int n = 0;
        foreach (var g in recipe.grown)
            if (g.within == within) n += g.triangles.Count / 3;
        return n;
    }
}

public static class ShipMade
{
    public const string Flag = "-ship-made", WheelPiece = "wheel", RoomsPiece = "rooms", HullPiece = "hull";
    public const int OutsideMost = 60500, InsideMost = 40000, SlungHammocks = 8, Souls = 24;
    public const float RackInboard = 0.1f;

    public static Vector3 OarRacked(int i) => ShipOars.ShippedAt(i) + Vector3.left * (Mathf.Sign(ShipOars.Ports[i].x) * RackInboard);

    public static readonly CrewBerth[] Berths =
    {
        new("the one who steers", 0, false, CityLooks.Woad),
        new("the one who fishes", 0, true, CityLooks.Russet),
        new("the one who grows things", 1, false, CityLooks.Herb),
        new("the one who carves", 1, true, CityLooks.OldSail),
    };

    public static readonly ShipKeepsake[] Keepsakes =
    {
        new("bells", "a flock's bells on a wool cord, that ring as she rolls", "over the cabin's door", new Vector3(0f, ShipPlan.MainDeck + 2.12f, ShipPlan.Forecastle - 0.12f)),
        new("fireglass", "a lamp of red fire-glass, lit from the mountain", "over the galley", new Vector3(-1.55f, ShipPlan.LowerDeck + 1.72f, -7.35f)),
        new("saltlamp", "a block of pink salt with a flame in it", "on the great table", new Vector3(0f, ShipPlan.MainDeck + 0.75f, -11.95f)),
        new("ribs", "two ribs of a whale, stood as an arch", "round the stern room's door", new Vector3(0f, ShipPlan.MainDeck, ShipPlan.Break + 0.1f)),
        new("scale", "a scale the giant shed", "on the wheel deck's rail, facing the main deck", new Vector3(0f, ShipPlan.WheelDeck + 0.42f, ShipPlan.Break + 0.1f)),
        new("floats", "a net of floats, dyed with bark", "along the starboard bulwark", new Vector3(3.2f, ShipPlan.MainDeck + 0.95f, -2.6f)),
        new("grownlamp", "a lamp that grows", "from a beam of the lower deck, and one in the cabin", new Vector3(0.95f, ShipPlan.LowerDeck + 1.72f, 1.2f)),
        new("bird", "a white bird of feathers and eggshell that turns with the wind", "under the crow's nest", new Vector3(0f, ShipPlan.NestFloor - 0.2f, ShipPlan.MastForward - ShipPlan.NestRadius)),
        new("knot", "a knot as big as a head, tied by the street that is a ship", "on the main mast, at the height of the eyes", new Vector3(0f, ShipPlan.MainDeck + 1.5f, ShipPlan.MastForward - 0.36f)),
    };

    static bool? on;

    public static bool On
    {
        get => on ??= CommandLine.Has(Flag);
        set => on = value;
    }

    public static float Lerp3(float a, float b, float t) => a + (b - a) * t * t * (3f - 2f * t);

    public static List<ShipMadePiece> Pieces(ShipDress d)
    {
        if (d.onSlip) return SlipShip.Pieces(d);
        var all = new List<ShipMadePiece>();
        var hull = new ShipWright("the ship's hull");
        ShipMadeHull.Lay(hull, d);
        if (d.Built(ShipStage.DeckAndMasts))
        {
            ShipMadeDecks.Lay(hull, d);
            ShipMadeRig.Pole(hull);
        }
        ShipMadeRooms.Doorways(hull.r);
        all.Add(new ShipMadePiece(HullPiece, hull.r));
        if (!d.Built(ShipStage.DeckAndMasts)) return all;
        var rooms = new ShipWright("the ship's rooms") { Within = true };
        ShipMadeRooms.Lay(rooms, d);
        ShipMadeRooms.Doorways(rooms.r);
        all.Add(new ShipMadePiece(RoomsPiece, rooms.r));
        var wheel = new ShipWright("the ship's wheel");
        ShipMadeDecks.Wheel(wheel);
        all.Add(new ShipMadePiece(WheelPiece, wheel.r));
        foreach (var (name, heldBy, lay) in ShipMadeRig.Stays())
        {
            var stay = new ShipWright(name);
            lay(stay);
            all.Add(new ShipMadePiece(name, stay.r) { heldBy = heldBy });
        }
        foreach (var m in ShipPlan.Masts)
        {
            var pennant = new ShipWright($"the {m.name}'s pennant");
            ShipMadeRig.Pennant(pennant, m);
            all.Add(new ShipMadePiece($"pennant {m.index}", pennant.r, m.index) { flies = true });
            var mast = new ShipWright($"the {m.name}");
            ShipMadeRig.Standing(mast, d, m);
            all.Add(new ShipMadePiece($"mast {m.index}", mast.r, m.index));
            var yards = new ShipWright($"the {m.name}'s yards");
            ShipMadeRig.Yards(yards, d, m);
            all.Add(new ShipMadePiece($"yards {m.index}", yards.r, m.index, true));
            if (!d.Built(ShipStage.SailsAndName)) continue;
            var sails = new ShipWright($"the {m.name}'s sails");
            if (d.sailsSet) ShipMadeRig.Set(sails, d, m);
            else ShipMadeRig.Furled(sails, d, m);
            all.Add(new ShipMadePiece($"sails {m.index}", sails.r, m.index, true, true));
        }
        return all;
    }
}
