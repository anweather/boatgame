using NUnit.Framework;
using UnityEngine;

// Where one walks as in a cave on the two ways to the city in the cave (WaysHere.Walked): in the rock and in the cove it holds, and where the sea lies at their door not out before the rock, where the cave knows of no ground and no water and one would fall without end; standing by themselves with no sea about, all of them.
public class WaysHereTests
{
    static readonly HollowWays Ways = new();
    static readonly Vector3 Cape = new(-165f, 4.7f, -99f), BeforeTheCave = new(-100f, -1f, 0f), SeaCave = new(5f, -1f, 0f), Cove = new(-90f, 1f, -90f), River = new(200f, -4f, -30f);

    static WaysHere At(float high) => new(Ways, new Vector3(3000f, high, 9000f), () => 0.0, Ways.whole);

    static bool Walked(WaysHere here, Vector3 p) => here.Walked(here.Out(p));

    [Test]
    public void OutBeforeTheRockTheWorldsOwnGroundAndSeaHold()
    {
        var here = At(-Ways.whole.WaterAt(-30f, -1f, 0f));
        Assert.IsTrue(here.OpensOnTheSea);
        Assert.IsFalse(Walked(here, Cape), "ashore on the cape");
        Assert.IsFalse(Walked(here, BeforeTheCave), "in the sea before the cave");
        foreach (var p in new[] { SeaCave, Cove, River }) Assert.IsTrue(Walked(here, p), p.ToString());
    }

    [Test]
    public void StandingByThemselvesAllOfThemIsACave()
    {
        var alone = At(60f);
        Assert.IsFalse(alone.OpensOnTheSea);
        foreach (var p in new[] { BeforeTheCave, SeaCave, Cove, River }) Assert.IsTrue(Walked(alone, p), p.ToString());
    }

    [Test]
    public void OutBeforeTheRockTheCaveHasNothingToStandOnOrSwimIn()
    {
        var farOff = new[] { new Vector3(300f, 40f, 170f), new Vector3(301f, 40f, 170f), new Vector3(300f, 40f, 171f) };
        var body = new PassageBody(new PassageShape(Ways.whole, farOff, new[] { 0, 1, 2 }), BeforeTheCave);
        for (int f = 0; f < 300; f++) body.Step(1f / 60f, new BodyAsks());
        Assert.Greater(body.washed, 1, "by the cave's rules one falls there and is set back to fall again, so they must not hold there");
    }
}
