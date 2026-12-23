// The valley isle's cells as they are drawn (I26b), without Unity: fresh ground packs to nothing and sends nothing; a fire lit beside a player on the landing is sent as burning in its chunk and only changed chunks are sent, a far chunk never; it leaves scorch behind, black char that pales to grey ash over a minute, the drawn fire stays the world's, and the flames are picked a few at a time near the eye, every one in its turn and the front's from its edge alone, with the fire's middle beside where it was lit; a flame stands where the ground draws its cell; looked at a chunk at a time while it burns, every awake cell is drawn as the world has it; wet ground shows wet and dries while it is looked at; douse puts every fire in the awake chunks out.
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

    static ValleyChemistry Make() => new ValleyChemistry(ValleyChemistry.ReadRules(Find("unity", "Assets", "StreamingAssets", "Chemistry")), Cells()) { HomeHour = ValleyChemistryTests.MeanHour() };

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
        Assert.That(picked.Count, Is.LessThanOrEqualTo(Math.Min(20, near)));
        Assert.That(picked.All(p => v.world.At(p.x, p.y).Fire > 0));
        var everyOne = new HashSet<(int x, int y)>();
        for (int turn = 0; turn < ValleyCellLook.Stride(near, 20); turn++)
        {
            look.PickBurning(eye, 200f, 20, turn, picked);
            everyOne.UnionWith(picked);
        }
        Assert.That(everyOne.Count, Is.EqualTo(near), "every burning cell near the eye gets its turn for flames");
        int edges = look.PickEdge(eye, 200f, 1000, 0, picked);
        Assert.That(edges, Is.GreaterThan(0).And.LessThanOrEqualTo(near));
        Assert.That(picked.All(p => v.world.At(p.x, p.y).Fire > 0 && look.OnEdge(p.x, p.y)), "the edge's cells burn beside unburnt ground");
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
    public void ALookAChunkAtATimeWhileTheFireBurnsIsTheWorlds()
    {
        var v = Make();
        var look = new ValleyCellLook(v);
        var fire = ValleyChemistryTests.BroadMeadow;
        var here = new[] { v.MetresOf(fire.x, fire.y) };
        v.Step(here);
        look.Look();
        v.Light(fire.x, fire.y);
        int looks = 0, mostAtOnce = 0;
        for (int t = 0; t < 360;)
        {
            if (v.StepOne(here))
            {
                t++;
                look.Ticked();
            }
            int before = look.Marked;
            if (before == 0) continue;
            look.LookSome(() => true);
            looks++;
            mostAtOnce = Math.Max(mostAtOnce, before - look.Marked);
        }
        look.LookSome(() => false);
        var made = new Cell();
        var want = new byte[ValleyCellLook.Channels];
        int cellsSeen = 0, wrong = 0;
        foreach (var (cx, cy) in v.world.ActiveChunks)
        {
            var all = v.world.ChunkCells(cx, cy);
            for (int i = 0; i < all.Length; i++)
            {
                int x = (cx << Chunks.Shift) + (i & Chunks.Mask), y = (cy << Chunks.Shift) + (i >> Chunks.Shift);
                ValleyCellLook.Pack(all[i], ValleyCells.Of(Cells().ground.LookOf(x, y)), v.world.Tick, v.world.Rules.Sim.DampTicks, v.world.Rules.Sim.Fire.Ash, v.world.Rules.Sim.Fire.Smoke, want, 0);
                for (int ch = 0; ch < ValleyCellLook.Channels; ch++)
                    if (!Drawn(look.At(x, y, ch), want[ch], ch, want[ValleyCellLook.Fire])) wrong++;
                cellsSeen++;
            }
        }
        TestContext.Out?.WriteLine($"VALLEY LOOK 60 s of fire on the broad meadow looked at a chunk at a time ({looks} looks, at most {mostAtOnce} chunk each): {look.BurningCount} burning, {cellsSeen} awake cells, {wrong} drawn bytes not the world's");
        Assert.That(mostAtOnce, Is.EqualTo(1), "a chunk a look");
        Assert.That(look.BurningCount, Is.GreaterThan(9), "it spread");
        Assert.That(wrong, Is.Zero, "every awake cell drawn as the world has it");
    }

    static bool Drawn(byte drawn, byte world, int channel, byte fire) =>
        drawn == world || (channel == ValleyCellLook.Scorch && world == ValleyCellLook.Ash && fire == 0 && drawn >= ValleyCellLook.FreshAsh && drawn <= ValleyCellLook.Ash);

    [Test]
    public void BurntGroundAgesFromCharToAshOverAMinute()
    {
        var (v, look, here) = Woken();
        Assert.That(v.MeadowNear(v.CellOf(Landing()).x, v.CellOf(Landing()).y, out var fire), "a meadow by the landing");
        v.Light(fire.x, fire.y);
        var seen = new List<byte>();
        for (int t = 0; t < ValleyCellLook.AshAfter * 2; t++)
        {
            v.Step(here);
            look.Look();
            if (t % ValleyCellLook.AgeingEvery == 0) seen.Add(look.At(fire.x, fire.y, ValleyCellLook.Scorch));
        }
        var ash = seen.Where(b => b > 0).ToList();
        TestContext.Out?.WriteLine("VALLEY LOOK the lit cell's scorch every 10 s: " + string.Join(" ", seen));
        Assert.That(ash.First(), Is.LessThan(ValleyCellLook.FreshAsh + 20), "fresh char first");
        Assert.That(ash.Last(), Is.EqualTo(ValleyCellLook.Ash), "grey ash after a minute");
        Assert.That(ash.Zip(ash.Skip(1), (a, b) => b >= a).All(up => up), "it only pales");
        Assert.That(ValleyCellLook.Aged(ValleyCellLook.AshAfter), Is.EqualTo(ValleyCellLook.Ash));
        Assert.That(ValleyCellLook.Aged(0), Is.EqualTo(ValleyCellLook.FreshAsh));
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

    [Test]
    public void A_flame_stands_where_the_ground_draws_its_cell()
    {
        foreach (var cell in new[] { new Vector2(-8456f, 8756f), new Vector2(-8300.5f, 8900.25f), new Vector2(12f, -40f) })
        {
            var drawn = ValleyCellLook.DrawnAt(cell);
            Assert.That((drawn + ValleyCellLook.GroundWarp(drawn) - cell).magnitude, Is.LessThan(0.5f), cell.ToString());
            Assert.That(ValleyCellLook.GroundWarp(cell).magnitude, Is.LessThan(7f));
        }
    }
}
