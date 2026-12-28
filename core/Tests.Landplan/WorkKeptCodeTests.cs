using NUnit.Framework;

// Whose kept files a start may read (WorkKept.CodeOf): those of the same code, or of the same build where the player was compiled ahead and its code has no ids (#1791), with the same walls and the switches that shape the world.
public class WorkKeptCodeTests
{
    static readonly string[] Plain = { "Boat", "-people" };

    [Test]
    public void AnotherBuildsFilesAreNotReadAndTheSameBuildsAre()
    {
        string one = WorkKept.CodeOf("one", Plain, "walls");
        Assert.AreEqual(one, WorkKept.CodeOf("one", Plain, "walls"));
        Assert.AreNotEqual(one, WorkKept.CodeOf("two", Plain, "walls"));
        Assert.AreNotEqual(one, WorkKept.CodeOf("one", Plain, "other walls"));
        Assert.AreNotEqual(one, WorkKept.CodeOf("one", new[] { "Boat" }, "walls"));
        Assert.AreEqual(one, WorkKept.CodeOf("one", new[] { "Boat", "-people", "-logFile", "a.log" }, "walls"), "where its log goes shapes nothing");
    }

    [Test]
    public void WithIdsOfItsOwnTheCodeIsToldByThem()
    {
        string ours = WorkKept.CodeOf(Plain, "walls", typeof(WorkKept).Assembly);
        StringAssert.Contains(typeof(WorkKept).Assembly.ManifestModule.ModuleVersionId.ToString("N"), ours);
        Assert.AreNotEqual(ours, WorkKept.CodeOf(Plain, "walls", typeof(object).Assembly));
    }
}
