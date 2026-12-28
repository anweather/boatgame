using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Going up and down a ladder with no button (LadderWalk): walked into it is climbed and left at the head on to the floor there, walked off at the head it is gone down, looking down turns forward to down, one full hand slows and two forbid, a jump or a second load lets go; and every ladder of the ship is climbed by the same rules.
public class LadderWalkTests
{
    const float Dt = 1f / 60f;
    static readonly ClimbLine House = new(new Vector3(0f, 0f, 1f), new Vector3(0f, 3f, 1.6f), Vector3.forward, 0.6f, new Vector3(0f, 0f, 0.4f), new Vector3(0f, 3f, 2.1f));

    static LadderWalk Taken(ClimbLine l, Vector3 from, Vector3 way, int full = 0)
    {
        var w = new LadderWalk();
        var feet = from;
        for (int i = 0; i < 120 && !w.Takes(new[] { l }, feet, way * (1.4f * Dt), full, Dt); i++) feet += way * (1.4f * Dt);
        return w;
    }

    static LadderWalk.Left Until(LadderWalk w, float forward, float pitch, int full, out float seconds)
    {
        seconds = 0f;
        for (var how = LadderWalk.Left.No; ; seconds += Dt)
        {
            how = w.Climbs(forward, pitch, full, false, Dt);
            if (how != LadderWalk.Left.No) return how;
            Assert.Less(seconds, 120f);
        }
    }

    [Test]
    public void WalkedIntoItIsClimbedAndLeftOnTheFloorAtItsHead()
    {
        var w = Taken(House, House.before, Vector3.forward);
        Assert.IsTrue(w.Climbing);
        Assert.AreEqual(LadderWalk.Left.AtHead, Until(w, 1f, 0f, 0, out float empty));
        Assert.AreEqual(House.past, w.Onto(LadderWalk.Left.AtHead));
        Assert.AreEqual(LadderWalk.Left.AtHead, Until(Taken(House, House.before, Vector3.forward, 1), 1f, 0f, 1, out float laden));
        Assert.Greater(laden, empty * 1.3f);
    }

    [Test]
    public void WalkedOffAtItsHeadItIsGoneDownLookingDownOrWalkingBack()
    {
        foreach (var (forward, pitch) in new[] { (1f, 0f), (1f, 60f), (-1f, 0f) })
        {
            var w = Taken(House, House.past, Vector3.back);
            Assert.IsTrue(w.Climbing);
            Assert.AreEqual(House.Length, w.At, 1e-3f);
            Assert.AreEqual(LadderWalk.Left.AtFoot, Until(w, forward, pitch, 0, out _));
            Assert.AreEqual(House.before, w.Onto(LadderWalk.Left.AtFoot));
        }
    }

    [Test]
    public void WhereNobodyCanStandAtItsHeadOneStaysOnItsRungsUntilOneGoesDown()
    {
        var shelf = new ClimbLine(House.foot, House.head, House.faces, House.wide, House.before, House.head);
        var w = Taken(shelf, shelf.before, Vector3.forward);
        for (int i = 0; i < 600; i++) Assert.AreEqual(LadderWalk.Left.No, w.Climbs(1f, 0f, 0, false, Dt));
        Assert.AreEqual(shelf.FeetAt(shelf.Length), w.Onto(LadderWalk.Left.No));
        Assert.AreEqual(LadderWalk.Left.AtFoot, Until(w, -1f, 0f, 0, out _));
        Assert.AreEqual(shelf.before, w.Onto(LadderWalk.Left.AtFoot));
    }

    [Test]
    public void StoppedOnTheWayDownForwardIsUpAgain()
    {
        var w = Taken(House, House.past, Vector3.back);
        for (int i = 0; i < 60; i++) w.Climbs(1f, 0f, 0, false, Dt);
        Assert.Less(w.At, House.Length - 0.5f);
        w.Climbs(0f, 0f, 0, false, Dt);
        Assert.AreEqual(LadderWalk.Left.AtHead, Until(w, 1f, 0f, 0, out _));
    }

