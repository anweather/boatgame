// What the sun meets first of what throws a shade (602): the near side of a box and the floor beside a table, never the far side or what lies under the board; a leaf from both sides, a thing smaller than the dots it is looked for with too; and the stretches of the sun's path hand out just that, by day and never by a moon off its way. It counts the sheets every look shares, so no other fixture may look beside it.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class SunMeetsTests
{
    static readonly int[] Sides = { 0, 1, 3, 0, 3, 2, 4, 6, 7, 4, 7, 5, 0, 4, 5, 0, 5, 1, 2, 3, 7, 2, 7, 6, 0, 2, 6, 0, 6, 4, 1, 5, 7, 1, 7, 3 };

    static ShadeCells.Skin Box(Vector3 lo, Vector3 hi)
    {
        var at = Enumerable.Range(0, 8).Select(k => new Vector3((k & 4) == 0 ? lo.x : hi.x, (k & 2) == 0 ? lo.y : hi.y, (k & 1) == 0 ? lo.z : hi.z)).ToList();
        var tris = new List<int>();
        for (int t = 0; t < Sides.Length; t += 3)
        {
            Vector3 a = at[Sides[t]], b = at[Sides[t + 1]], c = at[Sides[t + 2]];
            bool outward = Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f - (lo + hi) * 0.5f) > 0f;
            tris.AddRange(outward ? new[] { Sides[t], Sides[t + 1], Sides[t + 2] } : new[] { Sides[t], Sides[t + 2], Sides[t + 1] });
        }
        return new ShadeCells.Skin(at, tris, false);
    }

    static List<SunMeets.Part> Parts(params ShadeCells.Skin[] skins) => new ShadeCells(skins).cells.Select(c => new SunMeets.Part(c.shapes[0].at, c.shapes[0].ways, c.shapes[0].tris)).ToList();

    static IEnumerable<Vector3> Middles(List<SunMeets.Part> parts, bool[][] met) => parts.SelectMany((p, k) => Enumerable.Range(0, met[k].Length).Where(t => met[k][t]).Select(t => (p.at[p.tris[3 * t]] + p.at[p.tris[3 * t + 1]] + p.at[p.tris[3 * t + 2]]) / 3f));

    [Test]
    public void OfABoxOnlyTheSidesTowardTheSun()
    {
        var parts = Parts(Box(Vector3.zero, Vector3.one));
        Assert.AreEqual(2, SunMeets.First(parts, new[] { Vector3.up }).Sum(m => m.Count(x => x)));
        Assert.AreEqual(6, SunMeets.First(parts, new[] { new Vector3(1f, 1f, 1f) }).Sum(m => m.Count(x => x)));
        Assert.AreEqual(4, SunMeets.First(parts, new[] { new Vector3(1f, 1f, 0f), new Vector3(0.5f, 1f, 0f) }).Sum(m => m.Count(x => x)));
    }

    [Test]
    public void WhatLiesUnderABoardIsNotMetAndWhatStandsBesideItIs()
    {
        var parts = Parts(Box(new Vector3(0f, 1f, 0f), new Vector3(2f, 1.1f, 2f)), Box(new Vector3(0.9f, 0f, 0.9f), new Vector3(1.1f, 0.2f, 1.1f)), Box(new Vector3(3f, 0f, 0.9f), new Vector3(3.2f, 0.2f, 1.1f)));
        var met = Middles(parts, SunMeets.First(parts, new[] { Vector3.up })).ToList();
        Assert.AreEqual(4, met.Count);
        Assert.IsFalse(met.Any(m => m.x < 2f && m.y < 1f), "the box under the board");
        Assert.AreEqual(2, met.Count(m => m.x > 3f));
        var low = Middles(parts, SunMeets.First(parts, new[] { new Vector3(-1f, 0.2f, 0f) })).ToList();
        Assert.IsTrue(low.Any(m => m.x is > 0.8f and < 1.2f && m.y < 0.3f), "a low sun looks in under the board");
    }

    [Test]
    public void ALeafIsMetFromBothSidesAndSoIsWhatIsSmallerThanADot()
    {
        var leaf = new ShadeCells.Skin(new[] { new Vector3(0f, 0f, 0f), new Vector3(0.3f, 0f, 0f), new Vector3(0f, 0f, 0.3f) }, new[] { 0, 1, 2 }, false);
        foreach (var way in new[] { Vector3.up, Vector3.down }) Assert.AreEqual(1, SunMeets.First(Parts(leaf), new[] { way }).Sum(m => m.Count(x => x)));
        float small = SunMeets.Dot * 0.2f;
        Assert.AreEqual(2, SunMeets.First(Parts(Box(Vector3.zero, Vector3.one * small)), new[] { Vector3.up }).Sum(m => m.Count(x => x)));
    }

    [Test]
    public void AThinTwigHalfUnderABoardIsStillMet()
    {
        for (float across = 0f; across < SunMeets.Dot; across += SunMeets.Dot / 7f)
        {
            var parts = Parts(Box(new Vector3(0f, 1f, 0f), new Vector3(2f, 1.1f, 2f)), Box(new Vector3(1.65f, 0f, 1f + across), new Vector3(2.2f, 0.005f, 1.005f + across)));
            Assert.AreEqual(2, Middles(parts, SunMeets.First(parts, new[] { Vector3.up })).Count(m => m.y < 1f), $"{across}");
        }
    }

    static Vector3 Sun(float hour) => new(-Mathf.Sin((hour - 12f) * 15f * Mathf.Deg2Rad), Mathf.Cos((hour - 12f) * 15f * Mathf.Deg2Rad), 0f);

    [Test]
    public void AStretchHoldsWhatIsMetInItAndTheMoonIsInNone()
    {
        var cells = new ShadeCells(new[] { Box(Vector3.zero, Vector3.one) }).cells;
        var stretches = new SunStretches(cells, Sun);
        Assert.AreEqual(-1, stretches.Of(Sun(9.5f)), "not looked for yet");
        Assert.AreEqual(3, stretches.Next(Sun(9.5f)), "the sun's own hour is looked for first");
        for (int s = stretches.Next(Sun(9.5f)); s >= 0; s = stretches.Next(Sun(9.5f))) stretches.Make(s);
        stretches.Made();
        for (float hour = 6f; hour <= 18f; hour += 0.05f)
        {
            int s = stretches.Of(Sun(hour));
            Assert.GreaterOrEqual(s, 0, $"{hour} h");
            Assert.LessOrEqual(Math.Abs(s + 6.5f - hour), 0.56f, $"{hour} h");
        }
        Assert.AreEqual(-1, stretches.Of(Quaternion.Euler(8f, 0f, 0f) * Sun(12.5f)));
        Assert.AreEqual(-1, stretches.Of(Vector3.down));
        var (only, triangles) = stretches.Kept(stretches.Of(Sun(9f)), 1, 0, 0, false);
        Assert.AreEqual(4, triangles);
        Assert.AreEqual(4, Enumerable.Range(0, 12).Count(t => SunStretches.Has(only, t)));
        Assert.IsNull(stretches.Kept(-1, 1, 0, 0, false).only, "all of it");
    }

    [Test]
    public void TheMoonsNextHourIsFoundFromWhereItStandsAndTheOneAfterBeforeItIsNeeded()
    {
        var cells = new ShadeCells(new[] { Box(Vector3.zero, Vector3.one), Box(new Vector3(2f, 0.3f, 0f), new Vector3(2.4f, 0.35f, 0.7f)) }).cells;
        var parts = ShadeCells.Whole(cells);
        var stretches = new SunStretches(cells, Sun);
        for (int s = stretches.Next(Vector3.up); s >= 0; s = stretches.Next(Vector3.up)) stretches.Make(s);
        stretches.Made();
        Assert.AreEqual(-1, stretches.Ahead(Sun(10f)), "the sun's own path is known");
        var tipped = Quaternion.Euler(9f, 0f, 0f);
        int whole = 0;
        for (float hour = 7f; hour < 17f; hour += 0.05f)
        {
            var moon = tipped * Sun(hour);
            int now = stretches.Of(moon);
            if (now < 0) whole++;
            else if (now >= SunStretches.Count && Mathf.Abs(hour * 2f - Mathf.Round(hour * 2f)) < 0.01f)
            {
                var met = SunMeets.First(parts, new[] { moon });
                for (int k = 0; k < parts.Count; k++)
                    for (int t = 0; t < met[k].Length; t++)
                        if (met[k][t]) Assert.IsTrue(SunStretches.Has(stretches.Kept(now, cells.Count, 0, parts[k].square, k % 2 == 1).only, t), $"{hour} h, part {k}, triangle {t}");
            }
            int next = stretches.Ahead(moon);
            if (next >= 0) stretches.Make(next);
        }
        Assert.LessOrEqual(whole, 1, "all is thrown only until the first hour of it is found");
        Assert.AreEqual(-1, stretches.Ahead(new Vector3(0.9f, -0.2f, 0f)), "nothing is looked for under the horizon");
    }

    static int SheetsAfter(int looks, int atOnce)
    {
        SunMeets.LetGo();
        System.Threading.Tasks.Parallel.For(0, atOnce, _ =>
        {
            for (int k = 1; k <= looks; k++) SunMeets.First(Parts(Box(Vector3.zero, new Vector3(0.1f * k, 0.1f, 0.1f))), new[] { Vector3.up });
        });
        return SunMeets.Kept;
    }

    [Test]
    public void AWiderLookReplacesTheNarrowerSheetInsteadOfPilingOnIt() => Assert.That(SheetsAfter(60, 1), Is.EqualTo(1));

    [Test]
    public void ManyLookingAtOnceKeepNoMoreSheetsThanLookers() => Assert.That(SheetsAfter(60, 8), Is.LessThanOrEqualTo(8));

    [Test]
    public void NoSheetIsKeptOnceTheyAreLetGo()
    {
        SheetsAfter(5, 1);
        SunMeets.LetGo();
        Assert.That(SunMeets.Kept, Is.Zero);
    }
}
