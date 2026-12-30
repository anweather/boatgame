using System;
using UnityEngine;

// Where a sea lion lies beside a raft on the sand (#1782), from the ground's height alone: the two oars it has pushed off the deck, crossed, some steps along the beach from her, its bed upon them, the way it goes down to the sea past her and not over her, and the place off the beach where its head stands in the water before it comes. None where the sand is too steep, too narrow or the sea too far.
public static class SeaLionBed
{
    public const float Off = 5.2f, Low = 0.3f, High = 2.2f, Steepest = 0.32f, SwimsAt = -1.15f, FurthestSea = 45f, WatchesOff = 14f;

    public struct Laid
    {
        public Vector2 raft, bed, sea, watch, down;
    }

    public static (Vector2 at, float yaw) Oar(Vector2 bed, Vector2 down, int side)
    {
        float along = Mathf.Atan2(down.x, down.y);
        var across = new Vector2(down.y, -down.x);
        return side < 0 ? (bed + across * 0.35f + down * 0.1f, along + 1.05f) : (bed - across * 0.35f - down * 0.15f, along + 1.95f);
    }

    public static Laid? Lay(Func<Vector2, float> height, Func<Vector2, float> clear, Vector2 raft, float half)
    {
        Laid? best = null;
        float most = float.MinValue;
        for (int k = 0; k < 24; k++)
        {
            float a = k * Mathf.PI / 12f;
            var p = raft + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (Off + half);
            float h = height(p);
            if (h < Low || h > High || Steep(height, p) > Steepest || clear(p) < 1.5f) continue;
            if (!Down(height, p, raft, half, out var way, out float to)) continue;
            float score = -0.05f * to - Mathf.Abs(h - 0.9f) - 0.4f * Mathf.Abs(Vector2.Dot((p - raft).normalized, way));
            if (score <= most) continue;
            most = score;
            best = new Laid { raft = raft, bed = p, down = way, sea = p + way * to, watch = p + way * (to + WatchesOff) };
        }
        return best;
    }

    public static float Steep(Func<Vector2, float> height, Vector2 p) =>
        new Vector2(height(p + Vector2.right * 1.5f) - height(p - Vector2.right * 1.5f), height(p + Vector2.up * 1.5f) - height(p - Vector2.up * 1.5f)).magnitude / 3f;

    static bool Down(Func<Vector2, float> height, Vector2 p, Vector2 raft, float half, out Vector2 way, out float to)
    {
        way = default;
        to = float.MaxValue;
        for (int k = 0; k < 32; k++)
        {
            float a = k * Mathf.PI / 16f;
            var w = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            float past = Mathf.Max(0f, Vector2.Dot(raft - p, w)), highest = height(p);
            if (past > 0f && (p + w * past - raft).magnitude < half + 1f) continue;
            for (float d = 1f; d < Mathf.Min(FurthestSea, to); d += 1f)
            {
                float h = height(p + w * d);
                if (h > highest + 0.5f) break;
                if (h > SwimsAt) continue;
                if (height(p + w * (d + WatchesOff)) < SwimsAt)
                {
                    to = d;
                    way = w;
                }
                break;
            }
        }
        return to < FurthestSea;
    }
}
