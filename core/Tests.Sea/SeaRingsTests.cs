// The sea's mesh plan (F05, SeaRings): it reaches past the horizon of an eye 500 m up on worlds of 600, 2,000 and 6,371 km and as far as the clear air lets anything show on a flat one; from the deck its rows are the ones the sea was built with before F05, to the bit, and run on, thinning, past Reach.SeaReach; from high up the rows thin with the distance from the eye in three dimensions, and the spacing the waves are faded by is the rows' own within a tenth.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SeaRingsTests
{
    const float Fine = 0.5f, FineHalf = 48f, Growth = 1.07f;

    static List<float> StopsBeforeF05(float fine, float fineHalf, float reach, float growth)
    {
        var half = new List<float>();
        for (float x = 0f; x < fineHalf; x += fine) half.Add(x);
        float last = half[half.Count - 1];
        for (float step = fine * growth, x = last + step; x < reach; step *= growth, x += step) half.Add(x);
        half.Add(reach);
        var stops = new List<float>(half.Count * 2);
        for (int i = half.Count - 1; i > 0; i--) stops.Add(-half[i]);
        stops.AddRange(half);
        return stops;
    }

    [TestCase(600f)]
    [TestCase(2000f)]
    [TestCase(6371f)]
    public void TheSeaReachesPastTheHorizonFrom500m(float km)
    {
        var shape = WorldShapes.Of(km);
        float reach = SeaRings.ReachFor(shape);
        TestContext.Out?.WriteLine($"{km} km: the horizon from 500 m {shape.Horizon(500f):0} m, the sea reaches {reach:0} m");
        Assert.That(reach, Is.GreaterThan(shape.Horizon(SeaRings.HighestEye)));
        Assert.That(reach, Is.LessThan(Reach.CameraFar / Mathf.Sqrt(2f)));
    }

    [Test]
    public void OnAFlatWorldTheSeaReachesAsFarAsTheClearAirShows()
    {
        float reach = SeaRings.ReachFor(WorldShapes.Of(0f));
        Assert.That(reach, Is.EqualTo(SeaRings.FlatFarthest));
        Assert.That(500f / reach, Is.LessThan(Mathf.Tan(30f * Mathf.Deg2Rad) / 360f), "an eye 500 m up sees the sea's edge within a pixel of level at 720 rows and 60 degrees");
        Assert.That(reach * Mathf.Sqrt(2f), Is.LessThan(Reach.CameraFar));
    }

    [Test]
    public void FromTheDeckTheRowsAreTheOldOnesAndRunOn()
    {
        var old = StopsBeforeF05(Fine, FineHalf, Reach.SeaReach, Growth);
        var now = SeaRings.Stops(Fine, FineHalf, SeaRings.ReachFor(WorldShapes.Of(2000f)), Growth, 0f);
        int middle = now.IndexOf(0f), oldMiddle = old.IndexOf(0f);
        int within = 0;
        for (int i = 0; old[oldMiddle + i] < old[old.Count - 1]; i++, within++)
            Assert.That(now[middle + i], Is.EqualTo(old[oldMiddle + i]), $"row {i}");
        float last = now[now.Count - 1];
        TestContext.Out?.WriteLine($"{within} rows as before to {old[old.Count - 2]:0} m; {now.Count - middle - within} more to {last:0} m");
        for (int i = middle + 1; i < now.Count - 2; i++) Assert.That(now[i + 1] - now[i], Is.GreaterThanOrEqualTo((now[i] - now[i - 1]) * 0.999f), $"row {i - middle}");
    }

    [TestCase(64f)]
    [TestCase(512f)]
    public void FromHighUpTheRowsThinWithTheDistanceInThreeDimensions(float height)
    {
        var stops = SeaRings.Stops(Fine, FineHalf, SeaRings.ReachFor(WorldShapes.Of(2000f)), Growth, height);
        int middle = stops.IndexOf(0f);
        float first = stops[middle + 1] - stops[middle];
        Assert.That(first, Is.EqualTo(SeaRings.Spacing(0f, Fine, FineHalf, Growth, height)).Within(1e-4f));
        Assert.That(first, Is.GreaterThan(Fine * 2f), "no fine middle under a high eye");
        for (int i = middle; i < stops.Count - 2; i++)
        {
            float step = stops[i + 1] - stops[i], said = SeaRings.Spacing(stops[i], Fine, FineHalf, Growth, height);
            if (stops[i + 1] >= Reach.SeaReach) break;
            Assert.That(step, Is.EqualTo(said).Within(said * 0.1f), $"row at {stops[i]:0} m");
        }
    }

    [Test, Category("Smoke")]
    public void TheEyesHeightIsKeptInSteps()
    {
        Assert.That(SeaRings.HeightStep(2f), Is.EqualTo(0f));
        Assert.That(SeaRings.HeightStep(63f), Is.EqualTo(0f));
        Assert.That(SeaRings.HeightStep(64f), Is.EqualTo(64f));
        Assert.That(SeaRings.HeightStep(250f), Is.EqualTo(128f));
        Assert.That(SeaRings.HeightStep(500f), Is.EqualTo(256f));
        Assert.That(SeaRings.HeightStep(3000f), Is.EqualTo(256f));
    }

    [TestCase(64f)]
    [TestCase(128f)]
    [TestCase(256f)]
    public void AnEyeBobbingAboutAStepRebuildsTheMeshOnce(float step)
    {
        float held = -1f;
        int rebuilds = 0;
        for (int i = 0; i < 400; i++)
        {
            float eye = step + Mathf.Sin(i * 0.37f) * 1f;
            float now = SeaRings.HeightStep(eye, held);
            if (now != held) rebuilds++;
            held = now;
        }
        Assert.That(rebuilds, Is.EqualTo(1));
        Assert.That(SeaRings.HeightStep(step * 1.2f, held), Is.EqualTo(SeaRings.HeightStep(step * 1.2f)), "past the slack the step follows the eye");
        Assert.That(SeaRings.HeightStep(step * 0.8f, held), Is.EqualTo(SeaRings.HeightStep(step * 0.8f)));
    }
}
