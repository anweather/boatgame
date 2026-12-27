// The fjord town's homes from inside (FjordHomes, FjordHousehold, FjordThings, FjordFolk): something behind every door by who the plan says lives there, all eight kinds among them, nobody like the house beside them; nothing a home wants left out and all of it reached; a place to sleep for each, a fire, and a lamp in every room and in a window to the street; no more triangles than the caps' homes have; and its people where their things are, by the hour. That a body walks it all is TownsWalkedTests' to say.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FjordHomesTests
{
    const int CapsMost = 53761, Beside = 3;
    static readonly MadePlace place = PlaceList.Find(FjordTown.Key);
    static readonly Lazy<Dictionary<string, (SettlementBuilding b, KitRecipe r)>> made = new(() => place.Plan.buildings.Where(b => b.kit != null && b.household.lived).AsParallel().Select(b => (b, r: FjordTownKit.Make(b, CottageDress.Below(b, place.Ground.Height)))).ToDictionary(m => m.b.household.name, m => m));

    static Vector2 At(string home) => made.Value[home].b.at;

    [Test]
    public void SomebodyLivesInEveryHomeOfThePlanAndAllEightKindsAreThere()
    {
        foreach (var b in FjordTownDrawn.Plan.buildings.Where(b => b.Home))
        {
            var who = FjordHousehold.Of(b.name);
            Assert.IsNotNull(who, b.name);
            Assert.AreEqual(b.people, who.people, b.name);
            Assert.Greater(made.Value[b.name].r.storeys.Count, 0, b.name);
        }
        CollectionAssert.AreEquivalent(Enum.GetValues(typeof(FjordLiving)).Cast<FjordLiving>(), FjordHousehold.All.Select(h => h.living).Distinct());
        Assert.AreEqual(FjordHousehold.Owns.Values.Sum(o => o.Length), FjordHousehold.Owns.Values.SelectMany(o => o).Distinct().Count(), "one thing only theirs");
    }

    [Test]
    public void NoTwoNeighboursAreAlike()
    {
        foreach (var h in FjordHousehold.All)
            foreach (var o in FjordHousehold.All.Where(o => o != h).OrderBy(o => Vector2.Distance(At(o.home), At(h.home))).Take(Beside))
            {
                if (o.living == h.living && FjordHousehold.Owns[h.living].Length > 1) Assert.AreNotEqual(h.own, o.own, $"{h.home} and {o.home}");
                Assert.IsFalse(o.living == h.living && (h.dado, h.wall, h.wood, h.cloth) == (o.dado, o.wall, o.wood, o.cloth), $"{h.home} and {o.home} are painted alike");
                var a = made.Value[h.home].r.placedAt;
                int same = a.Count(p => made.Value[o.home].r.placedAt.Any(q => p.type == q.type && Vector3.Distance(p.front, q.front) < 0.35f));
                Assert.Less(same, Mathf.Max(4, a.Count / 2), $"{h.home} and {o.home} are laid alike");
            }
    }

    [Test]
    public void NothingAHomeWantsIsLeftOutAndAllOfItIsReached() => Assert.IsEmpty(made.Value.SelectMany(m => m.Value.r.storeys.SelectMany(l => l.wanting).Select(w => $"{m.Key}: {w}")));

    [Test]
    public void EveryHomeHasItsOwnThingAFireABedForEachALampInEachRoomAndOneToTheStreet()
    {
        foreach (var (name, (b, r)) in made.Value)
        {
            var who = FjordHousehold.Of(name);
            Assert.IsTrue(r.placedAt.Exists(p => p.type == who.own), $"{name} has no {who.own}");
            Assert.IsTrue(r.storeys.Exists(l => l.fire != null), $"{name} is cold");
            Assert.GreaterOrEqual(r.rests.Where(q => q.lying).Sum(q => q.takes), who.people, name);
            Assert.IsTrue(r.rests.Exists(q => !q.lying), $"{name}: nowhere to sit");
            foreach (var l in r.storeys) Assert.IsNotNull(l.lamp, $"{name}: a dark room");
            Assert.IsTrue(r.grown.Exists(g => !g.within && g.look == CityLooks.OiledLamp) && r.glows.Exists(g => g.look == CityLooks.OiledLamp), $"{name} shows the street no lamp");
        }
    }

    [Test]
    public void AHomeHasNoMoreTrianglesInsideThanTheCaps()
    {
        var each = made.Value.Values.Select(m => m.r.grown.Where(g => g.within).Sum(g => g.triangles.Count / 3) + m.r.within.Sum(s => s.tris)).ToList();
        TestContext.Out?.WriteLine($"{each.Count} homes, {each.Min()} to {each.Max()} triangles inside, {each.Sum()} in all; the caps' homes 15445 to {CapsMost}");
        Assert.LessOrEqual(each.Max(), CapsMost);
    }

    [Test]
    public void ALadderToASleepingShelfIsClimbedUntilOneLooksOntoIt()
    {
        int shelves = 0;
        foreach (var (name, (_, r)) in made.Value)
        {
            var solid = KitMesh.Of(r).skins.SelectMany(s => s.triangles.Select(t => s.vertices[t])).ToList();
            foreach (var c in r.climbs.Where(c => c.crawled))
            {
                var feet = new TownFeet(new[] { (0, solid) }, Enumerable.Empty<(Vector2, Vector2)>(), (_, _) => 0f, -10f);
                Vector3 foot = c.treads[0], head = TownHandsMade.ShelfHead(c.treads), faces = new Vector3(head.x - foot.x, 0f, head.z - foot.z).normalized;
                var l = new TownLadder { who = name, foot = foot, head = head, faces = faces, wide = 0.5f, before = foot - faces * 0.4f, past = head };
                TownHandsTried.Shelf(l, head, feet);
                Assert.IsNull(l.stopped, name);
                Assert.IsTrue(l.Line.EndsOnItsRungs, name);
                shelves++;
            }
        }
        Assert.Greater(shelves, 12);
    }

    [Test]
    public void EverythingIsWithinItsWalls()
    {
        foreach (var (name, (b, r)) in made.Value)
        {
            float top = r.near.Max(s => s.at.y + s.size.y);
            foreach (var g in r.grown.Where(g => g.within))
                foreach (var v in g.vertices)
                    if (v.x < 0f || v.z < 0f || v.x > b.wide || v.z > b.deep || v.y > top || v.y < -0.05f) Assert.Fail($"{name}: {g.look} at {v}");
        }
    }

    [Test]
    public void TheyAreAtHomeByTheirDayAndWhereTheirThingsAre()
    {
        foreach (var hour in new[] { PlaceHour.Dawn, PlaceHour.Noon, PlaceHour.Dusk })
        {
            var there = FjordFolk.Of(hour);
            TestContext.Out?.WriteLine($"{hour}: {string.Join(", ", there.GroupBy(p => p.does).OrderByDescending(g => g.Count()).Select(g => $"{g.Count()} {g.Key}"))}");
            foreach (var home in made.Value.Keys)
            {
                var at = there.Where(p => p.home == home).ToList();
                Assert.That(at.Count, Is.InRange(1, FjordHousehold.Of(home).people), $"{home}, {hour}");
                var (b, r) = made.Value[home];
                foreach (var p in at)
                {
                    var (corner, turn) = MadePlace.Upright(b);
                    var v = Quaternion.Inverse(turn) * (p.person.at - corner);
                    Assert.IsTrue(v.x > 0.1f && v.z > 0.1f && v.x < b.wide - 0.1f && v.z < b.deep - 0.1f, $"{home}: {p.does} at {v}");
                }
                for (int i = 0; i < at.Count; i++)
                    for (int k = i + 1; k < at.Count; k++) Assert.Greater(Vector3.Distance(at[i].person.at, at[k].person.at), 0.28f, $"{home}, {hour}: {at[i].does} and {at[k].does}");
            }
        }
        Assert.Greater(FjordFolk.Of(PlaceHour.Dawn).Count(p => p.does == "asleep"), 200);
        Assert.Greater(FjordFolk.Of(PlaceHour.Noon).Count(p => p.does == "cooks"), 40);
        Assert.Greater(FjordFolk.Of(PlaceHour.Dusk).Count(p => p.does == "eats"), 90);
    }
}
