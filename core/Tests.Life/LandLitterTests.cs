// Land's litter (#1127, LandLitter, LitterRound): the forest island's litter is as thick at 2, 4, 6 and 8 km down its drift as the experiment's README says, thinning all the way; none from an island with no trees; the same pieces whoever asks and whatever was asked before; every piece within reach, and still there across the world's seam.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class LandLitterTests
{
    const int Seed = 1;
    const double Clock = 60.0 * 3600.0;

    static readonly LandLitter Forest = Of(IslandPlan.Forest(Seed));

    static LandLitter Of(IslandPlan plan)
    {
        var belts = new WindBelts(Seed);
        return new LandLitter(plan, belts, LandLitter.CurrentsRound(Seed, plan, belts));
    }

    static Vector2 DownDrift(LandLitter litter, float away)
    {
        var at = litter.island.centre;
        while ((at - litter.island.centre).magnitude < away) at += litter.Drift(at, 0.035f, 0f) * 60f;
        return at;
    }

    static List<AdriftPiece> Seen(LitterRound round, Vector2 eye, double clock)
    {
        var pieces = new List<AdriftPiece>();
        round.Near(eye, clock, pieces);
        return pieces;
    }

    static LitterRound Looked(Vector2 eye, double clock)
    {
        var round = new LitterRound();
        round.Look(Seed, PaceSettings.Default, eye, clock);
        return round;
    }

    [Test]
    public void TheForestsLitterThinsWithDistanceAsTheExperimentMeasured()
    {
        var paths = new List<LandLitter.Path>();
        Forest.Afloat(Clock, Clock + 7200.0, paths);
        var measured = new[] { (2000f, 116f), (4000f, 43f), (6000f, 22f), (8000f, 15f) };
        float before = float.MaxValue;
        foreach (var (away, thick) in measured)
        {
            var middle = DownDrift(Forest, away);
            int count = 0;
            for (int shot = 0; shot < 25; shot++)
                foreach (var path in paths)
                    if (path.At(Clock + shot * 300.0, out var piece) && (piece.at - middle).magnitude < 500f) count++;
            float perKm2 = count / (25f * Mathf.PI * 0.25f);
            TestContext.Out?.WriteLine($"{away / 1000f:0} km: {perKm2:0.0} pieces a km2, the README {thick:0}");
            Assert.AreEqual(thick, perKm2, thick * 0.4f, $"at {away} m");
            Assert.Less(perKm2, before, "thinner farther off");
            before = perKm2;
        }
    }

    [Test]
    public void AnIslandWithNoTreesShedsNone()
    {
        var bare = IslandPlan.Wreck(Seed).WithoutPath();
        bare.palms = 0.12f;
        var litter = Of(bare);
        var paths = new List<LandLitter.Path>();
        litter.Afloat(Clock, Clock + 3600.0, paths);
        Assert.AreEqual(0f, litter.source);
        Assert.IsEmpty(paths);
    }

    [Test]
    public void TwoAsksGiveTheSamePiecesWhateverWasAskedBefore()
    {
        var eye = DownDrift(Forest, 2000f);
        var fresh = Looked(eye, Clock);
        var travelled = Looked(eye + new Vector2(9000f, 0f), Clock - 7200.0);
        travelled.Look(Seed, PaceSettings.Default, eye + new Vector2(0f, 300f), Clock - 900.0);
        Assert.IsTrue(travelled.Holds(Seed, PaceSettings.Default, eye, Clock));
        Assert.IsFalse(travelled.Holds(Seed, PaceSettings.Default, eye, Clock + LitterRound.Ahead));
        var one = Seen(fresh, eye, Clock);
        Assert.Greater(one.Count, 100);
        CollectionAssert.AreEqual(one, Seen(fresh, eye, Clock));
        CollectionAssert.AreEquivalent(one, Seen(travelled, eye, Clock));
    }

    [Test]
    public void ItsPiecesDriftAndAllLieWithinReach()
    {
        var eye = DownDrift(Forest, 2000f);
        var round = Looked(eye, Clock);
        var now = Seen(round, eye, Clock);
        var later = Seen(round, eye, Clock + 60.0);
        foreach (var piece in now) Assert.LessOrEqual((piece.at - eye).magnitude, LitterRound.Within);
        int moved = now.Count(p => !later.Any(q => q.at == p.at));
        Assert.Greater(moved, now.Count * 0.9f);
        Assert.IsTrue(now.Any(p => p.kind == AdriftKind.Frond) && now.Any(p => p.kind == AdriftKind.Coconut) && now.Any(p => p.kind == AdriftKind.Branch) && now.Any(p => p.kind == AdriftKind.Leaves));
    }

    [Test]
    public void AnEyeAWholeRoundOfTheWorldAwaySeesTheSame()
    {
        var eye = DownDrift(Forest, 2000f);
        var far = eye + new Vector2(World.Around, 0f);
        var here = Seen(Looked(eye, Clock), eye, Clock);
        var there = Seen(Looked(far, Clock), far, Clock);
        Assert.AreEqual(here.Count, there.Count, here.Count * 0.02f + 1f);
    }

    public static double Ms(System.Action what)
    {
        const string measured = "Tests.Adrift";
        Cost.CountThisThread();
        using (Cost.Of(measured)) { }
        var since = new long[0];
        Cost.DearestSince(ref since, 0, 0.0, false);
        using (Cost.Of(measured)) what();
        return Cost.SpentSince(since, name => name == measured);
    }

    [Test]
    public void WhatItCosts()
    {
        var eye = DownDrift(Forest, 500f);
        var round = new LitterRound();
        double first = Ms(() => round.Look(Seed, PaceSettings.Default, eye, Clock)), again = Ms(() => round.Look(Seed, PaceSettings.Default, eye, Clock + 1500.0));
        var pieces = new List<AdriftPiece>();
        const int frames = 200;
        double near = Ms(() => { for (int f = 0; f < frames; f++) { pieces.Clear(); round.Near(eye, Clock + 1500.0 + f / 60.0, pieces); } }) / frames;
        TestContext.Out?.WriteLine($"litter 0.5 km out: {pieces.Count} pieces; the first look {first:0} ms, the next {again:0.0} ms (a worker's), a frame's ask {near:0.0000} ms");
        Assert.Greater(pieces.Count, 0);
        Assert.Greater(first, near);
    }
}
