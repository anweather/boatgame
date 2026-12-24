// What is held only round the eye (NearSquares, #1727), as plain sums: the nearest is made first, all within reach comes and nothing farther, one past the farther line is given back once and one between the lines is kept, walking to and fro makes nothing twice, and what is given back is made again the same.
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

public class NearSquaresTests
{
    sealed class Thing
    {
        public int x, z;
    }

    static NearSquares<Thing> Round(List<(int, int)> made) => new(100f, 250f, 400f, 2000f, (x, z) =>
    {
        lock (made) made.Add((x, z));
        return new Thing { x = x, z = z };
    });

    static HashSet<(int, int)> Take(NearSquares<Thing> near, Vector2 eye, bool atOnce = true)
    {
        var held = new HashSet<(int, int)>();
        near.Look(eye, atOnce);
        while (near.Arrived(out var at, out var made))
        {
            Assert.AreEqual(at, (made.x, made.z));
            held.Add(at);
        }
        return held;
    }

    [Test]
    public void AllWithinReachComesAndNothingFarther()
    {
        var made = new List<(int, int)>();
        var near = Round(made);
        var held = Take(near, new Vector2(37f, 41f));
        for (int z = -6; z <= 6; z++)
            for (int x = -6; x <= 6; x++) Assert.AreEqual(near.Away(new Vector2(37f, 41f), x, z) <= 250f, held.Contains((x, z)), $"{x} {z}");
        Assert.IsFalse(near.Waiting);
    }

    [Test]
    public void WhatTheEyeLeavesIsGivenBackAndMadeAgainTheSame()
    {
        var made = new List<(int, int)>();
        var near = Round(made);
        Take(near, Vector2.zero);
        int first = made.Count;
        Take(near, new Vector2(60f, 0f));
        Assert.IsFalse(near.Left(out _, out _), "a few steps give nothing back");
        Take(near, Vector2.zero);
        Assert.AreEqual(made.Count, made.Distinct().Count(), "nothing made twice, to and fro");
        Assert.LessOrEqual(made.Count, first + 8);
        Take(near, new Vector2(1000f, 0f));
        int gone = 0;
        while (near.Left(out var at, out _))
        {
            gone++;
            Assert.Greater(near.Away(new Vector2(1000f, 0f), at.x, at.z), 400f);
            Assert.IsFalse(near.Holds(at));
        }
        Assert.Greater(gone, 20);
        Assert.IsTrue(Take(near, Vector2.zero).Contains((0, 0)));
    }

    [Test]
    public void TheNearestIsMadeFirstOnTheWorkers()
    {
        var made = new List<(int x, int z)>();
        var near = Round(made);
        var held = new HashSet<(int, int)>();
        for (int k = 0; k < 4000 && (near.Waiting || k == 0); k++)
        {
            held.UnionWith(Take(near, new Vector2(50f, 50f), false));
            Thread.Sleep(1);
        }
        held.UnionWith(Take(near, new Vector2(50f, 50f), false));
        Assert.AreEqual((0, 0), made.Take(NearSquares<Thing>.MostAtWork).OrderBy(m => near.Away(new Vector2(50f, 50f), m.x, m.z)).First());
        Assert.AreEqual(made.Count, held.Count);
        Assert.Greater(near.Away(new Vector2(50f, 50f), made[^1].x, made[^1].z), 150f);
    }

    [Test]
    public void AnEmptySquareIsHeldAndNeverGivenBack()
    {
        int asked = 0;
        var near = new NearSquares<Thing>(100f, 150f, 300f, 2000f, (_, _) =>
        {
            Interlocked.Increment(ref asked);
            return null;
        });
        near.Look(Vector2.zero, true);
        int first = asked;
        while (near.Arrived(out _, out var made)) Assert.IsNull(made);
        near.Look(new Vector2(20f, 0f), true);
        Assert.LessOrEqual(asked, first + 4);
        near.Look(new Vector2(1500f, 0f), true);
        Assert.IsFalse(near.Left(out _, out _));
    }
}
