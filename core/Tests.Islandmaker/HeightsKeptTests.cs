using NUnit.Framework;
using UnityEngine;

// The heights kept for those who ask every frame (HeightsKept): worked out once a node, and the drawn ground's between nodes.
public class HeightsKeptTests
{
    static float Hill(Vector2 p) => 3f + 0.4f * p.x - 0.25f * p.y;

    [Test]
    public void ItsNodesLieAsCloseAsTheFineGrounds() => Assert.That(HeightsKept.Step, Is.EqualTo(FineGround.Step));

    [Test]
    public void ASlopeIsReadAsItLies()
    {
        var kept = new HeightsKept(Hill);
        for (int k = 0; k < 200; k++)
        {
            var p = new Vector2(Seeded.Unit(k, 1, 77) * 80f - 40f, Seeded.Unit(k, 2, 77) * 80f - 40f);
            Assert.That(kept.At(p), Is.EqualTo(Hill(p)).Within(0.001f), p.ToString());
        }
    }

    [Test]
    public void StandingStillAsksTheGroundOnlyOnce()
    {
        int asked = 0;
        var kept = new HeightsKept(p => { asked++; return Hill(p); });
        for (int frame = 0; frame < 1000; frame++) kept.At(new Vector2(-7.3f, 12.1f));
        Assert.That(asked, Is.EqualTo(3));
    }

    [Test]
    public void WalkingAStreetAgainAsksNothingNew()
    {
        var kept = new HeightsKept(Hill);
        void Walk() { for (float x = -20f; x < 20f; x += 0.02f) kept.At(new Vector2(x, 1.2f)); }
        Walk();
        int first = kept.Asked;
        Walk();
        Assert.That(kept.Asked, Is.EqualTo(first));
        Assert.That(first, Is.LessThanOrEqualTo(2 * 82));
    }
}
