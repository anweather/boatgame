using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Why a crew stops at a farmstead, a hamlet or a small village, worked out once from the world and never rolled (D2): what they make and sell, what they lack and would pay for, what they know (the way to the nearest island and how to tell it, a danger on one near by, or where the ship's timber, resin or sailcloth is made: all three true of that world), and the one thing there is to find.
public sealed class HomesReason
{
    public (string name, string shown) good;
    public string lacks, knows, find;
    public HomesKnows kind;

    public string Told => $"sells {good.name}; lacks {lacks}; knows: {knows}; to find: {find}";

    static readonly Dictionary<string, (string name, string shown)[]> goods = new()
    {
        ["bone"] = new[] { ("smoked eel", "fish"), ("baleen combs", "combs"), ("goose-fat candles", "lamps"), ("rye loaves", "loaves"), ("skin buckets", "casks"), ("eel-skin rope", "ropes"), ("hand drums", "drums") },
        ["chalk"] = new[] { ("cheese", "loaves"), ("spun wool", "cloth"), ("cider", "casks"), ("sheepskins", "cloth"), ("tallow candles", "lamps"), ("flint knives", "teeth") },
        ["hulks"] = new[] { ("caulking tar", "casks"), ("old nails", "teeth"), ("patched sailcloth", "cloth"), ("dried cod", "fish"), ("mended blocks", "combs"), ("rope", "ropes") },
    };

    static readonly Dictionary<string, string[]> finds = new()
    {
        ["bone"] = new[] { "a whale's ear bone behind the last house, painted with a red ring: hold it to your ear in the wind", "a whale's ear bone set where nobody walks, for one who did not come home", "a whale's ear bone with a chart of the near islands scratched on it" },
        ["chalk"] = new[] { "a flint with a hole through it, hung where the wind takes it", "a small white horse cut in the turf behind the last house", "a sheep's bell with another island's mark" },
        ["hulks"] = new[] { "a ship's name board, face down for a step", "a figurehead's hand nailed over a door, a ring on it", "a bottle walled in by the hearth stack, with a bearing in it" },
    };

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

    public static HomesReason Of(HomesLaid laid) => Of(laid.home, laid.hand.People);

    public static HomesReason Of(IslandHome home, string people)
    {
        int seed = home.Seed;
        var biome = home.island.recipe.biome;
        var (placed, sites) = IslandHomes.World(home.worldSeed);
        var at = home.island.centre;
        var near = placed.Where(p => p.key != home.island.key).OrderBy(p => World.Distance(p.centre, at)).ToList();
        string Name(PlacedIsland p) => sites.NameOf(p.key);
        T Pick<T>(IReadOnlyList<T> of, int k) => of[HomesHands.Pick(seed, k, 9951, of.Count)];
        var r = new HomesReason { good = Pick(goods[people], 1), find = Pick(finds[people], 2) };
        r.lacks = Pick(wanted.Where(w => !biome.goods.Contains(w)).ToArray(), 3);
        r.kind = (HomesKnows)HomesHands.Pick(seed, 4, 9951, 3);
        var hunted = near.Take(14).FirstOrDefault(p => p.recipe.biome.hunts.Length > 0);
        if (r.kind == HomesKnows.Danger && hunted == null) r.kind = HomesKnows.Way;
        if (r.kind == HomesKnows.Part)
        {
            var (part, says) = Pick(parts, 5);
            var made = near.First(p => p.recipe.biome.goods.Contains(part));
            r.knows = $"{says} on {Name(made)}, {Far(at, made.centre)}";
        }
        else if (r.kind == HomesKnows.Danger) r.knows = $"never sleep ashore on {Name(hunted)}, {Far(at, hunted.centre)}: the {hunted.recipe.biome.hunts[0]} is there";
        else
        {
            var to = near.First();
            var sign = to.recipe.biome.signs.Length > 0 ? to.recipe.biome.signs[0] : to.recipe.biome.low.name;
            r.knows = $"{Name(to)} lies {Far(at, to.centre)}; you know it by {sign}";
        }
        return r;
    }
}

public enum HomesKnows { Way, Danger, Part }
