// A gust throws an empty-handed sailor off downwind (B103), and the sailor keeps the boat's own way as they go, so a boat running before the wind does not catch them again (C156, found on the grown home island).
using NUnit.Framework;
using UnityEngine;

public class GustThrowTests
{
    static void Near(Vector3 want, Vector3 got) => Assert.Less((want - got).magnitude, 1e-4f, $"want {want}, got {got}");

    [Test]
    public void FromAStillBoatTheThrowAlone()
    {
        Near(new Vector3(Sailor.GustThrowsOut, 0f, 0f), Sailor.Thrown(Vector3.zero, Vector3.right));
    }

    [Test]
    public void FromABoatUnderWayTheBoatsWayAndTheThrow()
    {
        var thrown = Sailor.Thrown(new Vector3(4.7f, 0.3f, -1.3f), Vector3.right);
        Near(new Vector3(4.7f + Sailor.GustThrowsOut, 0f, -1.3f), thrown);
        Assert.Greater(thrown.x, 4.7f, "faster downwind than the boat running before it, so the boat falls behind");
    }

    static bool OffTheDeck(BoatDesign d, Vector3 local) => Mathf.Abs(local.z) > d.length * 0.5f || Mathf.Abs(local.x) > HullShape.HalfWidth(d, local.z);

    [Test]
    public void ThrownAlongTheRaftsLengthTheSailorLandsClearOfItsEnd()
    {
        var d = BoatDesign.Raft;
        var feet = new Vector3(0.3f, 0f, -1.3f);
        var oldOut = HullShape.HalfWidth(d, 0f) + 0.6f;
        Assert.IsFalse(OffTheDeck(d, feet + Vector3.forward * oldOut), "half the width ahead of the stern was still the deck");
        foreach (var way in new[] { Vector3.forward, Vector3.back, Vector3.right, Vector3.left, new Vector3(1f, 0f, 1f).normalized })
        {
            float outBy = Sailor.OutOverTheSide(d, feet, way);
            Assert.IsTrue(OffTheDeck(d, feet + way * outBy), $"thrown {way} by {outBy:0.00} m lands off the deck");
            Assert.IsTrue(OffTheDeck(d, feet + way * (outBy - Sailor.ThrownClear * 0.5f)), $"thrown {way}: clear of the edge by more than half the margin");
        }
    }
}
