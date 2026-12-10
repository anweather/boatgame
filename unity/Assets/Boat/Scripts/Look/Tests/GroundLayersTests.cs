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

    static string Fingerprint(GroundLayers.Map map)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        return System.BitConverter.ToString(sha.ComputeHash(map.rgba), 0, 8).Replace("-", "");
    }

    [Test]
    public void ALowIslandsGroundIsAsItWas()
    {
        var ridge = Fingerprint(GroundLayers.Make(Ridge(), N, Step, Half, East, 1));
        var low = Fingerprint(GroundLayers.Make(Peak(40f), N, Step, Half, East, 1));
        var plan = IslandPlan.MakeHome(1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var home = Fingerprint(GroundLayers.Make(heights, n, step, plan.half, GroundLayers.WeatherFrom(1), plan.seed));
        TestContext.Out?.WriteLine($"ridge {ridge}, a 40 m peak {low}, the home island {home}");
        Assert.AreEqual(KeptRidge, ridge);
        Assert.AreEqual(KeptLow, low);
        Assert.AreEqual(KeptHome, home);
    }

    const string KeptRidge = "6E0DDD67F9FC3F8C", KeptLow = "7A1C85C6DA6716D4", KeptHome = "A5EB03B544146C8D";
}
