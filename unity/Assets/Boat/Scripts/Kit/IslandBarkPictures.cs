using System;
using UnityEngine;
using static IslandPlantPalette;

// The bark on the other islands' leaf sheets (#1709, IslandSprayPaint): strips that meet themselves round a trunk and are laid mirrored up it: the shore pine's plates with dark cracks between, the birch's white with its dark scars, a jungle tree's smooth grey with moss and lichen, a tree fern's fibres, the deep rifts of an oak and of a thorn.
public static partial class IslandSprayPaint
{
    static float Hash(int x, int y, int salt) => 0.5f + 0.5f * KitNoise.Hash(x, y, salt);

    static (float edge, float own) Plates(float u, float v, int across, int up, int salt)
    {
        float x = u * across, y = v * up, first = 9f, second = 9f, own = 0f;
        int i0 = Mathf.FloorToInt(x), j0 = Mathf.FloorToInt(y);
        for (int j = j0 - 1; j <= j0 + 1; j++)
            for (int i = i0 - 1; i <= i0 + 1; i++)
            {
                int w = (i % across + across) % across;
                float dx = i + 0.15f + 0.7f * Hash(w, j, salt) - x, dy = j + 0.15f + 0.7f * Hash(w, j, salt + 1) - y, d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d < first) (second, first, own) = (first, d, Hash(w, j, salt + 2));
                else if (d < second) second = d;
            }
        return (second - first, own);
    }

    static float Round(float u, float v, float across, float up, int salt)
    {
        float a = KitNoise.Noise(u * across, v * up, salt), b = KitNoise.Noise((u - 1f) * across, v * up, salt);
        return Mathf.Lerp(a, b, u);
    }

    static Func<float, float, Color> Strip(float from, float to, Func<float, float, Color> colour) => (x, y) => colour(Mathf.Clamp01((x - from) / (to - from)), y);

    static void PineBark(IslandSprayCanvas p)
    {
        p.Bark(0f, 0.51f, Strip(0f, 0.5f, (u, v) =>
        {
            float w = 0.035f * Round(u, v, 9f, 7f, 41), wv = 0.03f * Round(u, v, 7f, 11f, 42);
            var (edge, own) = Plates(Mathf.Repeat(u + w, 1f), v + wv, 9, 3, 43);
            var (flake, tone) = Plates(Mathf.Repeat(u - w, 1f), v - wv, 25, 19, 47);
            float crack = Mathf.Clamp01(edge * (5f + 5f * Round(u, v, 13f, 10f, 49))), scale = Mathf.Clamp01(flake * 5f), rise = Mathf.Clamp01(edge * 2.4f);
            var plate = Color.Lerp(Color.Lerp(PineBarkLow * 0.8f, PineBarkTop, 0.12f + 0.45f * own), Color.Lerp(PineBarkTop, BirchBark, 0.22f), 0.45f * tone * rise);
            var c = Color.Lerp(plate * 0.78f, plate, scale) * (0.78f + 0.3f * rise + 0.1f * Round(u, v, 60f, 60f, 48));
            return Color.Lerp(PineBarkLow * 0.5f, c, crack);
        }));
        p.Bark(0.51f, 0.77f, Strip(0.52f, 0.76f, (u, v) =>
        {
            float line = 0f;
            for (int k = 0; k < 26; k++)
            {
                float at = Hash(k, 3, 61), y = Hash(k, 5, 61), half = 0.05f + 0.16f * Hash(k, 7, 61), du = Mathf.Abs(Mathf.Repeat(u - at + 0.5f, 1f) - 0.5f), thick = 0.0035f + 0.009f * Hash(k, 9, 61) * Hash(k, 11, 61);
                line = Mathf.Max(line, Mathf.Clamp01(1.4f - Mathf.Abs(v - y - 0.004f * Mathf.Sin(du * 40f)) / thick) * Mathf.Clamp01((half - du) * 30f));
            }
            float patch = Mathf.Clamp01(Round(u, v, 5f, 4f, 62) * 3f - 1.5f);
            var c = Color.Lerp(BirchBark, BirchTwig, 0.12f + 0.12f * Round(u, v, 7f, 30f, 63) + 0.08f * Round(u, v, 40f, 40f, 64));
            return Color.Lerp(c, BirchScar * 0.6f, Mathf.Max(line * 0.92f, patch * 0.9f));
        }));
    }

    static void SmoothBark(IslandSprayCanvas p, Color low, Color high, Color moss, float from, float to)
    {
        p.Bark(from, to + 0.015f, Strip(from, to, (u, v) =>
        {
            float broad = Round(u, v, 5f, 4f, 71), fine = Round(u, v, 26f, 60f, 72), ring = Mathf.Clamp01(Mathf.Sin((v + 0.02f * broad) * 88f) * 4f - 3.2f) * (0.09f + 0.08f * fine), lichen = Mathf.Clamp01(Round(u, v, 8f, 9f, 73) * 5f - 2f), green = Mathf.Clamp01(Round(u, v, 4f, 5f, 74) * 2.4f - 0.35f);
            var c = Color.Lerp(low, high, 0.55f + 0.4f * broad) * (0.94f + 0.12f * fine - ring);
            c = Color.Lerp(c, Color.Lerp(high, BirchBark, 0.35f), lichen * 0.45f);
            return Color.Lerp(c, moss * (0.7f + 0.3f * fine), green * 0.6f);
        }));
    }

    static void Fibres(IslandSprayCanvas p, float from, float to)
    {
        p.Bark(from - 0.01f, to, Strip(from, to, (u, v) =>
        {
            var (edge, own) = Plates(u, v, 7, 9, 81);
            float hair = Round(u + 0.03f * Mathf.Sin(v * 40f), v, 46f, 9f, 82), scar = Mathf.Clamp01(edge * 3f);
            return Color.Lerp(FernTrunk * 0.3f, Color.Lerp(FernTrunk, FernRust, 0.35f * own + 0.2f * hair) * (0.85f + 0.4f * hair), 0.25f + 0.75f * scar);
        }));
    }

    static void RiftBark(IslandSprayCanvas p, Color deep, Color high, Color moss, float from, float to)
    {
        p.Bark(from == 0f ? 0f : from - 0.01f, from == 0f ? to + 0.01f : to, Strip(from, to, (u, v) =>
        {
            float bend = 0.07f * Round(u, v, 4f, 5f, 91) + 0.025f * Round(u, v, 9f, 14f, 92);
            var (edge, own) = Plates(Mathf.Repeat(u + bend, 1f), v, 11, 4, 93);
            float ridge = Mathf.Clamp01(edge * 3.4f), fine = Round(u, v, 60f, 24f, 94), green = Mathf.Clamp01(Round(u, v, 4f, 4f, 95) * 2.4f - 0.7f);
            var c = Color.Lerp(deep, Color.Lerp(high * 0.75f, high, own), Mathf.Pow(ridge, 0.7f)) * (0.92f + 0.16f * fine);
            return Color.Lerp(c, moss * (0.5f + 0.5f * ridge), green * 0.5f * ridge);
        }));
    }
}
