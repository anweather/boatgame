using UnityEngine;

// A person's hand closed on what it holds, as plain sums (#149, after docs/design/studies/149-figures/people/making/pose.py): the hand turned so its knuckles lie along a bar, and each finger's joints turned until they touch it.
public static class FingerSums
{
    public const int Fingers = 5, Joints = 3;
    public const float Flesh = 0.0118f, MostTurn = 1.75f, PalmDeep = 1.6f;

    public sealed class Hand
    {
        public readonly Vector3[,] at = new Vector3[Fingers, Joints + 1];
        public readonly Vector3 fingers, palm, knuckles;
        public readonly float deepest;

        public Hand(Vector3[,] joints, int side)
        {
            for (int f = 0; f < Fingers; f++)
                for (int j = 0; j <= Joints; j++) at[f, j] = joints[f, j];
            for (int f = 1; f < Fingers; f++) knuckles += at[f, 0] * 0.25f;
            var palmOf = BodyPose.PalmFacing(side, at[2, 0], at[1, 0] - at[4, 0]);
            fingers = (at[2, 0] - palmOf * Vector3.Dot(at[2, 0], palmOf)).normalized;
            palm = palmOf;
            for (int f = 1; f < Fingers; f++) deepest = Mathf.Max(deepest, Vector3.Dot(at[f, 0] - knuckles, palm));
        }
    }

    public sealed class Shut
    {
        public readonly Quaternion[,] turns = new Quaternion[Fingers, Joints];
        public readonly Vector3[,] at = new Vector3[Fingers, Joints + 1];
        public Vector3 centre;
    }

    public static float Adds(Hand h, Shut s) => Mathf.Max(0f, Vector3.Dot(s.centre, h.fingers));

    public static Vector3 Tip(Vector3 middle, Vector3 last) => last + (last - middle) * 0.85f;

    public static Quaternion Turned(Hand h, Vector3 fingers, Vector3 palm) => Quaternion.LookRotation(fingers, palm) * Quaternion.Inverse(Quaternion.LookRotation(h.fingers, h.palm));

    public static Quaternion Straight(Hand h, int finger, int joint) => finger == 0 ? Quaternion.identity : Quaternion.FromToRotation(h.at[finger, joint + 1] - h.at[finger, joint], h.fingers + (h.at[finger, 0] - h.at[2, 0]).normalized * 0.12f);

    public static Quaternion OnBar(Hand h, Vector3 forearm, Vector3 bar, Vector3 palmToward)
    {
        var out_ = forearm - bar * Vector3.Dot(forearm, bar);
        if (out_.sqrMagnitude < 0.01f)
        {
            out_ = palmToward - bar * Vector3.Dot(palmToward, bar);
            if (out_.sqrMagnitude < 0.01f) out_ = Vector3.Cross(bar, Mathf.Abs(bar.y) < 0.9f ? Vector3.up : Vector3.right);
        }
        out_.Normalize();
        var palm = Vector3.Cross(bar, out_).normalized;
        if (Vector3.Dot(palm, palmToward) < 0f) palm = -palm;
        return Turned(h, out_, palm);
    }

    static float Away(Vector3 p, Vector3 centre, Vector3 bar, bool ball)
    {
        var v = p - centre;
        return ball ? v.magnitude : (v - bar * Vector3.Dot(v, bar)).magnitude;
    }

    static Vector3 By(Vector3 v, Vector3 axis, float angle) => v * Mathf.Cos(angle) + Vector3.Cross(axis, v) * Mathf.Sin(angle) + axis * (Vector3.Dot(axis, v) * (1f - Mathf.Cos(angle)));

    public static Shut Close(Hand h, float round, bool ball = false)
    {
        var s = new Shut { centre = h.knuckles + h.palm * (round + Flesh * PalmDeep + h.deepest * 0.85f) };
        var curl = Vector3.Cross(h.fingers, h.palm).normalized;
        for (int f = 1; f < Fingers; f++)
        {
            float flesh = Flesh * (f == Fingers - 1 ? 0.86f : 1f), turned = 0f;
            var p = h.at[f, 0];
            s.at[f, 0] = p;
            for (int j = 0; j < Joints; j++)
            {
                var bone = h.at[f, j + 1] - h.at[f, j];
                float best = float.MaxValue, by = 0f;
                for (int k = 0; k <= 70; k++)
                {
                    float t = MostTurn * k / 70f;
                    var to = By(bone, curl, turned + t);
                    float off = Mathf.Abs(Away(p + to, s.centre, curl, ball) - (round + flesh)) + 0.35f * Mathf.Max(0f, round + flesh * 0.9f - Away(p + to * 0.5f, s.centre, curl, ball)) + 0.0004f * t;
                    if (off < best) (best, by) = (off, t);
                }
                turned += by;
                s.turns[f, j] = Quaternion.AngleAxis(turned * Mathf.Rad2Deg, curl);
                p += By(bone, curl, turned);
                s.at[f, j + 1] = p;
            }
        }
        Thumb(h, s, curl, round, ball);
        return s;
    }

