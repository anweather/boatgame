// A stone that drags says so and one that holds says nothing (#1697): the raft at her stone in five metres, in a sea it holds in and in one it does not; within half a minute of the first slip the scrape is heard and she counts as adrift, her marks ashore have come out of line, her bow swings; and a stone laid, let go, hauled up or carried off to somewhere else says nothing.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class AnchorDragsTests
{
    const float Dt = CoreBody.PhysicsStep;

    sealed class Lay
    {
        public float slippedAt = -1f, heardAt = -1f, adriftAt = -1f, stoneWent, scrape, bowMost, bowLeast, marksOut = -1f;
        public int jerks;
    }

    static Lay AtHerStone(float strength, float minutes)
    {
        var w = SeaWeather.OfWind(strength);
        w.windToward = new Vector2(0f, 1f);
        w.swellToward = new Vector2(0f, 1f);
        w.swellHeight = strength > 3f ? 1.2f : 0f;
        var waves = new SeaWaves();
        waves.Build(1, w);
        var sea = new OpenSea(waves);
        var boat = new CoreBoat(BoatDesign.Raft, sea, Vector3.zero, 180f) { wind = w.Wind, bedAt = _ => -5f };
        boat.step.SetAll(0f);
        boat.step.Anchor.cleat = new Vector3(0f, 0.32f, BoatDesign.Raft.AnchorPostForward);
        boat.LayOnSea();
        var stone = new Vector3(0f, -4.85f, -12f);
        boat.step.Anchor.Restore(stone, 14f, true);
        var sign = new AnchorSign();
        var lay = new Lay { bowMost = float.MinValue, bowLeast = float.MaxValue };
        Vector2 near = new(-60f, 0f), far = new(-400f, 0f);
        bool taut = false;
        for (float t = 0f; t < minutes * 60f; t += Dt)
        {
            boat.Tick();
            var a = boat.step.Anchor;
            sign.Step(a.Stone, a.OnBed && a.Out > 0f, Dt);
            if (a.Dragging && lay.slippedAt < 0f) lay.slippedAt = t;
            if (lay.heardAt < 0f && sign.Scrape > 0.5f) lay.heardAt = t;
            if (lay.adriftAt < 0f && sign.Adrift) lay.adriftAt = t;
            lay.scrape = Mathf.Max(lay.scrape, sign.Scrape);
            if (a.Pull > 0f != taut)
            {
                taut = !taut;
                if (taut) lay.jerks++;
            }
            var at = new Vector2(boat.body.position.x, boat.body.position.z);
            if (lay.marksOut < 0f && Vector2.Angle(near - at, far - at) > 10f + Vector2.Angle(near - new Vector2(0f, 2f), far - new Vector2(0f, 2f))) lay.marksOut = t;
            if (t > 20f)
            {
                float bow = Mathf.DeltaAngle(180f, Mathf.Atan2(boat.body.Forward.x, boat.body.Forward.z) * Mathf.Rad2Deg);
                lay.bowMost = Mathf.Max(lay.bowMost, bow);
                lay.bowLeast = Mathf.Min(lay.bowLeast, bow);
            }
        }
        lay.stoneWent = (boat.step.Anchor.Stone - stone).magnitude;
        TestContext.Out?.WriteLine($"wind level {strength}: the sea {waves.SignificantHeight:0.0} m; the stone went {lay.stoneWent:0.0} m, first slip {lay.slippedAt:0} s, heard {lay.heardAt:0} s, adrift {lay.adriftAt:0} s, marks 10 degrees out {lay.marksOut:0} s, the line taut {lay.jerks} times, the bow from {lay.bowLeast:0} to {lay.bowMost:0} degrees off the wind");
        return lay;
    }

    [Test]
    public void AStoneThatHoldsSaysNothing()
    {
        var lay = AtHerStone(2f, 5f);
        Assert.AreEqual(0f, lay.stoneWent, 1e-3f);
        Assert.AreEqual((0f, -1f, -1f), (lay.scrape, lay.heardAt, lay.adriftAt));
        Assert.Less(lay.marksOut, 0f, "her marks stay in line");
    }

    [Test]
    public void AStoneThatDragsIsHeardAndSeenWithinHalfAMinute()
    {
        var lay = AtHerStone(5f, 5f);
        Assert.Greater(lay.stoneWent, 5f);
        Assert.GreaterOrEqual(lay.slippedAt, 0f);
        Assert.That(lay.heardAt - lay.slippedAt, Is.InRange(0f, 30f), "below, by ear");
        Assert.That(lay.adriftAt - lay.slippedAt, Is.InRange(0f, 30f), "nobody hurries or sleeps on");
        Assert.That(lay.marksOut, Is.GreaterThan(0f), "on deck, by two marks ashore too");
    }

    [Test]
    public void OnlyAStoneSlidingOnTheBedSpeaks()
    {
        var sign = new AnchorSign();
        for (int i = 0; i < 100; i++) sign.Step(new Vector3(i * 0.1f, -3f, 0f), false, 0.02f);
        Assert.AreEqual(0f, sign.Scrape, "hanging, let go or hauled up");
        for (int i = 0; i < 100; i++) sign.Step(new Vector3(10f, -5f, 0f), true, 0.02f);
        Assert.AreEqual((0f, 0f, false), (sign.Scrape, sign.Gone, sign.Adrift), "lying");
        sign.Step(new Vector3(300f, -5f, 40f), true, 0.02f);
        Assert.AreEqual((0f, 0f), (sign.Scrape, sign.Gone), "laid somewhere else, a load or a jump");
        for (int i = 1; i <= 100; i++) sign.Step(new Vector3(300f + i * 0.02f, -5f, 40f), true, 0.02f);
        Assert.IsTrue(sign.Adrift);
        Assert.AreEqual(1f, sign.Scrape, 0.01f);
        Assert.AreNotEqual(0f, sign.Shiver(0.5f, 0.03f));
        Assert.AreEqual(0f, sign.Shiver(0f, 0.03f), "fast at the post");
        for (int i = 0; i < 400; i++) sign.Step(new Vector3(302f, -5f, 40f), true, 0.02f);
        Assert.AreEqual(0f, sign.Scrape, "quiet again once it holds");
    }

    [Test]
    public void AFriendsCopyToldNowAndThenHearsItToo()
    {
        var sign = new AnchorSign();
        float x = 0f;
        for (int i = 0; i < 1000; i++)
        {
            if (i % 6 == 0) x += 0.3f * 0.1f;
            sign.Step(new Vector3(x, -5f, 0f), true, 1f / 60f);
        }
        Assert.Greater(sign.Scrape, 0.5f);
        Assert.IsTrue(sign.Adrift);
    }
}
