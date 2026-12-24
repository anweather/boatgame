using System;
using UnityEngine;

// How far off the surf is heard and how it crashes (B67, the user's ruling on B272; T179): from 200 m in a calm to 700 m in a metre's swell, falling off as a long line of breakers does (half as steeply as one point) and fading out past its reach, placed at the nearest water shallow enough to break the open sea's waves (the open sea cut by the shelter behind a reef, but never under a 0.5 m sea, so a reef's crest breaks even in a calm and a deep lagoon never does), found along bearings round the ears.
public static class SurfHeard
{
    public const float CalmReach = 200f, SwellReach = 700f, FullSwell = 1f, Near = 200f, Steep = 0.5f, FadesBy = 1f / 0.6f, ReachStep = 25f;
    public const float Step = 4f, LookEvery = 0.5f, LeastSea = 0.5f, BreakDepthPerHeight = 1.69f, BreaksFrom = 1.95f;
    public const int Bearings = 120;

    public static float Reach(float swell) => Mathf.Lerp(CalmReach, SwellReach, Mathf.Clamp01(swell / FullSwell));

    public static float Far(float swell) => Mathf.Ceil(Reach(swell) * FadesBy / ReachStep) * ReachStep;

    public static float BreaksUnder(float open, float shelter) => BreakDepthPerHeight * BreaksFrom * Mathf.Max(open * shelter, LeastSea);

    public static float Crash(float behind) => behind >= 0f ? Mathf.Exp(-behind / 0.22f) : Mathf.Exp(behind / 0.04f);

    public static float Loud(float crash) => 0.3f + 0.7f * crash;

    public const float Steady = 0.47f;

    public static float LowCut(float h0) => 260f * Mathf.Pow(20f / 260f, Mathf.Clamp01((h0 - 0.3f) / 2f));

    public static float SteepBy(float h0) => Mathf.Lerp(0.8f, Steep, Mathf.Clamp01(h0 / 1.2f));

    public static float Volume(float crash, float h0) => Truly.Volume("surf", Truly.Surf(h0)) * Truly.OneByOne(crash, h0);

    public static float Heard(float crash, bool recorded) => recorded ? Steady : Loud(crash);

    public const float RunRise = 0.06f, RunFade = 0.25f, RunGone = 0.62f, DrawAt = 0.74f, DrawWide = 0.08f, DrawShare = 0.6f, DrawPitch = 0.7f, RunLevel = 0.45f;

    public static float Along(float behind) => behind < -0.05f ? behind + 1f : behind;

    public static float Run(float behind)
    {
        float u = Along(behind);
        if (u <= 0f) return 0f;
        float rise = Mathf.Clamp01(u / RunRise), end = Mathf.Clamp01((RunGone - u) / (RunGone * 0.4f));
        return rise * Mathf.Exp(-Mathf.Max(u - RunRise, 0f) / RunFade) * end * end;
    }

    public static float Draw(float behind)
    {
        float d = (Along(behind) - DrawAt) / DrawWide;
        return DrawShare * Mathf.Exp(-d * d);
    }

    public static float RunLoud(float behind, bool on) => on ? RunLevel * (Run(behind) + Draw(behind)) : 0f;

    public static float RunPitch(float behind)
    {
        float run = Run(behind), draw = Draw(behind);
        return Mathf.Lerp(1f, DrawPitch, draw / Mathf.Max(run + draw, 1e-4f));
    }

    public static float Pitch(float h0) => 0.85f + 0.25f * Mathf.Clamp01(h0 / 3f);

    public static bool Nearest(Vector2 from, float within, Func<Vector2, bool> breaks, out Vector2 found)
    {
        found = from;
        if (breaks(from)) return true;
        float best = float.MaxValue;
        for (int a = 0; a < Bearings; a++)
        {
            float turn = a * Mathf.PI * 2f / Bearings;
            var way = new Vector2(Mathf.Sin(turn), Mathf.Cos(turn));
            for (float d = Step; d <= within + Step && d < best + Step; d += Step)
            {
                var p = from + way * d;
                if (!breaks(p)) continue;
                float lo = d - Step, hi = d;
                for (int i = 0; i < 4; i++)
                {
                    float mid = (lo + hi) * 0.5f;
                    if (breaks(from + way * mid)) hi = mid;
                    else lo = mid;
                }
                if (hi < best && hi <= within)
                {
                    best = hi;
                    found = from + way * hi;
                }
                break;
            }
        }
        return best < float.MaxValue;
    }
}
