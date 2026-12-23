using System.Collections.Generic;
using UnityEngine;

// A raptor's body from numbers (K44): 3.3 m from its nose to the end of a stiff tail, 1.15 m at the hip, its head at a grown man's chest, running on two legs with a long toe held up. Its middle is under its hips, z ahead, y up, x to its right. Low is how far it has sunk to stalk, lying is lying up; stretched is how far its neck is put out in a rush.
public static class RaptorShape
{
    public const float Hip = 1.02f, Thigh = 0.46f, Shin = 0.5f, Ankle = 0.3f;
    public const int Sides = 10;

    static readonly Color Back = new(0.27f, 0.2f, 0.12f), Belly = new(0.72f, 0.62f, 0.44f), Band = new(0.11f, 0.09f, 0.08f), Crest = new(0.55f, 0.2f, 0.1f);

    static Color Hide(float along, Vector3 normal, float bands)
    {
        var c = Color.Lerp(Belly, Back, Mathf.SmoothStep(0f, 1f, normal.y * 0.8f + 0.62f));
        return Color.Lerp(c, Band, Mathf.Clamp01((Mathf.Sin(along * bands) - 0.2f) * 2f) * Mathf.Clamp01(normal.y + 0.5f) * 0.8f);
    }

    public static void Build(LoftedBody body, float low, float lying, float stretched, System.Func<int, Vector3> foot, float sway = 0f)
    {
        body.Clear();
        float down = Mathf.Lerp(low * 0.28f, 0.78f, lying);
        Vector3 P(float y, float z) => new(0f, y - down, z);
        body.Tube(new[]
        {
            new LoftedBody.Ring(P(1.085f, -0.42f), 0.1f, 0.115f), new LoftedBody.Ring(P(1.08f, -0.18f), 0.16f, 0.2f), new LoftedBody.Ring(P(1.07f, 0.04f), 0.19f, 0.24f), new LoftedBody.Ring(P(1.05f, 0.3f), 0.2f, 0.26f),
            new LoftedBody.Ring(P(1.08f, 0.54f), 0.17f, 0.22f), new LoftedBody.Ring(P(1.14f, 0.72f), 0.12f, 0.16f), new LoftedBody.Ring(P(1.2f, 0.82f), 0.08f, 0.11f),
        }, Sides, (t, n) => Hide(t, n, 24f));

        var tail = new List<LoftedBody.Ring>();
        var at = P(1.09f, -0.28f);
        for (int k = 0; k < 9; k++)
        {
            float t = k / 8f, thick = Mathf.Lerp(0.115f, 0.014f, Mathf.Pow(t, 0.7f));
            tail.Add(new LoftedBody.Ring(at, thick * (1f + 1.6f * Mathf.Clamp01(t * 3f - 2f)), thick));
            at += new Vector3(Mathf.Sin(sway * t * 0.6f), 0.05f * (1f - t), -1f).normalized * 0.2f;
            at.y = Mathf.Max(at.y, 0.06f);
        }
        body.Tube(tail, Sides, (t, n) => Hide(t, n, 36f));

        float up = Mathf.Lerp(62f, 14f, Mathf.Max(stretched, low * 0.6f)) * (1f - 0.6f * lying) * Mathf.Deg2Rad;
        var neck = new List<LoftedBody.Ring>();
        at = P(1.17f, 0.74f);
        for (int k = 0; k < 6; k++)
        {
            float t = k / 5f, a = up * Mathf.Lerp(1.15f, 0.65f, t);
            neck.Add(new LoftedBody.Ring(at, Mathf.Lerp(0.1f, 0.062f, t), Mathf.Lerp(0.125f, 0.075f, t)));
            at += new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a)) * 0.105f;
        }
        body.Tube(neck, Sides, (t, n) => Color.Lerp(Hide(t, n, 16f), Crest, Mathf.Clamp01(n.y * 1.5f) * 0.7f));

        var nose = new Vector3(0f, -0.16f, 1f).normalized;
        var top = neck[5].at;
        body.Tube(new[]
        {
            new LoftedBody.Ring(top - nose * 0.04f, 0.055f, 0.065f), new LoftedBody.Ring(top + nose * 0.05f, 0.072f, 0.092f), new LoftedBody.Ring(top + nose * 0.13f, 0.066f, 0.088f),
            new LoftedBody.Ring(top + nose * 0.23f, 0.045f, 0.062f), new LoftedBody.Ring(top + nose * 0.34f, 0.036f, 0.046f), new LoftedBody.Ring(top + nose * 0.4f, 0.022f, 0.028f),
        }, Sides, (t, n) => t > 0.25f && t < 0.5f && Mathf.Abs(n.x) > 0.55f && n.y > 0.2f ? new Color(0.9f, 0.7f, 0.15f) : Hide(t * 0.3f, n, 4f));

        for (int f = 0; f < 2; f++)
        {
            float side = f == 0 ? -1f : 1f;
            var hip = new Vector3(side * 0.13f, Hip - down, 0.04f);
            var put = Vector3.Lerp(foot(f), new Vector3(side * 0.24f, 0.03f, 0.3f), lying);
            var ankle = put + new Vector3(0f, Ankle * (1f - 0.65f * lying), -0.13f);
            var knee = LoftedBody.Knee(hip, ankle, Thigh, Shin, new Vector3(side * 0.12f, 0.1f, 1f));
            body.Tube(new[]
            {
                new LoftedBody.Ring(hip + Vector3.up * 0.06f, 0.1f, 0.15f), new LoftedBody.Ring(Vector3.Lerp(hip, knee, 0.4f), 0.095f, 0.135f), new LoftedBody.Ring(knee, 0.062f, 0.072f),
                new LoftedBody.Ring(Vector3.Lerp(knee, ankle, 0.4f), 0.052f, 0.062f), new LoftedBody.Ring(ankle, 0.03f, 0.034f), new LoftedBody.Ring(put + Vector3.up * 0.04f, 0.028f, 0.03f),
            }, 8, (t, n) => Color.Lerp(Hide(0.4f, n, 9f), Band, t * 0.75f));
            body.Tube(new[] { new LoftedBody.Ring(put + new Vector3(0f, 0.035f, -0.05f), 0.035f, 0.03f), new LoftedBody.Ring(put + new Vector3(0f, 0.03f, 0.08f), 0.06f, 0.026f), new LoftedBody.Ring(put + new Vector3(0f, 0.015f, 0.2f), 0.035f, 0.012f) }, 6, (_, _) => Band);
            body.Tube(new[] { new LoftedBody.Ring(put + new Vector3(-side * 0.045f, 0.05f, 0.03f), 0.014f, 0.016f), new LoftedBody.Ring(put + new Vector3(-side * 0.045f, 0.13f, 0.09f), 0.013f, 0.015f), new LoftedBody.Ring(put + new Vector3(-side * 0.045f, 0.08f, 0.15f), 0.004f, 0.005f) }, 5, (_, _) => Band);
            var shoulder = new Vector3(side * 0.12f, 1.02f - down, 0.6f);
            var elbow = shoulder + new Vector3(side * 0.05f, -0.16f, -0.13f);
            var hand = elbow + new Vector3(0f, -0.06f - 0.05f * stretched, 0.2f + 0.08f * stretched);
            body.Tube(new[] { new LoftedBody.Ring(shoulder, 0.045f, 0.055f), new LoftedBody.Ring(elbow, 0.032f, 0.036f), new LoftedBody.Ring(hand, 0.02f, 0.022f), new LoftedBody.Ring(hand + new Vector3(0f, -0.05f, 0.07f), 0.008f, 0.01f) }, 6, (t, n) => Hide(0.3f, n, 3f));
        }
    }
}
