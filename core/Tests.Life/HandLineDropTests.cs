// A hand line let down (G03, HandLine): its lead stops at the depth asked, or on the bed when let out past it, felt; a line drawn up takes nothing; a knock hauled within the strike's second and a half sets the hook; a stolen bait baited again is taken again.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HandLineDropTests
{
    const int Seed = 1;
    static readonly string[] OpenFish = { "flying fish", "skipjack", "tuna" };

    static FishingGrounds Grounds() => new(Seed, new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish));

    static (LineShoal shoal, float hour) FeedingReef(FishingGrounds g)
    {
        var home = IslandPlan.Home(Seed);
        var list = new List<LineShoal>();
        g.Near(home.centre, home.half + 300f, list);
        foreach (var s in list.Where(x => x.kind.Family == FishFamily.Reef && g.Depth(x.at) > 5f))
            for (float h = 0f; h < 24f; h += 0.25f)
                if (s.Feeding(h, 0)) return (s, h);
        return (null, 0f);
    }

    static double KnockOf(HandLine line, FishingGrounds g, double from, float hour)
    {
        for (double t = from; t < from + 200.0; t += 0.1)
        {
            line.Step(g, t, hour, 0, LineHand.Hold);
            if (line.Knocking) return line.KnockAt;
        }
        return double.NaN;
    }

    [Test]
    public void TheLeadStopsAtTheDepthAskedOrOnTheBed()
    {
        var g = Grounds();
        var (s, _) = FeedingReef(g);
        Assert.IsNotNull(s);
        float bed = g.Depth(s.at);
        var line = new HandLine();
        line.Drop(g, s.at, 2f);
        Assert.IsFalse(line.Touched, "hanging short of the bed");
        Assert.AreEqual(2f, line.Depth, 1e-5f);
        Assert.IsTrue(line.Down);
        line.Drop(g, s.at, bed + 20f);
        Assert.IsTrue(line.Touched, "let out past the bed, the lead lies on it");
        Assert.AreEqual(bed - HandLine.OffTheBed, line.Depth, 1e-4f);
    }

    [Test]
    public void ALineDrawnUpTakesNothing()
    {
        var g = Grounds();
        var (s, hour) = FeedingReef(g);
        var line = new HandLine();
        line.Drop(g, s.at, 100f);
        line.Up();
        Assert.IsFalse(line.Down);
        for (double t = 1000.0; t < 1200.0; t += 0.5) Assert.IsNull(line.Step(g, t, hour, 0, LineHand.Haul));
        Assert.IsFalse(line.Knocking);
        Assert.IsTrue(line.Baited);
    }

    [Test]
    public void AKnockHauledJustWithinTheStrikeSetsTheHook()
    {
        var g = Grounds();
        var (s, hour) = FeedingReef(g);
        var line = new HandLine();
        line.Drop(g, s.at, 100f);
        double knock = KnockOf(line, g, 1000.0, hour);
        Assert.IsFalse(double.IsNaN(knock));
        double late = knock + HandLine.StrikeWithin - 0.05;
        for (double t = knock; t < late; t += 0.1) Assert.IsNull(line.Step(g, t, hour, 0, LineHand.Hold));
        var fight = line.Step(g, late, hour, 0, LineHand.Haul);
        Assert.IsNotNull(fight, "hauled within the strike's time");
        Assert.AreEqual(s.kind, fight.fish.kind);
    }

    [Test]
    public void AStolenBaitBaitedAgainIsTakenAgain()
    {
        var g = Grounds();
        var (s, hour) = FeedingReef(g);
        var line = new HandLine();
        line.Drop(g, s.at, 100f);
        double knock = KnockOf(line, g, 1000.0, hour);
        line.Step(g, knock + HandLine.StrikeWithin + 0.2, hour, 0, LineHand.Hold);
        Assert.IsFalse(line.Baited, "not struck: the bait is stolen");
        Assert.IsNull(line.Step(g, knock + 10.0, hour, 0, LineHand.Haul), "a bare hook takes nothing");
        line.Bait();
        Assert.IsTrue(line.Baited && line.Down);
        Assert.IsFalse(double.IsNaN(KnockOf(line, g, knock + 20.0, hour)), "baited again, the shoal takes it again");
    }
}
