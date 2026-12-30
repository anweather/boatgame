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
            Assert.That(all.Count, Is.InRange(hour == PlaceHour.Dawn ? 5 : 9, 36), $"{key} at {hour}");
            Assert.Greater(Company(all), 0.6f, $"{key} at {hour}: too many alone");
            foreach (var p in all)
            {
                Assert.IsTrue(room.Free(new Vector2(p.at.x, p.at.z)), $"{key} at {hour}: number {p.number} stands in something at {p.at}");
                Assert.IsFalse(stones.Any(s => s.at.y + s.size * s.flat * 0.5f > p.at.y + 0.2f && new Vector2(s.at.x - p.at.x, s.at.z - p.at.z).magnitude < 0.3f), $"{key} at {hour}: number {p.number} stands in a stone at {p.at}");
                Assert.AreEqual(room.Floor(new Vector2(p.at.x, p.at.z)), p.at.y, 0.01f);
                Assert.IsTrue(all.All(o => o.number == p.number || (o.at - p.at).magnitude > OrdinaryDay.Apart - 0.01f));
                if (place.wears(p).act is { } act) Assert.IsTrue(PersonActs.Has(act), act);
            }
            did[hour] = all.Select(p => place.wears(p).act ?? p.pose.ToString()).ToHashSet();
            Assert.GreaterOrEqual(did[hour].Count, hour == PlaceHour.Dawn ? 3 : 5, $"{key} at {hour}");
            CollectionAssert.AreEqual(all, place.folk(hour).ToList());
        }
        Assert.IsTrue(did[PlaceHour.Dusk].Contains("eating, on the ground"), key + " has no supper");
        Assert.IsFalse(did[PlaceHour.Noon].SetEquals(did[PlaceHour.Dusk]));
        Assert.IsNotNull(TownDress.Of(key));
    }

    [Test]
    public void ThePlaceItselfIsReadAndNotRemembered()
    {
        var place = PlaceList.Find(ForestVillage.Key);
        var again = OrdinaryDay.Of("the same village again", () => place.Plan, () => place.Ground);
        CollectionAssert.AreEqual(place.folk(PlaceHour.Noon).Select(p => p.at), again.At(PlaceHour.Noon).Select(p => p.at));
    }
}
