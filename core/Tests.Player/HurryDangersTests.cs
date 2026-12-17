// A hurried passage eases to plain time before the sea's dangers it cannot see as land (B496): a boat hurried at eight times toward a drifting berg, the ice wall or a whirlpool is back at plain time before it strikes the ice or comes into the whirlpool's pull, at a slow, a fair and a fast pace, the look ahead the land's (Hurry.Ahead).
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class HurryDangersTests
{
    internal const int Seed = 1;
    internal const double WorldNow = 1000.0;
    const float RealStep = 1f / 60f, Run = 2000f;

    internal static float NoLand(Vector2 at) => -100f;

    internal static (Hurry.Why why, bool plainFirst) Hurried(Vector2 at, Vector2 heading, float speed, Func<HurryDangers, Vector2, bool> reached, Vector2? lookOnceAt = null)
    {
        var hurry = new Hurry();
        var dangers = new HurryDangers();
        heading.Normalize();
        if (lookOnceAt.HasValue) dangers.Look(Seed, lookOnceAt.Value, Hurry.Ahead(speed), WorldNow);
        for (int back = 0; back < 400; back++)
        {
            if (!lookOnceAt.HasValue) dangers.Look(Seed, at, Hurry.Ahead(speed), WorldNow);
            if (dangers.At(at, NoLand) == Hurry.Why.None && dangers.Ahead(NoLand, at, heading, speed) == Hurry.Why.None) break;
            at -= heading * 50f;
        }
        for (int i = 0; i < 1200 && hurry.Times < Hurry.OpenSea; i++) hurry.Step(1, 1, 1, Hurry.Why.None, RealStep, Hurry.OpenSea);
        Assert.AreEqual(Hurry.OpenSea, hurry.Times, 1e-3f, "the hurry reaches its top on open sea first");
        var first = Hurry.Why.None;
        float looked = float.PositiveInfinity;
        for (int i = 0; i < 60 * 600; i++)
        {
            if (looked >= 1f && !lookOnceAt.HasValue)
            {
                dangers.Look(Seed, at, Hurry.Ahead(speed), WorldNow);
                looked = 0f;
            }
            var why = dangers.Ahead(NoLand, at, heading, speed);
            if (first == Hurry.Why.None) first = why;
            hurry.Step(1, 1, 1, why, RealStep, Hurry.OpenSea);
            if (hurry.Times <= 1f) return (first, true);
            float game = hurry.Times * RealStep;
            looked += game;
            at += heading * speed * game;
            if (reached(dangers, at)) return (first, false);
        }
        Assert.Fail("the run never met the danger");
        return (first, false);
    }

    static bool OnIce(HurryDangers dangers, Vector2 at)
    {
        foreach (var p in dangers.Ice)
            if (World.Distance(at, new Vector2(p.x, p.z)) <= p.size * 0.5f) return true;
        return false;
    }

    [TestCase(2.5f)]
    [TestCase(4.6f)]
    [TestCase(9f)]
    public void HurriedAtADriftingBergItIsBackAtPlainTimeBeforeTheIce(float speed)
    {
        var look = new HurryDangers();
        look.Look(Seed, new Vector2(0f, IceWall.Line - 5000f), 2500f, WorldNow);
        var bergs = look.Ice.FindAll(p => p.kind == IceDrift.Kind.Berg);
        Assert.Greater(bergs.Count, 2, "bergs drift within 5 km of the wall");
        for (int k = 0; k < Mathf.Min(6, bergs.Count); k++)
        {
            var berg = new Vector2(bergs[k].x, bergs[k].z);
            var start = berg - Vector2.up * (Hurry.Ahead(speed) + Run);
            var (why, plain) = Hurried(start, Vector2.up, speed, OnIce);
            Assert.IsTrue(plain, $"hurried at the berg at ({berg.x:0}, {berg.y:0}) it struck ice at speed");
            Assert.AreEqual(Hurry.Why.Ice, why);
        }
    }

    [TestCase(2.5f)]
    [TestCase(4.6f)]
    [TestCase(9f)]
    public void HurriedAtTheIceWallItIsBackAtPlainTimeBeforeTheFace(float speed)
    {
        for (int k = 0; k < 12; k++)
        {
            float x = k * 731f;
            var start = new Vector2(x, IceWall.FaceZ(Seed, x) - Hurry.Ahead(speed) - Run);
            var (why, plain) = Hurried(start, Vector2.up, speed, (d, at) => IceWall.Off(Seed, at) <= 0f || OnIce(d, at));
            Assert.IsTrue(plain, $"hurried north at x {x:0} it struck the ice at speed");
            Assert.That(why, Is.EqualTo(Hurry.Why.Wall).Or.EqualTo(Hurry.Why.Ice));
        }
    }

    [TestCase(2.5f)]
    [TestCase(4.6f)]
    [TestCase(9f)]
    public void HurriedAtTheIceWallWithNoDriftingIceOnTheWayTheWallAloneStopsIt(float speed)
    {
        for (int k = 0; k < 6; k++)
        {
            float x = k * 1931f;
            var start = new Vector2(x, IceWall.FaceZ(Seed, x) - Hurry.Ahead(speed) - Run);
            var (why, plain) = Hurried(start, Vector2.up, speed, (d, at) => IceWall.Off(Seed, at) <= 0f, new Vector2(x, IceWall.Line - 40000f));
            Assert.IsTrue(plain, $"hurried north at x {x:0} it met the wall at speed");
            Assert.AreEqual(Hurry.Why.Wall, why);
        }
    }

    [TestCase(2.5f)]
    [TestCase(4.6f)]
    [TestCase(9f)]
    public void HurriedAtAWhirlpoolItIsBackAtPlainTimeBeforeItsPull(float speed)
    {
        var pools = new List<Whirlpool>();
        for (int j = -6; j <= 6 && pools.Count < 5; j++)
            for (int i = -6; i <= 6 && pools.Count < 5; i++)
                Whirlpools.For(Seed, i, j, pools);
        Assert.Greater(pools.Count, 0, "the seed has whirlpools");
        foreach (var pool in pools)
        {
            var from = new Vector2(0.6f, -0.8f);
            var start = pool.centre - from * (Whirlpool.Reach + Hurry.Ahead(speed) + Run);
            var (why, plain) = Hurried(start, from, speed, (d, at) => World.Distance(at, pool.centre) <= Whirlpool.Reach);
            Assert.IsTrue(plain, $"hurried at the whirlpool at ({pool.centre.x:0}, {pool.centre.y:0}) it came into its pull at speed");
            Assert.AreEqual(Hurry.Why.Whirlpool, why);
        }
    }

    [Test]
    public void LandAheadIsStillLandAhead()
    {
        var dangers = new HurryDangers();
        dangers.Look(Seed, Vector2.zero, Hurry.Ahead(4f), WorldNow);
        Func<Vector2, float> shoreAt100 = p => p.x > 100f ? 1f : -50f;
        Assert.AreEqual(Hurry.Why.Land, dangers.Ahead(shoreAt100, Vector2.zero, Vector2.right, 4f));
        Assert.AreEqual(Hurry.LandAhead(shoreAt100, Vector2.zero, Vector2.right, 4f), true);
    }

    [Test]
    public void ALookAlongTheWayAheadKeepsFewerPiecesAndFindsTheSameDanger()
    {
        int checkedPlaces = 0, sameIce = 0;
        foreach (float x in new[] { -3000f, -800f, 0f, 1500f, 4200f })
            foreach (float off in new[] { 600f, 1500f, 2400f })
                foreach (float turn in new[] { 0f, 35f, -50f, 90f })
                {
                    var at = new Vector2(x, 0f);
                    at.y = at.y + IceWall.Off(Seed, at) - off;
                    float r = (90f - turn) * Mathf.Deg2Rad;
                    var heading = new Vector2(Mathf.Cos(r), Mathf.Sin(r));
                    float speed = 4f;
                    var all = new HurryDangers();
                    all.Look(Seed, at, Hurry.Ahead(speed), WorldNow);
                    var along = new HurryDangers();
                    along.Look(Seed, at, heading, Hurry.Ahead(speed), WorldNow);
                    Assert.LessOrEqual(along.Ice.Count, all.Ice.Count);
                    var want = all.Ahead(NoLand, at, heading, speed);
                    Assert.AreEqual(want, along.Ahead(NoLand, at, heading, speed), $"at ({at.x:0}, {at.y:0}) heading {turn} degrees off north");
                    checkedPlaces++;
                    if (want == Hurry.Why.Ice) sameIce++;
                    if (all.Ice.Count > 40) Assert.Less(along.Ice.Count, all.Ice.Count * 0.6f, $"the look along the way keeps fewer of {all.Ice.Count} pieces");
                }
        Assert.Greater(sameIce, 3, "some of the ways ahead meet ice");
        Assert.AreEqual(60, checkedPlaces);
    }

    [Test]
    public void ALookIsTakenAgainWhenTheBoatTurns()
    {
        var d = new HurryDangers();
        Assert.IsTrue(d.TurnedFrom(Vector2.up), "never looked along a way");
        d.Look(Seed, Vector2.zero, Vector2.up, 300f, WorldNow);
        Assert.IsFalse(d.TurnedFrom(new Vector2(0.1f, 1f)));
        Assert.IsTrue(d.TurnedFrom(new Vector2(0.4f, 1f)));
    }
}
