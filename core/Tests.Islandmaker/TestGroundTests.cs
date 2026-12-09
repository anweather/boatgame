// The test ground (C143): its flat stretch rolls gently, its hillside rises from it past a break of slope and is cut by gullies the rain carved (branching, deepening downhill, unevenly apart), its crags stand as rock faces several metres high seen from the flat and their bare tops from above, its crest dips at a col between two summits, its river bends along the hill's foot under the water, its width wandering, cut steep outside its bend with a shingle bar inside, with a usable flat strip between the bend and the hill, and past its edges the ground goes on unbroken, not drawn out.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class TestGroundTests
{
    [Test]
    public void TheFlatStretchRollsGentlyAwayFromTheRiver()
    {
        int counted = 0, grass = 0;
        float sum = 0f, squares = 0f, steepest = 0f;
        for (float x = 0f; x <= TestGround.Size; x += 5f)
            for (float z = 0f; z <= 120f; z += 5f)
            {
                if (TestGround.FromRiver(x, z) < TestGround.RiverReach) continue;
                float y = TestGround.Height(x, z);
                Assert.AreEqual(TestGround.Flat, y, 1f, $"{x}, {z}");
                steepest = Mathf.Max(steepest, TestGround.Slope(x, z));
                if (TestGround.Surface(x, z) == TestSurface.Grass) grass++;
                sum += y;
                squares += y * y;
                counted++;
            }
        float spread = Mathf.Sqrt(squares / counted - sum / counted * (sum / counted));
        TestContext.Out?.WriteLine($"flat: {counted} points, spread {spread:0.00} m, steepest {steepest:0.000}, grass {grass}");
        Assert.Greater(counted, 1500);
        Assert.Greater(spread, 0.1f, "not a pool table");
        Assert.Less(steepest, 0.12f, "gentle");
        Assert.Greater(grass, counted * 0.9f);
    }

    [Test]
    public void TheHillsideRisesFromTheFlatPastABreakOfSlopeAndCanBeWalked()
    {
        for (float x = 0f; x <= TestGround.Size; x += 50f)
        {
            float last = TestGround.Height(x, 260f);
            for (float z = 270f; z <= TestGround.Size; z += 10f)
            {
                float y = TestGround.Height(x, z);
                Assert.GreaterOrEqual(y, last - TestGround.MostCut, $"{x}, {z}: no more than a gully's depth back down");
                last = y;
            }
            Assert.Greater(TestGround.Height(x, TestGround.Size), TestGround.Flat + 25f, $"the top at {x}");
        }
        float steepest = 0f;
        int points = 0, walkable = 0;
        for (float x = 0f; x <= TestGround.Size; x += 5f)
            for (float z = 230f; z <= TestGround.Size; z += 5f)
                if (TestGround.FromRiver(x, z) > TestGround.RiverReach)
                {
                    float slope = TestGround.Slope(x, z);
                    if (OffTheCrags(x, z)) steepest = Mathf.Max(steepest, slope);
                    points++;
                    if (slope < TestGround.Walkable) walkable++;
                }
        TestContext.Out?.WriteLine($"the hill's steepest off the crags {steepest:0.000}, {walkable} of {points} points walkable");
        Assert.Greater(steepest, 0.3f, "steep enough to need terraces");
        Assert.Less(steepest, 1.4f, "off the crags a gully's wall, never a cliff");
        Assert.Greater(walkable, points * 0.97f, "the hillside walked, not climbed, but for the gullies' walls");

        var rise = new float[24];
        int columns = 0;
        for (float x = 10f; x <= 390f; x += 4f)
        {
            float foot = FootAt(x);
            if (TestGround.FromRiver(x, foot) < TestGround.RiverReach + 5f) continue;
            columns++;
            for (int k = 0; k < rise.Length; k++) rise[k] += TestGround.Height(x, foot + k + 1f) - TestGround.Height(x, foot + k);
        }
        for (int k = 0; k < rise.Length; k++) rise[k] /= columns;
        TestContext.Out?.WriteLine($"rise a metre from the foot over {columns} columns: {string.Join(" ", System.Array.ConvertAll(rise, r => r.ToString("0.000")))}");
        float toe = Mathf.Max(rise[2], rise[3], rise[4]), bench = Mathf.Min(rise[8], rise[9], rise[10], rise[11]);
        Assert.Greater(toe, bench * 1.3f, "a break of slope: the foot's rise, then a gentler bench");
        Assert.Greater(rise[23], bench, "then the hillside proper");
    }

    static bool OffTheCrags(float x, float z)
    {
        for (float dx = -2f; dx <= 2f; dx += 1f)
            for (float dz = -2f; dz <= 2f; dz += 1f)
                if (TestGround.Rock01(x + dx, z + dz) > 0.05f) return false;
        return true;
    }

    [Test]
    public void TheCragsAreRockFacesSeveralMetresHighSeenFromTheFlatAndTheirTopsFromAbove()
    {
        foreach (var (at, _, high, facing) in TestGround.Crags)
        {
            float a = facing * Mathf.Deg2Rad;
            var down = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            float tallest = 0f, steepest = 0f;
            var faceAt = at;
            for (float t = -10f; t <= 10f; t += 0.5f)
            {
                var p = at - down * t;
                float rise = TestGround.Height(p.x - down.x * 3f, p.y - down.y * 3f) - TestGround.Height(p.x + down.x * 3f, p.y + down.y * 3f);
                if (rise > tallest) { tallest = rise; faceAt = p; }
                steepest = Mathf.Max(steepest, TestGround.Slope(p.x, p.y));
            }
            int rock = 0;
            for (float t = -3f; t <= 3f; t += 0.5f)
                if (TestGround.Surface(faceAt.x - down.x * t, faceAt.y - down.y * t) == TestSurface.Rock) rock++;
            var foot = faceAt + down * 3f;
            var top = faceAt - down * 3f;
            var flat = new Vector2(at.x, 120f);
            bool seen = InSight(flat, 1.7f, top, 0.3f);
            var behind = faceAt - down * 30f;
            int rimSeen = 0;
            for (float t = 1f; t <= 8f; t += 0.5f)
                for (float s = -6f; s <= 6f; s += 1f)
                {
                    var p = faceAt - down * t + new Vector2(down.y, -down.x) * s;
                    if (TestGround.Rock01(p.x, p.y) > 0.5f && InSight(behind, 1.7f, p, 0.1f)) rimSeen++;
                }
            TestContext.Out?.WriteLine($"the crag at {at}: {tallest:0.0} m of rise over 6 m across its face, its steepest {steepest:0.0}, rock at {rock} of 13 points across it, its top in sight from the flat {seen}, {rimSeen} points of the bare rock on its top in sight from 30 m behind it");
            Assert.Greater(tallest, Mathf.Max(4f, high * 0.6f), $"the crag at {at} stands several metres high");
            Assert.Greater(steepest, 1.5f, $"the crag at {at} is a face, not a slope");
            Assert.GreaterOrEqual(rock, 3, $"the crag at {at} is bare rock");
            Assert.IsTrue(seen, $"the crag at {at} seen from eye height on the flat");
            Assert.Greater(rimSeen, 10, $"the crag at {at}'s top seen from above it as bare rock");
            Assert.Less(TestGround.Height(foot.x, foot.y), TestGround.Height(top.x, top.y), $"the crag at {at} faces down the hill");
        }
    }

    static bool InSight(Vector2 from, float eye, Vector2 to, float over)
    {
        float y0 = TestGround.Height(from.x, from.y) + eye, y1 = TestGround.Height(to.x, to.y) + over;
        float d = Vector2.Distance(from, to);
        for (float t = 1f; t < d - 0.5f; t += 0.5f)
        {
            var p = Vector2.Lerp(from, to, t / d);
            if (TestGround.Height(p.x, p.y) > Mathf.Lerp(y0, y1, t / d)) return false;
        }
        return true;
    }

    [Test]
    public void TheCrestDipsAtAColBetweenTwoSummits()
    {
        float Crest(float x, out float at)
        {
            float best = float.MinValue;
            at = 0f;
            for (float z = 280f; z <= TestGround.Size; z += 1f)
            {
                float y = TestGround.Land(x, z);
                if (y > best) { best = y; at = z; }
            }
            return best;
        }
        float west = float.MinValue, east = float.MinValue, col = float.MaxValue, colX = 0f, colZ = 0f;
        for (float x = 30f; x <= 130f; x += 2f) west = Mathf.Max(west, Crest(x, out _));
        for (float x = 250f; x <= 360f; x += 2f) east = Mathf.Max(east, Crest(x, out _));
        for (float x = 150f; x <= 230f; x += 2f)
        {
            float y = Crest(x, out float z);
            if (y < col) { col = y; colX = x; colZ = z; }
        }
        float south = TestGround.Land(colX, colZ - 40f), north = TestGround.Land(colX, colZ + 60f);
        TestContext.Out?.WriteLine($"summits {west:0.0} and {east:0.0} m, the col {col:0.0} m at {colX}, {colZ}; 40 m south of it {south:0.0} m, 60 m north {north:0.0} m");
        Assert.Greater(west, col + 8f, "the west summit stands over the col");
        Assert.Greater(east, col + 8f, "the east summit stands over the col");
        Assert.Greater(col, south + 5f, "the col is over the hill below it");
        Assert.Greater(col, north, "and the ground falls past it: a dip between two summits, not a hilltop");
    }

    [Test]
    public void RainCarvesGulliesThatBranchDeepenDownhillAndStandUnevenlyApart()
    {
        for (float u = 0.2f; u < 0.95f; u += 0.1f)
        {
            var at = Channels(u, out float d);
            TestContext.Out?.WriteLine($"at {u:0.0} up the hill: {at.Count} gullies, {d:0.00} m deep");
        }
        Channels(0.85f, out float headDepth);
        var middle = Channels(0.5f, out float middleDepth);
        var lower = Channels(0.25f, out _);
        Assert.Greater(lower.Count, 6, "the hill cut by gullies");
        Assert.Greater(middle.Count, lower.Count * 1.3f, "they join: more channels on the middle of the hill than at its foot");
        Assert.Greater(middleDepth, headDepth * 1.15f, "they deepen downhill from their heads");
        var gaps = new List<float>();
        for (int i = 1; i < lower.Count; i++) gaps.Add(lower[i] - lower[i - 1]);
        float mean = 0f, squares = 0f;
        foreach (var g in gaps) { mean += g; squares += g * g; }
        mean /= gaps.Count;
        float spread = Mathf.Sqrt(squares / gaps.Count - mean * mean) / mean;
        TestContext.Out?.WriteLine($"their spacing {mean:0.0} m, varying by {spread:0.00} of it");
        Assert.Greater(spread, 0.35f, "not combed: no even spacing");
        Assert.LessOrEqual(TestGround.Gullied(200f, 120f), 0f, "the flat is not carved");
        Assert.Greater(TestGround.Height(200f, 251f), TestGround.Water, "the hill's foot stays dry");
    }

    static List<float> Channels(float up, out float meanDepth)
    {
        int n = (int)TestGround.Size + 1;
        var line = new float[n];
        for (int x = 0; x < n; x++) line[x] = TestGround.Height(x, ZAt(x, up));
        var dip = new float[n];
        for (int x = 0; x < n; x++)
        {
            float sum = 0f;
            int count = 0;
            for (int d = -12; d <= 12; d++) { sum += line[Mathf.Clamp(x + d, 0, n - 1)]; count++; }
            dip[x] = sum / count - line[x];
        }
        var found = new List<float>();
        float depths = 0f;
        for (int x = 3; x < n - 3; x++)
        {
            if (dip[x] < 0.25f) continue;
            bool most = true;
            for (int d = -3; d <= 3; d++) if (dip[x + d] > dip[x]) most = false;
            if (!most || found.Count > 0 && x - found[found.Count - 1] < 4f) continue;
            found.Add(x);
            depths -= TestGround.Gullied(x, ZAt(x, up));
        }
        meanDepth = found.Count > 0 ? depths / found.Count : 0f;
        return found;
    }

    static float ZAt(float x, float up)
    {
        float z = 200f;
        while (z < TestGround.Size && TestGround.Up(x, z) < up) z += 0.5f;
        return z;
    }

    [Test]
    public void KnollsStandOnTheHill()
    {
        foreach (var (at, _, by) in TestGround.Knolls)
        {
            float crown = -TestGround.Hollow(at.x, at.y);
            TestContext.Out?.WriteLine($"the knoll at {at}: a crown {crown:0.00} m over the ground round it");
            Assert.Greater(crown, by * 0.06f, $"the knoll at {at}");
        }
    }

    [Test]
    public void TheRiverBendsAlongTheHillsFootUnderTheWaterItsWidthWandering()
    {
        float south = float.MaxValue, narrowest = float.MaxValue, widest = 0f;
        var line = TestGround.RiverLine;
        for (int i = 1; i < line.Length - 1; i++)
        {
            var p = line[i];
            if (p.x < 5f || p.x > TestGround.Size - 5f) continue;
            south = Mathf.Min(south, p.y);
            Assert.Less(TestGround.Height(p.x, p.y), TestGround.Water - 1.5f, $"its middle at {p}");
            Assert.AreEqual(TestSurface.Bed, TestGround.Surface(p.x, p.y));
            var along = (line[i + 1] - line[i - 1]).normalized;
            var across = new Vector2(-along.y, along.x);
            float wide = WetTo(p, across) + WetTo(p, -across);
            narrowest = Mathf.Min(narrowest, wide);
            widest = Mathf.Max(widest, wide);
        }
        TestContext.Out?.WriteLine($"the river {narrowest:0.0} to {widest:0.0} m wide");
        Assert.GreaterOrEqual(narrowest, 12.5f);
        Assert.LessOrEqual(widest, 24f);
        Assert.Greater(widest - narrowest, 4f, "its width wanders");
        Assert.Less(TestGround.Height(0f, 228f), TestGround.Water, "it comes in at the west edge");
        Assert.Less(TestGround.Height(TestGround.Size, 226f), TestGround.Water, "and leaves at the east");
        Assert.Greater(228f - south, 50f, "a bend, not a straight run");
    }

    [Test]
    public void OutsideTheBendTheBankIsCutSteepAndInsideIsAShingleBar()
    {
        int steeper = 0, bars = 0, counted = 0;
        for (float x = 205f; x <= 255f; x += 5f)
        {
            float southEdge = 0f, northEdge = 0f;
            for (float z = 168f; z > 130f; z -= 0.25f) if (TestGround.Height(x, z) > TestGround.Water) { southEdge = z; break; }
            for (float z = 168f; z < 210f; z += 0.25f) if (TestGround.Height(x, z) > TestGround.Water) { northEdge = z; break; }
            float outside = (TestGround.Height(x, southEdge - 1.5f) - TestGround.Water) / 1.5f;
            float inside = (TestGround.Height(x, northEdge + 1.5f) - TestGround.Water) / 1.5f;
            counted++;
            if (outside > inside * 3f) steeper++;
            if (TestGround.Surface(x, northEdge + 2.5f) == TestSurface.Shingle) bars++;
        }
        TestContext.Out?.WriteLine($"cut steeper {steeper}, shingle {bars} of {counted}");
        Assert.AreEqual(counted, steeper, "the outside bank cut steeper");
        Assert.AreEqual(counted, bars, "a shingle bar inside the bend");
    }

    [Test]
    public void AUsableFlatStripLiesBetweenTheBendAndTheHill()
    {
        int run = 0, longest = 0;
        for (float z = 170f; z < 240f; z += 1f)
        {
            bool usable = TestGround.Height(230f, z) > TestGround.Water + 0.8f && TestGround.Slope(230f, z) < 0.08f;
            run = usable ? run + 1 : 0;
            longest = Mathf.Max(longest, run);
        }
        TestContext.Out?.WriteLine($"the strip at x 230: {longest} m");
        Assert.GreaterOrEqual(longest, TestGround.StripWanted - 4f, "metres of usable ground north of the bend at x 230");
    }

    [Test]
    public void TheGrassIsLusherByTheWaterAndInHollowsThanOnTheCrowns()
    {
        float byWater = TestGround.Look(230f, 196f, TestGround.Flat, 0f, 0f).lush;
        float out_ = TestGround.Look(120f, 40f, TestGround.Flat, 0f, 0f).lush;
        float hollow = TestGround.Look(120f, 40f, TestGround.Flat, 0f, 0.3f).lush;
        float crown = TestGround.Look(120f, 40f, TestGround.Flat, 0f, -0.3f).lush;
        Assert.Greater(byWater, out_);
        Assert.Greater(hollow, out_);
        Assert.Less(crown, out_);
        int scarred = 0;
        for (int i = 0; i < 100; i++) if (TestGround.Look(i * 3.7f, 40f + i * 1.3f, TestGround.Flat, 1.1f, 0f).earth > 0.3f) scarred++;
        Assert.That(scarred, Is.InRange(15, 85), "earth scarred on some steep parts, grass holding others");
        Assert.Less(TestGround.Look(120f, 40f, TestGround.Flat, 0.5f, 0f).earth, 0.05f, "grass on the hillside's ordinary slope");
        float worn = 0f;
        for (float d = -4f; d <= 4f; d += 0.25f) worn = Mathf.Max(worn, TestGround.Worn01(236f + d, 200f), TestGround.Worn01(236f, 200f + d));
        Assert.Greater(worn, 0.3f, "a worn line, wandering");
        Assert.AreEqual(TestGround.Height(123.4f, 56.7f), TestGround.Height(123.4f, 56.7f), "fixed, no seed");
    }

    [Test]
    public void PastItsEdgesTheGroundGoesOnUnbrokenNotDrawnOut()
    {
        for (float a = 0f; a <= TestGround.Size; a += 5f)
        {
            Assert.AreEqual(TestGround.Height(-0.5f, a), TestGround.Height(0.5f, a), 0.35f, $"the west edge at {a}");
            Assert.AreEqual(TestGround.Height(TestGround.Size - 0.5f, a), TestGround.Height(TestGround.Size + 0.5f, a), 0.35f, $"the east edge at {a}");
            Assert.AreEqual(TestGround.Height(a, TestGround.Size - 0.5f), TestGround.Height(a, TestGround.Size + 0.5f), 0.35f, $"the north edge at {a}");
        }
        int drawnOut = 0;
        for (float z = 260f; z <= TestGround.Size; z += 2f)
            if (Mathf.Abs(TestGround.Height(TestGround.Size + 80f, z) - TestGround.Height(TestGround.Size + 160f, z) - (TestGround.Height(TestGround.Size + 80f, 260f) - TestGround.Height(TestGround.Size + 160f, 260f))) < 0.02f) drawnOut++;
        Assert.Less(drawnOut, 40, "the hill past the east edge is not its edge drawn out in straight lines");
        Assert.Less(TestGround.Height(-300f, 233f), TestGround.Water, "the river runs on west");
        Assert.Less(TestGround.Height(800f, 230f), TestGround.Water, "and east");
        var lines = TestGround.Lines(2f, 1500f, 1.08f);
        Assert.AreEqual(-1500f, lines[0]);
        Assert.AreEqual(TestGround.Size + 1500f, lines[lines.Length - 1]);
        Assert.Contains(0f, lines);
        Assert.Contains(TestGround.Size, lines);
        for (int i = 1; i < lines.Length; i++) Assert.Greater(lines[i], lines[i - 1]);
    }

    static float WetTo(Vector2 p, Vector2 way)
    {
        for (float d = 0f; d < 40f; d += 0.1f)
            if (TestGround.Height(p.x + way.x * d, p.y + way.y * d) > TestGround.Water) return d;
        return 40f;
    }

    static float FootAt(float x)
    {
        float foot = 0f;
        for (int i = 1; i < TestGround.Foot.Length; i++)
            if (x <= TestGround.Foot[i].x)
            {
                var a = TestGround.Foot[i - 1];
                var b = TestGround.Foot[i];
                float t = (x - a.x) / (b.x - a.x);
                return Mathf.Lerp(a.y, b.y, t * t * (3f - 2f * t));
            }
        return foot;
    }
}
