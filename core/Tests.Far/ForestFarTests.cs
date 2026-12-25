using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The forest island from far off (B148, ForestFar) in the core and the Editor: its far shape stands as high as its trees' tops over the forest and as its ground elsewhere, nothing of it under the sea, dark forest and grey rock where the plan has them, the same every run (D2); and its seabirds (Colony): boobies roosting on its weather cliffs in a big colony, terns and frigatebirds in its trees, no hawk.
public class ForestFarTests
{
    const int Seed = 1;
    static ForestFar.Shape made;
    static List<ForestTrees.Tree> trees;

    static IslandPlan Plan => IslandPlan.Forest(Seed);

    static IslandSeen Seen => new(Plan);

    static ForestFar.Shape Shape()
    {
        if (made != null) return made;
        trees = ForestTrees.Place(Plan);
        return made = ForestFar.Make(Seen, Seen.Trees());
    }

    [Test]
    public void TheCanopyStandsOnTheForest()
    {
        var s = Shape();
        var plan = Plan;
        int over = 0, counted = 0;
        foreach (var t in trees)
        {
            if (t.kind != ForestTrees.Kind.Timber) continue;
            int i = Mathf.RoundToInt((t.foot.x + plan.half) / s.step), j = Mathf.RoundToInt((t.foot.z + plan.half) / s.step);
            float ground = plan.Height(plan.centre + new Vector2(t.foot.x, t.foot.z));
            counted++;
            if (s.verts[j * s.n + i].y > ground + 15f) over++;
        }
        TestContext.Out?.WriteLine($"{over} of {counted} timber trees under a canopy over 15 m above the ground; highest {s.highest:0} m; {s.verts.Length} points, {s.tris.Length / 3} triangles");
        Assert.That(over, Is.GreaterThan(counted * 0.9f));
        Assert.That(s.highest, Is.InRange(Plan.tall.highest + 20f, Plan.tall.highest + 40f));
    }

    [Test]
    public void NothingUnderTheSeaAndCheap()
    {
        var s = Shape();
        foreach (var v in s.verts) Assert.That(v.y, Is.GreaterThanOrEqualTo(ForestFar.Under));
        Assert.That(s.tris.Length / 3, Is.LessThan(60000));
        int[] used = new int[s.verts.Length];
        foreach (int k in s.tris) used[k]++;
        int wet = 0;
        for (int k = 0; k < s.verts.Length; k++) if (used[k] > 0 && s.verts[k].y <= ForestFar.Under) wet++;
        Assert.That(wet, Is.LessThan(s.verts.Length / 4));
    }

    [Test]
    public void DarkForestAndGreyRock()
    {
        var s = Shape();
        int forest = 0, rock = 0;
        foreach (var c in s.colors)
        {
            if (c.g > c.r && c.g <= ForestFar.ForestLit.g + 1e-4f) forest++;
            if (Mathf.Abs(c.r - c.g) < 0.002f && c.r >= ForestFar.Rock.r - 1e-4f) rock++;
        }
        TestContext.Out?.WriteLine($"{forest} points of forest, {rock} of rock");
        Assert.That(forest, Is.GreaterThan(1000));
        Assert.That(rock, Is.GreaterThan(100));
        foreach (var c in s.colors) Assert.That(c.r + c.g + c.b, Is.LessThan(0.3f));
    }

    [Test]
    public void TheSameEveryRun()
    {
        var a = Shape();
        var b = ForestFar.Make(Seen, Seen.Trees());
        Assert.That(b.verts.Length, Is.EqualTo(a.verts.Length));
        for (int k = 0; k < a.verts.Length; k += 97) Assert.That(b.verts[k], Is.EqualTo(a.verts[k]));
    }

    [Test]
    public void SeabirdsRoostOnItsCliffs()
    {
        var list = new List<Colony>();
        Colony.Of(Plan, list);
        Colony booby = null;
        foreach (var c in list)
        {
            Assert.That(c.kind.hunter, Is.False);
            if (c.kind == BirdKind.Booby) booby = c;
        }
        Assert.That(booby, Is.Not.Null);
        Plan.Shape(new Vector2(booby.roost.x, booby.roost.z), out _, out float rock, out _);
        TestContext.Out?.WriteLine($"{list.Count} colonies; boobies {booby.count} at {booby.roost} (rock {rock:0.00})");
        Assert.That(rock, Is.GreaterThan(0.5f));
        Assert.That(booby.roost.y, Is.InRange(Colony.CliffLow, Colony.CliffHigh));
        Assert.That(booby.count, Is.GreaterThanOrEqualTo(BirdKind.Booby.fewest * Colony.CliffColony));
    }
}
