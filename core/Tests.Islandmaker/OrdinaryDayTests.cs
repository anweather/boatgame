// The people of the villages nobody had written people for (#578, OrdinaryDay): in each of them somebody is out at first light, by day and at supper, few, on dry level ground with room to stand and out of every house, most of them with somebody by them, each at something; by day and at supper not at the same; and the same people for every player.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class OrdinaryDayTests
{
    static readonly string[] villages = { FjordVillage.Key, CoastalVillage.Key, FieldVillage.Key, ForestVillage.Key, MountainVillage.Key, TundraVillage.Key, FishingQuarter.Key, StiltQuarter.Key, HulkLanding.Key, RookeryLanding.Key };

    static float Company(List<PlacePerson> all) => all.Count(p => all.Any(o => o.number != p.number && (o.at - p.at).magnitude < 3f)) / (float)all.Count;

    [TestCaseSource(nameof(villages))]
    public void SomebodyIsInTheVillage(string key)
    {
        var place = PlaceList.Find(key);
        var room = new StandingRoom(place.Plan, place.Ground, key == HulkLanding.Key || key == RookeryLanding.Key ? place.Heights : null);
        var stones = place.Ground.Scatter()?.stones.Where(s => s.laid && s.size > 0.4f).ToList() ?? new List<TestStone>();
        var did = new Dictionary<PlaceHour, HashSet<string>>();
        foreach (var hour in new[] { PlaceHour.Dawn, PlaceHour.Noon, PlaceHour.Dusk })
        {
            var all = place.folk(hour).ToList();
            Assert.That(all.Count, Is.InRange(hour == PlaceHour.Dawn ? 5 : 9, 40), $"{key} at {hour}");
            Assert.Greater(Company(all), 0.6f, $"{key} at {hour}: too many alone");
            foreach (var p in all)
            {
                Assert.IsTrue(room.Free(new Vector2(p.at.x, p.at.z)), $"{key} at {hour}: number {p.number} stands in something at {p.at}");
                Assert.IsFalse(stones.Any(s => s.at.y + s.size * s.flat * 0.5f > p.at.y + 0.2f && new Vector2(s.at.x - p.at.x, s.at.z - p.at.z).magnitude < 0.3f), $"{key} at {hour}: number {p.number} stands in a stone at {p.at}");
                Assert.AreEqual(room.Floor(new Vector2(p.at.x, p.at.z)), p.at.y, 0.01f);
                Assert.IsTrue(all.All(o => o.number == p.number || (o.at - p.at).magnitude > (place.wears(p).act?.Contains("Seat") == true || place.wears(p).act?.Contains("on a seat") == true ? 0.6f : OrdinaryDay.Apart - 0.01f)), $"{key} at {hour}: number {p.number} is on top of somebody");
                if (place.wears(p).act is { } act) Assert.IsTrue(PersonActs.Has(act), act);
            }
            did[hour] = all.Select(p => place.wears(p).act ?? p.pose.ToString()).ToHashSet();
            Assert.GreaterOrEqual(did[hour].Count, hour == PlaceHour.Dawn ? 3 : 5, $"{key} at {hour}");
            CollectionAssert.AreEqual(all, place.folk(hour).ToList());
        }
        Assert.IsTrue(did[PlaceHour.Dusk].Any(d => d.StartsWith("at supper: Sups")), key + " has no supper");
        Suppers(place);
        Rain(place, room);
        Assert.IsFalse(did[PlaceHour.Noon].SetEquals(did[PlaceHour.Dusk]));
        Assert.IsNotNull(TownDress.Of(key));
    }

    static void Suppers(MadePlace place)
    {
        var folk = place.folk(PlaceHour.Dusk).ToList();
        Assert.GreaterOrEqual(place.suppers().Count, 2, place.key);
        Assert.AreEqual(OrdinaryDay.BenchOff, SupperThings.BenchOff);
        Assert.AreEqual((OrdinaryDay.CookRound, OrdinaryDay.CookAt), (HandsAtSupper.CookOff, SupperThings.CookAt));
        foreach (var s in place.suppers())
        {
            var round = folk.Where(p => (p.at - s.at).magnitude < (s.kind == SupperKind.Table ? 1.6f : s.round + 0.5f)).ToList();
            Assert.GreaterOrEqual(round.Count, s.kind == SupperKind.Fire ? 1 : 2, $"{place.key}: nobody at the {s.kind} at {s.at}");
            foreach (var p in round) Assert.Greater((p.at - s.at).magnitude, 0.5f, $"{place.key}: somebody sits in the {s.kind}");
        }
        Assert.IsTrue(place.suppers().Any(s => s.kind == SupperKind.Fire && folk.Any(p => place.wears(p).act == "at supper: Ladles, Stand" && Mathf.Abs((p.at - s.at).magnitude - OrdinaryDay.CookRound) < 0.1f)), place.key + ": nobody cooks");
        var visits = folk.Select(p => place.lives(p).visit).ToList();
        Assert.IsTrue(visits.All(v => v != null && v.goes > 20f && v.goes <= OrdinaryDay.AllIn), "all of them go in");
        Assert.IsTrue(visits.Any(v => v.comes > OrdinaryDay.Late), "somebody comes late");
        foreach (var (p, v) in folk.Zip(visits))
            if (v.way != null)
            {
                Assert.Less((v.way[^1] - p.at).magnitude, 0.01f);
                for (int i = 1; i < v.way.Length; i++) Assert.Less((v.way[i] - v.way[i - 1]).magnitude, 2.2f, "a way on the ground all along");
            }
        Assert.Greater(visits.Count(v => v.way != null), visits.Count * 0.6f, place.key);
    }

    static void Rain(MadePlace place, StandingRoom room)
    {
        foreach (var hour in new[] { PlaceHour.Noon, PlaceHour.Dusk })
        {
            var all = place.folk(hour).ToList();
            var (runs, dry) = place.inTheRain(hour);
            Assert.AreEqual(all.Count, runs.Length);
            int out_ = Enumerable.Range(0, all.Count).Count(i => runs[i] == null && !dry[i] || runs[i] is { open: true });
            Assert.Less(out_, all.Count * 0.15f + 1f, $"{place.key} at {hour}: {out_} of {all.Count} stand in the rain");
            var waits = Enumerable.Range(0, all.Count).Where(i => runs[i] is { open: false, indoors: false }).Select(i => runs[i].path[^1]).ToList();
            foreach (var at in waits)
            {
                Assert.IsTrue(((IUnderfoot)room).Dry(new Vector2(at.x, at.z), at.y), $"{place.key}: {at} is no roof");
                Assert.IsTrue(waits.Count(o => (o - at).magnitude < RainRuns.Apart - 0.02f) == 1, $"{place.key}: two in one place at {at}");
            }
            for (int i = 0; i < all.Count; i++)
                if (runs[i] != null) Assert.Less((runs[i].path[0] - all[i].at).magnitude, 0.01f);
        }
    }

    [Test]
    public void ThePlaceItselfIsReadAndNotRemembered()
    {
        var place = PlaceList.Find(ForestVillage.Key);
        var again = OrdinaryDay.Of("the same village again", () => place.Plan, () => place.Ground);
        CollectionAssert.AreEqual(place.folk(PlaceHour.Noon).Select(p => p.at), again.At(PlaceHour.Noon).Select(p => p.at));
    }
}
