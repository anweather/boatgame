// The log raft's look as kit parts (C175, RaftParts): her logs lie within her length with their crowns at her deck, every fixed part rests on or is lashed to another, the oars and the steering oar pass between their thole pins at their pivots, and gear laid on her rests on her logs.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class RaftPartsTests
{
    static readonly RaftParts.Raft Raft = new(4f, 2.4f, 0.4f);
    const float HalfWidth = 1.2f;

    static (Vector3 min, Vector3 max) Bounds(BuiltParts.Part p)
    {
        var min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
        foreach (var c in p.Corners())
        {
            min = Vector3.Min(min, c);
            max = Vector3.Max(max, c);
        }
        return (min, max);
    }

    static bool Touch(BuiltParts.Part a, BuiltParts.Part b, float slack)
    {
        var (amin, amax) = Bounds(a);
        var (bmin, bmax) = Bounds(b);
        return amin.x <= bmax.x + slack && bmin.x <= amax.x + slack && amin.y <= bmax.y + slack && bmin.y <= amax.y + slack && amin.z <= bmax.z + slack && bmin.z <= amax.z + slack;
    }

    [Test]
    public void HerLogsLieWithinHerLengthWithTheirCrownsAtHerDeck()
    {
        Assert.That(Raft.logs, Is.EqualTo(6));
        for (int i = 0; i < Raft.logs; i++)
        {
            Assert.That(Raft.LogMiddle(i) - Raft.LogLong(i) * 0.5f, Is.GreaterThanOrEqualTo(-2f - 1e-4f));
            Assert.That(Raft.LogMiddle(i) + Raft.LogLong(i) * 0.5f, Is.LessThanOrEqualTo(2f + 1e-4f));
            Assert.That(Raft.Top(Raft.LogX(i), 0f), Is.EqualTo(0f).Within(1e-5f));
        }
        Assert.That(Raft.LogLong(2), Is.GreaterThan(Raft.LogLong(0)));
    }

    [Test]
    public void EveryFixedPartRestsOnOrIsLashedToAnother()
    {
        var all = new List<BuiltParts.Part>(RaftParts.Hull(Raft));
        all.AddRange(RaftParts.OarRest(Raft, -1, HalfWidth));
        all.AddRange(RaftParts.OarRest(Raft, 1, HalfWidth));
        all.AddRange(RaftParts.SteerRest(Raft));
        all.AddRange(RaftParts.MastPartner(Raft, 1.4f, 0.08f));
        all.AddRange(RaftParts.Seat(new Vector3(0f, 0f, -0.45f)));
        for (int i = 0; i < all.Count; i++)
        {
            bool held = false;
            for (int j = 0; j < all.Count && !held; j++) held = i != j && Touch(all[i], all[j], 0.005f);
            Assert.That(held, Is.True, $"part {i} ({all[i].kind}, {all[i].look}) at {all[i].at} touches nothing");
        }
    }

    [Test]
    public void TheOarsAndSteeringOarPassBetweenTheirPinsAtTheirPivots()
    {
        foreach (int side in new[] { -1, 1 })
        {
            var pivot = RaftParts.OarPivot(Raft, side, HalfWidth);
            var pins = RaftParts.OarRest(Raft, side, HalfWidth).FindAll(p => p.kind == BuiltParts.Kind.Post);
            Assert.That(pins.Count, Is.EqualTo(2));
            foreach (var pin in pins)
            {
                Assert.That(pin.at.x, Is.EqualTo(pivot.x).Within(1e-5f));
                Assert.That(Mathf.Abs(pin.at.z), Is.GreaterThan(RaftParts.OarThick * 0.5f + RaftParts.PinThick * 0.5f));
                var (min, max) = Bounds(pin);
                Assert.That(min.y, Is.LessThan(pivot.y - RaftParts.OarThick * 0.5f));
                Assert.That(max.y, Is.GreaterThan(pivot.y + RaftParts.OarThick * 0.5f));
            }
            var shaft = RaftParts.Oar(side, 2.7f)[0];
            var off = shaft.at - shaft.Forward * Vector3.Dot(shaft.at, shaft.Forward);
            Assert.That(off.magnitude, Is.LessThan(1e-4f), "the shaft's line runs through its pivot");
            var chock = RaftParts.OarRest(Raft, side, HalfWidth)[0];
            Assert.That(Bounds(chock).max.y, Is.EqualTo(pivot.y - RaftParts.OarThick * 0.5f).Within(1e-4f), "the shaft lies on its chock");
        }
        var steer = RaftParts.SteerPivot(Raft);
        var rest = RaftParts.SteerRest(Raft);
        Assert.That(Bounds(rest[0]).max.y, Is.EqualTo(steer.y - RaftParts.LoomThick * 0.5f).Within(1e-4f), "the loom lies on its chock");
        Assert.That(Bounds(rest[0]).min.z, Is.LessThanOrEqualTo(steer.z));
        Assert.That(Bounds(rest[0]).max.z, Is.GreaterThanOrEqualTo(steer.z));
    }

    [Test]
    public void GearLaidOnHerRestsOnHerLogs()
    {
        float between = (Raft.LogX(3) + Raft.LogX(4)) * 0.5f, round = 0.045f;
        float rest = Raft.RestAt(between, round);
        Assert.That(rest, Is.LessThan(0f), "a round thing between two logs sits lower than their crowns");
        float r = Raft.LogThick(3) * 0.5f, dx = between - Raft.LogX(3);
        float centre = rest + round;
        Assert.That(Mathf.Sqrt(dx * dx + (centre + r) * (centre + r)), Is.GreaterThanOrEqualTo(r + round - 1e-4f));
        Assert.That(Raft.Top(Raft.LogX(2), 0.1f), Is.EqualTo(0f).Within(1e-5f));
    }

    [Test]
    public void TheRowersHandsAreOnTheWoodOfTheRaftsOars([Values(-1, 1)] int side)
    {
        var along = RaftParts.OarAlong(side);
        var (inner, outer) = RaftParts.OarHeld(side, RaftParts.RaftLoom);
        Assert.That(Vector3.Cross(inner.normalized, along).magnitude, Is.LessThan(1e-4f), "the line held lies along the drawn oar");
        Assert.That(Vector3.Cross(outer.normalized, along).magnitude, Is.LessThan(1e-4f));
        float end = float.MaxValue;
        foreach (var p in RaftParts.Oar(side, 2f, RaftParts.RaftLoom))
            if (p.kind == BuiltParts.Kind.Oar) end = Mathf.Min(end, Vector3.Dot(p.at, along) - p.size.z * 0.5f);
        TestContext.Out?.WriteLine($"side {side}: the oar's inner end {end:0.00} m from its pin, the hand's line from {Vector3.Dot(inner, along):0.00} to {Vector3.Dot(outer, along):0.00} m");
        Assert.That(Vector3.Dot(inner, along), Is.InRange(end, end + 0.1f), "it begins at the oar's own end, not past it");
        Assert.That(Vector3.Dot(outer, along), Is.LessThan(-0.1f), "and stops short of the pin");
        Assert.That(inner.magnitude, Is.InRange(0.7f, 0.9f), "the loom reaches in to a rower at the raft's middle");
    }
}
