using System;
using System.Threading.Tasks;
using UnityEngine;
using static IslandPlantPalette;

// The castle island's sheet of leaf pictures (#1823), painted as the other islands' are. Most are puffs: a round, ragged cluster of many small shoots seen from outside a crown, which may be turned any way, so that a crown made of them is round and has no blades: black and red pine, the planted cherry in flower, the wild one paler with its bronze young leaves, one in bud, the two evergreen trees of the warm coast, the oak in fresh leaf, low scrub, azalea. The rest hang or stand: strands of weeping blossom, bamboo, tufts of grass, rice just planted, grass over a wall's edge, and two barks. Sixteen cells, four across, so ordered that those which stand alone (bark, grass, seedlings, what hangs over a wall) are the ones the leaf shader takes for such (_CutAloneFrom 6); CastlePlants says which plant is cut from which.
public static partial class IslandSprayPaint
{
    public const int CastleHigh = 4 * T;
    static readonly Color Plain = new(0.12f, 0.09f, 0.07f);

    public static Color[] CastleIsle()
    {
        var all = new Color[Wide * CastleHigh];
        var paints = new (Action<IslandSprayCanvas> paint, Color ground)[]
        {
            (p => Needles(p, PineDeep, PineLit, 27f, 190), PineDeep * 0.4f),
            (p => Needles(p, new Color(0.030f, 0.060f, 0.018f), new Color(0.135f, 0.185f, 0.060f), 33f, 150), PineDeep * 0.5f),
            (p => Blossom(p, 0), new Color(0.62f, 0.40f, 0.43f)),
            (Weeping, new Color(0.62f, 0.40f, 0.43f)),
            (p => Blossom(p, 1), new Color(0.60f, 0.47f, 0.43f)),
            (p => Blossom(p, 2), new Color(0.22f, 0.12f, 0.12f)),
            (p => Rosettes(p, new Color(0.012f, 0.032f, 0.010f), new Color(0.060f, 0.105f, 0.028f), new Color(0.16f, 0.20f, 0.07f), 25f, 8.6f, 210), new Color(0.02f, 0.045f, 0.014f)),
            (p => Rosettes(p, new Color(0.026f, 0.050f, 0.012f), new Color(0.088f, 0.138f, 0.036f), new Color(0.24f, 0.17f, 0.06f), 21f, 7.6f, 270), new Color(0.03f, 0.055f, 0.014f)),
            (p => Rosettes(p, new Color(0.050f, 0.075f, 0.016f), new Color(0.145f, 0.190f, 0.055f), new Color(0.29f, 0.27f, 0.10f), 29f, 8f, 160), new Color(0.05f, 0.08f, 0.02f)),
            (Bamboo, new Color(0.05f, 0.08f, 0.02f)),
            (Barks, Plain),
            (p => Blades(p, 78, 0.92f, 3.6f, new Color(0.050f, 0.080f, 0.020f), new Color(0.170f, 0.195f, 0.066f), 0.5f), new Color(0.06f, 0.09f, 0.026f)),
            (p => Rosettes(p, new Color(0.030f, 0.045f, 0.016f), new Color(0.120f, 0.135f, 0.050f), new Color(0.20f, 0.13f, 0.06f), 15f, 5f, 420), new Color(0.03f, 0.05f, 0.016f)),
            (Azalea, new Color(0.03f, 0.05f, 0.016f)),
            (p => Blades(p, 17, 0.9f, 5.6f, new Color(0.090f, 0.160f, 0.030f), new Color(0.240f, 0.340f, 0.080f), 0.32f), new Color(0.14f, 0.22f, 0.05f)),
            (Hanging, new Color(0.06f, 0.09f, 0.026f)),
        };
        Parallel.For(0, paints.Length, k =>
        {
            var p = new IslandSprayCanvas(182300 + k * 41, paints[k].ground);
            paints[k].paint(p);
            if (k is 2 or 3 or 4) Fuller(p, k == 4 ? new Color(0.90f, 0.80f, 0.77f) : new Color(0.93f, 0.66f, 0.71f));
            for (int y = 0; y < T; y++) Array.Copy(p.tile, y * T, all, (k / 4 * T + y) * Wide + k % 4 * T, T);
        });
        return all;
    }

