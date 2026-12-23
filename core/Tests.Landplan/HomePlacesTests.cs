// The home island's five places (#1555, HomePlaces): on the same ground whatever the seed, dry, off every stream, no steeper than 1 in 3, off the kept pieces, away from the village and from each other (the spring and the cairn nearest, the hanging valley having no other gentle ground); there only when the islands' world is asked for them, and going with a moved island; the way kept open for the pole star; what stands too near taken out and nothing else.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomePlacesTests
{
    protected virtual int[] Seeds => new[] { 1, 13 };
    const float SpringFromCairn = 100f;

    [Test]
    public void TheFiveStandOnTheSameGoodGround()
    {
        var first = IslandPlan.MakeGrownHome(1, true);
        foreach (int seed in Seeds)
        {
            var plan = IslandPlan.MakeGrownHome(seed, true);
            var g = plan.Grown;
            Assert.That(plan.Places.all.Select(p => p.kind), Is.EqualTo(HomePlaces.Kinds));
            foreach (var p in plan.Places.all)
            {
                var at = p.World(plan);
                Assert.That((at - first.Places[p.kind].World(first)).magnitude, Is.LessThan(0.01f), $"seed {seed}: the {p.kind} has moved");
                Assert.That(plan.Height(at), Is.EqualTo(first.Height(at)).Within(0.05f), $"seed {seed}: the {p.kind}'s ground");
                float lowest = float.MaxValue;
                for (int k = 0; k < 16; k++) lowest = Mathf.Min(lowest, plan.Height(at + new Vector2(Mathf.Cos(k * Mathf.PI / 8f), Mathf.Sin(k * Mathf.PI / 8f)) * p.reach));
                float steepest = HomePlaces.SteepestWithin(plan.Height, at, p.reach), stream = g.StreamDistance(at) - GrownHome.StreamHalf, nearest = plan.Places.all.Where(q => q.kind != p.kind).Min(q => (q.local - p.local).magnitude);
                TestContext.Out?.WriteLine($"PLACE seed {seed} {p.kind} {at}: {plan.Height(at):0.0} m up, lowest {lowest:0.0}, steepest {steepest:0.00}, water {stream:0.0} m off, village {(at - plan.village).magnitude:0} m, kept ground {g.KeptOutside(at):0} m, nearest other {nearest:0} m");
                Assert.That(lowest, Is.GreaterThan(2f), $"seed {seed}: the {p.kind} is wet");
                Assert.That(steepest, Is.LessThanOrEqualTo(1f / 3f), $"seed {seed}: the {p.kind} on a slope");
                Assert.That(stream, Is.GreaterThan(p.reach), $"seed {seed}: the {p.kind} in a stream");
                Assert.That((at - plan.village).magnitude, Is.GreaterThan(HomePlaces.FromVillage));
                Assert.That(g.KeptOutside(at), Is.GreaterThan(p.clear), $"seed {seed}: the {p.kind} on kept ground");
                bool springAndCairn = p.kind is HomePlaceKind.Spring or HomePlaceKind.LookoutCairn;
                Assert.That(nearest, Is.GreaterThan(springAndCairn ? SpringFromCairn : HomePlaces.Apart), $"seed {seed}: the {p.kind} beside another");
            }
        }
    }

    [Test]
    public void EachIsWhereItsNameSays()
    {
        var plan = IslandPlan.MakeGrownHome(1, true);
        var g = plan.Grown;
        Vector2 At(HomePlaceKind k) => plan.Places[k].World(plan);
        Assert.That(plan.Height(At(HomePlaceKind.LookoutCairn)), Is.GreaterThan(g.Highest - 1f), "the cairn on the summit");
        Assert.That((At(HomePlaceKind.NotchedStone) - g.WestPeak).magnitude, Is.LessThan(60f));
        Assert.That(plan.Height(At(HomePlaceKind.Spring)), Is.GreaterThan(g.falls.bed[g.fallsLip]), "the spring over the falls");
        Assert.That(g.Zone(At(HomePlaceKind.GreatOldTree)), Is.EqualTo(GrownZone.Lowland));
        var longest = g.streams.OrderByDescending(s => s.Length).First();
        Assert.That(GrownHome.Nearest(longest, At(HomePlaceKind.GreatOldTree), out _), Is.LessThanOrEqualTo(HomePlaces.TreeStreamTo));
        g.Shape(At(HomePlaceKind.OldCamp), out _, out _, out float ashore);
        Assert.That(ashore, Is.InRange(HomePlaces.CampAshoreFrom, HomePlaces.CampAshoreTo), "above the beach");
        Assert.That(g.Local(At(HomePlaceKind.OldCamp)).x, Is.GreaterThan(g.eastEnd + g.length - 200f), "on the far western shore");
    }

    [Test]
    public void TheyAreThereOnlyWhenAskedFor()
    {
        var grown = new IslandOptions().WithHomeGrown(true);
        Assert.IsNull(new IslandWorld(grown).Home(1).Places);
        Assert.IsNull(new IslandWorld(new IslandOptions().WithHomePlaces(true)).Home(1).Places, "today's smaller home has none");
        var plan = new IslandWorld(grown.WithHomePlaces(true).WithRocksHidden(true)).Home(1);
        Assert.IsNotNull(plan.Places, "the option outlives the others");
        var moved = plan.Moved(1000f);
        foreach (var p in plan.Places.all) Assert.That((p.World(moved) - p.World(plan) - new Vector2(1000f, 0f)).magnitude, Is.LessThan(0.01f));
    }

    [Test]
    public void OnlyWhatStandsTooNearIsTakenOut()
    {
        var plan = IslandPlan.MakeGrownHome(1, true);
        var tree = plan.Places[HomePlaceKind.GreatOldTree];
        var pieces = new List<Vector2> { tree.local, tree.local + new Vector2(tree.clear + 0.5f, 0f), tree.local + new Vector2(tree.clear + 1.5f, 0f), Vector2.zero };
        HomePlaces.OffThePlaces(plan, pieces, p => p, _ => 1f);
        Assert.That(pieces, Is.EqualTo(new[] { tree.local + new Vector2(tree.clear + 1.5f, 0f), Vector2.zero }));
        var kept = new List<Vector2> { tree.local };
        HomePlaces.OffThePlaces(IslandPlan.MakeGrownHome(1), kept, p => p, _ => 1f);
        Assert.That(kept.Count, Is.EqualTo(1));
        Assert.That(plan.Places.Grown(tree.local, 1.2f), Is.EqualTo(0f), "bare at its middle");
        Assert.That(plan.Places.Grown(tree.local + new Vector2(tree.trodden + 1.3f, 0f), 1.2f), Is.EqualTo(1f), "grass past the trodden ground");
        var trodden = plan.Places.TroddenAt(plan, HomePlaceKind.GreatOldTree);
        Assert.IsTrue(trodden.Area);
        Assert.That(trodden.halfWide[0], Is.LessThanOrEqualTo(PathNear.MostHalfWide));
    }

    [Test]
    public void ATallTreeNorthOfTheStoneIsInTheStarsWayAndALowOrAFarOneIsNot()
    {
        var places = IslandPlan.MakeGrownHome(1, true).Places;
        var eye = places.starEye;
        Vector3 Foot(float east, float north) => new(eye.x + east, eye.y - HomePlaces.EyeHigh, eye.z + north);
        Assert.IsTrue(places.InTheStarsWay(Foot(0f, 25f), 10f));
        Assert.IsFalse(places.InTheStarsWay(Foot(0f, 25f), 1f));
        Assert.IsFalse(places.InTheStarsWay(Foot(0f, 80f), 10f));
        Assert.IsFalse(places.InTheStarsWay(Foot(12f, 25f), 10f));
        Assert.IsFalse(places.InTheStarsWay(Foot(0f, -10f), 10f));
    }
}

[Category("Long")]
public class HomePlacesEverySeedTests : HomePlacesTests
{
    protected override int[] Seeds => Enumerable.Range(1, 20).ToArray();
}
