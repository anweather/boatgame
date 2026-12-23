using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The town feet's rules (TownStride) on a small made world of flat boxes: a step is climbed, a table is not, a low lintel over a stair does not stop one, an edge is walked off and fallen from, a leap stops at the ceiling, and swimming against a quay hauls one out only where it can be stood on.
public class TownStrideTests
{
    internal sealed class Boxes
    {
        public readonly List<(Vector3 lo, Vector3 hi)> all = new();

        bool Hits(Vector3 feet)
        {
            const float r = TownStride.Round;
            foreach (var (lo, hi) in all)
                if (feet.x + r > lo.x && feet.x - r < hi.x && feet.z + r > lo.z && feet.z - r < hi.z && feet.y + 1e-4f < hi.y && feet.y + TownStride.Tall > lo.y) return true;
            return false;
        }

        Vector3 Slid(Vector3 from, Vector3 by, out bool met)
        {
            const int parts = 200;
            met = false;
            for (int i = 0; i < parts; i++)
            {
                var next = from + by / parts;
                if (Hits(next)) { met = true; return from; }
                from = next;
            }
            return from;
        }

        public Vector3 Moves(Vector3 from, Vector3 by, float stepUp, out bool below, out bool above)
        {
            var flat = new Vector3(by.x, 0f, by.z);
            below = above = false;
            var at = from;
            if (flat.sqrMagnitude > 0f)
            {
                var up = Slid(at, Vector3.up * stepUp, out _);
                var over = Slid(up, flat, out _);
                at = Slid(over, Vector3.down * (up.y - at.y), out _);
            }
            at = Slid(at, Vector3.up * by.y, out bool met);
            if (by.y < 0f) below = met;
            if (by.y > 0f) above = met;
            return at;
        }
    }

    const float Dt = 1f / 60f, Pace = 3.2f;

    static Boxes Floored(params (Vector3 lo, Vector3 hi)[] more)
    {
        var b = new Boxes();
        b.all.Add((new Vector3(-10f, -1f, -10f), new Vector3(4f, 0f, 10f)));
        b.all.AddRange(more);
        return b;
    }

    static TownStride Walked(Boxes world, Vector3 from, Vector3 way, float seconds, out float highest, bool leaps = false)
    {
        var s = new TownStride(world.Moves);
        var at = from;
        float rise = 0f;
        bool air = false;
        highest = from.y;
        for (int i = 0; i < seconds / Dt; i++)
        {
            s.Steps(at, way * (Pace * Dt), rise, air, leaps && !air && i == 5, 4.4f, Dt);
            (at, rise, air) = (s.At, s.Rise, s.InAir);
            highest = Mathf.Max(highest, at.y);
        }
        return s;
    }

    static (Vector3, Vector3) Box(float x0, float x1, float y0, float y1) => (new Vector3(x0, y0, -2f), new Vector3(x1, y1, 2f));

    [Test]
    public void AStairIsClimbedAndTheEyesRiseSmoothly()
    {
        var world = Floored(Box(1f, 1.3f, 0f, 0.2f), Box(1.3f, 1.6f, 0f, 0.4f), Box(1.6f, 4f, 0f, 0.6f));
        var s = new TownStride(world.Moves);
        var at = Vector3.zero;
        float shown = 0f, most = 0f;
        for (int i = 0; i < 60; i++)
        {
            s.Steps(at, Vector3.right * (Pace * Dt), 0f, s.InAir, false, 4.4f, Dt);
            at = s.At;
            most = Mathf.Max(most, at.y + s.Lift - shown);
            shown = at.y + s.Lift;
        }
        Assert.AreEqual(0.6f, at.y, 0.02f);
        Assert.Less(most, 0.06f, "the eyes rise by less than a third of a step in a frame");
    }

    [Test]
    public void ATableIsNotClimbed()
    {
        var s = Walked(Floored(Box(1f, 2f, 0f, 0.75f)), Vector3.zero, Vector3.right, 1.5f, out float highest);
        Assert.Less(s.At.x, 1f);
        Assert.Less(highest, 0.05f);
    }

    [Test]
    public void ALowLintelOverAStepDoesNotStopOne()
    {
        var s = Walked(Floored(Box(0.5f, 1.6f, 0f, 0.2f), Box(0.9f, 4f, 1.95f, 2.2f)), Vector3.zero, Vector3.right, 1f, out _);
        Assert.Greater(s.At.x, 2f);
    }

    [Test]
    public void OnesFeetLeaveAnEdgeAndLandBelow()
    {
        var world = new Boxes();
        world.all.Add(Box(-4f, 1f, -1f, 0f));
        world.all.Add(Box(1f, 8f, -4f, -3f));
        var s = Walked(world, Vector3.zero, Vector3.right, 1.6f, out _);
        Assert.AreEqual(-3f, s.At.y, 0.05f);
        Assert.IsFalse(s.InAir);
    }

    [Test]
    public void ALeapStopsAtTheCeiling()
    {
        var s = Walked(Floored(Box(-4f, 4f, 2.2f, 2.4f)), Vector3.zero, Vector3.zero, 1.2f, out float highest, true);
        Assert.Less(highest, 2.2f - TownStride.Tall + 0.01f);
        Assert.Greater(highest, 0.3f);
        Assert.IsFalse(s.InAir);
    }

    [Test]
    public void AQuayIsHauledOntoOnlyAfterAMoment()
    {
        Assert.IsTrue(TownStride.OntoIt(new BodyNumbers(), 1.45f, 0f), "the quay's deck");
        Assert.IsFalse(TownStride.OntoIt(new BodyNumbers(), 2.6f, 0f), "too high");
        Assert.IsFalse(TownStride.OntoIt(new BodyNumbers(), -1f, 0f), "the bed");
        var s = new TownStride(new Boxes().Moves);
        int frames = 0;
        while (!s.Hauls(true, Dt)) frames++;
        Assert.AreEqual(new BodyNumbers().haulsOutAfter, frames * Dt, 0.03f);
        Assert.IsFalse(s.Hauls(false, Dt));
    }
}
