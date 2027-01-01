// A plank walk's rules for the game (703): shapes cut out of rock say the same however they are asked, the edge holds whoever only strays and lets go of one who means it, a hand on the chain keeps everybody on, the wind presses and never throws off, and the fog bell's strokes come by the clock everybody shares, farther in fog than its cliff is seen. On the game's own islands: Tests.Integration.Islands/PlankOnIslandsTests.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PlankInGameTests
{
    sealed class Ball : IRockShape
    {
        public Vector3 Lo => new(-2f, 8f, -2f);
        public Vector3 Hi => new(2f, 12f, 2f);
        public float Into(Vector3 p) => 2f - (p - new Vector3(0f, 10f, 0f)).magnitude;
    }

    sealed class Wall : IPlankRock
    {
        public float Face(float along, float up) => 0.3f * Mathf.Sin(along * 0.3f);
    }

    static PlankWalk Walk()
    {
        var all = new List<Vector2>();
        for (float s = -60f; s < 100f; s += 0.5f) all.Add(new Vector2(s, 0f));
        return new PlankWalk(new PlankLine(-60f, all), new Wall(), 78f, 26f, 7, PlankStair.PastTheFirst);
    }

    [Test]
    public void AShapeCutTakesTheSameByColumnAsByPlace()
    {
        var cuts = new RockCuts(new Ball());
        foreach (float every in new[] { 0.5f, 1f, 2f })
            for (float x = -3f; x <= 3f; x += 0.5f)
            {
                uint bits = cuts.TakesUp(x, 0f, 0.5f, every);
                for (int k = 0; k < 32; k++) Assert.AreEqual(cuts.Takes(x, k * every, 0.5f), (bits >> k & 1u) != 0u, $"{x} {k * every}");
            }
        Assert.Less(Vector3.Angle(cuts.Slope(new Vector3(2f, 10f, 0f)), Vector3.left), 2f, "a wall faces into the room cut there");
    }

    static float Went(PlankWalk walk, Vector2 wish, bool holds, float gust, float seconds, out bool over)
    {
        var edge = new PlankEdge();
        var at = walk.line.Place(30f, walk.Tread(30f), 0.5f * (walk.Inner(30f) + walk.Outer(30f)));
        over = false;
        Vector3 way = (walk.line.Out(30f) * wish.x + walk.line.Onward(30f) * wish.y) * 1.5f;
        for (float t = 0f; t < seconds && !over; t += 1f / 60f)
        {
            at += edge.Step(walk, at, way / 60f, way, gust, 0f, holds, 1f / 60f);
            over = edge.Over;
        }
        return walk.line.Near(at).y - walk.Outer(walk.line.Near(at).x);
    }

    [Test]
    public void TheEdgeHoldsWhoStraysAndLetsGoOfWhoMeansIt()
    {
        var walk = Walk();
        Assert.Less(Went(walk, new Vector2(0.4f, 1f), false, 0f, 8f, out bool strayed), 0.001f);
        Assert.IsFalse(strayed, "walking along and a little outward goes nowhere but along");
        Went(walk, new Vector2(1f, 0f), false, 0f, 3f, out bool meant);
        Assert.IsTrue(meant, "straight at the edge for half a second goes over");
        Went(walk, new Vector2(1f, 0f), true, 0f, 6f, out bool held);
        Assert.IsFalse(held, "with a hand on the chain nobody goes over");
    }

    [Test]
    public void TheWindPressesToTheEdgeAndNoFarther()
    {
        var walk = Walk();
        Assert.Less(Went(walk, Vector2.zero, false, 30f, 20f, out bool blown), 0.001f);
        Assert.IsFalse(blown);
        float stood = Went(walk, Vector2.zero, true, 30f, 20f, out _), pressed = Went(walk, Vector2.zero, false, 30f, 20f, out _);
        Assert.Less(stood, pressed - 0.2f, "whoever holds the chain is not pressed out");
    }

    [Test]
    public void TheBellIsHeardByTheClockEverybodyShares()
    {
        var bell = new PlankBell(new Vector3(23418.3f, 25.4f, -6662.9f), 1234567.25);
        Assert.IsTrue(PlankBell.Read(bell.Said, out var heard));
        Assert.AreEqual(bell.pulled, heard.pulled, 0.006);
        Assert.Less((bell.at - heard.at).magnitude, 0.2f);
        Assert.AreEqual(0, heard.Rung(1234560.0));
        Assert.AreEqual(1, heard.Rung(1234567.5));
        Assert.AreEqual(PlankBell.Strokes, heard.Rung(1234567.25 + PlankBell.Every * PlankBell.Strokes));
        Assert.AreEqual(0, heard.Rung(1234567.25 + 60.0), "who comes later hears nothing of it");
        Assert.IsFalse(heard.MayPull(1234567.9));
        Assert.IsFalse(PlankBell.Read("nothing", out _));
        Assert.Greater(PlankBell.Far(true), PlankBell.Far(false));
        Assert.Greater(PlankBell.Far(true), 2000f);
    }

    [Test]
    public void OnlyAWorldAskedForHasPlankWalks()
    {
        Assert.AreEqual("-plank-walks", PlankPlaces.Asked);
        Assert.IsFalse(PlankPlaces.On);
        var worlds = new Dictionary<int, int>();
        foreach (var p in PlankPlaces.All) worlds[p.world] = worlds.GetValueOrDefault(p.world) + 1;
        foreach (var (world, many) in worlds) Assert.That(many, Is.InRange(1, 2), $"world {world}");
        Assert.AreEqual(8, worlds.Count, "each of the eight worlds has one");
        Assert.IsNotNull(PlankPlaces.Before(1));
        Assert.IsNull(PlankPlaces.Before(99));
    }
}
