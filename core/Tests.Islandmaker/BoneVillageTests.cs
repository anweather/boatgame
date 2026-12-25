using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The bone city's village (C96): its four layouts of the city's own pieces and plan, eight to fifteen homes along a short spine and rib lanes bending back toward its tail, a play green with its things and a fence, a midden downwind of every home and kelp racks beside it, nothing standing in another or on a street, and four shapes; laid on Rik's and Mawas's islands at each of the hinterland's villages, its streets drawn as the island's ways and its road from the city.
public class BoneVillageTests
{
    static readonly int[] Seeds = { 1, 2, 3, 7, 11, 40 };
    static readonly Vector2[] Winds = { new(1f, 0f), new(0f, 1f), new(-0.6f, 0.8f), new(0f, -1f) };

    [Test]
    public void EachLayoutHasItsHomesItsGreenItsMiddenDownwindAndItsRacks()
    {
        foreach (int seed in Seeds)
            foreach (var wind in Winds)
                for (int layout = 0; layout < BoneVillage.Layouts; layout++)
                {
                    var plan = BoneVillage.Plan(layout, seed, wind);
                    int homes = plan.Count(VillagePiece.House) + plan.Count(VillagePiece.Hut);
                    Assert.AreEqual(BoneVillage.HousesOf(seed), homes, $"layout {layout} seed {seed} wind {wind}: its homes");
                    Assert.That(homes, Is.InRange(BoneVillage.FewestHouses, BoneVillage.MostHouses));
                    Assert.Greater(plan.Count(VillagePiece.Hut), 0, $"layout {layout} seed {seed}: kelp huts");
                    Assert.Greater(plan.Count(VillagePiece.Play), 1, $"layout {layout} seed {seed}: play things on its green");
                    Assert.Greater(plan.Count(VillagePiece.Fence), 2, $"layout {layout} seed {seed}: its green fenced");
                    Assert.AreEqual(1, plan.Count(VillagePiece.Midden), $"layout {layout} seed {seed}: one midden");
                    Assert.Greater(plan.Count(VillagePiece.Rack), 0, $"layout {layout} seed {seed} wind {wind}: kelp racks");
                    var midden = plan.parts.Single(p => p.piece == VillagePiece.Midden);
                    foreach (var h in plan.parts.Where(p => p.piece is VillagePiece.House or VillagePiece.Hut))
                        Assert.Greater(Vector2.Dot(midden.at - h.at, wind), 0f, $"layout {layout} seed {seed} wind {wind}: the midden downwind of the home at {h.at}");
                    Assert.IsTrue(plan.streets.Count(s => s.spine) == 1 && plan.streets.Count(s => !s.spine) >= 3, $"layout {layout}: a spine and its rib lanes");
                    foreach (var lane in plan.streets.Where(s => !s.spine))
                        Assert.Less(lane.points[^1].y, lane.points[0].y, $"layout {layout}: a rib lane bends back toward the tail");
                }
    }

    [Test]
    public void NothingStandsInAnotherOrOnAStreetAndEveryHomeFacesOne()
    {
        foreach (int seed in Seeds)
            foreach (var wind in Winds)
                for (int layout = 0; layout < BoneVillage.Layouts; layout++)
                {
                    var plan = BoneVillage.Plan(layout, seed, wind);
                    var built = plan.parts.Where(p => p.piece is VillagePiece.House or VillagePiece.Hut or VillagePiece.Midden or VillagePiece.Rack).ToList();
                    for (int i = 0; i < built.Count; i++)
                        for (int j = i + 1; j < built.Count; j++)
                            Assert.IsFalse(Overlap(built[i], built[j]), $"layout {layout} seed {seed}: the {built[i].piece} at {built[i].at} and the {built[j].piece} at {built[j].at}");
                    foreach (var p in plan.parts.Where(p => p.piece != VillagePiece.Fence))
                        foreach (var s in plan.streets)
                            for (int k = 1; k < s.points.Count; k++)
                                Assert.Greater(BoneVillage.Segment(p.at, s.points[k - 1], s.points[k]), s.Half, $"layout {layout} seed {seed}: the {p.piece} at {p.at} on a street");
                    foreach (var h in plan.parts.Where(p => p.piece is VillagePiece.House or VillagePiece.Hut))
                    {
                        var door = h.at + h.front * (h.depth * 0.5f + 1.5f);
                        float nearest = plan.streets.Min(s => Enumerable.Range(1, s.points.Count - 1).Min(k => BoneVillage.Segment(door, s.points[k - 1], s.points[k]) - s.Half));
                        Assert.Less(nearest, 1.5f, $"layout {layout} seed {seed}: the {h.piece} at {h.at} faces its street");
                    }
                }
    }

