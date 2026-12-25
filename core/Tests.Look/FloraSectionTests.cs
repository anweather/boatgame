using System.Linq;
using NUnit.Framework;

// The flora's section of the starting island (F60, FloraZones and FloraSection): the walk starts in open water beyond the reef and ends on the hilltop; its zones come in the island's order from the sea up; every plant stands in its own zone or one it also grows in, none of the kinds the home island lacks; every home kind whose zone the walk crosses stands on it at least once; and the same seed gives the same section.
public class FloraSectionTests
{
    static FloraSection Of(int seed) => FloraSection.Of(IslandPlan.MakeKeptHome(seed));

    [Test]
    public void TheWalkRunsFromBeyondTheReefToTheHilltop()
    {
        foreach (int seed in new[] { 1, 2, 3 })
        {
            var s = Of(seed);
            Assert.That(s.points.First().zone, Is.EqualTo(FloraZone.Deep), $"seed {seed}");
            Assert.That(s.points.Last().zone, Is.EqualTo(FloraZone.Hilltop), $"seed {seed}");
            Assert.That(s.Length, Is.GreaterThan(100f));
        }
    }

    [Test]
    public void ZonesComeInTheIslandsOrder()
    {
        var s = Of(1);
        int First(FloraZone z) => s.points.FindIndex(p => p.zone == z);
        var order = new[] { FloraZone.Deep, FloraZone.ReefFlat, FloraZone.Beach, FloraZone.Strand, FloraZone.VillageGardens, FloraZone.Hilltop };
        for (int i = 0; i + 1 < order.Length; i++)
        {
            Assert.That(First(order[i]), Is.GreaterThanOrEqualTo(0), order[i].ToString());
            Assert.That(First(order[i]), Is.LessThan(First(order[i + 1])), $"{order[i]} before {order[i + 1]}");
        }
        Assert.That(First(FloraZone.StreamBank), Is.GreaterThan(First(FloraZone.VillageGardens)));
    }

    [Test]
    public void EveryPlantStandsInItsZone()
    {
        var s = Of(1);
        Assert.That(s.plants, Is.Not.Empty);
        foreach (var p in s.plants)
        {
            var r = PlantKit.Of(p.kind);
            var at = s.At(p.along);
            Assert.That(at.zone == r.zone || r.also.Contains(at.zone), Is.True, $"{p.kind} at {p.along:0} m in {at.zone}");
            Assert.That(r.onHome, Is.True, p.kind.ToString());
            Assert.That(PlantKit.Variations(p.kind), Does.Contain(p.variation));
        }
    }

    [Test]
    public void EveryHomeKindWhoseZoneIsCrossedStandsThere()
    {
        var s = Of(1);
        foreach (var r in PlantKit.All().Where(r => r.onHome))
        {
            bool crossed = s.points.Any(p => p.zone == r.zone && p.across >= r.bandFrom && p.across <= r.bandTo);
            if (crossed) Assert.That(s.plants.Any(p => p.kind == r.kind), Is.True, r.kind.ToString());
        }
    }

    [Test]
    public void TheSameSeedGivesTheSameSection()
    {
        var a = Of(1);
        var b = Of(1);
        Assert.That(b.plants.Count, Is.EqualTo(a.plants.Count));
        for (int i = 0; i < a.plants.Count; i++)
        {
            Assert.That(b.plants[i].kind, Is.EqualTo(a.plants[i].kind));
            Assert.That(b.plants[i].along, Is.EqualTo(a.plants[i].along));
            Assert.That(b.plants[i].variation, Is.EqualTo(a.plants[i].variation));
            Assert.That(b.plants[i].tintU, Is.EqualTo(a.plants[i].tintU));
        }
    }
}
