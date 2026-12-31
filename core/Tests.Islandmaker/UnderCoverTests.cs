// A shower over a town's day (#578): a place is dry where something really hangs over a head and nothing stands in it (RainCover); at the first drops whoever stands about runs there by a way that is free, waits under the roof, two and three together, and goes back when it stops, with no jump and with nothing changed in the day itself (UnderCover), the same on every machine.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class UnderCoverTests
{
    const int Day = 3;
    const float Hour = 11.2f;
    const double World = 5000.0;

    static RainCover Awning(params (Vector3 lo, Vector3 hi)[] boxes)
    {
        var c = new RainCover(_ => 2f);
        foreach (var (lo, hi) in boxes)
        {
            var p = new List<Vector3> { new(lo.x, hi.y, lo.z), new(hi.x, hi.y, lo.z), new(hi.x, hi.y, hi.z), new(lo.x, hi.y, hi.z), new(lo.x, lo.y, lo.z), new(hi.x, lo.y, lo.z) };
            c.Add(p, new[] { 0, 1, 2, 0, 2, 3, 0, 1, 4, 1, 5, 4 });
        }
        return c;
    }

    [Test]
    public void ItIsDryUnderAnAwningAndNotUnderATable()
    {
        var spots = Awning((new Vector3(0f, 4.3f, 0f), new Vector3(3f, 4.4f, 2f)), (new Vector3(10f, 2.7f, 0f), new Vector3(13f, 2.8f, 2f)), (new Vector3(20f, 12f, 0f), new Vector3(23f, 12.1f, 2f))).Spots(_ => false);
        Assert.That(spots.Count, Is.InRange(2, 8));
        foreach (var (at, facing, _) in spots)
        {
            Assert.That(at.x, Is.InRange(0.2f, 2.8f));
            Assert.That(at.y, Is.InRange(0.2f, 1.8f));
            Assert.AreEqual(1f, facing.magnitude, 1e-3f);
        }
        Assert.IsTrue(spots.GroupBy(s => s.bay).All(b => b.Count() <= RainCover.MostInABay));
        Assert.IsTrue(spots.Any(s => spots.Any(o => o.bay == s.bay && o.at != s.at)), "nobody waits with anybody");
        for (int i = 0; i < spots.Count; i++)
            for (int j = 0; j < i; j++) Assert.Greater((spots[i].at - spots[j].at).magnitude, RainCover.Apart - 0.01f);
    }

    [Test]
    public void NobodyWaitsInAWallOrInARoom()
    {
        var c = Awning((new Vector3(0f, 4.3f, 0f), new Vector3(6f, 4.4f, 2f)));
        c.Add(new List<Vector3> { new(1f, 2f, -1f), new(1f, 5f, -1f), new(1f, 2f, 3f), new(1f, 5f, 3f) }, new[] { 0, 1, 2, 1, 3, 2 });
        var spots = c.Spots(p => p.x > 4f);
        Assert.Greater(spots.Count, 0);
        Assert.IsTrue(spots.All(s => Mathf.Abs(s.at.x - 1f) > RainCover.Room - 0.05f && s.at.x <= 4f));
    }

    static readonly CityCrowd crowd = new(new Folk(CrowdTests.Little()));

    static float HourAt(double w) => Hour + (float)(w - World) / crowd.SecondsAnHour;

    static CrowdFigure At(Person p, double w) => crowd.Of(p, Day, HourAt(w));

    static List<(Vector2 at, Vector2 facing, int bay)> Roofs()
    {
        var all = new List<(Vector2, Vector2, int)>();
        int bay = 0;
        foreach (var f in crowd.Everyone(Day, Hour).Where(f => f.Shown).Take(40))
        {
            for (int i = 0; i < 2; i++) all.Add((crowd.Centre(crowd.Cell(f.at + new Vector2(4f, 0f))) + new Vector2(0f, 0.65f * i), Vector2.left, bay));
            bay++;
        }
        return all.Where(s => crowd.Free(s.Item1)).ToList();
    }

    [Test]
    public void TheyRunUnderARoofWaitAndGoBackAndTheDayNeverKnows()
    {
        var under = UnderCover.Settle(crowd, Roofs(), World, At);
        Assert.Greater(under.Count, 3, $"{under.idle} idle, {under.noneNear} with nothing near, {under.soonGone} soon gone, {under.noWay} with no way");
        const double stops = World + 45.0;
        int waited = 0;
        foreach (int who in under.Ways.Keys)
        {
            var p = crowd.folk.people[who];
            Vector2? was = null;
            bool dry = false;
            for (double w = World - 2.0; w < World + 260.0; w += 0.1)
            {
                var f = At(p, w);
                var plain = f;
                var stage = under.Now(ref f, w, w < stops ? double.PositiveInfinity : stops);
                if (stage == RainStage.None) Assert.AreEqual(plain.at, f.at);
                if (stage == RainStage.Waits) (dry, f.pace) = (true, f.pace);
                if (stage != RainStage.None) Assert.AreNotEqual(CrowdPose.Sitting, f.pose);
                if (stage == RainStage.Runs) Assert.That(f.pace, Is.InRange(1.2f, 3.2f));
                if (was is { } from && f.Shown) Assert.Less((f.at - from).magnitude, 0.1f * 3.4f + 0.12f, $"person {who} jumps at {w - World:0.0} s, {stage}, from {from.x:0.00} {from.y:0.00} to {f.at.x:0.00} {f.at.y:0.00}, back at {under.Ways[who].back - World:0.0}, {under.Ways[who].Metres:0.0} m at {under.Ways[who].pace:0.0}; {string.Join(" ", under.Ways[who].path.Select(q => $"{q.x:0.0}:{q.y:0.0}"))}, plain {plain.at.x:0.00} {plain.at.y:0.00} {plain.pose}");
                was = f.at;
            }
            if (dry) waited++;
            var last = At(p, World + 260.0);
            var end = last;
            Assert.AreEqual(RainStage.None, under.Now(ref end, World + 260.0, stops));
        }
        Assert.AreEqual(under.Count - under.risen, waited);
    }

    [Test]
    public void WhereThereIsNoRoofWhoeverSitsGetsUp()
    {
        var under = UnderCover.Settle(crowd, new List<(Vector2, Vector2, int)>(), World, At);
        var sat = crowd.folk.people.Where(p => At(p, World + UnderCover.LastLeaves) is { Shown: true, pose: CrowdPose.Sitting }).ToList();
        Assert.AreEqual(under.risen, under.Count);
        Assert.Greater(sat.Count(p => under.Ways.ContainsKey(p.index)), sat.Count * 0.8f);
        foreach (var way in under.Ways.Values) Assert.IsTrue(way.open && way.Metres < 1f);
    }

    [Test]
    public void EveryMachineSendsTheSamePeopleToTheSamePlaces()
    {
        UnderCover a = UnderCover.Settle(crowd, Roofs(), World, At), b = UnderCover.Settle(crowd, Roofs(), World, At);
        CollectionAssert.AreEquivalent(a.Ways.Keys, b.Ways.Keys);
        foreach (int who in a.Ways.Keys) Assert.AreEqual(a.Ways[who].path[^1], b.Ways[who].path[^1]);
        Assert.AreEqual(a.Count, a.Ways.Values.Select(w => w.path[^1]).Distinct().Count(), "two in one place");
    }

    [Test]
    public void WhoeverIsNearAnotherWaitsWithThem()
    {
        var roofs = Roofs();
        var under = UnderCover.Settle(crowd, roofs, World, At);
        var waits = under.Ways.Values.Where(w => !w.open).Select(w => w.path[^1]).ToList();
        int together = waits.Count(w => waits.Any(o => o != w && (o - w).magnitude < UnderCover.Beside));
        Assert.Greater(together, waits.Count * 0.6f, $"{together} of {waits.Count} wait with somebody");
        Assert.LessOrEqual(waits.Max(w => waits.Count(o => (o - w).magnitude < 1f)), 4);
        Assert.IsTrue(waits.All(w => roofs.Any(r => r.at == w)));
    }

    [Test]
    public void AShowerBeginsAndEndsOnce()
    {
        var spell = new RainSpell();
        Assert.IsFalse(spell.Look(10.0, 0f, true));
        Assert.IsTrue(spell.Look(20.0, 0.2f, false));
        Assert.AreEqual(20.0, spell.from);
        Assert.IsFalse(spell.Look(30.0, 0.03f, false));
        Assert.IsTrue(spell.Rains);
        spell.Look(40.0, 0f, false);
        Assert.IsFalse(spell.Rains);
        Assert.AreEqual(40.0, spell.until);
        Assert.IsTrue(spell.Look(50.0, 0.1f, false));
    }

    [Test]
    public void AnEarlierSaveOpenedInTheMiddleOfAShowerBeginsTheRainAnew()
    {
        var spell = new RainSpell();
        spell.Look(1000.0, 0.2f, false);
        Assert.IsTrue(spell.Look(200.0, 0.2f, false));
        Assert.AreEqual(200.0, spell.from);
        Assert.IsTrue(spell.Rains);
    }
}
