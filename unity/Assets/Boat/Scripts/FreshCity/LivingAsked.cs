using System.Collections.Generic;
using UnityEngine;

// What a city's planner asks of the living land (#1807), as it asks of the streams: how good the ground is for fields and gardens, how dear a way is through a wood and past an old tree's roots, where the beasts have trodden, which great tree a square is made under; where the water's dirt stays and no great tree stands near enough, the best oak of the wood by the market, spared when it was cut (Spared). With no living land before the city every answer is the one that changes nothing, and there are no trees.
public sealed class LivingAsked
{
    public const float Roots = 4.6f, SquareRound = 9.5f, SeenByAWay = 13f, OffAPlace = 48f, WalkToIt = 420f, StandsOff = 2.6f, FlatEnough = 0.16f, ThroughAWood = 1.15f, ThroughScrub = 1.1f, ByATree = 0.72f, OnTheRoots = 14f, Followed = 0.66f, NoWorse = 1.07f, NoSteeper = 0.02f, TrackHalf = 3.2f, WoodToClear = 0.45f, TownWalk = 210f, OffAPlaceInATown = 25f, WorksSee = 45f, OffTheRopes = 40f, CartsClimb = 0.3f, PastAStem = 0.3f, TownFromIt = 32f, TownToIt = 95f, SparedSize = 1.6f, SparedFlat = 0.16f, SparedAmong = 16f, SeenOverAWood = 26f;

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

    public FieldsWanted FieldsHigh => living?.life.FieldsHigh;

    LandField forWorks;

    public float WorksWorth(Vector2 p)
    {
        if (living == null || living.life.WorksWant <= 0f) return 0f;
        if (forWorks == null)
        {
            forWorks = living.Land.Like();
            for (int c = 0; c < forWorks.v.Length; c++) forWorks.v[c] = living.grows[c] == living.life.WorksBy ? 1f : 0f;
            forWorks = forWorks.Blurred(WorksSee);
        }
        return forWorks[p] * living.life.WorksWant;
    }

    public bool Kept(Vector2 p)
    {
        if (living == null || living.life.KeepsRound <= 0f) return false;
        foreach (var b in living.beasts.places)
            if (b.haunt == living.life.KeepsClear && (b.at - p).sqrMagnitude < living.life.KeepsRound * living.life.KeepsRound) return true;
        return false;
    }

    public bool Trod(int c) => trod != null && trod[c];

    public bool OnRoots(Vector2 p, float past = 0f)
    {
        foreach (var t in trees)
            if ((t.at - p).sqrMagnitude < (Roots + past) * (Roots + past)) return true;
        return false;
    }

    public List<Vector2> Eased(List<Vector2> line, int passes, float half)
    {
        for (; passes > 0; passes--)
            if (FreshLines.Eased(line, passes) is var eased && !OnAStem(eased, half)) return eased;
        return line;
    }

    bool OnAStem(List<Vector2> line, float half)
    {
        foreach (var p in line)
            if (OnAStem(p, half)) return true;
        return false;
    }

    public bool OnAStem(Vector2 p, float half)
    {
        foreach (var t in trees)
            if ((t.at - p).magnitude < half + t.stem + PastAStem) return true;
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
        if (living == null || !living.life.ReedFloods) return;
        for (int c = 0; c < flood.v.Length; c++)
            if (living.grows[c] == Grows.Reed) flood.v[c] = 1f;
    }

    public float Soil(int c) => living == null ? 1f : living.life.SoilAt(living, c);

    public float Through(Vector2 p, int c)
    {
        if (living == null) return 1f;
        float by = living.life.Through(living.grows[c]);
        foreach (var t in trees)
            if ((t.at - p).magnitude is var off && off < SeenByAWay) by *= off < Roots + 2f ? OnTheRoots : ByATree;
        return by;
    }

