using NUnit.Framework;

// Direct3D 12's pipeline library on disk (T95): one born under another build or grown past Largest is stale and goes once the game has quit; one born here is kept.
public class PsoLibraryTests
{
    [Test]
    public void ALibraryBornUnderAnotherBuildOrTooLargeIsStale()
    {
        Assert.That(PsoLibrary.Stale(false, 0, null, "b"), Is.False);
        Assert.That(PsoLibrary.Stale(true, 2_700_000, "b", "b"), Is.False);
        Assert.That(PsoLibrary.Stale(true, 2_700_000, "b\n", "b"), Is.False);
        Assert.That(PsoLibrary.Stale(true, 2_700_000, "a", "b"), Is.True);
        Assert.That(PsoLibrary.Stale(true, 2_700_000, null, "b"), Is.True);
        Assert.That(PsoLibrary.Stale(true, 35_583_706, "b", "b"), Is.True);
        Assert.That(PsoLibrary.Stale(true, 1000, "", ""), Is.True);
    }

    [Test, Category("Smoke")]
    public void TheMarkerIsWrittenOnlyWhenTheStartFoundNoLibrary()
    {
        Assert.That(PsoLibrary.BornHere(false), Is.True);
        Assert.That(PsoLibrary.BornHere(true), Is.False);
    }

    [Test]
    public void TheRemoverWaitsForTheGameAndQuotesThePath()
    {
        var said = PsoLibrary.Remover(42, @"C:\Users\O'Neil\Temp\dx12_pso_cache_lib.bin");
        Assert.That(said, Does.Contain("Wait-Process -Id 42"));
        Assert.That(said, Does.Contain(@"'C:\Users\O''Neil\Temp\dx12_pso_cache_lib.bin'"));
    }
}
