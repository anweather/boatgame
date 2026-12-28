using NUnit.Framework;

// When a timing may begin (WorkersQuiet): not while the workers load the world, not at one quiet second between two busy ones, and in the end anyway.
public class WorkersQuietTests
{
    static WorkersQuiet After(params float[] shares)
    {
        var workers = new WorkersQuiet(16);
        double used = 100.0;
        workers.Told(0.0, used);
        for (int k = 0; k < shares.Length; k++) workers.Told(k + 1.0, used += shares[k] * 16.0);
        return workers;
    }

    [Test]
    public void ItIsQuietAfterThreeQuietSecondsOneAfterTheOther()
    {
        Assert.That(After(0.9f, 0.8f, 0.3f, 0.3f).Over, Is.False);
        Assert.That(After(0.9f, 0.3f, 0.3f, 0.7f, 0.3f, 0.3f).Over, Is.False);
        var rested = After(0.9f, 0.8f, 0.3f, 0.35f, 0.3f);
        Assert.That(rested.Rested);
        Assert.That(rested.Said, Is.EqualTo("# waited 5 s before the first view, until the game's workers were quiet"));
    }

    [Test]
    public void ItWaitsNoLongerThanAMinuteAndSaysThatTheyWereStillBusy()
    {
        var busy = new float[60];
        System.Array.Fill(busy, 0.9f);
        var workers = After(busy);
        Assert.That(workers.Over);
        Assert.That(workers.Rested, Is.False);
        Assert.That(workers.Said, Does.EndWith("still busy"));
    }
}
