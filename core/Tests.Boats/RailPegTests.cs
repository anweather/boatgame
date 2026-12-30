using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The peg in the raft's rail (#129, -find-the-way; RailPegPlan, RailPegHeld): the rail leaves everything on her free, the peg goes in under what is looked at and stands under it from the helm, both friends and a late one see the same cut, and a save keeps it.
public class RailPegTests
{
    static readonly bool[] Either = { false, true };

    static Vector3 Look(float way, float up) => Quaternion.Euler(-up, way, 0f) * Vector3.forward;

    static IEnumerable<Vector3> OnTheRail(bool port, bool starboard)
    {
        foreach (var (a, b) in RailPegPlan.Poles(port, starboard))
            for (float t = 0f; t <= 1f; t += 0.04f) yield return Vector3.Lerp(a, b, t);
        foreach (var (foot, high) in RailPegPlan.Posts(port, starboard))
            for (float y = 0f; y <= high; y += 0.05f) yield return foot + Vector3.up * y;
        for (float t = 0f; t <= 1f; t += 0.05f)
        {
            yield return Vector3.Lerp(RailPegPlan.CordFoot, RailPegPlan.CordHook, t);
            yield return RailPegPlan.CordHook + Quaternion.Euler(0f, 0f, 20f * Mathf.Sin(t * 40f)) * Vector3.down * (RailPegPlan.CordLong * t);
        }
    }

    [Test]
    public void TheRailLeavesHerHandlesOarsTillerAndMastFree()
    {
        foreach (bool port in Either)
            foreach (bool starboard in Either)
                foreach (var line in RaftKeeps.Lines().Where(l => !l.what.EndsWith("sheet")))
                    foreach (var p in OnTheRail(port, starboard))
                        Assert.That(line.Off(p), Is.GreaterThan(RailPegPlan.Thick * 0.5f - 0.003f), $"{line.what} at {p}");
    }

    [Test]
    public void NeitherRailNorPegStandsInTheSail()
    {
        var points = OnTheRail(true, true).ToList();
        for (int cut = 1; cut <= RailPegPlan.Cuts; cut++)
            for (float k = -0.5f; k <= 0.5f; k += 0.1f) points.Add(RailPegPlan.PegAt(cut, true, true) + Vector3.up * (k * RailPegPlan.PegLong));
        foreach (float boom in RaftKeeps.Booms)
            foreach (float fill in new[] { 0f, 0.5f, 1f })
                foreach (var v in RaftKeeps.Sail(boom, fill))
                    foreach (var p in points)
                        if ((p - v).sqrMagnitude < 0.03f * 0.03f) Assert.Fail($"{p} stands in the sail braced to {boom}, {fill} full");
    }

    [Test]
    public void WhoRowsSteersOrWalksHerMiddleIsLeftFree()
    {
        foreach (var room in new[] { RaftKeeps.Rower, RaftKeeps.Helmsman, RaftKeeps.WayAft })
            foreach (var p in OnTheRail(false, false)) Assert.IsFalse(room.Holds(p), $"{p}");
    }

    [Test]
    public void TheRailIsARingOfCutsFiveCentimetresApart()
    {
        for (int cut = 1; cut <= RailPegPlan.Cuts; cut++)
        {
            float apart = (RailPegPlan.At(cut) - RailPegPlan.At(cut % RailPegPlan.Cuts + 1)).magnitude;
            Assert.That(apart, Is.InRange(0.03f, 0.055f), $"cut {cut}");
        }
        Assert.That(RailPegPlan.Cuts, Is.LessThan(256));
    }

    [Test]
    public void ThePegStandsUnderWhatIsLookedAt([Values(-1f, 1f)] float side, [Values(2f, 15f, 40f)] float up)
    {
        var eye = RaftKeeps.HelmsEye(side);
        float worst = 0f;
        for (float way = -180f; way < 180f; way += 3f)
        {
            int cut = RailPegPlan.UnderTheLook(eye, Look(way, up), Vector3.up);
            Assert.IsTrue(RailPegPlan.IsCut(cut), $"no cut at {way}");
            worst = Mathf.Max(worst, Mathf.Abs(Mathf.DeltaAngle(way, RailPegPlan.Bearing(eye, cut, Vector3.up))));
        }
        TestContext.Out.WriteLine($"from {eye.x:0.00}, {up} degrees up: {worst:0.0} degrees off at worst");
        Assert.That(worst, Is.LessThan(3.2f));
    }

    [Test]
    public void WhoeverSitsElsewhereSeesItOff()
    {
        float ahead = 0f, abeam = 0f;
        for (int cut = 1; cut <= RailPegPlan.Cuts; cut++)
        {
            float a = RailPegPlan.Bearing(RaftKeeps.HelmsEye(), cut, Vector3.up), b = RailPegPlan.Bearing(RaftKeeps.HelmsEye() + Vector3.left * 0.1f, cut, Vector3.up), off = Mathf.Abs(Mathf.DeltaAngle(a, b));
            if (Mathf.Abs(a) < 40f) ahead = Mathf.Max(ahead, off);
            else abeam = Mathf.Max(abeam, off);
        }
        TestContext.Out.WriteLine($"a head moved 0.1 m sees a peg ahead {ahead:0.0} degrees off, one elsewhere {abeam:0.0} at worst");
        Assert.That(ahead, Is.LessThan(5f));
    }

