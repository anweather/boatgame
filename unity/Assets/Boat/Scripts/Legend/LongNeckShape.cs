using System.Collections.Generic;
using UnityEngine;

// A long-neck's body from numbers (K44): 37 m from its nose to the end of its tail, 9 m at the shoulder, its head 26 m up when it browses, on four pillars of legs. Its middle is under its trunk, z ahead, y up from the ground, x to its right. The neck's one number bends it from the water (-0.5) through its walk (0.42) to the treetops (1); lying brings the trunk down onto folded legs; each foot is put where the gait puts it.
public static class LongNeckShape
{
    public const float Hips = 7.4f, Shoulders = 8.6f, HipsAt = -4f, ShouldersAt = 4.8f, NeckLong = 20.5f, TailLong = 17f, LiesDown = 3.5f, HighestHead = 26f;
    public const int Sides = 14, NeckRings = 13, TailRings = 11;

    static readonly Color Back = new(0.29f, 0.31f, 0.24f), Belly = new(0.6f, 0.57f, 0.45f), Band = new(0.2f, 0.23f, 0.18f);

    static Color Hide(float along, Vector3 normal, float bands)
    {
        var c = Color.Lerp(Belly, Back, Mathf.SmoothStep(0f, 1f, normal.y * 0.7f + 0.65f));
        float band = Mathf.Clamp01((Mathf.Sin(along * bands) - 0.35f) * 1.6f) * Mathf.Clamp01(normal.y + 0.7f);
        return Color.Lerp(c, Band, band * 0.55f);
    }

    public static void Build(LoftedBody body, float neck, float lying, System.Func<int, Vector3> foot, float sway = 0f)
    {
        body.Clear();
        float down = LiesDown * lying;
        var spine = new List<LoftedBody.Ring>();
        foreach (var (z, y, w, h) in new[] { (-6.2f, 6.9f, 0.95f, 1.15f), (-5.4f, 6.9f, 1.55f, 1.8f), (-3.8f, 6.75f, 2.2f, 2.35f), (-1.8f, 6.5f, 2.65f, 2.75f), (0.4f, 6.45f, 2.85f, 2.9f), (2.6f, 6.8f, 2.65f, 2.75f), (4.4f, 7.3f, 2.15f, 2.4f), (5.9f, 7.85f, 1.6f, 1.9f), (7f, 8.2f, 1.05f, 1.3f) })
            spine.Add(new LoftedBody.Ring(new Vector3(0f, y - down, z), w, h));
        body.Tube(spine, Sides, (t, n) => Hide(t, n, 21f));

        var tail = new List<LoftedBody.Ring>();
        var at = new Vector3(0f, 6.95f - down, -5.8f);
        for (int k = 0; k < TailRings; k++)
        {
            float t = k / (float)(TailRings - 1), thick = Mathf.Lerp(1.05f, 0.09f, Mathf.Pow(t, 0.62f));
            tail.Add(new LoftedBody.Ring(at, thick, thick * 1.12f));
            float droop = Mathf.Lerp(-22f, 4f, Mathf.SmoothStep(0f, 1f, t * 1.5f)) * (1f - 0.75f * lying) * Mathf.Deg2Rad, swing = sway * t * 14f * Mathf.Deg2Rad;
            at += new Vector3(Mathf.Sin(swing), Mathf.Sin(droop), -Mathf.Cos(droop)) * (TailLong / (TailRings - 1));
            at.y = Mathf.Max(at.y, 0.25f);
        }
        body.Tube(tail, Sides, (t, n) => Hide(t, n, 34f));

        var rings = new List<LoftedBody.Ring>();
        at = new Vector3(0f, 7.95f - down, 5.9f);
        var way = Vector3.forward;
        for (int k = 0; k < NeckRings; k++)
        {
            float t = k / (float)(NeckRings - 1), thick = Mathf.Lerp(1.6f, 0.42f, Mathf.Pow(t, 0.5f));
            rings.Add(new LoftedBody.Ring(at, thick * 0.9f, thick));
            float lift = neck >= 0f ? Mathf.Lerp(8f, Mathf.Lerp(6f, 84f, neck), Mathf.SmoothStep(0f, 1f, 0.12f + t * 3f)) * Mathf.Clamp01(neck * 3f + 0.25f) : Mathf.Lerp(0f, neck * 52f, Mathf.SmoothStep(0f, 1f, t * 2.5f));
            lift *= Mathf.Deg2Rad;
            way = new Vector3(Mathf.Sin(sway * 0.12f) * t, Mathf.Sin(lift), Mathf.Cos(lift)).normalized;
            at += way * (NeckLong / (NeckRings - 1));
        }
        body.Tube(rings, Sides, (t, n) => Hide(t, n, 40f));

        var nose = Vector3.Lerp(way, new Vector3(way.x, neck < 0f ? -0.75f : -0.12f, Mathf.Max(0.5f, way.z)), 0.85f).normalized;
        var top = rings[NeckRings - 1].at;
        body.Tube(new[]
        {
            new LoftedBody.Ring(top - nose * 0.35f, 0.3f, 0.32f), new LoftedBody.Ring(top + nose * 0.15f, 0.44f, 0.52f), new LoftedBody.Ring(top + nose * 0.55f, 0.42f, 0.5f),
            new LoftedBody.Ring(top + nose * 1.05f, 0.33f, 0.33f), new LoftedBody.Ring(top + nose * 1.5f, 0.3f, 0.24f), new LoftedBody.Ring(top + nose * 1.75f, 0.18f, 0.14f),
        }, Sides, (t, n) => Color.Lerp(Hide(t, n, 1f), Belly, t * 0.4f));

        for (int f = 0; f < 4; f++)
        {
            bool hind = f < 2;
            float side = f % 2 == 0 ? -1f : 1f, high = hind ? Hips - 1.4f : Shoulders - 2.2f;
            var hip = new Vector3(side * 1.45f, high - down, hind ? HipsAt : ShouldersAt);
            var put = Vector3.Lerp(foot(f), new Vector3(side * 2.7f, 0.05f, (hind ? HipsAt : ShouldersAt) + (hind ? 1.8f : 1.2f)), lying);
            var ankle = put + Vector3.up * 0.75f;
            var knee = LoftedBody.Knee(hip, ankle, (high - 0.75f) * 0.54f, (high - 0.75f) * 0.52f, (hind ? Vector3.forward : Vector3.back) + Vector3.right * (side * 0.35f * lying));
            body.Tube(new[]
            {
                new LoftedBody.Ring(hip + Vector3.up * 0.8f, 0.8f, 1.3f), new LoftedBody.Ring(Vector3.Lerp(hip, knee, 0.45f), hind ? 1f : 0.85f, hind ? 1.25f : 1f), new LoftedBody.Ring(knee, 0.72f, 0.8f),
                new LoftedBody.Ring(Vector3.Lerp(knee, ankle, 0.6f), 0.6f, 0.66f), new LoftedBody.Ring(ankle, 0.6f, 0.66f), new LoftedBody.Ring(put + Vector3.up * 0.25f, 0.68f, 0.74f), new LoftedBody.Ring(put, 0.66f, 0.72f),
            }, 10, (t, n) => Color.Lerp(Hide(0.5f, new Vector3(n.x, 0.1f, n.z), 1f), Band, t * 0.45f));
        }
    }

    public static Vector3 Head(LoftedBody body)
    {
        int at = (9 + TailRings + NeckRings) * Sides;
        return (body.points[at + Sides] + body.points[at + Sides + Sides / 2]) * 0.5f;
    }
}
