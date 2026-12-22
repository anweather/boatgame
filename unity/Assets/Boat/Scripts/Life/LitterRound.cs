// Land's litter round an eye (#1127): the treed islands whose litter can reach it, and of their pieces those that pass near it over the next half hour, looked for on any thread (Look); then, every frame, where those within reach are at the clock (Near). Near's answer hangs only on the seed, the eye and the clock, whenever the look was made, as long as it still holds (Holds).
using System.Collections.Generic;
using UnityEngine;

public sealed class LitterRound
{
    public const float Within = 1500f, MoveBy = 400f;
    public const double Ahead = 1800.0;

    sealed class Found
    {
        public int seed;
        public Vector2 eye;
        public double from;
        public (int seed, float width, float trade, float back) wind;
        public LandLitter.Path[] paths;
    }

    volatile Found found;
    readonly Dictionary<(int, Vector2), LandLitter> islands = new();
    readonly List<(int, Vector2)> left = new();
    readonly List<IslandPlan> near = new();
    readonly List<LandLitter.Path> afloat = new(), passing = new();
    (int, float, float, float) madeIn;

    static (int, float, float, float) WindOf(int seed, WindBelts b) => (seed, b.width, b.tradeLevel, b.returnLevel);

    public bool Holds(int seed, PaceSettings pace, Vector2 eye, double clock)
    {
        var f = found;
        return f != null && f.seed == seed && clock >= f.from && clock < f.from + Ahead && World.Distance(f.eye, eye) <= MoveBy && f.wind == WindOf(seed, WindBelts.For(seed, pace));
    }

    public void Look(int seed, PaceSettings pace, Vector2 eye, double clock)
    {
        var belts = WindBelts.For(seed, pace);
        var wind = WindOf(seed, belts);
        if (madeIn != wind) islands.Clear();
        madeIn = wind;
        IslandPlan.NearInWorld(seed, eye, LandLitter.FarthestOut + Within + MoveBy, near);
        left.Clear();
        foreach (var key in islands.Keys) left.Add(key);
        passing.Clear();
        foreach (var plan in near)
        {
            if (LandLitter.SourceOf(plan) <= 0f) continue;
            var key = (plan.seed, plan.centre);
            left.Remove(key);
            if (!islands.TryGetValue(key, out var litter)) islands[key] = litter = new LandLitter(plan, belts, LandLitter.CurrentsRound(seed, plan, belts));
            afloat.Clear();
            litter.Afloat(clock, clock + Ahead, afloat);
            foreach (var path in afloat)
                if (path.Passes(eye, Within + 2f * MoveBy, clock, clock + Ahead)) passing.Add(path);
        }
        foreach (var key in left) islands.Remove(key);
        found = new Found { seed = seed, eye = eye, from = clock, wind = wind, paths = passing.ToArray() };
    }

    public void Near(Vector2 eye, double clock, List<AdriftPiece> into)
    {
        var f = found;
        if (f == null) return;
        foreach (var path in f.paths)
        {
            if (!path.At(clock, out var piece)) continue;
            piece.at = World.Near(piece.at, eye);
            if ((piece.at - eye).sqrMagnitude <= Within * Within) into.Add(piece);
        }
    }
}
