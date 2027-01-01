using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;

// The heap's walk (HeapWalk): who holds what, and nothing counted twice.
public class HeapWalkTests
{
    sealed class Holder
    {
        public float[] big = new float[1 << 20];
        public List<Holder> others = new();
        public Func<int> waiting;
    }

    static string Told(HeapWalk walk)
    {
        var to = new StringBuilder();
        walk.Tell(to);
        return to.ToString();
    }

    [Test]
    public void AnArrayIsWeighedToItsHolder()
    {
        var walk = new HeapWalk();
        walk.From("home", new Holder());
        Assert.That(walk.Reached, Is.InRange(4L << 20, (4L << 20) + 1000));
        Assert.That(Told(walk), Does.Contain("home: System.Single[]"));
    }

    [Test]
    public void WhatTwoHoldIsCountedOnceAndRingsEnd()
    {
        Holder a = new(), b = new();
        a.others.Add(b);
        b.others.Add(a);
        var walk = new HeapWalk();
        walk.From("first", a);
        long once = walk.Reached;
        walk.From("second", b);
        Assert.That(walk.Reached, Is.EqualTo(once));
        Assert.That(once, Is.InRange(8L << 20, (8L << 20) + 2000));
    }

    [Test]
    public void WhatAWaitingJobKeepsIsReached()
    {
        var kept = new byte[3 << 20];
        var walk = new HeapWalk();
        walk.From("queue", new Holder { big = null, waiting = () => kept.Length });
        Assert.That(walk.Reached, Is.GreaterThanOrEqualTo(3L << 20));
        Assert.That(Told(walk), Does.Contain("queue: System.Byte[]"));
    }

    [Test]
    public void DictionariesAndStructsAreLookedInto()
    {
        var all = new Dictionary<int, (int key, float[] numbers)> { [3] = (1, new float[1 << 18]) };
        var walk = new HeapWalk();
        walk.From("plans", all);
        Assert.That(walk.Reached, Is.GreaterThanOrEqualTo(1L << 20));
    }
}
