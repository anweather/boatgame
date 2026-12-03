// Hands in the sand (B216, SandHands): on a model of the soft sand's texels, stamped as SandPatch.compute stamps a hollow, digging handfuls, carrying them, pouring them, pushing the sand along, patting it and a double handful leave the sand's total volume as it was.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SandHandsTests
{
    const int N = 160;
    static readonly Vector2 Corner = new(-2.5f, -2.5f);

    static void Press(float[,] h, List<SandPatchPlan.Stamp> stamps)
    {
        float t = SandPatchPlan.Texel;
        foreach (var s in stamps)
            for (int x = 0; x < N; x++)
                for (int z = 0; z < N; z++)
                {
                    var w = new Vector2(Corner.x + (x + 0.5f) * t, Corner.y + (z + 0.5f) * t);
                    h[x, z] -= s.amount * SandPatchPlan.BowlAt(s.radius, (w - s.at).magnitude);
                }
        stamps.Clear();
    }

    static double Volume(float[,] h)
    {
        double v = 0.0;
        foreach (var d in h) v += d;
        return v * SandPatchPlan.Texel * SandPatchPlan.Texel;
    }

    static void Hold(SandHands hands, float[,] h, Vector2 left, Vector2 right, bool l, bool r, float seconds, Vector2? leftTo = null, Vector2? rightTo = null)
    {
        var stamps = new List<SandPatchPlan.Stamp>();
        int frames = Mathf.Max(1, Mathf.RoundToInt(seconds * 30f));
        for (int f = 1; f <= frames; f++)
        {
            float k = f / (float)frames;
            var at = new[] { Vector2.Lerp(left, leftTo ?? left, k), Vector2.Lerp(right, rightTo ?? right, k) };
            hands.Step(at, new[] { l, r }, 1f / 30f, Corner, stamps);
            Press(h, stamps);
        }
    }

    [Test]
    public void DiggingCarryingAndPouringNeitherMakeNorLoseSand()
    {
        var h = new float[N, N];
        var hands = new SandHands();
        Vector2 a = new(0.3f, 0.2f), b = new(-0.2f, 0.4f), wall = new(0.1f, -0.6f);
        Hold(hands, h, a, b, false, false, 0.2f);
        for (int i = 0; i < 5; i++)
        {
            Hold(hands, h, a, b, true, false, 0.3f);
            Assert.That(hands.Carried, Is.EqualTo(SandHands.Handful).Within(1e-7f));
            Hold(hands, h, a, b, true, false, 0.4f, wall + Vector2.right * (i * 0.1f));
            Hold(hands, h, wall + Vector2.right * (i * 0.1f), b, false, false, 0.6f);
            Assert.That(hands.Carried, Is.EqualTo(0f));
        }
        float hollow = 0f, heap = 0f;
        foreach (var d in h) { hollow = Mathf.Min(hollow, d); heap = Mathf.Max(heap, d); }
        Assert.That(hollow, Is.LessThan(-0.02f), "a hollow where the handfuls were taken");
        Assert.That(heap, Is.GreaterThan(0.02f), "a wall where they were poured");
        Assert.That(Volume(h), Is.EqualTo(0.0).Within(SandHands.Handful * 1e-3));
    }

    [Test]
    public void PushingPattingAndADoubleHandfulNeitherMakeNorLoseSand()
    {
        var h = new float[N, N];
        var hands = new SandHands();
        Vector2 a = new(0.5f, 0f), b = new(-0.5f, 0f);
        Hold(hands, h, a, b, false, false, 1.5f, new Vector2(0.5f, 1f), new Vector2(-0.5f, -1f));
        Hold(hands, h, new Vector2(0.5f, 1f), new Vector2(-0.5f, -1f), true, false, 0.1f);
        Hold(hands, h, new Vector2(0.5f, 1f), new Vector2(-0.5f, -1f), false, false, 0.1f);
        Hold(hands, h, new Vector2(0.05f, 0f), new Vector2(-0.05f, 0f), true, true, 0.3f);
        Assert.That(hands.Carried, Is.EqualTo(SandHands.Handful * 2f).Within(1e-7f));
        Hold(hands, h, new Vector2(0.05f, 0f), new Vector2(-0.05f, 0f), true, true, 0.5f, new Vector2(0.65f, -1.2f), new Vector2(0.55f, -1.2f));
        Hold(hands, h, new Vector2(0.65f, -1.2f), new Vector2(0.55f, -1.2f), false, false, 1f, new Vector2(0.65f, -0.6f), new Vector2(0.55f, -0.6f));
        Assert.That(hands.Carried, Is.EqualTo(0f));
        Assert.That(Volume(h), Is.EqualTo(0.0).Within(SandHands.Handful * 1e-3));
        float least = 0f;
        foreach (var d in h) least = Mathf.Min(least, d);
        Assert.That(least, Is.LessThan(-0.005f), "the strokes moved sand");
    }

    [Test]
    public void AHandStaysWithinItsReach()
    {
        var home = new Vector2(1f, 2f);
        var hand = SandHands.Moved(home, home, new Vector2(3f, 0f), 0.4f);
        Assert.That((hand - home).magnitude, Is.EqualTo(0.4f).Within(1e-5f));
    }
}
