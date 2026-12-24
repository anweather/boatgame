using System.Collections.Generic;
using UnityEngine;
using static BoneParts;

// The bone town's hump, two whale ribs leaning together: the line of a rib, a pair on their vertebrae, kelp laid over it in ragged courses and tied down, and its end closed by baleen plates over a rye mat.
public static class BoneHumps
{
    public const string Dyed = Rye + KitMesh.Fine;
    public const float KelpThick = 0.09f, FootHigh = 0.34f;

    public static List<Vector3> RibLine(float mid, float z, BoneHump h, int side, float foot, float past, float lean = 0f, int steps = 7, float topAt = 1f)
    {
        var line = new List<Vector3>();
        float a0 = 0f;
        while (h.At(a0).y < foot && a0 < 0.4f) a0 += 0.01f;
        for (int i = 0; i <= steps; i++)
        {
            float t = Mathf.Lerp(a0, topAt, i / (float)steps);
            var p = h.At(t);
            line.Add(new Vector3(mid + side * p.x, p.y, z + lean * t));
        }
        if (past <= 0f) return line;
        var last = line[line.Count - 1];
        var way = (last - line[line.Count - 2]).normalized;
        for (int i = 1; i <= 2; i++)
        {
            way = (way + Vector3.up * 0.42f).normalized;
            last += way * (past * 0.5f);
            line.Add(last);
        }
        return line;
    }

