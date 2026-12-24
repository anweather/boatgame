// The harbour in the rain and the lift's two landings as places kept for play (PeakStops): each is walked whole on what is kept, from the quay the raft comes to or from where one steps out of a basket; its people stand on something; one can go on foot from one basket to the next, over the bar and the stage, without a rope or a wall in the way; and the stair between them is walked from end to end, with something to stop for every two minutes and the baskets going over.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PeakStopsTests
{
    static readonly string[] Keys = PeakStops.All.Select(s => s.key).ToArray(), Stairs = PeakStops.Keys.Skip(Keys.Length).ToArray();

    [Test]
    public void TheStairIsCutInAsManySquaresAsAreKept()
    {
        Assert.AreEqual(PeakStops.Squares, PeakStair.Runs.Length, "the switch, the kept files and town.mjs count on it");
        CollectionAssert.AreEqual(PeakStops.Keys, PeakStops.Everywhere.Select(s => s.key));
    }

    [TestCaseSource(nameof(Stairs))]
    public void TheStairIsWalkedFromEndToEnd(string key)
    {
        PeakStopGround.HandStairs();
        var town = TownKeepTool.Make(PlaceList.Find(key), () => 0.0, out var walked);
        Assert.IsEmpty(walked.faults, string.Join("\n", walked.faults.Select(f => $"{f.kind} {f.what} at {f.at}")));
        var spots = PeakStairWorks.Mine(PeakStops.Of(key));
        for (int i = 1; i < spots.Length; i += 2) Assert.IsTrue(walked.feet.Near(spots[i].at, 0.5f, 0.6f, 0.6f).Any(s => walked.Mine(s)), $"nobody comes to {spots[i].at}, {i} of {spots.Length}");
        Assert.Greater(town.folk[(int)PlaceHour.Noon].Count, 0);
    }

    [Test]
    public void TheStairGoesFromTheHarbourToTheUpperLanding()
    {
        var legs = PeakStair.Legs;
        Assert.AreEqual(2, legs.Length);
        foreach (var (end, middle) in new[] { (legs[0][^1].at, PeakSeats.Low), (legs[1][0].at, PeakSeats.Low), (legs[1][^1].at, PeakSeats.High) }) Assert.Less((new Vector2(end.x, end.z) - middle).magnitude, PeakSeats.Landing);
        Assert.That(legs.Sum(l => l[^1].gone), Is.InRange(2200f, 3400f));
        foreach (var leg in legs)
            for (int i = 1; i < leg.Length; i++)
            {
                Assert.LessOrEqual(leg[i].at.y - leg[i - 1].at.y, 0.75f, $"too steep at {leg[i].at}");
                Assert.Less((leg[i].at - leg[i - 1].at).magnitude, 1.6f);
            }
    }

    [Test]
    public void TheStairComesToALandingOnTheLevelAndNeverUnderIt()
    {
        foreach (var (middle, high) in new[] { (PeakSeats.Low, PeakSeats.LowHigh), (PeakSeats.High, PeakSeats.HighHigh) })
            foreach (var leg in PeakStair.Legs)
                foreach (var s in leg)
                    if ((new Vector2(s.at.x, s.at.z) - middle).magnitude < PeakSeats.Landing) Assert.AreEqual(high, s.at.y, 0.3f, $"the stair is dug into the landing at {s.at}");
    }

    [Test]
    public void ThereIsSomethingToStopForEveryTwoMinutes()
    {
        Assert.AreEqual(PeakStair.StopsAt.Length, PeakStairWorks.Sights.Length);
        float at = 9.7f, gone = 0f;
        foreach (var s in PeakStair.StopsAt.Concat(new[] { PeakSeats.LowHigh, PeakSeats.HighHigh }).OrderBy(h => h))
        {
            float far = Gone(s) - gone;
            Assert.Less(far, 270f, $"from {at} to {s} m up");
            (at, gone) = (s, Gone(s));
        }
    }

    static float Gone(float high)
    {
        float before = 0f;
        foreach (var leg in PeakStair.Legs)
        {
            foreach (var s in leg)
                if (s.at.y >= high - 0.01f) return before + s.gone;
            before += leg[^1].gone;
        }
        return before;
    }

    [Test]
    public void ABasketGoesOverWhoeverWalksAndHitsNoTree()
    {
        foreach (var p in PeakPitch.All.Take(2))
            for (float d = 4f; d < p.Length - 4f; d += 2f)
                foreach (var at in new[] { p.BasketAt(d), p.BarrelAt(d) })
                    if (PeakStair.Off(at.x, at.z, out float high) < PeakStair.Half + 1.2f && at.y - PeakMountain.Sea > high - 3f) Assert.Greater(at.y - PeakMountain.Sea - high, 2.6f, $"{p.name}: over the stair at {at}");
        foreach (var s in PeakStops.Reaches)
            foreach (var (recipe, corner, _) in PlaceOf(s).Where(t => t.recipe.type.Contains("tree")))
                if (!recipe.type.StartsWith("the fallen")) Assert.IsTrue(PeakStairWorks.ClearOfBaskets(corner.x + s.seat.corner.x, corner.z + s.seat.corner.y, corner.y, 8f), $"{recipe.type} at {corner} in {s.key}");
    }

    static System.Collections.Generic.IEnumerable<(KitRecipe recipe, Vector3 corner, float turn)> PlaceOf(PeakStop s) => s.Settlement().pieces;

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
        foreach (var s in PeakStops.Everywhere)
        {
            var ground = new PeakStopGround(s);
            for (float t = 0f; t <= s.seat.size; t += 3f)
                foreach (var p in new[] { new Vector2(t, 0f), new Vector2(t, s.seat.size), new Vector2(0f, t), new Vector2(s.seat.size, t) })
                    if (!PeakStops.Everywhere.Any(o => o != s && o.seat.Within(s.seat.corner.x + p.x, s.seat.corner.y + p.y) > PeakStopGround.Dives)) Assert.Less(ground.Height(p.x, p.y), PeakMountain.Natural(s.seat.corner.x + p.x, s.seat.corner.y + p.y) - 2f, $"{s.key} at {p}");
        }
    }

    [Test]
    public void TheWholeIsOnlyWhatIsAskedFor()
    {
        foreach (var s in PeakStops.All) Assert.AreEqual(PeakHanging.Key, PlaceList.Find(s.key).standsOn);
        Assert.IsNull(PlaceList.Find(PeakHanging.Key).standsOn);
    }
}
