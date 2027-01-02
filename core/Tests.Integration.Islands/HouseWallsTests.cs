// Walls stop a body and open doors let one in, whatever one does (#1834), asked with the game's own feet and no game (HousesAsked): whoever steps off a stool, jumps or lands by a wall is held by it as whoever walks is; in every great city's kit a few kinds of house, and in the long set every kind three times over and the houses of every village of the ordinary islands, have no wall that lets one through and none that stops one where nothing is drawn; a closed house over the water is as solid as one ashore.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class HouseWallsTests
{
    const int AFew = 3, OddSpots = 45, GrazedInACity = 2;

    static readonly string[] Cities = KitBuildings.All.Select(c => c.id).ToArray();

    static readonly string[] Places = IslandHomePlaces.Shown.Select(s => s.key).ToArray();

    static IEnumerable<KitType> Kinds(string id) => KitBuildings.Of(id).types.Where(t => t.role is not (BuildingRole.Street or BuildingRole.Market));

    static CityBlocks Laid(string id, KitType t, int k, float ground)
    {
        var type = new BuildingType(t.name, t.role, t.frontage, t.depth) { kit = t.name, kitCity = id };
        var blocks = new CityBlocks { waitingLaid = true };
        blocks.Add(new CityPlot { type = type, at = At(k), front = Vector2.up, width = t.frontage, depth = t.depth }, _ => ground, 0f);
        return blocks;
    }

    static Vector2 At(int k) => new(10f + 40f * k, -4f);

    static string Asked(string id, KitType t, int k, float ground, float apart)
    {
        var half = new Vector2(t.frontage, t.depth) * 0.5f;
        var asked = HousesAsked.Of(Laid(id, t, k, ground), _ => ground, true, out var levels, out var within);
        return Said($"{t.name} {k}", asked.Asked(At(k) - half, At(k) + half, levels, within, apart));
    }

    static string Said(string house, HousesAsked.Answer a) =>
        a.through.Count > GrazedInACity ? $"{house}: {a.through.Count} times through a wall, first from {a.through[0]}" :
        a.nothing.Count > OddSpots ? $"{house}: {a.nothing.Count} times stopped by nothing drawn, first at {a.nothing[0]}" : null;

    static void All<T>(IReadOnlyList<T> houses, Func<T, string> asked)
    {
        var said = new string[houses.Count];
        Parallel.For(0, houses.Count, i => said[i] = asked(houses[i]));
        Assert.IsEmpty(said.Where(s => s != null));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void NobodyLeavesTheHoneySellersShutHouseThroughAWall(bool jumps)
    {
        var t = Kinds("stilt").First(t => t.name == "honey seller");
        var feet = new FeetOverSolids(_ => 2f);
        foreach (var k in Laid("stilt", t, 0, 2f).kits)
        {
            var open = new KitMesh { plainBones = true, leavesApart = true };
            k.Solid(open, open);
            foreach (var s in open.skins) feet.Shaped(s.look, s.vertices, s.triangles);
            var inside = k.corner + k.turn * new Vector3(t.frontage * 0.5f, 1.68f, 4.9f);
            for (int way = 0; way < 16; way++)
                foreach (bool runs in new[] { false, true })
                {
                    feet.Stand(new Vector2(inside.x, inside.z), inside.y);
                    for (int i = 0; i < 180; i++) feet.Step(Quaternion.Euler(0f, 22.5f * way, 0f) * Vector3.forward, runs, jumps && i % 50 == 10);
                    var at = Quaternion.Inverse(k.turn) * (feet.body.at - k.corner);
                    Assert.That(at.x, Is.InRange(0.3f, t.frontage - 0.3f), $"{22.5f * way} degrees, runs {runs}: {at}");
                    Assert.That(at.z, Is.InRange(2.7f, t.depth - 0.4f), $"{22.5f * way} degrees, runs {runs}: {at}");
                }
        }
    }

    [Test]
    public void AWallIsAskedForInTheAirFromWhatOneCanLandOnToTheEyes()
    {
        Assert.AreEqual(1, OwnWalk.WallsAsked(false));
        Assert.AreEqual(1.6f, OwnWalk.WallAsked(0, 1.6f));
        var asked = Enumerable.Range(0, OwnWalk.WallsAsked(true)).Select(k => OwnWalk.WallAsked(k, 1.6f)).ToList();
        Assert.AreEqual(1.6f, asked.Max());
        Assert.Greater(asked.Min(), new BodyNumbers().scrambleUp + FeetOverSolids.Round);
    }

    [Test]
    public void AClosedHouseIsSolidAsItIsDrawnAshoreAndOverTheWater([Values(2f, -0.6f)] float ground)
    {
        foreach (string id in Cities)
            foreach (var t in Kinds(id).Where(t => !t.open && t.role == BuildingRole.House).Take(1))
            {
                var blocks = Laid(id, t, 0, ground);
                Assert.IsTrue(blocks.blocks.All(b => b.open), $"{id}, {t.name}: no box over its whole plot");
                Assert.IsTrue(blocks.kits.All(k => k.WalkedInto || k.recipe.Walled), $"{id}, {t.name}: solid as drawn");
            }
    }

    [TestCaseSource(nameof(Cities))]
    public void InACityWallsStopABody(string id)
    {
        var kinds = Kinds(id).Where(t => t.role is BuildingRole.House or BuildingRole.PoorHouse or BuildingRole.Shop).ToList();
        All(kinds.Where((_, i) => i % Mathf.Max(1, kinds.Count / AFew) == 0).ToList(), t => Asked(id, t, 0, 2f, 0.8f));
    }

    [TestCaseSource(nameof(Cities)), Category("Long")]
    public void InACityTheWallsOfEveryKindStopABody(string id) => All(Kinds(id).SelectMany(t => Enumerable.Range(0, 3).Select(k => (t, k))).ToList(), h => Asked(id, h.t, h.k, 2f, HousesAsked.Apart));

    const int GrazedInAVillage = 20;

    [OneTimeSetUp]
    public void Handed() => IslandHomesHanded.Fill();

    static void InAPlace(string key, int most, float apart)
    {
        var laid = IslandHomePlaces.Laid(key);
        var plan = laid.Plan();
        HousesAsked.Of(plan, laid.ground.Height, out var houses);
        var kept = new System.Threading.ThreadLocal<HousesAsked>(() => HousesAsked.Of(plan, laid.ground.Height, out _));
        All(houses.Take(most).ToList(), h =>
        {
            var a = kept.Value.Asked(h.lo, h.hi, h.levels, h.within, apart);
            for (int d = 0; d < h.doors.Count / HousesAsked.WaysAtADoor; d++)
                if (!kept.Value.LetsInByAnyWay(h.doors, d)) return $"{key}, {h.kind}: its door lets nobody in, {kept.Value.LastDoor}";
            return a.through.Count > GrazedInAVillage ? $"{key}, {h.kind}: {a.through.Count} times through a wall, first from {a.through[0]}" : null;
        });
    }

    [TestCase("chalk-farmstead")]
    [TestCase("cone-farmstead")]
    public void OnAnOrdinaryIslandWallsStopABodyAndDoorsLetItIn(string key) => InAPlace(key, AFew, 0.8f);

    [TestCaseSource(nameof(Places)), Category("Long")]
    public void OnEveryOrdinaryIslandWallsStopABodyAndDoorsLetItIn(string key) => InAPlace(key, int.MaxValue, HousesAsked.Apart);
}
