// The baked fire (X37, X41): its flow the same for a seed, its heat rising, its loop closing without a jump, its tiling fire wrapping side to side, its heat's contrast sharpened about the middle, the near fires baked at 512 px a frame, and its sheet laid out frame by frame from the top left.
using NUnit.Framework;

public class FireBakeTests
{
    static FireRecipe Small(FireRecipe r) => r.Sized(64, 16, 4);

    [Test]
    public void TheSameSeedBakesTheSameFireAndAnotherSeedAnother()
    {
        var a = FireFrames.Bake(Small(FireRecipe.Bonfire()));
        var b = FireFrames.Bake(Small(FireRecipe.Bonfire()));
        var other = Small(FireRecipe.Bonfire());
        other.Seed += 1;
        var c = FireFrames.Bake(other);
        for (int f = 0; f < a.Count; f++)
        {
            CollectionAssert.AreEqual(a.Heat[f], b.Heat[f]);
            CollectionAssert.AreEqual(a.Soot[f], b.Soot[f]);
            CollectionAssert.AreEqual(a.MoveY[f], b.MoveY[f]);
        }
        Assert.That(Apart(a, c), Is.GreaterThan(0.001f));
    }

    static float Apart(FireFrames a, FireFrames b)
    {
        double sum = 0;
        for (int i = 0; i < a.Heat[0].Length; i++) sum += System.Math.Abs(a.Heat[0][i] - b.Heat[0][i]);
        return (float)(sum / a.Heat[0].Length);
    }

    [Test]
    public void TheHeatRisesFromTheBed()
    {
        foreach (var recipe in FireRecipe.All())
        {
            var flow = new FireFlow(Small(recipe));
            flow.Frame();
            float first = Top(flow), centre = flow.HeatHeight();
            for (int i = 0; i < 7; i++) flow.Frame();
            Assert.That(Top(flow), Is.GreaterThan(first + 0.025f), recipe.Name);
            Assert.That(flow.HeatHeight(), Is.GreaterThan(centre), recipe.Name);
            double lift = 0, heat = 0;
            for (int i = 0; i < flow.HeatField.Length; i++)
            {
                lift += flow.HeatField[i] * flow.V[i];
                heat += flow.HeatField[i];
            }
            Assert.That(lift / heat, Is.GreaterThan(0.05), recipe.Name);
        }
    }

    static float Top(FireFlow flow)
    {
        int n = flow.N;
        for (int y = n - 1; y >= 0; y--)
            for (int x = 0; x < n; x++)
                if (flow.HeatField[y * n + x] > 0.1f) return (y + 0.5f) / n;
        return 0f;
    }

    [Test]
    public void TheLoopClosesAsSmoothlyAsAnyStep()
    {
        foreach (var recipe in FireRecipe.All())
        {
            var frames = FireFrames.Bake(Small(recipe));
            float seam = frames.Difference(frames.Count - 1, 0), most = 0f;
            for (int f = 0; f + 1 < frames.Count; f++) most = System.Math.Max(most, frames.Difference(f, f + 1));
            Assert.That(seam, Is.LessThanOrEqualTo(System.Math.Max(most, 1.5f * frames.MeanStep())), recipe.Name);
            Assert.That(seam, Is.GreaterThan(0f), recipe.Name);
        }
    }

    [Test]
    public void TheMeadowsWallWrapsSideToSide()
    {
        var frames = FireFrames.Bake(Small(FireRecipe.MeadowWall()));
        int n = frames.Size;
        double wrap = 0, inside = 0;
        for (int f = 0; f < frames.Count; f++)
            for (int y = 0; y < n; y++)
            {
                var heat = frames.Heat[f];
                wrap += System.Math.Abs(heat[y * n + n - 1] - heat[y * n]);
                inside += System.Math.Abs(heat[y * n + n / 2] - heat[y * n + n / 2 - 1]);
            }
        Assert.That(wrap, Is.LessThan(inside * 2.0 + 1e-3));
    }

    [Test]
    public void NoFrameReachesTheTopOfItsSquare()
    {
        foreach (var recipe in FireRecipe.All())
        {
            var frames = FireFrames.Bake(Small(recipe));
            int n = frames.Size;
            for (int f = 0; f < frames.Count; f++)
                for (int x = 0; x < n; x++) Assert.AreEqual(0f, frames.Heat[f][(n - 1) * n + x], recipe.Name);
        }
    }

    [Test]
    public void TheSheetIsEightByEightFromTheTopLeftEachFrameUpright()
    {
        var frames = new FireFrames(64, 4);
        for (int f = 0; f < 64; f++)
        {
            frames.Heat[f] = new float[16];
            frames.Soot[f] = new float[16];
            frames.MoveX[f] = new float[16];
            frames.MoveY[f] = new float[16];
            for (int i = 0; i < 16; i++)
            {
                frames.Heat[f][i] = f / 63f;
                frames.Soot[f][i] = i / 15f;
                frames.MoveY[f][i] = FireSheet.MotionRange;
                frames.MoveX[f][i] = -FireSheet.MotionRange;
            }
        }
        var sheet = FireSheet.Of(frames);
        Assert.AreEqual(8, sheet.Columns);
        Assert.AreEqual(32, sheet.Size);
        Assert.AreEqual(32 * 32 * 3, sheet.Fire.Length);
        Assert.AreEqual(new UnityEngine.Vector2Int(4, 4), sheet.Corner(9));
        Assert.AreEqual((4 + 3) * 32 + 4, sheet.Pixel(9, 0, 0));
        Assert.AreEqual(4 * 32 + 4 + 3, sheet.Pixel(9, 3, 3));
        for (int f = 0; f < 64; f++)
        {
            int column = f % 8, row = f / 8;
            int top = (row * 4) * 32 + column * 4;
            Assert.AreEqual(FireSheet.Byte(f / 63f), sheet.Fire[top * 3]);
            Assert.AreEqual(FireSheet.Byte(12 / 15f), sheet.Fire[top * 3 + 1]);
            Assert.AreEqual(255, sheet.Motion[top * 3 + 1]);
            Assert.AreEqual(0, sheet.Motion[top * 3]);
        }
        Assert.AreEqual(FireSheet.MotionRange, FireSheet.MotionFrom(255), 0.002f);
    }

    [Test]
    public void TheContrastSharpensTheHeatAboutItsMiddle()
    {
        var plain = new FireRecipe();
        var sharp = new FireRecipe { Contrast = 1.6f };
        foreach (float h in new[] { 0f, 0.2f, 0.5f, 0.8f, 1f }) Assert.AreEqual(h, plain.Shaped(h), 1e-6f);
        Assert.AreEqual(0.5f, sharp.Shaped(0.5f), 1e-5f);
        Assert.That(sharp.Shaped(0.3f), Is.LessThan(0.3f));
        Assert.That(sharp.Shaped(0.7f), Is.GreaterThan(0.7f));
        Assert.AreEqual(0f, sharp.Shaped(-0.2f));
        Assert.AreEqual(1f, sharp.Shaped(1.3f));
        for (int i = 1; i <= 100; i++) Assert.That(sharp.Shaped(i / 100f), Is.GreaterThanOrEqualTo(sharp.Shaped((i - 1) / 100f)));
    }

    [Test]
    public void TheNearFiresBakeAt512PixelsAFrame()
    {
        Assert.AreEqual(512, FireRecipe.Bonfire().Grid);
        Assert.AreEqual(512, FireRecipe.Torch().Grid);
        Assert.AreEqual(64, FireRecipe.Bonfire().Frames);
        Assert.AreEqual(64, FireRecipe.Torch().Frames);
    }
}
