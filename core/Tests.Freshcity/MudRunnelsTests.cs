using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The runnels in the open mud (MudRunnels, #1819), on the muddiest of the green downs' islands: each runs on into the next until it ends at water or at the lowest of its mud, so none closes; each begins thin and never narrows on its way; some join; and the squares kept answer where one runs, and nought where none is near.
public sealed class MudRunnelsTests
{
    static readonly System.Lazy<(FreshLand land, MudRunnels runnels)> made = new(() =>
    {
        var recipe = CityRecipes.Kept("chalk");
        recipe.land.DirtStays = true;
        var land = new FreshLand(FreshIsland.Shape(recipe.land, Muddiest), new Vector2(0.6f, 0.8f), recipe);
        float half = land.worn.wide * land.worn.cell * 0.5f;
        return (land, MudRunnels.Of(-Vector2.one * half, half * 2f, land.left.Mud, p => land.worn[p], land.left.Bare, 21));
    });

    const int Muddiest = 7;

    static List<MudRunnels.Run> Lines => made.Value.runnels.lines;

    [Test]
    public void NoneClosesInARingAndEachWidensToItsEnd()
    {
        Assert.That(Lines.Count, Is.GreaterThan(200));
        for (int k = 0; k < Lines.Count; k++)
        {
            Assert.That(Lines[k].next, Is.LessThan(k), "each runs into one nearer the water, so none comes back");
            Assert.That(Lines[k].toHalf, Is.GreaterThanOrEqualTo(Lines[k].half));
            if (Lines[k].next >= 0) Assert.That(Lines[Lines[k].next].from, Is.EqualTo(Lines[k].to));
        }
        var into = Lines.Where(l => l.next >= 0).GroupBy(l => l.next).ToDictionary(g => g.Key, g => g.Count());
        Assert.That(into.Values.Count(n => n > 1), Is.GreaterThan(20), "runnels that join");
        Assert.That(Enumerable.Range(0, Lines.Count).Where(k => !into.ContainsKey(k)).Average(k => Lines[k].half), Is.LessThan(0.09f), "their beginnings");
    }

    [Test]
    public void MostThatReachTheShoreEndInTheSea()
    {
        var ends = Lines.Where(l => l.next < 0 && made.Value.land.worn[l.from] < 0.3f).ToList();
        Assert.That(ends.Count, Is.GreaterThan(3));
        Assert.That(ends.Count(l => made.Value.land.worn[l.to] < 0.02f) / (float)ends.Count, Is.GreaterThan(0.8f));
    }

    [Test]
    public void TheSquaresSayWhereOneRuns()
    {
        var runnels = made.Value.runnels;
        var broad = Lines.Where(l => l.half > 0.12f).ToList();
        Assert.That(broad.Count(l => runnels.Runs(Vector2.Lerp(l.from, l.to, 0.5f)) > 0.4f) / (float)broad.Count, Is.GreaterThan(0.95f));
        for (int k = 0; k < Lines.Count; k += 7)
            for (int a = 0; a < 8; a++)
            {
                var p = Lines[k].from + new Vector2(Mathf.Cos(a * Mathf.PI / 4f), Mathf.Sin(a * Mathf.PI / 4f)) * 0.9f;
                if (Lines.Min(l => Off(l, p) - l.toHalf) > 0.35f) Assert.That(runnels.Runs(p), Is.LessThan(0.3f), $"{p}");
            }
        Assert.That(runnels.dots.Length + runnels.at.Length, Is.LessThan(5 * 512 * 1024));
        TestContext.Out?.WriteLine($"{Lines.Count} stretches, {(runnels.dots.Length + runnels.at.Length) / 1024} KB");
    }

    static float Off(MudRunnels.Run l, Vector2 p)
    {
        var ab = l.to - l.from;
        return (l.from + ab * Mathf.Clamp01(Vector2.Dot(p - l.from, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)) - p).magnitude;
    }
}