    public static Color[][] CastleSheet() => Smaller(CastleIsle(), CastleHigh);

    static void Fuller(IslandSprayCanvas p, Color light)
    {
        for (int c = 0; c < p.tile.Length; c++)
        {
            var v = p.tile[c];
            float much = 0.55f * Mathf.Clamp01((v.r - 0.12f) * 6f);
            p.tile[c] = new Color(Mathf.Lerp(v.r, light.r, much), Mathf.Lerp(v.g, light.g, much), Mathf.Lerp(v.b, light.b, much), v.a);
        }
    }

    static Vector2 InPuff(IslandSprayCanvas p, int k, int many, float edge, out float outward, out float way)
    {
        way = k * 2.39996f + p.U(-0.2f, 0.2f);
        outward = Mathf.Sqrt((k + p.U()) / many);
        float ragged = 0.88f + 0.07f * Mathf.Sin(way * 3f + 1f) + 0.05f * Mathf.Sin(way * 7f + 2f);
        return new Vector2(0.5f, 0.5f) * T + IslandSprayCanvas.Way(way) * (outward * ragged * (0.5f * T - edge));
    }

    static bool Hollow(IslandSprayCanvas p, Vector2 at, float outward) => p.Rough(at.x / T * 11f, at.y / T * 11f, 71) > Mathf.Lerp(0.95f, 0.12f, outward * outward * outward);

    static int Shuffled(int k, int many) => (int)((long)k * 7919 % many);

    static void Needles(IslandSprayCanvas p, Color deep, Color light, float length, int many)
    {
        for (int turn = 0; turn < many; turn++)
        {
            var at = InPuff(p, Shuffled(turn, many), many, length * 1.15f, out float outward, out float way);
            if (Hollow(p, at, outward)) continue;
            float lit = Mathf.Clamp01(0.05f + 0.85f * turn / many) * p.U(0.75f, 1.1f);
            for (int i = 0; i < 24; i++)
            {
                float a = way + ((i + 0.5f) / 24f * 2f - 1f) * (outward > 0.7f ? 1.7f : 2.8f) + p.U(-0.12f, 0.12f), l = length * p.U(0.72f, 1.1f);
                p.Twig(at + IslandSprayCanvas.Way(a) * 3f, at + IslandSprayCanvas.Way(a) * l, 1.9f, 0.9f, Color.Lerp(deep * 0.75f, light, lit * p.U(0.7f, 1.2f)));
            }
            p.Dab(at, 2.4f, 3.6f, way, PineBarkTop * (0.3f + 0.4f * lit));
        }
    }

    static void Rosettes(IslandSprayCanvas p, Color deep, Color lit, Color fresh, float length, float half, int many)
    {
        for (int turn = 0; turn < many; turn++)
        {
            var at = InPuff(p, Shuffled(turn, many), many, length * 1.2f, out float outward, out float way);
            if (Hollow(p, at, outward)) continue;
            float high = turn / (float)many;
            bool young = turn > many / 2 && p.U() < 0.16f;
            int leaves = 6 + (int)(p.U() * 3f);
            float turned = p.U(0f, 6.28f);
            for (int i = 0; i < leaves; i++)
            {
                float a = turned + i * 2.39996f, l = length * p.U(0.72f, 1.15f) * (young ? 0.8f : 1f);
                var c = Color.Lerp(deep, lit, Mathf.Clamp01(high * 0.9f * p.U(0.55f, 1.3f) + 0.05f * i));
                if (young) c = Color.Lerp(c, fresh, 0.65f);
                p.Leaf(at + IslandSprayCanvas.Way(a) * 2f, a, l, half * p.U(0.82f, 1.12f), c, Color.Lerp(c, fresh, 0.4f), 0.8f, 0.2f);
            }
        }
    }

