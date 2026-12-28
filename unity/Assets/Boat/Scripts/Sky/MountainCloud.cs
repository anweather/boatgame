using System;
using UnityEngine;

// A mountain that stands higher than the clouds' floor, as the sky sees it, and the clouds of its own that it wears by the weather there: the belt on its slopes (damp air driven up them: a flat sheet, wider when it is damper, torn away to the lee), a cap on its top in a strong damp wind, the banner from it in a strong dry one, and the rain that begins under the belt.
// Of fits the plain round shape the shaders know it by (RoundAt: how far out its slope is at a height) to the ground it is given. The numbers go to Shaders/MountainCloud.hlsl; CloudsBeforeLand.cs says when they are drawn at all.
public sealed class MountainCloud
{
    public const float BeltOver = 340f, WatersOver = 1300f, BeltLee = 3300f, HoldsOver = 650f;
    public const float BannerFrom = 8f, BannerFull = 13f, CapFrom = 10f, CapFull = 13f, DampReach = 1.5f, DampLeast = 0.2f, DampFull = 0.5f, StillBelt = 0.6f, BeltWind = 6f, RainFrom = 0.55f, RainFull = 0.85f, StormFrom = 0.35f, StormGone = 0.7f;
    public const float SightInside = 34f, CloudThickness = 0.03f;
    public const int GroundTexels = 192, Bearings = 48;
    public const float GroundSpan = 6400f;

    public readonly Vector2 at;
    public readonly float summit, shore, bend;
    public readonly Func<Vector2, float> ground;

    MountainCloud(Vector2 at, float summit, float shore, float bend, Func<Vector2, float> ground)
    {
        this.at = at;
        this.summit = summit;
        this.shore = shore;
        this.bend = bend;
        this.ground = ground;
    }

    public static MountainCloud Of(Vector2 at, float reach, Func<Vector2, float> ground)
    {
        const float step = 25f;
        int rings = Mathf.CeilToInt(reach / step);
        var mean = new float[rings];
        float summit = 0f;
        for (int r = 0; r < rings; r++)
        {
            float sum = 0f;
            for (int b = 0; b < Bearings; b++)
            {
                float a = 2f * Mathf.PI * b / Bearings, h = ground(new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (r * step));
                sum += Mathf.Max(h, 0f);
                summit = Mathf.Max(summit, h);
            }
            mean[r] = sum / Bearings;
        }
        float RadiusOf(float height)
        {
            for (int r = rings - 1; r > 0; r--) if (mean[r - 1] >= height) return Mathf.Lerp(r - 1, r, Mathf.InverseLerp(mean[r - 1], mean[r], height)) * step;
            return 0f;
        }
        float bestShore = reach, bestBend = 1f, best = float.MaxValue;
        for (int s = 0; s <= 20; s++)
            for (int k = 0; k <= 28; k++)
            {
                float shore = reach * Mathf.Lerp(0.6f, 1.1f, s / 20f), bend = 0.3f + 0.05f * k, off = 0f;
                for (int h = 0; h <= 16; h++)
                {
                    float height = summit * Mathf.Lerp(0.3f, 0.92f, h / 16f), d = shore * (1f - Mathf.Pow(height / summit, bend)) - RadiusOf(height);
                    off += d * d;
                }
                if (off >= best) continue;
                (best, bestShore, bestBend) = (off, shore, bend);
            }
        return new MountainCloud(at, summit, bestShore, bestBend, ground);
    }

    public float RoundAt(float height) => shore * (1f - Mathf.Pow(Mathf.Clamp01(height / summit), bend));

    public float BeltTop(float cloudBase) => Mathf.Min(cloudBase + BeltOver, summit - 200f);

    public float HoldsTo => summit + HoldsOver;

    public float Waters(float cloudBase) => RoundAt(cloudBase - 300f) + WatersOver + BeltLee * DampReach;

    public readonly struct Worn
    {
        public readonly float belt, banner, rain, cap, reach;
        public readonly Vector2 wind;

        public Worn(float belt, float banner, float rain, Vector2 wind, float cap, float reach)
        {
            this.cap = cap;
            this.reach = reach;
            this.belt = belt;
            this.banner = banner;
            this.rain = rain;
            this.wind = wind;
        }
    }

    public static Worn Wears(float humidity, float storm, float rainSheet, Vector2 wind)
    {
        float speed = wind.magnitude, mine = 1f - Smooth(StormFrom, StormGone, storm), damp = Smooth(DampLeast, DampFull, humidity);
        float belt = damp * Mathf.Lerp(StillBelt, 1f, Mathf.Clamp01(speed / BeltWind));
        float cap = Smooth(CapFrom, CapFull, speed) * Smooth(0.3f, 0.45f, humidity) * (1f - Smooth(0.6f, 0.75f, humidity)) * mine;
        belt *= 1f - 0.75f * cap;
        var way = speed > 0.1f ? wind / speed : Vector2.right;
        return new Worn(belt, Smooth(BannerFrom, BannerFull, speed) * (1f - Smooth(0.3f, 0.45f, humidity)) * mine, Mathf.Max(Smooth(RainFrom, RainFull, humidity) * belt, Smooth(0.3f, 0.8f, rainSheet)), way, cap, Mathf.Lerp(1f, DampReach, Smooth(0.6f, 0.85f, humidity)));
    }

    public const float GreySoft = 60f, StormGrey = 0.62f, StormGreyWhole = 0.9f;

    public float Grey(float over, float cloudBase, float belt, float storm)
    {
        float top = BeltTop(cloudBase), lies = Mathf.Clamp01((over - cloudBase + GreySoft) / GreySoft) * Mathf.Clamp01((top + GreySoft - over) / GreySoft);
        return over < cloudBase - GreySoft ? 0f : Mathf.Max(lies * Mathf.Clamp01(belt * 1.5f), Smooth(StormGrey, StormGreyWhole, storm));
    }

    public static float NearThick => 3.912f / (SightInside * CloudThickness);

    public float[] Ground()
    {
        const int n = GroundTexels;
        var laid = new float[n * n];
        for (int j = 0; j < n; j++) GroundRow(laid, j);
        return laid;
    }

    public void GroundRow(float[] into, int row)
    {
        const int n = GroundTexels;
        for (int i = 0; i < n; i++) into[row * n + i] = ground(new Vector2((i + 0.5f) / n - 0.5f, (row + 0.5f) / n - 0.5f) * GroundSpan);
    }

    static float Smooth(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }
}
