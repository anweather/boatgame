// An island several test processes want at once is made by one of them while the others wait (IslandsKeptInTheCore.Alone, #625): nobody else gets in while it is held, the next one does when it is let go, and one who has waited too long goes on by itself.
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

public class MadeOnceTests
{
    static string File() => Path.Combine(Path.GetTempPath(), "boat-made-once-" + Guid.NewGuid().ToString("N"), "isle");

    [Test]
    public void OneAtATime()
    {
        string file = File();
        int within = 0, most = 0;
        Parallel.For(0, 6, new ParallelOptions { MaxDegreeOfParallelism = 6 }, _ =>
        {
            using var held = IslandsKeptInTheCore.Alone(file, 600);
            Assert.IsNotNull(held);
            most = Math.Max(most, Interlocked.Increment(ref within));
            Thread.Sleep(20);
            Interlocked.Decrement(ref within);
        });
        Assert.AreEqual(1, most);
        Directory.Delete(Path.GetDirectoryName(file), true);
    }

    [Test]
    public void WhoHasWaitedTooLongGoesOn()
    {
        string file = File();
        using (IslandsKeptInTheCore.Alone(file, 10))
            Assert.IsNull(IslandsKeptInTheCore.Alone(file, 2));
        using var next = IslandsKeptInTheCore.Alone(file, 10);
        Assert.IsNotNull(next);
    }
}