    [Test]
    public void TheFourLayoutsAreFourShapes()
    {
        var prints = new HashSet<string>();
        for (int layout = 0; layout < BoneVillage.Layouts; layout++)
            prints.Add(string.Join(";", BoneVillage.Plan(layout, 7, Winds[0]).streets.SelectMany(s => s.points).Select(p => $"{p.x:0} {p.y:0}")));
        Assert.AreEqual(BoneVillage.Layouts, prints.Count);
    }

    [Test]
    public void TheVillageIsDrawnFromItsKitAsTheWorkbenchLaysIt()
    {
        for (int b = 0; b < BoneVillage.Layouts; b++)
        {
            var r = KitBlueprints.Make("bone", BoneVillage.Name, BoneVillage.Wide, BoneVillage.Deep, 1 + b, b);
            Assert.IsNotNull(r, $"layout {b}");
            Assert.AreEqual(b, BoneFarmstead.BlueprintOf(r), $"layout {b}: its blueprint");
            Assert.Greater(r.near.Count, 300, $"layout {b}: its pieces drawn");
            Assert.IsFalse(string.IsNullOrEmpty(r.shut), $"layout {b}: says why it is not entered whole");
        }
    }

    [Test, Category("Long")]
    public void RiksAndMawassVillagesAreLaidWithTheirStreetsAndRoads([Values(1, 13)] int seed)
    {
        var (shape, sites) = CityPlanTests.Settle(seed, "bone");
        var h = shape.hinterland;
        Assert.AreEqual(h.Count(HinterlandPlaceKind.Village), h.villages.Count, $"seed {seed}: a village at each of its places");
        foreach (var v in h.villages)
        {
            int homes = v.parts.Count(p => p.piece is VillagePiece.House or VillagePiece.Hut);
            TestContext.Out?.WriteLine($"seed {seed} {sites.city.name}: the village at {v.at}, layout {v.layout + 1}{(v.mirrored ? " mirrored" : "")}, {homes} homes, {v.parts.Count} pieces, {v.ways.Count} streets; left out {v.unfirm} on unfirm ground, {v.onRoads} on a road");
            Assert.That(homes, Is.InRange(6, BoneVillage.MostHouses), $"seed {seed}: the village at {v.at}'s homes on firm ground");
            foreach (var w in v.ways)
            {
                Assert.IsTrue(shape.ways.Contains(w), "its streets are the island's ways");
                Assert.IsTrue(w.laid && w.hinterland);
            }
            foreach (var p in v.parts) Assert.AreNotEqual(IslandGround.Field, shape.GroundAt(p.at), $"seed {seed}: a field under the {p.piece} at {p.at}");
            var midden = v.parts.FirstOrDefault(p => p.piece == VillagePiece.Midden);
            if (midden != null)
                foreach (var home in v.parts.Where(p => p.piece is VillagePiece.House or VillagePiece.Hut))
                    Assert.GreaterOrEqual(Vector2.Dot(midden.at - home.at, sites.city.wind), -0.01f, $"seed {seed}: the midden downwind of the home at {home.at}");
        }
        foreach (var place in h.places)
        {
            Assert.IsNotNull(place.road, $"seed {seed}: a road to the {place.kind} at {place.at}");
            Assert.IsTrue(shape.ways.Contains(place.road), $"seed {seed}: the road to the {place.kind} at {place.at} is drawn");
            Assert.IsTrue(place.road.laid && place.road.hinterland);
        }
    }

    [Test]
    public void AFieldWallFollowsItsGroundInLengthsOfShingleCappedWithVertebrae()
    {
        var rise = new List<float> { 0f, 0.3f, 0.7f, 0.6f };
        var r = BoneFieldWall.Make(rise, 5);
        Assert.AreEqual(rise.Count * BoneFieldWall.Step, r.frontage, 1e-4f);
        Assert.AreEqual(rise.Count * 2, r.near.Count, "a length of shingle and its cap each");
        Assert.IsFalse(string.IsNullOrEmpty(r.shut));
        for (int k = 0; k < rise.Count; k++)
        {
            var cap = r.near[k * 2 + 1];
            Assert.AreEqual("bone.vertebra", cap.look);
            Assert.Greater(cap.at.y, rise[k] + BoneFieldWall.High * 0.8f, $"length {k}: its cap on its own ground");
        }
    }

    static bool Overlap(VillageThing a, VillageThing b)
    {
        foreach (var ax in new[] { a.front, new Vector2(a.front.y, -a.front.x), b.front, new Vector2(b.front.y, -b.front.x) })
        {
            float ra = Reach(a, ax), rb = Reach(b, ax);
            if (Mathf.Abs(Vector2.Dot(b.at - a.at, ax)) >= ra + rb - 0.05f) return false;
        }
        return true;
    }

    static float Reach(VillageThing p, Vector2 axis) => Mathf.Abs(Vector2.Dot(new Vector2(p.front.y, -p.front.x), axis)) * p.frontage * 0.5f + Mathf.Abs(Vector2.Dot(p.front, axis)) * p.depth * 0.5f;
}