    static void Blossom(IslandSprayCanvas p, int which)
    {
        var bark = new Color(0.10f, 0.065f, 0.055f);
        for (int k = 0; k < 16; k++)
        {
            var from = new Vector2(p.U(0.38f, 0.62f), p.U(0.38f, 0.62f)) * T;
            float way = k * 0.3927f + p.U(-0.15f, 0.15f);
            var mid = from + IslandSprayCanvas.Way(way) * (T * 0.16f);
            var end = mid + IslandSprayCanvas.Way(way + p.U(-0.7f, 0.7f)) * (T * p.U(0.12f, 0.2f));
            p.Twig(from, mid, 3.4f, 2.4f, bark);
            p.Twig(mid, end, 2.4f, 1f, bark);
        }
        int many = which == 0 ? 1500 : which == 1 ? 1150 : 760;
        for (int turn = 0; turn < many; turn++)
        {
            float r = which == 2 ? p.U(4f, 7f) : p.U(7.5f, 10.5f);
            var o = InPuff(p, Shuffled(turn, many), many, 16f, out float outward, out float way);
            if (Hollow(p, o, outward * (which == 0 ? 0.92f : 1f))) continue;
            float lit = Mathf.Clamp01(0.15f + 0.85f * turn / many + p.U(-0.15f, 0.15f));
            if (which == 2) p.Dab(o, r * 0.55f, r, p.U(0f, 3.1f), Color.Lerp(new Color(0.36f, 0.09f, 0.13f), new Color(0.74f, 0.32f, 0.38f), lit));
            else if (which == 1 && turn % 9 == 4) p.Leaf(o, way + p.U(-0.8f, 0.8f), p.U(15f, 25f), p.U(4.5f, 7f), Color.Lerp(new Color(0.24f, 0.10f, 0.045f), new Color(0.33f, 0.24f, 0.07f), p.U()), new Color(0.42f, 0.2f, 0.1f));
            else p.Flower(o, r, 5, 0.42f, Petal(which, lit) * p.U(0.94f, 1.05f), new Color(0.66f, 0.28f, 0.33f), p.U(0.6f, 1f));
        }
    }

    static Color Petal(int which, float lit) => which == 0 ? Color.Lerp(new Color(0.80f, 0.47f, 0.53f), new Color(1f, 0.79f, 0.82f), lit) : Color.Lerp(new Color(0.76f, 0.62f, 0.60f), new Color(1f, 0.94f, 0.92f), lit);

    static void Weeping(IslandSprayCanvas p)
    {
        const int Strands = 15;
        for (int k = 0; k < Strands; k++)
        {
            float x = (k * 7 % Strands + 0.5f) / Strands, long_ = Mathf.Lerp(0.95f, 0.5f, Mathf.Abs(x - 0.5f) * 2f) * p.U(0.72f, 1f), swing = p.U(-0.05f, 0.05f);
            Vector2 At(float t) => new Vector2(Mathf.Lerp(0.5f, x, 0.35f + 0.55f * Mathf.Sqrt(t)) + swing * t * t, 0.97f - long_ * t) * T;
            for (int j = 0; j < 12; j++) p.Twig(At(j / 12f), At((j + 1) / 12f), 2.4f - 0.13f * j, 2.2f - 0.13f * j, new Color(0.13f, 0.075f, 0.06f));
            for (int j = 0; j < 74; j++)
            {
                float t = p.U(0.03f, 1f), lit = Mathf.Clamp01(0.3f + 0.5f * k / Strands + p.U(-0.2f, 0.3f));
                p.Flower(At(t) + new Vector2(p.U(-1f, 1f), p.U(-1f, 1f)) * Mathf.Lerp(15f, 7f, t), p.U(6.5f, 9f), 5, 0.42f, Petal(0, lit), new Color(0.66f, 0.28f, 0.33f), p.U(0.6f, 1f));
            }
        }
    }

    static void Bamboo(IslandSprayCanvas p)
    {
        const int Many = 120;
        for (int turn = 0; turn < Many; turn++)
        {
            var at = InPuff(p, Shuffled(turn, Many), Many, 44f, out float outward, out float way);
            if (Hollow(p, at, outward)) continue;
            for (int i = 0; i < 5; i++)
            {
                float a = -0.5f * Mathf.PI + (i - 2f) * 0.42f + p.U(-0.25f, 0.25f) + 0.5f * Mathf.Cos(way);
                p.Leaf(at, a, p.U(34f, 56f), p.U(4f, 6.2f), Color.Lerp(new Color(0.045f, 0.085f, 0.018f), new Color(0.185f, 0.245f, 0.070f), Mathf.Clamp01(0.9f * turn / Many + p.U(-0.12f, 0.2f))), new Color(0.26f, 0.29f, 0.12f), 0.6f, 0.05f);
            }
        }
    }

