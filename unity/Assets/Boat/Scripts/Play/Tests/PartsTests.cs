using NUnit.Framework;
using UnityEngine;

// The parts' rules that don't need Play mode: an arm's elbow keeps its bones' lengths, and a mast is
// sized so a full sail across a gale breaks it while a reefed one, or a fresh breeze, doesn't.
public class PartsTests
{
    [Test]
    public void TheElbowKeepsTheBones([Values(0.3f, 0.45f, 0.58f)] float reach)
    {
        var shoulder = new Vector3(0.2f, 1.4f, 0f);
        var hand = shoulder + new Vector3(0.1f, -0.3f, 1f).normalized * reach;
        var elbow = Arms.Elbow(shoulder, hand, Vector3.down);
        Assert.AreEqual(Arms.UpperArm, Vector3.Distance(shoulder, elbow), 1e-3f);
        Assert.AreEqual(Arms.Forearm, Vector3.Distance(elbow, hand), 1e-3f);
        Assert.Less(elbow.y, (shoulder.y + hand.y) * 0.5f, "the elbow bends down");
    }

    [Test]
    public void AStretchedArmStaysStraight()
    {
        var shoulder = Vector3.zero;
        var hand = new Vector3(0f, 0f, 1.5f);
        var elbow = Arms.Elbow(shoulder, hand, Vector3.down);
        Assert.AreEqual(0f, Vector3.Cross(elbow - shoulder, hand - shoulder).magnitude, 1e-4f);
    }

    // The sail's push square to the wind (Sail: a flat plate, its most), times its height over the mast's foot.
    static float Bending(BoatDesign d, float wind, float set)
    {
        float cn = d.squareSail ? 1.15f : 1.3f;
        return 0.5f * 1.225f * wind * wind * d.sailArea * set * cn * d.MastArm;
    }

    [Test]
    public void AGaleBreaksAFullSailsMast([Values(0, 1, 2)] int boat)
    {
        var d = new[] { BoatDesign.Raft, BoatDesign.Canoe, BoatDesign.Longship }[boat];
        Assert.Greater(Bending(d, 20f, 1f), d.MastStrength, "full sail, gale");
        Assert.Less(Bending(d, 20f, 0.5f), d.MastStrength, "reefed, gale");
        Assert.Less(Bending(d, 15f, 1f), d.MastStrength, "full sail, strong wind and the boat's own speed");
    }
}
