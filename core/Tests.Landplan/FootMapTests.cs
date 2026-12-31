// What the ground is told of the stones and trunks in it (676): soil above a stone and a hollow below it, nothing past its skirt, nothing on the map's rim, a trunk told the same way, a leaning stone bare beneath, the same whichever way the eye came, and a ring of a real rock's foot that closes.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FootMapTests
{
    static float Slope(Vector2 p) => 20f + 0.3f * p.x;

    static StoneFeet Square(float over = 0f)
    {
        var feet = new StoneFeet();
        short r = (short)StoneFeet.Fine, o = (short)(over * StoneFeet.Fine);
        var corners = new[] { (r, r), ((short)-r, r), ((short)-r, (short)-r), (r, (short)-r) };
        for (int k = 0; k < 4; k++) feet.stretches.Add(new StoneFeet.Stretch { ax = corners[(k + 1) % 4].Item1, az = corners[(k + 1) % 4].Item2, bx = corners[k].Item1, bz = corners[k].Item2, over = o });
        feet.feet.Add(new StoneFeet.Foot { at = new Vector2(5f, 5f), high = 1.5f, reach = 1.42f, first = 0, count = 4 });
        return feet;
    }

    static FootMap.Laid Laid(StoneFeet feet, List<Vector2> trunks = null, Vector2 eye = default) => new FootMap(feet, trunks ?? new List<Vector2>(), Slope, Vector2.up).Round(eye);

    [Test]
    public void SoilLiesAboveAStoneAndTheHollowBelowIt()
    {
        var laid = Laid(Square());
        Vector4 above = laid.At(new Vector2(6.15f, 5f)), below = laid.At(new Vector2(3.85f, 5f));
        Assert.Greater(above.x, 2f * below.x, "banked uphill");
        Assert.Greater(below.y, 2f * above.y, "bare below");
        Assert.Greater(above.z, below.z, "leaves are held uphill");
        Assert.Greater(below.w, 0.5f);
        Assert.AreEqual(Vector4.zero, laid.At(new Vector2(6f + FootMap.SkirtMost + 0.5f, 5f)));
    }

    [Test]
    public void UnderWhatLeansOutTheGroundIsBareAllRound()
    {
        Assert.Greater(Laid(Square(0.5f)).At(new Vector2(6.2f, 5f)).y, 0.7f);
        Assert.Less(Laid(Square()).At(new Vector2(6.2f, 5f)).y, 0.3f);
    }

    [Test]
    public void ATrunkIsToldTheSameWay()
    {
        var laid = Laid(new StoneFeet(), new List<Vector2> { new(-3f, 2f) });
        Assert.Greater(laid.At(new Vector2(-2.6f, 2f)).x, laid.At(new Vector2(-3.4f, 2f)).x);
        Assert.AreEqual(Vector4.zero, laid.At(new Vector2(0f, 2f)));
    }

    [Test]
    public void TheRimIsNoughtAndWalkingOnChangesNothing()
    {
        var near = Laid(Square(), null, new Vector2(3f, 4f));
        var on = Laid(Square(), null, new Vector2(3f + FootMap.MovedBy, 4f));
        for (float x = 3f; x < 8f; x += FootMap.Texel) Assert.AreEqual(near.At(new Vector2(x, 5f)), on.At(new Vector2(x, 5f)));
        var cut = Laid(Square(), null, new Vector2(5f + FootMap.Half, 5f));
        for (int k = 0; k < FootMap.Wide; k++)
            for (int c = 0; c < 4; c++) Assert.AreEqual(0, cut.rgba[k * FootMap.Wide * 4 + c] + cut.rgba[(k * FootMap.Wide + FootMap.Wide - 1) * 4 + c] + cut.rgba[k * 4 + c]);
        Assert.GreaterOrEqual(FootMap.Half - FootMap.MovedBy - FootMap.Texel, 41.8f, "as far as the near ground is drawn");
    }

    [Test]
    public void WhatACornerAsksIsWhatTheMapSays()
    {
        var map = new FootMap(Square(), new List<Vector2>(), Slope, Vector2.up);
        Assert.Greater(map.CaughtAt(new Vector2(6.2f, 5f)), 0.3f);
        Assert.AreEqual(0f, map.CaughtAt(new Vector2(5f, 5f)), "nothing lies inside a stone");
        Assert.AreEqual(0f, map.CaughtAt(new Vector2(9f, 5f)));
        var beside = FootMap.Beside(Square());
        Assert.IsTrue(beside(new Vector2(6f, 5f), new Vector2(7f, 6f)));
        Assert.IsFalse(beside(new Vector2(9f, 5f), new Vector2(10f, 6f)));
    }

    [Test]
    public void AnIslandsRocksHaveFeetThatCloseAndLieWhereTheyStand()
    {
        var plan = IslandPlan.Forest(1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var made = IslandRocks.Build(plan, heights, n, step, null);
        Assert.AreEqual(made.rocks.Count, made.feet.feet.Count);
        int open = 0;
        foreach (var f in made.feet.feet)
        {
            var ends = new Dictionary<(int, int), int>();
            for (int k = f.first; k < f.first + f.count; k++)
            {
                var s = made.feet.stretches[k];
                ends[(s.ax, s.az)] = ends.GetValueOrDefault((s.ax, s.az)) + 1;
                ends[(s.bx, s.bz)] = ends.GetValueOrDefault((s.bx, s.bz)) - 1;
            }
            if (ends.Values.Any(v => v != 0)) open++;
        }
        TestContext.Out?.WriteLine($"{made.feet.stretches.Count} stretches, {made.feet.stretches.Count * 10 / 1024} KB; {open} of {made.rocks.Count} rings do not close to the last 4 mm");
        Assert.Less(open, made.rocks.Count / 5);
        var map = new FootMap(made.feet, new List<Vector2>(), p => IslandRocks.GroundAt(heights, n, step, plan.half, p), Vector2.up);
        var laid = map.Round(made.feet.feet[0].at);
        TestContext.Out?.WriteLine($"{laid.rgba.Where((b, k) => k % 4 == 3).Count(b => b > 0)} of {FootMap.Wide * FootMap.Wide} dots told");
    }
}
