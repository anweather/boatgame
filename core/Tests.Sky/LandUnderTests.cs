using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

// The green under an island's cloud (#1109, -find-the-way; LandUnder): from what lies below it and nothing else, gone in the dark while the cloud stays, and no cloud where the user wants none.
public class LandUnderTests
{
    [Test]
    public void DeepSeaThrowsNothingShallowWaterTurquoiseAndWoodsADullerGreen()
    {
        var deep = LandUnder.Shares(_ => -40f, Vector2.zero, 500f);
        Assert.AreEqual((0f, 0f), deep);
        Assert.AreEqual(Vector4.zero, LandUnder.Of(deep.shallow, deep.land));
        var lagoon = LandUnder.Of(LandUnder.Shares(_ => -2f, Vector2.zero, 500f).shallow, 0f);
        Assert.That(lagoon.w, Is.EqualTo(1f));
        Assert.That(lagoon.y, Is.GreaterThan(1.6f * lagoon.x), "green, plainly");
        var woods = LandUnder.Of(0f, 1f);
        Assert.That(woods.w, Is.LessThan(lagoon.w));
        Assert.That(woods.y / woods.x, Is.LessThan(lagoon.y / lagoon.x));
    }

    [Test]
    public void ARoundLagoonInTheDeepIsFoundByItsShare()
    {
        var (shallow, land) = LandUnder.Shares(at => at.magnitude < 200f ? 5f : at.magnitude < 400f ? -2.2f : -30f, Vector2.zero, 800f);
        Assert.That(land, Is.EqualTo(200f * 200f / (800f * 800f)).Within(0.1f));
        Assert.That(shallow, Is.EqualTo(0.8f * (400f * 400f - 200f * 200f) / (800f * 800f)).Within(0.1f));
    }

    [Test]
    public void TheGreenGoesWithTheSunAndTheCloudStaysInTheDark()
    {
        Assert.AreEqual((1f, 0f), (LandUnder.Lit(0.5f), LandUnder.Lit(-0.1f)));
        Assert.AreEqual(1f, LandUnder.ByNight(1f, 1f));
        Assert.AreEqual(LandUnder.DarkShape, LandUnder.ByNight(0f, 1f));
        Assert.AreEqual(0f, LandUnder.ByNight(0f, 0f), "a storm takes it");
        Assert.That(LandUnder.DarkShape, Is.InRange(0.3f, 0.9f));
    }

    [Test]
    public void TheWorldsIslandsWithACloudHaveAGreenByWhatTheyAre([Values(1, 7)] int seed)
    {
        int cloudy = 0, green = 0, low = 0;
        foreach (var p in IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)))
        {
            var isle = new IslandSeen(MadeIslands.Outline(p));
            var cloud = LandCloud.Of(isle, 0.75f, 1400f);
            if (!cloud.Any)
            {
                low++;
                continue;
            }
            Assert.IsFalse(LandCloud.HighestOf(isle) < LandCloud.HighFrom && LandCloud.RadiusOf(isle) < 600f, "the user's word: no cloud over a low island narrower than 600 m");
            cloudy++;
            var (shallow, land) = LandUnder.Shares(isle.Height, isle.centre + cloud.aside, cloud.reach * LandCloud.SeenWide);
            var under = LandUnder.Of(shallow, land);
            if (under.y > 1.6f * under.x) green++;
            TestContext.Out.WriteLine($"{p.recipe.reef} {isle.radius:0} m, {isle.peak:0} high: shallow {shallow:0.00} land {land:0.00} -> {under.x:0.00} {under.y:0.00} {under.z:0.00} x {under.w:0.00}");
            Assert.That(under.w, Is.GreaterThan(0.1f), "an island is never the deep sea");
        }
        TestContext.Out.WriteLine($"seed {seed}: {cloudy} with a cloud, {green} of them plainly green, {low} with none");
        Assert.That(cloudy, Is.GreaterThan(5));
    }

    [Test]
    public void TheSwellIsTallerOnlyWithTheSwitch()
    {
        Assert.AreEqual(1f, Swells.Taller);
        Assert.That(Swells.TallerToFindTheWay, Is.InRange(1.1f, 1.5f));
    }

    static string Boat(string at, [System.Runtime.CompilerServices.CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", at));

    [Test]
    public void TheSkysOwnShadersAskNothingOfIt()
    {
        foreach (string file in new[] { "Sky/Shaders/SkyCommon.hlsl", "Sky/Shaders/Sky.shader", "Sky/Shaders/PlainHeaps.hlsl", "Sky/Shaders/ClearAir.hlsl" }) Assert.That(Boat(file), Does.Not.Contain("_CloudLandUnder"), file);
    }
}
