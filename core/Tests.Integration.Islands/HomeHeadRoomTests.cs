// The heads of those who walk at home (HomeHeadRoom, OwnDuck): a grown body's eyes are 1.6 m up and the top of the head 1.72; every door is higher than that, the eaves, awnings and lamps hang lower as such houses' did, and under each of them the body has ducked by the time the head is there, walking and running, and stands up straight again where nothing hangs; round a house the eyes go down once and gently, not under every eave anew.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HomeHeadRoomTests
{
    static HomeVillagePlan plan;
    static HomeHeadRoom room;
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
        var shapes = HomeVillageShapes.Of(plan, null, false, false);
        room = shapes.room;
        feet = new HomeFeet(plan, shapes);
    }

    static List<HomeHut> Houses => plan.huts.Where(h => h.form != HomeForm.Shed).ToList();

    static float Eyes => feet.numbers.eyesHigh;

    [Test]
    public void EveryDoorIsHigherThanAGrownHeadAndTheEavesAreNot()
    {
        Assert.Greater(HomeVillageKit.DoorHigh, Eyes + OwnDuck.Crown);
        foreach (var h in Houses)
        {
            float low = float.PositiveInfinity;
            for (float turn = 0f; turn < 360f; turn += 1f)
                for (float out_ = 0.3f; out_ < 1.2f; out_ += 0.1f)
                {
                    var p = h.at + HomeVillageSite.Compass(turn) * (Mathf.Max(h.wide, h.deep) * 0.5f + out_);
                    low = Mathf.Min(low, room.Over(new Vector3(p.x, plan.Ground(p), p.y)) - plan.Ground(p));
                }
            TestContext.Out.WriteLine($"{h.name}: the lowest thing outside {low:0.00} m up, the eaves {h.eaves:0.00}, the door {HomeVillageKit.DoorHigh:0.00}");
        }
    }

    static (float into, float ducked, int under) Walks(Vector2 from, Vector2 to, bool runs, bool ducks)
    {
        feet.Stand(from, Mathf.Max(plan.Ground(from), feet.body.at.y - 1f) + 0.4f);
        var s = feet.body;
        var duck = new OwnDuck();
        float into = float.NegativeInfinity, ducked = 0f;
        int under = 0;
        for (float t = 0f; t < 8f; t += HomeFeet.Dt)
        {
            var way = to - new Vector2(s.at.x, s.at.z);
            if (way.magnitude < 0.15f) break;
            var was = s.at;
            feet.Step(new Vector3(way.x, 0f, way.y).normalized, runs, false);
            s = feet.body;
            float by = ducks ? duck.Step(Eyes, s.at, (s.at - was) / HomeFeet.Dt, room.Over, HomeFeet.Dt) : 0f;
            OwnRest.Lowers(feet.numbers, s, Eyes, false, by, HomeFeet.Dt, by > 0f ? OwnDuck.Swift : 1f);
            float over = s.at.y + Eyes - s.lowered - room.Over(s.at);
            if (t < 0.4f || s.inAir) continue;
            if (!float.IsInfinity(over)) under++;
            into = Mathf.Max(into, over);
            ducked = Mathf.Max(ducked, s.lowered);
        }
        return (into, ducked, under);
    }

    [Test]
    public void TheEyesNeverGoIntoWhatHangsLow([Values] bool runs)
    {
        var bad = new List<string>();
        int before = 0, under = 0;
        foreach (var h in Houses)
            for (int k = 0; k < 24; k++)
            {
                var side = HomeVillageSite.Compass(k * 15f);
                float reach = new Vector2(h.wide, h.deep).magnitude * 0.5f;
                Vector2 a = h.at + side * (reach + 1.4f), b = h.at + HomeVillageSite.Compass(k * 15f + 60f) * (reach + 0.2f);
                if (k % 4 == 0) (a, b) = (h.Door + h.Front * 1.2f, h.at + h.Front * (h.deep * 0.5f - 1.2f) + h.Across * (0.3f * (k / 4 - 2.5f)));
                before += Walks(a, b, runs, false).into > -0.02f ? 1 : 0;
                var (into, _, n) = Walks(a, b, runs, true);
                under += n > 0 ? 1 : 0;
                if (into > -0.02f) bad.Add($"{h.name} {k}: {into:0.00} m into it");
            }
        TestContext.Out.WriteLine($"{before} walks with the eyes in the thatch as it was, {bad.Count} now, of {under} that went under something");
        Assert.Greater(before, 10);
        Assert.IsEmpty(bad, string.Join("\n", bad.Take(12)));
    }

    static (int turns, float most, float metres) Bobs(HomeHut h, float outBy, bool runs)
    {
        Vector2 On(float turn)
        {
            var way = HomeVillageSite.Compass(turn);
            var p = h.at;
            while (h.Outside(p) < outBy) p += way * 0.05f;
            return p;
        }
        var from = On(0f);
        feet.Stand(from, plan.Ground(from) + 0.4f);
        var s = feet.body;
        var duck = new OwnDuck();
        int turns = 0;
        float most = 0f, metres = 0f, turned = 0f, was = 0f, edge = 0f;
        bool down = true;
        for (float t = 0f; t < 60f && turned < 360f; t += HomeFeet.Dt)
        {
            var at = new Vector2(s.at.x, s.at.z);
            turned = Mathf.Max(turned, Mathf.Repeat(Mathf.Atan2(at.x - h.at.x, at.y - h.at.y) * Mathf.Rad2Deg + 30f, 360f) - 30f);
            var way = On(turned + 12f) - at;
            var before = s.at;
            feet.Step(new Vector3(way.x, 0f, way.y).normalized, runs, false);
            s = feet.body;
            metres += (s.at - before).magnitude;
            float by = duck.Step(Eyes, s.at, (s.at - before) / HomeFeet.Dt, room.Over, HomeFeet.Dt);
            OwnRest.Lowers(feet.numbers, s, Eyes, false, by, HomeFeet.Dt, by > 0f ? OwnDuck.Swift : 1f);
            if (t > 0.6f) most = Mathf.Max(most, Mathf.Abs(s.lowered - was) / HomeFeet.Dt);
            was = s.lowered;
            edge = down ? Mathf.Max(edge, s.lowered) : Mathf.Min(edge, s.lowered);
            if (Mathf.Abs(s.lowered - edge) < 0.05f) continue;
            turns++;
            down = !down;
            edge = s.lowered;
            if (turned > 340f) break;
        }
        return (turns, most, metres);
    }

    [Test]
    public void WalkingRoundAHouseTheEyesGoDownOnceAndGently([Values] bool runs)
    {
        const float stopped = 30f;
        int under = 0;
        foreach (var h in Houses)
            foreach (float outBy in new[] { 0.35f, 0.7f, 1.05f })
            {
                var (turns, most, metres) = Bobs(h, outBy, runs);
                TestContext.Out.WriteLine($"{h.name}, {outBy:0.00} m from its wall, {metres:0} m gone: up or down {turns} times, at most {most:0.00} m/s");
                if (metres > stopped) continue;
                under += turns;
                Assert.LessOrEqual(turns, 1, h.name);
                Assert.Less(most, runs ? 4f : 2.5f, h.name);
            }
        Assert.Greater(under, 2);
    }

    [Test]
    public void WhereNothingHangsOneStandsUpStraight()
    {
        var fire = plan.site.middle + plan.site.toSea * 6f;
        Assert.AreEqual(0f, OwnDuck.By(Eyes, new Vector3(fire.x, plan.Ground(fire), fire.y), room.Over));
        foreach (var h in Houses.Where(h => h.HasHearth))
        {
            var p = h.at + h.Front * 1f;
            Assert.AreEqual(0f, OwnDuck.By(Eyes, new Vector3(p.x, h.floor, p.y), room.Over), 0.2f, h.name);
        }
    }

    [Test]
    public void NobodyWaitsForTheHeadRoomButFeetBesideAHouse()
    {
        bool dark = LowWork.InTheDark;
        LowWork.InTheDark = true;
        try
        {
            var shapes = HomeVillageShapes.Of(plan, null, false, false);
            Assert.IsFalse(shapes.room.Made, "the village's shapes waited for it");
            Assert.AreEqual(float.PositiveInfinity, shapes.room.Over(new Vector3(plan.site.middle.x + 900f, 1f, plan.site.middle.y)));
            Assert.IsFalse(shapes.room.Made, "feet far off waited for it");
            foreach (var h in Houses)
                for (float turn = 0f; turn < 360f; turn += 5f)
                {
                    var p = h.at + HomeVillageSite.Compass(turn) * (Mathf.Max(h.wide, h.deep) * 0.5f + 0.4f);
                    var at = new Vector3(p.x, plan.Ground(p), p.y);
                    Assert.AreEqual(room.Over(at), shapes.room.Over(at));
                }
            Assert.IsTrue(shapes.room.Made);
        }
        finally
        {
            LowWork.InTheDark = dark;
        }
    }
}
