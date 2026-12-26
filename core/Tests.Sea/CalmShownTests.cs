using NUnit.Framework;
using UnityEngine;

// The calm shown on the sea goes over to a newly made one with no step in a frame, and holds still where the new one says the same as the old.
public class CalmShownTests
{
    const float Frame = 1f / 60f;

    static Vector4[] Made(System.Func<int, float> glass)
    {
        var made = new Vector4[64];
        for (int i = 0; i < made.Length; i++) made[i] = new Vector4(6f - 5f * glass(i), glass(i), 1f - glass(i), 0f);
        return made;
    }

    [Test]
    public void AnEyeFlownOutOfACalmSeesTheGlassGoOverSeconds()
    {
        var shown = new CalmShown(64);
        shown.Follow(Made(_ => 1f), 100, Vector2.right, -1f);
        Assert.IsTrue(shown.On);
        float was = shown.By[32].y;
        int frames = 0;
        for (; shown.On && frames < 1200; frames++)
        {
            shown.Follow(Made(_ => 0f), 101, Vector2.up, Frame);
            Assert.That(was - shown.By[32].y, Is.InRange(0f, 0.02f), $"frame {frames}");
            was = shown.By[32].y;
        }
        Assert.That(frames * Frame, Is.InRange(2f, 10f));
        Assert.That(Vector2.Angle(shown.Way, Vector2.up), Is.LessThan(2f));
    }

    [Test]
    public void ACalmMadeAnewForTheSamePlaceGoesOnAsItWas()
    {
        var shown = new CalmShown(64);
        float Front(int slot) => Mathf.Clamp01((slot - 120) / 10f);
        shown.Follow(Made(i => Front(100 + i)), 100, Vector2.right, -1f);
        shown.Follow(Made(i => Front(101 + i)), 101, Vector2.right, Frame);
        for (int i = 0; i < 60; i++) Assert.AreEqual(Front(101 + i), shown.By[i].y, 1e-5f, $"{i}");
    }

    [Test]
    public void ForgottenItIsLaidAtOnce()
    {
        var shown = new CalmShown(64);
        shown.Follow(Made(_ => 1f), 100, Vector2.right, -1f);
        shown.Forget();
        shown.Follow(Made(_ => 0f), 500, Vector2.right, Frame);
        Assert.IsFalse(shown.On);
    }
}
