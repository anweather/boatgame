using NUnit.Framework;
using UnityEngine;

// The storms of their own (B50): every place meets one about every stormDays, whatever the weather's pace; how long
// one is overhead and how long its signs come before it are as set; none in the quiet start; each comes with its
// signs in order; most are light and about one in five great, not on a beat; the dial scales them, and what a storm
// does rises with its size. The home waters (B55) have none overhead, with storms in sight beyond them, and the
// fronts' wind eased; as stormy as anywhere they are B50's again. From home a storm is in sight (within 30 km) about a
// third of the time, the storms around home coming together (B101).
public class StormTests
{
    const int Seed = 1;

    static PaceSettings Anywhere
    {
        get
        {
            var p = PaceSettings.Default;
            p[Storms.HomeShare] = 1f;
            return p;
        }
    }

    static Vector2[] HomePlaces
    {
        get
        {
            var home = IslandPlan.Home(Seed);
            var wreck = IslandPlan.Wreck(Seed);
            return new[] { home.DockHead, wreck.dockFrom, 0.5f * (home.DockHead + wreck.dockFrom) };
        }
    }

    static readonly Vector2[] Places =
    {
        Vector2.zero, new(8093f, 18685f), new(-23000f, 4100f), new(51234f, -37777f), new(-3999f, -60001f), new(12000f, 6928f),
    };

    [Test]
    public void EveryPlaceMeetsOneAboutEveryInterval()
    {
        var pace = Anywhere;
        double span = 40 * Storms.Period(pace);
        foreach (var at in Places)
        {
            var storms = WeatherAhead.Storms(Seed, at, 0.0, span + Storms.QuietSeconds(pace), pace);
            Assert.That(storms.Count >= 32 && storms.Count <= 48, $"{storms.Count} storms over {at} in 40 intervals");
            for (int i = 1; i < storms.Count; i++)
                Assert.Less(storms[i].arrives - storms[i - 1].arrives, 2.0 * Storms.Period(pace), $"a gap over {at} at {storms[i].arrives}");
        }
    }

