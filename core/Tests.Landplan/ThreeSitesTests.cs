// Where the three cities nobody has seen find a place (ThreeSites) in small made-up worlds, a rule at a time.
using NUnit.Framework;
using UnityEngine;

public class ThreeSitesTests
{
    static ThreeIsle Isle(int key, float x, float z, float reach, bool ordinary = true) => new() { key = key, at = new Vector2(x, z), reach = reach, big = reach > 1500f, ordinary = ordinary };

    static ThreeWorld Small()
    {
        var w = new ThreeWorld { seed = 1, yard = new Vector2(0f, 20000f), buildsShips = true };
        w.cities.Add(w.yard);
        w.cities.Add(new Vector2(-75000f, 0f));
        w.called.Add(1);
        w.kept.Add(new Vector3(0f, 300f, 1600f));
        foreach (var k in EveningDoorPlace.Kept) w.kept.Add(k);
        return w;
    }

    [Test]
    public void ThePeakTakesTheBigOrdinaryIslandByTheWayHome()
    {
        var w = Small();
        w.isles.Add(Isle(7, -52000f, 2000f, 2000f));
        w.isles.Add(Isle(8, -52000f, 30000f, 2000f));
        var t = new ThreeSites(w, false);
        Assert.AreEqual(7, t.peak.insteadOf);
        Assert.AreEqual(ThreeEased.None, t.peak.eased);
        Assert.AreEqual(new Vector2(-52000f, 2000f), t.peak.at);
        Assert.AreEqual(2, w.isles.Count, "the world handed in is as it was");
    }

    [Test]
    public void NeverAnIslandThatIsNotOrdinaryNorOneThatCrowdsAnother()
    {
        var w = Small();
        w.isles.Add(Isle(7, -52000f, 2000f, 2000f, false));
        w.isles.Add(Isle(8, -48000f, -6000f, 2000f));
        w.isles.Add(Isle(9, -48000f, -9500f, 900f));
        var t = new ThreeSites(w, false);
        Assert.AreEqual(-1, t.peak.insteadOf);
        Assert.AreEqual(ThreeEased.EmptySea, t.peak.eased);
        Assert.GreaterOrEqual(w.Shore(t.peak.at, -1), ThreeNumbers.PeakReach + ThreeNumbers.Apart);
    }

    [Test]
    public void OffTheLanesAndTheStormySeas()
    {
        var w = Small();
        w.isles.Add(Isle(7, -52000f, 2000f, 2000f));
        for (float x = -75000f; x < 0f; x += 500f) w.lanes.Add(new Vector2(x, 2000f));
        w.stormy = at => at.y < 0f;
        var t = new ThreeSites(w, false);
        Assert.AreEqual(-1, t.peak.insteadOf);
        Assert.IsTrue(t.peak.Stands);
        Assert.GreaterOrEqual(w.Lane(t.peak.at), ThreeNumbers.PeakReach + ThreeNumbers.OffALane);
        Assert.GreaterOrEqual(t.peak.at.y, 0f);
    }

    [Test]
    public void ByACityTheSongSendsEverybodyToAndByAnotherOnlyWhenThatCannotBe()
    {
        var w = Small();
        w.cities.Add(new Vector2(-60000f, -45000f));
        w.isles.Add(Isle(7, -52000f, 2000f, 2000f));
        w.isles.Add(Isle(8, -40000f, -29000f, 2000f));
        Assert.AreEqual(1, new ThreeSites(w, false).peak.by);
        w.called[0] = 2;
        Assert.AreEqual(2, new ThreeSites(w, false).peak.by);
        w.cities[2] = new Vector2(100000f, 0f);
        w.stormy = at => Mathf.Abs(at.y) > 9000f;
        var t = new ThreeSites(w, false);
        Assert.AreEqual(ThreeEased.AnotherCity, t.peak.eased);
        Assert.AreEqual(1, t.peak.by);
    }

    [Test]
    public void OneWordMovesThePeakAndNothingElse()
    {
        var w = Small();
        w.cities.Add(new Vector2(-110000f, 10000f));
        w.called.Add(2);
        ThreeSites near = new(w, false), far = new(w, true);
        Assert.That(World.Distance(near.peak.at, World.HomeCentre), Is.InRange(ThreeNumbers.PeakNearFrom, ThreeNumbers.PeakNearTo));
        Assert.That(World.Distance(far.peak.at, World.HomeCentre), Is.InRange(ThreeNumbers.PeakFarFrom, ThreeNumbers.PeakFarTo));
        Assert.AreEqual(near.hollow.at, far.hollow.at);
        Assert.AreEqual(near.deep.at, far.deep.at);
        Assert.AreEqual("", near.Sound());
        Assert.AreEqual("", far.Sound());
    }

    [Test]
    public void LandOverTheBankLoosensTheDeepAndNoSeaAtAllLeavesItNowhere()
    {
        var w = Small();
        for (float x = 12000f; x <= 24000f; x += 5200f)
            for (float z = -7800f; z <= 7800f; z += 5200f) w.isles.Add(Isle(100 + w.isles.Count, x, z, 700f));
        Assert.AreEqual(ThreeEased.LandNearer, new ThreeSites(w, false).deep.eased);
        w.isles.Add(Isle(99, 18000f, 300f, 16000f));
        var none = new ThreeSites(w, false);
        Assert.IsFalse(none.deep.Stands);
        Assert.AreNotEqual("", none.Sound());
    }
}
