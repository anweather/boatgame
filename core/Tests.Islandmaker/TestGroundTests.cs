// The test ground (C143): its flat stretch rolls gently, its hillside rises from it past a break of slope and is cut by gullies, its river bends along the hill's foot under the water, its width wandering, cut steep outside its bend with a shingle bar inside, with a usable flat strip between the bend and the hill, and past its edges the ground goes on as at the edge.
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
                Assert.GreaterOrEqual(y, last - 1.5f, $"{x}, {z}");
                last = y;
            }
            Assert.Greater(TestGround.Height(x, TestGround.Size), TestGround.Flat + 25f, $"the top at {x}");
        }
        float steepest = 0f;
        for (float x = 0f; x <= TestGround.Size; x += 5f)
            for (float z = 230f; z <= TestGround.Size; z += 5f)
                if (TestGround.FromRiver(x, z) > TestGround.RiverReach)
                    steepest = Mathf.Max(steepest, TestGround.Slope(x, z));
        TestContext.Out?.WriteLine($"the hill's steepest {steepest:0.000}");
        Assert.Greater(steepest, 0.3f, "steep enough to need terraces");
        Assert.Less(steepest, TestGround.Walkable, "the hillside walked, not climbed");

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

    [Test]
    public void ShallowGulliesRunDownTheHillAndKnollsStandOnIt()
    {
        foreach (var (gx, _, wide, deep) in TestGround.Gullies)
        {
            if (wide < 5f) continue;
            int cut = 0, rows = 0;
            for (float z = 200f; z <= TestGround.Size; z += 2f)
            {
                float up = TestGround.Up(gx, z);
                if (up < 0.3f || up > 0.7f) continue;
                rows++;
                float from = gx - 16f, to = gx + 16f, a = TestGround.Height(from, z), b = TestGround.Height(to, z), dip = 0f;
                for (float x = from; x <= to; x += 0.5f) dip = Mathf.Max(dip, Mathf.Lerp(a, b, (x - from) / (to - from)) - TestGround.Height(x, z));
                if (dip > 0.4f * deep) cut++;
            }
            Assert.Greater(cut, rows * 0.6f, $"the gully at {gx} cut into the hill");
            Assert.Greater(rows, 10);
        }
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
        Assert.Greater(TestGround.Look(120f, 40f, TestGround.Flat, 0.75f, 0f).earth, 0.5f, "earth on a steep part");
        Assert.Less(TestGround.Look(120f, 40f, TestGround.Flat, 0.5f, 0f).earth, 0.05f, "grass on the hillside's ordinary slope");
        Assert.Greater(TestGround.Worn01(236f, 200f), 0.3f, "a worn line");
        Assert.AreEqual(TestGround.Height(123.4f, 56.7f), TestGround.Height(123.4f, 56.7f), "fixed, no seed");
    }

    [Test]
    public void PastItsEdgesTheGroundGoesOnAsAtTheEdge()
    {
        Assert.AreEqual(TestGround.Height(0f, 100f), TestGround.Height(-500f, 100f));
        Assert.AreEqual(TestGround.Height(TestGround.Size, 380f), TestGround.Height(TestGround.Size + 900f, 380f));
        Assert.AreEqual(TestGround.Height(200f, TestGround.Size), TestGround.Height(200f, TestGround.Size + 300f));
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
