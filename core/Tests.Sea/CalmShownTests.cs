using NUnit.Framework;
using UnityEngine;

// The calm shown on the sea goes over to a newly made one with no step in a frame, and holds still where the new one says the same as the old.
public class CalmShownTests
{
    const float Frame = 1f / 60f, CalmWaterStep = 10f;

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

    [Test]
    public void ADeckSeesTheFrontAsItIsAndAMountainSeesItWhole()
    {
        Assert.AreEqual(0f, CalmShown.FromHigh(4f));
        Assert.AreEqual(1f, CalmShown.FromHigh(230f));
        Assert.That(CalmShown.FromHigh(50f), Is.InRange(0.3f, 0.7f));
    }

    [Test]
    public void SeenFromHighTheFrontIsLaidOutOverAKilometreAndTheCalmStaysWhereItWas()
    {
        var made = Made(i => i < 32 ? 0f : 1f);
        var soft = new Vector4[made.Length];
        CalmShown.Soften(made, soft, CalmShown.SoftestSeconds / CalmWaterStep);
        float steepest = 0f;
        int between = 0;
        for (int i = 1; i < soft.Length; i++)
        {
            Assert.That(soft[i].y, Is.GreaterThanOrEqualTo(soft[i - 1].y - 1e-5f));
            steepest = Mathf.Max(steepest, soft[i].y - soft[i - 1].y);
            if (soft[i].y > 0.02f && soft[i].y < 0.98f) between++;
        }
        Assert.That(steepest, Is.LessThan(0.1f));
        Assert.That(between * CalmWaterStep * 5f, Is.GreaterThan(800f), "metres of the front, which runs 5 m/s");
        Assert.AreEqual(0f, soft[0].y, 1e-5f);
        Assert.AreEqual(1f, soft[63].y, 1e-5f);
        Assert.AreEqual(0.5f, 0.5f * (soft[31].y + soft[32].y), 1e-3f);
    }

    [Test]
    public void SoftenedByLessThanASlotItIsAsMade()
    {
        var made = Made(i => i % 7 / 7f);
        var soft = new Vector4[made.Length];
        CalmShown.Soften(made, soft, 0.4f);
        for (int i = 0; i < made.Length; i++) Assert.AreEqual(made[i].y, soft[i].y, 1e-6f);
    }
}
