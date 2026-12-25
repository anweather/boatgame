// The sea's list of dangers that come and go (R46): one put is found near its place and not beyond its reach, put again under its key it moves, taken away or past its time it is gone, and a session begins with none.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts dangers on the sea's one list, which every hurry's look reads")]
public class SeaDangersTests
{
    readonly List<SeaDangers.Danger> found = new();

    [SetUp]
    public void Empty() => SeaDangers.Reset();

    [TearDown]
    public void EmptyAfter() => SeaDangers.Reset();

    [Test]
    public void ADangerIsFoundNearItsPlaceAndNotBeyondItsReach()
    {
        var key = new object();
        SeaDangers.Put(key, new SeaDangers.Danger(SeaDangers.Kind.Ice, new Vector2(500f, 0f), 40f, 2000.0));
        SeaDangers.Near(Vector2.zero, 470f, 1000.0, found);
        Assert.AreEqual(1, found.Count, "460 m to its edge, looked for within 470");
        Assert.AreEqual(SeaDangers.Kind.Ice, found[0].kind);
        Assert.AreEqual(40f, found[0].reach);
        SeaDangers.Near(Vector2.zero, 450f, 1000.0, found);
        Assert.AreEqual(0, found.Count, "460 m to its edge, looked for within 450");
    }

    [Test]
    public void PutAgainUnderItsKeyItMoves()
    {
        var key = new object();
        SeaDangers.Put(key, new SeaDangers.Danger(SeaDangers.Kind.Ice, new Vector2(100f, 0f), 10f, 2000.0));
        SeaDangers.Put(key, new SeaDangers.Danger(SeaDangers.Kind.Ice, new Vector2(900f, 0f), 10f, 2000.0));
        Assert.AreEqual(1, SeaDangers.Count);
        SeaDangers.Near(Vector2.zero, 200f, 1000.0, found);
        Assert.AreEqual(0, found.Count);
        SeaDangers.Near(new Vector2(900f, 0f), 1f, 1000.0, found);
        Assert.AreEqual(1, found.Count);
    }

    [Test]
    public void TakenAwayOrPastItsTimeItIsGone()
    {
        var ice = new object();
        var wave = new object();
        SeaDangers.Put(ice, new SeaDangers.Danger(SeaDangers.Kind.Ice, Vector2.zero, 10f, 2000.0));
        SeaDangers.Put(wave, new SeaDangers.Danger(SeaDangers.Kind.Wave, Vector2.zero, 200f, 1100.0));
        SeaDangers.Near(Vector2.zero, 0f, 1000.0, found);
        Assert.AreEqual(2, found.Count);
        SeaDangers.Near(Vector2.zero, 0f, 1100.0, found);
        Assert.AreEqual(1, found.Count, "the wave is over at its time");
        Assert.AreEqual(SeaDangers.Kind.Ice, found[0].kind);
        SeaDangers.Remove(ice);
        SeaDangers.Near(Vector2.zero, 0f, 1000.0, found);
        Assert.AreEqual(1, found.Count);
        Assert.AreEqual(SeaDangers.Kind.Wave, found[0].kind);
        SeaDangers.Reset();
        Assert.AreEqual(0, SeaDangers.Count, "a session begins with none");
    }

    [Test]
    public void ItIsFoundAcrossTheWorldsSeam()
    {
        var key = new object();
        float edge = World.East;
        SeaDangers.Put(key, new SeaDangers.Danger(SeaDangers.Kind.Wave, new Vector2(edge - 50f, 0f), 100f, 2000.0));
        SeaDangers.Near(new Vector2(World.West + 50f, 0f), 10f, 1000.0, found);
        Assert.AreEqual(1, found.Count, "100 m apart across the seam");
    }
}
