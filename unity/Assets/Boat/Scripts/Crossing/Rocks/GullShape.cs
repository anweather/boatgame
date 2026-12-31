using System.Collections.Generic;
using UnityEngine;

// A gull near enough to be looked at (-sea-on-the-way), from numbers, a metre from wing tip to wing tip: a round body with a head, a bill and a fan of a tail, two arched wings of four pieces each and two legs, for Shaders/SeaGull.shader, which beats the wings, folds them and puts the legs down. A corner's colour says how far out along a wing it is (r), how black (g), how yellow (b) and whether it is of a leg (a is 0).
public sealed class GullShape
{
    public const float LegsLong = 0.13f;

    public readonly List<Vector3> at = new(), ways = new();
    public readonly List<Color> looks = new();
    public readonly List<int> tris = new();

    static readonly (float z, float round, float up)[] body = { (0.275f, 0.004f, 0.028f), (0.222f, 0.014f, 0.032f), (0.19f, 0.034f, 0.035f), (0.135f, 0.036f, 0.026f), (0.07f, 0.056f, 0.006f), (-0.03f, 0.058f, 0f), (-0.13f, 0.034f, 0.006f), (-0.2f, 0.012f, 0.012f) };
    static readonly (float x, float lead, float chord)[] wing = { (0.03f, 0.085f, 0.135f), (0.15f, 0.12f, 0.128f), (0.27f, 0.128f, 0.108f), (0.39f, 0.065f, 0.074f), (0.5f, -0.035f, 0.012f) };
    const int Round = 7;

    int Put(Vector3 p, Vector3 n, Color look)
    {
        at.Add(p);
        ways.Add(n);
        looks.Add(look);
        return at.Count - 1;
    }

    void Four(int a, int b, int c, int d) => tris.AddRange(new[] { a, b, c, b, d, c });

    public GullShape()
    {
        Body();
        Tail();
        foreach (float side in new[] { -1f, 1f })
        {
            Wing(side);
            Leg(side);
        }
    }

    void Body()
    {
        int o = at.Count;
        for (int k = 0; k < body.Length; k++)
            for (int s = 0; s <= Round; s++)
            {
                float a = 2f * Mathf.PI * s / Round;
                var way = new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0f);
                Put(new Vector3(way.x * body[k].round, body[k].up + way.y * body[k].round * 0.94f, body[k].z), (way + Vector3.forward * (k < 3 ? 0.4f : k > 5 ? -0.3f : 0f)).normalized, new Color(0f, 0f, k < 2 ? 1f : 0f, 1f));
            }
        for (int k = 0; k + 1 < body.Length; k++)
            for (int s = 0; s < Round; s++) Four(o + k * (Round + 1) + s, o + k * (Round + 1) + s + 1, o + (k + 1) * (Round + 1) + s, o + (k + 1) * (Round + 1) + s + 1);
    }

    void Tail()
    {
        int o = at.Count;
        for (int s = 0; s < 5; s++)
        {
            float a = (s - 2f) * 0.2f;
            Put(new Vector3(a * 0.05f, 0.016f, -0.16f), Vector3.up, new Color(0f, 0f, 0f, 1f));
            Put(new Vector3(Mathf.Sin(a) * 0.15f, 0.014f - 0.02f * a * a, -0.16f - Mathf.Cos(a) * 0.13f), Vector3.up, new Color(0f, 0f, 0f, 1f));
        }
        for (int s = 0; s < 4; s++) Four(o + s * 2, o + s * 2 + 2, o + s * 2 + 1, o + s * 2 + 3);
    }

    void Wing(float side)
    {
        int o = at.Count;
        foreach (var (x, lead, chord) in wing)
        {
            float outward = (x - 0.03f) / 0.47f, black = Mathf.Clamp01((x - 0.33f) / 0.06f);
            foreach (var (back, arch) in new[] { (0f, 0f), (0.32f, 0.016f), (1f, -0.006f) })
                Put(new Vector3(side * x, 0.022f + arch * (1f - 0.6f * outward), lead - chord * back), new Vector3(0f, 1f, 0.5f - back).normalized, new Color(Mathf.Max(0.02f, outward), black, 0f, 1f));
        }
        for (int k = 0; k + 1 < wing.Length; k++)
            for (int c = 0; c < 2; c++) Four(o + k * 3 + c, o + k * 3 + 3 + c, o + k * 3 + c + 1, o + k * 3 + 4 + c);
    }

    void Leg(float side)
    {
        var look = new Color(0f, 0f, 1f, 0f);
        Vector3 top = new(side * 0.022f, -0.035f, -0.01f), foot = top + new Vector3(0f, -LegsLong + 0.035f, 0.008f);
        foreach (var across in new[] { Vector3.right, Vector3.forward })
        {
            int o = at.Count;
            foreach (var p in new[] { top, foot })
            {
                Put(p - across * 0.005f, Vector3.right * side, look);
                Put(p + across * 0.005f, Vector3.right * side, look);
            }
            Four(o, o + 1, o + 2, o + 3);
        }
        int web = at.Count;
        Put(foot, Vector3.up, look);
        Put(foot + new Vector3(-0.022f, 0f, 0.045f), Vector3.up, look);
        Put(foot + new Vector3(0.022f, 0f, 0.045f), Vector3.up, look);
        tris.AddRange(new[] { web, web + 1, web + 2 });
    }
}
