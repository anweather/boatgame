using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// The one budget a frame (FrameShare): given at once while nothing new is on, held between the streams once something is, and nobody kept waiting for long.
public class FrameShareTests
{
    static readonly string[] Streams = { "islands", "rock", "ship", "far" };

    static List<string[]> Sailed(FrameShare share, int frames, double workMs)
    {
        var all = new List<string[]>();
        double clock = 0.0;
        for (int f = 0; f < frames; f++)
        {
            var had = new List<string>();
            foreach (string who in Streams)
            {
                if (!share.Begin(who, f, clock)) continue;
                clock += workMs / 1000.0;
                share.End(clock);
                had.Add(who);
            }
            all.Add(had.ToArray());
            clock += 0.01;
        }
        return all;
    }

    [Test]
    public void EveryTurnIsGivenWhileNothingNewIsOn()
    {
        var share = new FrameShare();
        Assert.That(Sailed(share, 40, 3.0), Is.All.EqualTo(Streams));
        share.Join("rock");
        share.Leave("rock");
        Assert.That(Sailed(share, 40, 3.0), Is.All.EqualTo(Streams));
    }

    [TestCase(0.3, 4)]
    [TestCase(0.9, 3)]
    [TestCase(1.2, 2)]
    [TestCase(3.0, 1)]
    public void OnceSharedAFrameHoldsOneBudgetAndNobodyStarves(double workMs, int most)
    {
        var share = new FrameShare();
        share.Join("rock");
        var frames = Sailed(share, 400, workMs);
        Assert.That(frames.Max(f => f.Length), Is.LessThanOrEqualTo(most));
        Assert.That(frames.Min(f => f.Length), Is.GreaterThanOrEqualTo(1), "a frame with work waiting does some");
        foreach (string who in Streams)
        {
            int waited = 0, longest = 0;
            foreach (var f in frames) longest = System.Math.Max(longest, waited = f.Contains(who) ? 0 : waited + 1);
            Assert.That(longest, Is.LessThanOrEqualTo(2 * FrameShare.MostWaits), who);
        }
    }

    [Test]
    public void OneThatIsOwedAndDoesNotComeHoldsNobodyUpForLong()
    {
        var share = new FrameShare();
        share.Join("rock");
        for (int f = 0; f <= FrameShare.MostWaits; f++)
        {
            Assert.That(share.Begin("islands", f, 0.0), Is.EqualTo(f < FrameShare.MostWaits));
            if (f < FrameShare.MostWaits) share.End(0.004);
            if (f < FrameShare.MostWaits) Assert.That(share.Begin("rock", f, 0.0), Is.False);
        }
        Assert.That(share.Begin("islands", FrameShare.MostWaits + 1, 0.0), Is.True);
    }

    [Test]
    public void ALongPieceOfWorkSeesWhenTheFrameIsSpent()
    {
        var share = new FrameShare();
        share.Join("ship");
        Assert.That(share.Begin("ship", 1, 0.0), Is.True);
        Assert.That(share.Left(0.001), Is.True);
        Assert.That(share.Left(0.0021), Is.False);
    }

    static int Steps(FrameShare share, double workMs)
    {
        double clock = 0.0;
        int steps = 0;
        Assert.IsTrue(share.Begin("islands", 1, clock));
        do
        {
            clock += workMs / 1000.0;
            steps++;
        }
        while (steps < 1000 && share.More(clock));
        share.End(clock);
        return steps;
    }

    [Test]
    public void InTheDarkAFrameDoesManyPartsAndInTheLightAFew()
    {
        var share = new FrameShare();
        Assert.AreEqual(1, Steps(share, 1.0), "one part a frame while nothing new is on");
        share.Join("rock");
        Assert.AreEqual(2, Steps(new FrameShareWith("rock").share, 1.0));
        share = new FrameShare { InTheDark = true };
        Assert.That(Steps(share, 1.0), Is.InRange(59, 61), "nobody sees the frame");
        Assert.IsFalse(share.Begin("far", 1, 1.0), "and still it ends, so that the bar moves");
        Assert.IsTrue(share.Begin("far", 2, 1.0));
    }

    [Test]
    public void WhatTheHeldPlayerWaitsForIsNeverKeptWaitingByWhatIsBeingRaised()
    {
        var share = new FrameShare { InTheDark = true };
        for (int frame = 1; frame <= 20; frame++)
        {
            double clock = frame;
            Assert.IsTrue(share.Begin("islands", frame, clock));
            share.End(clock + FrameShare.DarkMs / 1000.0 + 0.001);
            Assert.IsFalse(share.Begin("ship", frame, clock + 0.1));
            Assert.IsTrue(share.Begin("far", frame, clock + 0.1, true), "home's far shape is what one is let go before");
            share.End(clock + 0.11);
        }
        share = new FrameShare();
        share.Join("islands");
        Assert.IsTrue(share.Begin("islands", 21, 21.0));
        share.End(21.01);
        Assert.IsFalse(share.Begin("far", 21, 21.01, true), "seen frames keep their budget");
    }

    [Test]
    public void ATurnNeverHandedBackHoldsOnlyItsOwnPicture()
    {
        var share = new FrameShare();
        share.Join("rock");
        Assert.That(share.Begin("village", 1, 0.0), Is.True);
        Assert.That(share.Begin("village", 2, 0.02), Is.True);
        Assert.That(share.Left(0.021), Is.True);
        share.End(0.021);
        Assert.That(share.SpentMs, Is.EqualTo(1.0).Within(1e-9));
    }

    sealed class FrameShareWith
    {
        public readonly FrameShare share = new();

        public FrameShareWith(string who) => share.Join(who);
    }
}
