using System.Linq;
using UnityEngine;
using static ChalkOutdoors;

// The chalk quarter's edge: the hedge on its bank with gates and towers, and the white cliffs beyond.
public static class ChalkBank
{
    public static void Bank(ChalkLaid l)
    {
        var b = l.plan.bank;
        Hedge(l, b);
        foreach (var name in new[] { ChalkQuarter.GateLane, ChalkQuarter.MillPath })
        {
            var w = l.plan.Way(name);
            float best = float.MaxValue, at = 0f;
            for (float s = 0f; s <= w.Length; s += 0.5f)
                for (int i = 1; i < b.Length; i++)
                {
                    float d = Vector2.Distance(w.At(s).at, (b[i] + b[i - 1]) * 0.5f);
                    if (d < best) (best, at) = (d, s);
                }
            var (p, along, _) = w.At(at);
            float half = w.half + 0.75f;
            bool great = name == ChalkQuarter.GateLane;
            l.Piece(great ? "Down Gate" : "Mill Gate", l.On(p), Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg, r =>
            {
                float high = great ? 4.4f : 3f;
                GatePosts(r, w, half, high);
                if (!great) return;
                r.Box(Dark, new Vector3(-half - 0.4f, high - 0.25f, -0.16f), new Vector3(half + 0.4f, high + 0.1f, 0.16f));
                r.Box(Flint, new Vector3(-1.2f, high + 0.12f, -0.08f), new Vector3(1.2f, high + 1.3f, 0.08f));
                foreach (int q in new[] { -1, 1 }) ChalkThings.HorseMark(r, new Vector3(0f, high + 0.7f, q * 0.1f), 0.0165f, Vector3.right, White);
            });
        }
    }

    static void Hedge(ChalkLaid l, Vector2[] b)
    {
        float gone = 0f;
        for (int i = 1; i < b.Length; i++)
        {
            Vector2 p = b[i - 1], q = b[i], m = (p + q) * 0.5f;
            float length = Vector2.Distance(p, q);
            gone += length;
            if (l.plan.ways.Any(w => w.Nearest(m, out _) < w.half + length * 0.5f + 1.2f) || l.plan.towers.Any(t => Vector2.Distance(t, m) < 4f)) continue;
            int k = i;
            l.Piece("the bank's hedge", l.On(m), Mathf.Atan2((q - p).x, (q - p).y) * Mathf.Rad2Deg, r =>
            {
                float tip = -Mathf.Atan2(l.ground(q.x, q.y) - l.ground(p.x, p.y), length) * Mathf.Rad2Deg;
                r.Add(SolidShape.Box, CityLooks.LeafDeep, new Vector3(0f, 0.45f, 0f), new Vector3(0.9f, 1.1f, length + 0.3f), Quaternion.Euler(tip, 0f, 0f));
                for (int j = 0; j < 2; j++) ChalkParts.Bush(r, new Vector3(0.15f * (j * 2 - 1), 0.2f - Mathf.Tan(tip * Mathf.Deg2Rad) * length * (j - 0.5f) * 0.5f, length * (j - 0.5f) * 0.5f), new Vector3(1.5f, 1.5f + 0.6f * U(k * 3 + j, 9081), length * 0.72f), k * 2 + j);
            });
        }
        int n = 0;
        foreach (var t in l.plan.towers)
        {
            int k = n++;
            bool coast = k < 2;
            float high = coast ? 7.4f : 6.2f, wide = coast ? 5f : 4.4f, foot = Enumerable.Range(0, 8).Min(a => l.ground(t.x + Mathf.Cos(a * 0.785f) * wide * 0.5f, t.y + Mathf.Sin(a * 0.785f) * wide * 0.5f)) - 0.5f;
            l.Piece("bank tower", new Vector3(t.x, foot, t.y), 0f, r =>
            {
                r.Add(SolidShape.Smooth, Sarsen, new Vector3(0f, 0.7f, 0f), new Vector3(wide + 0.3f, 1.4f, wide + 0.3f), Quaternion.identity);
                int bands = 5;
                for (int j = 0; j < bands; j++) r.Add(SolidShape.Smooth, j % 2 == 0 ? White : Flint, new Vector3(0f, 1.4f + (high - 1.4f) * (j + 0.5f) / bands, 0f), new Vector3(wide * (1f - 0.02f * j), (high - 1.4f) / bands, wide * (1f - 0.02f * j)), Quaternion.identity);
                r.Add(SolidShape.Smooth, Sarsen, new Vector3(0f, high + 0.1f, 0f), new Vector3(wide + 0.5f, 0.24f, wide + 0.5f), Quaternion.identity);
                for (int j = 0; j < 6; j++) ChalkParts.Bar(r, Dark, new Vector3(Mathf.Cos(j * 1.047f), 0f, Mathf.Sin(j * 1.047f)) * wide * 0.44f + Vector3.up * high, new Vector3(Mathf.Cos(j * 1.047f), 0f, Mathf.Sin(j * 1.047f)) * wide * 0.44f + Vector3.up * (high + 2.1f), 0.2f, SolidShape.Box);
                r.Add(SolidShape.Cone, ChalkParts.OldStraw, new Vector3(0f, high + 3.6f, 0f), new Vector3(wide + 1.7f, 3.2f, wide + 1.7f), Quaternion.identity);
                r.Glow(SolidShape.Round, CityLooks.Glow, new Vector3(0f, high + 1.1f, 0f), new Vector3(0.6f, 0.7f, 0.6f), Quaternion.identity);
                r.Add(SolidShape.Round, White, new Vector3(0f, high + 0.5f, 0f), new Vector3(0.6f, 0.8f, 0.6f), Quaternion.identity);
            });
        }
    }

