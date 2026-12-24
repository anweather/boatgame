using System;
using UnityEngine;

// The tundra ground's stream valley (TundraGround): its terrace and banks, its floor, its bars.
public static partial class TundraGround
{
    public static float HalfAt(float s) => 24f + 6f * Mathf.Sin(s / 71f + 0.4f) + 3.5f * Mathf.Sin(s / 29f + 1.9f);

    public static float TerraceWide(float s)
    {
        var (from, to, wide) = TerraceStretch;
        s -= streamZero;
        float ramp = Ease(Mathf.Clamp01((s - from) / 70f)) * Ease(Mathf.Clamp01((to - s) / 90f));
        return ramp * (wide + 7f * TestGround.Noise(s / 37f, 0.5f, 901) + 3f * TestGround.Noise(s / 11f, 0.5f, 902));
    }

    static void Valley(float x, float z, (float from, float s, float u) river, float wide, float bankOut, float relief, float boilRise, ref TundraPlace p)
    {
        float a = Mathf.Abs(river.u), s = river.s, floorLevel = Floor(s);
        float tundra = p.ground;
        float floorHere = FloorAt(x, z, s, river.u, p.edge);
        float edgeFloor = floorLevel + BarTop + 0.15f;
        if (a < p.edge)
        {
            p.zone = TundraZone.Floor;
            p.ground = floorHere;
            p.water = floorLevel + WaterOver;
            p.trough = 0f;
            p.boil = 0f;
            p.pooled = false;
            return;
        }
        if (river.u > 0f)
        {
            float terraceLevel = Mathf.Min(floorLevel + 0.95f + 0.012f * (a - bankOut) + 0.06f * TestGround.Noise(x / 9f, z / 9f, 911) + 0.3f * relief + 0.5f * boilRise, tundra - 0.25f);
            float upperOut = bankOut + wide;
            float scarp = 3.2f + 1.3f * TestGround.Noise(s / 10f, 2f, 912);
            float h;
            if (a < bankOut) h = Mathf.Lerp(edgeFloor, terraceLevel, Bank((a - p.edge) / (bankOut - p.edge)));
            else if (a < upperOut) h = terraceLevel;
            else if (a < upperOut + scarp) h = Mathf.Lerp(terraceLevel, tundra, Bank((a - upperOut) / scarp));
            else h = tundra;
            if (a < upperOut + scarp)
            {
                p.zone = a < bankOut || a >= upperOut ? TundraZone.Bank : TundraZone.Terrace;
                p.ground = Mathf.Min(h, tundra);
                p.pooled = false;
                p.water = p.bead > 0f ? Mathf.Min(p.water, p.ground + 0.06f) : float.NegativeInfinity;
                if (a < bankOut) p.water = Mathf.Max(p.water, floorLevel + WaterOver);
            }
            return;
        }
        float slumpAt = Slump.at + streamZero;
        float bite = Slump.bite * Mathf.Exp(-Sq((s - slumpAt) / Slump.reach)) * Mathf.Clamp01(1f + 0.3f * TestGround.Noise(x / 5f, z / 5f, 921));
        float headOut = bankOut + bite;
        float slumpEnd = Mathf.Lerp(edgeFloor, tundra - 1.1f, Ease(Mathf.Clamp01(bite / Slump.bite)));
        float g;
        if (a < p.edge + 0.01f + bite && bite > 0.5f)
        {
            float t = (a - p.edge) / Mathf.Max(0.5f, bite);
            g = Mathf.Lerp(edgeFloor, slumpEnd, t) + 0.25f * TestGround.Noise(x / 3f, z / 3f, 922) * t;
            p.slump = Ease(Mathf.Clamp01(bite / 3f));
        }
        else if (a < headOut) g = Mathf.Lerp(bite > 0.5f ? slumpEnd : edgeFloor, tundra, Bank((a - p.edge - bite) / (bankOut - p.edge)));
        else g = tundra;
        if (a < headOut)
        {
            p.zone = TundraZone.Bank;
            p.ground = Mathf.Min(g, tundra);
            p.pooled = false;
            p.water = p.bead > 0f ? Mathf.Min(p.water, p.ground + 0.06f) : float.NegativeInfinity;
            if (a < p.edge + 1.5f) p.water = Mathf.Max(p.water, floorLevel + WaterOver);
        }
    }

