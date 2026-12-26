// The weather map follows a flying eye in steps that keep its averaged copies where they were, so the clouds that read them do not all change at once (#1762).
using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

public class WeatherMapStepsTests
{
    const int N = WeatherMapBake.Texels, Square = 8;
    const float Texel = WeatherCells.MapSize / N, TheArchX = 39350f, AStepOfTheFlight = 100f;

    static Dictionary<(int, int), float> Damp(Vector2 eye)
    {
        const int seed = 1;
        const double now = 86400.0;
        float x0 = WeatherMapBake.Corner(eye.x, Texel), z0 = WeatherMapBake.Corner(eye.y, Texel);
        var toward = WeatherCells.Steering(seed) * 8f;
        var bake = new WeatherMapBake();
        bake.Begin(seed, x0, z0, Texel, new Vector2((float)(toward.x * now), (float)(toward.y * now)), new WeatherCells.Systems());
        bake.Bake();
        int cornerX = Mathf.RoundToInt(x0 / Texel), cornerZ = Mathf.RoundToInt(z0 / Texel);
        var squares = new Dictionary<(int, int), float>();
        for (int j = 0; j < N; j += Square)
            for (int i = 0; i < N; i += Square)
            {
                float sum = 0f;
                for (int b = 0; b < Square; b++)
                    for (int a = 0; a < Square; a++) sum += bake.drawn[(j + b) * N + i + a] & 255u;
                squares[(cornerX + i, cornerZ + j)] = sum / (Square * Square);
            }
        return squares;
    }

    [Test]
    public void AFlyingEyeLeavesEveryAveragedSquareOfTheSkyWhereItWas()
    {
        var first = Damp(new Vector2(TheArchX, 291f));
        for (int k = 1; k <= 24; k++)
        {
            int kept = 0;
            foreach (var square in Damp(new Vector2(TheArchX + k * AStepOfTheFlight * 4f, 291f)))
                if (first.TryGetValue(square.Key, out float was))
                {
                    kept++;
                    Assert.That(square.Value, Is.EqualTo(was).Within(1f), $"the square at {square.Key}");
                }
            Assert.That(kept, Is.GreaterThanOrEqualTo(N / Square * (N / Square - 2)), $"{k * AStepOfTheFlight * 4f} m on, squares that stand where they stood");
        }
    }

    [Test]
    public void TheEyeStaysNearTheMiddleAndTheFarSkyFadesPastTheNearestEdge()
    {
        float furthest = 0f;
        for (float at = -20000f; at < 20000f; at += 37f)
            furthest = Math.Max(furthest, Math.Abs(at - (WeatherMapBake.Corner(at, Texel) + WeatherCells.MapSize * 0.5f)) / WeatherCells.MapSize);
        Assert.That(furthest, Is.LessThan(0.0314f));
        string shader = File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../unity/Assets/Boat/Scripts/Sky/Shaders/SkyCommon.hlsl"));
        Assert.That(shader, Does.Contain("RegionReachRoundEye = 0.5352"));
        Assert.That(0.5f + furthest, Is.LessThan(0.5352f));
    }
}
