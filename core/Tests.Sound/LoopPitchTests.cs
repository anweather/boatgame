// A loop's pitch while a passage is hurried (B467): eased by its owner each frame and lifted by the hurry each frame after, it settles at its target times the lift meant, at 30, 60 and 144 frames a second and at 2x and 4x, never compounding the lift.
using NUnit.Framework;

public class LoopPitchTests
{
    static float Heard(float target, float hurry, float lift, int fps, float seconds)
    {
        float heard = 1f, written = -1f, own = 1f, lifted = 1f;
        int frames = (int)(seconds * fps);
        for (int f = 0; f < frames; f++)
        {
            LoopPitch.Ease(ref heard, ref written, ref own, target, hurry / fps, lifted);
            LoopPitch.Lift(ref heard, ref written, ref own, lift);
            lifted = lift;
        }
        return heard;
    }

    [TestCase(2f, 1.04f, 30), TestCase(2f, 1.04f, 60), TestCase(2f, 1.04f, 144)]
    [TestCase(4f, 1.12f, 30), TestCase(4f, 1.12f, 60), TestCase(4f, 1.12f, 144)]
    public void AHurriedLoopIsLiftedOnceAtAnyFrameRate(float hurry, float lift, int fps)
    {
        foreach (var target in new[] { 0.6f, 1f, 1.3f })
            Assert.AreEqual(target * lift, Heard(target, hurry, lift, fps, 10f), target * lift * 0.01f, $"a loop eased to {target} at {hurry}x and {fps} frames a second");
    }

    [Test]
    public void AnUnhurriedLoopSettlesAtItsTarget()
    {
        Assert.AreEqual(0.9f, Heard(0.9f, 1f, 1f, 60, 10f), 0.009f);
    }

    [Test]
    public void AnOwnerThatSetsItsPitchOutrightIsLiftedFromIt()
    {
        float heard = 1f, written = -1f, own = 1f;
        LoopPitch.Lift(ref heard, ref written, ref own, 1.12f);
        Assert.AreEqual(1.12f, heard, 1e-5f);
        heard = 0.8f;
        LoopPitch.Lift(ref heard, ref written, ref own, 1.12f);
        Assert.AreEqual(0.8f, own, 1e-5f, "a pitch its owner wrote is its own");
        Assert.AreEqual(0.896f, heard, 1e-5f);
        LoopPitch.Lift(ref heard, ref written, ref own, 1.12f);
        Assert.AreEqual(0.896f, heard, 1e-5f, "lifted again, not compounded");
    }
}
