using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The home island and the wreck island from far off (B164, IslandFar) in the core and the Editor: each far shape stands as high as its palms' tops over the groves and as its ground elsewhere, nothing of it under the sea, pale sand at the shore, green ground and dark palms, cheap to draw, the same every run (D2).
public class IslandFarTests
{
    const int Seed = 1;
    static readonly Dictionary<bool, (ForestFar.Shape shape, List<PalmGroves.Palm> palms)> made = new();

    static IslandPlan Plan(bool home) => home ? IslandPlan.Home(Seed) : IslandPlan.Wreck(Seed);

    static (ForestFar.Shape shape, List<PalmGroves.Palm> palms) Shape(bool home)
    {
        if (made.TryGetValue(home, out var m)) return m;
        var palms = PalmGroves.Place(Plan(home), Seed);
        return made[home] = (IslandFar.Make(Plan(home), palms), palms);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void ThePalmsStandOnTheGround(bool home)
    {
        var (s, palms) = Shape(home);
        var plan = Plan(home);
        int over = 0;
        foreach (var p in palms)
        {
            var c = p.Crown;
            int i = Mathf.RoundToInt((c.x + plan.half) / s.step), j = Mathf.RoundToInt((c.y + plan.half) / s.step);
            if (s.verts[j * s.n + i].y > p.at.y + p.height * 0.7f) over++;
        }
        TestContext.Out?.WriteLine($"{(home ? "home" : "wreck")}: {over} of {palms.Count} palms' crowns stand on the far shape; highest {s.highest:0.0} m (the ground's {plan.peak:0.0}); {s.verts.Length} points, {s.tris.Length / 3} triangles");
        Assert.That(palms.Count, Is.GreaterThan(0));
        Assert.That(over, Is.GreaterThan(palms.Count * 0.9f));
        Assert.That(s.tris.Length / 3, Is.LessThan(60000));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void SandAtTheShoreGreenInlandNothingUnderTheSea(bool home)
    {
        var (s, _) = Shape(home);
        int sand = 0, green = 0, palms = 0;
        foreach (var c in s.colors)
        {
            if (c.Equals(IslandFar.Sand)) sand++;
            else if (c.g > c.r && c.g >= IslandFar.Palms.g - 1e-4f && c.r <= IslandFar.PalmsLit.r + 1e-4f) palms++;
            else if (c.g > c.b) green++;
        }
        foreach (var v in s.verts) Assert.That(v.y, Is.GreaterThanOrEqualTo(ForestFar.Under));
        TestContext.Out?.WriteLine($"{(home ? "home" : "wreck")}: {sand} points of sand, {green} of ground, {palms} of palms");
        Assert.That(sand, Is.GreaterThan(50));
        Assert.That(palms, Is.GreaterThan(20));
        if (home) Assert.That(green, Is.GreaterThan(200));
    }

    [Test]
    public void TheSameEveryRun()
    {
        var a = Shape(true).shape;
        var b = IslandFar.Make(Plan(true), PalmGroves.Place(Plan(true), Seed));
        Assert.That(b.verts.Length, Is.EqualTo(a.verts.Length));
        for (int k = 0; k < a.verts.Length; k += 97)
        {
            Assert.That(b.verts[k], Is.EqualTo(a.verts[k]));
            Assert.That(b.colors[k], Is.EqualTo(a.colors[k]));
        }
    }

    [Test]
    public void OnlyTheHomeAndWreckIslands()
    {
        Assert.That(IslandFar.IsSeen(IslandPlan.Home(Seed), Seed), Is.True);
        Assert.That(IslandFar.IsSeen(IslandPlan.Wreck(Seed), Seed), Is.True);
        Assert.That(IslandFar.IsSeen(IslandPlan.Forest(Seed), Seed), Is.False);
    }
}
