using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The islands from far off (B164, B168, IslandFar) in the core and the Editor: the home island and the wreck island each far shape stands as high as its palms' tops over the groves and as its ground elsewhere, nothing of it under the sea, pale sand at the shore, green ground and dark palms, cheap to draw, the same every run (D2); and every other island near has one too, packed to the points its triangles use.
public class IslandFarTests
{
    const int Seed = 1;
    static readonly Dictionary<bool, (ForestFar.Shape shape, List<IslandSeen.Palm> palms)> made = new();

    static IslandSeen Plan(bool home) => new(home ? IslandPlan.Home(Seed) : IslandPlan.Wreck(Seed));

    static (ForestFar.Shape shape, List<IslandSeen.Palm> palms) Shape(bool home)
    {
        if (made.TryGetValue(home, out var m)) return m;
        var palms = Plan(home).Palms(Seed);
        return made[home] = (IslandFar.Make(Plan(home), palms), palms);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void ThePalmsStandOnTheGround(bool home)
    {
        var (s, palms) = Shape(home);
        var plan = Plan(home);
        int over = 0;
        var tips = new HashSet<Vector3>(s.verts);
        foreach (var p in palms)
        {
            var c = p.Crown;
            int i = Mathf.RoundToInt((c.x + plan.half) / s.step), j = Mathf.RoundToInt((c.y + plan.half) / s.step);
            if (s.things == null ? s.verts[j * s.n + i].y > p.at.y + p.height * 0.7f : tips.Contains(new Vector3(c.x, p.at.y + p.height, c.y))) over++;
        }
        TestContext.Out?.WriteLine($"{(home ? "home" : "wreck")}: {over} of {palms.Count} palms' crowns stand on the far shape; highest {s.highest:0.0} m (the ground's {plan.peak:0.0}); {s.verts.Length} points, {s.tris.Length / 3} triangles");
        Assert.That(palms.Count, Is.GreaterThan(0));
        Assert.That(over, Is.GreaterThan(palms.Count * 0.9f));
        Assert.That(s.tris.Length / 3, Is.LessThan(home ? 180000 : 60000));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void SandAtTheShoreGreenInlandNothingUnderTheSea(bool home)
    {
        var (s, _) = Shape(home);
        int sand = 0, green = 0, palms = (s.things?.Length ?? 0) / 3;
        foreach (var c in s.colors)
        {
            if (c.Equals(IslandFar.Sand)) sand++;
            else if (s.things == null && Mathf.Abs(c.r / c.g - IslandFar.Fronds.r / IslandFar.Fronds.g) < 1e-3f) palms++;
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
        var b = IslandFar.Make(Plan(true), Plan(true).Palms(Seed));
        Assert.That(b.verts.Length, Is.EqualTo(a.verts.Length));
        for (int k = 0; k < a.verts.Length; k += 97)
        {
            Assert.That(b.verts[k], Is.EqualTo(a.verts[k]));
            Assert.That(b.colors[k], Is.EqualTo(a.colors[k]));
        }
    }

    [Test]
    public void EveryIslandNearHasOnePackedToWhatItDraws()
    {
        var near = new List<IslandSeen>();
        var wanted = new List<IslandSeen>();
        Reach.Wanted(Seed, IslandPlan.Home(Seed).DockHead, 2f, near, wanted);
        int made = 0;
        foreach (var p in wanted)
        {
            if (p.Tall || made >= 8) continue;
            var whole = IslandFar.For(p, Seed);
            var packed = whole.Packed();
            Assert.That(packed.tris.Length, Is.EqualTo(whole.tris.Length), $"{p.kind} at {p.centre}");
            Assert.That(packed.tris.Length, Is.GreaterThan(0), $"{p.kind} at {p.centre}: no dry land");
            var used = new bool[packed.verts.Length];
            foreach (int v in packed.tris) used[v] = true;
            foreach (bool u in used) Assert.That(u, Is.True);
            for (int k = 0; k < whole.tris.Length; k += 7)
            {
                Assert.That(packed.verts[packed.tris[k]], Is.EqualTo(whole.verts[whole.tris[k]]));
                Assert.That(packed.colors[packed.tris[k]], Is.EqualTo(whole.colors[whole.tris[k]]));
            }
            TestContext.Out?.WriteLine($"{p.kind} {(p.centre - IslandPlan.Home(Seed).DockHead).magnitude / 1000f:0.0} km off: {packed.tris.Length / 3} triangles, {packed.verts.Length} of {whole.verts.Length} points kept, {packed.highest:0.0} m high");
            made++;
        }
        Assert.That(made, Is.EqualTo(8));
    }
}