    [Test]
    public void AHeelingRaftPutsItUnderTheSameStar()
    {
        var eye = RaftKeeps.HelmsEye();
        foreach (float roll in new[] { -10f, 10f })
        {
            var turn = Quaternion.Inverse(Quaternion.Euler(4f, 0f, roll));
            int cut = RailPegPlan.UnderTheLook(eye, turn * Look(70f, 15f), turn * Vector3.up);
            var level = Quaternion.Inverse(turn) * (RailPegPlan.At(cut) - eye);
            Assert.That(Mathf.Atan2(level.x, level.z) * Mathf.Rad2Deg, Is.EqualTo(70f).Within(3f));
        }
    }

    [Test]
    public void TheHelmReachesTheWholeRailAndALookStraightUpSetsNothing()
    {
        for (int cut = 1; cut <= RailPegPlan.Cuts; cut++)
            Assert.That((RailPegPlan.At(cut) - RaftKeeps.HelmsEye()).magnitude, Is.LessThan(RailPegPlan.Within));
        Assert.AreEqual(RailPegPlan.InTheLoop, RailPegPlan.UnderTheLook(RaftKeeps.HelmsEye(), Vector3.up, Vector3.up));
    }

    [Test]
    public void TwoPlayersAndALateFriendSeeTheSameCut()
    {
        RailPegHeld runner = new(), mate = new();
        void ToTheRunner(int cut) => runner.Set(cut);
        Assert.IsFalse(mate.Ask(41, false, ToTheRunner), "a copy only asks");
        Assert.AreEqual(0, mate.Cut);
        mate.Set(runner.Told);
        Assert.AreEqual((41, 41), (runner.Cut, mate.Cut));
        var late = new RailPegHeld();
        late.Set(runner.Told);
        Assert.AreEqual(41, late.Cut, "one who comes later");
        Assert.IsTrue(runner.Ask(RailPegPlan.InTheLoop, true, null), "taken out");
        mate.Set(runner.Told);
        late.Set(runner.Told);
        Assert.AreEqual((0, 0), (mate.Cut, late.Cut));
        Assert.IsTrue(mate.Set(7) && mate.Ask(9, true, null), "the one who takes her over goes on from what he was told");
        Assert.AreEqual(9, mate.Cut);
    }

    [Test]
    public void ACutThatIsNoneIsTheLoop()
    {
        var held = new RailPegHeld();
        held.Set(5);
        held.Set(RailPegPlan.Cuts + 1);
        Assert.AreEqual(RailPegPlan.InTheLoop, held.Cut);
        Assert.AreEqual(RailPegPlan.Loop, RailPegPlan.PegAt(held.Cut, false, false));
    }

    [Test]
    public void ASaveKeepsEveryBoatsPegAndSaysNothingOfNone()
    {
        string text = RailPegPlan.Text(new[] { ("Raft", 41), ("Own raft 2", 0), ("Own raft 3", 7) });
        Assert.AreEqual((41, 0, 7), (RailPegPlan.CutOf(text, "Raft"), RailPegPlan.CutOf(text, "Own raft 2"), RailPegPlan.CutOf(text, "Own raft 3")));
        Assert.AreEqual("", RailPegPlan.Text(new[] { ("Raft", 0) }));
        foreach (string spoiled in new[] { null, "", "x Raft", "999 Raft", "-3 Raft", " Raft", "41" }) Assert.AreEqual(0, RailPegPlan.CutOf(spoiled, "Raft"));
    }

    [Test]
    public void TheRailIsLightAndEveryPartIsWhole()
    {
        var parts = RailParts.Of(true, true);
        foreach (var part in parts) Assert.That(part.size.x * part.size.y * part.size.z, Is.GreaterThan(0f));
        Assert.That(parts.Sum(p => p.Triangles), Is.LessThan(4000));
    }

    [Test]
    public void TheShellLeansWithTheLongSwellAndHardlyWithTheChop()
    {
        float Leans(float period, float tipsBy)
        {
            var cord = new SwellCord();
            float most = 0f;
            for (int i = 0; i < 4000; i++)
            {
                float t = i * 0.01f, tip = tipsBy * Mathf.Sin(2f * Mathf.PI * t / period) * Mathf.Deg2Rad;
                cord.Move(new Vector3(Mathf.Sin(tip), Mathf.Cos(tip), 0f), 0.01f);
                if (t > 10f) most = Mathf.Max(most, Vector3.Angle(cord.hangs, Vector3.down));
            }
            return most;
        }
        Assert.That(Leans(8f, 5f), Is.LessThan(0.6f), "it hangs plumb while the deck tips slowly");
        Assert.That(Leans(1.2f, 5f), Is.LessThan(6f), "and is not flung about by the chop");
        Assert.AreEqual(Quaternion.identity, new SwellCord().Turn);
    }

    [Test]
    public void OnlyTheRaftHasOneAndOnlyWhenAsked()
    {
        Assert.IsTrue(RailPegPlan.Fits(BoatDesign.Raft));
        Assert.IsFalse(RailPegPlan.Fits(BoatDesign.Canoe));
        Assert.IsFalse(RailPegPlan.Laid(BoatDesign.Raft), "off without the switch");
    }
}
