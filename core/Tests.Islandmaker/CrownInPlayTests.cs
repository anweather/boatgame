// The crown of the peak as the game holds it (CrownInPlay, CrownSolid): its pinnacles are the peak's own rock with the plan's floors on them to a hand's breadth, every door, room and way is walked on what its file keeps from the head of the ladder way, the chair and all, the mountain keeps out from under it, and who falls between its pinnacles is lost while nobody in the town or on the ladder way ever is.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CrownInPlayTests
{
    static readonly CrownPlan plan = PeakCrown.Plan;
    static readonly MadePlace place = PlaceList.Find(PeakCrown.Key).InPlay;

    static float RockAt(Vector3 p) => PeakRock.Rock(PeakWays.CrownAt + p);

    [Test]
    public void ThePeaksRockHoldsTheCrownsFloors()
    {
        foreach (var w in plan.ways.Where(w => !w.door))
            foreach (var p in w.line)
            {
                var s = plan.stacks.OrderBy(s => (s.at - new Vector2(p.x, p.z)).magnitude - s.round * s.stretch).First();
                if ((new Vector2(p.x, p.z) - s.at).magnitude > s.round * 0.8f) continue;
                Assert.Greater(RockAt(p - Vector3.up * 0.45f), 0f, $"{w.name} has no rock under {p}");
                Assert.Less(RockAt(p + Vector3.up * 0.4f), 0f, $"{w.name} has rock over {p}");
            }
    }

    [Test]
    public void NobodyHasRockInTheirFaceOnABridgeOrAStair()
    {
        foreach (var b in plan.bridges)
            for (float u = 0.03f; u < 0.98f; u += 0.05f)
                foreach (float up in new[] { 0.5f, 1.7f }) Assert.Less(RockAt(b.At(u) + Vector3.up * up), 0f, $"{b.name} at {u:0.00}, {up} m up");
        foreach (var s in plan.stairs)
            for (float u = 0f; u <= 1f; u += 0.02f)
                foreach (float up in new[] { 0.6f, 1.7f }) Assert.Less(RockAt(s.At(u) + Vector3.up * up), 0f, $"{s.name} at {u:0.00}, {up} m up");
    }

    [Test]
    public void EveryDoorRoomAndWayIsWalkedFromTheLadderWaysHead()
    {
        var town = TownKeepTool.Make(place, () => 0.0, out var walked);
        Assert.IsEmpty(walked.faults, string.Join("\n", walked.faults.Select(f => $"{f.kind} {f.what} at {f.at}")));
        Assert.AreEqual(plan.houses.Count, walked.counted["door"].tried);
        Assert.AreEqual(place.eyes.Length, town.start.eyes.Length);
        Assert.IsEmpty(town.land.Pieces(), "nothing but air for ground");
        Assert.Greater(town.lamps.lamps.Count, 20);
        foreach (var hour in town.folk)
        {
            Assert.Greater(hour.Count, 25);
            foreach (var p in hour) Assert.IsFalse(place.Lost(p.who.at));
        }
    }

    [Test]
    public void ThePlanInPlayIsThePagesWithoutItsRockAndDerrick()
    {
        var page = PlaceList.Find(PeakCrown.Key).Plan;
        Assert.AreEqual(page.buildings.Count, place.Plan.buildings.Count);
        Assert.AreEqual(page.pieces.Count - plan.stacks.Count * 2 - 1, place.Plan.pieces.Count);
        Assert.AreEqual(1, place.Plan.pieces.Count(p => place.Moves(p.recipe.type)));
    }

    [Test]
    public void OnlyWhoFallsFromTheCrownIsLost()
    {
        foreach (var (_, line, _) in CrownSolid.Ways()) foreach (var p in line) Assert.IsFalse(place.Lost(p), $"{p}");
        foreach (var w in PeakWays.All)
            for (int i = 1; i < w.line.Length; i++)
                for (float t = 0f; t <= 1f; t += 0.1f) Assert.IsFalse(place.Lost(Vector3.Lerp(w.line[i - 1], w.line[i], t) - PeakWays.CrownAt), $"{w.name}");
        foreach (var b in plan.bridges) Assert.IsTrue(place.Lost(b.At(0.5f) + Vector3.down * (b.At(0.5f).y + 20f)), b.name);
    }

    [Test]
    public void ALongFallPassesThroughWhereOneIsLost()
    {
        const float fastest = 14f, longest = 1f / 10f;
        Assert.Greater(CrownInPlay.Under - CrownInPlay.Rocks, fastest * longest * 4f);
        foreach (var b in plan.bridges)
        {
            var p = b.At(0.5f);
            while (RockAt(p) < 0f && p.y > CrownInPlay.Rocks) p.y -= 0.5f;
            Assert.Less(p.y, CrownInPlay.Under - 3f, $"{b.name}: whoever falls from it stands on a rock {p.y} and is not set back");
        }
    }

    [Test]
    public void TheMountainKeepsOutFromUnderTheCrown()
    {
        var mountain = new PeakMountain();
        foreach (var (name, line, _) in CrownSolid.Ways())
            foreach (var p in line)
            {
                var at = PeakWays.CrownAt + p;
                Assert.Less(mountain.Height(at.x, at.z), at.y - 40f, name);
            }
    }

    [Test]
    public void NoLampOrPaneLightsInAColourNobodyChose([Values(PeakCrown.Key, PeakHanging.Key, CoastalVillage.Key)] string key)
    {
        var lamps = new TownLamps(PlaceList.Find(key).InPlay, System.Array.Empty<Vector3>()).lamps;
        Assert.IsNotEmpty(lamps);
        foreach (var l in lamps) Assert.Greater(l.colour.y, Mathf.Min(l.colour.x, l.colour.z) * 0.99f, $"a lamp at {l.at} burns {l.colour}");
    }

    [Test]
    public void TheCrownsPlaceIsSaidOnce()
    {
        Assert.AreEqual(PeakWays.CrownAt, TownSpots.OffOf(PeakCrown.Key));
        Assert.IsNull(TownSpots.Of(PeakCrown.Key), "it has no isle of its own");
        Assert.Less((PeakWays.LadderHead - PeakWays.CrownAt - place.begins.Value.stand).magnitude, 0.001f);
    }
}
