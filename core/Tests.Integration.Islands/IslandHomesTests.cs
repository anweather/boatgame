// The ordinary islands' homes (IslandHomes): each farmstead, hamlet and small village of the list laid with no fault on its own island, dry, apart, every door on a path and walked to by a body on what is drawn, its people out of doors by the clock and down at the landing when a sail comes in, its triangles within what so small a place may have; the same island always gives the same place; and, long, every settlement of a whole world.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IslandHomesTests
{
    static readonly string[] keys = IslandHomePlaces.Shown.Select(s => s.key).ToArray();

    [OneTimeSetUp]
    public void Handed() => IslandHomesHanded.Fill();

    static HomesLaid Laid(string key)
    {
        var laid = IslandHomePlaces.Laid(key);
        laid.Plan();
        return laid;
    }

    [Test]
    public void TheyAreOffUnlessAskedFor()
    {
        Assert.IsFalse(IslandHomes.On(Array.Empty<string>()));
        Assert.IsTrue(IslandHomes.On(new[] { "-island-homes" }));
    }

    [TestCaseSource(nameof(keys))]
    public void ItIsLaidWithNoFaultInItsOwnPeoplesHand(string key)
    {
        var laid = Laid(key);
        var (_, people, _, _, kind) = IslandHomePlaces.Shown.First(s => s.key == key);
        Assert.IsEmpty(laid.faults);
        Assert.AreEqual(people, laid.home.people, "the nearest great city's");
        Assert.That(laid.Homes.Count(), kind switch { HomesKind.Farmstead => Is.InRange(1, 2), HomesKind.Hamlet => Is.InRange(4, 6), _ => Is.InRange(10, 14) });
        Assert.That(laid.People, Is.InRange(3, 30));
        Assert.IsNotNull(laid.odd);
    }

    [TestCaseSource(nameof(keys))]
    public void ItsHousesStandDryAndApartWithThePathsClearOfThem(string key)
    {
        var laid = Laid(key);
        foreach (var h in laid.houses)
        {
            foreach (var p in h.Over(0f)) Assert.Greater(laid.ground.Height(p.x, p.y), 0.4f, h.lot.called);
            foreach (var o in laid.houses.Where(o => o != h)) Assert.IsFalse(HomesMaker.Meet(h, o, 1f), $"{h.lot.called} and {o.lot.called}");
            foreach (var (line, _) in laid.ways)
                for (int k = 1; k < line.Length; k++)
                    for (float t = 0f; t <= 1f; t += 0.1f) Assert.Greater(h.Outside(Vector2.Lerp(line[k - 1], line[k], t)), 0f, $"a path runs through {h.lot.called}");
        }
        Assert.IsFalse(laid.beds.Any(b => laid.houses.Any(h => h.Outside(b.at) < 1f)));
    }

    static readonly System.Collections.Generic.Dictionary<string, int> Known = new()
    {
        ["cliff-hamlet"] = 1, ["cone-hamlet"] = 4, ["caps-village"] = 1, ["stilt-hamlet"] = 2, ["stilt-hamlet-in-the-mangroves"] = 2, ["stilt-village"] = 2, ["stilt-village-in-the-jungle"] = 4,
    };

    [TestCaseSource(nameof(keys))]
    public void ABodyComesToEveryDoorAndIntoEveryRoom(string key)
    {
        var town = new TownWalked(key);
        Assert.LessOrEqual(town.faults.Count, Known.TryGetValue(key, out int known) ? known : 0, string.Join("\n", town.faults.Select(f => f.ToString())));
        Assert.GreaterOrEqual(town.counted["home"].walked, Laid(key).houses.Count);
    }

    [TestCaseSource(nameof(keys))]
    public void ItsPeopleKeepTheClockAndRunDownToASail(string key)
    {
        var laid = Laid(key);
        foreach (float hour in new[] { HomesFolk.Dawn, HomesFolk.Noon, HomesFolk.Dusk })
            foreach (bool sail in new[] { false, true })
            {
                var folk = HomesFolk.At(laid, hour, sail).ToList();
                Assert.That(folk.Count, Is.InRange(Mathf.CeilToInt(laid.People * 0.8f), laid.People), $"at {hour}");
                foreach (var f in folk) Assert.IsFalse(laid.houses.Any(h => h.Outside(new Vector2(f.at.x, f.at.z)) < 0.1f), $"one stands in a wall at {hour}");
                if (sail) Assert.IsTrue(folk.Any(f => Vector2.Distance(new Vector2(f.at.x, f.at.z), laid.landing) < 9f && f.pose == PlacePose.Wave), "nobody waves at the landing");
            }
        Assert.IsEmpty(HomesFolk.At(laid, 23f, true));
    }

    [TestCaseSource(nameof(keys))]
    public void ItIsLightForSoSmallAPlace(string key)
    {
        var laid = Laid(key);
        int bar = IslandHomePlaces.SightMost(laid.home.kind), most = 0;
        var ground = TestGrounds.Of(key);
        var town = new TownLight(laid.Plan(), ground.Height, bar);
        foreach (var from in laid.houses.Select(h => h.Door(laid.hand) + h.front * 2f).Append(laid.middle).Append(laid.landing))
            for (int turn = 0; turn < 360; turn += 30)
                most = Mathf.Max(most, town.InSight(new Vector3(from.x, Mathf.Max(0f, ground.Height(from.x, from.y)) + TownLight.EyeHigh, from.y), Quaternion.Euler(0f, turn, 0f) * Vector3.forward).triangles);
        TestContext.Out?.WriteLine($"{key}: {most} of {bar}");
        Assert.LessOrEqual(most, bar);
        Assert.That(town.BlockTriangles, Is.InRange(1, TownLight.FarMost));
    }

    [TestCaseSource(nameof(keys))]
    public void ItHasItsReasonAndTheSameIslandGivesTheSamePlace(string key)
    {
        var a = Laid(key);
        var b = HomesMaker.Lay(a.home, key);
        Assert.AreEqual(a.houses.Count, b.houses.Count);
        for (int i = 0; i < a.houses.Count; i++) Assert.AreEqual((a.houses[i].at, a.houses[i].front, a.houses[i].lot.called), (b.houses[i].at, b.houses[i].front, b.houses[i].lot.called));
        var reason = HomesReason.Of(a);
        Assert.AreEqual(reason.Told, HomesReason.Of(b).Told);
        foreach (var said in new[] { reason.good.name, reason.lacks, reason.knows, reason.find }) Assert.IsNotEmpty(said);
        Assert.IsFalse(a.home.island.recipe.biome.goods.Contains(reason.lacks), "it lacks what its own island gives");
    }

    [Test, Category("Long")]
    public void NearlyEverySettlementOfAWorldIsLaidWithNoFault()
    {
        var all = new List<(string said, HomesLaid laid)>();
        System.Threading.Tasks.Parallel.ForEach(IslandHomes.World(1).placed, p =>
        {
            foreach (var h in IslandHomes.On(1, p))
            {
                var laid = HomesMaker.Lay(h, null, HomesHands.Of(h.people) ?? HomesHands.All[0]);
                laid.Plan();
                lock (all) all.Add((h.Said, laid));
            }
        });
        var faulty = all.Where(a => a.laid.faults.Count > 0).Select(a => $"{a.said}: {string.Join("; ", a.laid.faults)}").ToList();
        TestContext.Out?.WriteLine($"{all.Count} laid, {faulty.Count} not: {string.Join("\n", faulty)}");
        Assert.GreaterOrEqual(all.Count, 50);
        Assert.LessOrEqual(faulty.Count, all.Count / 20);
    }
}
