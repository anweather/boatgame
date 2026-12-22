// A tall made island rises over the horizon as the boat closes (#1398): the tallest of seed 1's made islands, by its outline, is wanted by the far view (Reach.Wanted) from as far as its own peak stands over the horizon, past the reach of a low island, so it does not pop up already standing over the sea line.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class MadeIslandsReachTests
{
    const float Eye = 2f, Around = 200000f;

    [TearDown]
    public void Stop() => MadeIslands.Stop();

    [Test]
    public void ATallMadeIslandIsWantedFromAsFarAsItsPeakStandsOverTheHorizon()
    {
        MadeIslands.Use(true);
        IslandPlan.Focus = new Vector2(1e7f, 1e7f);
        var near = new List<IslandSeen>();
        IslandsSeen.Near(1, Vector2.zero, Around, near);
        IslandSeen tall = default;
        foreach (var p in near)
            if (p.outline && (!tall.Any || Reach.Tallest(p) > Reach.Tallest(tall))) tall = p;
        Assert.That(tall.Any, Is.True, "a made island");
        float lowCut = Mathf.Min(Reach.LowSeenTo, Reach.OverHorizon(Eye + Reach.LooksFrom, Reach.LowTallest)), own = Reach.LooksTo(tall, Eye);
        TestContext.Out?.WriteLine($"the tallest made island stands {Reach.Tallest(tall):0} m, looked for to {own / 1000f:0.0} km; a low island to {lowCut / 1000f:0.0} km");
        Assert.Greater(own, lowCut + 2000f, "taller than a low island by enough to tell");
        float off = (own + lowCut) * 0.5f;
        var eye = tall.centre + new Vector2(0.6f, 0.8f) * (tall.half + off);
        var wanted = new List<IslandSeen>();
        Reach.Wanted(1, eye, Eye, near, wanted);
        Assert.That(wanted.Exists(p => p.Original == tall.Original), Is.True, $"wanted {off / 1000f:0.0} km off its edge");
    }
}
