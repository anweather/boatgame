using NUnit.Framework;

// Room made for a voice (HumRoom): the voice about 4 dB louder at 2.5 m than it was, the world 3 dB softer for the one talked to, down in half a second and back in two.
public class HumRoomTests
{
    const float WasVolume = 0.8f, WasNear = 1.2f, Talks = 2.5f, OverTheSurfBefore = 2f, OverTheSurfBeforeMost = 6f;

    static float After(float softened, bool talkedTo, float seconds)
    {
        const float dt = 1f / 60f;
        for (float t = 0f; t < seconds - 0.5f * dt; t += dt) softened = HumRoom.Step(softened, talkedTo, dt);
        return softened;
    }

    [Test]
    public void AVoiceTwoAndAHalfMetresOffStandsTenDecibelsOverTheSurf()
    {
        float louder = HumRoom.VoiceDb(HumRoom.Volume, HumRoom.Near, Talks) - HumRoom.VoiceDb(WasVolume, WasNear, Talks);
        Assert.That(louder, Is.EqualTo(4f).Within(0.3f));
        float softer = -20f * UnityEngine.Mathf.Log10(HumRoom.Share(1f));
        Assert.That(softer, Is.EqualTo(3f).Within(0.01f));
        Assert.That(0.5f * (OverTheSurfBefore + OverTheSurfBeforeMost) + louder + softer, Is.GreaterThanOrEqualTo(10f));
        Assert.That(HumRoom.Volume, Is.LessThanOrEqualTo(1f), "Unity plays nothing louder than its clip");
    }

    [Test]
    public void TheWorldGoesDownInHalfASecondAndComesBackInTwo()
    {
        Assert.That(HumRoom.Share(0f), Is.EqualTo(1f));
        Assert.That(After(0f, true, 0.25f), Is.EqualTo(0.5f).Within(0.02f));
        Assert.That(After(0f, true, 0.52f), Is.EqualTo(1f));
        Assert.That(After(1f, false, 1f), Is.EqualTo(0.5f).Within(0.02f));
        Assert.That(After(1f, false, 2.05f), Is.EqualTo(0f));
    }
}
