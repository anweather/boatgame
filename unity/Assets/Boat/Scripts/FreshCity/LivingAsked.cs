using System.Collections.Generic;
using UnityEngine;

// What a city's planner asks of the living land (#1807), as it asks of the streams: how good the ground is for fields and gardens, how dear a way is through a wood and past an old tree's roots, where the beasts have trodden, which great tree a square is made under. With no living land before the city every answer is the one that changes nothing, and there are no trees.
public sealed class LivingAsked
{
    public const float Roots = 4.6f, SquareRound = 9.5f, SeenByAWay = 13f, OffAPlace = 48f, WalkToIt = 420f, StandsOff = 2.6f, FlatEnough = 0.16f, ThroughAWood = 1.15f, ThroughScrub = 1.1f, ByATree = 0.72f, OnTheRoots = 14f, Followed = 0.66f, NoWorse = 1.07f, NoSteeper = 0.02f, TrackHalf = 3.2f, WoodToClear = 0.45f;

    public readonly LivingLand living;
    public readonly List<GreatTree> trees = new();
    readonly bool[] trod;

    public LivingAsked(LivingLand living)
    {
        this.living = living;
        if (living == null) return;
        trees = living.trees;
        trod = new bool[living.grows.Length];
        foreach (var t in living.beasts.tracks)
            foreach (var p in FreshLines.Even(t.line, 2f))
                for (int k = 0; k < 9; k++) trod[living.Land.CellOf(p + new Vector2(k % 3 - 1, k / 3 - 1) * TrackHalf)] = true;
    }

    public bool Any => living != null;

    public bool Trod(int c) => trod != null && trod[c];

    public bool OnRoots(Vector2 p, float past = 0f)
    {
        foreach (var t in trees)
            if ((t.at - p).sqrMagnitude < (Roots + past) * (Roots + past)) return true;
        return false;
    }

    public bool Roofed(SquareOblong box)
    {
        foreach (var t in trees)
            if (box.Off(t.at) < Roots) return true;
        return false;
    }

    public void Marsh(LandField flood)
    {
        if (living == null) return;
        for (int c = 0; c < flood.v.Length; c++)
            if (living.grows[c] == Grows.Reed) flood.v[c] = 1f;
    }

    public float Soil(int c) => living == null ? 1f : living.grows[c] switch { Grows.Meadow => 1f, Grows.Scrub => 0.7f, Grows.Wood => WoodToClear, _ => 0f };

    public float Through(Vector2 p, int c)
    {
        if (living == null) return 1f;
        float by = living.grows[c] switch { Grows.Wood => ThroughAWood, Grows.Scrub => ThroughScrub, _ => 1f };
        foreach (var t in trees)
            if ((t.at - p).magnitude is var off && off < SeenByAWay) by *= off < Roots + 2f ? OnTheRoots : ByATree;
        return by;
    }

    public GreatTree SquareUnder(Districts d)
    {
        GreatTree best = null;
        float least = WalkToIt;
        foreach (var t in trees)
        {
            float far = d.fromMarket[t.at];
            if (far >= least || d.read.town != null || d.read.slope[t.at] > FlatEnough || !d.read.Dry(t.at) || d.read.toStream[t.at] < SquareRound + 2f) continue;
            if ((t.at - d.market).magnitude < OffAPlace || (t.at - d.great).magnitude < OffAPlace || (t.at - d.quay).magnitude < OffAPlace || (t.at - d.works).magnitude < OffAPlace) continue;
            (least, best) = (far, t);
        }
        return best;
    }

    public static Vector2 UnderIt(GreatTree t, Vector2 from) => t.at + (from - t.at).normalized * (Roots + StandsOff);

    public static WayRecipe WayTo(GreatTree t) => new() { name = "Oak Street", why = "from the market to the great oak, older than the city: " + t.why };
}
