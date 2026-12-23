using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Why a crew stops at a farmstead, a hamlet or a small village, worked out once from the world and never rolled (D2): what they make and sell, what they lack and would pay for, what they know (the way to the nearest island and how to tell it, a danger on one near by, or where the ship's timber, resin or sailcloth is made: all three true of that world), and the one thing there is to find. What they know is also put as they would say it aloud, in two short sentences and no number (said).
public sealed class HomesReason
{
    public (string name, string shown) good;
    public string lacks, knows, find, said;
    public HomesKnows kind;

    public string Told => $"sells {good.name}; lacks {lacks}; knows: {knows}; to find: {find}";

    static readonly string[] wanted = { "salt", "timber", "flax", "resin", "grain", "coconut", "wool" };
    static readonly (string good, string says)[] parts = { ("timber", "the ship's timber is felled"), ("resin", "the resin for the ship's seams is boiled"), ("flax", "flax for the ship's sails is grown"), ("wool", "the wool sails are woven") };
    static readonly string[] points = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };

    public static string Toward(Vector2 from, Vector2 to)
    {
        var d = World.Offset(from, to);
        return points[Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 360f) / 45f) % 8];
    }

    static string Far(Vector2 from, Vector2 to)
    {
        float km = World.Distance(from, to) / 1000f;
        return $"{Mathf.Max(1, Mathf.RoundToInt(km))} km {Toward(from, to)}";
    }

    public static HomesReason Of(HomesLaid laid) => Of(laid.home, laid.hand);

    public static HomesReason Of(IslandHome home, HomesHand hand)
    {
        int seed = home.Seed;
        var biome = home.island.recipe.biome;
        var (placed, sites) = IslandHomes.World(home.worldSeed);
        var at = home.island.centre;
        var near = placed.Where(p => p.key != home.island.key).OrderBy(p => World.Distance(p.centre, at)).ToList();
        string Name(PlacedIsland p) => sites.NameOf(p.key);
        static string The(PlacedIsland p) => p.recipe.biome.hunts[0].StartsWith("the ") ? p.recipe.biome.hunts[0] : "the " + p.recipe.biome.hunts[0];
        T Pick<T>(IReadOnlyList<T> of, int k) => of[HomesHands.Pick(seed, k, 9951, of.Count)];
        var r = new HomesReason { good = Pick(hand.Goods, 1), find = Pick(hand.Finds, 2) };
        r.lacks = Pick(wanted.Where(w => !biome.goods.Contains(w) && !r.good.name.Contains(w)).ToArray(), 3);
        r.kind = (HomesKnows)HomesHands.Pick(seed, 4, 9951, 3);
        var hunted = near.Take(14).FirstOrDefault(p => p.recipe.biome.hunts.Length > 0);
        if (r.kind == HomesKnows.Danger && hunted == null) r.kind = HomesKnows.Way;
        if (r.kind == HomesKnows.Part)
        {
            var (part, says) = Pick(parts, 5);
            var made = near.First(p => p.recipe.biome.goods.Contains(part));
            r.knows = $"{says} on {Name(made)}, {Far(at, made.centre)}";
            r.said = $"{char.ToUpperInvariant(says[0])}{says.Substring(1)} on {Name(made)}. That is {Toward(at, made.centre)} of here.";
        }
        else if (r.kind == HomesKnows.Danger)
        {
            r.knows = $"never sleep ashore on {Name(hunted)}, {Far(at, hunted.centre)}: {The(hunted)} is there";
            r.said = $"Never sleep ashore on {Name(hunted)}, {Toward(at, hunted.centre)} of here. {char.ToUpperInvariant(The(hunted)[0])}{The(hunted).Substring(1)} is there.";
        }
        else
        {
            var to = near.First();
            var sign = to.recipe.biome.signs.Length > 0 ? to.recipe.biome.signs[0] : to.recipe.biome.low.name;
            r.knows = $"{Name(to)} lies {Far(at, to.centre)}; you know it by {sign}";
            r.said = $"{Name(to)} lies {Toward(at, to.centre)} of here. You know it by {sign}.";
        }
        return r;
    }
}

public enum HomesKnows { Way, Danger, Part }
