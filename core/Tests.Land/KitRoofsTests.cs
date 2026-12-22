// The building kit's roofs (R47, KitRoofs): a roof taken off where it stood goes from its kind's list and comes back on, the kinds it touched marked changed, and the roofs banded and let go of their bands.
using NUnit.Framework;
using UnityEngine;

public class KitRoofsTests
{
    [Test]
    public void ARoofComesOffAndGoesBackOn()
    {
        var kept = new KitRoofs();
        var at = new Vector3(4f, 2f, -7f);
        kept.Add(1, Matrix4x4.TRS(at, Quaternion.identity, Vector3.one));
        kept.Add(0, Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one));
        Assert.AreEqual(2, kept.Count);
        System.Array.Clear(kept.changed, 0, kept.changed.Length);
        Assert.IsTrue(kept.Unroof(at));
        Assert.AreEqual(1, kept.Count);
        Assert.IsTrue(kept.changed[1] && kept.changed[1 + KitRoofs.Kinds]);
        Assert.IsFalse(kept.Unroof(at), "nothing left there");
        Assert.IsTrue(kept.Reroof(at));
        Assert.AreEqual(2, kept.roofs[0].Count + kept.roofs[1].Count);
        Assert.AreEqual(1, kept.roofs[1].Count);
    }

    [Test]
    public void RoofsAreBandedAndLetGo()
    {
        var kept = new KitRoofs();
        kept.Band(new Vector2(0f, 0.5f), new Vector2(0.5f, 1f));
        Assert.IsTrue(kept.banded);
        Assert.AreEqual(new Vector2(0f, 0.5f), kept.bands[0]);
        kept.Unband();
        Assert.IsFalse(kept.banded);
    }
}
