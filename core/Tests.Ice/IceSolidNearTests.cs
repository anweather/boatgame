// Where a machine makes the ice solid (#1380): round each boat it runs as well as its camera, so a friend's boat run by the host 800 m or 1.8 km from the host's camera strikes the drifting ice and the wall's face that her own screen draws.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class IceSolidNearTests
{
    const int Seed = 1;
    const double Now = 500.0;
    const float LaidMoves = 300f;

    static int SolidNear(IReadOnlyList<IceDrift.Piece> pieces, IReadOnlyList<Vector2> eyes, Vector2 near)
    {
        int n = 0;
        foreach (var p in pieces)
        {
            float x = IceDrift.XAt(p.u, Now);
            if (IceSolidNear.Solid(p, x, eyes) && World.Distance(new Vector2(x, p.z), near) <= IceSolidNear.DriftWithin + p.size) n++;
        }
        return n;
    }

    [Test]
    public void AFriendsBoatRunHere800MetresFromTheCameraHasTheDriftingIceSolidRoundHer()
    {
        var camera = new Vector2(5000f, IceWall.Line - 1500f);
        var friend = camera + new Vector2(800f, 0f);
        var round = new List<IceDrift.Piece>();
        IceDrift.Near(Seed, friend, Now, IceSolidNear.AroundReach, null, round);
        Assert.That(SolidNear(round, new[] { camera }, friend), Is.EqualTo(0), "the camera alone makes nothing solid round her (the fault)");
        var eyes = new List<Vector2>();
        IceSolidNear.Eyes(camera, into => into.Add(friend), eyes);
        Assert.That(eyes, Is.EqualTo(new[] { camera, friend }));
        Assert.That(SolidNear(round, eyes, friend), Is.GreaterThan(0), "her own eye makes the ice round her solid");
    }

    [Test]
    public void TheCamerasLaidSetCoversOnlyAnEyeNearItsMiddle()
    {
        var laid = new Vector2(5000f, IceWall.Line - 1500f);
        Assert.That(IceSolidNear.Covers(laid, laid), Is.True);
        Assert.That(IceSolidNear.Covers(laid, laid + new Vector2(LaidMoves, 0f)), Is.True, "the camera itself, up to MoveBy from where the set was laid");
        Assert.That(IceSolidNear.Covers(laid, laid + new Vector2(800f, 0f)), Is.False);
    }

    [Test]
    public void EveryGrowlerSolidRoundACoveredEyeIsInTheCamerasLaidSet()
    {
        var laid = new Vector2(-12000f, IceWall.Line - 900f);
        var eye = laid + new Vector2(LaidMoves, 0f);
        Assert.That(IceSolidNear.Covers(laid, eye), Is.True);
        var fromLaid = new List<IceDrift.Piece>();
        IceDrift.Near(Seed, laid, Now, IceDrift.BergReach, null, fromLaid);
        var fromEye = new List<IceDrift.Piece>();
        IceDrift.Near(Seed, eye, Now, IceSolidNear.AroundReach, null, fromEye);
        var keys = new HashSet<long>();
        foreach (var p in fromLaid) keys.Add(IceBreaks.KeyOf(p));
        var one = new[] { eye };
        int solid = 0;
        foreach (var p in fromEye)
        {
            if (!IceSolidNear.Solid(p, IceDrift.XAt(p.u, Now), one)) continue;
            solid++;
            Assert.That(keys.Contains(IceBreaks.KeyOf(p)), Is.True, p.kind + " of " + p.size + " m");
        }
        Assert.That(solid, Is.GreaterThan(0));
    }

    [Test]
    public void AnEyesOwnSetIsLaidAgainOnceItMovesOrGrowsOld()
    {
        var at = new Vector2(100f, IceWall.Line - 2000f);
        Assert.That(IceSolidNear.Fresh(at, 10.0, at + new Vector2(50f, 0f), 30.0), Is.True);
        Assert.That(IceSolidNear.Fresh(at, 10.0, at + new Vector2(IceSolidNear.AroundMove + 1f, 0f), 30.0), Is.False);
        Assert.That(IceSolidNear.Fresh(at, 10.0, at, 10.0 + IceSolidNear.AroundEvery + 1.0), Is.False);
        Assert.That(IceSolidNear.Fresh(at, 10.0, at, 5.0), Is.False);
        Assert.That(IceSolidNear.IceAbout(at), Is.True);
        Assert.That(IceSolidNear.IceAbout(new Vector2(0f, IceWall.Line - IceDrift.FirstFrom - IceSolidNear.AroundReach - 10f)), Is.False);
    }

    [Test]
    public void TheWallsFaceIsSolidRoundAFriend1800MetresAlongIt()
    {
        const float half = 1500f, middle = 2000f;
        var runs = new List<(int lo, int hi)>();
        IceSolidNear.WallRuns(middle, new[] { middle }, half, runs);
        int friend = IceStrip.ColumnOf(middle, middle + 1800f);
        Assert.That(runs.Count, Is.EqualTo(1));
        Assert.That(friend, Is.GreaterThan(runs[0].hi), "the camera's span alone leaves her outside it (the fault)");
        IceSolidNear.WallRuns(middle, new[] { middle, middle + 1800f }, half, runs);
        Assert.That(runs.Count, Is.EqualTo(1), "two spans that overlap are one run");
        Assert.That(friend, Is.InRange(runs[0].lo, runs[0].hi));
        Assert.That(runs[0].lo, Is.EqualTo(IceStrip.ColumnOf(middle, middle - half)));
        Assert.That(runs[0].hi, Is.EqualTo(IceStrip.ColumnOf(middle, middle + 1800f + half)));
    }

    [Test]
    public void EyesFarApartAlongTheWallMakeRunsApartAndAnEyeOffTheStripNone()
    {
        const float half = 1500f, middle = 0f;
        var runs = new List<(int lo, int hi)>();
        IceSolidNear.WallRuns(middle, new[] { 6000f, -5000f }, half, runs);
        Assert.That(runs.Count, Is.EqualTo(2));
        Assert.That(runs[0].hi, Is.LessThan(runs[1].lo), "sorted along the strip");
        Assert.That(IceStrip.ColumnOf(middle, -5000f), Is.InRange(runs[0].lo, runs[0].hi));
        Assert.That(IceStrip.ColumnOf(middle, 6000f), Is.InRange(runs[1].lo, runs[1].hi));
        Assert.That(IceSolidNear.Overlaps(runs, runs[0].hi + 1, runs[1].lo - 1), Is.False);
        Assert.That(IceSolidNear.Overlaps(runs, runs[1].lo, runs[1].lo), Is.True);
        IceSolidNear.WallRuns(middle, new[] { IceStrip.Span }, half, runs);
        Assert.That(runs, Is.Empty);
    }

    [Test]
    public void TheWallsSolidIsMadeAgainWhenAnEyeMovesFarOrComesOrGoes()
    {
        Assert.That(IceSolidNear.Moved(new[] { 0f, 1000f }, new[] { 100f, 1400f }, 500f), Is.False);
        Assert.That(IceSolidNear.Moved(new[] { 0f, 1000f }, new[] { 100f, 1600f }, 500f), Is.True);
        Assert.That(IceSolidNear.Moved(new[] { 0f }, new[] { 0f, 1000f }, 500f), Is.True);
        Assert.That(IceSolidNear.Moved(new float[0], new[] { 0f }, 500f), Is.True);
    }
}