    public static float FloorAt(float x, float z, float s, float u, float edge)
    {
        float water = Floor(s) + WaterOver;
        float inside = BarAt(s, u, out float top);
        float rough = 0.035f * TestGround.Noise(x / 0.9f, z / 0.9f, 933) + 0.03f * TestGround.Noise(s / 2.5f, u / 1.1f, 934);
        float g;
        if (inside > 0f)
        {
            float ramp = 1.2f + 1.6f * (0.5f + 0.5f * TestGround.Noise(s / 11f, u / 5f, 935));
            g = water + top * Bank(inside / ramp) + 0.07f * TestGround.Noise(s / 9f, u / 4f, 931) * Ease(Mathf.Clamp01(inside / ramp));
        }
        else
        {
            float deepest = 0.45f + 0.35f * (0.5f + 0.5f * TestGround.Noise(s / 50f, 1f, 936));
            g = water - Mathf.Min(deepest, 0.06f + 0.22f * -inside);
        }
        float beyond = Mathf.Abs(u) - edge * (0.8f + 0.06f * TestGround.Noise(s / 17f, u > 0f ? 1f : 2f, 937));
        if (beyond > -1.5f) g = Mathf.Max(g, water + (0.22f + 0.2f * Ease(Mathf.Clamp01(beyond / (0.2f * edge)))) * Bank((beyond + 1.5f) / 2.5f));
        for (int k = 0; k < Channels.Length; k++)
        {
            var (wave, wave2, phase, wideAt, deepAt) = Channels[k];
            float centre = HalfAt(s) * (0.62f * Mathf.Sin(s / wave + phase) + 0.18f * Mathf.Sin(s / wave2 + 2f * phase)) + 0.8f * TestGround.Noise(s / 13f, k + 0.25f, 945);
            float live = k == 0 ? 1f : Mathf.Clamp01(0.3f + 1.6f * TestGround.Noise(s / 80f, k, 942));
            float w = wideAt * (0.7f + 0.3f * (0.5f + 0.5f * TestGround.Noise(s / 40f, k, 943))) * (0.4f + 0.6f * live) * (1f + 0.15f * TestGround.Noise(s / 7f, k + 0.5f, 944));
            float dd = Mathf.Abs(u - centre);
            if (dd >= w || live <= 0f) continue;
            float t = dd / w;
            float through = 1f - Ease(Mathf.Clamp01((inside - 1.5f) / 3f));
            float cut = water - 0.05f - deepAt * live * (1f - t * t);
            g = Mathf.Min(g, Mathf.Lerp(g, cut, through));
        }
        return g + rough * Mathf.Clamp01(Mathf.Abs(g - water) / 0.15f);
    }

    public const float BarRow = 32f;

    public static float BarAt(float s, float u, out float top)
    {
        top = 0f;
        float best = -1e6f;
        int k0 = Mathf.FloorToInt(s / BarRow);
        Span<float> weights = stackalloc float[9];
        for (int k = k0 - 3; k <= k0 + 3; k++)
        {
            float rowAt = (k + 0.5f + 0.4f * TestGround.Hash(k, 1, 961)) * BarRow;
            float half = HalfAt(rowAt) * 0.9f;
            int bars = 1 + Mathf.Min(3, (int)((0.5f + 0.5f * TestGround.Hash(k, 2, 962)) * 4f));
            int main = Mathf.Min(bars, (int)((0.5f + 0.5f * TestGround.Hash(k, 3, 962)) * (bars + 1)));
            float total = 0f;
            for (int i = 0; i <= 2 * bars; i++)
            {
                float v = 0.5f + 0.5f * TestGround.Hash(k, 10 + i, 963);
                weights[i] = i % 2 == 0 ? (i / 2 == main ? 1.3f + 1.3f * v : 0.3f + 0.7f * v) : 1.2f + 1.6f * v;
                if (i % 2 == 0 && (i == 0 || i == 2 * bars)) weights[i] *= 0.5f;
                total += weights[i];
            }
            float from = -half;
            for (int i = 0; i <= 2 * bars; i++)
            {
                float wide = weights[i] / total * 2f * half;
                if (i % 2 == 1)
                {
                    int b = i / 2;
                    float v = 0.5f + 0.5f * TestGround.Hash(k, 30 + b, 964);
                    float length = Mathf.Clamp(wide * (2.4f + 2.2f * v), 14f, 95f);
                    float at = rowAt + 0.35f * BarRow * TestGround.Hash(k, 40 + b, 964);
                    float a = (s - at) / (length * 0.5f);
                    float skew = 0.22f * TestGround.Hash(k, 90 + b, 964);
                    float middle = from + wide * 0.5f + 0.18f * wide * a * a * TestGround.Hash(k, 50 + b, 964) + skew * a * length * 0.5f;
                    float du = Mathf.Abs(u - middle);
                    float inside;
                    if (a > -1f && a < 1f)
                    {
                        float head = 0.3f + 0.3f * (0.5f + 0.5f * TestGround.Hash(k, 70 + b, 964)), tail = 0.9f + 0.9f * (0.5f + 0.5f * TestGround.Hash(k, 80 + b, 964));
                        float most = (tail - head) / (tail + head);
                        float shape = Mathf.Pow(1f - a, head) * Mathf.Pow(1f + a, tail) / (Mathf.Pow(1f - most, head) * Mathf.Pow(1f + most, tail));
                        inside = 0.5f * wide * shape - du;
                    }
                    else inside = -((Mathf.Abs(a) - 1f) * length * 0.5f + Mathf.Max(0f, du - 0.2f * wide));
                    if (a < 0f) inside -= 2.5f * Ease(Mathf.Clamp01(-a / 0.8f)) * Ease(Mathf.Clamp01(1f - 2f * inside / wide));
                    inside += 0.9f * TestGround.Noise(s / 7f, u / 3f, 965 + b);
                    if (inside > best)
                    {
                        best = inside;
                        float high = 0.32f + 0.4f * Mathf.Clamp01((wide - 5f) / 12f) + 0.14f * (0.5f + 0.5f * TestGround.Hash(k, 60 + b, 964));
                        top = high * (0.75f + 0.25f * Mathf.Clamp01((a + 1f) * 0.5f));
                    }
                }
                from += wide;
            }
        }
        return best;
    }
}
