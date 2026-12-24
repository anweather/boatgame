using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The evening star (#1715, D15, EveningStar): never farther from the sun than Venus, west after sunset on every world's first nights, an evening star for some weeks and a morning star for as many, brighter than every star, moving a little each night, the same from the clock and the seed alone.
public class EveningStarTests
{
    const float Home = NightStars.HomeLatitude;
    static readonly int[] Seeds = { 1, 2, 3, 7, 42 };

    static double AtDusk(int day, float hour) => day + hour / 24.0;

    [Test]
    public void ItStandsWestAtDuskOnEveryWorldsFirstNights()
    {
        for (int seed = 1; seed <= 200; seed++)
            for (int day = 0; day < 4; day++)
            {
                float hour = 18.8f;
                var d = EveningStar.Direction(seed, AtDusk(day, hour), hour, Home);
                Assert.That(NightStars.Altitude(d), Is.InRange(12f, 38f), $"seed {seed} day {day}");
                Assert.That(NightStars.Bearing(d), Is.InRange(250f, 275f), $"seed {seed} day {day}");
                Assert.That(EveningStar.Shown(seed, AtDusk(day, hour), Sky.SunDirection(hour, Home).y), Is.GreaterThan(EveningStar.Light * 0.9f));
            }
    }

    [Test]
    public void SomeWeeksOfEveningsThenAsManyOfMorningsAndNeverFarFromTheSun()
    {
        foreach (int seed in Seeds)
        {
            var behind = Enumerable.Range(0, 3000).Select(i => EveningStar.BehindTheSun(seed, i * 0.01)).ToArray();
            Assert.That(behind.Max(), Is.InRange(45f, 47f));
            Assert.That(behind.Min(), Is.InRange(-47f, -45f));
            float evenings = behind.Count(b => b > 10f) / 3000f, mornings = behind.Count(b => b < -10f) / 3000f;
            Assert.That(evenings, Is.InRange(0.38f, 0.46f));
            Assert.That(mornings, Is.InRange(0.38f, 0.46f));
            Assert.That(EveningStar.BehindTheSun(seed, 30.0 + 3.2), Is.EqualTo(EveningStar.BehindTheSun(seed, 3.2)).Within(1e-2f));
        }
    }

    [Test]
    public void BeforeDawnTheMorningStarStandsInTheEast()
    {
        foreach (int seed in Seeds)
        {
            int day = Enumerable.Range(0, 30).OrderBy(d => EveningStar.BehindTheSun(seed, AtDusk(d, 5f))).First();
            var at = EveningStar.Direction(seed, AtDusk(day, 5f), 5f, Home);
            Assert.That(NightStars.Altitude(at), Is.GreaterThan(20f));
            Assert.That(NightStars.Bearing(at), Is.InRange(80f, 115f));
        }
    }

    [Test]
    public void ItOutshinesEveryStarAndIsNotSeenByDay()
    {
        foreach (int seed in Seeds)
        {
            Assert.That(ManyStars.All(seed).Max(s => s.Light), Is.LessThan(EveningStar.Light));
            Assert.That(EveningStar.Shown(seed, 0.5, 0.9f), Is.EqualTo(0f));
        }
    }

    [Test]
    public void ItDoesNotJumpWithinADayOrAsItsRoundBeginsAgain()
    {
        var before = EveningStar.Direction(1, 0.0, 19f, Home);
        for (int i = 1; i < 6400; i++)
        {
            var now = EveningStar.Direction(1, i * 0.01, 19f, Home);
            Assert.That(NightStars.Apart(before, now), Is.LessThan(0.33f), $"day {i * 0.01}");
            before = now;
        }
    }
}
