// The test ground (C143): its flat stretch is flat, its hillside rises from it, its river bends along the hill's foot under the water with a flat strip between the bend and the hill, and past its edges the ground goes on as at the edge.
using NUnit.Framework;
using UnityEngine;

public class TestGroundTests
{
    [Test]
    public void TheFlatStretchIsFlatAwayFromTheRiver()
    {
        int counted = 0;
        for (float x = 0f; x <= TestGround.Size; x += 10f)
            for (float z = 0f; z <= 120f; z += 10f)
            {
                if (TestGround.FromRiver(x, z) < TestGround.RiverHalf + TestGround.RiverBank) continue;
                Assert.AreEqual(TestGround.Flat, TestGround.Height(x, z), 1e-4f, $"{x}, {z}");
                Assert.AreEqual(TestSurface.Grass, TestGround.Surface(x, z), $"{x}, {z}");
                counted++;
            }
        Assert.Greater(counted, 400);
    }

    [Test]
    public void TheHillsideRisesFromTheFlatToItsTopAndCanBeWalked()
    {
        for (float x = 0f; x <= TestGround.Size; x += 50f)
        {
            float last = TestGround.Height(x, 260f);
            for (float z = 270f; z <= TestGround.Size; z += 10f)
            {
                float y = TestGround.Height(x, z);
                Assert.GreaterOrEqual(y, last - 1f, $"{x}, {z}");
                last = y;
            }
            Assert.Greater(TestGround.Height(x, TestGround.Size), TestGround.Flat + 25f, $"the top at {x}");
        }
        float steepest = 0f;
        for (float x = 0f; x <= TestGround.Size; x += 5f)
            for (float z = 230f; z <= TestGround.Size; z += 5f)
                if (TestGround.FromRiver(x, z) > TestGround.RiverHalf + TestGround.RiverBank + 2f)
                    steepest = Mathf.Max(steepest, TestGround.Slope(x, z));
        Assert.Greater(steepest, 0.3f, "steep enough to need terraces");
        Assert.Less(steepest, TestGround.Steep, "the hillside grass, not a cliff");
    }

    [Test]
    public void TheRiverBendsAlongTheHillsFootUnderTheWater()
    {
        float south = float.MaxValue;
        foreach (var p in TestGround.RiverLine)
        {
            if (p.x < 0f || p.x > TestGround.Size) continue;
            south = Mathf.Min(south, p.y);
            Assert.AreEqual(TestGround.Water - TestGround.RiverDepth, TestGround.Height(p.x, p.y), 0.05f, $"its middle at {p}");
            Assert.AreEqual(TestSurface.Bed, TestGround.Surface(p.x, p.y));
        }
        Assert.Less(TestGround.Height(0f, 228f), TestGround.Water, "it comes in at the west edge");
        Assert.Less(TestGround.Height(TestGround.Size, 226f), TestGround.Water, "and leaves at the east");
        Assert.Greater(228f - south, 50f, "a bend, not a straight run");
    }

    [Test]
    public void AFlatStripLiesBetweenTheBendAndTheHill()
    {
        int flat = 0;
        for (float z = 160f; z < 240f; z += 1f)
            if (TestGround.FromRiver(230f, z) > TestGround.RiverHalf && Mathf.Abs(TestGround.Height(230f, z) - TestGround.Flat) < 0.25f) flat++;
        Assert.GreaterOrEqual(flat, 15, "metres of flat ground north of the bend at x 230");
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
}
