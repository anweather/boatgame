using NUnit.Framework;
using UnityEngine;

// A great storm spreads wide (B135): its deck, grey and rain reach tens of kilometres from its heart, shading out from it, while its wind and the storm's own share of a place (what raises the seas) stay where they were; a light storm's do not spread.
public class StormSpreadTests
{
    const int Seed = 1;

    static WeatherCells.Local At(float size, float km)
    {
        var s = new WeatherCells.Systems();
        var heart = new Vector2(4000f, 4000f);
        Storms.Hold(Seed, heart, size, s, true);
        var l = new WeatherCells.Local();
        float sized = 0f, sizes = 0f;
        Storms.Add(heart + new Vector2(0f, km * 1000f), s, ref l, ref sized, ref sizes);
        return l.Seen;
    }

    [Test]
    public void AGreatStormsDeckAndRainReachTensOfKilometres()
    {
        var near = At(1f, 3f);
        var six = At(1f, 6f);
        var twelve = At(1f, 12f);
        var twenty = At(1f, 20f);
        var far = At(1f, 26f);
        Assert.That(six.overcast, Is.GreaterThan(0.75f), "6 km out, under its deck");
        Assert.That(twelve.overcast, Is.InRange(0.4f, 0.85f));
        Assert.That(twelve.rainSheet, Is.GreaterThan(0.2f), "raining 12 km out");
        Assert.That(twenty.rainSheet, Is.LessThan(0.05f), "its rain ends by 20 km");
        Assert.That(far.overcast, Is.InRange(0.005f, 0.2f), "its deck thinning out 26 km off");
        Assert.That(At(1f, 31f).overcast, Is.EqualTo(0f));
        Assert.That(near.overcast, Is.GreaterThanOrEqualTo(six.overcast));
        Assert.That(six.overcast, Is.GreaterThan(twelve.overcast));
        Assert.That(twelve.overcast, Is.GreaterThan(far.overcast), "shading out from its heart");
    }

    [Test]
    public void ItsWindAndSeasStayWhereTheyWere()
    {
        var s = new WeatherCells.Systems();
        Storms.Hold(Seed, new Vector2(4000f, 4000f), 1f, s, true);
        var bare = new WeatherCells.Local();
        float sized = 0f, sizes = 0f;
        Storms.Add(new Vector2(4000f, 16000f), s, ref bare, ref sized, ref sizes);
        Assert.That(bare.overcast + bare.humidity + bare.rainSheet, Is.EqualTo(0f), "the weather's own fields, which the wind and its tables read, are as before 12 km out; only what is drawn (Seen) spreads");
        foreach (var km in new[] { 12f, 20f, 26f })
        {
            var l = At(1f, km);
            Assert.That(l.storm, Is.EqualTo(0f), $"{km} km out the storm's share of the place, which raises the wind and seas, is none");
            Assert.That(l.Dark, Is.EqualTo(0f), $"{km} km out none of the dark that roughens the sea (_SeaStorms)");
        }
    }

    [Test]
    public void ALightStormDoesNotSpread()
    {
        Assert.That(At(0.3f, 12f).overcast, Is.EqualTo(0f));
        Assert.That(At(0.6f, 12f).rainSheet, Is.EqualTo(0f));
        Assert.That(Storms.Greatness(0.7f), Is.EqualTo(0f));
        Assert.That(Storms.Greatness(0.9f), Is.EqualTo(1f));
    }
}
