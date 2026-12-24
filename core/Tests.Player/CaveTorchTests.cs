using NUnit.Framework;
using UnityEngine;

// A torch in a cave: three to five metres of light, eleven minutes of it, its end told a minute before; its flame leans the way the air goes, and away from a hand that moves; out in water, lit from a friend's. And the breath and the view that say a place is narrow before its walls do.
public sealed class CaveTorchTests
{
    const float Dt = 1f / 30f;

    [Test]
    public void ItLightsThreeToFiveMetresAndBurnsDown()
    {
        var t = new CaveTorch { at = Vector3.up };
        float least = 9f, most = 0f, burned = 0f, dims = 0f;
        for (; t.lit; burned += Dt)
        {
            t.Step(Dt, Vector3.up, Vector3.zero, false);
            if (!t.lit) break;
            least = Mathf.Min(least, t.reach);
            most = Mathf.Max(most, t.reach);
            if (dims == 0f && t.bright < 0.6f) dims = burned;
        }
        Assert.That(least, Is.GreaterThanOrEqualTo(3f));
        Assert.That(most, Is.InRange(4.5f, 5f));
        Assert.That(burned, Is.EqualTo(660f).Within(1f));
        Assert.That(burned - dims, Is.InRange(15f, 75f), "seconds of dimming one has to turn back in");
    }

    [Test]
    public void ItsFlameLeansWithTheAirAndAwayFromTheHand()
    {
        var t = new CaveTorch { at = Vector3.up };
        for (int i = 0; i < 60; i++) t.Step(Dt, Vector3.up, new Vector3(0.5f, 0f, 0f), false);
        Assert.That(t.lean.x, Is.InRange(0.25f, 0.6f));
        var at = Vector3.up;
        for (int i = 0; i < 60; i++) t.Step(Dt, at += new Vector3(0f, 0f, 1.4f * Dt), Vector3.zero, false);
        Assert.That(t.lean.z, Is.LessThan(-0.4f));
        for (int i = 0; i < 60; i++) t.Step(Dt, at, Vector3.zero, false);
        Assert.That(t.lean.magnitude, Is.LessThan(0.03f));
    }

    [Test]
    public void WaterPutsItOutAndAFriendsLightsIt()
    {
        CaveTorch t = new() { at = Vector3.up }, other = new() { at = new Vector3(2f, 1f, 0f) };
        t.Step(Dt, Vector3.up, Vector3.zero, true);
        Assert.That(t.lit, Is.False);
        Assert.That(t.reach, Is.EqualTo(0f));
        Assert.That(t.LitFrom(other), Is.False);
        other.at = new Vector3(0.2f, 1f, 0f);
        Assert.That(t.LitFrom(other), Is.True);
    }

    [Test]
    public void BreathAndViewSayItBeforeTheWallsDo()
    {
        var p = new CavePassages { wide = 0.42f, high = 1.2f, shape = CavePassages.Shape.Round };
        var b = new CaveBody(p.Skin(), new CaveBodyNumbers());
        var felt = new CaveFelt();
        b.Set(new Vector3(0f, 0.5f, -2f));
        for (int i = 0; i < 30; i++) felt.Step(Dt, b, new Vector3(0f, 0f, -1f), false, 0f);
        float calm = felt.breaths, open = felt.draws;
        for (int i = 0; i < 600 && b.turned < 0.05f && b.tall > 1.5f; i++)
        {
            b.Step(Dt, new Vector3(0f, 0f, 0.6f), false, false);
            felt.Step(Dt, b, Vector3.forward, false, 0f);
        }
        Assert.That(felt.breaths, Is.GreaterThan(calm + 1f));
        Assert.That(felt.draws, Is.GreaterThan(open + 0.5f));
    }
}
