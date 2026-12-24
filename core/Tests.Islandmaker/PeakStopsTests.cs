// The harbour in the rain and the lift's two landings as places kept for play (PeakStops): each is walked whole on what is kept, from the quay the raft comes to or from where one steps out of a basket; its people stand on something; and one can go on foot from one basket to the next, over the bar and the stage, without a rope or a wall in the way.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PeakStopsTests
{
    static readonly string[] Keys = PeakStops.All.Select(s => s.key).ToArray();

    [TestCaseSource(nameof(Keys))]
    public void EveryDoorRoomAndWayIsWalkedAndSoIsTheStepIntoEachBasket(string key)
    {
        var stop = PeakStops.Of(key);
        var town = TownKeepTool.Make(PlaceList.Find(key), () => 0.0, out var walked);
        Assert.IsEmpty(walked.faults, string.Join("\n", walked.faults.Select(f => $"{f.kind} {f.what} at {f.at}")));
        Assert.IsTrue(walked.landed);
        int way = System.Array.FindIndex(PeakStops.All, s => s.key == key);
        var steps = new System.Collections.Generic.List<Vector3>();
        var up = PeakPitch.All[way];
        steps.Add(stop.Here(up.foot) + new Vector3(up.open.x, 0f, up.open.y) * 2.3f);
        if (way > 0) steps.Add(stop.Here(PeakPitch.All[way - 1].head) + new Vector3(PeakPitch.All[way - 1].open.x, 0f, PeakPitch.All[way - 1].open.y) * 1.7f);
        foreach (var at in steps) Assert.IsTrue(walked.feet.Near(at, 0.4f, 0.3f, 0.3f).Any(s => s.stands && walked.Mine(s)), $"nobody comes to the basket's step at {at}");
        foreach (var hour in town.folk)
            foreach (var p in hour) Assert.IsTrue(town.land.Within(p.who.at.x, p.who.at.z) > 0f);
    }

    [Test]
    public void TheirGroundMeetsTheMountainAtTheEdge()
    {
        foreach (var s in PeakStops.All)
        {
            var ground = new PeakStopGround(s);
            for (float t = 0f; t <= s.seat.size; t += 3f)
                foreach (var p in new[] { new Vector2(t, 0f), new Vector2(t, s.seat.size), new Vector2(0f, t), new Vector2(s.seat.size, t) })
                    Assert.Less(ground.Height(p.x, p.y), PeakMountain.Natural(s.seat.corner.x + p.x, s.seat.corner.y + p.y) - 2f, $"{s.key} at {p}");
        }
    }

    [Test]
    public void TheWholeIsOnlyWhatIsAskedFor()
    {
        foreach (var s in PeakStops.All) Assert.AreEqual(PeakHanging.Key, PlaceList.Find(s.key).standsOn);
        Assert.IsNull(PlaceList.Find(PeakHanging.Key).standsOn);
    }
}
