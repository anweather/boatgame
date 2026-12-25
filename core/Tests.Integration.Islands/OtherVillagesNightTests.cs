using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The near village and the ordinary islands' homes by night (Nights, HomesNights, HouseMats), by the same rule as home (VillageNightTests): from dusk to morning everybody is somewhere to be seen, most in a bed or on a mat of their own house, a few up late; who comes in walks through the door and through no wall; a mat lies flat on the floor, in nothing.
[NonParallelizable]
public class OtherVillagesNightTests
{
    const float Hour = 200f;
    const int Places = 11;

    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static HomeVillagePlan near;
    static readonly Vector2 nearAt = new(-3000f, 7000f), homesAt = new(120f, 40f);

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
        near = new NearIsleLaid().Plan;
    }

    static NearVillageAlive Near(int day, bool night = true)
    {
        var v = new NearVillageAlive(near, nearAt, rows, frames, Hour, day);
        if (night) v.NightLaid();
        return v;
    }

    static HomesAlive Homes(int which, int day = 3)
    {
        var v = new HomesAlive(HomesLandTests.Made(which).land.places[0], homesAt, rows, frames, Hour, null, day);
        v.NightLaid();
        return v;
    }

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static List<LiveNow> At(LiveVillage v, float hour) => v.life.people.ConvertAll(p => v.life.Now(p, v.SecondsAt(hour % 24f)));

    static void SeenAllNight(LiveVillage v, int abedAtTwo)
    {
        var gone = new List<string>();
        for (float hour = 19f; hour < 29.5f; hour += 0.1f)
        {
            var now = At(v, hour);
            for (int i = 0; i < now.Count; i++)
                if (!now[i].seen) gone.Add($"{v.life.people[i].name} at {hour % 24f:0.0}");
        }
        Assert.IsEmpty(gone, string.Join("\n", gone.Take(20)));
        foreach (float hour in new[] { 23.9f, 0.1f, 2f, 4f }) Assert.AreEqual(abedAtTwo, At(v, hour).Count(n => n.Abed), $"at {hour}");
        foreach (var p in v.life.people)
            for (int i = 1; i < p.stays.Count; i++) Assert.AreEqual(p.stays[i - 1].to, p.stays[i].from, 0.05f, $"{p.name} is nowhere for a while");
    }

    static void NoLeapsAtNight(LiveVillage v)
    {
        var bad = new List<string>();
        foreach (var p in v.life.people)
        {
            Vector3? was = null;
            for (float t = 17f * Hour; t < 24f * Hour; t += 0.5f)
            {
                var n = v.life.Now(p, t);
                if (n.seen && was is { } w && (Flat(w) - Flat(n.at)).magnitude > 1.2f) bad.Add($"{p.name} leaps {(w - n.at).magnitude:0.0} m at {t / Hour:0.00}");
                was = n.seen ? n.at : null;
            }
        }
        Assert.IsEmpty(bad, string.Join("\n", bad.Take(20)));
    }

    [Test]
    public void TheNearVillageIsEmptyAtNightWithoutTheRuleAndFullWithIt([Values(0, 1, 2, 3)] int day)
    {
        Assert.AreEqual(0, At(Near(day, false), 2f).Count(n => n.seen), "as it was");
        var v = Near(day);
        SeenAllNight(v, 12);
        NoLeapsAtNight(v);
        int late = At(v, 21.9f).Count(n => !n.Abed);
        TestContext.Out.WriteLine($"day {day}: {late} up at 21.9");
        Assert.That(late, Is.InRange(1, 6));
    }

    [Test]
    public void TheNearVillagesTwelveLieOnMatsOfTheirOwnHuts()
    {
        var v = Near(3);
        Assert.AreEqual(12, v.Beds.Count);
        foreach (var (who, bed) in v.Beds)
        {
            var hut = near.huts[NearVillageFolk.People[who].hut];
            Assert.Less(near.Beds(hut.index).Min(m => (m.at + nearAt - Flat(bed.at)).magnitude), HomeNights.Shares + 0.01f, NearVillageFolk.People[who].name);
            foreach (var o in v.Beds.Values.Where(o => o != bed)) Assert.Greater((o.at - bed.at).magnitude, 0.44f);
        }
    }

    [Test]
    public void ABoatAtDuskCallsMaruDownWhoStillSleepsAtHome()
    {
        var v = Near(3);
        Assert.IsTrue(v.Meet(20.5f * Hour));
        SeenAllNight(v, 12);
        NoLeapsAtNight(v);
        Assert.IsFalse(v.Meet(2f * Hour), "nobody is called out of bed");
    }

    [Test]
    public void OnTheOrdinaryIslandsEverybodyHasABed([NUnit.Framework.Range(0, Places - 1)] int which)
    {
        var v = Homes(which);
        var plan = v.laid.Plan();
        int beds = 0, mats = 0, over = 0;
        var without = new List<string>();
        for (int i = 0; i < v.laid.houses.Count; i++)
        {
            var h = v.laid.houses[i];
            if (h.lot.People == 0) continue;
            var r = SettlementKinds.Make(plan.buildings[i], CottageDress.Below(plan.buildings[i], (x, z) => v.laid.level(new Vector2(x, z))));
            int laid = r.rests.Count(q => q.piece == HouseMats.Mat), takes = HouseMats.Beds(r);
            beds += r.rests.Count(HouseMats.Counts) - laid;
            mats += laid;
            over += Mathf.Max(0, h.lot.People - (takes - laid * HouseMats.Two));
            if (takes < h.lot.People) without.Add($"{h.lot.called} ({r.type}): {h.lot.People} people, room for {takes}");
        }
        TestContext.Out.WriteLine($"{which} {v.laid.hand.People} {v.laid.home.kind}: {v.laid.People} people, {beds} beds of their own, {over} without, {mats} mats laid; {v.Beds.Count} lie");
        foreach (var w in without) TestContext.Out.WriteLine(w);
        Assert.IsEmpty(without);
        Assert.AreEqual(v.laid.People, v.Beds.Count);
        SeenAllNight(v, v.laid.People);
        NoLeapsAtNight(v);
        var own = v.Beds.Values.ToList();
        for (int a = 0; a < own.Count; a++)
            for (int b = 0; b < a; b++) Assert.Greater((own[a].at - own[b].at).magnitude, 0.4f, $"{own[a].who} at {own[a].at} {own[a].heading} in {own[b].who} at {own[b].at} {own[b].heading}");
        int late = At(v, 21.8f).Count(n => !n.Abed);
        TestContext.Out.WriteLine($"{late} up at 21.8");
        Assert.LessOrEqual(late, 8);
    }

    [Test]
    public void TheyGoInByTheDoorAndThroughNoWall([NUnit.Framework.Range(0, Places - 1)] int which)
    {
        var v = Homes(which);
        var bad = new List<string>();
        foreach (var (who, bed) in v.Beds)
        {
            var home = v.laid.houses.First(h => h.Outside(Flat(bed.at) - homesAt) < 0f);
            var door = home.Door(v.laid.hand) + homesAt;
            for (int i = 1; i < bed.toTheDoor.Count; i++)
                for (float t = 0f; t <= 1f; t += 0.1f)
                {
                    var p = Vector2.Lerp(Flat(bed.toTheDoor[i - 1]), Flat(bed.toTheDoor[i]), t);
                    if (home.Outside(p - homesAt) > -0.05f && (p - door).magnitude > 1.3f) bad.Add($"{v.life.people[who].name} through a wall, {(p - door).magnitude:0.0} m from the door");
                }
        }
        Assert.IsEmpty(bad.Distinct().ToList(), string.Join("\n", bad.Distinct().Take(12)));
    }

    [Test]
    public void InTheCapsTheyGoHomeOneAfterAnotherAndLieInTheirOwnBeds()
    {
        var plan = TestGroundVillages.Plan(CapLanding.Key);
        var folk = CapCompany.Gathered(new CapTown(CapLanding.Plan, plan).Folk(CapHour.Dusk, plan), CapLanding.Plan);
        int Out(float hour) => folk.Count(f => CapNights.Out(f, hour));
        TestContext.Out.WriteLine($"out of {folk.Count}: " + string.Join(", ", new[] { 19f, 20f, 20.5f, 21f, 21.5f, 22f, 22.5f, 23f, 23.8f, 2f, 5f, 7f }.Select(h => $"{h}: {Out(h)}")));
        Assert.AreEqual(folk.Count, Out(19f));
        Assert.That(Out(21.3f), Is.InRange(folk.Count / 4, folk.Count * 3 / 4), "one after another");
        Assert.That(Out(22.6f), Is.InRange(1, folk.Count / 6), "a few are up late");
        Assert.LessOrEqual(Out(2f), 4, "only who keeps a lookout");
        Assert.AreEqual(folk.Count, Out(7f));
        for (float h = 19f; h < 31f; h += 0.05f)
            for (int n = 0; n < 200; n++) Assert.IsFalse(CapNights.Out(n, n % 3 == 0, h) && CapNights.Abed(n, n % 3 == 0, h), "out and abed at once");
        var lie = CapNights.Of(plan, CapLanding.HeightAt);
        var without = new List<string>();
        foreach (var b in plan.buildings)
        {
            var h = CapHousehold.All.FirstOrDefault(o => o.home == b.household.name);
            if (h == null) continue;
            int takes = CapNights.BedsOf(b, CapLanding.HeightAt).Sum(q => q.takes);
            if (takes < h.People) without.Add($"{h.home}: {h.People} people, room for {takes}");
        }
        TestContext.Out.WriteLine($"{CapHousehold.All.Sum(h => h.People)} people at home, {lie.Count} lie");
        foreach (var w in without) TestContext.Out.WriteLine(w);
        Assert.IsEmpty(without);
        Assert.AreEqual(CapHousehold.All.Sum(h => h.People), lie.Count);
        for (int a = 0; a < lie.Count; a++)
            for (int b = 0; b < a; b++) Assert.Greater((lie[a].at - lie[b].at).magnitude, 0.35f);
        foreach (var s in lie.Take(12))
        {
            var body = CapFolkLaid.Abed(new[] { s });
            Assert.That(body.vertices.Min(v => v.y) - s.at.y, Is.InRange(-0.5f, 0.05f));
            Assert.Less(body.vertices.Max(v => v.y) - s.at.y, 0.55f, "lies");
            Assert.Less(body.vertices.Max(v => Mathf.Abs(Vector2.Dot(Flat(v - s.at), s.feet))), 1.15f, "on the bed's length");
        }
    }
}
