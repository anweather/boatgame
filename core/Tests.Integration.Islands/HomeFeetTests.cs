// The home village walked with the game's own feet and no game (HomeFeet): every house gone into from its way and out again, walking and running, straight and aslant, beside a doorway's middle too; the rope ladder up the great tree climbed by walking at it and gone down again; and a run with jumps under everything that hangs over the ground, on which nobody is put on top of it from below. On the evening of 24 December the two houses with stairs could be walked into and not out of, the ladder was climbed only by jump upon jump, and a jump under the sail walk put the user on its sails.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HomeFeetTests
{
    static HomeVillagePlan plan;
    static HomeVillageShapes shapes;
    static HomeFeet feet;

    static bool madeWas;

    [OneTimeTearDown]
    public void AsItWas() => HomeVillageLaid.Made = madeWas;

    [OneTimeSetUp]
    public void Made()
    {
        madeWas = HomeVillageLaid.Made;
        HomeVillageLaid.Made = true;
        plan = HomeVillageLaid.PlanOf(IslandPlan.MakeHome(1));
        Assert.IsTrue(plan.layout.made, "the village as the game lays it");
        shapes = HomeVillageShapes.Of(plan, null, false, false);
        feet = new HomeFeet(plan, shapes);
    }

    static List<HomeHut> Houses => plan.huts.Where(h => h.form != HomeForm.Shed).ToList();

    static Vector2 Within(HomeHut h) => h.at + h.Front * (h.deep * 0.5f - 1.2f);

    static List<Vector2> Outward(HomeHut h)
    {
        var way = plan.ways.Where(w => w.kind != HomeWayKind.Work).OrderBy(w => Mathf.Min((w.line[0] - h.DoorOut).magnitude, (w.line[^1] - h.DoorOut).magnitude)).First();
        var line = (way.line[0] - h.DoorOut).magnitude < (way.line[^1] - h.DoorOut).magnitude ? way.line.ToList() : Enumerable.Reverse(way.line).ToList();
        var some = new List<Vector2> { h.DoorOut };
        float gone = 0f;
        for (int i = 1; i < line.Count && gone < 4f; i++)
        {
            gone += (line[i] - line[i - 1]).magnitude;
            some.Add(line[i]);
        }
        return some;
    }

    static string Walks(IEnumerable<Vector2> to, bool runs)
    {
        foreach (var p in to)
        {
            feet.stoppedBy = "";
            if (!float.IsInfinity(feet.Goes(p, 1.5f + (p - new Vector2(feet.body.at.x, feet.body.at.z)).magnitude / 1.5f, runs))) continue;
            return $"stuck at {plan.site.Local(new Vector2(feet.body.at.x, feet.body.at.z))}, {feet.body.at.y - plan.Ground(new Vector2(feet.body.at.x, feet.body.at.z)):0.00} over the ground, by {feet.stoppedBy}";
        }
        return "";
    }

    [Test]
    public void EveryHouseIsGoneIntoAndOutOfAgain([Values] bool runs, [Values(-0.25f, 0f, 0.25f)] float aside)
    {
        var bad = new List<string>();
        foreach (var h in Houses)
        {
            var way = Outward(h);
            feet.Stand(way[^1], plan.Ground(way[^1]) + 0.1f);
            string said = Walks(Enumerable.Reverse(way).Append(h.Door + h.Front * 0.5f + h.Across * aside).Append(Within(h) + h.Across * aside), runs);
            if (said != "") bad.Add($"into {h.name}: {said}");
            else if (Mathf.Abs(feet.body.at.y - h.floor) > 0.15f) bad.Add($"into {h.name}: {feet.body.at.y - h.floor:0.00} off its floor");
            feet.Stand(Within(h) + h.Across * aside, h.floor + 0.1f);
            said = Walks(new[] { h.Door + h.Front * 0.5f + h.Across * aside }.Concat(way), runs);
            if (said != "") bad.Add($"out of {h.name}: {said}");
        }
        Assert.IsEmpty(bad);
    }

    [Test]
    public void AHouseWithStairsIsLeftAslantToo([Values] bool runs, [Values(-25f, 25f)] float aslant)
    {
        var stilts = Houses.Where(h => h.raise == HomeRaise.Stilts).ToList();
        Assert.AreEqual(2, stilts.Count);
        foreach (var h in stilts)
        {
            feet.Stand(h.Door - h.Front * 0.5f, h.floor + 0.1f);
            var way = Quaternion.Euler(0f, aslant, 0f) * new Vector3(h.Front.x, 0f, h.Front.y);
            for (int k = 0; k < 60; k++) feet.Step(way, runs, false);
            Assert.Greater(h.Local(new Vector2(feet.body.at.x, feet.body.at.z)).y, h.deep * 0.5f + 1f, $"{h.name}, by {feet.stoppedBy}");
        }
    }

    [Test]
    public void TheRopeLadderUpTheTreeIsClimbedByWalkingAtItAndGoneDownAgain()
    {
        var line = shapes.ladders.Single();
        Assert.Greater(line.Length, HomeFlameTree.LookOut);
        Assert.AreEqual(plan.Ground(new Vector2(line.before.x, line.before.z)), line.before.y, 0.01f);
        var ladder = new LadderWalk();
        var at = line.before - line.faces * 1.5f;
        at.y = plan.Ground(new Vector2(at.x, at.z));
        for (int k = 0; k < 120 && !ladder.Climbing; k++)
        {
            ladder.Takes(new[] { line }, at, line.faces * (3.2f / 60f), 0, 1f / 60f);
            at += line.faces * (3.2f / 60f);
            at.y = plan.Ground(new Vector2(at.x, at.z));
        }
        Assert.IsTrue(ladder.Climbing, "walked at");
        var how = LadderWalk.Left.No;
        float seconds = 0f;
        for (; how == LadderWalk.Left.No && seconds < 30f; seconds += 1f / 60f) how = ladder.Climbs(1f, 0f, 0, false, 1f / 60f);
        Assert.AreEqual(LadderWalk.Left.AtHead, how);
        Assert.Less(seconds, 12f);
        var head = ladder.Onto(how);
        feet.Stand(new Vector2(head.x, head.z), head.y);
        Assert.AreEqual(line.head.y, feet.body.at.y, 0.12f, "a floor to stand on at its head, " + feet.on);
        for (int k = 0; k < 40; k++) ladder.Takes(new[] { line }, head, Vector3.zero, 0, 1f / 60f);
        for (int k = 0; k < 120 && !ladder.Climbing; k++)
        {
            ladder.Takes(new[] { line }, head, -line.faces * (3.2f / 60f), 0, 1f / 60f);
            head -= line.faces * (3.2f / 60f);
        }
        Assert.IsTrue(ladder.Climbing, "walked off at its head");
        for (seconds = 0f, how = LadderWalk.Left.No; how == LadderWalk.Left.No && seconds < 30f; seconds += 1f / 60f) how = ladder.Climbs(1f, 60f, 0, false, 1f / 60f);
        Assert.AreEqual(LadderWalk.Left.AtFoot, how);
    }

    [Test]
    public void AKerbIsSteppedOntoAndASteepSlopeIsNot()
    {
        var n = OneBody.Numbers(false);
        var s = new BodyState();
        var step = Vector3.forward * (n.walkPace / 60f);
        Assert.IsTrue(OwnWalk.LowThing(n, s, step, 0f, 0.16f) && OwnWalk.Level(n, 0f, 0.16f));
        Assert.IsFalse(OwnWalk.LowThing(n, s, step, 0f, 0.6f), "a boat's side");
        float steep = 2f;
        Assert.IsFalse(OwnWalk.LowThing(n, s, step, 0f, step.z * steep) && OwnWalk.Level(n, 0f, (step.z + OwnWalk.FootLong) * steep), "a slope of two in one");
    }

    static (int put, int over, string first) PutUp(HomeFeet f)
    {
        int put = 0, over = 0;
        string first = "";
        for (float u = -20f; u <= 20f; u += 1.7f)
            for (float v = -24f; v <= 30f; v += 1.7f)
            {
                var at = plan.site.At(u, v);
                float ground = plan.Ground(at);
                if (ground < 0.3f || plan.huts.Any(h => h.Outside(at) < 1.2f)) continue;
                for (int way = 0; way < 4; way++)
                {
                    f.Stand(at, ground + 0.1f);
                    if (f.body.at.y > ground + 0.7f) break;
                    over++;
                    for (int k = 0; k < 100; k++)
                    {
                        float was = f.body.at.y;
                        f.Step(Quaternion.Euler(0f, 90f * way, 0f) * Vector3.forward, true, k % 45 == 5);
                        if (f.body.at.y - was < 0.6f) continue;
                        put++;
                        if (first == "") first = $"u {plan.site.Local(new Vector2(f.body.at.x, f.body.at.z))}: {f.body.at.y - was:0.0} m up, on {f.on}";
                        break;
                    }
                }
            }
        return (put, over, first);
    }

    [Test]
    public void AJumpUnderARoofEndsAtTheRoof()
    {
        var was = PutUp(new HomeFeet(plan, shapes, true));
        var now = PutUp(feet);
        TestContext.Out?.WriteLine($"of {was.over} runs {was.put} were put on top of what is overhead before ({was.first}), {now.put} of {now.over} now ({now.first})");
        Assert.Greater(was.put, 0, "what the user met is still in the measure");
        Assert.AreEqual(0, now.put, now.first);
    }

    static HomeFeet ByTheFire()
    {
        var by = new HomeFeet(plan, shapes);
        float facing = plan.site.Facing;
        for (int i = 0; i < VillageLayout.Logs; i++)
        {
            float a = VillageLayout.LogAngle(facing, i);
            var at = plan.site.middle + HomeVillageSite.Compass(a) * VillageLayout.LogOut;
            by.Box(new PlaceSolids.Box("log", new Vector3(at.x, plan.Ground(plan.site.middle) + VillageLayout.LogUp, at.y), new Vector3(VillageLayout.LogHalf * 2f, VillageLayout.LogThick, VillageLayout.LogThick), Quaternion.Euler(0f, a, 0f)));
        }
        return by;
    }

    [Test]
    public void TheLogsRoundTheFireAreSteppedOverFromEverySide([Values] bool runs, [Values(-35f, 0f, 35f)] float aslant, [Values] bool outward)
    {
        var by = ByTheFire();
        var bad = new List<string>();
        for (int i = 0; i < VillageLayout.Logs; i++)
        {
            var out_ = HomeVillageSite.Compass(VillageLayout.LogAngle(plan.site.Facing, i));
            var mid = plan.site.middle + out_ * VillageLayout.LogOut;
            var way = HomeVillageSite.Compass(VillageLayout.LogAngle(plan.site.Facing, i) + aslant) * (outward ? 1f : -1f);
            Vector2 from = mid - way * 1.1f, to = mid + way * 1.1f;
            by.Stand(from, plan.Ground(from) + 0.1f);
            by.stoppedBy = "";
            float took = by.Goes(to, 4f, runs), most = 2.2f / (runs ? 3f : 1.5f) + 0.8f;
            if (took > most) bad.Add($"log {i}: {(float.IsInfinity(took) ? "stuck" : $"{took:0.0} s")} by {by.stoppedBy}");
        }
        Assert.IsEmpty(bad);
    }

    [Test]
    public void ABenchIsNotSteppedOnto() => Assert.Less(Mathf.Max(feet.numbers.stepUp, feet.numbers.stepsOver), VillageLayout.BenchTop - 0.02f);
}
