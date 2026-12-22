// Experiment #1164's list of every shader term that reads Unity's own float time (_Time), each written twice: as the shader works it out in float32, and the same in double.
using System;
using System.Collections.Generic;

public enum Measured { Radians, Cells, Frames }

public sealed class TimeTerm
{
    public string name, file, said, hash;
    public Measured unit;
    public double rate;
    public bool wrapped;
    public Func<float, float, float> inFloat;
    public Func<double, double, double> inDouble;
}

public static class TimeTerms
{
    public const double BonfireFps = 64.0 / 4.0 * 1.6, TorchFps = 64.0 / 2.0 * 1.6, TorchLicksFps = TorchFps * 1.35, IssueFps = 16.0;
    public const double SmallWavesLoop = 120.0, SmallWavesFastest = 65.5;

    static TimeTerm Term(string name, string file, Measured unit, double rate, string said, string hash, Func<float, float, float> f, Func<double, double, double> d, bool wrapped = false) =>
        new TimeTerm { name = name, file = file, unit = unit, rate = rate, said = said, hash = hash, inFloat = f, inDouble = d, wrapped = wrapped };

    public static List<TimeTerm> All()
    {
        return new List<TimeTerm>
        {
            Term("flipbook, torch's licks", "FireOptions.hlsl Baked", Measured.Frames, TorchLicksFps, "_FireFps 69.12 (64/2 s x 1.6 x 1.35), + seed x 64", "-",
                (t, k) => t * (float)TorchLicksFps + k * 64f, (t, k) => t * (double)(float)TorchLicksFps + (double)(float)k * 64.0),
            Term("flipbook, torch", "FireOptions.hlsl Baked", Measured.Frames, TorchFps, "_FireFps 51.2, + seed x 64", "-",
                (t, k) => t * (float)TorchFps + k * 64f, (t, k) => t * (double)(float)TorchFps + (double)(float)k * 64.0),
            Term("flipbook, bonfire and ship", "FireOptions.hlsl Baked", Measured.Frames, BonfireFps, "_FireFps 25.6, + seed x 64", "-",
                (t, k) => t * (float)BonfireFps + k * 64f, (t, k) => t * (double)(float)BonfireFps + (double)(float)k * 64.0),
            Term("flipbook at the issue's 16 a second", "FireOptions.hlsl Baked", Measured.Frames, IssueFps, "_FireFps 16 (the shader's default), + seed x 64", "-",
                (t, k) => t * 16f + k * 64f, (t, k) => t * 16.0 + (double)(float)k * 64.0),
            Term("flame torn by day, finest", "FireOptions.hlsl TornByDay", Measured.Cells, 2.6 * 2.2 * 4.1, "(uv.y x 2 - t x 2.6) x 2.2 x 4.1 + 23.1", "flame",
                (t, k) => (k * 2f - t * 2.6f) * 2.2f * 4.1f + 23.1f, (t, k) => ((double)(float)k * 2.0 - t * 2.6) * 2.2 * 4.1 + 23.1),
            Term("flame tongue, finest octave", "Flame.shader", Measured.Cells, 3.38 * 4.3 + 4.03, "(p.y x 1.26 - t x 3.38) x 4.3 - t x 4.03", "flame",
                (t, k) => (k * 1.26f - t * 3.38f) * 4.3f + (-t * 4.03f), (t, k) => ((double)(float)k * 1.26 - t * 3.38) * 4.3 - t * 4.03),
            Term("fire volume, finest", "FireOptions.hlsl FireVolume", Measured.Cells, 2.6 * 4.1, "(q.y x 1.5 - t x 2.6 + seed x 37) x 4.1 + 23.1", "flame",
                (t, k) => (k * 1.5f - t * 2.6f + k * 37f) * 4.1f + 23.1f, (t, k) => ((double)(float)k * 1.5 - t * 2.6 + (double)(float)k * 37.0) * 4.1 + 23.1),
            Term("ice surge's spray puffs, finest", "IceSurge.shader", Measured.Cells, 5.0 * 0.8 / 0.37, "(x x 0.6 + (h x 11 - t x 5) x 0.8) / 0.37, x up to 2 km along", "ice",
                (t, k) => (k * 2000f * 0.6f + (k * 11f - t * 5f) * 0.8f) / 0.37f + 7.7f, (t, k) => ((double)(float)k * 2000.0 * 0.6 + ((double)(float)k * 11.0 - t * 5.0) * 0.8) / 0.37 + 7.7),
            Term("fire cards' sheets, finest", "FireOptions.hlsl Sheets", Measured.Cells, 0.55 * 4.0 * 4.1, "(s.y x 0.5 - t x 0.55) x 4 x 4.1 + 23.1", "flame",
                (t, k) => (k * 0.5f - t * 0.55f) * 4f * 4.1f + 23.1f, (t, k) => ((double)(float)k * 0.5 - t * 0.55) * 4.0 * 4.1 + 23.1),
            Term("heat shimmer", "Flame.shader", Measured.Cells, 5.0, "world.y x 4 - t x 5, up to 20 m up", "flame",
                (t, k) => k * 20f * 4f - t * 5f, (t, k) => (double)(float)k * 20.0 * 4.0 - t * 5.0),
            Term("valley ground's flicker", "ValleyCells.hlsl (Land.shader)", Measured.Cells, 2.9, "xz x 2.3 - t x 2.9, the valley up to 1 km out", "0.1031",
                (t, k) => k * 1000f * 2.3f - t * 2.9f, (t, k) => (double)(float)k * 1000.0 * 2.3 - t * 2.9),
            Term("smoke puff, finest", "Smoke.shader", Measured.Cells, 0.3 * 5.4, "(world.y x 0.08 - t x 0.3) x 5.4 - 1.7, up to 60 m up", "flame",
                (t, k) => (k * 60f * 0.08f - t * 0.3f) * 5.4f - 1.7f, (t, k) => ((double)(float)k * 60.0 * 0.08 - t * 0.3) * 5.4 - 1.7),
            Term("smoke sheet's billows, finest", "Smoke.shader", Measured.Cells, 0.18 * 5.1, "(t x 0.18 + centre.z x 0.9) x 5.1 - 2.7, up to 1 km out", "flame",
                (t, k) => (t * 0.18f + k * 1000f * 0.9f) * 5.1f - 2.7f, (t, k) => (t * 0.18 + (double)(float)k * 1000.0 * 0.9) * 5.1 - 2.7),
            Term("ice reflection's ripple", "IceReflect.shader", Measured.Cells, 0.6, "hit.z x 1.6 - t x 0.6, up to 10 km out", "ice",
                (t, k) => k * 10000f * 1.6f - t * 0.6f, (t, k) => (double)(float)k * 10000.0 * 1.6 - t * 0.6),
            Term("meteor's ice spray streaks", "IceSpray.shader", Measured.Cells, 0.5, "world.y x 0.12 + t x 0.5 + 3", "sin",
                (t, k) => k * 40f * 0.12f + t * 0.5f + 3f, (t, k) => (double)(float)k * 40.0 * 0.12 + t * 0.5 + 3.0),
            Term("underwater light shafts", "Underwater.hlsl (Sea, Land, CliffRock, Reef)", Measured.Cells, 0.3, "out x 2.5 - t x 0.3", "0.1031",
                (t, k) => k * 2.5f - t * 0.3f, (t, k) => (double)(float)k * 2.5 - t * 0.3),
            Term("fire light's flicker", "FireLight.hlsl (Grass, ForestTree, Land, Coals, Smoke)", Measured.Radians, 37.0, "sin(t x 37 + slot), slot 0 to 7", "-",
                (t, k) => t * 37f + k * 7f, (t, k) => t * 37.0 + (double)(float)k * 7.0),
            Term("reef's sway", "Reef.shader", Measured.Radians, 2.3, "sin(t x 2.3 + uv.y x 1.7)", "-",
                (t, k) => t * 2.3f + k * 1.7f, (t, k) => t * 2.3 + (double)(float)k * 1.7),
            Term("coals' breath", "Coals.shader", Measured.Radians, 1.7, "sin(t x (0.7 + c.z) + c.z x 40)", "-",
                (t, k) => t * (0.7f + k) + k * 40f, (t, k) => t * (double)(0.7f + k) + (double)(float)k * 40.0),
            Term("ice wall and ice drift's bob", "IceWall.shader, IceDrift.shader", Measured.Radians, 6.2832 / 6.0, "t x 2pi / period + phase - (z x 0.012 + x x 0.004), up to 20 km out", "-",
                (t, k) => t * 6.2832f / 6f + k * 6.2832f - (k * 20000f * 0.012f + k * 8000f * 0.004f),
                (t, k) => t * (double)(6.2832f / 6f) + (double)(float)k * (double)6.2832f - ((double)(float)k * 20000.0 * 0.012 + (double)(float)k * 8000.0 * 0.004)),
            Term("ice surge's swell", "IceSurge.shader", Measured.Radians, 6.2832 / 8.5, "sin(t x 2pi / 8.5 - x x 0.031 + ...), x up to 2 km", "-",
                (t, k) => t * 6.2832f / 8.5f - k * 2000f * 0.031f, (t, k) => t * (double)(6.2832f / 8.5f) - (double)(float)k * 2000.0 * 0.031),
            Term("small waves (control: wrapped at 120 s)", "SmallWaves.compute", Measured.Radians, SmallWavesFastest, "cos(omega x (GameClock.Now mod 120)), omega up to 65.5", "-",
                (t, k) => (float)SmallWavesFastest * t, (t, k) => (double)(float)SmallWavesFastest * t, true),
        };
    }

    public static double ToRadians(Measured unit) => unit == Measured.Radians ? 1.0 : 2.0 * Math.PI;
}
