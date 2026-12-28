// Hold the rope as it is seen (-hold-the-rope, brief 389): the shipped people of the Tied read, and a whole round played by the rule with the bodies, the rope's lines and what is felt laid at every step: nothing of her is thrown about from one frame to the next, her hands are where they should be as she offers, fishes and hangs, the rope goes through the hands that hold it and never through the boards, and no longer than there is rope; the children run with the water and end on the street; the nets fill seconds before the wind is here; in the second and a half of the fall the hands come back before they are torn out.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RopeFolkTests
{
    const float Dt = 1f / 30f;

    static string Root
    {
        get
        {
            var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (!File.Exists(Path.Combine(at.FullName, "core/Boat.Core.sln"))) at = at.Parent;
            return at.FullName;
        }
    }

    static string Folder => Path.Combine(Root, "unity/Assets/Resources/PeakFolk");

    static readonly Lazy<(PeopleRows rows, PersonActing acting, Dictionary<string, PersonFrame> frames)> shipped = new(() =>
    {
        var moves = new PersonMoves();
        foreach (string f in Directory.GetFiles(Path.Combine(Root, "unity/Assets/Boat/People/Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        return (new PeopleRows(File.ReadAllText(Path.Combine(Folder, "people.txt")), ""), new PersonActing(moves), PersonFrame.Read(File.ReadAllText(Path.Combine(Folder, "bodies.txt"))));
    });

    sealed class Shown
    {
        public readonly RopeKeeping k = new(0);
        public readonly RopeFolk folk = new(shipped.Value.rows, shipped.Value.frames, shipped.Value.acting);
        public readonly RopeLines lines = new();
        public readonly RopeFelt felt = new();
        public RopeOne me = new() { who = 0, aside = 0.2f, back = 1.4f, yaw = Mathf.PI };
        public bool letsGo, sits, holds = true;
        public float clock;
        public readonly List<string> said = new();
        bool easing;
        int tugs;

        public RopeRound R => k.round;

        public (Vector3 on, Vector3 along)? Hand(int who, int hand)
        {
            if (who != 0 || !k.Holds(0)) return null;
            var h = R.Holder(0);
            return RopeLines.Grip(RopeGround.Town(me.aside, 0f, me.back), sits, felt.leans, hand, hand == 0 ? h.left : h.right, RopeLines.Toward(k, folk, null), felt.reach);
        }

        public void Step()
        {
            clock += Dt;
            bool open = !holds || R.stage is RopeStage.Thread or RopeStage.Done || letsGo && R.stage >= RopeStage.Slips && R.drop > 0f, right = true;
            if (R.stage is RopeStage.Goes or RopeStage.Leans)
            {
                if (R.word == 2 && R.tugs >= tugs + 2) (easing, tugs) = (true, R.tugs);
                else if (R.word == 1) tugs = R.tugs;
                if (R.Slack > 0.9f) easing = false;
                right = !easing;
            }
            else (easing, tugs) = (false, R.tugs);
            sits = R.stage is RopeStage.Slips or RopeStage.Hangs or RopeStage.Climbs && !open;
            var by = k.Walks(me, Vector2.zero, sits, Dt, out bool leans);
            me.back = Mathf.Max(0.4f, me.back + by.y * Dt);
            k.Hand(0, open ? RopeHands.None : RopeHands.Left | (right ? RopeHands.Right : 0) | (leans ? RopeHands.Leans : 0) | (sits ? RopeHands.Sits : 0));
            k.Step(Dt, 0, 12f, new[] { me });
            folk.Step(Dt, k, new[] { me });
            if (folk.says != null) said.Add(folk.says);
            felt.Step(Dt, k, 0, sits);
            lines.Lay(Dt, k, folk, null, false, Hand);
        }

        public void Until(Func<bool> then, Action each = null)
        {
            for (float from = clock; !then();)
            {
                Step();
                each?.Invoke();
                Assert.Less(clock - from, 420f, R.stage.ToString());
            }
        }
    }

    [Test]
    public void EverybodyHasTheirShapesFarAndNear()
    {
        var folk = new Shown().folk;
        foreach (var p in folk.people)
        {
            Assert.IsTrue(File.Exists(Path.Combine(Folder, p.row.model + ".bytes")), p.row.model);
            var shape = new PersonShape(p.row.model, File.ReadAllBytes(Path.Combine(Folder, "near-" + p.row.model + ".bytes")));
            foreach (string face in new[] { "Blink", "Smile", "Stern", "SayAh", "LookLeft" }) Assert.IsTrue(shape.shapes.ContainsKey(face), $"{p.row.model} has no {face}");
        }
        foreach (var a in RopeFolk.Every()) Assert.IsNotNull(a);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void NothingIsThrownAboutFromFrameToFrame(bool letsGo)
    {
        var s = new Shown { letsGo = letsGo };
        s.Until(() => s.R.stage == RopeStage.Offers);
        Vector3 waist = s.folk.her.Waist(), left = s.folk.her.Palm(0), right = s.folk.her.Palm(1);
        var worst = new Dictionary<RopeStage, float>();
        s.Until(() => letsGo ? s.R.stage == RopeStage.Sits && s.R.since > 3f : s.R.stage == RopeStage.Done && s.R.since > 60f, () =>
        {
            var b = s.folk.her;
            float most = Mathf.Max((b.Waist() - waist).magnitude, Mathf.Max((b.Palm(0) - left).magnitude, (b.Palm(1) - right).magnitude)) / Dt;
            worst[s.R.stage] = Mathf.Max(worst.TryGetValue(s.R.stage, out float w) ? w : 0f, most);
            (waist, left, right) = (b.Waist(), b.Palm(0), b.Palm(1));
        });
        foreach (var (stage, most) in worst)
        {
            TestContext.Out?.WriteLine($"{stage}: {most:0.0} m/s");
            Assert.Less(most, stage is RopeStage.Slips or RopeStage.Hangs or RopeStage.Caught ? 13f : 9f, stage.ToString());
        }
    }

    [Test]
    public void SheIsOnTheBoardsOnTheBeamUnderItAndAtTheEndOfTheStreet()
    {
        var s = new Shown { holds = false };
        s.Until(() => s.R.stage == RopeStage.Offers && s.R.since > 1f);
        Assert.AreEqual(RopeGround.Edge.y, s.folk.now[0].at.y, 0.02f);
        var palm = s.folk.her.Palm(1);
        Assert.AreEqual(1.12f, palm.y - RopeGround.Edge.y, 0.2f, "the end is held out");
        Assert.Less((s.lines.lines.Take(s.lines.Used).SelectMany(l => l.at).Min(p => (p - palm).magnitude)), 0.05f, "the rope is in her hand");
        s.holds = true;
        s.Until(() => s.R.stage == RopeStage.Leans && s.R.lean > 0.1f);
        Assert.AreEqual(PeakHanging.RopeBeamTop, s.folk.now[0].at.y, 0.03f);
        Assert.Greater(s.folk.now[0].at.y + 1.2f, 0f);
        Assert.IsNotNull(s.folk.pole);
        Assert.Less(s.folk.her.Waist().z, s.folk.now[0].at.z - 0.03f, "she leans out");
        s.Until(() => s.R.stage == RopeStage.Hangs && s.R.since > 1.5f);
        Assert.Less(s.folk.her.Waist().y, PeakHanging.RopeBeamTop, "she hangs under the beam");
        for (int side = 0; side < 2; side++) Assert.Less(s.lines.lines.Take(s.lines.Used).SelectMany(l => l.at.Zip(l.at.Skip(1), (a, b) => Off(s.folk.her.Palm(side), a, b))).Min(), 0.09f, "her hands are on the rope she hangs by");
        s.Until(() => s.R.stage == RopeStage.Done && s.R.since > 60f);
        var end = s.folk.now[0].at;
        Assert.AreEqual(RopeGround.Home[^1].x, end.x, 0.1f);
        Assert.AreEqual(7.4f, end.y, 0.05f);
        for (int i = 1; i <= RopeFolk.Kids; i++)
        {
            var at = s.folk.now[i].at;
            Assert.Greater(at.x, 146f, "the children ran with the water");
            Assert.AreEqual(4.04f, at.y, 0.06f);
        }
        CollectionAssert.AreEqual(new[] { RopeFolk.First }, s.said);
    }

    static float Off(Vector3 p, Vector3 a, Vector3 b)
    {
        var d = b - a;
        float u = d.sqrMagnitude < 1e-9f ? 0f : Mathf.Clamp01(Vector3.Dot(p - a, d) / d.sqrMagnitude);
        return (p - a - d * u).magnitude;
    }

    [Test]
    public void TheRopeIsInTheHandsOverTheBoardsAndNoLongerThanItIs()
    {
        var s = new Shown();
        s.Until(() => s.R.stage == RopeStage.Looks);
        s.Until(() => s.R.stage == RopeStage.Thread, () =>
        {
            if (!s.k.Holds(0) || s.R.stage == RopeStage.Thread) return;
            var main = s.lines.lines.Take(s.lines.Used).First(l => l.look == CityLooks.Rope && l.round == RopeLines.Rope && s.Hand(0, 0) is { } g && l.at.Any(p => (p - g.on).magnitude < 1e-3f));
            float laid = main.at.Zip(main.at.Skip(1), (a, b) => (a - b).magnitude).Sum();
            Assert.Less(laid, HeldRope.Whole + 3f);
            foreach (var p in main.at)
            {
                Assert.IsFalse(float.IsNaN(p.x + p.y + p.z));
                if (p.z > RopeGround.Edge.z && s.R.drop <= 0.15f) Assert.Greater(p.y, RopeGround.Edge.y, $"{s.R.stage}: under the boards at {p}");
            }
        });
    }

    [Test]
    public void TheHandsAreWithinReachOfTheirShoulders()
    {
        foreach (bool sits in new[] { false, true })
            foreach (float reach in new[] { -0.14f, 0f, RopeFelt.Drawn, RopeFelt.Most })
                for (int hand = 0; hand < 2; hand++)
                {
                    var feet = RopeGround.Town(0f, 0f, 1.2f);
                    var (on, along) = RopeLines.Grip(feet, sits, 1f, hand, true, RopeGround.Bend(new RopeKeeping(0)), reach);
                    var shoulder = feet + new Vector3(hand == 0 ? 0.18f : -0.18f, sits ? 0.6f : 1.36f, 0.24f - RopeFelt.HandsLead * Mathf.Max(0f, reach));
                    Assert.Less((on - shoulder).magnitude, 0.7f, $"hand {hand}, reach {reach}, sits {sits}");
                    Assert.AreEqual(1f, along.magnitude, 1e-3f);
                }
    }

    [Test]
    public void TheFallIsFeltInTheArms()
    {
        var s = new Shown();
        s.Until(() => s.R.stage == RopeStage.Slips);
        bool creaked = false;
        float before = s.felt.reach, least = 9f, most = -9f, leastAt = 0f, mostAt = 0f, snaps = -1f;
        s.Until(() => s.R.stage == RopeStage.Hangs, () =>
        {
            foreach (var c in s.felt.cues)
            {
                if (c.what == RopeHeard.Creaks) creaked = true;
                if (c.what == RopeHeard.Snaps) snaps = s.clock;
            }
            if (s.R.drop <= 0f) return;
            if (s.felt.reach < least) (least, leastAt) = (s.felt.reach, s.clock);
            if (s.felt.reach > most) (most, mostAt) = (s.felt.reach, s.clock);
        });
        TestContext.Out?.WriteLine($"before {before:0.00}, least {least:0.00}, most {most:0.00}, {mostAt - leastAt:0.00} s between, snaps {snaps - leastAt:0.00} s after");
        Assert.IsTrue(creaked || s.R.creaks == 1);
        Assert.Less(least, before - 0.05f, "she weighs nothing as she falls, and the hands come back");
        Assert.Greater(most, 0.22f, "then they are torn out");
        Assert.Greater(snaps, 0f);
        Assert.Less(leastAt, mostAt);
        Assert.Less(mostAt - snaps, 0.4f);
    }

    [Test]
    public void TheNetsFillAndTheKiteDropsSecondsBeforeItIsHere()
    {
        var g = new RidgeGust();
        g.Begin();
        List<Vector3> rest = new(), now = new();
        RopeShapes.Nets(rest, new RidgeGust(), 0f);
        float nets = -1f, kite = -1f, here = -1f, high = RopeShapes.KiteAt(new RidgeGust(), 0f).y;
        for (float t = 0f; t < 14f; t += Dt)
        {
            g.Step(Dt);
            RopeShapes.Nets(now, g, 0f);
            Assert.AreEqual(rest.Count, now.Count);
            if (nets < 0f && Enumerable.Range(0, now.Count).Max(i => (now[i] - rest[i]).magnitude) > 0.8f) nets = t;
            if (kite < 0f && RopeShapes.KiteAt(g, 0f).y < high - 5f) kite = t;
            if (here < 0f && g.Here > 0.5f) here = t;
        }
        TestContext.Out?.WriteLine($"nets {nets:0.0}, kite {kite:0.0}, here {here:0.0} s");
        Assert.Greater(here - nets, 3.5f);
        Assert.Greater(here - kite, 2.5f);
        Assert.AreEqual(rest.Count, RopeShapes.NetsAtRest().vertices.Count);
    }
}