    static void Azalea(IslandSprayCanvas p)
    {
        Rosettes(p, new Color(0.030f, 0.050f, 0.014f), new Color(0.125f, 0.160f, 0.050f), new Color(0.20f, 0.19f, 0.07f), 13f, 5f, 460);
        for (int k = 0; k < 130; k++)
        {
            var at = InPuff(p, k, 130, 14f, out _, out _);
            if (p.Rough(at.x / T * 3f, at.y / T * 3f, 33) < 0.05f) continue;
            p.Flower(at, p.U(7f, 10f), 5, 0.5f, Color.Lerp(new Color(0.60f, 0.07f, 0.20f), new Color(0.90f, 0.22f, 0.40f), p.U()), new Color(0.55f, 0.08f, 0.16f), p.U(0.65f, 1f));
        }
    }

    static void Blades(IslandSprayCanvas p, int many, float high, float half, Color deep, Color light, float spread)
    {
        for (int k = 0; k < many; k++)
        {
            float t = k / (many - 1f), fan = Mathf.Sin(k * 2.39996f) * p.U(0.35f, 1f), run = T * high * Mathf.Lerp(1f, 0.5f, t) * p.U(0.72f, 1f) * (1f - 0.25f * fan * fan), way = 0.5f * Mathf.PI - fan * spread * 0.7f;
            var at = new Vector2(0.5f + fan * 0.16f, 0.015f) * T;
            var c = Color.Lerp(deep, light, Mathf.Clamp01(0.15f + 0.8f * t + p.U(-0.15f, 0.15f)));
            for (int j = 0; j < 9; j++)
            {
                float u = (j + 1f) / 9f;
                var next = at + IslandSprayCanvas.Way(way - fan * spread * 1.7f * u * u) * (run / 9f);
                if (next.x < 0.03f * T || next.x > 0.97f * T) break;
                p.Twig(at, next, Mathf.Max(0.8f, half * (1.05f - (j / 9f) * (j / 9f))), Mathf.Max(0.7f, half * (1.05f - u * u)), c * (0.7f + 0.45f * u));
                at = next;
            }
        }
    }

    static void Hanging(IslandSprayCanvas p)
    {
        for (int k = 0; k < 90; k++)
        {
            float x = p.U(0.06f, 0.94f), run = T * p.U(0.3f, 0.92f) * (0.6f + 0.4f * Mathf.Sin(x * 3.14f)), side = p.U(-0.5f, 0.5f);
            var at = new Vector2(x, 0.98f) * T;
            var c = Color.Lerp(new Color(0.045f, 0.075f, 0.020f), new Color(0.180f, 0.190f, 0.070f), k / 90f * p.U(0.7f, 1.2f));
            for (int j = 0; j < 8; j++)
            {
                float u = (j + 1f) / 8f;
                var next = at + new Vector2(side * (1f - u) * 0.8f, -0.35f - u).normalized * (run / 8f);
                if (next.x < 0.03f * T || next.x > 0.97f * T) break;
                p.Twig(at, next, 3.1f - 2.2f * (j / 8f), 3.1f - 2.2f * u, c);
                at = next;
            }
        }
    }

    static void Barks(IslandSprayCanvas p)
    {
        SmoothBark(p, new Color(0.11f, 0.080f, 0.068f), new Color(0.27f, 0.205f, 0.175f), new Color(0.12f, 0.15f, 0.06f), 0f, 0.48f);
        RiftBark(p, new Color(0.055f, 0.036f, 0.028f), new Color(0.25f, 0.15f, 0.105f), new Color(0.12f, 0.12f, 0.08f), 0.52f, 1f);
        for (int y = 0; y < T; y++)
            for (int x = (int)(0.48f * T); x < 0.52f * T; x++) p.tile[y * T + x] = Plain;
    }
}
