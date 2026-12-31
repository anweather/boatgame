using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

// The low work's threads (T83): below the game's priority in play, the usual out of it, a loop inside them on them too, a loop not held when they are all busy, a task waiting on tasks it queued never stuck, and their end as the game quits: the sleeping woken and gone, a job in hand waited for no longer than said, nobody left waiting for work they no longer do.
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
    public void WhatFirstWorkAsksForInTurnIsFirstToo()
    {
        var lows = LowWork.Threads;
        using var hold = new ManualResetEventSlim();
        using var held = new CountdownEvent(lows.Count - 1);
        for (int i = 0; i < lows.Count - 1; i++)
            LowWork.Run(() =>
            {
                held.Signal();
                hold.Wait();
            });
        held.Wait();
        int turn = 0, own = 0;
        using var queued = new ManualResetEventSlim();
        var asks = LowWork.First(() =>
        {
            queued.Wait();
            LowWork.Run(() => own = Interlocked.Increment(ref turn));
        });
        var usual = LowWork.Run(() => Interlocked.Increment(ref turn));
        queued.Set();
        Unwaited(usual);
        hold.Set();
        asks.Wait();
        Assert.That(own, Is.EqualTo(1), "a task asked for by first work ran after one that was queued as usual");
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

    [Test]
    public void OnlySoManyWorkAsAreAllowedAndTheRestComeWhenTheyAre()
    {
        var lows = new LowWork(6);
        int Most()
        {
            int now = 0, most = 0;
            var all = new Task[24];
            for (int i = 0; i < all.Length; i++)
                all[i] = On(lows, () =>
                {
                    int at = Interlocked.Increment(ref now);
                    lock (lows) most = System.Math.Max(most, at);
                    Thread.Sleep(10);
                    Interlocked.Decrement(ref now);
                    return 0;
                });
            foreach (var t in all) Unwaited((Task<int>)t);
            return most;
        }
        lows.AtWork = 2;
        Thread.Sleep(30);
        Assert.That(Most(), Is.LessThanOrEqualTo(2));
        lows.AtWork = 6;
        Assert.That(Most(), Is.GreaterThan(2));
        lows.AtWork = 2;
        Assert.That(Ended(lows, 2.0, 10000), Is.EqualTo(0), "those asleep go too");
    }

    static double Seconds() => 0.0;

    static int Ended(LowWork lows, double within, int atMost)
    {
        var ending = Task.Factory.StartNew(() => lows.End(within, Seconds), TaskCreationOptions.LongRunning);
        Assert.That(ending.Wait(atMost), Is.True, "it waits longer than it was told");
        return ending.Result;
    }

    static Task<T> On<T>(LowWork lows, System.Func<T> work) => Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, lows);

    [Test]
    public void ToldToEndThoseAsleepWakeAndGo()
    {
        var lows = new LowWork(4);
        Assert.That(Unwaited(On(lows, () => 1)), Is.EqualTo(1));
        Thread.Sleep(50);
        Assert.That(Ended(lows, 1.0, 10000), Is.EqualTo(0), "threads still there");
        Assert.That(lows.End(0.0, Seconds), Is.EqualTo(0), "told again");
    }

    [Test]
    public void ToldToEndWithAJobInHandItWaitsNoLongerThanSaidAndTheJobIsNotCut()
    {
        var lows = new LowWork(3);
        using var begun = new ManualResetEventSlim();
        using var hold = new ManualResetEventSlim();
        var job = On(lows, () => { begun.Set(); hold.Wait(); return 7; });
        begun.Wait();
        Assert.That(Ended(lows, 0.2, 2000), Is.EqualTo(1), "only the one at work is left");
        hold.Set();
        Assert.That(lows.End(5.0, Seconds), Is.EqualTo(0), "its job done it goes too");
        Assert.That(job.Result, Is.EqualTo(7));
    }

    [Test]
    public void ToldToEndOneRestingInsideItsWorkGoesToo()
    {
        var lows = new LowWork(2);
        using var begun = new ManualResetEventSlim();
        var looking = On(lows, () =>
        {
            int looks = 0;
            while (!lows.Ended)
            {
                begun.Set();
                lows.Rest(60000);
                looks++;
            }
            return looks;
        });
        begun.Wait();
        Thread.Sleep(50);
        Assert.That(Ended(lows, 1.0, 10000), Is.EqualTo(0), "it rests on");
        Assert.That(looking.Result, Is.EqualTo(1));
    }

    [Test]
    public void WorkAskedAfterTheEndIsDoneByWhoAsks()
    {
        var lows = new LowWork(2);
        lows.End(5.0, Seconds);
        int asker = Thread.CurrentThread.ManagedThreadId;
        var late = On(lows, () => Thread.CurrentThread.ManagedThreadId);
        Assert.That(late.Wait(2000), Is.True, "whoever waits for it hangs");
        Assert.That(late.Result, Is.EqualTo(asker));
        var fails = On<int>(lows, () => throw new System.InvalidOperationException());
        Assert.That(fails.IsFaulted, Is.True, "what fails is kept in the task, not thrown at who asks");
    }

    [Test]
    public void WorkNotBegunAtTheEndIsDoneByWhoWaitsForIt()
    {
        var lows = new LowWork(1);
        using var begun = new ManualResetEventSlim();
        using var hold = new ManualResetEventSlim();
        On(lows, () => { begun.Set(); hold.Wait(); return 0; });
        begun.Wait();
        bool done = false;
        var behind = On(lows, () => done = true);
        lows.End(0.0, Seconds);
        hold.Set();
        Assert.That(lows.End(5.0, Seconds), Is.EqualTo(0));
        Assert.That(done, Is.False, "a queue is not worked off as the game quits");
        behind.Wait();
        Assert.That(done, Is.True);
    }
}
