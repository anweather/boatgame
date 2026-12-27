using System.IO;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using UnityEngine;

// The torn foam's switch and its sums (FoamTorn): off unless asked for, the same after a second whatever the frame rate, and spread along the wind.
public class FoamTornTests
{
    [Test]
    public void OnWithNoSwitchAndLeftOutByItsName()
    {
        Assert.That(FoamTorn.Strength(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(FoamTorn.Strength(new[] { "Boat.exe", "-not", "foam-torn" }), Is.EqualTo(0f));
        Assert.That(FoamTorn.Strength(new[] { "Boat.exe", "-foam-torn" }), Is.EqualTo(1f));
        Assert.That(FoamTorn.Strength(new[] { "Boat.exe", "-foam-torn", "0.5" }), Is.EqualTo(0.5f));
        Assert.That(FoamTorn.Shown(0f).x, Is.EqualTo(0f));
    }

    static string Shader(string at, [CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", at));

    [Test]
    public void AWhitecapIsCutFromFrothAndNeverFromTheWadersNet()
    {
        string torn = Shader("Sea/Shaders/FoamTorn.hlsl"), sea = Shader("Sea/Shaders/Sea.shader");
        Assert.That(torn, Does.Contain("#include \"FoamFroth.hlsl\"").And.Not.Contain("FoamNet"));
        Assert.That(sea, Does.Not.Contain("FoamNet"));
        Assert.That(torn, Does.Contain("crest = lerp(FrothCover(froth.patches,"));
    }

    [Test]
    public void FadesAsFastAtAnyFrameRate()
    {
        Vector4 slow = FoamTorn.Laid(3f, 0.05f), fast = FoamTorn.Laid(3f, 0.01f);
        Assert.That(Mathf.Pow(fast.y, 5f), Is.EqualTo(slow.y).Within(1e-4f));
        Assert.That(Mathf.Pow(fast.z, 5f), Is.EqualTo(slow.z).Within(1e-4f));
        Assert.That(Mathf.Pow(fast.w, 5f), Is.EqualTo(slow.w).Within(1e-4f));
        Assert.That(FoamTorn.Spread(Vector2.up, 0.05f).z, Is.EqualTo(5f * FoamTorn.Spread(Vector2.up, 0.01f).z).Within(1e-5f));
    }

    [Test]
    public void SpreadsAlongTheWindAndNeverPastWhole()
    {
        var spread = FoamTorn.Spread(new Vector2(3f, 4f), 10f);
        Assert.That(spread.x, Is.EqualTo(0.6f).Within(1e-5f));
        Assert.That(spread.y, Is.EqualTo(0.8f).Within(1e-5f));
        Assert.That(2f * spread.z, Is.LessThan(1f));
        Assert.That(4f * spread.w, Is.LessThan(1f));
    }

    [Test]
    public void NothingChangesWithNoTimePassing()
    {
        var laid = FoamTorn.Laid(3f, 0f);
        Assert.That(new[] { laid.y, laid.z, laid.w }, Is.All.EqualTo(1f));
        Assert.That(FoamTorn.Spread(Vector2.up, 0f).z, Is.EqualTo(0f));
    }

    [TestCase(30, 30)]
    [TestCase(60, 60)]
    [TestCase(144, 72)]
    [TestCase(240, 60)]
    public void AFastMachineLaysTheFoamNoOftenerThanOneCanSee(int frames, int laid)
    {
        float waited = 0f, given = 0f;
        int steps = 0;
        for (int i = 0; i < 10 * frames; i++)
        {
            waited += 1f / frames;
            if (!FoamTorn.StepDue(waited, 0)) continue;
            given += waited;
            waited = 0f;
            steps++;
        }
        Assert.That(steps / 10f, Is.EqualTo(laid).Within(1f));
        Assert.That(given, Is.EqualTo(10f).Within(0.02f), "no time is lost between two steps");
    }

    [Test]
    public void LowDetailLaysItHalfAsOftenAtSixtyFrames()
    {
        Assert.That(FoamTorn.StepDue(1f / 60f, 0), Is.True);
        Assert.That(FoamTorn.StepDue(1f / 60f, 0, low: true), Is.False);
        Assert.That(FoamTorn.StepDue(2f / 60f, 0, low: true), Is.True);
        Assert.That(FoamTorn.StepDue(1f / 30f, 0, low: true), Is.True);
    }

    [Test]
    public void TheSquareFollowsAnEyeThatMovesWhileTheClockStands()
    {
        Assert.That(FoamTorn.StepDue(0f, 0), Is.False);
        Assert.That(FoamTorn.StepDue(0f, FoamTorn.MovesFor), Is.True);
    }

    static float Eased(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    static Vector4 AsAskedAtEveryTexel(Vector4 a, Vector4 b, Vector2 way)
    {
        float plain = Mathf.Clamp01((6.2831853f / a.z / 0.9f - 2f) * 0.5f), from = 2f * Mathf.PI / FoamTorn.ShortFrom, whole = 2f * Mathf.PI / FoamTorn.ShortWhole;
        float torn = plain * Mathf.Lerp(FoamTorn.LongShare, FoamTorn.ShortShare, Eased(from, whole, a.z))
            * Mathf.Lerp(1f, Mathf.Pow(Mathf.Clamp01(a.x * way.x + a.y * way.y), 2f), Eased(0.5f * from, from, a.z));
        float each = b.x * a.w * a.z;
        return new Vector4(each * torn * a.x * a.x, each * torn * a.x * a.y, each * plain * a.y * a.y, plain);
    }

    [Test]
    public void EachWaveWeighsWhatItWeighedAtEveryTexel()
    {
        var way = new Vector2(3f, 4f).normalized;
        Vector4[] a = new Vector4[64], b = new Vector4[64], longer = new Vector4[64], shortWay = new Vector4[64], shortFold = new Vector4[64];
        for (int i = 0; i < 64; i++)
        {
            float turn = i * 0.37f, length = 1.2f * Mathf.Pow(1.09f, i);
            a[i] = new Vector4(Mathf.Cos(turn), Mathf.Sin(turn), 2f * Mathf.PI / length, 0.01f * length);
            b[i] = new Vector4(1.5f, i, 0f, i % 7 == 0 ? 1f : 0f);
        }
        int shorter = FoamTorn.Waves(a, b, 60, way * 7f, longer, shortWay, shortFold), next = 0, skipped = 0;
        for (int i = 0; i < 60; i++)
        {
            var asked = AsAskedAtEveryTexel(a[i], b[i], way);
            bool isShort = next < shorter && shortWay[next].w == i;
            if (isShort)
            {
                Assert.That(2f * Mathf.PI / a[i].z, Is.LessThan(FoamTorn.LongFrom), $"wave {i} is too long to hurry");
                Assert.That(b[i].w, Is.EqualTo(0f), $"wave {i} lies in a shelter of its own, not the wind sea's");
                Assert.That(longer[i].w, Is.LessThan(0f), $"wave {i} is counted twice");
                Assert.That(shortWay[next].x, Is.EqualTo(a[i].x * a[i].z).Within(1e-5f));
                Assert.That(shortWay[next].z, Is.EqualTo(b[i].y));
            }
            var made = isShort ? shortFold[next++] : longer[i];
            if (made.w < 0f)
            {
                Assert.That(asked.w, Is.EqualTo(0f), $"wave {i} is left out though it squeezes the water");
                skipped++;
                continue;
            }
            Assert.That(made.x * made.w, Is.EqualTo(asked.x).Within(1e-5f), $"wave {i}");
            Assert.That(made.z * made.w, Is.EqualTo(asked.y).Within(1e-5f), $"wave {i}");
            Assert.That(made.y, Is.EqualTo(asked.z).Within(1e-5f), $"wave {i}");
        }
        Assert.That(next, Is.EqualTo(shorter));
        Assert.That(shorter, Is.GreaterThan(5).And.LessThan(40));
        Assert.That(skipped, Is.GreaterThan(0).And.LessThan(30));
        for (int i = 60; i < 64; i++) Assert.That(longer[i].w, Is.LessThan(0f), "a wave past the drawn ones is left out");
    }
}
