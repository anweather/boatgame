using NUnit.Framework;
using UnityEngine;

// The land and sea breezes (B61): off the island from late evening to 11 h, strongest before dawn, onto it in the afternoon, still between; fading
// to a fifth by 3 km out and none by 5; whole for a high island, half for an atoll or a cay, none for an islet; giving
// way to a strong wind and to a storm; and the settings kept by an older save's pace.
public class BreezeTests
{
    const int Seed = 1;

    static Vector2 Dock => IslandPlan.Home(Seed).DockHead;

    static Vector2 Out => (Dock - IslandPlan.Home(Seed).centre).normalized;

    [Test]
    public void OffTheIslandAtDawnOntoItInTheAfternoon()
    {
        var p = PaceSettings.Default;
        foreach (float hour in new[] { 4f, 5f, 6f, 7f, 8f, 9f, 10f })
        {
            var wind = LandAndSeaBreeze.Blow(Seed, Vector2.zero, 0f, Dock, hour, p);
            Assert.Less(Vector2.Angle(wind, Out), 45f, $"offshore at {hour} h");
            Assert.Greater(wind.magnitude, 1f, $"a breeze to feel at {hour} h");
        }
        foreach (float hour in new[] { 14f, 15f, 16f, 17f, 18f })
        {
            var wind = LandAndSeaBreeze.Blow(Seed, Vector2.zero, 0f, Dock, hour, p);
            Assert.Greater(Vector2.Angle(wind, Out), 135f, $"onshore at {hour} h");
            Assert.Greater(wind.magnitude, 1f, $"a breeze to feel at {hour} h");
        }
        Assert.Greater(WeatherCells.Strength(LandAndSeaBreeze.Blow(Seed, Vector2.zero, 0f, Dock, 6f, p).magnitude), 2.5f, "about wind level 3 off the dock at dawn");
        Assert.Less(LandAndSeaBreeze.Blow(Seed, Vector2.zero, 0f, Dock, 11f, p).magnitude, 0.3f, "the land breeze gives way to the sea breeze at 11 h");
        Assert.Less(LandAndSeaBreeze.Blow(Seed, Vector2.zero, 0f, Dock, 20.5f, p).magnitude, 0.3f, "still in the evening");
    }

    [Test, Category("Smoke")]
    public void StrongestInMidAfternoonAndJustBeforeDawn()
    {
        var p = PaceSettings.Default;
        Assert.AreEqual(1f, LandAndSeaBreeze.SeaShape(15f, p), 1e-4f);
        Assert.AreEqual(1f, LandAndSeaBreeze.LandShape(5.5f, p), 1e-4f);
        Assert.AreEqual(0f, LandAndSeaBreeze.SeaShape(3f, p));
        Assert.AreEqual(0f, LandAndSeaBreeze.LandShape(15f, p));
        Assert.AreEqual(LandAndSeaBreeze.Speed(2f), 8f, 1e-4f);
        Assert.AreEqual(LandAndSeaBreeze.Speed(3f), 13f, 1e-4f);
        Assert.AreEqual(3f, WeatherCells.Strength(LandAndSeaBreeze.Speed(3f)), 1e-3f);
        Assert.Greater(LandAndSeaBreeze.LandShape(10f, p), 0.4f, "still blowing at 10 h");
    }

    [Test]
    public void AFifthByThreeKilometresOutNoneByFive()
    {
        var p = PaceSettings.Default;
        p[LandAndSeaBreeze.BreezeKm] = 3f;
        var home = IslandsSeen.Home(Seed);
        float At(float km)
        {
            float r = 0f;
            while (LandAndSeaBreeze.FromShore(home, home.centre + Out * r) < km * 1000f) r += 1f;
            return LandAndSeaBreeze.Of(home, home.centre + Out * r, p[LandAndSeaBreeze.SeaBreezeMost], p).magnitude;
        }
        float atShore = At(0f);
        Assert.Greater(atShore, 7f, "the sea breeze near its full 8 m/s at the shore");
        Assert.Less(At(3f), atShore / 5f, "under a fifth 3 km out");
        Assert.AreEqual(0f, At(5f), 1e-3f, "none 5 km out");
        Assert.Less(At(2f), At(1f));
        Assert.Less(At(1f), At(0.5f));
    }

