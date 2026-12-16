using NUnit.Framework;
using UnityEngine;

// The night darker round a fire (X42): the fire's light at the eye falls with distance but is still felt well past its pool on the ground, the sky's light gives way to it more the nearer the eye, and none of it is felt with no fire, nor once the sun is up (X43).
public class FireAtEyeTests
{
    static readonly Vector4 Fire = new(0f, 0f, 0f, 10f), Orange = new Vector4(1f, 0.4f, 0.12f, 0f) * 5f;

    static float At(float metres) => FireLights.Falling(Fire, Orange, 1f, new Vector3(metres, 0f, 0f));

    [Test]
    public void TheFireIsFeltPastItsPoolAndLessFurtherOff()
    {
        Assert.Greater(At(3f), At(10f));
        Assert.Greater(At(10f), At(20f));
        Assert.Greater(At(20f), 0f);
        Assert.AreEqual(0f, At(Fire.w * FireLights.EyeReach + 1f));
    }

    [Test]
    public void TheSkyDimsMoreTheNearerTheFire()
    {
        Assert.AreEqual(1f, Sky.FireDims(0f));
        Assert.Less(Sky.FireDims(At(3f)), Sky.FireDims(At(10f)));
        Assert.Less(Sky.FireDims(At(10f)), 1f);
        Assert.Greater(Sky.FireDims(At(3f)), 0.2f);
    }

    [Test]
    public void TheDayIsNotDimmedByAFire()
    {
        Assert.AreEqual(1f, Sky.FireDims(At(3f), 0.8f));
        Assert.AreEqual(Sky.FireDims(At(3f)), Sky.FireDims(At(3f), -0.3f));
        Assert.Less(Sky.FireDims(At(3f), 0.02f), 1f);
    }
}
