// The island of spires (brief 406): of every size and many seeds, its spires stand five to ten times as high as they are thick, on the crests, in the wood and in the sea, no two alike; it is the same each time it is made; one can land on it; its ground's cores nowhere show; and the great one's top is the city's own rock to the metre, with nothing in the city's way.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SpireIsleTests
{
    static readonly Dictionary<(SpireSize, int), SpireIsle> kept = new();
    static readonly Vector3 TownOff = new(SpireIsle.TownHalf, -SpireIsle.TownHigh, SpireIsle.TownHalf);

    static SpireIsle Of(SpireSize size, int seed)
    {
        lock (kept) return kept.TryGetValue((size, seed), out var isle) ? isle : kept[(size, seed)] = new SpireIsle(seed, size);
    }

    [Test]
    public void ItsSpiresAreFiveToTenTimesAsHighAsTheyAreThick([Values] SpireSize size, [Values(1, 7, 406, 90210)] int seed)
    {
        var isle = Of(size, seed);
        Assert.Greater(isle.spires.Count, size == SpireSize.Small ? 9 : 22);
        foreach (var s in isle.spires) Assert.That(s.Ratio, isle.Great ? Is.InRange(2.2f, 12f) : Is.InRange(4.8f, 10.5f), $"{s.stand} at {s.at}");
        foreach (SpireStand stand in System.Enum.GetValues(typeof(SpireStand))) Assert.Greater(isle.spires.Count(s => s.stand == stand), 1, stand.ToString());
        Assert.AreEqual(isle.spires.Count, isle.spires.Select(s => (s.High, s.at)).Distinct().Count());
        Assert.AreEqual(isle.peak, isle.spires.Max(s => s.top), 0.5f);
        Assert.Greater(isle.spires.Max(s => s.High), 2.5f * isle.spires.Min(s => s.High), "all of a height");
    }

    [Test]
    public void NoSpireIsBrokenThroughNorEndsInTheAir([Values] SpireSize size, [Values(7, 12, 406)] int seed)
    {
        foreach (var b in Of(size, seed).spires.SelectMany(s => s.blades))
            for (float y = b.foot; y < b.summit - 14f; y += 2f) Assert.Greater(b.Inside(new Vector3(b.heart.x, y, b.heart.y)), 0f, $"{b.summit - y:0} m under the top of one {b.High:0} high");
    }

    [Test]
    public void ItsHeightAndLandAreItsSizes([Values] SpireSize size, [Values(1, 7, 406)] int seed)
    {
        var isle = Of(size, seed);
        var numbers = SpireNumbers.Of(size);
        Assert.That(isle.peak, Is.InRange(numbers.lowest, numbers.highest));
        Assert.LessOrEqual(isle.half, IslandRecipe.Square * 0.5f);
        for (float a = -isle.half; a <= isle.half; a += isle.half / 40f)
            foreach (var p in new[] { new Vector2(a, -isle.half), new Vector2(a, isle.half), new Vector2(-isle.half, a), new Vector2(isle.half, a) }) Assert.Less(isle.Land(p), -4f, "land at the square's edge");
    }

    [Test]
    public void TheSameSeedMakesTheSameIslandAndAnotherAnother()
    {
        SpireIsle a = new(7, SpireSize.Middle), b = new(7, SpireSize.Middle), c = new(8, SpireSize.Middle);
        for (float x = -900f; x < 900f; x += 130f)
            for (float z = -900f; z < 900f; z += 130f) Assert.AreEqual(a.Height(new Vector2(x, z), 6f), b.Height(new Vector2(x, z), 6f));
        CollectionAssert.AreEqual(a.spires.Select(s => s.at), b.spires.Select(s => s.at));
        CollectionAssert.AreNotEqual(a.spires.Select(s => s.at), c.spires.Select(s => s.at));
    }

    [Test]
    public void OneCanLandAndWalkUpFromTheWater([Values] SpireSize size, [Values(1, 7, 406, 90210)] int seed)
    {
        var isle = Of(size, seed);
        var inland = -IslandShape.Compass(isle.landingBearing);
        float before = isle.Land(isle.landing);
        Assert.That(before, Is.InRange(0.3f, 4f));
        for (float d = 2f; d < isle.numbers.landing * 1.4f; d += 2f)
        {
            var p = isle.landing + inland * d;
            float now = isle.Land(p);
            Assert.Less(Mathf.Abs(now - before) / 2f, 0.6f, $"{d} m in from the landing");
            Assert.Less(isle.Rock(new Vector3(p.x, now + 1.5f, p.y)), 0f, "a spire on the landing");
            before = now;
        }
        for (float d = 20f; d < 300f; d += 10f)
        {
            var p = isle.landing - inland * d;
            Assert.Less(isle.Rock(new Vector3(p.x, 1f, p.y)), 0f, "a spire in the way in");
            if (d > 60f) Assert.Less(isle.Land(p), -1.5f, $"no water for a boat {d} m off");
        }
    }

    [Test]
    public void TheGroundsCoresNowhereShow([Values] SpireSize size, [Values(7, 406)] int seed)
    {
        var isle = Of(size, seed);
        float inside = SpireLand.CoreInside(isle), step = SpireLand.Step(isle);
        int cores = 0;
        foreach (var s in isle.spires)
            for (float x = -s.round; x <= s.round; x += step)
                for (float z = -s.round; z <= s.round; z += step)
                {
                    var p = s.at + new Vector2(x, z);
                    float land = isle.Land(p), high = isle.Height(p, inside);
                    if (high < land + 2f) continue;
                    cores++;
                    if (isle.Great && SpireIsle.TownRock(new Vector3(p.x, high, p.y)) > 0f) continue;
                    Assert.Greater(isle.Spires(new Vector3(p.x, high - 0.5f, p.y)), 0f, $"a core shows at {p}, {high:0} m");
                }
        if (size != SpireSize.Small) Assert.Greater(cores, 50);
    }

    [Test]
    public void TheGreatOnesTopIsTheCitysOwnRockToTheMetre([Values(1, 406)] int seed)
    {
        var isle = Of(SpireSize.Great, seed);
        for (float x = 20f; x <= 200f; x += 4f)
            for (float z = 40f; z <= 130f; z += 3f)
                for (float y = -30f; y <= 60f; y += 5f)
                {
                    var p = new Vector3(x, y, z);
                    float own = PeakRock.Rock(p);
                    Assert.AreEqual(Mathf.Max(own, SpireIsle.NoRock), isle.Rock(p - TownOff), 1e-2f, $"at {p}");
                }
    }

    [Test]
    public void TheGreatOneIsTheCitysMountainSpireForSpire()
    {
        var isle = Of(SpireSize.Great, 1);
        Assert.AreEqual(PeakMountain.Spires.Length, isle.spires.Count);
        foreach (var o in PeakMountain.Spires)
        {
            var s = isle.spires.OrderBy(s => (s.at + Vector2.one * SpireIsle.TownHalf - o.at).magnitude).First();
            Assert.Less((s.at + Vector2.one * SpireIsle.TownHalf - o.at).magnitude, 0.1f);
            Assert.AreEqual(o.top, s.top, 0.1f);
        }
        for (float x = -2400f; x < 2400f; x += 370f)
            for (float z = -700f; z < 1900f; z += 290f)
                if ((new Vector2(x, z) - isle.landing).magnitude > 6f * isle.numbers.landing) Assert.AreEqual(Mathf.Max(PeakMountain.Slopes(x + SpireIsle.TownHalf, z + SpireIsle.TownHalf) - PeakMountain.Sea, -SpireIsle.Deep), isle.Land(new Vector2(x, z)), 0.01f);
    }

    [Test]
    public void TheGreatOnesNeedlesAreThePeaksOwnToTheMetre()
    {
        var isle = Of(SpireSize.Great, 1);
        int seen = 0;
        foreach (var o in isle.spires)
            for (float x = -70f; x <= 70f; x += 14f)
                for (float z = -70f; z <= 70f; z += 14f)
                {
                    var p = o.at + new Vector2(x, z);
                    float own = PeakMountain.Needles(p.x + SpireIsle.TownHalf, p.y + SpireIsle.TownHalf);
                    if (own < isle.Land(p) + 30f) continue;
                    seen++;
                    Assert.Greater(isle.Spires(new Vector3(p.x, own - 14f, p.y)), 0f, $"under the peak's own at {p}");
                    Assert.Less(isle.Spires(new Vector3(p.x, own + 14f, p.y)), 0f, $"over the peak's own at {p}");
                }
        Assert.Greater(seen, 800);
    }

    [Test]
    public void AllTheCitysWaysAndDoorsFitTheGreatOne([Values(1, 7, 406)] int seed)
    {
        var isle = Of(SpireSize.Great, seed);
        Assert.AreEqual(34, PeakWays.All.Length);
        Assert.AreEqual(35, PlaceList.Find(PeakHanging.Key).Plan.buildings.Count);
        void Clear(Vector3 town, string what)
        {
            var p = town - TownOff;
            Assert.Less(isle.Spires(p + Vector3.up), -3f, what + " has a spire in it");
            float ground = isle.Height(new Vector2(p.x, p.z), SpireLand.CoreInside(isle));
            Assert.IsTrue(ground < p.y - 600f || PeakRock.Rock(new Vector3(town.x, ground - SpireIsle.TownHigh, town.z)) > 0f, $"{what}: the mountain shows at {ground:0} m under {p.y:0}");
        }
        foreach (var w in PeakWays.All)
            foreach (var p in w.line) Clear(p, w.name);
        foreach (var b in PlaceList.Find(PeakHanging.Key).Plan.buildings) Clear(new Vector3(b.at.x, PeakRock.MarketHigh, b.at.y), "a door");
        Clear(PeakHanging.BasketAt, "the basket");
    }
}
