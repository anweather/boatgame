using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Which island is made before which (brief 561): the nearest, one ahead before one as near astern, the one stood on before all; one at a time where the machine has few threads and two where it has many, a nearer one begun at once though a farther one is being made; and the crew's pace, which a jump does not count in.
public class WhoComesFirstTests
{
    static readonly Vector2 North = new(0f, 8f);

    [Test]
    public void LyingStillTheNearestShoreComesFirst()
    {
        Assert.That(WhoComesFirst.Rank(new Vector2(1000f, 0f), 200f, Vector2.zero), Is.EqualTo(800f));
        Assert.That(WhoComesFirst.Rank(new Vector2(0f, -900f), 200f, Vector2.zero), Is.LessThan(WhoComesFirst.Rank(new Vector2(0f, 1000f), 200f, Vector2.zero)));
    }

    [Test]
    public void UnderWayTheOneAheadComesBeforeTheOneAstern()
    {
        float ahead = WhoComesFirst.Rank(new Vector2(0f, 2200f), 200f, North), beside = WhoComesFirst.Rank(new Vector2(2200f, 0f), 200f, North), astern = WhoComesFirst.Rank(new Vector2(0f, -1200f), 200f, North);
        Assert.That(ahead, Is.LessThan(astern), "two kilometres ahead before one astern");
        Assert.That(ahead, Is.LessThan(beside));
        Assert.That(beside, Is.EqualTo(2000f).Within(0.01f));
    }

    [Test]
    public void TheOneStoodOnComesFirstWhicheverWayOneGoes([Values(-1f, 1f)] float way)
    {
        float here = WhoComesFirst.Rank(new Vector2(0f, 250f * way), 300f, North), next = WhoComesFirst.Rank(new Vector2(0f, 700f), 200f, North);
        Assert.That(here, Is.EqualTo(-50f));
        Assert.That(here, Is.LessThan(next));
        Assert.That(WhoComesFirst.Rank(new Vector2(0f, 340f * way), 200f, North), Is.EqualTo(140f).Within(0.001f), "nor does the way count at its shore");
    }

    static List<(float, bool)> Unmade(params (float, bool)[] all) => new(all);

    [Test]
    public void WithFewThreadsOneAtATimeAndTheNearestIsNeverHeld()
    {
        var all = Unmade((700f, true), (150f, false), (900f, false));
        Assert.That(MakingTurns.Due(all, 1, false), Is.True, "nearer than the one being made");
        Assert.That(MakingTurns.Due(all, 2, false), Is.False);
        Assert.That(MakingTurns.Due(all, 0, false), Is.False, "begun already");
        Assert.That(MakingTurns.Nearest(all), Is.EqualTo(150f));
    }

    [Test]
    public void WithManyThreadsTwoAtATime()
    {
        var all = Unmade((150f, true), (700f, false), (900f, false));
        Assert.That(MakingTurns.Due(all, 1, true), Is.True);
        Assert.That(MakingTurns.Due(all, 2, true), Is.False);
        Assert.That(MakingTurns.Nearest(Unmade()), Is.EqualTo(float.MaxValue));
    }

    [Test]
    public void OfTwoAsNearOneIsFirst()
    {
        var all = Unmade((300f, false), (300f, false));
        Assert.That((MakingTurns.Before(all, 0), MakingTurns.Before(all, 1)), Is.EqualTo((0, 1)));
    }

    [Test]
    public void ThePaceIsFeltInAFewSecondsAndAJumpIsNotCounted()
    {
        var going = new EyeGoing();
        for (int k = 0; k <= 100; k++) going.Look(new Vector2(0f, 60f * k * 0.1f), k * 0.1);
        Assert.That(going.Pace.y, Is.EqualTo(60f).Within(1f));
        going.Look(new Vector2(90000f, 0f), 10.1);
        Assert.That(going.Pace, Is.EqualTo(Vector2.zero));
    }
}
