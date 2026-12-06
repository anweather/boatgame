// The valley isle's cells as they are drawn (I26b), without Unity: fresh ground packs to nothing and sends nothing; a fire lit beside a player on the landing is sent as burning in its chunk and only changed chunks are sent, a far chunk never; it leaves scorch behind, the drawn fire stays the world's, and the flames are picked a few at a time near the eye, with the fire's middle beside where it was lit; wet ground shows wet and dries while it is looked at; douse puts every fire in the awake chunks out.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Chem;
using NUnit.Framework;
using UnityEngine;

public class ValleyCellLookTests
{
    static string Find(params string[] rel)
    {
        string path = Path.Combine(rel);
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, path))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, path);
        return Path.Combine(dir.FullName, path);
    }

    static ValleyCells cells;

    static ValleyCells Cells() => cells ??= ValleyCells.Read(Find("unity", "Assets", "StreamingAssets", "ValleyIsle"));

    static ValleyChemistry Make() => new ValleyChemistry(ValleyChemistry.ReadRules(Find("unity", "Assets", "StreamingAssets", "Chemistry")), Cells());

    static Vector2 Landing() => IslandPlan.ValleyShore(IslandPlan.MakeValley(1, Cells().ground));

    static (ValleyChemistry v, ValleyCellLook look, Vector2[] here) Woken()
    {
        var v = Make();
        var look = new ValleyCellLook(v);
        var here = new[] { Landing() };
        v.Step(here);
        look.Look();
        return (v, look, here);
    }

    static void Run(ValleyChemistry v, ValleyCellLook look, Vector2[] here, int ticks, List<(int cx, int cy)> sent = null)
    {
        for (int t = 0; t < ticks; t++)
        {
            v.Step(here);
            var changed = look.Look();
            sent?.AddRange(changed);
        }
    }

    static int Count(ValleyChemistry v, ValleyCellLook look, (int x, int y) at, int reach, int channel)
    {
        int n = 0;
        for (int y = at.y - reach; y <= at.y + reach; y++)
            for (int x = at.x - reach; x <= at.x + reach; x++)
                if (look.At(x, y, channel) > 0) n++;
        return n;
    }

    [Test]
    public void FreshGroundSendsNothingAndPacksToNothing()
    {
        var (v, look, here) = Woken();
        var sent = new List<(int cx, int cy)>();
        Run(v, look, here, 30, sent);
        Assert.That(v.Awake, Is.GreaterThan(0));
        Assert.That(sent, Is.Empty, "nothing changed on fresh ground, nothing sent");
        Assert.That(look.BurningCount, Is.Zero);
        var bytes = new byte[ValleyCellLook.Channels];
        var made = new Cell();
        Cells().Make(1120, 1120, made);
        ValleyCellLook.Pack(made, ValleyCells.Of(Cells().ground.LookOf(1120, 1120)), 0, 600, "ash", "smoke", bytes, 0);
        Assert.That(bytes, Is.All.Zero);
    }

    [Test, Category("Smoke")]
    public void EveryKindOfGrassUnburntIsNotScorchedAndBurntAwayIs()
    {
        foreach (string made in new[] { ValleyCells.DryGrass, ValleyCells.Grass, ValleyCells.LushGrass })
        {
            foreach (string now in new[] { ValleyCells.DryGrass, ValleyCells.Grass, ValleyCells.LushGrass })
                Assert.That(ValleyCellLook.BurntAway(now, made), Is.False, $"{now} where {made} was made");
            Assert.That(ValleyCellLook.BurntAway("dirt", made), Is.True, $"dirt where {made} was made");
            Assert.That(ValleyCellLook.BurntAway("sprouts", made), Is.True, $"shoots where {made} was made");
        }
        Assert.That(ValleyCellLook.BurntAway("dirt", "brush"), Is.True);
        Assert.That(ValleyCellLook.BurntAway("dirt", "dirt"), Is.False);
        Assert.That(ValleyCellLook.BurntAway("mud", "sand"), Is.False, "sand does not burn");
    }

    [Test]
    public void AFireIsSentBurningInItsChunkOnlyAndLeavesScorch()
    {
        var (v, look, here) = Woken();
        Assert.That(v.MeadowNear(v.CellOf(Landing()).x, v.CellOf(Landing()).y, out var fire), "a meadow by the landing");
        int lit = v.Light(fire.x, fire.y);
        var first = look.Look();
        Assert.That(lit, Is.EqualTo(9));
        Assert.That(first, Does.Contain((Chunks.ChunkOf(fire.x), Chunks.ChunkOf(fire.y))), "the lit chunk sent");
        Assert.That(look.At(fire.x, fire.y, ValleyCellLook.Fire), Is.GreaterThan(0));
        Assert.That(look.BurningCount, Is.EqualTo(9));
        var sent = new List<(int cx, int cy)>(first);
        Run(v, look, here, 120, sent);
        var home = (cx: Chunks.ChunkOf(fire.x), cy: Chunks.ChunkOf(fire.y));
        Assert.That(sent.All(c => Math.Max(Math.Abs(c.cx - home.cx), Math.Abs(c.cy - home.cy)) <= 2), "only the chunks the fire reached are sent: " + string.Join(" ", sent.Distinct()));
        int burning = Count(v, look, fire, 60, ValleyCellLook.Fire), scorched = Count(v, look, fire, 60, ValleyCellLook.Scorch);
        var eye = v.MetresOf(fire.x, fire.y);
        var picked = new List<(int x, int y)>();
        int near = look.PickBurning(eye, 200f, 20, 0, picked);
        var middle = look.Middle();
        TestContext.Out?.WriteLine($"VALLEY LOOK a fire lit at {fire}: 20 s on {look.BurningCount} burning ({burning} drawn so), {scorched} scorched, {sent.Distinct().Count()} chunks sent {sent.Count} times, {look.Kept} kept; {picked.Count} of {near} picked for flames; its middle {(middle - eye).magnitude:0.0} m from where it was lit");
        Assert.That(burning, Is.EqualTo(look.BurningCount));
        Assert.That(scorched, Is.GreaterThan(0), "burnt cells scorched");
        Assert.That(picked.Count, Is.EqualTo(Math.Min(20, near)));
        Assert.That(picked.All(p => v.world.At(p.x, p.y).Fire > 0));
        Assert.That((middle - eye).magnitude, Is.LessThan(40f));
        Run(v, look, here, 600);
        int world = 0;
        foreach (var (cx, cy) in v.world.ActiveChunks)
            foreach (var c in v.world.ChunkCells(cx, cy).ToArray())
                if (c.Fire > 0) world++;
        Assert.That(look.BurningCount, Is.EqualTo(world), "the drawn fire is the world's, 120 s on");
        Assert.That(Count(v, look, fire, 60, ValleyCellLook.Scorch), Is.GreaterThan(scorched), "scorch left behind");
    }

    [Test]
    public void WetGroundShowsWetAndDries()
    {
        var (v, look, here) = Woken();
        Assert.That(v.MeadowNear(v.CellOf(Landing()).x, v.CellOf(Landing()).y, out var at));
        int wet = v.Wet(at.x, at.y, 4, 6);
        look.Look();
        int shown = Count(v, look, at, 6, ValleyCellLook.Wet);
        Assert.That(wet, Is.GreaterThan(40));
        Assert.That(shown, Is.GreaterThanOrEqualTo(wet), "every wetted cell drawn wet");
        Assert.That(look.At(at.x, at.y, ValleyCellLook.Wet), Is.GreaterThanOrEqualTo(ValleyCellLook.Pooled), "standing water");
        Run(v, look, here, 1800);
        int after = Count(v, look, at, 6, ValleyCellLook.Wet);
        TestContext.Out?.WriteLine($"VALLEY LOOK {wet} cells wetted at {at}: {shown} drawn wet, 300 s on {after}");
        Assert.That(after, Is.LessThan(shown), "it dries");
    }

    [Test]
    public void DouseAllPutsEveryFireOut()
    {
        var (v, look, here) = Woken();
        Assert.That(v.MeadowNear(v.CellOf(Landing()).x, v.CellOf(Landing()).y, out var fire));
        v.Light(fire.x, fire.y);
        Run(v, look, here, 60);
        Assert.That(look.BurningCount, Is.GreaterThan(0));
        int doused = v.DouseAll();
        look.Look();
        Assert.That(doused, Is.GreaterThan(0));
        Assert.That(look.BurningCount, Is.Zero);
        Assert.That(Count(v, look, fire, 60, ValleyCellLook.Fire), Is.Zero);
    }
}
