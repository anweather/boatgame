using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The forest island from far off (B148, #1762, ForestFar) in the core and the Editor: its far shape is its bare ground in the ground's own colours with every standing tree on it by itself, leaves over a trunk, shut from below so nobody who flies under them sees the sky through a crown; nothing of it under the sea, grey rock and brown floor where the plan has them, the same every run (D2); and its seabirds (Colony): boobies roosting on its weather cliffs in a big colony, terns and frigatebirds in its trees, no hawk.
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
        return made = ForestFar.Make(Seen, Seen.Trees(), Seed);
    }

    [Test]
    public void EveryTreeStandsByItselfOnBareGround()
    {
        var s = Shape();
        var plan = Plan;
        for (int k = 0; k < s.n * s.n; k++)
            Assert.That(s.verts[k].y, Is.EqualTo(Mathf.Max(plan.Height(plan.centre + new Vector2(s.verts[k].x, s.verts[k].z)), ForestFar.Under)).Within(0.01f), "the ground is the plan's, with no canopy laid over it");
        var leaves = new Dictionary<(int, int), float>();
        for (int k = s.n * s.n; k < s.verts.Length; k++)
        {
            var square = (Mathf.FloorToInt(s.verts[k].x / 8f), Mathf.FloorToInt(s.verts[k].z / 8f));
            if (!leaves.TryGetValue(square, out float high) || s.verts[k].y > high) leaves[square] = s.verts[k].y;
        }
        int standing = 0, met = 0;
        foreach (var t in trees)
        {
            if (!ForestTrees.Standing(t.kind)) continue;
            standing++;
            float high = float.MinValue;
            for (int x = -1; x <= 1; x++)
                for (int z = -1; z <= 1; z++)
                    if (leaves.TryGetValue((Mathf.FloorToInt(t.tip.x / 8f) + x, Mathf.FloorToInt(t.tip.z / 8f) + z), out float there)) high = Mathf.Max(high, there);
            if (high > t.tip.y - 4f) met++;
        }
        TestContext.Out?.WriteLine($"{met} of {standing} trees with leaves at their tops; highest {s.highest:0} m; {s.verts.Length} points, {s.tris.Length / 3} triangles");
        Assert.That(met, Is.GreaterThan(standing * 0.98f));
        Assert.That(s.highest, Is.InRange(Plan.tall.highest + 20f, Plan.tall.highest + 42f));
    }

    [Test]
    public void ACrownIsShutFromBelow()
    {
        var s = Shape();
        var tops = new int[trees.Count];
        for (int k = 0; k < s.things.Length; k += 3)
        {
            Vector3 a = s.verts[s.things[k]], b = s.verts[s.things[k + 1]], c = s.verts[s.things[k + 2]];
            int tree = s.crownOf[s.things[k] - s.n * s.n];
            if (tree >= 0 && Vector3.Cross(b - a, c - a).y < 0f) tops[tree]++;
        }
        int all = 0, shut = 0;
        foreach (var t in trees)
        {
            if (!ForestTrees.Standing(t.kind)) continue;
            if (tops[all++] >= ForestHeaps.Many(t.kind)) shut++;
        }
        Assert.That(shut, Is.GreaterThan(all * 0.98f), $"{shut} of {all}");
    }

    [Test]
    public void NothingUnderTheSeaAndCheap()
    {
        var s = Shape();
        foreach (var v in s.verts) Assert.That(v.y, Is.GreaterThanOrEqualTo(ForestFar.Under));
        Assert.That(s.tris.Length / 3, Is.LessThan(80000));
        int[] used = new int[s.verts.Length];
        foreach (int k in s.tris) used[k]++;
        int wet = 0;
        for (int k = 0; k < s.verts.Length; k++) if (used[k] > 0 && s.verts[k].y <= ForestFar.Under) wet++;
        Assert.That(wet, Is.LessThan(s.verts.Length / 4));
    }

    [Test]
    public void BrownFloorGreyRockAndGreenLeaves()
    {
        var s = Shape();
        int floor = 0, rock = 0, leaves = 0;
        for (int k = 0; k < s.colors.Length; k++)
        {
            var c = s.colors[k];
            if (k >= s.n * s.n) leaves += c.g > c.r && c.g > c.b ? 1 : 0;
            else if (s.verts[k].y > 1f && c.r > c.g * 1.2f && c.g > c.b * 1.2f) floor++;
            else if (s.verts[k].y > 1f && Mathf.Abs(c.r - c.g) < 0.012f && Mathf.Abs(c.b - c.g) < 0.015f) rock++;
        }
        TestContext.Out?.WriteLine($"{floor} points of forest floor, {rock} of rock, {leaves} of leaves");
        Assert.That(floor, Is.GreaterThan(1000));
        Assert.That(rock, Is.GreaterThan(100));
        Assert.That(leaves, Is.GreaterThan(20000));
    }

    [Test]
    public void TheSameEveryRun()
    {
        var a = Shape();
        var b = ForestFar.Make(Seen, Seen.Trees(), Seed);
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
