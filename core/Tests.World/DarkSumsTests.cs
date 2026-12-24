// What a dark place does that is not laid: the sun's beam through a hole (SunBeam), the eye that opens slowly and is dazzled as one steps out (EyeOpens), and the lamps in friends' hands with one shadow between them (HandLamps).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class DarkSumsTests
{
    static readonly Vector3[] Ways = { new Vector3(-0.3f, 1f, 0.2f).normalized, new Vector3(-0.1f, 1f, 0.2f).normalized, new Vector3(0.1f, 1f, 0.2f).normalized, new Vector3(0.3f, 1f, 0.2f).normalized };
    static readonly SunBeam Beam = new(new Vector3(5f, 40f, -3f), 3f, Ways);

    [Test]
    public void TheBeamLightsItsSpotAndNothingBeside()
    {
        foreach (var toSun in Ways)
        {
            var spot = Beam.Spot(toSun, 1f);
            Assert.AreEqual(1f, spot.y, 1e-3f);
            Assert.AreEqual(1f, Beam.Lit(spot, toSun));
            Assert.AreEqual(1f, Beam.Lit(spot + Vector3.right * 2.7f, toSun));
            Assert.AreEqual(0f, Beam.Lit(spot + Vector3.right * 3.4f, toSun));
        }
    }

    [Test]
    public void ItsEdgeIsSofterTheFartherItFell()
    {
        float Soft(float up)
        {
            var spot = Beam.Spot(Ways[1], up);
            return Enumerable.Range(0, 2000).Count(k => Beam.Lit(spot + Vector3.right * (2f + k * 0.001f), Ways[1]) is > 0f and < 1f);
        }
        Assert.Greater(Soft(0f), Soft(25f) * 1.5f);
    }

    [Test]
    public void ASightLineRunsThroughAsMuchOfItAsSmallStepsCount()
    {
        var toSun = Ways[2];
        for (int k = 0; k < 60; k++)
        {
            var eye = new Vector3(-12f + k * 0.4f, 2f, 9f);
            var look = (Beam.Spot(toSun, 6f + k % 7) + new Vector3(k % 5 - 2f, 0f, 0f) - eye).normalized;
            float steps = 0f;
            for (float t = 0.005f; t < 40f; t += 0.01f)
            {
                var p = eye + look * t;
                var q = p + toSun * ((Beam.mouth.y - p.y) / toSun.y);
                if (p.y < Beam.mouth.y && new Vector2(q.x - Beam.mouth.x, q.z - Beam.mouth.z).magnitude < Beam.radius) steps += 0.01f;
            }
            Assert.AreEqual(steps, Beam.Through(eye, look, 40f, toSun), 0.05f, $"line {k}");
        }
        Assert.AreEqual(0f, Beam.Through(new Vector3(-30f, 2f, 0f), Vector3.left, 40f, toSun));
    }

    [Test]
    public void TheMomentsPassFromOneToTheNextAndFadeAtTheEnds()
    {
        for (int k = 0; k < 4; k++)
        {
            var w = Beam.Weights(Ways[k]);
            Assert.AreEqual(1f, new[] { w.x, w.y, w.z, w.w }[k], 1e-3f);
        }
        var half = Beam.Weights(((Ways[1] + Ways[2]) * 0.5f).normalized);
        Assert.AreEqual(1f, half.x + half.y + half.z + half.w, 0.35f);
        Assert.AreEqual(half.y, half.z, 0.01f);
        Assert.AreEqual(0f, Beam.Open(new Vector3(0.9f, 0.4f, 0.2f).normalized));
        Assert.AreEqual(0f, Beam.Open(new Vector3(0.9f, -0.4f, 0f).normalized), "no beam by night");
    }

    [Test]
    public void OutOfDoorsTheEyeIsAsItWasByDayAndByNight()
    {
        foreach (float outside in new[] { 1f, 0.05f, 0.002f })
        {
            Assert.AreEqual(1f, EyeOpens.Wanted(outside, 1f, 0f), 1e-4f);
            Assert.AreEqual(EyeOpens.Most, EyeOpens.Wanted(outside, 0f, 0f), 1e-4f);
        }
    }

    [Test]
    public void ItOpensSlowlyAndClosesFast()
    {
        var eye = new EyeOpens();
        for (int k = 0; k < 60; k++) eye.Step(EyeOpens.Most, 1f / 60f);
        Assert.Less(eye.Gain, 1.35f, "black after a second");
        for (int k = 0; k < 40 * 60; k++) eye.Step(EyeOpens.Most, 1f / 60f);
        Assert.Greater(eye.Gain, 7.7f, "and seen into after forty");
        eye.Step(1f, 0.25f);
        Assert.Greater(eye.Gain, 2.5f, "dazzled as one steps out");
        for (int k = 0; k < 6 * 60; k++) eye.Step(1f, 1f / 60f);
        Assert.AreEqual(1f, eye.Gain);
        Assert.IsFalse(eye.Open);
    }

    [Test]
    public void AtHomeByDayItIsOpenInTwoSecondsAndOnlySoFar()
    {
        var eye = new EyeOpens();
        float wanted = EyeOpens.Wanted(1f, 0.1f, 0f, 1f);
        Assert.AreEqual(EyeOpens.MostAtHome, wanted, 1e-3f);
        for (int k = 0; k < 120; k++) eye.Step(wanted, 1f / 60f, 1f, 1f);
        Assert.Greater(eye.Gain, 0.9f * EyeOpens.MostAtHome);
        Assert.Less(EyeOpens.Wanted(1f, 0.5f, 0f, 1f), 1.7f, "half closed by the open door");
        Assert.AreEqual(1f, EyeOpens.Wanted(1f, 1f, 0f, 1f), 1e-3f);
    }

    [Test]
    public void SteppingOutByDayOneIsDazzledForLessThanASecond()
    {
        var eye = new EyeOpens();
        eye.Settle(EyeOpens.MostAtHome);
        eye.Step(1f, 0.1f, 0f, 1f);
        Assert.Greater(eye.Gain, 1.8f, "dazzled at first");
        for (int k = 0; k < 24; k++) eye.Step(1f, 1f / 60f, 0f, 1f);
        Assert.Less(eye.Gain, 1.25f, "plain after half a second");
        eye.Settle(EyeOpens.Most);
        for (int k = 0; k < 60; k++) eye.Step(1f, 1f / 60f, 0f, 1f);
        Assert.Less(eye.Gain, 1.05f, "and out of a cave after one");
    }

    [Test]
    public void ByNightAndInACaveItIsAsItWas()
    {
        EyeOpens was = new(), now = new();
        foreach (float sky in new[] { 0f, 0.001f, 0.02f, 0.3f, 1f })
        {
            Assert.AreEqual(Mathf.Clamp(Mathf.Sqrt(1f / Mathf.Max(sky + 0.01f, 1.001e-3f)), 1f, 8f), EyeOpens.Wanted(1f, sky, 0.01f), 1e-4f);
            was.Step(EyeOpens.Wanted(1f, sky, 0f), 0.3f);
            now.Step(EyeOpens.Wanted(1f, sky, 0f, 0f), 0.3f, 0f, 0f);
            Assert.AreEqual(was.Gain, now.Gain);
        }
    }

    [Test]
    public void HowItOpensDoesNotHangOnTheFrameRate()
    {
        EyeOpens a = new(), b = new();
        for (int k = 0; k < 30; k++) a.Step(4f, 0.2f);
        for (int k = 0; k < 600; k++) b.Step(4f, 0.01f);
        Assert.AreEqual(a.Gain, b.Gain, 1e-3f);
    }

    static HandLamps.Lamp Lamp(int who, float x) => new() { who = who, at = new Vector3(x, 1.4f, 0f), reach = 12f, colour = Vector3.one };

    [Test]
    public void OneShadowForTheNearestOfEightAndNoneForTheRest()
    {
        var hands = new HandLamps();
        foreach (int friends in new[] { 1, 2, 4, 8, 11 })
        {
            hands.Take(Enumerable.Range(0, friends).Select(k => Lamp(k + 1, 1f + k)).ToList(), Vector3.zero);
            Assert.AreEqual(Mathf.Min(friends, HandLamps.Most), hands.Count);
            Assert.AreEqual(1, hands.of.Count(o => o.w > 0f));
            Assert.AreEqual(1, hands.Shadowed);
        }
        hands.Take(new List<HandLamps.Lamp>(), Vector3.zero);
        Assert.AreEqual((0, -1), (hands.Count, hands.Shadowed));
    }

    [Test]
    public void TheShadowStaysUntilAnotherIsClearlyNearer()
    {
        var hands = new HandLamps();
        hands.Take(new List<HandLamps.Lamp> { Lamp(1, 3f), Lamp(2, 4f) }, Vector3.zero);
        Assert.AreEqual(1, hands.Shadowed);
        hands.Take(new List<HandLamps.Lamp> { Lamp(1, 3f), Lamp(2, 2.6f) }, Vector3.zero);
        Assert.AreEqual(1, hands.Shadowed);
        hands.Take(new List<HandLamps.Lamp> { Lamp(1, 3f), Lamp(2, 2f) }, Vector3.zero);
        Assert.AreEqual(2, hands.Shadowed);
    }

    [Test]
    public void ATorchFallsByTheSquareAndIsGoneAtItsReach()
    {
        Assert.AreEqual(4f, HandLamps.Falls(1f, 40f) / HandLamps.Falls(4f, 40f), 0.1f);
        Assert.AreEqual(0f, HandLamps.Falls(144f, 12f));
        Assert.Less(HandLamps.Falls(121f, 12f), 0.002f);
    }
}
