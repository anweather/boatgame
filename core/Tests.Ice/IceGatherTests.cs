// Ice gathered by hand (W24, D57): bare hands lift only small brash, a point breaks ice in half a blunt thing's blows; a drifting piece gives a share of its ice and then breaks up as one a meteor struck, the same on every peer; the wall's face is cut clean, sooner where it cracks or has just calved, and never while the slab falls.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class IceGatherTests
{
    const int Seed = 1;

    static List<IceDrift.Piece> Near(float off, double world, IceBreaks.Seen seen = null)
    {
        var list = new List<IceDrift.Piece>();
        IceDrift.Near(Seed, new Vector2(5000f, IceWall.Line - off), world, 1000f, null, list, seen);
        list.RemoveAll(p => !IceBreaks.Afloat(p));
        return list;
    }

    static IceDrift.Piece First(IceDrift.Kind kind) => Near(400f, 100.0).Find(p => p.kind == kind);

    [Test]
    public void BareHandsLiftSmallBrashAndBreakNothing()
    {
        int lifted = 0;
        foreach (var p in Near(400f, 100.0))
        {
            if (IceGather.Lifted(p))
            {
                lifted++;
                Assert.That(p.kind, Is.EqualTo(IceDrift.Kind.Brash));
                Assert.That(IceGather.FromDrift(p).Mass, Is.LessThanOrEqualTo(IceGather.HandMost + 0.01f));
                Assert.That(IceGather.Blows(p, IceGather.Tool.BareHands), Is.Zero);
                continue;
            }
            Assert.That(IceGather.Blows(p, IceGather.Tool.BareHands), Is.LessThan(0));
            Assert.That(IceGather.Blows(p, IceGather.Tool.Blunt), Is.EqualTo(2 * IceGather.Blows(p, IceGather.Tool.Point)));
        }
        Assert.That(lifted, Is.GreaterThan(5));
    }

    [Test]
    public void APieceNeverGivesMoreIceThanItHas()
    {
        foreach (var p in Near(400f, 100.0))
        {
            float given = IceGather.BlocksIn(p) * IceGather.FromDrift(p).Mass;
            Assert.That(given, Is.LessThanOrEqualTo(IceGather.MassOf(p) + 0.01f), $"a {p.kind} of {p.size} m");
        }
    }

    [Test]
    public void AGrowlerGivesItsBlocksAndThenBreaksUp()
    {
        const double World = 100.0;
        var p = First(IceDrift.Kind.Growler);
        int blocks = IceGather.BlocksIn(p);
        Assert.That(blocks, Is.GreaterThan(1));
        var taken = new IceTaken();
        for (int i = 1; i < blocks; i++)
        {
            Assert.That(taken.Take(p, World, out var early).Mass, Is.EqualTo(IceLump.HandMass * IceGather.DriftShare).Within(0.01f));
            Assert.That(early, Is.Null);
            Assert.That(taken.From(p), Is.EqualTo(i));
            var copy = new IceTaken();
            copy.Load(taken.Saved());
            taken = copy;
        }
        taken.Take(p, World, out var used);
        Assert.That(used.HasValue);
        Assert.That(taken.Count, Is.Zero);
        var seen = new IceBreaks.Seen { world = World, shattered = new[] { used.Value } };
        Assert.That(Near(400f, World).Exists(q => IceBreaks.KeyOf(q) == IceBreaks.KeyOf(p)));
        Assert.That(Near(400f, World, seen).Exists(q => IceBreaks.KeyOf(q) == IceBreaks.KeyOf(p)), Is.False);
    }

    [Test]
    public void TheBookForgetsTheOldestPieceFirst()
    {
        var taken = new IceTaken();
        var p = First(IceDrift.Kind.BergyBit);
        Assert.That(IceGather.BlocksIn(p), Is.GreaterThan(20));
        for (int i = 0; i <= IceTaken.Most; i++)
        {
            p.column = i;
            taken.Take(p, 100.0, out _);
        }
        Assert.That(taken.Count, Is.EqualTo(IceTaken.Most));
        Assert.That(taken.From(p), Is.EqualTo(1));
        p.column = 0;
        Assert.That(taken.From(p), Is.Zero);
    }

    [Test]
    public void OnlyWithinReach()
    {
        var p = First(IceDrift.Kind.Growler);
        var at = new Vector2(IceDrift.XAt(p.u, 100.0), p.z);
        Assert.That(IceGather.Reaches(p, at + Vector2.up * (p.size * 0.5f + 1.5f), 100.0));
        Assert.That(IceGather.Reaches(p, at + Vector2.up * (p.size * 0.5f + 2.5f), 100.0), Is.False);
        Assert.That(IceGather.FaceAt(Seed, new Vector2(5000f, IceWall.FaceZ(Seed, 5000f) - 3f), 0.0, null).Reached, Is.False);
    }

    static IceGather.FaceSeen Face(float x, double world)
    {
        var active = new List<IceBreaks.Bite>();
        IceBreaks.Active(Seed, x, 500f, world, active);
        return IceGather.FaceAt(Seed, new Vector2(x, IceBreaks.Face(Seed, x, world, active) - 1f), world, active);
    }

    [Test]
    public void ACalvingFaceIsCutSoonerAndNeverWhileItFalls()
    {
        IceBreaks.Clear();
        var c = IceCalving.Of(Seed, 7, 3);
        var quiet = Face(c.x, c.at - 1500.0);
        Assert.That(quiet.Stage, Is.EqualTo(IceCalving.Stage.Quiet));
        Assert.That(quiet.Cut);
        Assert.That(IceGather.Blows(quiet, IceGather.Tool.Point), Is.EqualTo(IceGather.FaceBlows));
        Assert.That(IceGather.Blows(quiet, IceGather.Tool.BareHands), Is.LessThan(0));
        var cracking = Face(c.x, c.at - 60.0);
        Assert.That(cracking.Stage, Is.EqualTo(IceCalving.Stage.Cracking));
        Assert.That(IceGather.Blows(cracking, IceGather.Tool.Point), Is.EqualTo(IceGather.LooseBlows));
        Assert.That(Face(c.x, c.at - 10.0).Stage, Is.EqualTo(IceCalving.Stage.Trickling));
        var falling = Face(c.x, c.at + 0.5);
        Assert.That(falling.Stage, Is.EqualTo(IceCalving.Stage.Falling));
        Assert.That(falling.Cut, Is.False);
        Assert.That(IceGather.Blows(falling, IceGather.Tool.Point), Is.LessThan(0));
        var fresh = Face(c.x, c.at + 60.0);
        Assert.That(fresh.Cut && fresh.Loosened);
        Assert.That(IceGather.FromFace().Mass, Is.EqualTo(IceLump.HandMass).Within(1e-3f));
    }
}