    static void GatePosts(KitRecipe r, ChalkWay w, float half, float high)
    {
        foreach (int e in new[] { -1, 1 })
        {
            r.Box(Sarsen, new Vector3(e * half - 0.75f, -0.8f, -0.8f), new Vector3(e * half + 0.75f, 0.5f, 0.8f));
            r.Box(Flint, new Vector3(e * half - 0.62f, 0.5f, -0.66f), new Vector3(e * half + 0.62f, high, 0.66f));
            for (int j = 0; j < 6; j++) foreach (int q in new[] { -1, 1 }) ChalkParts.Patch(r, new ChalkFace(true, q * 0.66f, q), White, e * half - 0.62f, e * half - (j % 2 == 0 ? 0.1f : 0.32f), 0.55f + j * high * 0.14f, 0.5f + (j + 0.9f) * high * 0.14f, 0.012f);
            r.Add(SolidShape.Pyramid, White, new Vector3(e * half, high + 0.4f, 0f), new Vector3(1.6f, 0.9f, 1.6f), Quaternion.identity);
            for (int j = 0; j < 5; j++) ChalkParts.Slat(r, j % 2 == 0 ? Oak : Grey, new Vector3(e * (half - 0.66f), 0.3f + 0.4f * j, 0.7f), new Vector3(e * (half - 0.78f), 0.3f + 0.4f * j, 0.7f + w.half * 0.95f), 0.22f, 0.07f, new Vector3(e, 0f, 0f));
            ChalkParts.Lamp(r, new Vector3(e * (half - 0.62f), high - 0.8f, -0.9f), 0.2f, 1.1f);
            ChalkParts.Bar(r, Iron, new Vector3(e * (half - 0.62f), high - 0.8f, -0.6f), new Vector3(e * (half - 0.62f), high - 0.8f, -0.9f), 0.05f);
        }
    }

    public static void Cliffs(ChalkLaid l)
    {
        for (int i = 0; i < 190; i++)
        {
            float a = 6.2832f * i / 190f;
            Vector2 way = new(Mathf.Sin(a), -Mathf.Cos(a)), p = new(320f, 380f);
            float lo = 100f, hi = 330f;
            for (int k = 0; k < 16; k++)
            {
                float mid = (lo + hi) * 0.5f;
                if (ChalkQuarterGround.Inland(p.x + way.x * mid, p.y + way.y * mid) > 0f) lo = mid;
                else hi = mid;
            }
            var at = p + way * (lo + 0.6f + 2.6f * U(i, 9091));
            if (at.y > 180f && at.x is > 236f and < 398f || at.y > 420f) continue;
            float size = 0.9f + 2.6f * U(i, 9092) * U(i, 9093);
            int salt = i;
            l.Piece("fallen chalk", new Vector3(at.x, -0.5f, at.y), 360f * U(i, 9094), r =>
            {
                for (int k = 0; k < 3; k++) r.Add(SolidShape.Box, k == 1 ? ChalkParts.OldLime : White, new Vector3(1.1f * size * (k - 1), 0.25f * size, 0.7f * size * (U(salt * 3 + k, 9095) - 0.5f)), new Vector3(1.1f, 0.8f + 0.5f * U(salt + k, 9096), 0.9f) * size * (1f - 0.2f * k), Quaternion.Euler(20f * U(salt + k, 9097), 90f * U(salt + k, 9098), 14f));
            });
        }
    }
}
