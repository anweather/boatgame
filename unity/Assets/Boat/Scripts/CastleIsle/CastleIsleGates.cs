using System.Collections.Generic;
using UnityEngine;
using static CastleShape;

// The red gates of the castle island (#1823), after the user's own torii: the great one standing by its own weight in the shallows, sixteen metres high on camphor trunks with four lesser legs, its opening wide and high enough for a raft under sail; and the tunnel of small ones up the pilgrims' high way, one for every wish granted, close where many gave and sparse where few did.
public static class CastleIsleGates
{
    public const float SeaHigh = 16f, SeaHalf = 5.5f, SeaClear = 10.6f;

    static void Beam(CastleShape s, float half, float low, float thick, float deep, float rise, CastleIsleStuff stuff, Color c, float splay = 0f)
    {
        const int Many = 10;
        for (int k = 0; k < Many; k++)
        {
            float a = k * 2f / Many - 1f, b = a + 2f / Many;
            Vector3 P(float u, float up, float z) => V(u * (half + splay * up / thick), low + up + rise * Mathf.Pow(Mathf.Abs(u), 2.6f), z);
            s.Quad(P(a, 0f, -deep), P(b, 0f, -deep), P(b, thick, -deep), P(a, thick, -deep), stuff, c, Vector3.back);
            s.Quad(P(a, 0f, deep), P(b, 0f, deep), P(b, thick, deep), P(a, thick, deep), stuff, c, Vector3.forward);
            s.Quad(P(a, 0f, -deep), P(b, 0f, -deep), P(b, 0f, deep), P(a, 0f, deep), stuff, c * 0.9f, Vector3.down);
            s.Quad(P(a, thick, -deep), P(b, thick, -deep), P(b, thick, deep), P(a, thick, deep), stuff, c, Vector3.up);
            if (k == 0) s.Quad(P(a, 0f, -deep), P(a, 0f, deep), P(a, thick, deep), P(a, thick, -deep), stuff, c, Vector3.left);
            if (k == Many - 1) s.Quad(P(b, 0f, -deep), P(b, 0f, deep), P(b, thick, deep), P(b, thick, -deep), stuff, c, Vector3.right);
        }
    }

    public static CastleShape Sea(float floor, float degrees)
    {
        var s = new CastleShape();
        s.Frame(new Vector3(CastleIslePlan.SeaGate.x, 0f, CastleIslePlan.SeaGate.y), degrees);
        Color red = CastleColours.Red, dark = CastleColours.Dark;
        for (int e = -1; e <= 1; e += 2)
        {
            s.Tube(new[] { V(e * (SeaHalf + 0.5f), floor - 0.6f, 0f), V(e * (SeaHalf + 0.36f), 2f, 0f), V(e * (SeaHalf + 0.16f), 8f, 0f), V(e * SeaHalf, 13.7f, 0f) }, new[] { 0.95f, 0.76f, 0.64f, 0.56f }, 12, CastleIsleStuff.Lacquer, red);
            s.Solid(e * (SeaHalf + 0.4f) - 0.7f, e * (SeaHalf + 0.4f) + 0.7f, floor - 1f, 13f, -0.7f, 0.7f);
            s.Post(e * (SeaHalf + 0.5f), 0f, floor - 0.6f, floor + 0.7f, 1.12f, CastleIsleStuff.Bronze, CastleColours.Bronze, 12, 1.0f, false);
            for (int d = -1; d <= 1; d += 2)
            {
                s.Tube(new[] { V(e * (SeaHalf + 0.5f), floor - 0.6f, d * 3.3f), V(e * (SeaHalf + 0.4f), 6.4f, d * 2.9f) }, new[] { 0.46f, 0.34f }, 9, CastleIsleStuff.Lacquer, red, true);
                s.Solid(e * (SeaHalf + 0.45f) - 0.36f, e * (SeaHalf + 0.45f) + 0.36f, floor - 1f, 6.4f, d * 3.1f - 0.4f, d * 3.1f + 0.4f);
                s.Box(e * (SeaHalf + 0.42f) - 0.62f, e * (SeaHalf + 0.42f) + 0.62f, 6.4f, 6.62f, d * 2.9f - 0.62f, d * 2.9f + 0.62f, CastleIsleStuff.Edge, dark, Sides.All, false);
            }
            foreach (float h in new[] { 1.9f, 5.3f }) s.Box(e * (SeaHalf + 0.38f) - 0.16f, e * (SeaHalf + 0.38f) + 0.16f, h, h + 0.55f, -3.9f, 3.9f, CastleIsleStuff.Lacquer, red, Sides.All, false);
        }
        Beam(s, SeaHalf + 2.3f, SeaClear, 0.95f, 0.36f, 0f, CastleIsleStuff.Lacquer, red);
        s.Box(-0.75f, 0.75f, SeaClear + 0.95f, 13.5f, -0.2f, 0.2f, CastleIsleStuff.Lacquer, red, Sides.Round, false);
        foreach (int z in new[] { -1, 1 }) s.Box(-0.6f, 0.6f, SeaClear + 1.15f, 13.3f, z * 0.26f - 0.05f, z * 0.26f + 0.05f, CastleIsleStuff.Gold, CastleColours.Gold, Sides.All, false);
        Beam(s, SeaHalf + 3.2f, 13.5f, 0.8f, 0.46f, 0.42f, CastleIsleStuff.Lacquer, red, 0.15f);
        Beam(s, SeaHalf + 3.7f, 14.3f, 0.75f, 0.6f, 0.5f, CastleIsleStuff.Lacquer, red, 0.35f);
        Beam(s, SeaHalf + 4.25f, 15.05f, 0.45f, 0.95f, 0.55f, CastleIsleStuff.Edge, dark, 0.12f);
        return s;
    }

