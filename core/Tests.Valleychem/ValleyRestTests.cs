// The valley isle's chemistry at rest (ValleyRest): with nobody stirring it, it stops ticking soon after a player has come and is, cell for cell, what a world ticked all along is, through hours that dry and wet the grass and a walk over the isle; lit or wetted it ticks again and does not rest before the fire is out and the ground dry.
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

public class ValleyRestTests
{
    static string Find(params string[] rel)
    {
        string path = Path.Combine(rel);
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, path))) dir = dir.Parent;
        return Path.Combine(dir.FullName, path);
    }

    static ValleyChemistry Make() => ValleyChemistry.Read(Find("unity", "Assets", "StreamingAssets", "Chemistry"), Find("unity", "Assets", "StreamingAssets", "ValleyIsle"));

    static Vector2 Landing(ValleyChemistry v) => IslandPlan.ValleyShore(IslandPlan.MakeValley(1, v.cells.ground));

    sealed class InPlay
    {
        public readonly ValleyChemistry valley = Make();
        public readonly ValleyCellLook look;
        public readonly ValleyRest rest;

        public InPlay()
        {
            look = new ValleyCellLook(valley);
            rest = new ValleyRest(valley, look);
        }

        public bool Tick(IReadOnlyList<Vector2> players)
        {
            if (rest.Rests(players)) return false;
            valley.Step(players);
            look.Look();
            return true;
        }
    }

    [Test]
    public void AtRestItIsTheWorldTickedAllAlong()
    {
        var play = new InPlay();
        var always = Make();
        var at = Landing(always);
        var inland = (IslandPlan.ValleyCentre - at).normalized;
        int ticked = 0, still = 0;
        const int Ticks = 420;
        for (int t = 0; t < Ticks; t++)
        {
            var players = new[] { at + inland * (t < 200 ? 0f : Mathf.Min(t - 200, 100) * 2.5f) };
            always.HomeHour = play.valley.HomeHour = 5f + t * 0.03f;
            if (play.Tick(players)) ticked++;
            else if (t < 200) still++;
            always.Step(players);
            if (t % 60 != 59) continue;
            Assert.That(play.valley.Awake, Is.EqualTo(always.Awake), $"tick {t}");
            foreach (var (cx, cy) in always.world.ActiveChunks) Assert.That(play.valley.world.ChunkHash(cx, cy), Is.EqualTo(always.world.ChunkHash(cx, cy)), $"tick {t}, chunk {cx} {cy}");
        }
        TestContext.Out?.WriteLine($"{ticked} of {Ticks} ticks were needed; {still} of the first 200 rested");
        Assert.That(still, Is.GreaterThan(170));
        Assert.That(ticked, Is.LessThan(Ticks / 3));
    }

    [Test]
    public void AFireOrAPoolHasItTickUntilItIsOver()
    {
        var play = new InPlay();
        var at = new[] { Landing(play.valley) };
        for (int t = 0; t < 30; t++) play.Tick(at);
        Assert.That(play.Tick(at), Is.False, "at rest");
        var (x, y) = play.valley.CellOf(at[0]);
        Assert.That(play.valley.MeadowNear(x, y, out var meadow), Is.True);
        Assert.That(play.valley.Light(meadow.x, meadow.y), Is.GreaterThan(0));
        for (int t = 0; t < 60; t++) Assert.That(play.Tick(at), Is.True, "it burns");
        Assert.That(play.look.BurningCount, Is.GreaterThan(0));
        for (int k = 0; k < 40 && play.look.BurningCount > 0; k++)
        {
            play.valley.DouseAll();
            play.Tick(at);
        }
        Assert.That(play.look.BurningCount, Is.Zero);
        int more = 0;
        while (more < 4000 && play.Tick(at)) more++;
        TestContext.Out?.WriteLine($"put out, it rested {more} ticks later");
        Assert.That(more, Is.InRange(ValleyCellLook.AshAfter / 2, 3999), "the ash greys and the ground dries first");
        Assert.That(play.valley.Wet(meadow.x, meadow.y, 5, 6), Is.GreaterThan(0));
        Assert.That(play.Tick(at), Is.True, "water stirs it");
    }
}
