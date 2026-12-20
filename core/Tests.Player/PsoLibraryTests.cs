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

    [Test]
    public void AStaleLibraryStartsTheGameAgainOnceWithItsOwnArguments()
    {
        var plain = new[] { @"C:\Games\Boat\Boat.exe", "-aboard" };
        Assert.That(PsoLibrary.StartAgain(true, plain), Is.True);
        Assert.That(PsoLibrary.StartAgain(false, plain), Is.False);
        Assert.That(PsoLibrary.StartAgain(true, new[] { "Boat.exe", PsoLibrary.AgainArg }), Is.False);
        Assert.That(PsoLibrary.ArgumentsAgain(plain), Is.EqualTo("-aboard " + PsoLibrary.AgainArg));
        Assert.That(PsoLibrary.ArgumentsAgain(new[] { "Boat.exe" }), Is.EqualTo(PsoLibrary.AgainArg));
        var spaced = new[] { "Boat.exe", "-save-folder", @"C:\Users\A B\saves\", "-note", "say \"hi\"", "" };
        Assert.That(PsoLibrary.ArgumentsAgain(spaced), Is.EqualTo("-save-folder \"C:\\Users\\A B\\saves\\\\\" -note \"say \\\"hi\\\"\" \"\" " + PsoLibrary.AgainArg));
    }

    [Test]
    public void ATraceIsAskedWithItsFileAndThenNothingIsWarmed()
    {
        Assert.That(PsoLibrary.TraceTo(new[] { "Boat.exe", "-pso-trace", @"C:\t\warm.graphicsstate", "-aboard" }), Is.EqualTo(@"C:\t\warm.graphicsstate"));
        Assert.That(PsoLibrary.TraceTo(new[] { "Boat.exe", "-pso-trace" }), Is.Null);
        Assert.That(PsoLibrary.TraceTo(new[] { "Boat.exe", "-pso-trace", "-aboard" }), Is.Null);
        Assert.That(PsoLibrary.TraceTo(null), Is.Null);
        Assert.That(PsoLibrary.Warms(new[] { "Boat.exe", "-aboard" }), Is.True);
        Assert.That(PsoLibrary.Warms(new[] { "Boat.exe", "-pso-trace", "a.graphicsstate" }), Is.False);
        Assert.That(PsoLibrary.Warms(new[] { "Boat.exe", "-no-pso-warm" }), Is.False);
    }
}
