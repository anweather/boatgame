using NUnit.Framework;
using UnityEngine;

// The storms' swell gathered ahead on a worker (T94): a sea that is offered the storms gathered a little before its gathering is due finds the same swells, to the bit, at every moment as one that gathers them itself, as the village's first storm comes and goes and as the view moves.
public class StormSwellAheadTests
{
    const int Seed = 1;

    [Test]
    public void TheSwellsAreTheSameWithTheStormsGatheredAhead()
    {
        var home = IslandPlan.Home(Seed).DockHead;
        var anywhere = PaceSettings.Default;
        anywhere[Storms.HomeShare] = 1f;
        var first = WeatherAhead.Storms(Seed, home, 0.0, 12 * 3600.0, anywhere);
        Assert.That(first.Count, Is.GreaterThan(0));
        var pace = PaceSettings.Default;
        pace[Storms.HomeShare] = 1f;
        pace.weatherStart = first[0].arrives - 630.0;
        var plain = new StormSwell();
        var ahead = new StormSwell();
        int swells = 0;
        StormSwell.Gathered waiting = null;
        for (double world = 0.0; world < 1500.0; world += 5.0)
        {
            var place = new Vector2(home.x, home.y) + new Vector2((float)world * 3f, (float)world * -1.5f);
            double weather = pace.Weather(world);
            if (waiting != null) { ahead.Offer(waiting); waiting = null; }
            else if (!ahead.HasAhead && ahead.Due(Seed, weather, pace, place)) waiting = StormSwell.GatherAhead(Seed, weather, pace, place);
            plain.Find(Seed, weather, pace, place, false);
            ahead.Find(Seed, weather, pace, place, false);
            Assert.That(ahead.count, Is.EqualTo(plain.count), $"at {world} s");
            for (int i = 0; i < plain.count; i++)
            {
                Assert.That(ahead.swells[i].key, Is.EqualTo(plain.swells[i].key), $"at {world} s");
                Assert.That(ahead.swells[i].height, Is.EqualTo(plain.swells[i].height), $"at {world} s");
                Assert.That(ahead.swells[i].keep, Is.EqualTo(plain.swells[i].keep), $"at {world} s");
                Assert.That(ahead.swells[i].toward, Is.EqualTo(plain.swells[i].toward), $"at {world} s");
                Assert.That(ahead.swells[i].period, Is.EqualTo(plain.swells[i].period), $"at {world} s");
            }
            swells += plain.count;
        }
        Assert.That(ahead.Adopted, Is.GreaterThan(1), "the gathering ahead was taken");
        Assert.That(swells, Is.GreaterThan(0), "some swell was felt");
    }
}
