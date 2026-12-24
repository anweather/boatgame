// Experiment #1694's weather at one landing from one moment on, as the game makes it: the wind the raft feels (the weather's own with the land and sea breeze, gusts on it) and the sea it has raised (each wave's energy from the last nine minutes' own wind, the far swell, the storms' swell, the islands' lee), worked out every ten seconds once and shared by every raft left there then.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class Skies
{
    public const double Every = 10.0;

    public readonly int seed;
    public readonly Vector2 place;
    public readonly double from, until;
    public readonly SwellBend bend = new();
    readonly SeaWeather[] felt;
    readonly float[][] energy;
    public readonly WeatherAhead.Moment[] moments;
    readonly WindGusts gusts = new();
    double gustsAt = double.NaN;

    static readonly PaceSettings pace = PaceSettings.Default;

    public Skies(int seed, Vector2 place, double from, double seconds)
    {
        this.seed = seed;
        this.place = place;
        this.from = from;
        until = from + seconds;
        int n = (int)Math.Ceiling(seconds / Every) + 2, before = 52;
        var systems = new WeatherCells.Systems();
        moments = new WeatherAhead.Moment[n];
        felt = new SeaWeather[n];
        energy = new float[n][];
        var past = new SeaWeather[n + before];
        for (int k = 0; k < n + before; k++)
        {
            double world = Math.Max(0.0, from + (k - before) * Every);
            var m = WeatherAhead.At(seed, place, world, pace, 0f, 15f, systems);
            past[k] = WeatherHere.Felt(default, m.own, m.local, m.still, seed, m.weather, pace);
            if (k < before) continue;
            moments[k - before] = m;
            felt[k - before] = WeatherHere.Felt(default, m.wind, m.local, m.still, seed, m.weather, pace);
        }
        var waves = new SeaWaves();
        waves.Bank(seed);
        var scratch = new float[SeaWaves.BankSize];
        var raised = new float[n + before][];
        for (int k = 0; k < n + before; k++)
        {
            raised[k] = new float[SeaWaves.BankSize];
            waves.WindSea(past[k], raised[k]);
        }
        var memory = SeaWaves.Memory;
        for (int k = 0; k < n; k++)
        {
            var into = energy[k] = new float[SeaWaves.BankSize];
            for (int j = 0; j < SeaWaves.Lags.Length; j++)
            {
                float back = SeaWaves.Lags[j] / (float)Every;
                int a = k + before - (int)back;
                float share = back - (int)back;
                for (int i = 0; i < into.Length; i++)
                {
                    float e = share > 0f ? Mathf.Lerp(raised[a][i], raised[a - 1][i], share) : raised[a][i];
                    into[i] += memory[SeaWaves.Band(i), j] * e;
                }
            }
            SeaWaves.Grown(into);
        }
        bend.Find(seed, place, felt[0].swellToward);
    }

    int Of(double world) => Mathf.Clamp((int)Math.Round((world - from) / Every), 0, felt.Length - 1);

    public SeaWeather At(double world, out float[] sea)
    {
        int k = Of(world);
        sea = energy[k];
        return felt[k];
    }

    public Vector3 WindAt(double world, Vector3 at)
    {
        if (world != gustsAt)
        {
            gusts.Set(seed, world);
            gustsAt = world;
        }
        double t = Math.Clamp((world - from) / Every, 0.0, felt.Length - 1.001);
        int k = (int)t;
        return Vector3.Lerp(felt[k].Wind, felt[k + 1].Wind, (float)(t - k)) * gusts.At(at, felt[k].gusts);
    }
}
