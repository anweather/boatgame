// The starting cay made as a place (-cay-made, CayPlan): off, nothing of it; on, on seeds 1 to 12, what the beginning needs holds as before (the crossing's length and bearing, the raft's water, dry sand to wake on, a low cay clear of home), every part the raft wants is dry, in reach and seen from its frame or from the top, the smoke is seen from the top and from where one wakes, the camp's count agrees with the raft's logs, a body walks from where it wakes to all of it and is caught nowhere, the terns rise and settle, and the whole keeps its triangles.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CayMadeTests
{
    const int RaftLogs = 6, AtStart = 2, Seeds = 12, Heaviest = 42000;
    const float EyeHigh = 1.62f;
    static readonly IslandWorld Made = new(new IslandOptions(cayMade: true));

    static RaisedIsland Raised(int seed)
    {
        PlanFacesFilled.Fill();
        var island = new RaisedIsland(Made.Wreck(seed), seed);
        foreach (var step in RaisingStep.ByMake)
            if (step is GroundStep or PalmsStep or RocksStep or PlantsStep or CayStep) step.Make(island);
        return island;
    }

    static float High(RaisedIsland i, Vector2 local) => BeachPlants.GroundAt(i.heights, i.n, i.step, i.plan.half, local);

    [Test]
    public void OffTheCayIsTheSandbankOfBefore()
    {
        var plan = new IslandWorld(new IslandOptions()).Wreck(1);
        Assert.IsNull(plan.cay);
        Assert.IsFalse(new IslandOptions().cayMade);
        Assert.IsTrue(new IslandOptions().WithCayMade(true).WithRocksHidden(true).cayMade, "the switch survives the others");
        Assert.IsFalse(CaySwitch.On(new[] { "Boat.exe" }));
        Assert.IsTrue(CaySwitch.On(new[] { "Boat.exe", CaySwitch.Flag }));
        var island = new RaisedIsland(plan, 1);
        new CayStep().Make(island);
        Assert.IsNull(island.Of<CayStep.Made>().wreck);
        Assert.AreEqual(plan.centre, Made.Wreck(1).centre, "the same place in the sea");
    }

    [Test]
    public void TheBeginningStillHolds([NUnit.Framework.Range(1, Seeds)] int seed)
    {
        IslandPlan home = Made.Home(seed), cay = Made.Wreck(seed);
        Assert.AreEqual(IslandPlan.WreckAway, (cay.dockFrom - home.DockHead).magnitude, 20f, "the first crossing");
        var way = cay.dockFrom - home.DockHead;
        Assert.AreEqual(0f, Mathf.DeltaAngle(IslandPlan.WreckBearing, IslandPlan.BearingOf(way)), 0.5f, "the bearing");
        Assert.AreEqual(1f, Vector2.Dot(cay.villageWay, -way.normalized), 1e-4f, "the starting wind blows to the dock");
        Assert.Greater(cay.Height(cay.village), 0.8f, "you come to on dry sand");
        Assert.That(cay.Height(cay.dockFrom), Is.InRange(-1.4f, -0.6f), "the raft is built in water that floats it");
        for (float out_ = 0f; out_ < 90f; out_ += 1f) Assert.Less(cay.Height(cay.dockFrom + cay.villageWay * out_), -0.55f, $"{out_} m out: the raft is launched over it");
        Assert.Less(home.Height(cay.centre), -15f);
        float top = float.MinValue;
        for (float s = -70f; s <= 70f; s += 1f)
            for (float a = -50f; a <= 60f; a += 1f) top = Mathf.Max(top, cay.Height(cay.centre + cay.cay.Local(new Vector2(s, a))));
        Assert.That(top, Is.InRange(3f, 4.5f), "a cay is low");
        Assert.Greater(cay.Height(cay.cay.World(CayPlan.Top)), top - 0.7f, "the top is the top");
    }

    [Test]
    public void TheFallenPalmIsASeatByTheRingOfTheFire([NUnit.Framework.Range(1, 3)] int seed)
    {
        var i = Raised(seed);
        var seats = i.Of<CayStep.Made>().seats;
        Assert.AreEqual(3, seats.Count);
        var ring = i.plan.cay.Local(CayPlan.FireRing.At);
        foreach (var s in seats)
        {
            var at = new Vector2(s.at.x, s.at.z);
            Assert.Less((at - ring).magnitude, 7f);
            Assert.That(s.at.y - High(i, at), Is.InRange(0.25f, 0.85f), "as high as one sits");
            Assert.Greater(Vector2.Dot((ring - at).normalized, new Vector2(Mathf.Sin(s.facing * Mathf.Deg2Rad), Mathf.Cos(s.facing * Mathf.Deg2Rad))), 0.99f, "looking at the fire");
        }
    }

    static bool Sees(RaisedIsland i, Vector3 from, Vector3 to, bool trunks = true)
    {
        float far = (to - from).magnitude;
        for (float d = 0.4f; d < far - 0.6f; d += 0.2f)
        {
            var p = Vector3.Lerp(from, to, d / far);
            if (High(i, new Vector2(p.x, p.z)) > p.y) return false;
        }
        if (!trunks) return true;
        var flat = new Vector2(to.x - from.x, to.z - from.z);
        foreach (var palm in i.Of<PalmsStep.Made>().palms)
        {
            var off = palm.Foot - new Vector2(from.x, from.z);
            float t = Vector2.Dot(off, flat) / flat.sqrMagnitude;
            if (t > 0f && t < 1f && (off - flat * t).magnitude < 0.3f) return false;
        }
        return true;
    }

    [Test]
    public void WhatTheRaftNeedsIsSeenFromItsFrameOrFromTheTop([NUnit.Framework.Range(1, Seeds)] int seed)
    {
        var i = Raised(seed);
        var cay = i.plan.cay;
        Vector3 Eye(Vector2 own) => new(cay.Local(own).x, Mathf.Max(High(i, cay.Local(own)), 0f) + EyeHigh, cay.Local(own).y);
        var frame = Eye(cay.Own(i.plan.dockFrom - i.plan.centre) - new Vector2(0f, 3f));
        Vector3 top = Eye(CayPlan.Top.At), wakes = Eye(CayPlan.Wakes.At);
        Assert.AreEqual(RaftLogs - AtStart, CayPlan.LogsLie.Length);
        int fromTheFrame = 0;
        foreach (var spot in CayPlan.LogsLie.Append(CayPlan.MastLies))
        {
            var own = cay.Dry(spot, l => High(i, l));
            var at = cay.Local(own);
            float h = High(i, at);
            Assert.That(h, Is.InRange(0.6f, 2f), $"it lies dry on the beach at {own}");
            Assert.Less((own - spot.At).magnitude, 5f, "and near where the plan has it");
            var part = new Vector3(at.x, h + 0.3f, at.y);
            bool frameSees = Sees(i, frame, part);
            if (frameSees) fromTheFrame++;
            Assert.IsTrue(frameSees || Sees(i, top, part), $"seed {seed}: the part at {own} is seen from the frame or from the top");
        }
        Assert.GreaterOrEqual(fromTheFrame, 3, "most of it from the frame itself");
        var home = Made.Home(seed);
        var smoke = new Vector3(home.village.x - i.plan.centre.x, 40f, home.village.y - i.plan.centre.y);
        Assert.IsTrue(Sees(i, top, smoke), "the smoke from the top, no trunk before it");
        Assert.IsTrue(Sees(i, wakes, smoke), "and from where one wakes");
        var rag = i.Of<CayStep.Made>().ragAt;
        foreach (var from in new[] { frame, top, wakes }) Assert.IsTrue(Sees(i, from, rag, false), "the rag of sail from everywhere");
        Assert.Greater(rag.y, 7f);
    }

    [Test]
    public void TheCampSaysHowManyLogsARaftHas()
    {
        Assert.AreEqual(RaftLogs, CayCamp.Stumps);
        Assert.AreEqual(3, CayCamp.Stones);
        Assert.AreNotEqual(0, CayCamp.Days % CayCamp.AWeek, "the last week was not finished");
        var solids = Raised(1).Of<CayStep.Made>().solids;
        Assert.AreEqual(CayCamp.Stumps, solids.Count(s => s.what == "a stump"));
        Assert.AreEqual(CayCamp.Stones, solids.Count(s => s.what == "a hearth stone"));
        var knot = CloverKnot.Line();
        Assert.Less((knot[0] - knot[^1]).magnitude, 1e-3f, "the clover knot closes");
        Assert.That(knot.Max(p => p.magnitude), Is.InRange(0.8f, 1.1f));
    }

    [Test]
    public void TheLampHangsByTheOldFireInSightOfWhereOneWakes([NUnit.Framework.Range(1, Seeds)] int seed)
    {
        var i = Raised(seed);
        var cay = i.plan.cay;
        var lamp = FirstLamp.PlaceOn(i.plan) - new Vector3(i.plan.centre.x, 0f, i.plan.centre.y);
        var at = new Vector2(lamp.x, lamp.z);
        Assert.That(lamp.y - High(i, at), Is.InRange(1.4f, 1.8f), "as high as a hand reaches");
        Assert.Less((FirstLamp.Hangs.At - CayPlan.FireRing.At).magnitude, 4.5f, "at the camp");
        Vector3 Eye(Vector2 own) => new(cay.Local(own).x, High(i, cay.Local(own)) + EyeHigh, cay.Local(own).y);
        foreach (var from in new[] { CayPlan.Wakes.At, CayPlan.Wakes.At + new Vector2(-1f, 2f), CayPlan.Wakes.At + new Vector2(0f, -2f) })
            Assert.IsTrue(Sees(i, Eye(from), lamp), $"seed {seed}: seen from {from}");
        foreach (var palm in i.Of<PalmsStep.Made>().palms) Assert.Greater((palm.Foot - at).magnitude, 1.1f, "clear of the palms");
        foreach (var p in i.Of<PlantsStep.Made>().inland) Assert.Greater((new Vector2(p.at.x, p.at.z) - at).magnitude, 2f, "no bush before it");
        var stick = CayCamp.TheLampsStick(cay, lamp, l => High(i, l), seed);
        var hook = lamp + Vector3.up * FirstLamp.High;
        Assert.Less(stick.recipe.grown.SelectMany(s => s.vertices).Min(v => (v - hook).magnitude), 0.06f, "it hangs from the stick");
        Assert.Greater(stick.recipe.grown.SelectMany(s => s.vertices).Min(v => (v - lamp).magnitude), FirstLamp.Wide * 0.5f, "and is not in it");
        Assert.Less(stick.Triangles, 1500);
    }

    [Test]
    public void ABodyWalksToAllOfItAndIsCaughtNowhere([Values(1, 4, 9)] int seed)
    {
        const float cell = 0.25f, body = 0.28f, wade = -1.1f, steepest = 0.9f, step = 0.4f;
        var i = Raised(seed);
        var cay = i.plan.cay;
        const int n = 560;
        Vector2 At(int k) => cay.Local(new Vector2((k % n - n / 2) * cell, (k / n - n / 2) * cell));
        var solid = new bool[n * n];
        void Shut(Vector3 at, float reach, System.Func<Vector3, bool> holds)
        {
            var own = cay.Own(new Vector2(at.x, at.z));
            int r = Mathf.CeilToInt((reach + body) / cell), x = Mathf.RoundToInt(own.x / cell) + n / 2, y = Mathf.RoundToInt(own.y / cell) + n / 2;
            for (int b = Mathf.Max(0, y - r); b <= Mathf.Min(n - 1, y + r); b++)
                for (int a = Mathf.Max(0, x - r); a <= Mathf.Min(n - 1, x + r); a++)
                {
                    var p = At(b * n + a);
                    float ground = High(i, p);
                    for (float up = step; up < 1.8f; up += 0.2f) solid[b * n + a] |= holds(new Vector3(p.x, ground + up, p.y));
                }
        }
        foreach (var s in i.Of<CayStep.Made>().solids)
        {
            var back = Quaternion.Inverse(s.turn);
            Shut(s.at, s.size.magnitude * 0.5f, p =>
            {
                var q = back * (p - s.at);
                return Mathf.Abs(q.x) < s.size.x * 0.5f + body && Mathf.Abs(q.y) < s.size.y * 0.5f && Mathf.Abs(q.z) < s.size.z * 0.5f + body;
            });
        }
        foreach (var palm in i.Of<PalmsStep.Made>().palms) Shut(palm.at, 0.4f, p => (new Vector2(p.x, p.z) - palm.Foot).magnitude < 0.3f + body);
        var free = new bool[n * n];
        for (int k = 0; k < n * n; k++) free[k] = !solid[k] && High(i, At(k)) > wade;
        int Cell(Vector2 own) => (Mathf.RoundToInt(own.y / cell) + n / 2) * n + Mathf.RoundToInt(own.x / cell) + n / 2;
        var reached = new bool[n * n];
        var todo = new Queue<int>();
        int start = Cell(CayPlan.Wakes.At);
        Assert.IsTrue(free[start], "nothing lies where one wakes");
        reached[start] = true;
        todo.Enqueue(start);
        while (todo.Count > 0)
        {
            int k = todo.Dequeue();
            foreach (int to in new[] { k - 1, k + 1, k - n, k + n })
            {
                if (to < 0 || to >= n * n || reached[to] || !free[to] || Mathf.Abs(High(i, At(to)) - High(i, At(k))) > steepest * cell) continue;
                reached[to] = true;
                todo.Enqueue(to);
            }
        }
        int cut = Enumerable.Range(0, n * n).Count(k => free[k] && !reached[k]);
        Assert.Less(cut * cell * cell, 6f, "metres square a body stands on and cannot walk to");
        bool Near(Vector2 own, float within) => Enumerable.Range(0, 40).Any(t => reached[Cell(own + new Vector2(Mathf.Sin(t * 0.157f * 2f * Mathf.PI / 2f), Mathf.Cos(t * 0.157f * 2f * Mathf.PI / 2f)) * within)]);
        foreach (var part in CayPlan.LogsLie.Append(CayPlan.MastLies)) Assert.IsTrue(Near(cay.Dry(part, l => High(i, l)), 1.2f), $"to the part at {part.At}");
        foreach (var (what, own) in new[] { ("the top", CayPlan.Top.At), ("the hollow", CayPlan.Hollow.At), ("the fire", CayPlan.FireRing.At), ("the stumps", CayPlan.Stumps.At), ("the terns", CayPlan.Terns.At), ("the frame", cay.Own(i.plan.dockFrom - i.plan.centre)) })
            Assert.IsTrue(Near(own, 1f), $"to {what}");
        Assert.IsTrue(Near(CayPlan.Wreck.At, 4.5f), "to the wreck's side");
        TestContext.Out?.WriteLine($"seed {seed}: {reached.Count(x => x) * cell * cell:0} m2 walked, {cut * cell * cell:0.0} m2 shut in");
    }

    [Test]
    public void NothingStandsInAnything()
    {
        var i = Raised(1);
        var palms = i.Of<PalmsStep.Made>().palms;
        foreach (var s in i.Of<CayStep.Made>().solids)
            foreach (var palm in palms)
                if (s.what != "the lying palm") Assert.Greater((new Vector2(s.at.x, s.at.z) - palm.Foot).magnitude, 0.35f + 0.5f * Mathf.Min(s.size.x, s.size.z), $"{s.what} by a palm");
        for (int a = 0; a < palms.Count; a++)
            for (int b = 0; b < a; b++) Assert.Greater((palms[a].Foot - palms[b].Foot).magnitude, 1.6f, "two palms apart");
        var made = i.Of<PlantsStep.Made>();
        foreach (var p in made.inland) Assert.IsFalse(i.plan.cay.Kept(new Vector2(p.at.x, p.at.z), 0f), "no plant where the cay's things lie");
    }

    [Test]
    public void ItKeepsItsTriangles([Values(1, 2, 7)] int seed)
    {
        var g = Raised(seed).Of<CayStep.Made>();
        TestContext.Out?.WriteLine($"seed {seed}: {g.triangles}: wreck {g.wreck.Triangles} in {g.wreck.skins.Count} looks, rag {g.rag.Triangles} in {g.rag.skins.Count}, camp {g.camp.Triangles} in {g.camp.skins.Count}, shores {g.shore.Triangles} in {g.shore.skins.Count}, strewn {g.strewn.Triangles} in {g.strewn.skins.Count}, a tern {g.tern.Triangles} in {g.tern.skins.Count} times {g.terns.Length}");
        Assert.Less(g.triangles, Heaviest);
        Assert.That(g.terns.Length, Is.InRange(14, CayShore.Nests));
        foreach (var m in new[] { g.wreck, g.rag, g.camp, g.shore, g.strewn, g.crab, g.tern })
            foreach (var k in m.skins)
            {
                Assert.AreNotEqual(new Color(1f, 0f, 1f), KitMesh.ColourOf(k.look), k.look);
                foreach (var v in k.vertices) Assert.IsTrue(float.IsFinite(v.x + v.y + v.z), k.look);
            }
    }

    [Test]
    public void TheTernsRiseTogetherAndSettle()
    {
        var birds = Raised(1).Of<CayStep.Made>().terns;
        var middle = birds[0].at;
        var away = new[] { middle + new Vector3(300f, 0f, 0f) };
        for (int t = 0; t < 40; t++) CayTerns.Step(birds, away, 0.25f);
        Assert.That(birds.All(b => b.up == 0f));
        Assert.AreEqual(birds[3].at, CayTerns.Where(birds[3], 77.0).at, "on its nest");
        for (int t = 0; t < 40; t++) CayTerns.Step(birds, new[] { middle }, 0.25f);
        Assert.AreEqual(1f, birds[0].up);
        Assert.Greater(CayTerns.Where(birds[0], 77.0).at.y, middle.y + 2.5f);
        Assert.Greater(birds.Count(b => b.up > 0f), birds.Length / 3, "its neighbours with it");
        for (int t = 0; t < 60; t++) CayTerns.Step(birds, away, 0.25f);
        Assert.That(birds.All(b => b.up == 0f), "and all down again");
    }
}
