using System;
using System.Collections.Generic;
using UnityEngine;
using static CapCraft;

// The one thing in a cap town's home that is only that household's, by its name in CapHouseholds (owns), on a stone or on the wall. What each looks like: CapOwnSeaThings, CapOwnTradeThings and CapOwnHomeThings.
public static class CapOwnThings
{
    internal static readonly Vector3 OnPlinth = V(0f, 0.42f, 0.26f);

    internal static void Plinth(CapCraft c, float high) => CapGrowth.Boulder(c.g, V(0f, high * 0.35f, 0.26f), V(0.17f, high * 0.65f, 0.16f), 15f, c.number, Tuff);

    static readonly Dictionary<string, Action<CapCraft>> owns = new()
    {
        ["a ship's bell"] = CapOwnSeaThings.ShipsBell,
        ["a rope ladder to nowhere"] = CapOwnSeaThings.LadderToNowhere,
        ["a boat no longer than a hand"] = CapOwnSeaThings.HandBoat,
        ["a row of worn scrapers"] = CapOwnTradeThings.WornScrapers,
        ["a knot nobody can undo"] = CapOwnSeaThings.Knot,
        ["a purple hand on the wall"] = CapOwnTradeThings.PurpleHand,
        ["a stone with a hole"] = CapOwnSeaThings.HoledStone,
        ["a jar of black spores"] = CapOwnTradeThings.SporeJar,
        ["a puffball with a face"] = CapOwnHomeThings.FacedPuffball,
        ["a net for catching birds"] = CapOwnTradeThings.BirdNet,
        ["a trap for one small eel"] = CapOwnSeaThings.OneEelTrap,
        ["a stick notched by tides"] = CapOwnSeaThings.TideStick,
        ["a first lantern, gone brown"] = CapOwnTradeThings.FirstLantern,
        ["a pair of long shears"] = CapOwnTradeThings.LongShears,
        ["a rope ladder rolled up"] = CapOwnSeaThings.RolledLadder,
        ["a stuffed eel"] = CapOwnSeaThings.StuffedEel,
        ["glass floats"] = CapOwnSeaThings.GlassFloats,
        ["a carved boat"] = CapOwnSeaThings.CarvedBoat,
        ["a great claw"] = CapOwnSeaThings.GreatClaw,
        ["a pair of scales"] = CapOwnTradeThings.PairOfScales,
        ["a worn millstone"] = CapOwnTradeThings.Millstone,
        ["a mallet on a peg"] = CapOwnTradeThings.Mallet,
        ["a drum"] = CapOwnHomeThings.Drum,
        ["a wall of samples"] = CapOwnTradeThings.Samples,
        ["a coat on a stand"] = CapOwnHomeThings.Coat,
        ["a first cloth"] = CapOwnTradeThings.FirstCloth,
        ["a ring of stones"] = CapOwnHomeThings.StoneRing,
        ["a snail in a box"] = CapOwnHomeThings.BoxedSnail,
        ["a moss garden"] = CapOwnHomeThings.MossGarden,
        ["an iron-bound chest"] = CapOwnTradeThings.IronChest,
        ["a hanging of days"] = CapOwnTradeThings.Days,
        ["a small loom for a child"] = CapOwnTradeThings.ChildsLoom,
        ["a giant's puffball"] = CapOwnHomeThings.GiantPuffball,
        ["a row of small shoes"] = CapOwnHomeThings.SmallShoes,
        ["an empty cradle"] = CapOwnHomeThings.EmptyCradle,
        ["a globe of cap flesh"] = CapOwnTradeThings.FleshGlobe,
        ["a centipede's leg"] = CapOwnTradeThings.CentipedeLeg,
        ["a lamp shaped like a cat"] = CapOwnHomeThings.CatLamp,
        ["a tank with one old eel"] = CapOwnSeaThings.EelTank,
        ["a lantern as tall as a child"] = CapOwnHomeThings.TallLantern,
        ["a loaf like a queen cap"] = CapOwnTradeThings.QueenLoaf,
        ["a blotted screen"] = CapOwnTradeThings.InkBlots,
        ["a purple robe"] = CapOwnHomeThings.PurpleRobe,
        ["a jar of foreign coins"] = CapOwnSeaThings.ForeignCoins,
        ["a root like a man"] = CapOwnHomeThings.RootMan,
        ["a second cup"] = CapOwnHomeThings.SecondCup,
        ["a flag nobody knows"] = CapOwnSeaThings.UnknownFlag,
        ["a smoked glass"] = CapOwnTradeThings.SmokedGlass,
        ["a game half played"] = CapOwnHomeThings.HalfPlayedGame,
        ["a tame beetle's cage"] = CapOwnHomeThings.BeetleCage,
        ["a carved stool"] = CapOwnHomeThings.CarvedStool,
        ["a string of shells"] = CapOwnSeaThings.ShellString,
        ["a hull no longer than a hand"] = CapOwnSeaThings.HandHull,
        ["a barnacle as big as a head"] = CapOwnSeaThings.Barnacle,
        ["a knot board"] = CapOwnSeaThings.KnotBoard,
        ["three small purple hands"] = CapOwnTradeThings.SmallHands,
        ["a standing stone in little"] = CapOwnHomeThings.StandingStone,
        ["a print of every cap"] = CapOwnTradeThings.CapPrints,
        ["a scarecrow's coat"] = CapOwnHomeThings.ScarecrowCoat,
        ["a bottle with a note in it"] = CapOwnSeaThings.NoteBottle,
        ["a trap for a giant"] = CapOwnTradeThings.GiantTrap,
        ["a post notched by the tide"] = CapOwnSeaThings.TidePost,
        ["a street of little lanterns"] = CapOwnHomeThings.LittleLanterns,
        ["a moth on a pin"] = CapOwnHomeThings.PinnedMoth,
    };

    public static CapThing Own(CapHousehold h) => new(h.own, 0.62f, 0.5f, h.own is "a rope ladder to nowhere" or "glass floats" ? 1.8f : 0.95f, owns.TryGetValue(h.own, out var draw) ? draw : CapOwnHomeThings.SpoonRow);
}
