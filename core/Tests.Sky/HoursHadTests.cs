// The sea remembers the weather the sky had (brief 638): over a night slept and an hour moved twice, each moment the sea asks for again is, to the bit, what the sky had at that moment, with no plan of a fog or a calm made a second time; a friend who joins after it and a world loaded from its save have the same sea; and by the unmoved hour, as it was before, they had another.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class HoursHadTests
{
    const int Seed = 638;

    static SeaWeather Past(double t, Vector2 at, PaceSettings pace, float shift, WeatherCells.Systems s) =>
        WeatherHere.Past(SeaWeather.Default, t, Seed, at, 1f, null, null, s, pace, default, shift);

    static SeaWeather SkyHad(double t, Vector2 at, PaceSettings pace, float shift, WeatherCells.Systems s)
    {
        double weather = pace.Weather(t);
        WeatherCells.Now(Seed, weather, pace, at, s, hourShift: shift);
        var drifted = WeatherCells.Steering(Seed) * 8f;
        var local = WeatherCells.At(Seed, at, new Vector2((float)(drifted.x * weather), (float)(drifted.y * weather)), s);
        var wind = WeatherCells.Wind(Seed, at, s, out float calm);
        return WeatherHere.Felt(SeaWeather.Default, wind, local, calm, Seed, pace.Weather(t), pace);
    }

    static float[] Energy(double now, Vector2 at, PaceSettings pace, float shift, HoursHad had)
    {
        var waves = new SeaWaves();
        waves.Bank(Seed);
        float[] into = new float[SeaWaves.BankSize], scratch = new float[SeaWaves.BankSize];
        var s = new WeatherCells.Systems();
        waves.Remembered(t => Past(t, at, pace, had.At(t, shift), s), now, into, scratch);
        return into;
    }

    [Test]
    public void TheSeaRemembersWhatTheSkyHadAndMakesNoPlanTwice()
    {
        var pace = PaceSettings.Default;
        pace[FairStart.Minutes] = 0f;
        var systems = new WeatherCells.Systems();
        int asked = 0, other = 0, differs = 0, again = 0;
        foreach (var at in new[] { IslandPlan.ValleyCentre, World.Wrap(new Vector2(30000f, -20000f)), World.Wrap(new Vector2(-12000f, 12000f)) })
            for (int day = 2; day < 8; day++)
            {
                double first = day * pace.DaySeconds, second = first + 250.0, now = second + 200.0;
                var had = default(HoursHad).Moved(first, 0f).Moved(second, 6.5f);
                const float shift = 9f;
                float ShiftThen(double t) => t < first ? 0f : t < second ? 6.5f : shift;
                var sky = new Dictionary<double, SeaWeather>();
                foreach (float lag in SeaWaves.Lags) sky[now - lag] = SkyHad(now - lag, at, pace, ShiftThen(now - lag), systems);
                int fogs = Fog.PlansFoundOnThisThread, calms = Calm.PlansMade;
                foreach (var (t, was) in sky)
                {
                    Assert.That(SeaMemory.Same(Past(t, at, pace, had.At(t, shift), systems), was), $"at {at}, {now - t} s ago");
                    asked++;
                }
                Assert.That((Fog.PlansFoundOnThisThread - fogs, Calm.PlansMade - calms), Is.EqualTo((0, 0)), "plans made a second time");
                (fogs, calms) = (Fog.PlansFoundOnThisThread, Calm.PlansMade);
                foreach (var (t, was) in sky)
                    if (!SeaMemory.Same(Past(t, at, pace, 0f, systems), was)) other++;
                again += Fog.PlansFoundOnThisThread - fogs + Calm.PlansMade - calms;
                var sea = Energy(now, at, pace, shift, had);
                Assert.That(Energy(now, at, pace, shift, HoursHad.Read(had.Text)), Is.EqualTo(sea), "a world loaded");
                var joined = had;
                Assert.That(Energy(now, at, pace, shift, joined), Is.EqualTo(sea), "a friend who joins");
                float most = 0f;
                var unmoved = Energy(now, at, pace, 0f, default);
                for (int i = 0; i < sea.Length; i++) most = Mathf.Max(most, Mathf.Abs(sea[i] - unmoved[i]));
                if (most > 0f) differs++;
            }
        TestContext.Out.WriteLine($"{asked} moments the same as the sky's; by the unmoved hour {other} were not, and {differs} seas of 18 were others, with {again} plans made again");
        Assert.That(other, Is.GreaterThan(0), "a way on which the hour says nothing proves nothing");
    }

    [Test]
    public void EachMomentHasTheShiftOfItsTime()
    {
        var had = default(HoursHad);
        Assert.That(had.At(5.0, 3f), Is.EqualTo(3f));
        had = had.Moved(1000.0, 1f).Moved(1100.0, 2f);
        Assert.That((had.At(999.9, 3f), had.At(1000.0, 3f), had.At(1099.0, 3f), had.At(1100.0, 3f)), Is.EqualTo((1f, 2f, 2f, 3f)));
        Assert.That(had.Moved(1100.0, 3f).At(1099.0, 4f), Is.EqualTo(2f), "moved twice in one moment");
        Assert.That(had.Moved(1100.0, 3f).Count, Is.EqualTo(2));
        Assert.That(had.Moved(1050.0, 7f).At(1040.0, 4f), Is.EqualTo(2f), "the clock went back between");
        Assert.That(had.Before(1050.0).Count, Is.EqualTo(1));
        Assert.That(had.Moved(1000.0 + HoursHad.Remembered + 50.0, 3f).Count, Is.EqualTo(2), "older than the sea remembers");
        Assert.That(HoursHad.Remembered, Is.GreaterThan(SeaWaves.Lags[^1] + SeaMemory.Tick));
        for (int k = 0; k < 9; k++) had = had.Moved(1200.0 + k, k);
        Assert.That(had.Count, Is.EqualTo(HoursHad.Most));
        Assert.That(had.At(1207.5, 9f), Is.EqualTo(8f));
    }

    [Test]
    public void TheTextIsTheSameToTheBitAndABrokenOneIsNone()
    {
        var had = default(HoursHad).Moved(1234.0 / 7.0, -0.001f).Moved(5000.0 / 9.0, 23.7f / 3f);
        Assert.That(HoursHad.Read(had.Text), Is.EqualTo(had));
        Assert.That(default(HoursHad).Text, Is.Empty);
        foreach (string broken in new[] { null, "", "a", "1:2:3", "5:1,4:2", "NaN:1", "1:Infinity", "1:1,2:1,3:1,4:1,5:1" })
            Assert.That(HoursHad.Read(broken), Is.EqualTo(default(HoursHad)), broken);
    }
}
