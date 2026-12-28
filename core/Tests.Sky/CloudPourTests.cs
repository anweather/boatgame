using NUnit.Framework;
using UnityEngine;

// The sea of cloud poured over a saddle: how much pours by the wind, the cloud's height and the overcast, and that its box holds the whole fall.
public class CloudPourTests
{
    const float Base = 1500f;

    static CloudPour.Saddle At(float height) => new(new Vector3(0f, height, 0f), new Vector2(0f, 2f), 250f, 1000f, 600f);

    [Test]
    public void ALowSaddlePoursInAFairWind() => Assert.That(CloudPour.Amount(At(2100f), Base, 1f, new Vector2(0f, 6f)), Is.GreaterThan(0.9f));

    [Test]
    public void AHighSaddleHoldsTheCloudBack() => Assert.That(CloudPour.Amount(At(2800f), Base, 1f, new Vector2(0f, 6f)), Is.Zero);

    [Test]
    public void NothingPoursAgainstTheWindOrInAStillAir()
    {
        Assert.That(CloudPour.Amount(At(2100f), Base, 1f, new Vector2(0f, -6f)), Is.Zero);
        Assert.That(CloudPour.Amount(At(2100f), Base, 1f, Vector2.zero), Is.Zero);
    }

    [Test]
    public void NothingPoursOutOfAClearSky() => Assert.That(CloudPour.Amount(At(2100f), Base, 0f, new Vector2(0f, 6f)), Is.Zero);

    [Test]
    public void MoreWindNeverPoursLess()
    {
        float last = 0f;
        for (float wind = 0f; wind < 20f; wind += 0.5f)
        {
            float now = CloudPour.Amount(At(2300f), Base, 1f, new Vector2(0f, wind));
            Assert.That(now, Is.GreaterThanOrEqualTo(last));
            last = now;
        }
        Assert.That(last, Is.EqualTo(1f).Within(0.01f));
    }

    [Test]
    public void TheBoxHoldsTheWholeFall()
    {
        var s = At(2300f);
        var laid = CloudPour.Laid(s, 1f, 0f);
        Assert.That(laid.reach.y, Is.GreaterThan(s.falls));
        Assert.That(laid.at.w, Is.EqualTo(s.runs));
        Assert.That(laid.Middle.y - laid.Size.y * 0.5f, Is.LessThan(s.at.y - s.falls));
    }
}
