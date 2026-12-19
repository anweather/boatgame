// The storm the skip point and the scripted run force (ForcedStorm, B515) raises the sea the weather's own greatest storm raises at its heart (#1327: 9.8 m trough to crest, 1 in 15), within a tenth: its height and steepness along the wind over three 600 m lines at twelve moments, as #1327 measured the storm discs; and the sea built as before B515 was a third taller and half again as steep.
using NUnit.Framework;
using UnityEngine;

public class ForcedStormSeaTests
{
    const float HeartHeight = 9.8f, HeartSteepness = 15f, Transect = 600f, Step = 2f;

    static (float height, float steepness) Measured(SeaWeather w)
    {
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        var sea = new OpenSea(waves);
        var along = new Vector3(w.windToward.x, 0f, w.windToward.y).normalized;
        var side = new Vector3(-along.z, 0f, along.x);
        var at = new Vector3(2600f, 0f, -2600f);
        int n = (int)(Transect / Step) + 1, lines = 0;
        var h = new float[n];
        float height = 0f, length = 0f;
        for (int k = 0; k < 12; k++)
        {
            waves.Advance(QuickRun.TourClock + 600.0 + k * 97.0);
            foreach (float off in new[] { -150f, 0f, 150f })
            {
                float mean = 0f, lo = float.MaxValue, hi = float.MinValue;
                for (int i = 0; i < n; i++)
                {
                    h[i] = sea.HeightAt(at + side * off + along * (i * Step - Transect * 0.5f));
                    mean += h[i] / n;
                    lo = Mathf.Min(lo, h[i]);
                    hi = Mathf.Max(hi, h[i]);
                }
                int crossings = 0;
                for (int i = 1; i < n; i++) if ((h[i] - mean) * (h[i - 1] - mean) < 0f) crossings++;
                height += hi - lo;
                length += crossings > 0 ? 2f * Transect / crossings : 2f * Transect;
                lines++;
            }
        }
        return (height / lines, length / height);
    }

    static SeaWeather Day()
    {
        QuickRun.SwellSaid(out var w);
        w.windToward = ForcedStorm.Toward;
        return w;
    }

    [Test]
    public void TheForcedStormsSeaIsTheGreatestRealStormsHeart()
    {
        var (height, steepness) = Measured(ForcedStorm.Over(Day()));
        Assert.That(height, Is.InRange(0.9f * HeartHeight, 1.1f * HeartHeight), $"{height:0.0} m trough to crest");
        Assert.That(steepness, Is.InRange(0.9f * HeartSteepness, 1.1f * HeartSteepness), $"1 in {steepness:0.0}");
    }

    [Test]
    public void TheSeaForcedBeforeWasHarsherThanAnyStorm()
    {
        var w = ForcedStorm.Over(Day());
        w.seaBelow = 0f;
        w.swellLength = 260f;
        var (height, steepness) = Measured(w);
        Assert.That(height, Is.GreaterThan(1.3f * HeartHeight));
        Assert.That(steepness, Is.LessThan(0.7f * HeartSteepness));
    }
}
