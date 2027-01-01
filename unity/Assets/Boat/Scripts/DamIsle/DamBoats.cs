using UnityEngine;
using static CastleShape;

// The two hulls of the dam's island (701), each about its own middle at the water's line with its bow to +z: the small boat on the lake, and the stone carriers' old barge that lies dry by the stream until the sluice is opened.
public static class DamBoats
{
    public static CastleShape Small() => Hull(3.7f, 0.68f, 0.50f, 0.15f, new Color(0.36f, 0.42f, 0.40f), new Color(0.46f, 0.37f, 0.27f), 2, false);

    public static CastleShape Barge() => Hull(8.6f, 1.65f, 0.95f, 0.34f, new Color(0.37f, 0.31f, 0.25f), new Color(0.42f, 0.35f, 0.28f), 4, true);

    static CastleShape Hull(float length, float half, float deep, float draws, Color outside, Color inside, int seats, bool blunt)
    {
        var s = new CastleShape { firm = false };
        const int Along = 14, Round = 6;
        Vector3 P(int i, int k, float inset)
        {
            float t = i / (float)Along * 2f - 1f, full = blunt ? 1f - Mathf.Pow(Mathf.Abs(t), 5f) * 0.45f : t > 0f ? 1f - Mathf.Pow(t, 2.4f) * 0.96f : 1f - Mathf.Pow(-t, 3f) * 0.42f, sheer = (blunt ? 0.22f : 0.20f) * t * t;
            float a = k / (float)Round * Mathf.PI - Mathf.PI * 0.5f, w = Mathf.Sin(a), d = Mathf.Pow(Mathf.Cos(a), 0.62f);
            float x = Mathf.Sign(w) * Mathf.Pow(Mathf.Abs(w), 0.72f) * (half * full - inset), keel = blunt ? 0.55f * Mathf.Pow(Mathf.Abs(t), 4f) : 0.35f * Mathf.Pow(Mathf.Abs(t), 3f);
            return V(x, deep - draws + sheer - d * (deep - inset) * (1f - keel) - (k == 0 || k == Round ? 0f : 0f), t * length * 0.5f * (1f - inset * 0.3f));
        }
        for (int i = 0; i < Along; i++)
            for (int k = 0; k < Round; k++)
            {
                var mid = (P(i, k, 0f) + P(i + 1, k + 1, 0f)) * 0.5f;
                var outward = V(mid.x, mid.y - 0.5f, 0f);
                float shade = 0.88f + 0.12f * (k % 2);
                s.Quad(P(i, k, 0f), P(i + 1, k, 0f), P(i + 1, k + 1, 0f), P(i, k + 1, 0f), CastleIsleStuff.Boards, outside * shade, outward);
                s.Quad(P(i, k, 0.05f), P(i + 1, k, 0.05f), P(i + 1, k + 1, 0.05f), P(i, k + 1, 0.05f), CastleIsleStuff.Boards, inside * shade * 0.8f, -outward);
            }
        foreach (int k in new[] { 0, Round })
        {
            var line = new Vector3[Along + 1];
            var thick = new float[Along + 1];
            for (int i = 0; i <= Along; i++) (line[i], thick[i]) = (P(i, k, 0.02f), blunt ? 0.075f : 0.035f);
            s.Tube(line, thick, 6, CastleIsleStuff.Wood, inside * 1.1f, true);
        }
        float end = length * 0.5f, back = half * (blunt ? 0.55f : 0.50f), top = deep - draws + (blunt ? 0.2f : 0.17f);
        if (blunt) s.Box(-back, back, -draws * 0.2f, top, -end - 0.03f, -end + 0.06f, CastleIsleStuff.Boards, outside * 0.9f);
        for (int k = 0; k < Round && !blunt; k++)
            foreach (int side in new[] { -1, 1 }) s.Triangle(P(0, k, 0f), P(0, k + 1, 0f), V(0f, deep - draws + 0.18f, -end), CastleIsleStuff.Boards, outside * 0.9f, V(0f, 0f, side));
        if (blunt) s.Box(-back, back, -draws * 0.2f, top, end - 0.06f, end + 0.03f, CastleIsleStuff.Boards, outside * 0.9f);
        for (int k = 0; k < seats; k++)
        {
            float z = Mathf.Lerp(-end * 0.55f, end * 0.45f, seats == 1 ? 0.5f : k / (seats - 1f));
            s.Box(-half * 0.92f, half * 0.92f, deep - draws - 0.22f, deep - draws - 0.17f, z - 0.13f, z + 0.13f, CastleIsleStuff.Boards, inside * 1.1f);
        }
        if (blunt) return s;
        foreach (int side in new[] { -1, 1 })
            s.Tube(new[] { V(side * 0.28f, 0.22f, -1.3f), V(side * 0.36f, 0.24f, 0.55f), V(side * 0.36f, 0.24f, 1.1f) }, new[] { 0.022f, 0.022f, 0.022f }, 5, CastleIsleStuff.Wood, inside * 1.3f, true);
        return s;
    }
}