    static void Thumb(Hand h, Shut s, Vector3 curl, float round, bool ball)
    {
        float flesh = Flesh * 1.15f;
        var bones = new[] { h.at[0, 1] - h.at[0, 0], h.at[0, 2] - h.at[0, 1], h.at[0, 3] - h.at[0, 2] };
        var over = (h.palm * 0.9f - h.fingers * 0.25f).normalized;
        var x = new float[5];
        var y = new float[5];
        float step = 0.5f, best = Cost(x);
        uint state = 77u;
        for (int n = 0; n < 900; n++)
        {
            for (int k = 0; k < 5; k++) y[k] = x[k] + Bell(ref state) * step;
            float e = Cost(y);
            if (e < best)
            {
                best = e;
                (x, y) = (y, x);
            }
            step = Mathf.Max(0.02f, step * 0.996f);
        }
        Laid(x, out var first, out var second, out var third, out var a, out var b, out var tip);
        (s.turns[0, 0], s.turns[0, 1], s.turns[0, 2]) = (first, second, third);
        (s.at[0, 0], s.at[0, 1], s.at[0, 2], s.at[0, 3]) = (h.at[0, 0], a, b, tip);

        Vector3 Flat(Vector3 v) => v - curl * Vector3.Dot(v, curl);

        void Laid(float[] q, out Quaternion r1, out Quaternion r2, out Quaternion r3, out Vector3 p1, out Vector3 p2, out Vector3 p3)
        {
            r1 = Quaternion.AngleAxis(q[0] * Mathf.Rad2Deg, h.fingers) * Quaternion.AngleAxis(q[1] * Mathf.Rad2Deg, h.palm) * Quaternion.AngleAxis(q[2] * Mathf.Rad2Deg, curl);
            p1 = h.at[0, 0] + r1 * bones[0];
            var hinge = Vector3.Cross(r1 * bones[1], Flat(s.centre - p1));
            hinge = hinge.sqrMagnitude > 1e-12f ? hinge.normalized : curl;
            r2 = Quaternion.AngleAxis(q[3] * Mathf.Rad2Deg, hinge) * r1;
            p2 = p1 + r2 * bones[1];
            r3 = Quaternion.AngleAxis(q[4] * Mathf.Rad2Deg, hinge) * r2;
            p3 = p2 + r3 * bones[2];
        }

        float Cost(float[] q)
        {
            Laid(q, out _, out _, out _, out var p1, out var p2, out var p3);
            float d1 = Away(p1, s.centre, curl, ball) - (round + flesh * 1.3f), d2 = Away(p2, s.centre, curl, ball) - (round + flesh), d3 = Away(p3, s.centre, curl, ball) - (round + flesh * 0.8f);
            float e = 4000f * (d1 * d1 + d2 * d2 + d3 * d3);
            e += 0.25f * (1f - Vector3.Dot(Flat(p3 - s.centre).normalized, over)) + 0.15f * (1f - Vector3.Dot(Flat(p2 - s.centre).normalized, (h.palm - h.fingers * 0.9f).normalized));
            float aside = Vector3.Dot(p3 - s.centre, curl) - Vector3.Dot(h.at[0, 0] - s.centre, curl) * 0.55f;
            e += 60f * aside * aside;
            for (int k = 0; k < 5; k++) e += 0.02f * q[k] * q[k];
            return e + 0.5f * (Mathf.Max(0f, q[4] - 1.2f) + Mathf.Max(0f, q[3] - 1.2f) + Mathf.Max(0f, -q[3]) + Mathf.Max(0f, -q[4]));
        }
    }

    static float Unit(ref uint state)
    {
        state = state * 1664525u + 1013904223u;
        return (state >> 8) * (1f / (1 << 24));
    }

    static float Bell(ref uint state)
    {
        float u = 1f - Unit(ref state), v = Unit(ref state);
        return Mathf.Sqrt(-2f * Mathf.Log(u)) * Mathf.Cos(2f * Mathf.PI * v);
    }
}
