using System.IO;
using NUnit.Framework;

// An island's ground has no hole in it (451): wherever its broken cliffs take squares out of the grid, the rock's skin of every fineness stands in their place, on small islands and big ones and on home, and along the line where the two meet on old ground they share one edge but for a few places on steep ground, by the skins of 2 m and finer.
[Parallelizable(ParallelScope.Children)]
public class GroundWholeTests
{
    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    [TestCase("1:534970240")]
    [TestCase("1:534970304")]
    [TestCase("1:537460672")]
    [TestCase("2:536805219")]
    [TestCase("3:539164514")]
    [TestCase("6:534708176")]
    [TestCase("7:534970208")]
    [TestCase("1:home")]
    public void WhereGroundIsTakenOutRockStandsInItsPlace(string which)
    {
        var isle = new BrokenCliffsIsle(which);
        var of = new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(Folder(), isle.Rock), isle.kept);
        Assert.IsTrue(of.Any);
        for (int level = 0; level <= (which.EndsWith("home") ? CliffKey.Feet : CliffKey.Finest); level++)
        {
            var whole = GroundWhole.Of(of, level);
            TestContext.Out.WriteLine($"{which}, {CliffKey.CellOf(level)} m: {whole}");
            Assert.Zero(whole.bare, $"{which}, {CliffKey.CellOf(level)} m: {whole}");
            if (level != CliffKey.Coarsest && CliffKey.CellOf(level) <= isle.step) Assert.Less(whole.slits, 0.15f * whole.line, $"{which}, {CliffKey.CellOf(level)} m: {whole}");
        }
    }
}