    [Test]
    public void ItIsNotTakenWalkingPastOrAwayOrWithBothHandsFull()
    {
        Assert.IsFalse(Taken(House, House.before, Vector3.right).Climbing);
        Assert.IsFalse(Taken(House, House.before, Vector3.back).Climbing);
        Assert.IsFalse(Taken(House, House.before, Vector3.forward, 2).Climbing);
    }

    [Test]
    public void AJumpOrASecondLoadLetsGoWhereOneHangs()
    {
        foreach (bool jumps in new[] { true, false })
        {
            var w = Taken(House, House.before, Vector3.forward);
            for (int i = 0; i < 90; i++) w.Climbs(1f, 0f, 0, false, Dt);
            var hung = w.Feet;
            Assert.AreEqual(LadderWalk.Left.LetGo, w.Climbs(0f, 0f, jumps ? 0 : 2, jumps, Dt));
            Assert.IsFalse(w.Climbing);
            Assert.AreEqual(hung, w.Onto(LadderWalk.Left.LetGo));
            Assert.Greater(hung.y, 1f);
            Assert.IsFalse(w.Takes(new[] { House }, hung, Vector3.forward, 0, Dt), "not taken again in the same breath");
        }
    }

    [Test]
    public void StandingStillOnItOneStays()
    {
        var w = Taken(House, House.before, Vector3.forward);
        for (int i = 0; i < 60; i++) w.Climbs(1f, 0f, 0, false, Dt);
        float at = w.At;
        for (int i = 0; i < 600; i++) Assert.AreEqual(LadderWalk.Left.No, w.Climbs(0f, 70f, 1, false, Dt));
        Assert.AreEqual(at, w.At);
    }

    [Test]
    public void EveryLadderOfTheShipIsClimbedByTheSameRules()
    {
        Assert.Greater(ShipClimb.Count, 0);
        foreach (int i in Enumerable.Range(0, ShipClimb.Count))
        {
            var l = ShipClimb.Line(i);
            var way = l.faces;
            var w = Taken(l, new Vector3(l.foot.x, l.foot.y, l.foot.z) - way * 0.5f, way);
            Assert.IsTrue(w.Climbing, $"ladder {i}");
            Assert.AreEqual(LadderWalk.Left.AtHead, Until(w, 1f, 0f, 1, out _), $"ladder {i}");
            Assert.AreEqual(ShipClimb.ToTheNest(i) ? ShipClimb.StepOffAtHead(i) : ShipClimb.FeetAt(i, ShipClimb.Top(i)), w.Onto(LadderWalk.Left.AtHead));
        }
    }

    static readonly ClimbLine Gap = ClimbLine.Over(new Vector3(0f, 12.05f, 0f), new Vector3(0f, 9.05f, 40f), 0.11f, new Vector3(0f, 10f, 0f), new Vector3(0f, 7f, 40f));

    [Test]
    public void ARopeOverAGapIsGoneHandOverHandFromEitherEnd()
    {
        foreach (bool back in new[] { false, true })
        {
            var w = Taken(Gap, back ? Gap.past : Gap.before, back ? Vector3.back : Vector3.forward);
            Assert.IsTrue(w.Climbing);
            Assert.Greater(Vector3.Dot(w.Faces, back ? Vector3.back : Vector3.forward), 0.99f);
            Assert.AreEqual(back ? LadderWalk.Left.AtFoot : LadderWalk.Left.AtHead, Until(w, 1f, 50f, 0, out float seconds), "looking down does not turn one round");
            Assert.Greater(seconds, 30f);
        }
        var half = Taken(Gap, Gap.before, Vector3.forward);
        for (int k = 0; k < 600; k++) half.Climbs(1f, 0f, 0, false, Dt);
        Assert.Less(Gap.FeetAt(half.At).y, Mathf.Lerp(10f, 7f, half.At / Gap.Length) - 1f, "it does not sag");
        Assert.AreEqual(LadderWalk.Left.LetGo, half.Climbs(1f, 0f, 1, false, Dt), "with a thing in one hand");
    }

    [Test]
    public void ARopeOverAGapIsNotTakenWithAHandFullNorByWalkingPast()
    {
        Assert.IsFalse(Taken(Gap, Gap.before, Vector3.forward, 1).Climbing);
        Assert.IsFalse(Taken(Gap, Gap.before, Vector3.right).Climbing);
    }
}
