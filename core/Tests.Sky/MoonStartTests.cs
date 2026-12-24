// The moon of a new game (MoonStart): a moon near full over the first evening, so the first crossing by night is moonlit, a later one each night after, no night dark from end to end before the fifth, one number a save keeps and an older save has not, so its moon is the one it had.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public sealed class MoonStartTests
{
    static PaceSettings Normal()
    {
        var pace = PaceSettings.Default;
        pace[SunPace.Slow] = SlowSun.Asked;
        return pace;
    }

    static (float up, float lit, float sunUp) MoonAt(double world, PaceSettings pace)
    {
        float hour = pace.HourAt(world, 0f), latitude = Warmth.HomeLatitude, month = MoonStart.Month(pace.Days(world, 0f), MoonStart.MonthDays, pace);
        var sun = Sky.SunDirection(hour, latitude);
        var moon = Sky.SunDirection(hour - 12f - month * 24f, latitude + 14f * Mathf.Sin(month * 2f * Mathf.PI * 1.07f + 1f));
        return (moon.y, 0.5f * (1f - Vector3.Dot(moon, sun)), sun.y);
    }

    static List<(float moonlit, float litAtDusk, float setsAt)> Nights(PaceSettings pace, int many)
    {
        var nights = new List<(float, float, float)>();
        for (int n = 0; n < many; n++)
        {
            int dark = 0, with = 0;
            float dusk = -1f, sets = 18f;
            for (double world = (n + 0.45) * pace.DaySeconds; world < (n + 0.96) * pace.DaySeconds; world += 5.0)
            {
                var (up, lit, sunUp) = MoonAt(world, pace);
                if (sunUp > -0.12f) continue;
                dark++;
                if (dusk < 0f) dusk = up > 0f ? lit : 0f;
                if (up > 0.05f && lit > 0.15f) (with, sets) = (with + 1, Mathf.Repeat(pace.HourAt(world, 0f) - 12f, 24f) + 12f);
            }
            nights.Add((with / (float)dark, dusk, sets));
        }
        return nights;
    }

    [Test]
    public void TheFirstEveningIsMoonlitFromEndToEndAndTheNextNightsLess()
    {
        var nights = Nights(Normal(), 8);
        Assert.That(nights[0].litAtDusk, Is.GreaterThan(0.85f), "a moon near full, up at dusk");
        Assert.That(nights[0].moonlit, Is.GreaterThan(0.9f), "the first crossing by night lies in moonlight");
        for (int n = 1; n < 4; n++) Assert.That(nights[n].moonlit, Is.LessThanOrEqualTo(nights[n - 1].moonlit), $"night {n + 1}");
    }

    [Test]
    public void NoNightIsDarkFromEndToEndBeforeTheFifth()
    {
        var nights = Nights(Normal(), 8);
        for (int n = 0; n < 4; n++) Assert.That(nights[n].moonlit, Is.GreaterThan(0.3f), $"night {n + 1}");
        for (int n = 4; n < 6; n++) Assert.That(nights[n].moonlit, Is.LessThan(0.2f), $"night {n + 1}, with no moon");
        Assert.That(nights[6].moonlit, Is.GreaterThan(0.3f), "and the seventh has a young moon again");
    }

    [Test]
    public void ASaveKeepsItsOwnMoonAndAnOlderOneHasTheMoonItHad()
    {
        var mine = PaceSettings.Default;
        Assert.AreEqual(MoonStart.NewGame, mine[MoonStart.Days]);
        var other = mine;
        other[MoonStart.Days] = 2f;
        Assert.AreEqual(2f, PaceSettings.Of(other.Record, other.Kept()).FilledFrom(mine)[MoonStart.Days]);
        var before = mine.Kept();
        before.RemoveAll(n => n.name == MoonStart.Days.name);
        var old = PaceSettings.Of(mine.Record, before).FilledFrom(mine);
        Assert.AreEqual(0f, old[MoonStart.Days]);
        foreach (double days in new[] { 0.29, 1.7, 8.0, 33.3 }) Assert.AreEqual((float)(days / 8.0 % 1.0), MoonStart.Month(days, 8f, old), "to the bit");
        var everySetting = PaceSettings.Of(old.Record, old.Kept()).FilledFrom(mine);
        Assert.AreEqual(0f, everySetting[MoonStart.Days], "and still when it is saved again");
    }
}
