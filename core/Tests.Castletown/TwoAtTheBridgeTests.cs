using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// Two friends at a drawbridge of the castle town (#1824), one of them the host, with 150 ms each way between their machines and one message in twenty said again later: whoever turns the bars, both see the leaf move with them, up, down, from half way and stopped, and a bridge that waited for somebody to step off goes on the way it went.
public class TwoAtTheBridgeTests
{
    sealed class Wire
    {
        readonly Random chance = new(571);
        readonly List<(double at, Action comes)> under = new();
        double last;

        public void Sends(double now, Action comes)
        {
            last = Math.Max(last, now + 0.15 + (chance.Next(20) == 0 ? 0.3 : 0.0));
            under.Add((last, comes));
        }

        public void Brings(double now)
        {
            var due = under.Where(m => m.at <= now).ToList();
            under.RemoveAll(m => m.at <= now);
            foreach (var m in due) m.comes();
        }
    }

    sealed class Two
    {
        public const float Tick = 1f / 60f;
        public readonly CastleBridges host = new(2), friend = new(2);
        readonly CastleWindlass crew = new();
        readonly Wire toHost = new(), toFriend = new();
        public double now = 1000.0;
        public int hostHands, friendHands;
        public bool onTheLeaf;
        public float apart;
        int said;
        double nextSay;

        public void Runs(double seconds)
        {
            apart = 0f;
            var was = new Queue<float>();
            for (double end = now + seconds; now < end; now += Tick)
            {
                toHost.Brings(now);
                toFriend.Brings(now);
                int says = CastleWindlass.Says(friendHands, onTheLeaf);
                if (says != said || says != 0 && now >= nextSay)
                {
                    (said, nextSay) = (says, now + CastleWindlass.SaysEvery);
                    double at = now;
                    toHost.Sends(now, () => crew.Hears(1, 0, says, at));
                }
                var hands = new[] { hostHands, 0 };
                crew.Into(hands, now);
                host.Step(now, Tick, hands, g => g == 0 && crew.Waits(0, now));
                if (host.ToTell(now))
                {
                    string text = host.Text();
                    toFriend.Sends(now, () => Assert.That(friend.Hears(text), Is.True));
                }
                friend.Follows(Tick);
                was.Enqueue(host.all[0].down);
                if (was.Count > 40) was.Dequeue();
                apart = Math.Max(apart, was.Min(d => Math.Abs(d - friend.all[0].down)));
            }
        }
    }

    [TestCase(true)]
    [TestCase(false)]
    public void WhoeverTurnsItBothSeeItMove(bool theHost)
    {
        var two = new Two();
        void Hands(int many) => (two.hostHands, two.friendHands) = theHost ? (many, 0) : (0, many);
        two.Runs(6.0);
        var steps = new (int hands, double seconds)[] { (1, 14.0), (0, 7.0), (1, 2.0), (0, 1.0), (2, 1.5), (0, 8.0), (1, 9.0), (0, 6.0) };
        foreach (var (hands, seconds) in steps)
        {
            Hands(hands);
            two.Runs(seconds);
            Assert.That(two.apart, Is.LessThan(0.03f), $"with {hands} hands on it the friend's leaf was {two.apart:0.00} from where the host has had it in the last 0.7 s");
        }
        Assert.That(two.friend.all[0].down, Is.EqualTo(two.host.all[0].down).Within(0.001f));
        Assert.That(two.friend.Shuts(), Has.Count.EqualTo(two.host.Shuts().Count));
    }

    [Test]
    public void AFriendsHandThatWaitsForSomebodyToStepOffGoesOnTheSameWay()
    {
        var two = new Two { friendHands = 1 };
        two.Runs(5.0);
        float half = two.host.all[0].down;
        Assert.That(half, Is.InRange(0.5f, 0.7f));
        two.onTheLeaf = true;
        two.Runs(2.0);
        Assert.That(two.host.all[0].down, Is.EqualTo(half).Within(0.05f), "it moved with somebody on it");
        Assert.That(two.host.all[0].blocked, Is.True);
        two.onTheLeaf = false;
        two.Runs(9.0);
        Assert.That(two.host.all[0].down, Is.Zero, "it turned about when they were off");
    }

    [Test]
    public void AHandNotHeardOfHasLetGo()
    {
        var crew = new CastleWindlass();
        crew.Hears(3, 1, 2, 50.0);
        var hands = new int[2];
        crew.Into(hands, 51.0);
        Assert.That(hands, Is.EqualTo(new[] { 0, 2 }));
        hands = new int[2];
        crew.Into(hands, 53.0);
        Assert.That(hands, Is.EqualTo(new[] { 0, 0 }));
        crew.Hears(3, -1, 0, 54.0);
        Assert.DoesNotThrow(() => crew.Into(hands, 54.0));
    }
}