    public static CastleShape One(CastleShape s, Vector3 foot, float degrees, float half, float high, Color c)
    {
        s.Frame(foot, degrees);
        for (int e = -1; e <= 1; e += 2)
        {
            s.Tube(new[] { V(e * (half + 0.05f), -0.5f, 0f), V(e * half, high * 0.93f, 0f) }, new[] { 0.115f, 0.1f }, 7, CastleIsleStuff.Lacquer, c);
            s.Tube(new[] { V(e * (half + 0.05f), -0.4f, 0f), V(e * (half + 0.045f), 0.3f, 0f) }, new[] { 0.135f, 0.13f }, 7, CastleIsleStuff.Edge, CastleColours.Dark);
            s.Solid(e * half - 0.11f, e * half + 0.11f, -0.5f, high * 0.9f, -0.11f, 0.11f);
        }
        s.Box(-half - 0.3f, half + 0.3f, high * 0.78f, high * 0.78f + 0.14f, -0.05f, 0.05f, CastleIsleStuff.Lacquer, c, Sides.All, false);
        for (int k = 0; k < 4; k++)
        {
            float a = (k * 0.5f - 1f) * (half + 0.5f), b = a + (half + 0.5f) * 0.5f, ya = high * 0.93f + 0.09f * Mathf.Pow(Mathf.Abs(k * 0.5f - 1f), 2f), yb = high * 0.93f + 0.09f * Mathf.Pow(Mathf.Abs(k * 0.5f - 0.5f), 2f);
            foreach (int z in new[] { -1, 1 })
            {
                s.Quad(V(a, ya, z * 0.09f), V(b, yb, z * 0.09f), V(b, yb + 0.17f, z * 0.1f), V(a, ya + 0.17f, z * 0.1f), CastleIsleStuff.Lacquer, c, V(0f, 0f, z));
                s.Quad(V(a, ya + 0.17f, z * 0.13f), V(b, yb + 0.17f, z * 0.13f), V(b, yb + 0.24f, z * 0.13f), V(a, ya + 0.24f, z * 0.13f), CastleIsleStuff.Edge, CastleColours.Dark, V(0f, 0f, z));
            }
            s.Quad(V(a, ya, -0.09f), V(b, yb, -0.09f), V(b, yb, 0.09f), V(a, ya, 0.09f), CastleIsleStuff.Lacquer, c * 0.85f, Vector3.down);
            s.Quad(V(a, ya + 0.24f, -0.13f), V(b, yb + 0.24f, -0.13f), V(b, yb + 0.24f, 0.13f), V(a, ya + 0.24f, 0.13f), CastleIsleStuff.Edge, CastleColours.Dark, Vector3.up);
        }
        return s;
    }

    public static float Between(float station, float all)
    {
        float t = station / all;
        return t < 0.30f ? 9f : t < 0.42f ? 3.2f : t < 0.60f ? 1.35f : t < 0.66f ? 4.5f : t < 0.86f ? 1.25f : 3f;
    }

    public static List<CastleShape> Tunnel(CastleIsleRaised land, List<(Vector3 at, float reach)> lamps, System.Func<Vector2, bool> bars)
    {
        var w = land.plan.Way("the high way");
        var all = new List<CastleShape>();
        int many = 0;
        float at = 34f;
        while (at < w.at.Length - 14)
        {
            int k = Mathf.RoundToInt(at), part = k / 26;
            while (all.Count <= part) all.Add(new CastleShape());
            bool stands = !bars(w.at[k]);
            if (stands)
            {
                float turned = Mathf.Atan2(w.ahead[k].y, w.ahead[k].x) * Mathf.Rad2Deg - 90f, half = w.half + 0.22f, high = 2.95f + 0.35f * Seeded.Unit(CastleIsleRock.Seed, k, 171);
                float foot = Mathf.Min(land.Height(w.Beside(k, half)), land.Height(w.Beside(k, -half)));
                One(all[part], new Vector3(w.at[k].x, Mathf.Min(foot, w.high[k]), w.at[k].y), turned, half, high, Color.Lerp(CastleColours.Red, CastleColours.RedDeep, Seeded.Unit(CastleIsleRock.Seed, k, 173)));
                if (many++ % 7 == 3) lamps.Add((new Vector3(w.at[k].x, w.high[k] + 2.5f, w.at[k].y), 5.5f));
            }
            at += Between(at, w.at.Length);
        }
        return all;
    }
}
