// The doors kept while a machine's city is not laid (C80): the last swing of a doorway kept by its city, handed over once to that city alone.
using NUnit.Framework;
using UnityEngine;

public class KeptDoorsTests
{
    static readonly Vector2 Mawas = new(101146f, 24585f), Rik = new(-40000f, 18000f);

    [Test]
    public void TheLastSwingOfADoorwayIsKeptAndHandedOverOnceToItsCityAlone()
    {
        var kept = new KeptDoors();
        kept.Keep(Mawas, 12, true, 3);
        kept.Keep(Mawas, 12, false, 3);
        kept.Keep(Mawas, 40, true, 4);
        kept.Keep(Rik, 12, true, 3);
        Assert.AreEqual(3, kept.Count);
        Assert.IsTrue(kept.Holds(Mawas + new Vector2(10f, -10f), 12, out bool open));
        Assert.IsFalse(open);
        var taken = kept.Take(Mawas);
        Assert.AreEqual(2, taken.Count);
        Assert.AreEqual(12, taken[0].doorway);
        Assert.IsFalse(taken[0].open);
        Assert.AreEqual(40, taken[1].doorway);
        Assert.AreEqual(4, taken[1].under);
        Assert.AreEqual(0, kept.Take(Mawas).Count);
        Assert.AreEqual(1, kept.Count);
        Assert.IsTrue(kept.Holds(Rik, 12, out open));
        Assert.IsTrue(open);
    }

    [Test]
    public void TwoCitiesFartherApartThanTheSameCitysReachAreKeptApart()
    {
        Assert.IsTrue(KeptDoors.SameCity(Mawas, Mawas + new Vector2(KeptDoors.SameCityWithin * 0.7f, KeptDoors.SameCityWithin * 0.7f)));
        Assert.IsFalse(KeptDoors.SameCity(Mawas, Mawas + new Vector2(KeptDoors.SameCityWithin + 1f, 0f)));
    }

    [Test]
    public void TheHostTellsItsKeptDoorsAgainEveryFewSecondsSoAFriendWhoJoinsLateHasThem()
    {
        var kept = new KeptDoors();
        kept.Keep(Mawas, 4, true, 1);
        kept.Keep(Mawas + new Vector2(3000f, 0f), 9, false, 2);
        var told = new System.Collections.Generic.List<int>();
        Assert.AreEqual(2, kept.TellAgain(0.0, d => told.Add(d.doorway)));
        Assert.AreEqual(0, kept.TellAgain(KeptDoors.ToldAgainEvery * 0.5, d => told.Add(d.doorway)), "not again so soon");
        Assert.AreEqual(2, kept.TellAgain(KeptDoors.ToldAgainEvery, d => told.Add(d.doorway)));
        Assert.AreEqual(new[] { 4, 9, 4, 9 }, told.ToArray());
    }
}
