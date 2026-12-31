using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The new kinds of island together in one world (KindsApart): over fifty worlds no two within 60 km of each other, none within sight of home, at least one of each kind, clear of what stood there before, and the same however often it is asked; a kind alone keeps its own places.
public class KindsApartTests
{
    static KindsApart All(int world) => KindsApart.Of(world, NewKinds.All, SleepingHillPlace.All);

    [Test]
    public void OverFiftyWorldsNoTwoStandInEachOthersSightAndNoneInHomes()
    {
        var many = new List<int>();
        for (int world = 1; world <= 50; world++)
        {
            var all = All(world);
            float nearest = float.MaxValue;
            for (int i = 0; i < all.Stood.Count; i++)
            {
                Assert.GreaterOrEqual(World.Distance(all.Stood[i], World.HomeCentre), KindsApart.SightOfHome, $"world {world}");
                for (int j = 0; j < i; j++) nearest = Mathf.Min(nearest, World.Distance(all.Stood[i], all.Stood[j]));
            }
            Assert.GreaterOrEqual(nearest, KindsApart.Apart, $"world {world}");
            Assert.AreEqual(all.hills.Count + all.spires.Count + all.stems.Count + all.cuts.Count + all.pools.Count + (all.castle == null ? 0 : 1), all.Stood.Count);
            foreach (var s in all.spires.Where(s => s.size == SpireSize.Great)) Assert.GreaterOrEqual(World.Distance(s.centre, World.HomeCentre), SpireIslesHanded.GreatSeenTo);
            many.Add(all.Stood.Count);
            TestContext.Out?.WriteLine($"world {world}: {all.hills.Count} hills, {all.spires.Count} spires, {all.stems.Count} stems, {all.cuts.Count} cuts, {all.pools.Count} pools, the nearest two {nearest / 1000f:0} km");
        }
        TestContext.Out?.WriteLine($"{many.Min()} to {many.Max()} a world, {many.Average():0.0} in the mean");
    }

    [Test]
    public void EachKindStandsAtLeastOnceInEveryWorld()
    {
        var lacks = Enumerable.Range(1, 50).Select(w => (w, all: All(w))).Where(a => a.all.hills.Count == 0 || a.all.spires.Count == 0 || a.all.stems.Count == 0 || a.all.cuts.Count == 0 || a.all.pools.Count == 0 || a.all.castle == null)
            .Select(a => $"{a.w}: {a.all.hills.Count} {a.all.spires.Count} {a.all.stems.Count} {a.all.cuts.Count} {a.all.pools.Count}").ToList();
        Assert.IsEmpty(lacks);
    }

    [Test]
    public void TheDamsIslandLiesFarOutAndMovesNothingThatStoodThereBefore()
    {
        var far = new List<float>();
        for (int world = 1; world <= 20; world++)
        {
            KindsApart before = All(world), with = KindsApart.Of(world, NewKinds.All | NewKinds.Dam, SleepingHillPlace.All);
            Assert.IsNotNull(with.dam, $"world {world}");
            CollectionAssert.AreEqual(before.Stood, with.Stood.Take(before.Stood.Count), $"world {world}");
            Assert.GreaterOrEqual(before.Stood.Min(s => World.Distance(s, with.dam.Value)), DamPlaces.Apart[^1]);
            far.Add(World.Distance(with.dam.Value, World.HomeCentre) / 1000f);
        }
        TestContext.Out?.WriteLine($"{far.Min():0} to {far.Max():0} km from home, {far.Average():0} in the mean");
        Assert.That(far.Min(), Is.GreaterThanOrEqualTo(DamPlaces.NearestKm));
        Assert.That(far.Max(), Is.LessThanOrEqualTo(DamPlaces.FarthestKm));
    }

    [Test]
    public void TheDamsIslandAloneLiesInTheSameRingOfSeaInEveryWorld()
    {
        for (int world = 1; world <= 12; world++)
        {
            var at = DamStandsIn.Of(new IslandWorld(), world);
            Assert.IsNotNull(at, $"world {world}");
            Assert.That(World.Distance(at.Value, World.HomeCentre) / 1000f, Is.InRange(DamPlaces.NearestKm, DamPlaces.FarthestKm), $"world {world}");
        }
    }

    [Test]
    public void OneKindAloneKeepsItsOwnPlacesAndNothingIsSharedUnasked()
    {
        Assert.AreEqual(NewKinds.None, KindsApart.Asked);
        Assert.IsNull(KindsApart.Shared(1));
        Assert.AreEqual(1 + SpirePlaces.Middles + SpirePlaces.Smalls, new SpireIslesHanded(new IslandWorld()).Of(1).Count);
    }
}
