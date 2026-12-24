// Which shades are worth a draw (#1647): near the eye a finger's breadth throws one, farther off only what is some dots of the shadow's picture wide and long, and a thing standing on its line does not come and go.
using NUnit.Framework;
using UnityEngine;

public class ThinShadeTests
{
    [Test]
    public void NearByAThinThingThrowsOneAndFarOffItDoesNot()
    {
        Assert.IsTrue(ThinShade.Throws(0.03f, 1f, 3f, false), "a rope at arm's length");
        Assert.IsFalse(ThinShade.Throws(0.03f, 3f, 30f, true), "a rope across the beach");
        Assert.IsTrue(ThinShade.Throws(0.16f, 5f, 45f, false), "a mast wherever a shadow is drawn");
        Assert.IsFalse(ThinShade.Throws(0.2f, 0.2f, 30f, true), "a coconut across the beach");
        Assert.IsTrue(ThinShade.Throws(0.2f, 0.2f, 11f, false), "a coconut near by");
    }

    [Test]
    public void TheDotsGrowWithTheDistance()
    {
        Assert.Less(ThinShade.DotAt(2f), ThinShade.DotAt(10f));
        Assert.Less(ThinShade.DotAt(10f), ThinShade.DotAt(20f));
        Assert.Less(ThinShade.DotAt(20f), ThinShade.DotAt(40f));
        Assert.AreEqual(ThinShade.DotAt(40f), ThinShade.DotAt(400f));
        Assert.Less(ThinShade.DotAt(40f), 0.07f);
    }

    [Test]
    public void WhatStandsOnTheLineStaysAsItIs()
    {
        float line = ThinShade.Dots * ThinShade.DotAt(30f);
        Assert.IsTrue(ThinShade.Throws(line, 9f, 30f, true));
        Assert.IsFalse(ThinShade.Throws(line, 9f, 30f, false));
    }

    [Test]
    public void ThicknessIsTheMiddleOfAThingsThreeSizes()
    {
        Assert.AreEqual(2f, ThinShade.Thick(new Vector3(3f, -1f, 2f)), 1e-5f);
        Assert.AreEqual(3f, ThinShade.Longest(new Vector3(3f, -1f, 2f)), 1e-5f);
    }
}
