using System.Threading;
using NUnit.Framework;
using UnityEngine;

// The cheap weather by heat (W23, D57; the study docs/design/studies/temperature-and-ice.md, section 6): the land and sea breezes scaled by how much an island's day warms it over the sea (whole at home in clear sky, weaker under cloud, stronger in the hot south, none in the cold north); fog longer and thicker where warm air from the south crosses colder sea (thickest in the band before the ice wall, as at home elsewhere); calms fewer in the cold north, longer in the hot south and the belts' slack, and at the hot south's noon.
public class WeatherByHeatTests
{
    static Vector2 FromWall(float km) => new(World.HomeCentre.x, Warmth.WallLine - km * 1000f);

    [Test]
    public void TheBreezeIsAsBeforeAtHomeWeakerUnderCloudStrongerSouthAndNoneInTheColdNorth()
    {
        float home = LandAndSeaBreeze.Heat(World.HomeCentre);
        float clouded = LandAndSeaBreeze.Heat(World.HomeCentre, 1f), cloudedAway = LandAndSeaBreeze.Heat(FromWall(Warmth.HomeFromWall + 20f), 1f), clearAway = LandAndSeaBreeze.Heat(FromWall(Warmth.HomeFromWall + 20f));
        float south = LandAndSeaBreeze.Heat(FromWall(100f));
        float halfway = LandAndSeaBreeze.Heat(FromWall(30f));
        float north = LandAndSeaBreeze.Heat(FromWall(12f)), wall = LandAndSeaBreeze.Heat(FromWall(0f));
        TestContext.Out?.WriteLine($"heat: home {home:0.00}, home under cloud {clouded:0.00}, 20 km south under cloud {cloudedAway:0.00} and clear {clearAway:0.00}, south {south:0.00}, halfway {halfway:0.00}, 12 km from the wall {north:0.00}, the wall {wall:0.00}");
        for (float km = 0f; km <= 120f; km += 2f)
            TestContext.Out?.WriteLine($"row {km:0} breeze {LandAndSeaBreeze.Heat(FromWall(km)):0.000} clouded {LandAndSeaBreeze.Heat(FromWall(km), 1f):0.000} fog {Fog.Deep(FromWall(km)):0.000} calmskept {Calm.Keeps(FromWall(km)):0.000} hot {Calm.Hot(FromWall(km)):0.000}");
        Assert.AreEqual(1f, home, 1e-4f);
        Assert.AreEqual(1f, clouded, 1e-4f, "home's waters keep their breeze under cloud as before");
        Assert.AreEqual(0.5f, cloudedAway / clearAway, 1e-3f);
        Assert.Greater(south, 1f);
        Assert.Less(halfway, home);
        Assert.AreEqual(0f, north);
        Assert.AreEqual(0f, wall);
    }

    [Test]
    public void FogIsAsAtHomeAndDeepestInTheBandBeforeTheIce()
    {
        Assert.AreEqual(1f, Fog.Deep(World.HomeCentre), 1e-4f);
        for (float km = 0f; km <= 120f; km += 4f)
            TestContext.Out?.WriteLine($"{km,4:0} km from the wall: fog {Fog.Deep(FromWall(km)):0.00} times as long and thick");
        for (float km = 8f; km <= 44f; km += 4f) Assert.Greater(Fog.Deep(FromWall(km)), 2.5f, $"{km} km from the wall");
        Assert.AreEqual(1f, Fog.Deep(FromWall(Warmth.HomeFromWall + 5f)), 1e-3f, "home's waters");
        Assert.AreEqual(1f, Fog.Deep(FromWall(Warmth.HomeFromWall - 5f)), 1e-3f, "home's waters");
        Assert.Less(Fog.Deep(FromWall(110f)), 1.5f);
    }

    [Test]
    public void CalmsKeepAtHomeThinInTheColdNorthAndGrowInTheHotSouth()
    {
        Assert.AreEqual(1f, Calm.Keeps(World.HomeCentre), 1e-4f);
        Assert.AreEqual(Calm.NorthKeeps, Calm.Keeps(FromWall(0f)), 1e-4f);
        Assert.AreEqual(0f, Calm.Hot(World.HomeCentre), 1e-4f);
        Assert.AreEqual(1f, Calm.Hot(FromWall(Warmth.CoastFromWall)), 1e-4f);
        Assert.Greater(Calm.Hot(FromWall(100f)), 0.5f);
    }

    [Test]
    public void TheSeasBreezeAtHomesDockIsAsBeforeInClearSky()
    {
        var pace = PaceSettings.Default;
        var dock = IslandPlan.Home(1).DockHead;
        for (float hour = 0f; hour < 24f; hour += 1f)
        {
            var now = LandAndSeaBreeze.At(1, dock, hour, pace);
            Assert.AreEqual(LandAndSeaBreeze.SeaShape(hour, pace), now.sea, 0.02f, $"at {hour} h");
        }
    }

    [Test]
    public void AHotCalmsPlanFollowsAMovedWeatherStartAsAFreshPlanDoes()
    {
        var site = FromWall(100f);
        Assert.GreaterOrEqual(Calm.Hot(site), 0.5f);
        var a = PaceSettings.Default;
        var b = a;
        b.weatherStart += a.DaySeconds / 6.0 * a.weatherPace;
        static T Fresh<T>(System.Func<T> ask)
        {
            T got = default;
            var t = new Thread(() => got = ask());
            t.Start();
            t.Join();
            return got;
        }
        long moved = -1;
        for (long g = 0; g < 40 && moved < 0; g++)
        {
            long at = g;
            var fromA = Fresh(() => Calm.Plan(7, 3, 5, at, site, a, 0f));
            var fromB = Fresh(() => Calm.Plan(7, 3, 5, at, site, b, 0f));
            if (!double.IsNaN(fromA.start) && !double.IsNaN(fromB.start) && fromA.start != fromB.start) moved = g;
        }
        Assert.GreaterOrEqual(moved, 0, "a period whose hot calm moves with the weather's start");
        var fresh = Fresh(() => Calm.Plan(7, 3, 5, moved, site, b, 0f));
        var afterA = Fresh(() =>
        {
            Calm.Plan(7, 3, 5, moved, site, a, 0f);
            return Calm.Plan(7, 3, 5, moved, site, b, 0f);
        });
        Assert.AreEqual(fresh.start, afterA.start);
        Assert.AreEqual(fresh.lasts, afterA.lasts);
    }
}
