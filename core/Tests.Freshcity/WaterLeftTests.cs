using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What the water left as an island's ground keeps it (WaterLeft, #1819), on the chalk city's island: At tells what the sum laid there, every boulder stands where boulders lie, none stands in a row or on a grid and the same land gives the same ones, no cobble lies outside a bare bed, the ground keeps its look where nothing lies, and with the switch off the island holds nothing.
public sealed class WaterLeftTests
{
    static FreshLand Land(bool stays)
    {
        var recipe = CityRecipes.Kept("chalk");
        recipe.land.DirtStays = stays;
        return new FreshLand(FreshIsland.Shape(recipe.land, recipe.seed), new Vector2(0.6f, 0.8f), recipe);
    }

    static readonly System.Lazy<FreshLand> Kept = new(() => Land(true));

    static WaterLeft Left => Kept.Value.left;

    [Test]
    public void OffNothingIsKept() => Assert.That(Land(false).left, Is.Null);

    [Test]
    public void AtTellsWhatTheSumLaidThere()
    {
        var dirt = Kept.Value.dirt;
        for (int c = 0; c < dirt.ground.Length; c += 37)
        {
            if (c % Left.wide >= Left.wide - 1 || c / Left.wide >= Left.wide - 1) continue;
            var said = Left.At(Left.from + new Vector2(c % Left.wide, c / Left.wide) * Left.cell);
            Assert.That(said.gravel, Is.EqualTo(Mathf.Min(255f * WaterLeft.Step, dirt.lying[LongAges.Gravel][c] / (float)WaterCuts.One)).Within(WaterLeft.Step));
            Assert.That(said.mud, Is.EqualTo(Mathf.Min(255f * WaterLeft.Step, dirt.lying[LongAges.Mud][c] / (float)WaterCuts.One)).Within(WaterLeft.Step));
        }
    }

    [Test]
    public void ABoulderStandsWhereBouldersLieAndNoneInARow()
    {
        var big = Left.stones.Where(s => s.z >= WaterLeft.Boulder).ToList();
        TestContext.Out?.WriteLine($"{big.Count} boulders, {Left.stones.Count - big.Count} smaller stones");
        Assert.That(big.Count, Is.InRange(5, 200));
        foreach (var s in big) Assert.That(Enumerable.Range(0, 49).Max(k => Left.At(new Vector2(s.x + (k % 7 - 3) * 2f, s.y + (k / 7 - 3) * 2f)).boulders), Is.GreaterThan(0f), $"a boulder at {s}");
        Assert.That(big.Select(s => Mathf.RoundToInt(Mathf.Repeat(s.x, 4f) * 5f)).Distinct().Count(), Is.GreaterThan(4));
        Assert.That(Land(true).left.stones, Is.EqualTo(Left.stones));
    }

    [Test]
    public void NoSmallStoneLiesOutsideABareBedOrByABoulder()
    {
        var big = Left.stones.Where(s => s.z >= WaterLeft.Boulder).ToList();
        foreach (var s in Left.stones.Where(s => s.z < WaterLeft.Boulder))
            Assert.That(Left.Bare(new Vector2(s.x, s.y)) > 0f || big.Any(b => new Vector2(b.x - s.x, b.y - s.y).magnitude < 8f) || Left.At(new Vector2(s.x, s.y)).boulders > 0f, $"a stone at {s}");
    }

    [Test]
    public void WhereNothingLiesTheGroundKeepsItsLook()
    {
        var turf = new Color(0.1f, 0.2f, 0.05f, 2f);
        int kept = 0, changed = 0;
        for (int c = 0; c < Left.bare.Length; c += 11)
        {
            if (c % Left.wide >= Left.wide - 1 || c / Left.wide >= Left.wide - 1) continue;
            var p = Left.from + new Vector2(c % Left.wide, c / Left.wide) * Left.cell;
            float sand = 0f;
            var drawn = Left.Painted(p, MadeLook.Low, turf, new Color(0.5f, 0.5f, 0.5f), new Color(0.2f, 0.15f, 0.1f), ref sand, out var kinds);
            if (Left.At(p).Deep <= 0f && Left.Bare(p) <= 0f)
            {
                Assert.That(drawn, Is.EqualTo(turf));
                Assert.That(kinds, Is.EqualTo(Vector2.zero));
                kept++;
            }
            else if (!drawn.Equals(turf)) changed++;
        }
        Assert.That(kept, Is.GreaterThan(1000));
        Assert.That(changed, Is.GreaterThan(100));
    }
}
