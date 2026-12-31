// A door swung in one world does not stand so in another (brief 603): joining a friend, or opening a save of one's own after a friend's game, forgets the swings kept for a city nobody has laid here and those of the city that is.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class AnotherWorldsDoorsTests
{
    static readonly Vector2 Mawas = new(101146f, 24585f), Rik = new(-40000f, 18000f);

    sealed class Laid : ISharedDoors
    {
        public readonly SortedDictionary<int, bool> open = new();
        public bool Holds(Vector2 city) => KeptDoors.SameCity(city, Mawas);
        public void AskedHere(int doorway, bool opens, int under) => open[doorway] = opens;
        public void Shown(int doorway, bool opens, int under) => open[doorway] = opens;
        public void AnotherWorld() => open.Clear();
    }

    [Test]
    public void OnesOwnSwingsAreForgottenInTheHostsWorldAndTheHostsInOnesOwn()
    {
        var laid = new Laid();
        var doors = new KeptDoors { Held = laid };
        foreach (string whose in new[] { "one's own, before joining", "the host's, before one's own save" })
        {
            Assert.IsFalse(doors.KeepsWhatIsAsked(Mawas, 4, true, 1), "the city that is laid swings it");
            Assert.IsTrue(doors.KeepsWhatIsAsked(Rik, 12, true, 3), "kept, and told on");
            Assert.AreEqual((1, 1), (laid.open.Count, doors.Count), whose);
            doors.AnotherWorld();
            Assert.AreEqual((0, 0), (laid.open.Count, doors.Count), whose);
        }
        doors.Shown(Mawas, 9, true, 1);
        doors.Shown(Rik, 7, true, 1);
        Assert.IsTrue(laid.open[9] && doors.Holds(Rik, 7, out bool open) && open, "and what the host tells afterwards stands");
    }

    [Test]
    public void WithNoCityLaidHereNothingIsAsked()
    {
        var doors = new KeptDoors();
        doors.Shown(Rik, 7, true, 1);
        doors.AnotherWorld();
        Assert.IsFalse(doors.Holds(Rik, 7, out _));
    }
}
