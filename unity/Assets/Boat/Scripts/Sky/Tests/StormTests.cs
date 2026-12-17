using NUnit.Framework;
using UnityEngine;

// The storms of their own (B50): every place meets one about every stormDays, whatever the weather's pace; how long
// one is overhead and how long its signs come before it are as set; none in the quiet start; each comes with its
// signs in order; most are light and about one in five great, not on a beat; the dial scales them, and what a storm
// does rises with its size. The home waters (B55) have none overhead, with storms in sight beyond them, and the
// fronts' wind eased; as stormy as anywhere they are B50's again. From home a storm is in sight (within 30 km) about a
// third of the time, the storms around home coming together (B101). Each storm drifts downwind at its kind's speed, the same on
// a second run, and near home turns aside or dies rather than come nearer than its site (B105). Every storm has its own
// id, set by its site, its period and the seed (B109). The gaps between storms over a place vary from the seed, two close
// together or a long lull, at the same rate (B142).
public class StormTests
{
    const int Seed = 1;

    static PaceSettings Anywhere
    {
        get
        {
            var p = PaceSettings.Default;
            p[Storms.HomeShare] = 1f;
            p[Storms.LaneShare] = 1f;
            p[AfternoonStorms.Share] = 0f;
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
    [Category("Long")]
    public void EveryPlaceMeetsOneAboutEveryInterval()
    {
        var pace = Anywhere;
        double span = 40 * Storms.Period(pace);
        foreach (var at in Places)
        {
            var storms = WeatherAhead.Storms(Seed, at, 0.0, span + Storms.QuietSeconds(pace), pace);
            Assert.That(storms.Count >= 16 && storms.Count <= 36, $"{storms.Count} storms over {at} in 40 intervals");
            double least = double.MaxValue, most = 0.0;
            for (int i = 1; i < storms.Count; i++)
            {
                double gap = storms[i].arrives - storms[i - 1].arrives;
                least = System.Math.Min(least, gap);
                most = System.Math.Max(most, gap);
            }
            TestContext.Out?.WriteLine($"{storms.Count} storms over {at}: the gaps {least / 60.0:0.0} to {most / 60.0:0.0} min, a period {Storms.Period(pace) / 60.0:0} min");
            Assert.Less(least, 0.75 * Storms.Period(pace), $"no two storms close together over {at}");
            Assert.Greater(most, 1.5 * Storms.Period(pace), $"no long lull over {at}");
            Assert.Less(most, 8.0 * Storms.Period(pace), $"a lull too long over {at}: a disc passes over a place or beside it, so its storms come more unevenly than one a period");
        }
    }

    [Test]
    public void TheGapsVaryAtTheSameRate()
    {
        var pace = Anywhere;
        double period = Storms.Period(pace), seasPeriod = 1300.0, span = 30 * pace.DaySeconds;
        var places = new[] { ("village", IslandPlan.Home(Seed).DockHead, period), ("across20", Places[1], period), ("across60", new Vector2(23959f, 55403f), period), ("seas", Storms.SeasMiddle(Seed, pace), seasPeriod) };
        foreach (var (name, at, expected) in places)
        {
            var storms = WeatherAhead.Storms(Seed, at, 0.0, span, pace);
            var gaps = new System.Collections.Generic.List<double>();
            for (int i = 1; i < storms.Count; i++) gaps.Add(storms[i].arrives - storms[i - 1].arrives);
            double mean = 0.0, spread = 0.0;
            foreach (var g in gaps) mean += g;
            mean /= gaps.Count;
            foreach (var g in gaps) spread += (g - mean) * (g - mean);
            spread = System.Math.Sqrt(spread / gaps.Count);
            var bins = new int[8];
            foreach (var g in gaps) bins[System.Math.Min((int)(g / (0.25 * expected)), 7)]++;
            TestContext.Out?.WriteLine($"{name}: {storms.Count} storms in 30 days, the mean gap {mean / 60.0:0.0} min (set {expected / 60.0:0.0}), spread {spread / 60.0:0.0} min, the gaps by quarters of it {string.Join(" ", bins)}");
            Assert.That(mean / expected >= 0.9 && mean / expected <= 2.2, $"{name}: the mean gap {mean / expected:0.00} of the set");
            Assert.Greater(spread, 0.05 * expected, $"{name}: the gaps all alike");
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
        foreach (var (over, signs) in new[] { (4f, 6f), (8f, 10f) })
        {
            var pace = Anywhere;
            pace[Storms.StormMinutes] = over;
            pace[Storms.SignMinutes] = signs;
            var storms = WeatherAhead.Storms(Seed, Places[2], 0.0, 12 * 3600.0, pace);
            Assert.Greater(storms.Count, 3);
            double longest = 0.0, left = double.NegativeInfinity;
            foreach (var st in storms)
            {
                double before = left;
                bool clearBefore = st.arrives - before > pace[Storms.SignMinutes] * 60.0 + 1800.0;
                left = double.IsNaN(st.leaves) ? double.PositiveInfinity : System.Math.Max(left, st.leaves);
                if (double.IsNaN(st.leaves)) continue;
                double lasted = (st.leaves - st.arrives) / 60.0, most = Mathf.Max(over * 60f, Storms.Crossing(st.size)) / 60.0;
                longest = System.Math.Max(longest, lasted);
                Assert.LessOrEqual(lasted, most + 2.0, $"{lasted:0.0} min overhead, its disc crossing in {Storms.Crossing(st.size) / 60f:0.0} and set to {over}");
                var seen = WeatherAhead.SignsBefore(Seed, Places[2], st.arrives, pace);
                Assert.IsFalse(seen.Bare, $"the storm at {st.arrives} came bare");
                if (clearBefore && seen.towers > st.arrives - 1800.0 + 1.0) Assert.IsTrue(seen.InOrder, $"the storm at {st.arrives} (set {over} min): its signs out of order, the high veil at {seen.high:0}, the grey at {seen.mid:0}, the towers at {seen.towers:0}, the one before left at {before:0}");
                Assert.GreaterOrEqual((st.arrives - seen.First) / 60.0, signs, $"the storm at {st.arrives}");
            }
            Assert.GreaterOrEqual(longest, over, $"no storm stood overhead its set {over} min");
        }
    }

    [Test]
    public void MostAreLightAndSomeGreatNotOnABeat()
    {
        var pace = PaceSettings.Default;
        pace[AfternoonStorms.Share] = 0f;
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
        Assert.GreaterOrEqual(light, 0.4 * storms.Count, $"{light} light of {storms.Count} met: most storms are light, but a light storm's disc is the smallest, so a place meets a little fewer of them than are born");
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

    [Test, Category("Long")]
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
    [Category("Long")]
    public void NoStormOverTheHomeWatersButWhenAsStormyAsAnywhere()
    {
        foreach (var at in HomePlaces)
        {
            Assert.AreEqual(0, WeatherAhead.Storms(Seed, at, 0.0, 40 * Storms.Period(PaceSettings.Default), PaceSettings.Default).Count, $"a storm over {at}");
            int anywhere = WeatherAhead.Storms(Seed, at, 0.0, 40 * Storms.Period(Anywhere), Anywhere).Count;
            Assert.That(anywhere >= 16 && anywhere <= 36, $"{anywhere} storms over {at} as stormy as anywhere");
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
        double quiet = Storms.QuietSeconds(pace), day = pace.DaySeconds, period = Storms.Period(pace);
        foreach (var at in HomePlaces)
        {
            var (share, clearMost, stormyMost, stretches) = InSightWithin30Km(at, quiet, 2 * period, pace);
            TestContext.Out?.WriteLine($"from {at} a storm within 30 km {share:P1} of two periods, the longest clear {clearMost / 60:0} min, the longest in sight {stormyMost / 60:0} min");
            Assert.That(share >= 0.25 && share <= 0.55, $"from {at} a storm within 30 km {share:P1} of two periods");
            Assert.GreaterOrEqual(stretches, 2, $"from {at} the storms in sight come in {stretches} stretches");
            Assert.Less(stormyMost, 1.5 * day, $"from {at} the longest stretch with one in sight {stormyMost / 60:0} min");
            Assert.Less(clearMost, period, $"from {at} the longest clear stretch {clearMost / 60:0} min");
            var (longer, _, _, _) = InSightWithin30Km(at, quiet, 40 * period, pace);
            TestContext.Out?.WriteLine($"from {at} a storm within 30 km {longer:P1} of forty periods");
            Assert.That(longer >= 0.25 && longer <= 0.55, $"from {at} a storm within 30 km {longer:P1} of forty periods");
        }
        var apart = pace;
        apart[Storms.HomeSightKm] = 0f;
        Assert.Greater(InSightWithin30Km(HomePlaces[0], quiet, 2 * period, apart).share, 0.9, "each storm at its own time");
    }

    [Test]
    public void TwelveKmOffHomeTheStormsComeTogetherAsOftenAsOnTheOpenSea()
    {
        var at = HomePlaces[0] + new Vector2(0f, 12000f);
        int open = 0;
        foreach (var place in Places) open += WeatherAhead.Storms(Seed, place, 0.0, 20 * Storms.Period(Anywhere), Anywhere).Count;
        float each = open / (float)Places.Length;
        var together = WeatherAhead.Storms(Seed, at, 0.0, 20 * Storms.Period(PaceSettings.Default), PaceSettings.Default);
        var apart = PaceSettings.Default;
        apart[Storms.HomeSightKm] = 0f;
        var own = WeatherAhead.Storms(Seed, at, 0.0, 20 * Storms.Period(apart), apart);
        TestContext.Out?.WriteLine($"{together.Count} storms 12 km off home together, {own.Count} each at its own time, {each:0.0} a place over the open sea");
        Assert.That(together.Count >= 0.5f * each && together.Count <= 1.5f * each, $"{together.Count} storms 12 km off together against {each:0.0} over the open sea: the home storms come together, since each at its own time ({own.Count}) leaves the water 12 km off far calmer than the open sea");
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
                    if (site.towers <= 0f || (site.ground - at).magnitude > 12000f || Storms.Seas(site.ground, seas, pace) > 0f) continue;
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
        TestContext.Out?.WriteLine($"{heights.Count} storms: {none} with no lightning, {rare} light ones flashing rarely, {middling} middling, {great} great");
        Assert.Greater(none, 0, "some storms never flash");
        Assert.Greater(rare, 0, "some flash rarely");
        Assert.Greater(great, 0, "some are great");
        Assert.Greater(Storms.Flash(0.9f, Storms.Heart(120f, 240f), 0f), 1.8f * Storms.Flash(0.9f, Storms.Heart(0f, 240f), 0f), "a storm flashes most in its heart");
        Assert.LessOrEqual(Storms.FlashesAMinute(Storms.Flash(1f, 1f, 1f)) * 2.4f / 60f, 1f, "a spell holds the most flashes");
    }

    static System.Collections.Generic.List<(int key, float size, System.Collections.Generic.List<(double t, Vector2 at, float towers, float storm)> track)> Tracks(PaceSettings pace, Vector2 around, float within, double from, double span)
    {
        var s = new WeatherCells.Systems();
        var byKey = new System.Collections.Generic.Dictionary<(int, Vector2), int>();
        var all = new System.Collections.Generic.List<(int key, float size, System.Collections.Generic.List<(double t, Vector2 at, float towers, float storm)> track)>();
        for (double t = from; t < from + span; t += 60.0)
        {
            Storms.Gather(Seed, pace.Weather(t), pace, around, within, s);
            for (int k = 0; k < Storms.Count(s); k++)
            {
                var site = s.sites[k];
                if (site.towers <= 0f || (site.ground - around).magnitude > within) continue;
                if (!byKey.TryGetValue((site.key, site.ground), out int n))
                {
                    byKey[(site.key, site.ground)] = n = all.Count;
                    all.Add((site.key, site.size, new System.Collections.Generic.List<(double, Vector2, float, float)>()));
                }
                all[n].track.Add((t, site.at, site.towers, site.storm));
            }
        }
        return all;
    }

    [Test]
    public void AStormDriftsDownwindAtItsKindsSpeed()
    {
        var pace = Anywhere;
        var seas = Storms.SeasMiddle(Seed, pace);
        var steering = WeatherCells.Steering(Seed);
        double from = Storms.QuietSeconds(pace) + 60.0, span = 6 * Storms.Period(pace);
        var shown = new System.Collections.Generic.HashSet<string>();
        int checkedStorms = 0;
        foreach (var at in Places)
        {
            var tracks = Tracks(pace, at, 9000f, from, span);
            var again = Tracks(pace, at, 9000f, from, span);
            Assert.AreEqual(tracks.Count, again.Count, $"how many storms near {at} on a second run");
            for (int n = 0; n < tracks.Count; n++)
            {
                var (key, size, track) = tracks[n];
                Assert.AreEqual(key, again[n].key);
                for (int m = 0; m < track.Count; m++) Assert.AreEqual(track[m], again[n].track[m], $"storm {key} the same on a second run");
                if (track.Count < 5 || track[0].t <= from || track[track.Count - 1].t >= from + span - 60.0 || Storms.Seas(track[0].at, seas, pace) > 0f) continue;
                var gone = track[track.Count - 1].at - track[0].at;
                double minutes = (track[track.Count - 1].t - track[0].t) / 60.0;
                float speed = gone.magnitude / (float)(minutes * 60.0);
                Assert.AreEqual(Storms.Speed(size), speed, 0.01f, $"storm {key} of size {size}");
                Assert.GreaterOrEqual(Vector2.Dot(gone.normalized, steering), Mathf.Cos(Storms.Veer) - 1e-3f, $"storm {key} drifts downwind");
                for (int m = 1; m < track.Count; m++)
                    Assert.AreEqual(Storms.Speed(size) * 60f, (track[m].at - track[m - 1].at).magnitude, 1f, $"storm {key} at {track[m].t}");
                checkedStorms++;
                string kind = Storms.Kind(size);
                if (!shown.Add(kind)) continue;
                var line = new System.Text.StringBuilder($"a {kind} storm (size {size:0.00}) near ({at.x:0}, {at.y:0}): {track.Count} min with towers, {gone.magnitude / 1000f:0.0} km at {speed:0.00} m/s toward {Mathf.Atan2(gone.x, gone.y) * Mathf.Rad2Deg:0} deg;");
                foreach (var (t, p, towers, storm) in track) line.Append($" {(t - track[0].t) / 60.0:0}: ({p.x:0}, {p.y:0}) towers {towers:0.00} storm {storm:0.00};");
                TestContext.Out?.WriteLine(line.ToString());
            }
        }
        TestContext.Out?.WriteLine($"{checkedStorms} storms' tracks checked");
        Assert.Greater(checkedStorms, 10);
        Assert.AreEqual(3, shown.Count, "a light, a middling and a great one shown");
    }

    [Test]
    public void AStormTurnsOrDiesBeforeTheHomeWaters()
    {
        var pace = PaceSettings.Default;
        var home = World.HomeCentre;
        float homeKm = pace[Storms.HomeKm] * 1000f;
        var s = new WeatherCells.Systems();
        double from = Storms.QuietSeconds(pace), span = 60 * pace.DaySeconds;
        float nearest = float.MaxValue, overheadNearest = float.MaxValue, atHome = 0f, turned = 0f;
        int storms = 0;
        var keys = new System.Collections.Generic.HashSet<(int, Vector2)>();
        var turnedKeys = new System.Collections.Generic.HashSet<(int, Vector2)>();
        for (double t = from; t < from + span; t += 60.0)
        {
            Storms.Gather(Seed, pace.Weather(t), pace, home, 30000f, s);
            for (int k = 0; k < Storms.Count(s); k++)
            {
                var site = s.sites[k];
                if (site.storm <= 0f && site.towers <= 0f) continue;
                if (keys.Add((site.key, site.ground))) storms++;
                float d = (site.at - home).magnitude, r0 = (site.ground - home).magnitude;
                if (r0 < 16000f && site.at != site.ground && Mathf.Abs(d - r0) < 1f) turnedKeys.Add((site.key, site.ground));
                nearest = Mathf.Min(nearest, d);
                if ((site.ground - home).magnitude < 16000f && d < (site.ground - home).magnitude - 1f) turned = Mathf.Max(turned, (site.ground - home).magnitude - d);
            }
            for (int r = 0; r <= 20; r++)
                for (int b = 0; b < 16; b++)
                {
                    float a = b * Mathf.PI / 8f, km = r * 500f;
                    var l = default(WeatherCells.Local);
                    float sized = 0f, sizes = 0f;
                    Storms.Add(home + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * km, s, ref l, ref sized, ref sizes);
                    if (l.storm >= WeatherAhead.StormOverhead) overheadNearest = Mathf.Min(overheadNearest, km);
                }
            foreach (var place in HomePlaces)
            {
                var l = default(WeatherCells.Local);
                float sized = 0f, sizes = 0f;
                Storms.Add(place, s, ref l, ref sized, ref sizes);
                atHome = Mathf.Max(atHome, l.storm);
            }
        }
        TestContext.Out?.WriteLine($"{storms} storms within 30 km of home over 60 days: the nearest a storm's middle came {nearest / 1000f:0.0} km, a storm overhead at the nearest {overheadNearest / 1000f:0.0} km, the most storm at the village and the crossing {atHome:0.000}, {turnedKeys.Count} turned aside, the most one within 16 km came nearer than its site {turned:0} m");
        Assert.Greater(storms, 50);
        Assert.GreaterOrEqual(nearest, homeKm, "a storm's middle within the home waters");
        Assert.AreEqual(0f, atHome, "a storm at the village or on the crossing");
        Assert.AreEqual(0f, turned, "a storm near home came nearer than its own site");
    }

    [Test]
    public void EveryStormHasItsOwnId()
    {
        var pace = PaceSettings.Default;
        var home = World.HomeCentre;
        float sq = IslandPlan.Square;
        var middle = new Vector2(Mathf.Round(home.x / sq) * sq, Mathf.Round(home.y / sq) * sq);
        float half = 2.5f * sq;
        var s = new WeatherCells.Systems();
        double from = Storms.QuietSeconds(pace), span = 60 * pace.DaySeconds;
        var storms = new System.Collections.Generic.HashSet<(Vector2 ground, double overheadAt)>();
        var ids = new System.Collections.Generic.Dictionary<int, (Vector2 ground, double overheadAt)>();
        var shared = new System.Collections.Generic.List<string>();
        double whens = 0.0, sizes = 0.0, wheres = 0.0, places = 0.0;
        int samples = 0;
        for (double t = from; t < from + span; t += 60.0)
        {
            Storms.Gather(Seed, pace.Weather(t), pace, middle, half * 1.415f, s);
            for (int k = 0; k < Storms.Count(s); k++)
            {
                var site = s.sites[k];
                if (site.cirrus <= 0f && site.towers <= 0f && site.storm <= 0f) continue;
                if (Mathf.Abs(site.ground.x - middle.x) >= half || Mathf.Abs(site.ground.y - middle.y) >= half) continue;
                var storm = (site.ground, site.overheadAt);
                if (!ids.TryGetValue(site.key, out var was)) ids[site.key] = storm;
                else if (was != storm && shared.Count < 5) shared.Add($"id {site.key}: the storm over ({was.ground.x:0}, {was.ground.y:0}) at {was.overheadAt:0} s and the one over ({site.ground.x:0}, {site.ground.y:0}) at {site.overheadAt:0} s");
                if (storms.Add(storm))
                {
                    whens += site.overheadAt - from;
                    sizes += site.size;
                    wheres += site.ground.x + site.ground.y - middle.x - middle.y;
                }
                places += (site.at - site.ground).magnitude;
                samples++;
            }
        }
        TestContext.Out?.WriteLine($"{storms.Count} storms over the 25 squares round home in 60 days, {samples} sightings; overhead at {whens:0} s in all, sizes {sizes:0.000}, sites {wheres:0}, drifted {places:0} m in all");
        Assert.IsEmpty(shared, "two storms share an id");
        Assert.AreEqual(storms.Count, ids.Count, "one id a storm");
        Assert.AreEqual(255, storms.Count, "how many storms");
        Assert.AreEqual(7449, samples, "how many sightings");
        Assert.AreEqual(9649879.0, whens, 1.0, "when they come");
        Assert.AreEqual(38.465, sizes, 1e-3, "how big they are");
        Assert.AreEqual(243975.0, wheres, 1.0, "where their sites are");
        Assert.AreEqual(23059085.0, places, 100.0, "where they go");
        var one = new WeatherCells.Systems();
        var other = new WeatherCells.Systems();
        Storms.Hold(Seed, home, 1f, one);
        Storms.Hold(Seed + 1, home, 1f, other);
        Assert.AreNotEqual(one.sites[Storms.HeldMiddle].key, other.sites[Storms.HeldMiddle].key, "the seed sets the ids");
    }
}