    public List<GreatTree> ForASquare(Districts d)
    {
        var near = new List<(float far, GreatTree tree)>();
        float most = InATown(d) ? TownWalk : living?.life.WalkToOld ?? WalkToIt;
        foreach (var t in trees)
        {
            float far = FromField(d) ? (t.at - d.fields).magnitude : d.fromMarket[t.at];
            if (far < most && BearsASquare(d, t.at)) near.Add((far, t));
        }
        near.Sort((a, b) => a.far != b.far ? a.far.CompareTo(b.far) : trees.IndexOf(a.tree).CompareTo(trees.IndexOf(b.tree)));
        if (near.Count == 0 && InATown(d) && living?.life.Spares != null && Spared(d) is { } spared) near.Add((0f, spared));
        if (near.Count == 0 && !InATown(d) && living is { Washed: true } && Tallest(d) is { } tallest) near.Add((0f, tallest));
        return near.ConvertAll(n => n.tree);
    }

    public const float TallestSize = 1.7f, TallestOff = 85f, TallestFlat = 0.12f;

    GreatTree Tallest(Districts d)
    {
        var land = living.Land;
        int best = -1;
        float most = 0f;
        for (int c = 0; c < living.grows.Length; c++)
        {
            if (living.grows[c] != Grows.Wood || d.fromMarket.v[c] >= WalkToIt || d.read.slope.v[c] > TallestFlat) continue;
            float worth = 1f + living.WoodWorth(c) - d.fromMarket.v[c] / WalkToIt;
            if (worth > most && BearsASquare(d, land.At(c), TallestOff) && !living.Fresh(land.At(c))) (most, best) = (worth, c);
        }
        if (best < 0) return null;
        var tallest = living.life.Great(land.At(best), TallestSize, "the tallest of the wood the city was cut from, spared by those who cut it");
        living.trees.Add(tallest);
        return tallest;
    }

    GreatTree Spared(Districts d)
    {
        var land = living.Land;
        int best = -1;
        float most = 0f;
        for (int c = 0; c < living.grows.Length; c++)
        {
            var p = land.At(c);
            if (living.grows[c] != Grows.Wood || d.fromMarket.v[c] >= TownWalk || d.read.slope.v[c] > SparedFlat || living.trees.Exists(t => (t.at - p).magnitude < living.life.OldApart)) continue;
            float worth = 1f + living.Round(p, SparedAmong, Grows.Wood) - d.fromMarket.v[c] / TownWalk;
            if (worth > most && BearsASquare(d, p)) (most, best) = (worth, c);
        }
        if (best < 0) return null;
        var spared = living.life.Great(land.At(best), SparedSize, living.life.Spares);
        living.trees.Add(spared);
        return spared;
    }

    LandField sought;

    public float Seeks(Vector2 p, Grows what)
    {
        if (living == null) return 0f;
        if (sought == null)
        {
            sought = living.Land.Like();
            for (int c = 0; c < sought.v.Length; c++) sought.v[c] = living.grows[c] == what ? 1f : 0f;
            sought = sought.Blurred(SeenOverAWood);
        }
        return sought[p];
    }

    static bool InATown(Districts d) => d.read.town != null;

    bool FromField(Districts d) => living.life.OldByTheFields && !InATown(d);

    public Vector2 WayFrom(Districts d) => FromField(d) ? d.fields : d.market;

    bool BearsASquare(Districts d, Vector2 p, float off = OffAPlace)
    {
        if (InATown(d)) off = OffAPlaceInATown;
        if (d.read.slope[p] > living.life.FlatEnough || !d.read.Dry(p) || d.read.toStream[p] < SquareRound + 2f) return false;
        return (p - d.fields).magnitude >= (FromField(d) ? OffTheRopes : 0f) && (p - d.market).magnitude >= off && (p - d.great).magnitude >= off && (p - d.quay).magnitude >= off && (p - d.works).magnitude >= off;
    }

    public float NearAnOldOne(Vector2 p)
    {
        foreach (var t in trees)
            if ((t.at - p).magnitude is > TownFromIt and < TownToIt) return 1f;
        return 0f;
    }

    public static Vector2 UnderIt(GreatTree t, Vector2 from) => t.at + (from - t.at).normalized * (Roots + StandsOff);

    public WayRecipe WayTo(GreatTree t) => new() { name = living.life.OldStreet, why = living.life.OldWhy + t.why };
}
