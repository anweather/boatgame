using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What hands can do in each town (TownHands), gathered from its recipes and tried by the walker's body: every ladder is climbed and left at both ends but those named here, every leaf opens wide but the three the ships' own growth stops, the counts do not shrink, and a leaf or a loaf lifted out of the drawn town leaves with its own shape and nothing else.
public class TownHandsTests
{
    static readonly Dictionary<string, (int ladders, int doors, int seats, int sounds, int goods)> Least = new()
    {
        ["stilt-quarter"] = (41, 44, 210, 34, 1000), ["rookery-landing"] = (0, 45, 36, 1, 600), ["mountain-village"] = (0, 0, 20, 0, 2),
        ["cap-landing"] = (0, 57, 200, 4, 900), ["cone-landing"] = (0, 0, 150, 10, 340), ["giant-landing"] = (4, 40, 175, 40, 450), ["hulk-landing"] = (33, 42, 230, 7, 210), ["chalk-quarter"] = (1, 46, 300, 7, 580), ["fjord-town"] = (0, 126, 10, 0, 900),
    };

    static readonly Dictionary<string, int> NotClimbed = new() { ["giant-landing"] = 1 }, NotOpened = new() { ["hulk-landing"] = 3 };

    static IEnumerable<string> Quick => new[] { "stilt-quarter", "rookery-landing", "mountain-village" };

    static IEnumerable<string> Others => Least.Keys.Except(Quick);

    [TestCaseSource(nameof(Quick))]
    public void ATownsLaddersAreClimbedItsLeavesOpenAndItsThingsAreReached(string key) => Tried(key);

    [TestCaseSource(nameof(Others)), Category("Long")]
    public void EveryOtherTownsLaddersAreClimbedItsLeavesOpenAndItsThingsAreReached(string key) => Tried(key);

    static void Tried(string key)
    {
        var h = TownHandsTool.Hands(key, out var town);
        TestContext.Out?.WriteLine(TownHandsTool.Row(key, h));
        var (ladders, doors, seats, sounds, goods) = Least[key];
        Assert.AreEqual(NotClimbed.TryGetValue(key, out int left) ? left : 0, h.ladders.Count(l => !l.Climbed), string.Join("\n", h.Stopped.Where(s => s.StartsWith("ladder"))));
        Assert.AreEqual(NotOpened.TryGetValue(key, out int shut) ? shut : 0, h.doors.Count(d => !d.Opens), string.Join("\n", h.Stopped.Where(s => s.StartsWith("door"))));
        Assert.GreaterOrEqual(h.ladders.Count(l => l.Climbed), ladders);
        Assert.GreaterOrEqual(h.doors.Count(d => d.Opens), doors);
        Assert.GreaterOrEqual(h.seats.Count(s => s.Free), seats);
        Assert.GreaterOrEqual(h.sounds.Count(s => s.Reached), sounds);
        Assert.GreaterOrEqual(h.goods.Count(g => g.Taken), goods);
        Assert.IsTrue(h.goods.All(g => HandWords.Goods.Contains(g.good)) && h.sounds.All(s => HandWords.Sounds.Contains(s.what)));
        foreach (var l in h.ladders.Where(l => l.Climbed)) Assert.IsNull(TownHandsTried.Climbs(l.Line), l.who);
        foreach (var d in h.doors.Where(d => d.Opens)) Assert.IsTrue(d.kind is TownDoorKind.Inn or TownDoorKind.Public || d.by.Length > 0, $"{d.who}: nobody bars it");
        Lifted(town, h);
    }

    static void Lifted(TownKept town, TownHands h)
    {
        int Drawn() => town.cells.Sum(c => c.Of(TownPart.Near).Concat(c.Of(TownPart.Rooms)).Concat(c.Of(TownPart.Glows)).Sum(s => s.Triangles));
        int before = Drawn();
        var leaves = new TownLeaves(h, town.cells);
        Assert.AreEqual(before, Drawn() + leaves.doors.Concat(leaves.goods).Sum(l => l.Triangles), "no triangle is lost and none is twice");
        for (int i = 0; i < h.doors.Count; i++)
        {
            var d = h.doors[i];
            if (!d.Opens) continue;
            Assert.Greater(leaves.doors[i].Triangles, 0, $"{d.who}: no leaf is drawn where it stands open");
            Assert.Less(leaves.doors[i].skins.SelectMany(s => s.vertices).Max(v => v.z), d.wide + 0.05f);
        }
        var bare = Enumerable.Range(0, h.goods.Count).Where(i => h.goods[i].Taken && leaves.goods[i].Triangles == 0).Select(i => $"{h.goods[i].good}, {h.goods[i].who} at {h.goods[i].at} {h.goods[i].size}").ToList();
        Assert.LessOrEqual(bare.Count, 0.02f * h.goods.Count, "nothing drawn:\n" + string.Join("\n", bare));
    }
}
