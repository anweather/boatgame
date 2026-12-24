using NUnit.Framework;
using UnityEngine;

// The ground's layers (B93, GroundLayers): lush in a hollow and dry on a ridge, drier on the slope that faces the
// weather than on its lee, soft patches from the seed that differ island to island, bare worn spots only on dry
// ground, and the same map every time for the same ground.
public class GroundLayersTests
{
    const int N = 101;
    const float Step = 2f, Half = 100f;
    static readonly Vector2 East = new Vector2(1f, 0f);
    static readonly Vector2 Hollow = new Vector2(40f, -30f);

    static float[] Ridge()
    {
        var h = new float[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                var at = new Vector2(-Half + i * Step, -Half + j * Step);
                float hollow = 3f * Mathf.Exp(-(at - Hollow).sqrMagnitude / 64f);
                h[j * N + i] = 22f - Mathf.Abs(at.x) * 0.2f - hollow;
            }
        return h;
    }

    [Test]
    public void LushInAHollowDryOnTheRidge()
    {
        var map = GroundLayers.Make(Ridge(), N, Step, Half, East, 1);
        var hollow = map.At(Hollow);
        var ridge = map.At(new Vector2(0f, 30f));
        TestContext.Out?.WriteLine($"hollow: lush {hollow.lush:F2} dry {hollow.dry:F2}; ridge: lush {ridge.lush:F2} dry {ridge.dry:F2}");
        Assert.Greater(hollow.lush, 0.6f);
        Assert.Less(ridge.lush, 0.05f);
        Assert.Greater(ridge.dry, hollow.dry + 0.3f);
    }

    [Test]
    public void TheWeatherSideIsDrierThanTheLee()
    {
        var map = GroundLayers.Make(Ridge(), N, Step, Half, East, 1);
        float weather = 0f, lee = 0f;
        for (float z = 10f; z <= 80f; z += 10f)
        {
            weather += map.At(new Vector2(20f, z)).dry;
            lee += map.At(new Vector2(-20f, z)).dry;
        }
        TestContext.Out?.WriteLine($"dry facing the weather {weather / 8f:F2}, on the lee {lee / 8f:F2}");
        Assert.Greater(weather / 8f, lee / 8f + 0.15f);
        var turned = GroundLayers.Make(Ridge(), N, Step, Half, -East, 1);
        Assert.Greater(turned.At(new Vector2(-20f, 40f)).dry, turned.At(new Vector2(20f, 40f)).dry + 0.15f, "the weather from the west dries the west side");
    }

    [Test]
    public void SoftPatchesFromTheSeed()
    {
        var one = GroundLayers.Make(Ridge(), N, Step, Half, East, 1);
        var two = GroundLayers.Make(Ridge(), N, Step, Half, East, 2);
        int low = 0, high = 0, differ = 0, jumps = 0;
        for (int k = 0; k < N * N; k++)
        {
            float p = one.rgba[k * 4 + 2] / 255f;
            if (p < 0.35f) low++;
            if (p > 0.65f) high++;
            if (Mathf.Abs(p - two.rgba[k * 4 + 2] / 255f) > 0.1f) differ++;
            if (k % N > 0 && Mathf.Abs(one.rgba[k * 4 + 2] - one.rgba[(k - 1) * 4 + 2]) > 20) jumps++;
        }
        TestContext.Out?.WriteLine($"patches under 0.35: {low}, over 0.65: {high}, differing between seeds: {differ}, sharp steps: {jumps} of {N * N}");
        Assert.Greater(low, N * N / 20);
        Assert.Greater(high, N * N / 20);
        Assert.Greater(differ, N * N / 3);
        Assert.AreEqual(0, jumps, "soft: no step of more than 20 in 255 between neighbours 2 m apart");
    }

    [Test]
    public void WornOnlyOnDryGroundAndTheSameEveryTime()
    {
        var map = GroundLayers.Make(Ridge(), N, Step, Half, East, 7);
        var again = GroundLayers.Make(Ridge(), N, Step, Half, East, 7);
        CollectionAssert.AreEqual(map.rgba, again.rgba);
        int worn = 0;
        for (int k = 0; k < N * N; k++)
        {
            if (map.rgba[k * 4 + 3] < 26) continue;
            worn++;
            Assert.Greater(map.rgba[k * 4 + 1], 51, $"worn ground at texel {k} is dry");
        }
        TestContext.Out?.WriteLine($"worn texels: {worn} of {N * N}");
        Assert.Greater(worn, 0);
    }

    static float[] Peak(float top)
    {
        var h = new float[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                var at = new Vector2(-Half + i * Step, -Half + j * Step);
                h[j * N + i] = top * Mathf.Clamp01(1f - at.magnitude / 95f) - 2f;
            }
        return h;
    }

