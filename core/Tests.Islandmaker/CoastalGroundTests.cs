// The coastal test ground (C143's biome grounds): the sea at the water level beyond a cove; sea cliffs at the headlands' ends standing on a wave-cut platform that holds tide pools; a beach rising from the sea to a berm, then the dunes, then the flat; shingle at the stream's mouth and against the east headland; a stream running down to the sea across the beach; a near-flat, dry site for a quarter by the stream; its scatter where the ground puts it, uneven and the same every time.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class CoastalGroundTests
{
    static readonly CoastalGroundScatter scatter = CoastalGroundScatter.Make();

    [Test]
    public void TheSeaLiesAtTheWaterLevelAndTheLandRisesInland()
    {
        for (float x = 0f; x <= CoastalGround.Size; x += 20f)
        {
            var sea = CoastalGround.At(x, 2f);
            if (sea.part == CoastalPart.Sea)
            {
                Assert.AreEqual(CoastalGround.Water, sea.water, 1e-4f, $"{x}: the sea's surface");
                Assert.Less(sea.height, CoastalGround.Water, $"{x}: under the sea");
            }
            Assert.Greater(CoastalGround.Height(x, CoastalGround.Size - 5f), 15f, $"{x}: the hills at the back");
        }
        Assert.Less(CoastalGround.Height(200f, 20f), -2f, "the cove's mouth is open sea");
    }

    [Test]
    public void TheHeadlandsEndInSeaCliffsOnAWaveCutPlatform()
    {
        int sheer = 0, platform = 0, low = 0;
        float highest = 0f;
        for (float x = 0f; x <= CoastalGround.Size; x += 1f)
            for (float z = 0f; z <= 260f; z += 1f)
            {
                var p = CoastalGround.At(x, z);
                if (p.part == CoastalPart.Top) highest = Mathf.Max(highest, p.height);
                if (p.part == CoastalPart.Face && p.exposure > 0.7f && CoastalGround.Slope(x, z) > 2f) sheer++;
                if (p.part != CoastalPart.Platform) continue;
                platform++;
                if (p.height > CoastalGround.Water - 0.8f && p.height < CoastalGround.Water + 2.2f) low++;
            }
        TestContext.Out?.WriteLine($"sheer face {sheer} m2, platform {platform} m2 ({low} within its band), the highest top {highest:0.0} m");
        Assert.Greater(sheer, 1500, "sheer sea cliffs");
        Assert.Greater(highest, 20f, "cliffs ten people high and more");
        Assert.Greater(platform, 15000, "a platform at their foot");
        Assert.Greater(low, platform * 0.9f, "the platform lies about the water level");
        var stack = CoastalGround.At(CoastalGround.Stack.x, CoastalGround.Stack.y);
        Assert.AreEqual(CoastalPart.Stack, stack.part);
        Assert.Greater(stack.height, 10f, "a sea stack off the west point");
    }

    [Test]
    public void TidePoolsHoldWaterOnThePlatformAboveTheSea()
    {
        int pooled = 0;
        var pools = new HashSet<(int, int)>();
        for (float x = 0f; x <= CoastalGround.Size; x += 0.5f)
            for (float z = 0f; z <= 260f; z += 0.5f)
            {
                var p = CoastalGround.At(x, z);
                if (p.part != CoastalPart.Platform || !p.Wet || p.water <= CoastalGround.Water + 0.05f) continue;
                pooled++;
                pools.Add(((int)(x / 7f), (int)(z / 7f)));
                Assert.Less(p.water - p.height, 0.7f, $"{x}, {z}: a pool, not a hole");
            }
        TestContext.Out?.WriteLine($"{pooled / 4} m2 of tide pools in about {pools.Count} pools");
        Assert.Greater(pooled / 4, 200, "pools on the rocks");
        Assert.Greater(pools.Count, 40, "many pools, not one");
    }

    [Test]
    public void TheBeachRisesFromTheSeaToABermThenTheDunesThenTheFlat()
    {
        foreach (float x in new[] { 170f, 200f, 230f })
        {
            float shore = 60f;
            while (CoastalGround.Height(x, shore) < CoastalGround.Water) shore += 0.25f;
            float foreshore = (CoastalGround.Height(x, shore + 10f) - CoastalGround.Height(x, shore)) / 10f;
            float berm = CoastalGround.Height(x, shore + CoastalGround.Foreshore);
            float dune = 0f;
            for (float z = shore + 30f; z < shore + 70f; z += 1f) dune = Mathf.Max(dune, CoastalGround.Height(x, z));
            float flat = CoastalGround.Height(x, shore + 125f);
            TestContext.Out?.WriteLine($"x {x}: the water's edge at z {shore:0.0}, foreshore {foreshore:0.000}, berm {berm:0.00} m, foredune {dune:0.0} m, flat {flat:0.0} m");
            Assert.That(foreshore, Is.InRange(0.06f, 0.2f), "a sand foreshore");
            Assert.That(berm, Is.InRange(1.5f, 2.4f), "the berm at the top of the swash");
            Assert.Greater(dune, 4.5f, "a foredune behind");
            Assert.That(flat, Is.InRange(3f, 5.5f), "the flat behind the dunes");
            Assert.AreEqual(CoastalSurface.Sand, CoastalGround.Surface(x, shore + 8f), "sand");
        }
    }

    [Test]
    public void ShingleLiesAtTheStreamsMouthAndAgainstTheEastHeadland()
    {
        int shingle = 0, sand = 0;
        for (float x = 284f; x <= 305f; x += 3f)
            for (float z = 100f; z <= 150f; z += 1f)
            {
                var p = CoastalGround.At(x, z);
                if (p.part != CoastalPart.Beach) continue;
                var s = CoastalGround.Surface(x, z);
                if (s == CoastalSurface.Shingle) shingle++;
                if (s == CoastalSurface.Sand) sand++;
            }
        Assert.Greater(shingle, sand * 2, "the east end's beach is shingle");
        Assert.AreEqual(CoastalSurface.Sand, CoastalGround.Surface(200f, 104f), "the middle's is sand");
    }

    [Test]
    public void TheStreamRunsDownhillAcrossTheFlatAndTheBeachToTheSea()
    {
        var line = CoastalGround.StreamLine;
        float along = 0f, last = float.MaxValue;
        int inside = 0, wet = 0;
        bool reachesTheSea = false;
        for (int i = 0; i < line.Length; i++)
        {
            if (i > 0) along += Vector2.Distance(line[i - 1], line[i]);
            float surface = CoastalGround.StreamAt(along).surface;
            Assert.LessOrEqual(surface, last + 1e-4f, $"{line[i]}: downhill");
            last = surface;
            if (line[i].x < 0f || line[i].y < 0f || line[i].x > CoastalGround.Size || line[i].y > CoastalGround.Size) continue;
            inside++;
            var p = CoastalGround.At(line[i].x, line[i].y);
            if (p.Wet) wet++;
            if (p.part == CoastalPart.Sea) reachesTheSea = true;
        }
        TestContext.Out?.WriteLine($"{wet} of {inside} points along the stream under its water");
        Assert.Greater(wet, inside * 0.95f, "water all along it");
        Assert.IsTrue(reachesTheSea, "it reaches the sea");
        var mouth = CoastalGround.At(281f, 119f);
        Assert.IsTrue(mouth.Wet, "it crosses the beach");
    }

    [Test]
    public void TheQuartersSiteIsNearFlatDryAndByTheStream()
    {
        float lowest = float.MaxValue, highest = float.MinValue, steepest = 0f;
        for (float x = -CoastalGround.SiteHalf; x <= CoastalGround.SiteHalf; x += 1f)
            for (float z = -CoastalGround.SiteHalf; z <= CoastalGround.SiteHalf; z += 1f)
            {
                var at = CoastalGround.Site + new Vector2(x, z);
                var p = CoastalGround.At(at.x, at.y);
                Assert.IsFalse(p.Wet, $"{at}: dry");
                lowest = Mathf.Min(lowest, p.height);
                highest = Mathf.Max(highest, p.height);
                steepest = Mathf.Max(steepest, CoastalGround.Slope(at.x, at.y));
            }
        float nearest = float.MaxValue;
        for (float x = -60f; x <= 60f; x += 1f)
            for (float z = -60f; z <= 60f; z += 1f)
            {
                var at = CoastalGround.Site + new Vector2(x, z);
                var p = CoastalGround.At(at.x, at.y);
                if (p.Wet && p.part != CoastalPart.Sea) nearest = Mathf.Min(nearest, Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) - CoastalGround.SiteHalf);
            }
        TestContext.Out?.WriteLine($"the site {CoastalGround.SiteHalf * 2} m square: {lowest:0.00} to {highest:0.00} m, steepest {steepest:0.000}, the stream {nearest:0.0} m from its edge");
        Assert.GreaterOrEqual(CoastalGround.SiteHalf * 2f, CoastalGround.StripWanted);
        Assert.Less(highest - lowest, 0.8f, "near flat");
        Assert.Less(steepest, 0.08f, "near flat everywhere");
        Assert.Greater(lowest, CoastalGround.Water + 3f, "above the sea's reach");
        Assert.Less(nearest, 30f, "by the stream");
        Assert.AreEqual(CoastalSurface.Grass, CoastalGround.Surface(CoastalGround.Site.x, CoastalGround.Site.y));
    }

    [Test]
    public void ThingsLieWhereTheGroundPutsThemAndNothingInTheWater()
    {
        int foot = 0, footArea = 0, flat = 0, flatArea = 0;
        foreach (var t in scatter.things)
        {
            var p = CoastalGround.At(t.at.x, t.at.z);
            Assert.GreaterOrEqual(t.at.y, p.water - 0.03f, $"{t.kind} at {t.at}: not under the water");
            if (t.kind != CoastalThingKind.Stone) continue;
            if (p.part == CoastalPart.Platform && p.edge < 5f) foot++;
            if (p.part == CoastalPart.Land && p.height < 6f) flat++;
        }
        for (float x = 0f; x < CoastalGround.Size; x += 2f)
            for (float z = 0f; z < CoastalGround.Size; z += 2f)
            {
                var p = CoastalGround.At(x, z);
                if (p.part == CoastalPart.Platform && p.edge < 5f && !p.Wet) footArea += 4;
                if (p.part == CoastalPart.Land && p.height < 6f) flatArea += 4;
            }
        float atTheFoot = foot / (float)footArea, onTheFlat = flat / (float)flatArea;
        TestContext.Out?.WriteLine($"{scatter.things.Count} things; stones a square metre at the cliffs' foot {atTheFoot:0.000}, on the flat {onTheFlat:0.0000}");
        Assert.Greater(atTheFoot, onTheFlat * 10f, "fallen blocks heap at the cliffs' foot");
        int marram = 0, onDunes = 0, pebbles = 0, onShingle = 0;
        foreach (var t in scatter.things)
        {
            if (t.kind == CoastalThingKind.Marram)
            {
                marram++;
                if (CoastalGround.At(t.at.x, t.at.z).part == CoastalPart.Dune) onDunes++;
            }
            if (t.kind == CoastalThingKind.Pebble)
            {
                pebbles++;
                if (CoastalGround.Surface(t.at.x, t.at.z) == CoastalSurface.Shingle) onShingle++;
            }
        }
        Assert.Greater(marram, 2000, "marram");
        Assert.Greater(onDunes, marram * 0.9f, "marram on the dunes");
        Assert.Greater(onShingle, pebbles * 0.7f, "pebbles on the shingle");
        foreach (var kind in new[] { CoastalThingKind.Wrack, CoastalThingKind.Driftwood, CoastalThingKind.Rush, CoastalThingKind.Thrift, CoastalThingKind.Gorse, CoastalThingKind.Tussock })
            Assert.Greater(scatter.Count(kind), 10, $"{kind}");
    }

    [Test]
    public void NothingIsEvenlySpacedOrSizedAndItIsTheSameEveryTime()
    {
        var feet = new List<Vector2>();
        foreach (var t in scatter.things)
            if (t.kind == CoastalThingKind.Tussock) feet.Add(new Vector2(t.at.x, t.at.z));
        var cells = new Dictionary<(int, int), List<Vector2>>();
        foreach (var f in feet)
        {
            var key = ((int)(f.x / 4f), (int)(f.y / 4f));
            if (!cells.TryGetValue(key, out var list)) cells[key] = list = new List<Vector2>();
            list.Add(f);
        }
        float sum = 0f, squares = 0f;
        int counted = 0;
        foreach (var f in feet)
        {
            float best = 4f;
            int ci = (int)(f.x / 4f), cj = (int)(f.y / 4f);
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                    if (cells.TryGetValue((ci + di, cj + dj), out var list))
                        foreach (var g in list)
                            if (g != f) best = Mathf.Min(best, Vector2.Distance(f, g));
            sum += best;
            squares += best * best;
            counted++;
        }
        float mean = sum / counted, spread = Mathf.Sqrt(squares / counted - mean * mean) / mean;
        TestContext.Out?.WriteLine($"{counted} tussocks, nearest neighbour {mean:0.00} m, spread {spread:0.00} of it");
        Assert.Greater(spread, 0.35f, "no regular spacing");
        var sizes = new List<float>();
        foreach (var t in scatter.things)
            if (t.kind == CoastalThingKind.Stone) sizes.Add(t.size);
        sizes.Sort();
        Assert.Greater(sizes[sizes.Count * 99 / 100], sizes[sizes.Count / 2] * 3f, "many small stones, a few large");
        var again = CoastalGroundScatter.Make();
        Assert.AreEqual(scatter.things.Count, again.things.Count);
        Assert.AreEqual(scatter.things[1000].at, again.things[1000].at, "fixed by the place, no seed");
        Assert.AreEqual(CoastalGround.Height(123.4f, 56.7f), CoastalGround.Height(123.4f, 56.7f));
    }
}
