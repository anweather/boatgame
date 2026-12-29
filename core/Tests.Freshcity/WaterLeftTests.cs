using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What the water left as an island's ground keeps it (WaterLeft, #1819), on the chalk city's island: At tells what the sum laid there, every boulder stands where boulders lie, none stands in a row or on a grid and the same land gives the same ones, no cobble lies outside a bare bed, the ground keeps its look where nothing lies, no made look that has a surface of its own is painted over, a wall's place in a stream's bed is told, and with the switch off the island holds nothing.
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

    static readonly MadeLook[] Own = { MadeLook.Road, MadeLook.Cliff, MadeLook.Field, MadeLook.Lake, MadeLook.River };

    [Test]
    public void NoLookWithASurfaceOfItsOwnIsPaintedOver([Values] MadeLook look)
    {
        var drawn = new Color(0.11f, 0.23f, 0.31f, 0f);
        int changed = 0;
        for (int c = 0; c < Left.bare.Length; c++)
        {
            if (Left.bare[c] < 200 || c % Left.wide >= Left.wide - 1 || c / Left.wide >= Left.wide - 1) continue;
            float sand = 0.7f;
            var after = Left.Painted(Left.from + new Vector2(c % Left.wide, c / Left.wide) * Left.cell, look, drawn, new Color(0.5f, 0.5f, 0.5f), Color.black, ref sand, out var kinds);
            if (!after.Equals(drawn) || sand != 0.7f || kinds != Vector2.zero) changed++;
        }
        Assert.That(changed, Own.Contains(look) ? Is.Zero : Is.GreaterThan(100));
    }

    [Test]
    public void AStreamsWaterIsStillWaterWhereItsDirtLies()
    {
        var land = Kept.Value;
        var shape = land.shape;
        shape.given = p => land.worn[p];
        var read = new LandRead(land);
        shape.givenWet = p => read.toStream[p] < 0.8f && read.overStream[p] < 1f;
        shape.left = land.left;
        var made = new MadeGround(shape, 700f, 4f);
        int water = 0, seen = 0;
        foreach (var on in Left.channels.Where(o => o.z > 2.5f))
        {
            var p = new Vector2(Mathf.Round((on.x + 700f) / 4f) * 4f - 700f, Mathf.Round((on.y + 700f) / 4f) * 4f - 700f);
            if (made.UnderAt(p, out _) != MadeLook.River) continue;
            seen++;
            var c = MadeLooks.Drawn(made, p, out bool wet, out _);
            var river = made.Look(MadeLook.River, p).linear;
            if (wet && Mathf.Abs(c.r - river.r) + Mathf.Abs(c.b - river.b) < 0.01f) water++;
        }
        Assert.That(seen, Is.GreaterThan(100));
        Assert.That(water, Is.EqualTo(seen));
    }

    [Test]
    public void AStreamGoesOnOverItsFanToTheSea()
    {
        var land = Kept.Value;
        int mouths = 0, led = 0;
        foreach (var s in land.streams.all.Where(s => s.into < 0))
        {
            mouths++;
            Assert.That(land.worn[land.Station(s, s.many - 1)], Is.LessThan(0f), "its last station is in the sea");
            var way = (land.Station(s, s.many - 1) - land.Station(s, s.many - 4)).normalized;
            Assert.That(Enumerable.Range(1, 5).Count(k => land.worn[land.Station(s, s.many - 1) + way * (k * 4f)] < 0.05f), Is.GreaterThanOrEqualTo(4), "and open water lies before it");
            led += Enumerable.Range(0, s.many).Count(k => land.ages.start[land.worn.CellOf(land.Station(s, k))] <= 0 && land.worn[land.Station(s, k)] > 0f);
            for (int k = 0; k < s.many - 6; k++)
                Assert.That(land.worn[land.Station(s, k)], Is.GreaterThan(0f), $"no sea stands in it before that ({k} of {s.many})");
        }
        Assert.That(mouths, Is.GreaterThan(6));
        Assert.That(led, Is.GreaterThan(5), "some run over new land");
    }

    [Test]
    public void NoSmallStoneLiesInTheWaterAndAWallKeepsOutOfTheBed()
    {
        foreach (var s in Left.stones.Where(s => s.z < WaterLeft.Boulder)) Assert.That(Left.At(new Vector2(s.x, s.y)).boulders > 0f || Left.Wet(new Vector2(s.x, s.y)) < 1f, $"{s}");
        foreach (var on in Left.channels.Where(o => o.z > 0f)) Assert.That(Left.InTheBed(new Vector2(on.x, on.y)), $"{on}");
        Assert.That(Left.InTheBed(new Vector2(-60f, 0f)), Is.False);
    }

    [TestCase(21)]
    [TestCase(18)]
    [TestCase(23)]
    [TestCase(7)]
    public void ThreeQuartersOfTheSandyShoreStaysSand(int seed)
    {
        (MadeGround made, FreshLand land) Of(bool stays)
        {
            var recipe = CityRecipes.Kept("chalk");
            recipe.land.DirtStays = stays;
            var land = new FreshLand(FreshIsland.Shape(recipe.land, seed), WorldSites.WeatherFrom(WorldSites.GameSeed), recipe);
            land.shape.given = p => land.worn[p];
            land.shape.left = land.left;
            return (new MadeGround(land.shape, (land.worn.wide / 2 - 2) * 4f, 4f), land);
        }
        var (was, now) = (Of(false), Of(true));
        bool Sand((MadeGround made, FreshLand land) of, int c)
        {
            if (of.land.worn.v[c] < 0f) return false;
            MadeLooks.Drawn(of.made, of.land.worn.At(c), out bool water, out var over);
            return !water && over.w > MadeLooks.SandShown && Mathf.Max(over.x, over.y) < 0.35f;
        }
        int shore = 0, stays = 0, shallows = 0, clear = 0;
        for (int c = 0; c < was.land.worn.v.Length; c++)
        {
            float h = was.land.worn.v[c];
            if (h > 3f) continue;
            if (Sand(was, c))
            {
                shore++;
                if (Sand(now, c)) stays++;
            }
            if (h >= 0f || h < -4f) continue;
            shallows++;
            var lies = now.land.left.At(now.land.worn.At(c));
            if (lies.Stony + lies.Muddy < 0.35f) clear++;
        }
        TestContext.Out?.WriteLine($"{seed}: {100f * stays / shore:0.0}% of {shore * 16} m2 of sand stays, {100f * clear / shallows:0.0}% of the shallows are clear");
        Assert.That(stays / (float)shore, Is.GreaterThan(0.75f));
        Assert.That(clear / (float)shallows, Is.GreaterThan(0.75f));
    }

    [Test]
    public void TheSeasEdgeOverGravelIsDrawnByTheMetreAndNowhereElse()
    {
        MadeGround Of(bool stays)
        {
            var land = Land(stays);
            land.shape.given = p => land.worn[p];
            land.shape.left = land.left;
            return new MadeGround(land.shape, 700f, 4f);
        }
        Assert.That(Of(false).Fine(Vector2.zero), Is.Empty);
        var made = Of(true);
        var areas = made.Fine(Vector2.zero);
        Assert.That(areas.Count, Is.InRange(100, 4000));
        int moved = 0;
        foreach (var a in areas)
        {
            Vector2 low = a.centre - Vector2.one * 2f, on = a.centre + new Vector2(1f, 0f);
            foreach (var corner in new[] { low, low + new Vector2(4f, 0f), low + new Vector2(0f, 4f) }) Assert.That(made.Shape(corner, out _, out _, out _), Is.EqualTo(Kept.Value.worn[corner]).Within(0.12f), $"{corner}");
            float h = made.Shape(on, out _, out _, out _), was = IslandPlan.Between(made.Shape(low, out _, out _, out _), made.Shape(low + new Vector2(4f, 0f), out _, out _, out _), made.Shape(low + new Vector2(0f, 4f), out _, out _, out _), made.Shape(low + Vector2.one * 4f, out _, out _, out _), 0.75f, 0.5f);
            Assert.That(h, Is.EqualTo(was).Within(0.8f), $"{on}");
            if (Mathf.Abs(h - was) > 0.02f) moved++;
        }
        Assert.That(moved, Is.GreaterThan(areas.Count / 5));
    }

    [Test]
    public void TheFinerReadingFollowsAStreamsOwnBanks()
    {
        var land = Kept.Value;
        var shape = land.shape;
        shape.given = p => land.worn[p];
        shape.left = land.left;
        var made = new MadeGround(shape, 700f, 4f);
        int n = 351;
        var heights = Enumerable.Range(0, n * n).Select(k => land.worn[new Vector2(k % n, k / n) * 4f - Vector2.one * 700f]).ToArray();
        var fine = LeftFine.On(made, heights, n, 4f, 700f);
        int asked = 0;
        for (int k = 1; k < Left.channels.Count; k++)
        {
            Vector2 a = Left.channels[k - 1], b = Left.channels[k], side = new Vector2(b.y - a.y, a.x - b.x).normalized;
            float half = Left.channels[k].z;
            if (half < 2f || Left.channels.Any(o => o.z > 0f && ((Vector2)o - b).magnitude < o.z + 14f && Mathf.Abs(Vector2.Dot((Vector2)o - b, side)) > 1.5f) || !fine.Reads(b, out var mid)) continue;
            asked++;
            Assert.That(mid.z, Is.GreaterThan(1.3f), "deep in the middle");
            Assert.That(fine.Reads(b + side * half, out var bank) ? bank.z : 0f, Is.EqualTo(0f).Within(0.45f), "the bank is where the stream's breadth says");
            Assert.That(fine.Reads(b + side * (half + 2f), out var out1) ? out1.z : -2f, Is.LessThan(-1.2f));
        }
        Assert.That(asked, Is.GreaterThan(40));
        Assert.That(LeftFine.On(null, heights, n, 4f, 700f), Is.Null);
    }
}
