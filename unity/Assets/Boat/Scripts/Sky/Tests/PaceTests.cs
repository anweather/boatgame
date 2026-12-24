using NUnit.Framework;
using UnityEngine;

// The world's pace (B43): the defaults give the world the clock gave it before, a day as long as it is set to, the
// weather twice as soon at twice the pace, a storm when asked for, and a save keeps the pace it was made with.
public class PaceTests
{
    const int Seed = 1;

    static Vector2 Crossing()
    {
        var wreck = IslandPlan.Wreck(Seed);
        var home = IslandPlan.Home(Seed);
        return 0.5f * (wreck.dockFrom + home.DockHead);
    }

    static Vector2 InAStormLane()
    {
        var ahead = WeatherCells.Steering(Seed);
        return IslandPlan.Home(Seed).DockHead - new Vector2(ahead.y, -ahead.x) * 32000f;
    }

    [Test]
    public void TheDefaultsChangeNothing()
    {
        var p = PaceSettings.Default.Fit();
        Assert.AreEqual(PaceSettings.Default, p);
        Assert.AreEqual(50f, (float)(p.DaySeconds / 24.0), "a day of 20 minutes (B50)");
        for (double world = 0.0; world < 20000.0; world += 123.456789)
        {
            Assert.AreEqual(world, p.Weather(world), "the weather's time is the world's");
            foreach (float shift in new[] { 0f, 1.5f, -3.25f })
                Assert.AreEqual(world / (50f * 24f) + (7f + shift) / 24.0, p.Days(world, shift), "the day as long as set");
        }
    }

    [Test]
    public void ADayIsAsLongAsItIsSet()
    {
        var p = PaceSettings.Default;
        p.dayMinutes = 10f;
        for (double world = 0.0; world < 5000.0; world += 97.0)
            Assert.AreEqual(p.HourAt(world, 0f), p.HourAt(world + 600.0, 0f), 1e-3f);
        Assert.AreEqual(7f, p.HourAt(0.0, 0f), 1e-4f, "a new world begins at 7:00 (B106)");
        Assert.AreEqual(13f, p.HourAt(150.0, 0f), 1e-4f, "a quarter of the day in a quarter of 600 s");
    }

    [Test]
    public void TwiceThePaceBringsTheWindTwiceAsSoon()
    {
        var one = PaceSettings.Default;
        one[Storms.QuietDays] = 100f;
        one[Storms.HomeShare] = 1f;
        one[FairStart.Minutes] = 0f;
        var two = one;
        two.weatherPace = 2f;
        double atOne = WeatherAhead.FirstReaches(Seed, Crossing(), 0.0, 3.9f, one, 4 * 3600.0, 2.0);
        double atTwo = WeatherAhead.FirstReaches(Seed, Crossing(), 0.0, 3.9f, two, 2 * 3600.0, 2.0);
        Assert.IsFalse(double.IsNaN(atOne), "the wind reaches 3.9 in the first hours");
        Assert.AreEqual(atOne / 2.0, atTwo, 2.0);
    }

    [Test]
    public void AStormComesWhenAskedFor()
    {
        var place = InAStormLane();
        var pace = PaceSettings.Default;
        double now = 100.0;
        double onset = WeatherAhead.NextStorm(Seed, place, now, 600f, pace);
        Assert.IsFalse(double.IsNaN(onset), "a storm in the next hours");
        pace.weatherStart = pace.Weather(onset) - (now + 600.0) * pace.weatherPace;
        var s = new WeatherCells.Systems();
        Assert.Less(WeatherAhead.At(Seed, place, now, pace, 0f, 15f, s).storm, WeatherAhead.StormOverhead, "no storm now");
        Assert.Less(WeatherAhead.At(Seed, place, now + 590.0, pace, 0f, 15f, s).storm, WeatherAhead.StormOverhead, "none 10 s before");
        Assert.GreaterOrEqual(WeatherAhead.At(Seed, place, now + 600.5, pace, 0f, 15f, s).storm, WeatherAhead.StormOverhead, "a storm at 600 s");
    }