    [Test]
    public void WholeForAHighIslandHalfForAnAtollOrACayNoneForAnIslet()
    {
        Assert.AreEqual(1f, LandAndSeaBreeze.Share(IslandSeen.Kind.High));
        Assert.AreEqual(0.5f, LandAndSeaBreeze.Share(IslandSeen.Kind.Atoll));
        Assert.AreEqual(0.5f, LandAndSeaBreeze.Share(IslandSeen.Kind.Cay));
        Assert.AreEqual(0f, LandAndSeaBreeze.Share(IslandSeen.Kind.Islet));
        var p = PaceSettings.Default;
        int found = 0;
        for (int i = -6; i <= 6 && found < 3; i++)
            for (int j = -6; j <= 6 && found < 3; j++)
            {
                var plan = IslandsSeen.For(Seed, i, j);
                if (!plan.Any || plan.kind != IslandSeen.Kind.Islet) continue;
                var at = plan.centre + Vector2.right * (LandAndSeaBreeze.ShoreRadius(plan) * plan.stretch + 300f);
                var here = LandAndSeaBreeze.At(Seed, at, p[LandAndSeaBreeze.SeaBreezeMost], p);
                if (here.island != plan) continue;
                Assert.Less(here.breeze.magnitude, 2f, "an islet makes no breeze of its own");
                found++;
            }
    }

    [Test]
    public void TheWeathersWindWinsWhenStrongAndAStormStillsIt()
    {
        var p = PaceSettings.Default;
        var onshore = -Out;
        foreach (float level in new[] { 4f, 4.5f, 5f })
        {
            var weather = new Vector2(Out.y, -Out.x) * LandAndSeaBreeze.Speed(level);
            var felt = LandAndSeaBreeze.Blow(Seed, weather, 0f, Dock, 15f, p);
            Assert.Less((felt - weather).magnitude / weather.magnitude, 0.1f, $"under a tenth added at wind level {level}");
        }
        var light = onshore * 2f;
        Assert.AreEqual(light, LandAndSeaBreeze.Blow(Seed, light, 1f, Dock, 5.5f, p), "in a storm, none");
        Assert.AreEqual(1f, LandAndSeaBreeze.Yields(2f), 1e-4f);
        Assert.AreEqual(0.5f, LandAndSeaBreeze.Yields(3f), 1e-4f, "half given way at wind level 3");
        Assert.AreEqual(0f, LandAndSeaBreeze.Yields(4f), 1e-4f);
    }

    [Test]
    public void AnOlderPaceTakesTheBreezesDefaults()
    {
        var old = new PaceSettings { dayMinutes = 20f, startHour = 10f, weatherPace = 1f, [Storms.StormDays] = 1.5f, [Storms.StormMinutes] = 4f, [Storms.SignMinutes] = 6f, [Storms.HomeKm] = 6f, [Storms.HomeFadeKm] = 4f };
        var filled = old.FilledFrom(PaceSettings.Default);
        Assert.AreEqual(PaceSettings.Default[LandAndSeaBreeze.SeaBreeze], filled[LandAndSeaBreeze.SeaBreeze]);
        Assert.AreEqual(PaceSettings.Default[LandAndSeaBreeze.LandBreezeMost], filled[LandAndSeaBreeze.LandBreezeMost]);
        var none = PaceSettings.Default;
        none[LandAndSeaBreeze.SeaBreeze] = none[LandAndSeaBreeze.LandBreeze] = 0f;
        Assert.AreEqual(Vector2.zero, LandAndSeaBreeze.Blow(Seed, Vector2.zero, 0f, Dock, 15f, none.FilledFrom(PaceSettings.Default)), "0 takes it away");
        var wrapped = PaceSettings.Default;
        wrapped[LandAndSeaBreeze.LandBreezeFrom] = 25f;
        Assert.AreEqual(1f, wrapped.Fit()[LandAndSeaBreeze.LandBreezeFrom], 1e-4f);
    }
}