    static float Wet(GroundLayers.Layers l) => l.lush - l.dry;

    [Test]
    public void ATallIslandsWeatherSideIsTheWetSide()
    {
        var map = GroundLayers.Make(Peak(300f), N, Step, Half, East, 1);
        float weather = 0f, lee = 0f;
        int count = 0;
        for (float r = 25f; r <= 70f; r += 15f)
            for (float a = -40f; a <= 40f; a += 20f, count++)
            {
                var way = new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad));
                weather += Wet(map.At(way * r));
                lee += Wet(map.At(new Vector2(-way.x, way.y) * r));
            }
        TestContext.Out?.WriteLine($"a 300 m island: wet facing the weather {weather / count:F2}, on the lee {lee / count:F2}");
        Assert.Greater(weather / count, lee / count + 0.15f);
    }

    static byte[] AsBefore(float[] heights, int n, float step, float half, Vector2 weatherFrom)
    {
        var ground = new float[n * n];
        float top = 0f;
        for (int k = 0; k < ground.Length; k++)
        {
            ground[k] = Mathf.Max(heights[k], 0f);
            top = Mathf.Max(top, ground[k]);
        }
        int reach = Mathf.Max(1, Mathf.RoundToInt(GroundLayers.HollowReach * 0.5f / step));
        var around = Blur(Blur(ground, n, reach), n, reach);
        var from = weatherFrom.normalized;
        var both = new byte[n * n * 2];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                float h = ground[k];
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
                var downhill = -new Vector2((around[j * n + r] - around[j * n + l]) / ((r - l) * step), (around[u * n + i] - around[d * n + i]) / ((u - d) * step));
                float lush = Smooth(0f, GroundLayers.HollowDeep, around[k] - h);
                float ridge = Smooth(0f, GroundLayers.RidgeHigh, h - around[k]);
                float facing = Smooth(GroundLayers.Felt, GroundLayers.FullyFacing, Vector2.Dot(downhill, from));
                float high = top > 0f ? Smooth(GroundLayers.HighFrom, 1f, h / top) : 0f;
                float dry = Mathf.Clamp01(GroundLayers.RidgeDries * ridge + GroundLayers.WeatherDries * facing + GroundLayers.HeightDries * high);
                both[k * 2] = (byte)Mathf.RoundToInt(Mathf.Clamp01(lush) * 255f);
                both[k * 2 + 1] = (byte)Mathf.RoundToInt(Mathf.Clamp01(dry) * 255f);
            }
        return both;
    }

    static float[] Blur(float[] from, int n, int reach)
    {
        var across = new float[n * n];
        var sums = new float[n + 1];
        for (int j = 0; j < n; j++)
        {
            for (int i = 0; i < n; i++) sums[i + 1] = sums[i] + from[j * n + i];
            for (int i = 0; i < n; i++)
            {
                int a = Mathf.Max(i - reach, 0), b = Mathf.Min(i + reach, n - 1);
                across[j * n + i] = (sums[b + 1] - sums[a]) / (b - a + 1);
            }
        }
        var both = new float[n * n];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++) sums[j + 1] = sums[j] + across[j * n + i];
            for (int j = 0; j < n; j++)
            {
                int a = Mathf.Max(j - reach, 0), b = Mathf.Min(j + reach, n - 1);
                both[j * n + i] = (sums[b + 1] - sums[a]) / (b - a + 1);
            }
        }
        return both;
    }

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static int Differ(float[] heights, int n, float step, float half, Vector2 weatherFrom, int seed)
    {
        var map = GroundLayers.Make(heights, n, step, half, weatherFrom, seed);
        var before = AsBefore(heights, n, step, half, weatherFrom);
        int differ = 0;
        for (int k = 0; k < n * n; k++)
            if (map.rgba[k * 4] != before[k * 2] || map.rgba[k * 4 + 1] != before[k * 2 + 1]) differ++;
        return differ;
    }

    [Test]
    public void ALowIslandsGroundIsAsItWas()
    {
        Assert.AreEqual(0, Differ(Ridge(), N, Step, Half, East, 1), "the ridge");
        Assert.AreEqual(0, Differ(Peak(40f), N, Step, Half, East, 1), "a 40 m peak");
        var plan = IslandPlan.MakeKeptHome(1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        Assert.AreEqual(0, Differ(heights, n, step, plan.half, GroundLayers.WeatherFrom(1), plan.seed), "the home island");
        Assert.Greater(Differ(Peak(300f), N, Step, Half, East, 1), N * N / 10, "a 300 m island's ground does differ");
    }
}