    [Test]
    public void TheWeathersPaceDoesNotHurryTheStorms()
    {
        var one = Anywhere;
        var two = one;
        two.weatherPace = 2f;
        var at = Places[1];
        var a = WeatherAhead.Storms(Seed, at, 0.0, 6 * 3600.0, one);
        var b = WeatherAhead.Storms(Seed, at, 0.0, 6 * 3600.0, two);
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++) Assert.AreEqual(a[i].arrives, b[i].arrives, 10.0);
    }

    [Test]
    public void AStormLastsAndIsAnnouncedAsSet()
    {
        foreach (var (over, signs) in new[] { (4f, 6f), (2f, 10f) })
        {
            var pace = PaceSettings.Default;
            pace[Storms.StormMinutes] = over;
            pace[Storms.SignMinutes] = signs;
            var storms = WeatherAhead.Storms(Seed, Places[2], 0.0, 6 * 3600.0, pace);
            Assert.Greater(storms.Count, 5);
            foreach (var st in storms)
            {
                if (double.IsNaN(st.leaves)) continue;
                double lasted = (st.leaves - st.arrives) / 60.0;
                Assert.That(lasted >= over && lasted <= over + 2.0, $"{lasted:0.0} min overhead, set to {over}");
                var seen = WeatherAhead.SignsBefore(Seed, Places[2], st.arrives, pace);
                Assert.IsFalse(seen.Bare, $"the storm at {st.arrives} came bare");
                Assert.IsTrue(seen.InOrder, $"the storm at {st.arrives}: its signs out of order");
                Assert.GreaterOrEqual((st.arrives - seen.First) / 60.0, signs, $"the storm at {st.arrives}");
            }
        }
    }

    [Test]
    public void MostAreLightAndSomeGreatNotOnABeat()
    {
        var pace = PaceSettings.Default;
        var storms = WeatherAhead.Storms(Seed, Places[3], 0.0, 120 * Storms.Period(pace), pace);
        int light = 0, great = 0;
        double last = double.NaN, least = double.MaxValue, most = 0.0;
        foreach (var st in storms)
        {
            string kind = Storms.Kind(st.size);
            if (kind == "light") light++;
            if (kind != "great") continue;
            great++;
            if (!double.IsNaN(last)) { least = System.Math.Min(least, st.arrives - last); most = System.Math.Max(most, st.arrives - last); }
            last = st.arrives;
        }
        Assert.That(great >= 0.1 * storms.Count && great <= 0.3 * storms.Count, $"{great} great of {storms.Count}");
        Assert.GreaterOrEqual(light, storms.Count / 2, $"{light} light of {storms.Count}");
        Assert.Less(least, 0.5 * most, "the gaps between great ones differ");
    }

    [Test]
    public void TheDialScalesEveryStorm()
    {
        foreach (float dial in new[] { 0f, 0.5f })
        {
            var pace = PaceSettings.Default;
            pace[Storms.StormDial] = dial;
            foreach (var st in WeatherAhead.Storms(Seed, Places[3], 0.0, 40 * Storms.Period(pace), pace))
            {
                Assert.LessOrEqual(st.size, dial + 1e-4f, $"a storm of size {st.size} at the dial {dial}");
                Assert.AreNotEqual("great", Storms.Kind(st.size), $"a great storm, size {st.size}, at the dial {dial}");
                if (dial == 0f) Assert.AreEqual(0f, Storms.Flash(st.size, 1f, 1f), "no lightning at the dial 0");
            }
        }
    }

    [Test]
    public void WhatAStormDoesRisesWithItsSize()
    {
        float lastWind = 0f, lastRain = 0f, lastFlash = -1f, lastDark = 0f;
        foreach (float size in new[] { 0.1f, 0.5f, 0.9f })
        {
            var h = new WeatherCells.Local { storm = 1f, size = size };
            float wind = Sky.FeltStrength(new Vector2(4f, 0f), h), flash = Storms.Flash(size, 1f, 1f);
            Assert.Greater(wind, lastWind);
            Assert.Greater(h.Rain, lastRain);
            Assert.Greater(h.Dark, lastDark);
            Assert.Greater(flash, lastFlash);
            lastWind = wind;
            lastRain = h.Rain;
            lastDark = h.Dark;
            lastFlash = flash;
        }
        Assert.AreEqual(0f, Storms.Flash(0.1f, 1f, 1f), "a light storm has no lightning");
        Assert.Greater(Storms.Lead(0.9f, PaceSettings.Default), Storms.Lead(0.1f, PaceSettings.Default), "a great storm's signs begin earlier");
    }

    [Test]
    public void TheStormySeasAreFarFromHome()
    {
        var pace = PaceSettings.Default;
        for (int seed = 1; seed <= 20; seed++)
        {
            var middle = Storms.SeasMiddle(seed, pace);
            foreach (var home in new[] { IslandPlan.Home(seed).DockHead, IslandPlan.Wreck(seed).dockFrom })
                Assert.GreaterOrEqual((home - middle).magnitude, Storms.SeasRadius(pace) + 8000f, $"seed {seed}: home at {home}, the stormy seas' middle at {middle}");
        }
    }

    [Test]
    public void AStormIsNearlyAlwaysOverTheStormySeas()
    {
        var pace = PaceSettings.Default;
        var middle = Storms.SeasMiddle(Seed, pace);
        double from = Storms.QuietSeconds(pace), span = 6 * 3600.0, over = 0.0;
        foreach (var st in WeatherAhead.Storms(Seed, middle, from, span, pace)) over += (double.IsNaN(st.leaves) ? from + span : st.leaves) - System.Math.Max(st.arrives, from);
        Assert.That(over / span >= 0.7 && over / span <= 0.9, $"a storm overhead {over / span:P0} of the time");
        var none = pace;
        none[Storms.SeasShare] = 0f;
        Assert.AreEqual(0f, Storms.Seas(middle, middle, none), "with how stormy at 0 there are none");
    }

    [Test]
    public void NoneInTheQuietStart()
    {
        var home = IslandPlan.Home(Seed);
        var wreck = IslandPlan.Wreck(Seed);
        foreach (float days in new[] { 1f, 3f })
        {
            var pace = Anywhere;
            pace[Storms.QuietDays] = days;
            foreach (var at in new[] { home.DockHead, wreck.dockFrom, Places[1] })
            {
                var storms = WeatherAhead.Storms(Seed, at, 0.0, Storms.QuietSeconds(pace) + 3 * Storms.Period(pace), pace);
                Assert.Greater(storms.Count, 0);
                Assert.Greater(storms[0].arrives, Storms.QuietSeconds(pace), $"none over {at} in {days} quiet days");
            }
        }
    }

    [Test]
    public void NoStormOverTheHomeWatersButWhenAsStormyAsAnywhere()
    {
        foreach (var at in HomePlaces)
        {
            Assert.AreEqual(0, WeatherAhead.Storms(Seed, at, 0.0, 40 * Storms.Period(PaceSettings.Default), PaceSettings.Default).Count, $"a storm over {at}");
            int anywhere = WeatherAhead.Storms(Seed, at, 0.0, 40 * Storms.Period(Anywhere), Anywhere).Count;
            Assert.That(anywhere >= 32 && anywhere <= 48, $"{anywhere} storms over {at} as stormy as anywhere");
        }
        var half = PaceSettings.Default;
        half[Storms.HomeShare] = 0.5f;
        int some = WeatherAhead.Storms(Seed, HomePlaces[0], 0.0, 40 * Storms.Period(half), half).Count;
        Assert.That(some >= 8 && some <= 32, $"{some} storms over the village at half as stormy");
    }

    [Test]
    public void StormsStandOnTheHorizonFromHome()
    {
        var pace = PaceSettings.Default;
        var at = HomePlaces[0];
        var s = new WeatherCells.Systems();
        int samples = 0, seen = 0;
        for (double t = Storms.QuietSeconds(pace); t < Storms.QuietSeconds(pace) + 6 * 3600.0; t += 120.0)
        {
            Storms.Gather(Seed, pace.Weather(t), pace, at, 60000f, s);
            bool any = false;
            for (int k = 0; k < Storms.Count(s) && !any; k++)
                any = s.sites[k].towers >= WeatherAhead.TowersAt && (s.sites[k].at - at).magnitude <= 60000f;
            samples++;
            if (any) seen++;
        }
        Assert.GreaterOrEqual(seen, samples / 2, $"towers in sight {seen} of {samples} times");
    }

    static (double share, double clearMost, double stormyMost, int stretches) InSightWithin30Km(Vector2 at, double from, double span, PaceSettings pace)
    {
        const double step = 60.0;
        var s = new WeatherCells.Systems();
        int samples = 0, seen = 0, clear = 0, stormy = 0, clearMost = 0, stormyMost = 0, stretches = 0;
        for (double t = from; t < from + span; t += step)
        {
            Storms.Gather(Seed, pace.Weather(t), pace, at, 30000f, s);
            bool any = false;
            for (int k = 0; k < Storms.Count(s) && !any; k++)
                any = s.sites[k].towers >= WeatherAhead.TowersAt && (s.sites[k].at - at).magnitude <= 30000f;
            samples++;
            if (any)
            {
                seen++;
                if (stormy == 0) stretches++;
                clear = 0;
                stormyMost = System.Math.Max(stormyMost, ++stormy);
            }
            else
            {
                stormy = 0;
                clearMost = System.Math.Max(clearMost, ++clear);
            }
        }
        return ((double)seen / samples, clearMost * step, stormyMost * step, stretches);
    }

    [Test]
    public void FromHomeAStormIsInSightAboutAThirdOfTheTime()
    {
        var pace = PaceSettings.Default;
        double quiet = Storms.QuietSeconds(pace), day = pace.DaySeconds;
        foreach (var at in HomePlaces)
        {
            var (share, clearMost, stormyMost, stretches) = InSightWithin30Km(at, quiet, 3 * day, pace);
            Assert.That(share >= 0.25 && share <= 0.4, $"from {at} a storm within 30 km {share:P1} of three days");
            Assert.GreaterOrEqual(stretches, 2, $"from {at} the storms in sight come in {stretches} stretches");
            Assert.Less(stormyMost, day, $"from {at} the longest stretch with one in sight {stormyMost / 60:0} min");
            Assert.Less(clearMost, 1.5 * day, $"from {at} the longest clear stretch {clearMost / 60:0} min");
            var (longer, _, _, _) = InSightWithin30Km(at, quiet, 60 * day, pace);
            Assert.That(longer >= 0.25 && longer <= 0.4, $"from {at} a storm within 30 km {longer:P1} of sixty days");
        }
        var apart = pace;
        apart[Storms.HomeSightKm] = 0f;
        Assert.Greater(InSightWithin30Km(HomePlaces[0], quiet, 3 * day, apart).share, 0.9, "each storm at its own time");
    }

    [Test]
    public void AsStormyAsAnywhereTheStormsAroundHomeKeepTheirOwnTimes()
    {
        var at = HomePlaces[0] + new Vector2(0f, 12000f);
        var together = WeatherAhead.Storms(Seed, at, 0.0, 20 * Storms.Period(PaceSettings.Default), PaceSettings.Default);
        var apart = PaceSettings.Default;
        apart[Storms.HomeSightKm] = 0f;
        var own = WeatherAhead.Storms(Seed, at, 0.0, 20 * Storms.Period(apart), apart);
        Assert.That(System.Math.Abs(together.Count - own.Count) <= 2, $"{together.Count} storms 12 km off together, {own.Count} each at its own time");
        var anywhere = Anywhere;
        anywhere[Storms.HomeSightKm] = 0f;
        Assert.AreEqual(WeatherAhead.Storms(Seed, at, 0.0, 20 * Storms.Period(Anywhere), Anywhere).Count, WeatherAhead.Storms(Seed, at, 0.0, 20 * Storms.Period(anywhere), anywhere).Count, "as stormy as anywhere, no storm moves");
    }

    [Test]
    public void TheFrontsWindIsEasedAtHome()
    {
        var s = new WeatherCells.Systems();
        var at = HomePlaces[0];
        Storms.Gather(Seed, 0.0, PaceSettings.Default, at, 1000f, s);
        var gale = new Vector2(25f, 0f);
        Assert.Less(WeatherCells.Strength(Storms.Calmed(gale, at, s).magnitude), 4f, "a gale at home");
        Assert.AreEqual(new Vector2(10f, 0f), Storms.Calmed(new Vector2(10f, 0f), at, s), "a fair wind at home");
        var far = at + new Vector2(0f, 12000f);
        Storms.Gather(Seed, 0.0, PaceSettings.Default, far, 1000f, s);
        Assert.AreEqual(gale, Storms.Calmed(gale, far, s), "a gale 12 km off");
        Storms.Gather(Seed, 0.0, Anywhere, at, 1000f, s);
        Assert.AreEqual(gale, Storms.Calmed(gale, at, s), "a gale at home as stormy as anywhere");
    }

    [Test]
    public void EachStormFlashesAsItsKindAndStrengthSay()
    {
        var pace = Anywhere;
        var s = new WeatherCells.Systems();
        var heights = new System.Collections.Generic.Dictionary<int, (float size, float height, double first, double last)>();
        double from = Storms.QuietSeconds(pace), to = from + 6 * pace.DaySeconds;
        var seas = Storms.SeasMiddle(Seed, pace);
        foreach (var at in Places)
            for (double t = from; t < to; t += 10.0)
            {
                Storms.Gather(Seed, pace.Weather(t), pace, at, 12000f, s);
                for (int k = 0; k < Storms.Count(s); k++)
                {
                    var site = s.sites[k];
                    if (site.towers <= 0f || (site.at - at).magnitude > 12000f || Storms.Seas(site.at, seas, pace) > 0f) continue;
                    if (!heights.TryGetValue(site.key, out var was)) was.first = t;
                    heights[site.key] = (site.size, Mathf.Max(was.height, Storms.FlashesAMinute(site.flash)), was.first, t);
                }
            }
        int none = 0, rare = 0, middling = 0, great = 0;
        foreach (var (size, height, first, last) in heights.Values)
        {
            string kind = Storms.Kind(size);
            if (height <= 0f) none++;
            if (first <= from || last >= to - 10.0) continue;
            if (size < 0.2f) Assert.AreEqual(0f, height, $"a weak storm of size {size} flashes");
            else if (kind == "light") { Assert.LessOrEqual(height, 1f, $"a light storm of size {size}"); rare++; }
            else if (kind == "middling") { Assert.That(height >= 0.4f && height <= 5f, $"a middling storm of size {size}: {height} a minute"); middling++; }
            else { Assert.That(height >= 10f && height <= Storms.MostFlashesAMinute, $"a great storm of size {size}: {height} a minute"); great++; }
        }
        TestContext.WriteLine($"{heights.Count} storms: {none} with no lightning, {rare} light ones flashing rarely, {middling} middling, {great} great");
        Assert.Greater(none, 0, "some storms never flash");
        Assert.Greater(rare, 0, "some flash rarely");
        Assert.Greater(great, 0, "some are great");
        Assert.Greater(Storms.Flash(0.9f, Storms.Heart(120f, 240f), 0f), 1.8f * Storms.Flash(0.9f, Storms.Heart(0f, 240f), 0f), "a storm flashes most in its heart");
        Assert.LessOrEqual(Storms.FlashesAMinute(Storms.Flash(1f, 1f, 1f)) * 2.4f / 60f, 1f, "a spell holds the most flashes");
    }
}
