using System.Collections.Generic;
using UnityEngine;

// What a city's planner asks of the living land (#1807), as it asks of the streams: how good the ground is for fields and gardens, how dear a way is through a wood and past an old tree's roots, where the beasts have trodden, which great tree a square is made under; where the water's dirt stays and no great tree stands near enough, the best oak of the wood by the market, spared when it was cut (Spared). With no living land before the city every answer is the one that changes nothing, and there are no trees.
public sealed class LivingAsked
{
    public const float Roots = 4.6f, SquareRound = 9.5f, SeenByAWay = 13f, OffAPlace = 48f, WalkToIt = 420f, StandsOff = 2.6f, FlatEnough = 0.16f, ThroughAWood = 1.15f, ThroughScrub = 1.1f, ByATree = 0.72f, OnTheRoots = 14f, Followed = 0.66f, NoWorse = 1.07f, NoSteeper = 0.02f, TrackHalf = 3.2f, WoodToClear = 0.45f, SparedSize = 1.7f, SparedOff = 85f, SparedFlat = 0.12f;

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
            if (far < least && BearsASquare(d, t.at)) (least, best) = (far, t);
        }
        return best ?? (living is { Washed: true } ? Spared(d) : null);
    }

    static bool BearsASquare(Districts d, Vector2 p, float off = OffAPlace)
    {
        if (d.read.town != null || d.read.slope[p] > FlatEnough || !d.read.Dry(p) || d.read.toStream[p] < SquareRound + 2f) return false;
        return (p - d.market).magnitude >= off && (p - d.great).magnitude >= off && (p - d.quay).magnitude >= off && (p - d.works).magnitude >= off;
    }

    GreatTree Spared(Districts d)
    {
        var land = living.Land;
        int best = -1;
        float most = 0f;
        for (int c = 0; c < living.grows.Length; c++)
        {
            if (living.grows[c] != Grows.Wood || d.fromMarket.v[c] >= WalkToIt || d.read.slope.v[c] > SparedFlat) continue;
            float worth = 1f + living.WoodWorth(c) - d.fromMarket.v[c] / WalkToIt;
            if (worth > most && BearsASquare(d, land.At(c), SparedOff) && !living.Fresh(land.At(c))) (most, best) = (worth, c);
        }
        if (best < 0) return null;
        var spared = living.Oak(land.At(best), SparedSize, "the tallest of the wood the city was cut from, spared by those who cut it");
        trees.Add(spared);
        return spared;
    }

    public static Vector2 UnderIt(GreatTree t, Vector2 from) => t.at + (from - t.at).normalized * (Roots + StandsOff);

    public static WayRecipe WayTo(GreatTree t) => new() { name = "Oak Street", why = "from the market to the great oak, older than the city: " + t.why };
}
