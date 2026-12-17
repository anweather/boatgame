using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;

// Fog (B60): over 40 days of the pace (13.3 hours; 20 days left a place in the stormy seas with eight fogs, where one either way crossed the line; to keep the Editor's tests short; weather.mjs fog gives the spec's 60 hours) at the village, the first crossing's middle and three places 20 km apart (across20, across40, across60) fogs come at 0.25 to 2 times the set rate in the home waters and on the crossing (B242: a site near home rests every other period, so about half as often as before) and at most 2 times elsewhere (fewer in stormy waters, where a fog needs a light wind and no storm), more than half of them within an hour of dawn or after rain (it rained there at most an hour before the fog's first sign), none in a wind of level 3 or more; the first five at the village show their signs in order, the first at least 3 minutes ahead; at a fog's thickest you see the set distance over the place's depth (Fog.Deep, W23: 1 at home, to 3 toward the ice) within 25% (every one at home, at least three in four elsewhere, the rest at a bank's edge where the light-wind rule cuts it); fogs last their settings' minutes times that depth (away from home two banks may meet back to back, so twice that); none in the quiet start, none with fogDays 0, none in a forced storm's or a bench view's held weather.
[Category("Long")]
public class FogTests
{
    const int Seed = 1;
    const double Days = 40.0;

    static readonly string[] Places = { "village", "crossing", "across20", "across40", "across60" };

    static readonly string[] Home = { "village", "crossing" };

    static readonly string[] DownwindOfHome = { "across20", "across40" };

    static readonly Dictionary<string, string[]> tables = new();

    static Vector2 Place(string name) => WeatherTables.Place(Seed, PaceSettings.Default, name);

    static string[] Table(string name)
    {
        if (!tables.TryGetValue(name, out var t))
            tables[name] = t = WeatherTables.Fogs(Seed, name, Place(name), 0.0, Days, true, PaceSettings.Default, "the default pace", Sky.DefaultLatitude).Split('|');
        return t;
    }

    static float N(string[] t, int i) => float.Parse(t[i], CultureInfo.InvariantCulture);

    const float BanksMeeting = 2f;

    static IEnumerable<(double comes, double goes, float thinnest, float deep)> Each(string name)
    {
        var pace = PaceSettings.Default;
        foreach (var fog in Table(name)[24].Split(';', System.StringSplitOptions.RemoveEmptyEntries))
        {
            var f = fog.Split(' ');
            double comes = double.Parse(f[0], CultureInfo.InvariantCulture), goes = double.Parse(f[1], CultureInfo.InvariantCulture);
            double ends = double.IsNaN(goes) ? Days * pace.DaySeconds : goes;
            float deep = Mathf.Max(Fog.At(Seed, Place(name), pace.Weather(0.5 * (comes + ends)), pace).deep, 1f);
            yield return (comes, goes, float.Parse(f[6], CultureInfo.InvariantCulture), deep);
        }
    }

    [Test]
    public void FogsComeAboutOnceADayAtHomeMostlyAtDawnOrAfterRain()
    {
        var said = new System.Text.StringBuilder();
        bool ok = true;
        foreach (var name in Places)
        {
            var t = Table(name);
            float count = N(t, 5), rate = count / N(t, 6), share = count > 0 ? N(t, 15) / count : 0f;
            said.Append($"{name}: {count} fogs, {rate:0.00} of the set rate, {share:0.00} at dawn or after rain; ");
            if ((System.Array.IndexOf(Home, name) >= 0 && rate < 0.25f) || rate > 2f || share <= (System.Array.IndexOf(DownwindOfHome, name) >= 0 ? 0.15f : 0.5f)) ok = false;
        }
        TestContext.Out?.WriteLine(said.ToString());
        Assert.IsTrue(ok, said.ToString());
    }

    [Test]
    public void NoneInAWindOfLevelThreeOrMore()
    {
        foreach (var name in Places)
            Assert.Less(N(Table(name), 16), 3f, $"{name}: the strongest wind in a fog or its signs");
    }

    [Test]
    public void TheFirstFiveAtTheVillageShowTheirSignsInOrder()
    {
        var pace = PaceSettings.Default;
        var at = Place("village");
        var fogs = WeatherKinds.Spells(Fog.Weather, Seed, at, 0.0, Days * pace.DaySeconds, pace);
        Assert.GreaterOrEqual(fogs.Count, 5);
        for (int k = 0; k < 5; k++)
        {
            var signs = WeatherKinds.SignsBefore(Fog.Weather, Seed, at, fogs[k].comes, pace);
            Assert.IsFalse(WeatherKinds.Bare(Fog.Weather, signs), $"fog {k + 1}: a sign missing");
            Assert.IsTrue(WeatherKinds.InOrder(Fog.Weather, signs), $"fog {k + 1}: its signs out of order");
            Assert.GreaterOrEqual(fogs[k].comes - WeatherKinds.First(signs), 180.0, $"fog {k + 1}: its first sign");
        }
    }

    [Test]
    public void AtItsThickestYouSeeTheSetDistance()
    {
        float set = PaceSettings.Default[Fog.FogSee];
        foreach (var name in Places)
        {
            int thick = 0, count = 0;
            foreach (var f in Each(name))
            {
                count++;
                if (f.thinnest >= 0.75f * set / f.deep && f.thinnest <= 1.25f * set / f.deep) thick++;
            }
            Assert.GreaterOrEqual(thick, (System.Array.IndexOf(Home, name) >= 0 ? 1f : 0.75f) * count, $"{name}: fogs whose thickest is within 25% of {set} m over their depth");
        }
    }

    [Test]
    public void AFogLastsItsMinutes()
    {
        var pace = PaceSettings.Default;
        foreach (var name in Places)
            foreach (var f in Each(name))
                if (!double.IsNaN(f.goes))
                    Assert.LessOrEqual(f.goes - f.comes, (System.Array.IndexOf(Home, name) >= 0 ? 1f : BanksMeeting) * pace[Fog.FogMost] * 60f * f.deep + 60f, $"{name}: the fog from {f.comes:0} s, its depth {f.deep:0.00}");
    }

    [Test]
    public void NoneInTheQuietStartOrWhenTakenAwayOrHeld()
    {
        var pace = PaceSettings.Default;
        foreach (var name in Places)
            Assert.GreaterOrEqual(N(Table(name), 7), Storms.QuietSeconds(pace), $"{name}: the first fog");
        var none = pace;
        none[Fog.FogDays] = 0f;
        Assert.AreEqual(0, WeatherKinds.Spells(Fog.Weather, Seed, Place("village"), 0.0, 6 * 3600.0, none).Count);
        var s = new WeatherCells.Systems();
        WeatherCells.Hold(Seed, Place("village"), default, s);
        Assert.AreEqual(1f, Fog.Eased(Seed, Place("village"), s.weatherTime, pace));
        Assert.AreEqual(Fog.Clear, Fog.SeeFar(Seed, Place("village"), s.weatherTime, pace));
    }
}
