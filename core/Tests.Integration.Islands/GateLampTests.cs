using NUnit.Framework;
using UnityEngine;

// Whether the lamp a crew's log is made into at the hollow's water gate can be seen from the open sea (BroughtPlaces.GatePost): in the cave's rock as it stands alone the cove is shut and it is seen from nowhere, which the study says; once the city stands under a hill with a true shore the post stands at the shore's foot outside, and this rock is not in its way.
public class GateLampTests
{
    static int DegreesOpen(HollowSolid rock, Vector3 lamp, float eye, float metres)
    {
        int open = 0;
        for (int b = 0; b < 360; b += 3)
        {
            var way = new Vector3(Mathf.Sin(b * Mathf.Deg2Rad), (eye - lamp.y) / metres, Mathf.Cos(b * Mathf.Deg2Rad));
            bool clear = true;
            for (float s = 0.6f; s < 420f && clear; s += 0.4f) clear = rock.Rock(lamp + way * s) <= 0f;
            if (clear) open += 3;
        }
        return open;
    }

    [Test]
    public void InTheShutCoveItIsSeenFromInsideAlone()
    {
        var rock = new HollowSolid();
        var lamp = BroughtPlaces.GatePost(false) + BroughtThings.PostLamp;
        Assert.Less(rock.Rock(lamp), -1f, "it hangs free");
        Assert.AreEqual(0, DegreesOpen(rock, lamp, 1.7f, 2000f));
        var quay = BroughtPlaces.Of(FarTown.Hollow, Brought.Timber).at + Vector3.up * 1.6f;
        Assert.Greater((BroughtPlaces.GatePost(true) - quay).magnitude, 100f, "the outer one is on the other side of the rock");
        Assert.That(BroughtPlaces.GatePost(true).y, Is.InRange(0.2f, 1.2f), "at the sea's own height");
    }
}
