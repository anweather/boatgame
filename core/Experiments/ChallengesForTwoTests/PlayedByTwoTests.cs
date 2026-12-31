using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

// The fifteen challenges for two, played to the end by two scripted friends: they can be done, not by one alone, the same each time, and a slip never ends one.
public sealed class PlayedByTwoTests
{
    static readonly int[] Kept = { 11, 9, 1, 3, 2, 10, 0 };
    static IEnumerable<int> All => Enumerable.Range(0, AllFifteen.Many);

    static Challenge Plays(int which, int seed, int still = -1, float most = 240f)
    {
        Challenge c = AllFifteen.Begins(which, seed);
        while (!c.done && c.clock < most)
        {
            Wish a = c.Wants(0), b = c.Wants(1);
            c.Steps(still == 0 ? new Wish() : a, still == 1 ? new Wish() : b);
            c.sounds.Clear();
        }
        return c;
    }

    [TestCaseSource(nameof(All))]
    public void TwoFriendsCanDoIt(int which)
    {
        int done = 0;
        Parallel.For(1, 41, seed =>
        {
            if (Plays(which, seed).done) System.Threading.Interlocked.Increment(ref done);
        });
        Assert.That(done, Is.GreaterThanOrEqualTo(36));
    }

    [TestCaseSource(nameof(Kept))]
    public void OneAloneCannot(int which)
    {
        for (int still = 0; still < 2; still++)
            for (int seed = 1; seed <= 4; seed++)
                Assert.That(Plays(which, seed, still, 120f).done, Is.False, $"seed {seed}, {still} stands still");
    }

    [TestCaseSource(nameof(All))]
    public void TheSameFriendsPlayTheSameAgain(int which)
    {
        Challenge a = Plays(which, 5), b = Plays(which, 5);
        Assert.That((a.clock, a.slips, a.two[0].at, a.two[1].at), Is.EqualTo((b.clock, b.slips, b.two[0].at, b.two[1].at)));
    }

    [TestCaseSource(nameof(All))]
    public void NobodyLeavesTheWorldAndEverythingFitsWhatIsDrawn(int which)
    {
        Shown shown = new Shown();
        for (int seed = 1; seed <= 3; seed++)
        {
            Challenge c = AllFifteen.Begins(which, seed);
            for (int i = 0; i < 60 * 60; i++)
            {
                c.Steps(c.Wants(0), c.Wants(1));
                c.sounds.Clear();
                for (int who = 0; who < 2; who++)
                {
                    Vector3 p = c.two[who].at;
                    Assert.That(Mathf.Abs(p.x) < 60f && p.y > -5f && p.y < 20f && Mathf.Abs(p.z) < 80f, $"{p.x} {p.y} {p.z} at {c.clock}");
                }
                if (i % 30 != 0) continue;
                for (int viewer = -1; viewer < 2; viewer++)
                {
                    c.Shows(shown, viewer);
                    Assert.That(shown.many.Max(), Is.LessThan(Shown.Most));
                }
            }
        }
    }

    [Test]
    public void AHandRaisedIsASignAndAHandThatHoldsIsNot()
    {
        Body b = new Body();
        b.Feels(new Wish { left = true });
        Assert.That(b.Sign, Is.EqualTo(1));
        b.Feels(new Wish { left = true, right = true });
        Assert.That(b.Sign, Is.EqualTo(3));
        b.leftTook = true;
        Assert.That(b.Sign, Is.EqualTo(2));
    }

    [Test]
    public void ACoalIsTooHotForOnePairOfHands()
    {
        Assert.That(2f * HotCoal.Cools, Is.LessThan(HotCoal.Burns));
        Assert.That(4f * HotCoal.Cools, Is.GreaterThan(HotCoal.Burns));
    }
}
