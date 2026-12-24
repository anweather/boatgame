using System.Collections.Generic;
using UnityEngine;

// The lidded lamp's shape (brief 331) as plain triangles, its middle at the origin and up along y: a foot and a pierced shoulder of dark clay, a pane of horn round the flame, a cap, a ring to hang it by, and the lid, a hood of clay that hides the horn when it is down and stands open over the cap when it is up, turning about the pin at its back.
public static class LidLampShape
{
    public const float High = 0.3f, Wide = 0.17f, Mass = 1.1f, RingAt = 0.18f, FlameAt = -0.015f, LidOpens = 118f;
    public const int Sides = 14;
    const float HornFrom = -0.075f, HornTo = 0.055f, LidRound = 0.079f;

    public static readonly Vector3 Pin = new(0f, 0.062f, -0.072f), LidHeld = new(0f, 0.075f, 0.082f);

    static readonly Vector2[] Foot = { new(0f, -0.15f), new(0.078f, -0.15f), new(0.082f, -0.135f), new(0.07f, -0.11f), new(0.074f, -0.09f), new(0.066f, HornFrom), new(0f, HornFrom) };
    static readonly Vector2[] Horn = { new(0.062f, HornFrom), new(0.068f, -0.04f), new(0.068f, 0.02f), new(0.061f, HornTo) };
    static readonly Vector2[] Cap = { new(0f, HornTo), new(0.076f, HornTo), new(0.08f, 0.064f), new(0.05f, 0.095f), new(0.022f, 0.112f), new(0.018f, 0.13f), new(0f, 0.13f) };
    static readonly Vector2[] Lid = { new(LidRound, -0.082f), new(LidRound + 0.004f, -0.03f), new(LidRound + 0.004f, 0.04f), new(LidRound + 0.001f, 0.062f) };

    public static PartsMesh.Piece Clay()
    {
        var p = new PartsMesh.Piece();
        Turned(p, Foot, false);
        Turned(p, Cap, false);
        for (int i = 0; i < 4; i++)
        {
            float a = Mathf.PI * (0.25f + 0.5f * i);
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            Rod(p, way * 0.071f + Vector3.up * HornFrom, way * 0.071f + Vector3.up * HornTo, 0.005f);
        }
        const int links = 10;
        for (int i = 0; i < links; i++) Rod(p, RingPoint(i, links), RingPoint(i + 1, links), 0.005f);
        return p;
    }

    public static PartsMesh.Piece Pane()
    {
        var p = new PartsMesh.Piece();
        Turned(p, Horn, false);
        return p;
    }

    public static PartsMesh.Piece Hood()
    {
        var p = new PartsMesh.Piece();
        Turned(p, Lid, true);
        Rod(p, new Vector3(-0.012f, 0.07f, LidRound), new Vector3(-0.012f, 0.078f, LidRound + 0.03f), 0.006f);
        Rod(p, new Vector3(0.012f, 0.07f, LidRound), new Vector3(0.012f, 0.078f, LidRound + 0.03f), 0.006f);
        Rod(p, new Vector3(-0.014f, 0.078f, LidRound + 0.03f), new Vector3(0.014f, 0.078f, LidRound + 0.03f), 0.007f);
        return p;
    }

    public static Quaternion LidTurn(float open) => Quaternion.Euler(-LidOpens * Mathf.Clamp01(open), 0f, 0f);

    public static Vector3 LidAt(float open) => Pin - LidTurn(open) * Pin;

    static Vector3 RingPoint(int i, int of)
    {
        float a = i * 2f * Mathf.PI / of;
        return new Vector3(Mathf.Sin(a) * 0.03f, RingAt - 0.025f + Mathf.Cos(a) * 0.03f, 0f);
    }

    static void Turned(PartsMesh.Piece p, IReadOnlyList<Vector2> line, bool bothSides)
    {
        for (int k = 0; k + 1 < line.Count; k++)
            for (int i = 0; i < Sides; i++)
            {
                Vector3 a = Way(i), b = Way(i + 1);
                Vector2 low = line[k], top = line[k + 1], along = top - low;
                var slope = new Vector2(along.y, -along.x).normalized;
                Vector3 na = a * slope.x + Vector3.up * slope.y, nb = b * slope.x + Vector3.up * slope.y;
                float wide = Mathf.Max(low.x, top.x) * 2f * Mathf.PI / Sides, high = along.magnitude;
                p.Quad(At(a, low), At(b, low), At(b, top), At(a, top), na, nb, nb, na, wide, high);
                if (bothSides) p.Quad(At(a, low) - na * 0.004f, At(b, low) - nb * 0.004f, At(b, top) - nb * 0.004f, At(a, top) - na * 0.004f, -na, -nb, -nb, -na, wide, high);
            }
    }

    static Vector3 Way(int i)
    {
        float a = i * 2f * Mathf.PI / Sides;
        return new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
    }

    static Vector3 At(Vector3 way, Vector2 point) => new(way.x * point.x, point.y, way.z * point.x);

    static void Rod(PartsMesh.Piece p, Vector3 from, Vector3 to, float round)
    {
        var along = (to - from).normalized;
        var side = Vector3.Cross(along, Mathf.Abs(along.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var up = Vector3.Cross(side, along);
        for (int i = 0; i < 4; i++)
        {
            float a = i * 0.5f * Mathf.PI, b = a + 0.5f * Mathf.PI;
            Vector3 na = side * Mathf.Cos(a) + up * Mathf.Sin(a), nb = side * Mathf.Cos(b) + up * Mathf.Sin(b);
            p.Quad(from + na * round, from + nb * round, to + nb * round, to + na * round, na, nb, nb, na, round * 1.5f, (to - from).magnitude);
        }
    }
}
