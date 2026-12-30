// The village's places to rest as they are kept (RestingPlacesKept): nobody waits for them, they are worked out once for a world and its homes, the ones known of the same world stand while new homes are worked out, another world's never do, and what goes wrong is told and leaves none.
using System;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

public class RestingPlacesKeptTests
{
    static List<RestingPlaces.Place> One(int seed) => new() { new RestingPlaces.Place(RestingPlaces.Kind.Bench, new Vector3(seed, 0f, 0f), 0f, Rest.Pose.Sitting, 1) };

    static IReadOnlyList<RestingPlaces.Place> Known(RestingPlacesKept kept, int seed, object homes, Func<IReadOnlyList<RestingPlaces.Place>, bool> until)
    {
        IReadOnlyList<RestingPlaces.Place> all = null;
        Assert.IsTrue(SpinWait.SpinUntil(() => until(all = kept.For(seed, homes)), 10000));
        return all;
    }

    [Test]
    public void TheyAreWorkedOutOnceAndNobodyWaitsForThem()
    {
        int asked = 0;
        using var may = new ManualResetEventSlim();
        var kept = new RestingPlacesKept(seed =>
        {
            Interlocked.Increment(ref asked);
            may.Wait();
            return One(seed);
        }, Assert.IsNull);
        Assert.AreEqual(0, kept.For(3, null).Count);
        may.Set();
        var first = Known(kept, 3, null, all => all.Count > 0);
        Assert.AreSame(first, kept.For(3, null));
        Assert.AreEqual(1, asked);
    }

    [Test]
    public void NewHomesKeepTheOldPlacesMeanwhileButAnotherWorldDoesNot()
    {
        using var may = new ManualResetEventSlim(true);
        var kept = new RestingPlacesKept(seed =>
        {
            may.Wait();
            return One(seed);
        }, Assert.IsNull);
        var first = Known(kept, 3, "old homes", all => all.Count > 0);
        may.Reset();
        Assert.AreSame(first, kept.For(3, "new homes"));
        Assert.AreEqual(0, kept.For(4, "new homes").Count);
        may.Set();
        Assert.AreEqual(4f, Known(kept, 4, "new homes", all => all.Count > 0)[0].at.x);
    }

    [Test]
    public void WhatGoesWrongIsToldOnceAndLeavesNone()
    {
        var told = new List<Exception>();
        var kept = new RestingPlacesKept(_ => throw new InvalidOperationException("no village"), told.Add);
        Known(kept, 1, null, _ => told.Count > 0);
        Assert.AreEqual(0, kept.For(1, null).Count);
        Assert.AreEqual("no village", told[0].Message);
        Assert.AreEqual(1, told.Count);
    }
}
