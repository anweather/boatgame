// What a crew gave back on the near isle and sees there from then on (NearKept, -three-hours): a board by the door of the one it was for, clear of the walls, the ways and every door, on dry ground, with as many things on it as were given and never more than fit; and home's own words for each such thing name nobody and nothing on the screen. And the ways of the home village, by which its people and the first hours' crew go: none of them is cut off from the rest.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class NearKeptTests
{
    static NearIsleMade made;

    [OneTimeSetUp]
    public void Made()
    {
        var laid = new NearIsleLaid();
        _ = laid.Plan;
        made = new NearIsleMade(laid);
    }

    [OneTimeTearDown]
    public void GiveBack()
    {
        NearIsleGround.Fill();
        NearVillageMade.Hand(() => NearIsleGround.Made.Plan, NearIsleGround.Made, null, null);
    }

    [Test]
    public void EachBoardStandsByTheDoorOfWhoeverItWasFor()
    {
        CollectionAssert.AreEquivalent(Finds.All.Where(f => f.TheirsToKeep).Select(f => f.find), NearKept.Given);
        var at = NearKept.Given.Select(f => (f, home: NearKept.HomeOf(made.plan, f), place: NearKept.Beside(made.plan, made.Solids(), f))).ToList();
        foreach (var (f, home, place) in at)
        {
            Assert.IsTrue(place.HasValue, f.ToString());
            var p = place.Value.at;
            TestContext.Out?.WriteLine($"{f}: {(new Vector2(p.x, p.z) - home.DoorOut).magnitude:0.0} m from the door of {home.name}, at {made.plan.site.Local(new Vector2(p.x, p.z))}, turned {place.Value.turn:0}");
            Assert.LessOrEqual((new Vector2(p.x, p.z) - home.DoorOut).magnitude, NearKept.Farthest);
            Assert.Greater(p.y, 0.5f, "dry");
        }
        CollectionAssert.AllItemsAreUnique(at.Select(a => a.home.index));
    }

    [Test]
    public void ThereAreAsManyOnItAsWereGiven()
    {
        foreach (var f in NearKept.Given)
        {
            int[] parts = Enumerable.Range(1, 4).Select(k => KitMesh.Of(NearKept.Of(f, k)).Triangles).ToArray();
            Assert.Less(parts[0], parts[1]);
            Assert.Less(parts[1], parts[2]);
            Assert.AreEqual(parts[2], parts[3], "no more than fit");
        }
    }

    [Test]
    public void HomeKnowsEachOfThemAndSaysNoName()
    {
        foreach (var row in Finds.All)
        {
            string said = Finds.AtHome((int)row.find);
            Assert.AreEqual(row.TheirsToKeep, said != null, row.find.ToString());
            if (said != null) StringAssert.DoesNotContain(row.to, said);
        }
    }

    [Test]
    public void NoWayOfTheHomeVillageIsCutOffFromTheOthers([NUnit.Framework.Range(1, 12)] int seed)
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        foreach (var w in plan.ways)
            foreach (var p in w.line) Assert.Less(HomeVillageWalks.Walk(plan, p, plan.site.middle), 300f, $"{w.name} at {plan.site.Local(p)}");
    }
}