    public static void Pair(KitRecipe r, float mid, float z, BoneHump h, float thick, float past, int seed, string look = Rib, string foot = Vertebra, float footHigh = FootHigh, int steps = 7)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            float wide = thick * 3.6f;
            if (footHigh > 0f) Drum(r, foot, new Vector3(mid + side * h.half, -Sunk, z), wide, footHigh + Sunk, 360f * U(seed, side + 3, 7101), true);
            float own = past <= 0f ? 0f : past * (0.75f + 0.5f * U(seed, side + 5, 7103));
            Along(r, look, RibLine(mid, z + side * thick * 0.45f, h, side, footHigh * 0.8f, own, 0f, steps), thick, thick * 0.42f);
        }
    }

    public static string KelpOf(int seed, int k, Standing s)
    {
        float u = U(seed, k, 7111), old = s == Standing.Low ? 0.3f : s == Standing.High ? 0.04f : 0.1f;
        return u < old ? OldKelp : u > (s == Standing.Low ? 0.85f : 0.62f) ? NewKelp : Kelp;
    }

    public static void Roof(KitRecipe r, float mid, float z0, float z1, BoneHump under, int seed, Standing standing, float from = 0f, BoneGap? gap = null, bool corded = true, int courses = 0)
    {
        var h = under.Grown(0.1f);
        r.Begin(KitPart.ShingleRoof, Kelp);
        float run = 0f;
        for (int i = 0; i < 12; i++) run += Vector2.Distance(h.At(i / 12f), h.At((i + 1) / 12f));
        int n = courses > 0 ? courses : Mathf.Max(4, Mathf.RoundToInt(run * (1f - from) / 0.72f)), k = 0;
        for (int side = -1; side <= 1; side += 2)
            for (int c = 0; c < n; c++)
            {
                float t0 = Mathf.Lerp(from, 1f, c / (float)n), t1 = Mathf.Lerp(from, 1f, (c + 1f) / n);
                Vector2 a = h.At(t0), b = h.At(t1), d = b - a;
                float length = d.magnitude, turn = Mathf.Atan2(d.y, side * d.x) * Mathf.Rad2Deg;
                bool cut = gap is { } hole && hole.side == side && (a.y + b.y) * 0.5f < hole.high;
                var lit = Quaternion.Euler(0f, 0f, turn);
                var up = lit * Vector3.up * -side;
                void Sheet(float s0, float s1)
                {
                    if (s1 - s0 < 0.05f) return;
                    r.Begin(KitPart.ShingleRoof, Kelp);
                    float over = c == n - 1 ? 0.1f : 0.06f;
                    r.near.Add(new KitSolid(SolidShape.Box, NewKelp, r.parts.Count - 1, new Vector3(mid + side * (a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f - (c == 0 && from <= 0f ? 0.05f : 0f), (s0 + s1) * 0.5f), new Vector3(length + over, KelpThick, s1 - s0), lit, 0));
                }
                if (cut)
                {
                    Sheet(z0, gap.Value.from);
                    Sheet(gap.Value.to, z1);
                }
                else Sheet(z0, z1);
                for (float z = z0 - 0.04f; z < z1; k++)
                {
                    float wide = 0.13f + 0.24f * U(seed, k, 7113), end = Mathf.Min(z + wide, z1 + 0.06f), at = (z + end) * 0.5f;
                    if (z1 - end < 0.15f) end = z1 + 0.04f + 0.08f * U(seed, k, 7115);
                    bool out_ = cut && end > gap.Value.from && z < gap.Value.to;
                    if (!out_)
                    {
                        float hang = c == 0 && from <= 0f ? 0.02f : 0.1f + 0.62f * U(seed, k, 7117) * U(seed, k, 7118), kick = 2f + 5f * U(seed, k, 7119), l = length + hang;
                        var along = lit * Vector3.right;
                        var centre = new Vector3(mid + side * (a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f, at) - along * (hang * 0.5f) + up * (KelpThick * 0.5f + 0.02f + 0.05f * U(seed, k, 7121));
                        r.near.Add(new KitSolid(SolidShape.Box, KelpOf(seed, k, standing), r.parts.Count - 1, centre, new Vector3(l, 0.045f, end - z + 0.02f), Quaternion.Euler(0f, 0f, turn + side * kick) * Quaternion.Euler(0f, 7f * KitNoise.Hash(seed, k, 7122), 0f), 0));
                    }
                    if (!out_ && U(seed, k, 7124) < 0.22f && c > 0)
                    {
                        float l = length * (1.2f + 0.9f * U(seed, k, 7126));
                        var along = lit * Vector3.right;
                        r.near.Add(new KitSolid(SolidShape.Box, U(seed, k, 7128) < 0.5f ? Kelp : OldRye, r.parts.Count - 1, new Vector3(mid + side * (a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f, z + 0.1f) - along * (l * 0.25f) + up * (KelpThick * 0.5f + 0.11f), new Vector3(l, 0.03f, 0.05f), Quaternion.Euler(0f, 0f, turn + side * 3f) * Quaternion.Euler(0f, 16f * KitNoise.Hash(seed, k, 7130), 0f), 0));
                    }
                    z = end;
                }
            }
        for (float z = z0; z < z1; k++)
        {
            float wide = 0.5f + 0.4f * U(seed, k, 7123), end = Mathf.Min(z1 + 0.05f, z + wide);
            r.Add(SolidShape.Box, KelpOf(seed, k, standing), new Vector3(mid, h.rise + 0.03f + 0.05f * U(seed, k, 7125), (z + end) * 0.5f), new Vector3(0.5f + 0.2f * U(seed, k, 7127), 0.13f, end - z + 0.05f), Quaternion.Euler(6f * (U(seed, k, 7129) - 0.5f), 0f, 10f * (U(seed, k, 7131) - 0.5f)));
            z = end;
        }
        if (!corded) return;
        int cords = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 1.7f));
        var over_ = h.Grown(0.21f);
        for (int i = 0; i < cords; i++)
        {
            float z = Mathf.Lerp(z0, z1, (i + 0.5f) / cords) + 0.25f * (U(seed, i, 7133) - 0.5f);
            for (int side = -1; side <= 1; side += 2)
            {
                if (gap is { } hole && hole.side == side && z > hole.from - 0.2f && z < hole.to + 0.2f) continue;
                float low = Mathf.Lerp(from + 0.12f, from + 0.27f, U(seed, i * 2 + side, 7135));
                for (int s = 0; s < 4; s++)
                {
                    Vector2 p = over_.At(Mathf.Lerp(low, 1f, s / 4f)), q = over_.At(Mathf.Lerp(low, 1f, (s + 1f) / 4f));
                    Cord(r, new Vector3(mid + side * p.x, p.y, z), new Vector3(mid + side * q.x, q.y, z), 0.035f);
                }
                var hung = over_.At(low);
                EndOn(r, U(seed, i, 7137) < 0.4f ? OldBone : Vertebra, new Vector3(mid + side * (hung.x + 0.06f), hung.y - 0.1f, z), 0.26f + 0.08f * U(seed, i + side, 7139), 0.2f, Quaternion.Euler(0f, 90f, 0f));
            }
        }
    }

    public static void Screen(KitRecipe r, float mid, float z, BoneHump inner, int outward, int seed, Standing standing, float door = float.NaN, float doorWide = DoorWide, float doorHigh = DoorHigh, float hatch = float.NaN, float foot = 0f, bool swags = false)
    {
        string plate = standing == Standing.Low ? OldBaleen : standing == Standing.High ? Baleen + KitMesh.Fine : Baleen, mat = standing == Standing.High ? Dyed : standing == Standing.Low ? OldRye : Rye;
        r.Begin(KitPart.Screen, Baleen);
        float half = inner.half, clear = doorWide * 0.5f + 0.09f;
        int k = 0;
        for (float x = -half; x < half - 0.03f; k++)
        {
            float wide = 0.15f + 0.09f * U(seed, k, 7141), end = Mathf.Min(half, x + wide), a = mid + x, b = mid + end;
            float top = Mathf.Min(inner.HighAt(x), inner.HighAt(end)) - 0.02f - 0.1f * U(seed, k, 7143) - (k % 2) * 0.05f, proud = 0.03f * (k % 2), y = foot;
            void Plate(float y0, float y1)
            {
                if (y1 - y0 > 0.06f) r.Box(U(seed, k, 7145) < 0.18f ? OldBaleen : plate, new Vector3(a + 0.006f, y0, z + outward * proud - 0.025f), new Vector3(b - 0.006f, y1, z + outward * proud + 0.025f));
            }
            bool atDoor = !float.IsNaN(door) && b > door - clear && a < door + clear;
            if (atDoor && a < door - clear - 0.05f) { b = door - clear; Plate(y, top); }
            else if (atDoor && b > door + clear + 0.05f) { a = door + clear; Plate(y, top); }
            else if (atDoor)
            {
                float over = doorHigh + 0.12f;
                if (float.IsNaN(hatch) || top < hatch) Plate(over, top);
                else
                {
                    Plate(over, hatch);
                    Plate(hatch + 1.2f, top);
                }
            }
            else Plate(y, top);
            x = end;
        }
        r.Begin(KitPart.Panel, mat);
        const int strips = 14;
        for (int i = 0; i < strips; i++)
        {
            float x0 = -half + 2f * half * i / strips, x1 = x0 + 2f * half / strips, top = Mathf.Min(inner.HighAt(x0 * 0.97f), inner.HighAt(x1 * 0.97f)) + 0.03f, a = mid + x0, b = mid + x1, m = z - outward * 0.07f;
            if (top < 0.1f) continue;
            void Mat(float p, float q, float y0, float y1)
            {
                if (q - p > 0.01f && y1 - y0 > 0.03f) r.Box(mat, new Vector3(p, y0, m - 0.015f), new Vector3(q, y1, m + 0.015f));
            }
            if (float.IsNaN(door) || b <= door - clear || a >= door + clear) Mat(a, b, foot, top);
            else
            {
                Mat(a, Mathf.Min(b, door - clear), foot, top);
                Mat(Mathf.Max(a, door + clear), b, foot, top);
                Mat(Mathf.Max(a, door - clear), Mathf.Min(b, door + clear), doorHigh + 0.1f, top);
            }
        }
        float rail = foot + 1.02f, reach = inner.HalfAt(rail) - 0.06f, lie = z + outward * 0.08f;
        MiddleRail(r, mid, door, clear, rail, reach, lie);
        if (inner.rise > 3.9f && float.IsNaN(hatch))
        {
            float high = inner.rise * 0.66f, w = inner.HalfAt(high) - 0.05f;
            Bowed(r, Rib, new Vector3(mid - w, high, lie), new Vector3(mid + w, high, lie), Vector3.up * 0.1f, 0.055f, 0.04f, 2, KitPart.Beam);
        }
        Hatch(r, mid, z, outward, hatch, lie);
        if (!swags) return;
        for (int i = 0; i < 5; i++)
        {
            float x = mid + (i - 2) * 0.22f, y = inner.HighAt(0f) - 0.5f - Mathf.Abs(i - 2) * 0.12f;
            Slab(r, Dyed, new Vector3(x, y - 0.2f, z + outward * 0.12f), new Vector3(0.17f, 0.4f + 0.12f * U(seed, i, 7147), 0.02f), Quaternion.identity);
        }
    }

    static void MiddleRail(KitRecipe r, float mid, float door, float clear, float rail, float reach, float lie)
    {
        if (reach > 0.2f)
        {
            if (float.IsNaN(door)) Bowed(r, Rib, new Vector3(mid - reach, rail, lie), new Vector3(mid + reach, rail + 0.05f, lie), Vector3.up * 0.05f, 0.05f, 0.035f, 2, KitPart.Beam);
            else
            {
                if (door - clear - (mid - reach) > 0.2f) Bowed(r, Rib, new Vector3(mid - reach, rail, lie), new Vector3(door - clear, rail + 0.03f, lie), Vector3.zero, 0.05f, 0.04f, 1, KitPart.Beam);
                if (mid + reach - door - clear > 0.2f) Bowed(r, Rib, new Vector3(mid + reach, rail, lie), new Vector3(door + clear, rail + 0.03f, lie), Vector3.zero, 0.05f, 0.04f, 1, KitPart.Beam);
            }
        }
    }

    static void Hatch(KitRecipe r, float mid, float z, int outward, float hatch, float lie)
    {
        if (!float.IsNaN(hatch))
        {
            Slab(r, CityLooks.WornPlank, new Vector3(mid, hatch + 0.58f, z + outward * 0.02f), new Vector3(0.8f, 1.05f, 0.05f), Quaternion.identity);
            foreach (float s in new[] { -1f, 1f }) Bowed(r, Rib, new Vector3(mid + s * 0.46f, hatch - 0.05f, lie), new Vector3(mid + s * 0.4f, hatch + 1.28f, lie), Vector3.right * s * 0.04f, 0.05f, 0.035f, 2);
            Bowed(r, Rib, new Vector3(mid - 0.62f, hatch - 0.03f, lie), new Vector3(mid + 0.62f, hatch, lie), Vector3.zero, 0.055f, 0.05f, 1, KitPart.Beam);
        }
    }
}
