using System;
using UnityEngine;
using static CastleShape;

// The bamboo that tips by the tea room (#1823, a shishi-odoshi): a thin run of water fills it, it leans over and pours itself out, swings back and knocks its heel on a stone; made to keep deer off, kept for its sound. How far it leans is a sum of the world's clock alone, so all see and hear the same knock.
public static class CastleSpout
{
    public const float Every = 23f, Leans = 1.1f, Pours = 0.9f, Back = 0.45f, Up = 24f, Down = -27f, Long = 0.62f, Heel = 0.42f, Thick = 0.05f, High = 0.62f;
    public const float PoursAt = 0f, KnocksAt = Leans * 0.5f + Pours + Back;

    public static double Since(double world) => world - Math.Floor(world / Every) * Every;

    public static float Lean(double world)
    {
        float t = (float)Since(world), filling = Mathf.Clamp01((t - KnocksAt) / (Every - KnocksAt));
        if (t < Leans * 0.5f) return Mathf.Lerp(Up - 7f, Down, Mathf.SmoothStep(0f, 1f, t / (Leans * 0.5f)));
        if (t < Leans * 0.5f + Pours) return Down;
        if (t < KnocksAt)
        {
            float back = (t - Leans * 0.5f - Pours) / Back;
            return Mathf.Lerp(Down, Up, back * back);
        }
        float shakes = 2.2f * Mathf.Exp(-(t - KnocksAt) * 9f) * Mathf.Abs(Mathf.Sin((t - KnocksAt) * 26f));
        return Up - shakes - 7f * filling * filling * filling;
    }

    public static CastleShape Cane()
    {
        var s = new CastleShape();
        var green = new Color(0.50f, 0.47f, 0.27f);
        s.Tube(new[] { V(-Heel, 0f, 0f), V(-0.02f, 0f, 0f) }, new[] { Thick, Thick }, 9, CastleIsleStuff.Lacquer, green, true);
        s.Tube(new[] { V(0f, 0f, 0f), V(Long, 0f, 0f) }, new[] { Thick, Thick * 0.94f }, 9, CastleIsleStuff.Lacquer, green * 1.05f, true);
        foreach (float x in new[] { -Heel, -0.01f, 0.3f }) s.Tube(new[] { V(x - 0.012f, 0f, 0f), V(x, 0f, 0f), V(x + 0.012f, 0f, 0f) }, new[] { Thick, Thick * 1.14f, Thick }, 9, CastleIsleStuff.Lacquer, green * 0.82f);
        return s;
    }

    public static void Stands(CastleShape s, Vector3 foot, float degrees)
    {
        s.Frame(foot, degrees);
        var bamboo = new Color(0.44f, 0.43f, 0.25f);
        foreach (float z in new[] { -0.1f, 0.1f }) s.Tube(new[] { V(0f, -0.2f, z), V(0f, High + 0.16f, z) }, new[] { 0.028f, 0.026f }, 7, CastleIsleStuff.Lacquer, bamboo, true);
        s.Tube(new[] { V(0f, High, -0.13f), V(0f, High, 0.13f) }, new[] { 0.014f, 0.014f }, 6, CastleIsleStuff.Wood, CastleColours.Dark, true);
        s.Tube(new[] { V(0.95f, -0.2f, -0.34f), V(0.95f, High + 0.62f, -0.34f) }, new[] { 0.04f, 0.038f }, 8, CastleIsleStuff.Lacquer, bamboo, true);
        s.Tube(new[] { V(1f, High + 0.52f, -0.38f), V(0.62f, High + 0.45f, -0.07f), V(0.55f, High + 0.44f, -0.01f) }, new[] { 0.026f, 0.024f, 0.024f }, 7, CastleIsleStuff.Lacquer, bamboo * 1.08f, true);
        CastleSmall.Boulder(s, s.World(V(-Heel - 0.02f, 0.14f, 0f)), V(0.2f, 0.2f, 0.17f), 961, CastleColours.Granite * 0.72f, false, true);
        s.Frame(foot, degrees);
        const int Around = 14;
        var stone = CastleColours.Granite * 0.86f;
        for (int k = 0; k < Around; k++)
        {
            Vector3 P(int i, float r, float y) => V(0.66f + r * Mathf.Cos(i * 2f * Mathf.PI / Around), y, r * Mathf.Sin(i * 2f * Mathf.PI / Around));
            var out_ = P(k, 1f, 0f) + P(k + 1, 1f, 0f) - V(1.32f, 0f, 0f);
            s.Quad(P(k, 0.44f, -0.3f), P(k + 1, 0.44f, -0.3f), P(k + 1, 0.4f, 0.3f), P(k, 0.4f, 0.3f), CastleIsleStuff.Rock, stone, out_);
            s.Quad(P(k, 0.4f, 0.3f), P(k + 1, 0.4f, 0.3f), P(k + 1, 0.29f, 0.3f), P(k, 0.29f, 0.3f), CastleIsleStuff.Rock, stone, Vector3.up);
            s.Quad(P(k, 0.29f, 0.1f), P(k + 1, 0.29f, 0.1f), P(k + 1, 0.29f, 0.3f), P(k, 0.29f, 0.3f), CastleIsleStuff.Rock, stone * 0.7f, -out_);
            s.Triangle(P(k, 0f, 0.24f), P(k, 0.29f, 0.24f), P(k + 1, 0.29f, 0.24f), CastleIsleStuff.Lacquer, new Color(0.10f, 0.14f, 0.13f), Vector3.up);
        }
        s.Solid(0.2f, 1.1f, -0.3f, 0.3f, -0.42f, 0.42f);
        s.Solid(-0.6f, 0.2f, -0.2f, High, -0.2f, 0.2f);
    }
}
