using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

// The low work's threads (T83): below the game's priority in play, the usual out of it, a loop inside them on them too, a loop not held when they are all busy, and a task waiting on tasks it queued never stuck.
public class LowWorkTests
{
    [Test]
    public void InPlayItsWorkRunsBelowTheGamesPriority()
    {
        LowWork.Below = true;
        try { Assert.That(Unwaited(LowWork.Run(() => Thread.CurrentThread.Priority)), Is.EqualTo(ThreadPriority.BelowNormal)); }
        finally { LowWork.Below = false; }
    }

    [Test]
    public void OutOfPlayItsWorkRunsAtTheUsualPriority()
    {
        Assert.That(Unwaited(LowWork.Run(() => Thread.CurrentThread.Priority)), Is.EqualTo(ThreadPriority.Normal));
    }

    [Test]
    public void ALoopInsideItStaysOnItsThreads()
    {
        int elsewhere = Unwaited(LowWork.Run(() =>
        {
            int off = 0;
            LowWork.For(0, 200, i =>
            {
                Thread.SpinWait(2000);
                if (!LowWork.OnOne) Interlocked.Increment(ref off);
            });
            return off;
        }));
        Assert.That(elsewhere, Is.EqualTo(0));
    }

    static T Unwaited<T>(Task<T> task)
    {
        while (!task.IsCompleted) Thread.Sleep(1);
        return task.Result;
    }

    [Test]
    public void ALoopFromAThreadOfItsOwnIsNotHeldByItsThreadsBusy()
    {
        var lows = LowWork.Threads;
        var hold = new ManualResetEventSlim();
        for (int i = 0; i < lows.Count; i++) LowWork.Run(() => hold.Wait());
        int sum = 0;
        var looping = Task.Factory.StartNew(() => LowWork.For(0, 100, i => Interlocked.Add(ref sum, i)), TaskCreationOptions.LongRunning);
        bool finished = looping.Wait(5000);
        hold.Set();
        Assert.That(finished, Is.True);
        Assert.That(sum, Is.EqualTo(4950));
    }

    [Test]
    public void ALoopsFailureIsThrownToItsCaller()
    {
        Assert.Throws<System.AggregateException>(() => LowWork.For(0, 50, i => { if (i == 30) throw new System.InvalidOperationException(); }));
    }

    [Test]
    public void EveryThreadWaitingOnWorkItQueuedStillFinishes()
    {
        var lows = new LowWork(2);
        var outer = new Task<int>[6];
        for (int i = 0; i < outer.Length; i++)
            outer[i] = Task.Factory.StartNew(() =>
            {
                var inner = Task.Factory.StartNew(() => 1, CancellationToken.None, TaskCreationOptions.None, lows);
                return inner.Result + 1;
            }, CancellationToken.None, TaskCreationOptions.None, lows);
        Assert.That(Task.WaitAll(outer, 10000), Is.True);
        foreach (var t in outer) Assert.That(t.Result, Is.EqualTo(2));
    }

    [Test]
    public void WhatAPlayerWaitsForGoesBeforeALoopsOtherPieces()
    {
        var lows = LowWork.Threads;
        int left = 40 * lows.Count, leftThen = -1;
        var loop = Task.Factory.StartNew(() => LowWork.For(0, left, i =>
        {
            Thread.Sleep(5);
            Interlocked.Decrement(ref left);
        }), TaskCreationOptions.LongRunning);
        Thread.Sleep(30);
        var first = LowWork.First(() => leftThen = Volatile.Read(ref left));
        while (!first.IsCompleted) Thread.Sleep(1);
        loop.Wait();
        Assert.That(leftThen, Is.GreaterThan(20 * lows.Count), "it waited for the loop to end");
    }

    [Test]
    public void WhatLiesOutOfSightWaitsWhileThePlayerIsHeldInTheDark()
    {
        LowWork.InTheDark = true;
        try
        {
            bool done = false;
            var far = LowWork.OutOfSight(() => done = true);
            Unwaited(LowWork.Run(() => 1));
            Thread.Sleep(50);
            Assert.That(done, Is.False);
            LowWork.InTheDark = false;
            Assert.That(Unwaited(LowWork.Run(() => far.Wait(5000))), Is.True);
            Assert.That(done, Is.True);
        }
        finally { LowWork.InTheDark = false; }
        Assert.That(Unwaited(LowWork.OutOfSight(() => 3)), Is.EqualTo(3), "and is work like any other in the light");
    }

    [Test]
    public void OneWhoCannotDoWithoutItStillHasIt()
    {
        LowWork.InTheDark = true;
        try { Assert.That(LowWork.OutOfSight(() => 5).Result, Is.EqualTo(5)); }
        finally { LowWork.InTheDark = false; }
    }
}
