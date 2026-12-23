// A site's second storm flashes as its first does (#1584): every raining storm strong enough to flash is handed to the lightning with its own rate and its own key, whichever of its site's two it is.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SecondStormFlashTests
{
    const int Seed = 14;
    const double At = 47031.0;
    static readonly Vector2 Heart = new(54080f, -30322f);

    static List<Storms.Disc> Flashing(int seed, double world, Vector2 around, float radius, WeatherCells.Systems s)
    {
        var pace = PaceSettings.Default;
        Storms.Gather(seed, pace.Weather(world), pace, around, radius, s);
        var found = new List<Storms.Disc>();
        Storms.Flashing(s, found);
        return found;
    }

    [Test]
    public void TheStormOverheadFlashesThoughItIsItsSitesSecond()
    {
        var over = Flashing(Seed, At, Heart, 3000f, new WeatherCells.Systems()).FindAll(d => (d.at - Heart).magnitude < Storms.Radius(d.size));
        Assert.That(over, Is.Not.Empty, "a storm that flashes stands there");
        Assert.That(over[0].storm, Is.GreaterThan(0.9f));
        Assert.That(over[0].flash, Is.GreaterThan(0.1f));
    }

    [Test]
    public void EveryRainingStormThatShouldFlashDoesAndNoTwoShareAKey()
    {
        var s = new WeatherCells.Systems();
        int seconds = 0;
        for (int seed = 1; seed <= 5; seed++)
            for (double world = 20000.0; world < 60000.0; world += 4000.0)
            {
                var found = Flashing(seed, world, new Vector2(54080f, -30322f), 60000f, s);
                var keys = new Dictionary<int, Vector2>();
                foreach (var d in found)
                {
                    if (keys.TryGetValue(d.key, out var other)) Assert.That(World.Distance(d.at, other), Is.LessThan(1f), $"seed {seed} at {world} s: a key of its own, but for the same storm seen the other way round the world");
                    keys[d.key] = d.at;
                }
                for (int i = 0; i < Storms.Count(s); i++)
                    foreach (var d in new[] { s.sites[i].Own, s.sites[i].other })
                    {
                        if (d.storm < 0.99f || Storms.FlashStrength(d.size) <= 0f) continue;
                        if (d.at == s.sites[i].other.at) seconds++;
                        Assert.That(found.Exists(f => f.at == d.at && f.size == d.size), Is.True, $"seed {seed} at {world} s: the storm at {d.at} flashes");
                    }
            }
        Assert.That(seconds, Is.GreaterThan(0), "some of them their site's second");
    }

    [Test]
    public void AStormKeepsItsKeyWhenItBecomesItsSitesFirst()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        int took = 0;
        for (int seed = 1; seed <= 4; seed++)
        {
            var seconds = new Dictionary<(long, long), Storms.Disc>();
            for (double world = 20000.0; world < 30000.0; world += 20.0)
            {
                Storms.Gather(seed, pace.Weather(world), pace, Heart, 3000f, s);
                for (int i = 0; i < Storms.Count(s); i++)
                {
                    var place = (s.siteI0 + i % s.siteNi, s.siteJ0 + i / s.siteNi);
                    var first = s.sites[i].Own;
                    if (seconds.TryGetValue(place, out var was) && was.size > 0f && first.size == was.size && first.from == was.from)
                    {
                        Assert.That(first.key, Is.EqualTo(was.key), $"seed {seed} at {world} s");
                        took++;
                    }
                    seconds[place] = s.sites[i].other;
                }
            }
        }
        Assert.That(took, Is.GreaterThan(0), "some become their site's first");
    }
}