    [Test]
    public void ASaveKeepsItsPace()
    {
        var pace = new PaceSettings { dayMinutes = 10f, startHour = 7f, weatherPace = 2f, weatherStart = 1234.5, [Storms.StormDays] = 2f, [Storms.StormMinutes] = 5f, [Storms.SignMinutes] = 8f, [Storms.QuietDays] = 0.5f, [Storms.GreatShare] = 0.4f, [Storms.StormDial] = 0.5f, [Storms.SeasKm] = 30f, [Storms.SeasWideKm] = 8f, [Storms.SeasShare] = 0.6f, [Storms.SeasGreat] = 0.5f, [Storms.HomeKm] = 3f, [Storms.HomeFadeKm] = 2f, [Storms.HomeShare] = 0.25f };
        var save = new SaveGame { world = 500.0, pace = pace.Record, weather = pace.Kept() };
        var read = SaveGame.Parse(JsonUtility.ToJson(save), new UnitySaveJson(), out string problem);
        Assert.IsNull(problem);
        Assert.AreEqual(pace, PaceSettings.Of(read.pace, read.weather));
        Assert.IsTrue(PaceSettings.Of(read.pace, read.weather).Given);
        var old = SaveGame.Parse("{\"version\":3,\"world\":500.0}", new UnitySaveJson(), out problem);
        Assert.IsNull(problem);
        Assert.IsFalse(PaceSettings.Of(old.pace, old.weather).Given, "a save from before there was a pace has none, and the world's own is kept");
    }

    [Test]
    public void ASaveFromBeforeTheMorningStartKeepsItsHour()
    {
        var old = SaveGame.Parse("{\"version\":10,\"world\":500.0,\"pace\":{\"dayMinutes\":20.0,\"startHour\":10.0,\"weatherPace\":1.0,\"weatherStart\":0.0}}", new UnitySaveJson(), out string problem);
        Assert.IsNull(problem);
        var was = Pace.Settings;
        try
        {
            Pace.Use(PaceSettings.Default);
            Assert.AreEqual(PaceSettings.NewWorldHour, Pace.Settings.HourAt(0.0, 0f), 1e-4f, "a new world begins at 7:00 (B106)");
            Pace.Use(PaceSettings.Of(old.pace, old.weather));
            Assert.AreEqual(10f, Pace.Settings.startHour, "the save's own start");
            Assert.AreEqual(20f, Pace.Settings.HourAt(old.world, 0f), 1e-3f, "500 s into a 10:00 world is 20:00, as when it was saved");
        }
        finally { Pace.Use(was); }
    }

    [Test]
    public void ASaveFromBeforeTheStormsKeepsTheWorldsStorms()
    {
        var old = SaveGame.Parse("{\"version\":5,\"world\":500.0,\"pace\":{\"dayMinutes\":10.0,\"startHour\":7.0,\"weatherPace\":2.0,\"weatherStart\":1234.5}}", new UnitySaveJson(), out string problem);
        Assert.IsNull(problem);
        Assert.IsTrue(PaceSettings.Of(old.pace, old.weather).Given);
        Assert.IsFalse(PaceSettings.Of(old.pace, old.weather).KindGiven(Storms.Weather));
        var was = Pace.Settings;
        try
        {
            var world = PaceSettings.Default;
            world[Storms.StormDays] = 2.5f;
            world[Storms.QuietDays] = 0.5f;
            Pace.Use(world);
            Pace.Use(PaceSettings.Of(old.pace, old.weather));
            Assert.AreEqual(10f, Pace.Settings.dayMinutes);
            Assert.AreEqual(2.5f, Pace.Settings[Storms.StormDays], "the world's own storms");
            Assert.AreEqual(0.5f, Pace.Settings[Storms.QuietDays]);
            Assert.AreEqual(PaceSettings.Default[Storms.StormMinutes], Pace.Settings[Storms.StormMinutes]);
        }
        finally { Pace.Use(was); }
    }

    [Test]
    public void ASaveFromBeforeTheHomeWatersKeepsTheWorlds()
    {
        var old = SaveGame.Parse("{\"version\":6,\"world\":500.0,\"pace\":{\"dayMinutes\":10.0,\"startHour\":7.0,\"weatherPace\":2.0,\"weatherStart\":1234.5,\"stormDays\":2.0,\"stormMinutes\":5.0,\"signMinutes\":8.0,\"quietDays\":0.5}}", new UnitySaveJson(), out string problem);
        Assert.IsNull(problem);
        Assert.IsTrue(PaceSettings.Of(old.pace, old.weather).KindGiven(Storms.Weather));
        Assert.IsFalse(PaceSettings.Of(old.pace, old.weather).KindGiven(WeatherKinds.Named("home-waters")));
        var was = Pace.Settings;
        try
        {
            var world = PaceSettings.Default;
            world[Storms.HomeShare] = 0.5f;
            Pace.Use(world);
            Pace.Use(PaceSettings.Of(old.pace, old.weather));
            Assert.AreEqual(2f, Pace.Settings[Storms.StormDays], "the save's storms");
            Assert.AreEqual(0.5f, Pace.Settings[Storms.HomeShare], "the world's home waters");
            Assert.AreEqual(PaceSettings.Default[Storms.HomeKm], Pace.Settings[Storms.HomeKm]);
            Assert.AreEqual(PaceSettings.Default[Storms.HomeFadeKm], Pace.Settings[Storms.HomeFadeKm]);
        }
        finally { Pace.Use(was); }
    }
}
