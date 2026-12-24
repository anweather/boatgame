using System.Collections.Generic;
using UnityEngine;

// What lies soft on a boat's deck, as plain shapes (#1709): a full sack, sagged over what is in it, its neck gathered in pleats and tied, its mouth ragged; and a rope thrown down in turns, no two alike, with its end left out.
public static class SoftShapes
{
    public const int SackRows = 8, Pleats = 6;
    public const float Neck = 0.76f;

    static readonly (float up, float round)[] profile = { (0f, 0.76f), (0.07f, 0.98f), (0.24f, 1.06f), (0.42f, 0.97f), (0.58f, 0.74f), (0.7f, 0.38f), (Neck, 0.17f), (0.86f, 0.27f), (1f, 0.4f) };

    static float U(int a, int b) => Seeded.Unit(1709, a, b);

    public static Vector3 Sack(float angle, int row, float high, float round, Vector2 lean, int key, int pleats = Pleats)
    {
        var (up, wide) = profile[row];
        float full = Mathf.Clamp01(1f - Mathf.Abs(up - 0.25f) * 1.9f), gather = Mathf.Clamp01((up - 0.3f) / 0.3f);
        float turned = angle + 6.28f * U(key, 1), lump = full * (0.1f * Mathf.Sin(2f * turned) + 0.07f * Mathf.Sin(3f * turned + 5f * U(key, 2) + 6f * up) + 0.04f * Mathf.Sin(5f * turned + 9f * up));
        float pleat = (row > 5 ? 0.2f : 0.15f * gather) * (Mathf.RoundToInt(angle / Mathf.PI * pleats) % 2 == 0 ? 1f : -1f);
        float sag = 0.14f * full * Mathf.Max(0f, Mathf.Cos(angle - 6.28f * U(key, 3)));
        float r = round * wide * (1f + lump + pleat + sag), y = high * up;
        if (row == SackRows) y -= high * 0.09f * (0.5f + 0.5f * Mathf.Sin(3f * turned + key));
        if (row is > 1 and < 5) y -= high * 0.05f * Mathf.Sin(2f * turned + key);
        float over = up * up;
        return new Vector3(Mathf.Cos(angle) * r + lean.x * over, y, Mathf.Sin(angle) * r + lean.y * over);
    }

    public static Vector3 SackNeck(float high, Vector2 lean) => new(lean.x * Neck * Neck, high * Neck, lean.y * Neck * Neck);

    public static List<Vector3> Coil(float round, int turns, float thick, int parts, int key)
    {
        var line = new List<Vector3>();
        float start = 6.28f * U(key, 11);
        Vector2 Middle(int turn) => new Vector2(U(key, 20 + turn) - 0.5f, U(key, 40 + turn) - 0.5f) * (round * 0.46f);
        for (int i = 0; i <= turns * parts; i++)
        {
            float t = i / (float)parts, a = start + 2f * Mathf.PI * t;
            int turn = Mathf.Min((int)t, turns - 1);
            float share = Mathf.SmoothStep(0f, 1f, t - turn), wide = Mathf.Lerp(Wide(turn), Wide(turn + 1), share);
            var c = Vector2.Lerp(Middle(turn), Middle(turn + 1), share);
            float lies = Mathf.Max(0f, t - 1f) * 0.62f + 0.35f * Mathf.Max(0f, Mathf.Sin(a * 1.5f + key)) * Mathf.Clamp01(t);
            line.Add(new Vector3(c.x + Mathf.Cos(a) * wide, thick * (0.5f + lies), c.y + Mathf.Sin(a) * wide));
        }
        float last = start + 2f * Mathf.PI * turns;
        var from = line[^1];
        Vector3 way = new(-Mathf.Sin(last), 0f, Mathf.Cos(last)), out_ = new(Mathf.Cos(last), 0f, Mathf.Sin(last));
        foreach (var (on, off, down) in new[] { (0.35f, 0.12f, 0.6f), (0.62f, 0.42f, 0f), (0.8f, 0.85f, 0f), (1.15f, 1.02f, 0f) }) line.Add(new Vector3(from.x, 0f, from.z) + way * (round * on) + out_ * (round * off) + Vector3.up * Mathf.Lerp(thick * 0.5f, from.y, down));
        return line;
        float Wide(int turn) => round * (0.76f + 0.3f * U(key, 60 + turn));
    }
}
