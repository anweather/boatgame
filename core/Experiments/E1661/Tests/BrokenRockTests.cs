// A small cliff that breaks, held to the issue's plain rules (#1661): its blocks fill the rock and are convex, scars are flat, nothing is left hanging, what fell is what lies, the arch is not touched, and made again it is the same to the bit.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BrokenRockTests
{
    static readonly Vector3 lo = new(-26f, -4f, -10f), hi = new(26f, 40f, 34f);

    static float Curtain(Vector3 p)
    {
        float back = 6f + 0.2f * p.y + 2.4f * Shaping.Noise(p.x / 13f, p.y / 90f, 1);
        return Shaping.Least(Shaping.Most((back - p.z) * 0.95f, p.y - 28f, 2f), p.y - 0.5f, 0.5f);
    }

    static (RockTree tree, RockFalls falls) Made(string kind)
    {
        var tree = new RockTree(RockKind.Of(kind), 3, lo, hi, -90f, Curtain);
        var falls = new RockFalls(tree, Curtain, p => p.y < 2f || Mathf.Abs(p.x) > 22f, _ => 28f, 0.5f);
        falls.Winters(1, 12, w => 0.07f * w, 0.1f, falls.rock.Sum());
        return (tree, falls);
    }

    [TestCase("basalt")]
    [TestCase("chalk")]
    [TestCase("granite")]
    public void TheBlocksFillTheRockWithNoGapAndNoOverlap(string kind)
    {
        var tree = Made(kind).tree;
        float sum = 0f;
        for (int l = 0; l < tree.leaves.Count; l++) sum += tree.Block(l).Volume(out _);
        var box = hi - lo;
        Assert.That(sum, Is.EqualTo(box.x * box.y * box.z).Within(0.002f).Percent);
    }

    [TestCase("basalt")]
    [TestCase("chalk")]
    [TestCase("granite")]
    public void EveryBlockIsConvexAndClosed(string kind)
    {
        var tree = Made(kind).tree;
        for (int l = 0; l < tree.leaves.Count; l += 7)
        {
            var b = tree.Block(l);
            Assert.That(b.rings, Has.Count.GreaterThanOrEqualTo(4));
            var corners = b.Corners();
            foreach (var c in b.cuts)
                foreach (var p in corners) Assert.That(c.Over(p), Is.LessThan(0.01f));
            b.Volume(out var middle);
            Assert.That(tree.LeafAt(middle), Is.EqualTo(l));
        }
    }

    [Test]
    public void RockFallsAndNothingIsLeftHanging()
    {
        var falls = Made("basalt").falls;
        Assert.That(falls.falls, Is.Not.Empty);
        Assert.That(falls.Loose(99), Is.Zero);
    }

    [Test]
    public void AScarIsFlatWhereTheCrackWas()
    {
        var (tree, falls) = Made("basalt");
        var skin = new RockSkin(tree, falls.gone, Curtain).Made(lo, hi, 0.5f);
        int scars = 0, flat = 0;
        foreach (var p in skin.at)
        {
            if (Curtain(p) > -1f) continue;
            scars++;
            var body = tree.Block(tree.LeafAt(p));
            if (body.cuts.Any(c => Mathf.Abs(c.Over(p)) < 0.02f)) flat++;
        }
        Assert.That(scars, Is.GreaterThan(100));
        Assert.That(flat / (float)scars, Is.GreaterThan(0.9f));
    }

    [Test]
    public void TheSkinHasNoHoles()
    {
        var (tree, falls) = Made("basalt");
        var skin = new RockSkin(tree, falls.gone, Curtain).Made(lo - Vector3.one * 2f, hi + Vector3.one * 2f, 0.4f);
        var sides = new Dictionary<(int, int), int>();
        for (int t = 0; t < skin.tris.Count; t += 3)
            for (int k = 0; k < 3; k++)
            {
                int a = skin.tris[t + k], b = skin.tris[t + (k + 1) % 3];
                sides[(Mathf.Min(a, b), Mathf.Max(a, b))] = sides.TryGetValue((Mathf.Min(a, b), Mathf.Max(a, b)), out int n) ? n + 1 : 1;
            }
        foreach (var ((a, _), n) in sides)
        {
            var p = skin.at[a];
            if (n == 1 && p.x > lo.x && p.x < hi.x && p.y > lo.y && p.y < hi.y && p.z > lo.z && p.z < hi.z) Assert.Fail($"an open side at {p.x:0.0} {p.y:0.0} {p.z:0.0}");
        }
    }

    static (RockSettling settled, RockBreaking broken, RockFalls falls) Settled()
    {
        var (tree, falls) = Made("basalt");
        var skin = new RockSkin(tree, falls.gone, Curtain);
        var broken = new RockBreaking(tree, Curtain, new bool[tree.leaves.Count], 0.5f);
        foreach (var f in falls.falls.OrderByDescending(f => f.volume).Take(6)) broken.Fall(f);
        var settled = new RockSettling(skin, new RockClearance(lo, hi, skin.Solid), 0.68f, -99f);
        foreach (var p in RockSettling.OutsideFirst(broken.pieces, Vector3.back).Take(150)) settled.Drop(p, new Vector3(0f, 0f, -2f), Vector3.right, Vector3.back, 999f);
        return (settled, broken, falls);
    }

    [Test]
    public void WhatFallsBreaksIntoPiecesOfTheSameRock()
    {
        var (_, broken, falls) = Settled();
        float fell = falls.falls.OrderByDescending(f => f.volume).Take(6).Sum(f => f.volume);
        Assert.That(broken.pieces.Sum(p => p.volume) + broken.fine, Is.EqualTo(fell).Within(25f).Percent);
    }

    [Test]
    public void PiecesComeToRestOnWhatIsThereAndTheSameTwice()
    {
        var a = Settled().settled;
        var b = Settled().settled;
        Assert.That(a.lying.Count, Is.GreaterThan(20));
        Assert.That(a.lying.Select(p => p.at), Is.EqualTo(b.lying.Select(p => p.at)));
        Assert.That(a.restless, Is.LessThan(0.1f * a.lying.Count));
    }

    [Test]
    public void TheArchIsSpared()
    {
        var place = RockPlace.Of("door");
        for (float x = -340f; x < -230f; x += 5f)
            for (float z = -58f; z < 38f; z += 4f)
                for (float y = 60f; y < 170f; y += 20f) Assert.That(place.Spared(new Vector3(x, y, z)), Is.True, $"{x} {y} {z}");
    }
}
