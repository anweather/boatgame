// The near village alive for a day (#1571; NearCast, NearDays, NearVillageAlive): twelve of the forty people, none of them home's; each always somewhere between waking and going in, on dry ground or on the reef or the raft, through no wall; the reef worked at low sun; the rope walk walked backward; and Maru down at the landing for a boat that comes in by the gap, and back to the day after.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class NearVillageAliveTests
{
    static readonly Vector2 at = new(-3000f, 7000f);
    const float Hour = 50f;

    static NearVillageAlive alive;
    static HomeVillagePlan plan;
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;

    static string People(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file));
    }

    [OneTimeSetUp]
    public void Made()
    {
        rows = new PeopleRows(People("people.txt"), People("parts.txt"));
        frames = PersonFrame.Read(People("bodies.txt"));
        plan = new NearIsleLaid().Plan;
        alive = Again();
    }

    static NearVillageAlive Again() => new(plan, at, rows, frames, Hour);

    static Vector2 Local(Vector3 p) => plan.site.Local(new Vector2(p.x, p.z) - at);

    [Test]
    public void TwelveOfTheFortyNoneOfThemHomes()
    {
        var cast = NearCast.Rows(rows);
        Assert.AreEqual(NearVillageFolk.People.Length, cast.Count);
        CollectionAssert.AllItemsAreUnique(NearCast.All.Select(p => p.is_));
        CollectionAssert.IsEmpty(NearCast.All.Where(p => p.mother < 0).Select(p => p.is_).Intersect(HomeCast.All.Select(p => p.is_)));
        for (int i = 0; i < cast.Count; i++)
        {
            Assert.AreEqual(NearVillageFolk.People[i].hut, NearCast.All[i].hut);
            Assert.AreEqual(NearVillageFolk.People[i].tall < PlacePerson.Child ? PersonAge.Child : NearVillageFolk.People[i].old ? PersonAge.Old : PersonAge.Grown, cast[i].Age, NearVillageFolk.People[i].name);
        }
    }

    [Test]
    public void EveryoneIsSomewhereFromWakingToGoingIn()
    {
        var bad = new List<string>();
        foreach (var p in alive.life.people)
        {
            for (int i = 1; i < p.stays.Count; i++)
                if (Mathf.Abs(p.stays[i].from - p.stays[i - 1].to) > 0.02f) bad.Add($"{p.name} from {p.stays[i - 1].to / Hour:0.00} to {p.stays[i].from / Hour:0.00}");
            foreach (var s in p.stays)
                if (s.to <= s.from) bad.Add($"{p.name} stays from {s.from / Hour:0.00} to {s.to / Hour:0.00} {s.post?.place}");
            if (p.stays[0].from < 4f * Hour || p.stays[^1].to > 23f * Hour) bad.Add($"{p.name} is out from {p.stays[0].from / Hour:0.0} to {p.stays[^1].to / Hour:0.0}");
            TestContext.Out?.WriteLine($"{p.name}: " + string.Join(", ", p.stays.Where(s => !s.Walks || s.rides || s.backward).Select(s => $"{s.from / Hour:0.0}-{s.to / Hour:0.0} {(s.rides ? "raft" : s.backward ? "backward" : s.post.place)}")));
        }
        Assert.IsEmpty(bad, string.Join("\n", bad.Take(20)));
    }

    [Test]
    public void NobodyWalksThroughAWallOrIntoTheSeaAndNobodyJumps()
    {
        NearVillageMade.Hand(() => plan, null, null, null);
        var solids = NearSolids.Of(plan, NearVillageMade.Settlement(plan)).Where(s => s.what.EndsWith("wall") || s.what.EndsWith("post") || s.what is "the well" or "the stall" or "the ask board").ToList();
        var bad = new Dictionary<string, string>();
        foreach (var p in alive.life.people)
        {
            LiveNow was = default;
            for (float t = 4f * Hour; t < 23f * Hour; t += 0.25f)
            {
                var n = alive.life.Now(p, t);
                if (n.seen && was.seen && (n.at - was.at).magnitude > 1.1f) bad.TryAdd($"{p.name} jumps", $"{(n.at - was.at).magnitude:0.0} m at {t / Hour:0.00}");
                was = n;
                if (!n.seen || n.stay.rides) continue;
                var l = Local(n.at);
                float ground = plan.Ground(new Vector2(n.at.x, n.at.z) - at);
                bool reef = l.y > 100f;
                if (ground < (reef ? -0.8f : n.walks ? -0.75f : -0.1f)) bad.TryAdd($"{p.name} in the sea", $"{ground:0.0} at {l}, {t / Hour:0.00}");
                var chest = new Vector3(n.at.x - at.x, n.at.y + 1f, n.at.z - at.y);
                foreach (var s in solids)
                    if (s.Holds(chest, 0.05f)) bad.TryAdd($"{p.name} in {s.what}", $"{l}, {t / Hour:0.00}, {(n.walks ? "walking" : n.stay.post.place)}");
            }
        }
        NearIsleGround.Fill();
        NearVillageMade.Hand(() => NearIsleGround.Made.Plan, NearIsleGround.Made, null, null);
        Assert.IsEmpty(bad, string.Join("\n", bad.Select(b => $"{b.Key}: {b.Value}")));
    }

    [Test]
    public void NoTwoAtAPlaceDoTheSame()
    {
        var same = new List<string>();
        for (float t = 0f; t < 24f * Hour; t += 1f)
            foreach (var g in alive.life.people.Select(p => (p, n: alive.life.Now(p, t))).Where(x => x.n.seen && !x.n.stay.Walks).GroupBy(x => (x.n.stay.post.place, VillageLife.Does(x.n.act))))
                if (g.Count() > 1) same.Add($"{t / Hour:0.00}: {string.Join(" and ", g.Select(x => x.p.name))} {g.Key}");
        Assert.IsEmpty(same, string.Join("\n", same.Take(12)));
    }

    [Test]
    public void TheReefIsWorkedAtLowSunAndTheRaftCarriesThem()
    {
        foreach (float hour in new[] { 8f, 17.4f })
            foreach (int who in new[] { NearVillageFolk.Sina, NearVillageFolk.Fetu })
            {
                var n = alive.life.Now(alive.life.people[who], hour * Hour);
                Assert.IsTrue(n.seen && Local(n.at).y > 130f, $"{alive.life.people[who].name} at {hour}: {Local(n.at)}");
            }
        int rides = 0;
        for (float t = 4f * Hour; t < 22f * Hour; t += 0.5f)
        {
            var raft = alive.RaftAt(t);
            foreach (int who in new[] { NearVillageFolk.Sina, NearVillageFolk.Fetu })
            {
                var n = alive.life.Now(alive.life.people[who], t);
                if (!n.seen || !n.stay.rides) continue;
                rides++;
                Assert.Less(new Vector2(n.at.x - raft.at.x, n.at.z - raft.at.z).magnitude, 1.5f, $"{alive.life.people[who].name} off the raft at {t / Hour:0.00}");
                Assert.IsFalse(n.walks);
            }
        }
        Assert.Greater(rides, 400);
        foreach (var c in NearDays.Crossings)
            for (float k = 0f; k <= 1f; k += 0.02f)
            {
                var p = Vector2.Lerp(c.a, c.b, k);
                Assert.Less(plan.Ground(plan.site.At(p.x, p.y)), 0.25f, $"the raft over dry land at {p}");
            }
    }

    [Test]
    public void RumaWalksBackwardDownTheRopeWalk()
    {
        var ruma = alive.life.people[NearVillageFolk.Ruma];
        float back = 0f;
        for (float t = 7f * Hour; t < 17f * Hour; t += 0.5f)
        {
            LiveNow a = alive.life.Now(ruma, t), b = alive.life.Now(ruma, t + 0.1f);
            if (!a.seen || !a.stay.backward || b.stay != a.stay) continue;
            var step = b.at - a.at;
            float turn = a.turn * Mathf.Deg2Rad;
            Assert.Less(Vector3.Dot(step.normalized, new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn))), -0.9f);
            Assert.That(Local(a.at).y, Is.InRange(NearVillageMade.WalkV - 0.5f, NearVillageMade.WalkV + 0.5f));
            back += 0.5f;
        }
        Assert.Greater(back, 3f * Hour);
    }

    [Test]
    public void MaruComesDownToMeetABoatAndGoesBack()
    {
        var a = Again();
        Assert.IsTrue(a.ComesIn(plan.site.At(4f, 150f) + at));
        Assert.IsTrue(a.ComesIn(plan.site.At(-3f, 48f) + at));
        Assert.IsFalse(a.ComesIn(plan.site.At(0f, 260f) + at));
        Assert.IsFalse(a.ComesIn(plan.site.At(-120f, 60f) + at));
        Assert.IsFalse(a.Meet(2f * Hour), "asleep");
        foreach (float hour in new[] { 6.1f, 9.3f, 12.05f, 15f, 17.6f, 20f })
        {
            var m = Again();
            float t = hour * Hour;
            var before = m.life.Now(m.Maru, t);
            Assert.IsTrue(m.Meet(t), $"at {hour}");
            var after = m.life.Now(m.Maru, t);
            Assert.Less((after.at - before.at).magnitude, 0.7f, $"at {hour} Maru jumps");
            for (float more = 10f; more < 60f; more += 10f) Assert.IsTrue(m.Meet(t + more));
            var met = m.life.Now(m.Maru, t + 70f);
            Assert.Less((Local(met.at) - new Vector2(NearDays.Meets.u, NearDays.Meets.v)).magnitude, 0.5f, $"at {hour}, a minute on: {Local(met.at)}");
            LiveNow was = after;
            for (float u = t; u < 23f * Hour; u += 0.25f)
            {
                var n = m.life.Now(m.Maru, u);
                if (n.seen && was.seen) Assert.Less((n.at - was.at).magnitude, 1.1f, $"met at {hour}, jumps at {u / Hour:0.00}");
                was = n;
            }
            if (hour < 15f) Assert.AreEqual("hammocks", m.life.Now(m.Maru, 19.5f * Hour).stay.post.place);
        }
    }

    [Test]
    public void TheSameDayIsLivedOnEveryMachine()
    {
        var b = Again();
        for (float t = 0f; t < 24f * Hour; t += 7f)
            for (int i = 0; i < alive.life.people.Count; i++)
            {
                LiveNow x = alive.life.Now(alive.life.people[i], t), y = b.life.Now(b.life.people[i], t);
                Assert.AreEqual(x.seen, y.seen);
                if (x.seen) Assert.IsTrue(x.at == y.at && x.act == y.act && x.turn == y.turn, $"{alive.life.people[i].name} at {t}");
            }
    }
}
