using NUnit.Framework;
using UnityEngine;

// A great storm shows where it ends (W30, in place of B135's deck tens of kilometres wide): its dark deck reaches a little past its disc of rain, its rain sheet ends at the disc's edge, and only its anvil, a thin high veil, spreads farther, so a crew sees its edge coming; its wind and the storm's own share of a place (what raises the seas) stay where they were; a light storm's do not spread.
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
    public void AGreatStormsDeckEndsALittlePastItsDisc()
    {
        float r = Storms.Radius(1f) / 1000f, deckEnds = r + Storms.DeckBeyond / 1000f;
        var heart = At(1f, 1f);
        var inside = At(1f, r - 0.5f);
        var edge = At(1f, deckEnds - 0.3f);
        var past = At(1f, deckEnds + 0.1f);
        var anvil = At(1f, r + 6f);
        var gone = At(1f, r + Storms.AnvilBeyond / 1000f + 0.5f);
        TestContext.Out?.WriteLine($"the disc {r:0.0} km across its radius; the deck {inside.overcast:0.00} inside, {edge.overcast:0.00} near its end, {past.overcast:0.00} past it; the anvil's veil {anvil.high:0.00} {r + 6f:0} km off");
        Assert.That(inside.overcast, Is.GreaterThan(0.75f), "under its deck inside the disc");
        Assert.That(inside.rainSheet, Is.GreaterThan(0.75f), "raining inside the disc");
        Assert.That(heart.overcast, Is.GreaterThanOrEqualTo(inside.overcast));
        Assert.That(edge.overcast, Is.LessThan(inside.overcast));
        Assert.That(past.overcast, Is.EqualTo(0f), "no deck past the disc's overhang");
        Assert.That(At(1f, r + 0.5f).rainSheet, Is.EqualTo(0f), "its rain ends at the disc's edge");
        Assert.That(anvil.overcast + anvil.rainSheet, Is.EqualTo(0f), "6 km past the disc, clear below");
        Assert.That(anvil.high, Is.GreaterThan(0.2f), "the anvil's thin veil overhead");
        Assert.That(gone.high, Is.EqualTo(0f), "the anvil ends");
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
