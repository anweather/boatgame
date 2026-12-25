// The signs a fisher reads (G03, FishSigns): listed nearest first; boiling water seen only within its 250 m, and only between first light and dusk; birds working seen as far as 1.2 km.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class FishSignsOrderTests
{
    const int Seed = 1;
    static readonly string[] OpenFish = { "flying fish", "skipjack", "tuna" };

    static FishingGrounds Grounds() => new(Seed, new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish));

    [Test]
    public void TheSignsAreListedNearestFirstAndEachWithinItsSight()
    {
        var g = Grounds();
        var home = IslandPlan.Home(Seed);
        var scratch = new List<LineShoal>();
        var signs = new List<FishSign>();
        int seen = 0, boils = 0;
        foreach (var at in new[] { home.DockHead, home.centre + new Vector2(0f, -250f), home.centre + new Vector2(300f, 0f) })
            for (float hour = 0f; hour < 24f; hour += 0.5f)
            {
                FishSigns.Read(g, at, hour, 0, scratch, signs);
                for (int i = 0; i < signs.Count; i++)
                {
                    var sign = signs[i];
                    if (i > 0) Assert.LessOrEqual(signs[i - 1].distance, sign.distance, "nearest first");
                    Assert.AreEqual((sign.at - at).magnitude, sign.distance, 1e-3f);
                    if (sign.kind == SignKind.Boiling)
                    {
                        Assert.LessOrEqual(sign.distance, FishSigns.BoilSeen);
                        Assert.IsTrue(FishSigns.Glimmer(hour), $"a boil seen at {hour}");
                        boils++;
                    }
                    else Assert.LessOrEqual(sign.distance, FishSigns.BirdsSeen);
                    seen++;
                }
            }
        Assert.Greater(seen, 0);
        TestContext.Out?.WriteLine($"{seen} signs, {boils} of them boils");
    }

    [Test]
    public void TheGlimmerRunsFromBeforeFirstLightToAfterTheLast()
    {
        Assert.IsTrue(FishSigns.Glimmer(5f) && !FishSigns.Light(5f), "dawn: a boil, no birds yet");
        Assert.IsTrue(FishSigns.Glimmer(20f) && !FishSigns.Light(20f), "dusk");
        Assert.IsFalse(FishSigns.Glimmer(2f) || FishSigns.Glimmer(22f), "night");
        Assert.IsTrue(FishSigns.Light(12f));
    }
}
