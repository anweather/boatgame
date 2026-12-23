using NUnit.Framework;
using UnityEngine;

// A plant's green from where it stands (#1123, PlantGreen): bluer and darker on wet ground, olive, lighter and greyer on dry, paler and greyer by the salt but for the salt edge's own plants, the same every time for the same place, carried in a place's bottom row beside its dither band, and nothing made with the switch off.
public class PlantGreenTests
{
    const float Step = 6f;
    static IslandPlan plan;
    static float[] heights;
    static int n;
    static PlantGreen green;

    [OneTimeSetUp]
    public void Measure()
    {
        plan = IslandPlan.MakeGrownHome(1);
        n = Mathf.RoundToInt(2f * plan.half / Step) + 1;
        heights = new float[n * n];
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = plan.Height(plan.centre + new Vector2(-plan.half + i * Step, -plan.half + j * Step));
        });
        green = PlantGreen.Measured(plan, heights, n, Step);
    }

    [Test]
    public void WetIsBluerAndDarkerDryOliveAndGreyer()
    {
        var wet = PlantGreen.Rule(0.8f, 0f, 0.5f, 0.5f);
        var middle = PlantGreen.Rule(0.5f, 0f, 0.5f, 0.5f);
        var dry = PlantGreen.Rule(0.2f, 0f, 0.5f, 0.5f);
        Assert.That(wet.hue, Is.GreaterThan(middle.hue + 0.3f));
        Assert.That(dry.hue, Is.LessThan(middle.hue - 0.3f));
        Assert.That(wet.tone, Is.LessThan(middle.tone));
        Assert.That(dry.tone, Is.GreaterThan(middle.tone));
        Assert.That(wet.grey, Is.EqualTo(0f));
        Assert.That(dry.grey, Is.EqualTo(PlantGreen.GreyByDry).Within(1e-5f));
    }

    [Test]
    public void TheSaltPalesAndGreysAndTurnsNoHue()
    {
        var inland = PlantGreen.Rule(0.5f, 0f, 0.5f, 0.5f);
        var shore = PlantGreen.Rule(0.5f, 1f, 0.5f, 0.5f);
        Assert.That(shore.tone, Is.GreaterThan(inland.tone + 0.2f));
        Assert.That(shore.grey, Is.EqualTo(PlantGreen.GreyBySalt).Within(1e-5f));
        Assert.That(shore.hue, Is.EqualTo(inland.hue));
    }

    [Test]
    public void TheGrainIsSmallerThanTheGround()
    {
        float grains = PlantGreen.Rule(0.5f, 0f, 1f, 0.5f).hue - PlantGreen.Rule(0.5f, 0f, 0f, 0.5f).hue;
        float sides = PlantGreen.Rule(0.75f, 0f, 0.5f, 0.5f).hue - PlantGreen.Rule(0.25f, 0f, 0.5f, 0.5f).hue;
        Assert.That(grains, Is.InRange(0.1f, sides * 0.5f));
    }

    [Test]
    public void TheSaltEdgesOwnPlantsKeepTheirGreen()
    {
        foreach (var kind in FloraKinds.All)
        {
            var zone = PlantKit.Of(kind).zone;
            bool atTheEdge = zone is FloraZone.Beach or FloraZone.Strand or FloraZone.SaltScrub;
            if (!atTheEdge || kind is FloraKind.Bush or FloraKind.FloweringBush) continue;
            Assert.That(FloraPalette.Of(kind).tint.salt, Is.EqualTo(0f), kind + " lives by the salt");
        }
        Assert.That(FloraPalette.Of(FloraKind.Bush).tint.salt, Is.EqualTo(1f));
        Assert.That(FloraPalette.Of(FloraKind.Uluhe).tint.salt, Is.EqualTo(1f));
    }

    [Test]
    public void TheSaltIsFullAtTheWaterAndGoneInland()
    {
        float shore = 0f, inland = 0f;
        int shores = 0, inlands = 0;
        for (int j = 12; j < n - 12; j++)
            for (int i = 12; i < n - 12; i++)
            {
                if (heights[j * n + i] <= 0f) continue;
                var local = new Vector2(-plan.half + i * Step, -plan.half + j * Step);
                bool water = heights[j * n + i - 1] <= 0f, far = true;
                for (int dj = -12; dj <= 12 && far; dj++)
                    for (int di = -12; di <= 12 && far; di++) far = heights[(j + dj) * n + i + di] > 0f;
                if (water) { shore += green.SaltAt(local); shores++; }
                if (far) { inland = Mathf.Max(inland, green.SaltAt(local)); inlands++; }
            }
        TestContext.Out?.WriteLine($"SALT: {shore / shores:0.00} at {shores} places by the water, at most {inland:0.00} at {inlands} places 72 m and more inland");
        Assert.That(shore / shores, Is.GreaterThan(0.9f));
        Assert.That(inland, Is.EqualTo(0f));
    }

    [Test]
    public void TheWetnessIsThePlans()
    {
        float off = 0f;
        int places = 0;
        for (float x = -plan.half + 20f; x < plan.half; x += 41f)
            for (float z = -plan.half + 20f; z < plan.half; z += 41f)
            {
                var local = new Vector2(x, z);
                if (plan.Height(plan.centre + local) <= 1f) continue;
                off += Mathf.Abs(green.WetAt(local) - plan.Grown.Wetness(plan.centre + local));
                places++;
            }
        TestContext.Out?.WriteLine($"WET: {off / places:0.000} off the plan's on average at {places} places");
        Assert.That(off / places, Is.LessThan(0.05f));
    }

    [Test]
    public void APlaceCarriesItsSharesBesideItsBand()
    {
        var at = plan.Grown.HighestAt + new Vector2(120f, -80f);
        var before = Matrix4x4.TRS(new Vector3(at.x, 200f, at.y), Quaternion.Euler(0f, 40f, 0f), new Vector3(3f, 9f, 3f));
        var said = green.At(at - plan.centre, 1f);
        var placed = TreeLevels.Banded(green.Placed(before, 1f), new Vector2(0.25f, 0.75f));
        var held = PlantGreen.Held(placed);
        Assert.That(held.hue, Is.EqualTo(said.hue).Within(0.51f / PlantGreen.HueSteps));
        Assert.That(held.tone, Is.EqualTo(said.tone));
        Assert.That(held.grey, Is.EqualTo(said.grey).Within(1e-4f));
        Assert.That(TreeLevels.BandOf(placed), Is.EqualTo(new Vector2(0.25f, 0.75f)));
        Assert.That(new[] { placed.m00, placed.m11, placed.m22, placed.m03, placed.m13, placed.m23 }, Is.EqualTo(new[] { before.m00, before.m11, before.m22, before.m03, before.m13, before.m23 }));
        Assert.That(PlantGreen.Held(green.Placed(before, 1f)).hue, Is.EqualTo(held.hue), "the same place, the same green");
    }

    [Test]
    public void TheWeatherSideIsBluerThanTheLeeOnTheIslandsOwnTrees()
    {
        var trees = GrownForest.Place(plan, heights, n, Step);
        var from = plan.Grown.weatherFrom.normalized;
        var top = plan.Grown.HighestAt - plan.centre;
        float weather = 0f, lee = 0f;
        int weathers = 0, lees = 0;
        foreach (var t in trees)
        {
            if (ForestTrees.Low(t.kind)) continue;
            var foot = new Vector2(t.foot.x, t.foot.z);
            float side = Vector2.Dot(foot - top, from);
            if (side > 100f) { weather += green.At(foot, 1f).hue; weathers++; }
            if (side < -100f) { lee += green.At(foot, 1f).hue; lees++; }
        }
        TestContext.Out?.WriteLine($"TREES: hue share {weather / weathers:0.00} on {weathers} to the weather, {lee / lees:0.00} on {lees} in the lee");
        Assert.That(weather / weathers, Is.GreaterThan(lee / lees + 0.1f));
    }

    [Test]
    public void OffNoGroundIsMeasured()
    {
        Assert.IsFalse(PlantGreen.On);
        Assert.IsNull(PlantGreen.Of(plan, heights, n, Step));
    }

    [Test]
    public void OnOnlyTheGrownHomeIsMeasured()
    {
        PlantGreen.On = true;
        try
        {
            Assert.IsNotNull(PlantGreen.Of(plan, heights, n, Step));
            Assert.IsNull(PlantGreen.Of(IslandPlan.MakeHome(1), heights, n, Step));
        }
        finally { PlantGreen.On = false; }
    }
}
