// What is seen over the sea from a height and what gives a far place away (Outlook, Giveaways: D36, #232), and that the trails to a view are off unless asked for (TrailsToViews).
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class OutlookTests
{
    [Test]
    public void TheTrailsToAViewAreOffUnlessAskedFor() => Assert.IsFalse(TrailsToViews.On);

    [Test]
    public void WhatGivesAGoalAwayHasItsHoursAndItsReach()
    {
        Assert.AreEqual(3, Giveaways.All.Select(g => g.id).Distinct().Count());
        Assert.IsTrue(Giveaways.Lamps.Shows(20f) && Giveaways.Lamps.Shows(2f) && !Giveaways.Lamps.Shows(12f));
        Assert.IsTrue(Giveaways.Smoke.Shows(12f) && !Giveaways.Smoke.Shows(23f));
        foreach (var g in Giveaways.All) Assert.That(g.inFog, Is.LessThanOrEqualTo(g.inRain), g.id);
        Assert.AreEqual(3162f, Outlook.Horizon(Outlook.BoatEye), 1f);
        Assert.Greater(Outlook.TallInTheEye(100f, 60f, 20000f), Outlook.TallInTheEye(Outlook.BoatEye, 60f, 20000f));
    }
}
