// A river's fall torn (-torn-falls, 597, 612): every thread leaves the lip and only ever falls, quicker further down and never back into the rock; a great fall has more water and mist than a thin one; the water is one sheet of curtains unlike each other; the same made twice; the picture it is torn by (620) is spread evenly, with no seam and no streak; and the pool under a fall is one whole sheet, no coarse square beside the fine ones the boil lifts, for the slit between them was a dark sliver in the foam.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public sealed class TornFallTests
{
    static RiverFall Fall(float half, float high) => new() { lip = 12, at = new Vector2(3f, 4f), way = new Vector2(0.6f, 0.8f), top = 10f + high, foot = 10f, half = half };

    [Test]
    public void TheFallsHaveASwitchOfTheirOwn()
    {
        Assert.That(TornFallsSwitch.OnIn(null), Is.False);
        Assert.That(TornFallsSwitch.OnIn(new[] { "Boat.exe", CliffFeetSwitch.Asked }), Is.False);
        Assert.That(TornFallsSwitch.OnIn(new[] { "Boat.exe", TornFallsSwitch.Asked }), Is.True);
        Assert.That(CliffFeetSwitch.OnIn(new[] { "Boat.exe", TornFallsSwitch.Asked }), Is.False);
    }

    [Test]
    public void TheGreatFallIsAskedForByItsOwnWordAlone()
    {
        Assert.That(GreatFallSwitch.OnIn(null), Is.False);
        Assert.That(GreatFallSwitch.OnIn(new[] { "Boat.exe", TornFallsSwitch.Asked, "-river-to-follow" }), Is.False);
        Assert.That(GreatFallSwitch.OnIn(new[] { "Boat.exe", GreatFallSwitch.Asked }), Is.True);
        Assert.That(TornFallsSwitch.OnIn(new[] { "Boat.exe", GreatFallSwitch.Asked }), Is.False);
    }

    [TestCase(0.5f, 1.2f)]
    [TestCase(1.6f, 5.2f)]
    [TestCase(2.5f, 8f)]
    public void EveryThreadLeavesTheLipAndOnlyFalls(float half, float high)
    {
        var fall = Fall(half, high);
        var p = TornFall.Of(fall, 7);
        Assert.That(p.falls && p.tris.All(t => t >= 0 && t < p.at.Count));
        Assert.That(new[] { p.run.Count, p.more.Count, p.way.Count }, Is.All.EqualTo(p.at.Count));
        int across = p.run.Count(r => r.w < TornFall.Mist) / (TornFall.Rows + TornFall.Before + 1);
        var threads = Enumerable.Range(0, p.at.Count).Where(k => p.run[k].w < 1.5f).Where(k => p.run[k].y >= 0f).GroupBy(k => k % across);
        foreach (var thread in threads)
        {
            var rows = thread.GroupBy(k => p.run[k].y).OrderBy(r => r.Key).Select(r => (since: r.Key, down: fall.top - r.Average(k => p.at[k].y), out_: r.Average(k => Vector2.Dot(new Vector2(p.at[k].x, p.at[k].z) - fall.at, fall.way)))).ToList();
            Assert.That(rows[0].down, Is.LessThan(0.1f));
            Assert.That(rows[^1].down, Is.EqualTo(fall.High).Within(0.1f));
            for (int k = 2; k < rows.Count; k++)
            {
                Assert.That(rows[k].down - rows[k - 1].down, Is.GreaterThan(rows[k - 1].down - rows[k - 2].down - 0.006f), "a drop slows");
                Assert.That(rows[k].out_, Is.GreaterThan(rows[k - 1].out_), "a drop goes back into the rock");
            }
        }
    }

    static int Puffs(RiverWater.Piece p) => p.run.Count(r => r.w >= TornFall.Mist && r.w < TornFall.Splash) / 4;

    static float[] HangsAt(RiverWater.Piece p, float share)
    {
        float last = p.run.Where(r => r.w < TornFall.Mist).Max(r => r.y);
        return Enumerable.Range(0, p.run.Count).Where(k => p.run[k].w < TornFall.Mist && Mathf.Abs(p.run[k].y - share * last) < 0.001f * last).OrderBy(k => p.more[k].x).Select(k => p.run[k].x).ToArray();
    }

    [Test]
    public void AGreatFallAndAThinOneDiffer()
    {
        RiverWater.Piece thin = TornFall.Of(Fall(0.4f, 1.3f), 7), great = TornFall.Of(Fall(2.4f, 6f), 7);
        TestContext.Out.WriteLine($"puffs {Puffs(thin)} and {Puffs(great)}, triangles {thin.tris.Count / 3} and {great.tris.Count / 3}");
        Assert.That(Puffs(great), Is.GreaterThan(2 * Puffs(thin)));
        Assert.That(TornFall.Of(Fall(2.4f, 6f), 7).at, Is.EqualTo(great.at));
    }

    [Test]
    public void TheCurtainsOfAFallAreUnlikeEachOther()
    {
        int unlike = 0;
        for (int seed = 1; seed <= 20; seed++)
        {
            var row = HangsAt(TornFall.Of(Fall(2.2f, 5f), seed), 18f / TornFall.Rows);
            var metres = Enumerable.Range(0, row.Length / 6).Select(k => row.Skip(6 * k).Take(6).Average()).ToArray();
            Assert.That(row, Is.All.InRange(0f, 1.8f));
            TestContext.Out?.WriteLine($"{seed}: {string.Join(" ", metres.Select(m => m.ToString("0.00")))}");
            if (metres.Max() > 2.2f * metres.Min() && metres.Max() > 0.75f) unlike++;
        }
        Assert.That(unlike, Is.GreaterThan(15), "of 20 falls, those with a heavy curtain beside a thin one");
    }

    [TestCase(0.5f, 2f)]
    [TestCase(1.6f, 5.2f)]
    [TestCase(8f, 13f)]
    public void ThePoolKnowsWhereTheWaterStrikesAndTheSplashStandsThere(float half, float high)
    {
        var fall = Fall(half, high);
        var p = TornFall.Of(fall, 7);
        float last = p.run.Where(r => r.w < TornFall.Mist).Max(r => r.y);
        int strikes = 0, splashes = 0;
        for (int k = 0; k < p.at.Count; k++)
        {
            bool water = p.run[k].w < TornFall.Mist && p.run[k].y > last - 0.0001f, splash = p.run[k].w >= TornFall.Splash;
            if (!water && !splash) continue;
            var pool = TornFall.PoolUnder(fall, 7, new Vector2(p.at[k].x, p.at[k].z));
            Assert.That(pool.x, Is.InRange(-0.25f, 0.25f + (splash ? 0.3f * TornFall.SplashesTo(fall) : 0f)), "metres before the line of the strike");
            Assert.That(pool.y, Is.EqualTo(p.more[k].x).Within(0.01f), "the same place across, or a boil lies beside its rope");
            Assert.That(pool.w, Is.EqualTo(high).Within(0.001f));
            if (splash) Assert.That(p.at[k].y - fall.foot, Is.InRange(-0.05f, TornFall.SplashesTo(fall)));
            strikes += water ? 1 : 0;
            splashes += splash ? 1 : 0;
        }
        Assert.That(strikes > 10 && splashes > 10);
    }

    [Test]
    public void ASmallFallKeepsItsRopesAWideOrHighOneBreaksUpAndThereIsNoStepBetween()
    {
        Assert.That(new[] { TornFall.Great(Fall(0.45f, 2f)), TornFall.Great(Fall(1.1f, 5.2f)) }, Is.All.EqualTo(0f));
        Assert.That(new[] { TornFall.Great(Fall(8f, 13f)), TornFall.Great(Fall(6f, 3f)), TornFall.Great(Fall(1f, 18f)) }, Is.All.EqualTo(1f));
        for (float k = 0f; k < 1f; k += 0.01f)
        {
            float here = TornFall.Great(Fall(0.45f + 7f * k, 2f + 11f * k)), next = TornFall.Great(Fall(0.45f + 7f * (k + 0.01f), 2f + 11f * (k + 0.01f)));
            Assert.That(next - here, Is.InRange(0f, 0.06f));
        }
        foreach (var fall in new[] { Fall(1.1f, 5.2f), Fall(2.5f, 8f), Fall(8f, 13f) })
        {
            var p = TornFall.Of(fall, 7);
            Assert.That(Enumerable.Range(0, p.at.Count).Where(k => p.run[k].w < TornFall.Mist).Select(k => p.more[k].w), Is.All.EqualTo(TornFall.Great(fall)), "the sheet is told");
        }
    }

    [Test]
    public void ANarrowFallsRopesStandWholeAndSideBySide()
    {
        var fall = Fall(0.45f, 2f);
        float apart = TornFall.RopesApart(fall.High), middle = TornFall.PoolUnder(fall, 7, fall.at).y / apart;
        Assert.That(middle, Is.EqualTo(Mathf.Round(middle)).Within(0.001f), "a rope is cut by the side of the fall");
    }

    [TestCase(0f)]
    [TestCase(0.7f)]
    public void ThePoolIsToldHowBrownTheRiverIs(float peat)
    {
        float told = TornFall.PoolUnder(Fall(1.6f, 5.2f), 7, Vector2.zero, peat).w, brown = Mathf.Floor(told / TornFall.PeatStep);
        Assert.That(brown * 0.1f, Is.EqualTo(peat).Within(0.001f));
        Assert.That(told - brown * TornFall.PeatStep, Is.EqualTo(5.2f).Within(0.001f));
    }

    [Test]
    public void OnlyThePoolUnderAFallChurns()
    {
        var fall = Fall(1.6f, 5.2f);
        Assert.That(TornFall.Churns(fall, fall.at + fall.way * 1.5f), Is.EqualTo(1f));
        Assert.That(TornFall.Churns(fall, fall.at + fall.way * 12f), Is.Zero);
    }

    [Test]
    public void AMoorsFallIsBrownWithPeatAndAnUnknownLandsIsClear()
    {
        Assert.That(TornFall.Peat("moor"), Is.GreaterThan(TornFall.Peat("jungle")));
        Assert.That(new[] { TornFall.Peat("ice"), TornFall.Peat(null) }, Is.All.EqualTo(0f));
        foreach (string biome in new[] { "moor", "ice" })
        {
            var p = TornFall.Of(Fall(1.6f, 5.2f), 7, TornFall.Peat(biome));
            Assert.That(p.run.Select(r => r.w >= TornFall.Splash ? r.w - TornFall.Splash : r.w >= TornFall.Mist ? r.w - TornFall.Mist : r.w), Is.All.EqualTo(TornFall.Peat(biome)).Within(1e-5f));
        }
    }

    [Test]
    public void WhatLiesOverOneLessMInThePictureIsTheShareMOfIt()
    {
        var p = TornPicture.Made();
        Assert.That(TornPicture.Made(), Is.EqualTo(p));
        foreach (float m in new[] { 0.1f, 0.35f, 0.6f, 0.9f })
            Assert.That(Enumerable.Range(0, p.Length / 4).Count(k => p[4 * k] / 255f > 1f - m) * 4f / p.Length, Is.EqualTo(m).Within(0.01f));
    }

    [Test]
    public void ThePictureHasNoSeamAndNoStreak()
    {
        const int Side = TornPicture.Side;
        var p = TornPicture.Made();
        float At(int x, int y) => p[4 * ((y % Side) * Side + x % Side)] / 255f - 0.5f;
        float Step(int x, int right, int down) => (float)Enumerable.Range(0, Side).Average(y => Mathf.Abs(At(x + right, y + down) - At(x, y)));
        Assert.That(Step(Side - 1, 1, 0), Is.LessThan(1.6f * Enumerable.Range(20, 20).Average(x => Step(x, 1, 0))), "a seam");
        foreach (int off in new[] { 3, 8, 16 })
        {
            float Like(int right, int down) => (float)Enumerable.Range(0, Side * Side).Average(k => At(k % Side, k / Side) * At(k % Side + right, k / Side + down));
            Assert.That(Mathf.Abs(Like(off, 0) - Like(0, off)), Is.LessThan(0.012f), $"longer one way than the other at {off} dots");
        }
    }

    [Test]
    public void TheWaterIsOneSheetAndNeverTwoOverEachOther()
    {
        var p = TornFall.Of(Fall(2.4f, 6f), 7);
        int water = p.run.Count(r => r.w < TornFall.Mist);
        var sheet = Enumerable.Range(0, p.tris.Count / 3).Select(t => p.tris.GetRange(3 * t, 3)).Where(t => t.All(k => k < water));
        foreach (var t in sheet)
        {
            Vector2 A = Flat(t[0]), B = Flat(t[1]), C = Flat(t[2]);
            Assert.That((B.x - A.x) * (C.y - A.y) - (B.y - A.y) * (C.x - A.x), Is.LessThan(0f), "the sheet folds over itself");
        }
        Vector2 Flat(int k) => new(p.more[k].x, p.run[k].y);
    }

    [Test]
    public void ThePoolUnderAFallHasNoSlitInIt()
    {
        var land = ValleyIsleDress.Rivered(ValleyIsleDress.Of(IsleFileGroundTests.Isle().Eased(true)).Ground).land;
        var pieces = RiverWater.Whole(land, new RiverThings(land, new Color(0.5f, 0.5f, 0.5f)).stones);
        TestContext.Out.WriteLine("the valley's falls: " + string.Join("; ", land.EveryFall.Select(f => $"{f.half:0.0} by {f.High:0.0} m at {f.at.x:0}:{f.at.y:0} ({TornFall.Great(f):0.00})")));
        int beside = 0;
        foreach (var p in pieces.Where(p => !p.falls))
            for (int t = 0; t < p.tris.Count; t += 3)
            {
                var c = Enumerable.Range(0, 3).Select(k => p.tris[t + k]).ToArray();
                float longest = c.Max(a => c.Max(b => new Vector2(p.at[a].x - p.at[b].x, p.at[a].z - p.at[b].z).magnitude));
                if (c.All(k => p.more[k].w <= 0f)) continue;
                beside++;
                Assert.That(longest, Is.LessThan(RiverWater.Fine * 1.5f), $"a coarse square in the boil at {p.at[c[0]]}");
            }
        Assert.That(beside, Is.GreaterThan(300));
    }
}
