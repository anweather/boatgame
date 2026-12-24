// The far haze on every bearing (F02, F25, FarHaze, Air.hlsl's FarHaze): the ring as the sky drew it is taken whole, a bearing between two ways follows a smooth curve through four, its mean is the scene's fog colour, a ring read back half made or with a broken colour is not taken, under the water every bearing is the water's colour, and the ring is as long as the shaders' array (Air.hlsl's FarHazeWays), so a bearing is the same way in both. Whether the ring is the sky over the line is judged on the build's own pictures (tools/views/far/sky_haze.py).
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class FarHazeTests
{
    static Vector4[] Line()
    {
        var line = new Vector4[FarHaze.Ways];
        for (int i = 0; i < FarHaze.Ways; i++)
        {
            float a = i * 2f * Mathf.PI / FarHaze.Ways;
            line[i] = new Vector4(0.4f + 0.2f * Mathf.Cos(a), 0.5f + 0.1f * Mathf.Sin(3f * a), 0.7f + 0.05f * Mathf.Cos(5f * a), 1f);
        }
        return line;
    }

    static FarHaze Drawn()
    {
        var haze = new FarHaze();
        haze.Drawn(Line());
        return haze;
    }

    [Test]
    public void TheRingIsTakenAsTheSkyDrewIt()
    {
        var haze = Drawn();
        var line = Line();
        Assert.That(haze.IsDrawn, Is.True);
        for (int i = 0; i < FarHaze.Ways; i++)
            Assert.That(Mathf.Abs(haze.ring[i].x - line[i].x) + Mathf.Abs(haze.ring[i].y - line[i].y) + Mathf.Abs(haze.ring[i].z - line[i].z), Is.LessThan(1e-6f), $"way {i}");
    }

    [Test]
    public void AStormFarOffLeavesNoEdgeInWhatAWideEyeSeesOfTheLine()
    {
        FarHaze Dark(int wide)
        {
            var line = new Vector4[FarHaze.Ways];
            for (int i = 0; i < FarHaze.Ways; i++) line[i] = i >= 100 && i < 100 + wide ? new Vector4(0.1f, 0.1f, 0.1f, 1f) : new Vector4(1f, 1f, 1f, 1f);
            var haze = new FarHaze();
            haze.Drawn(line);
            return haze;
        }
        float least = 1f, step = 0f;
        var far = Dark(3);
        for (int i = 0; i < FarHaze.Ways; i++)
        {
            least = Mathf.Min(least, far.ring[i].w);
            step = Mathf.Max(step, Mathf.Abs(far.ring[i].w - far.ring[(i + 1) % FarHaze.Ways].w));
        }
        Assert.That(least, Is.GreaterThan(0.95f), "a column of rain four degrees wide");
        Assert.That(step, Is.LessThan(0.015f), "from one bearing to the next");
        Assert.That(Dark(120).ring[160].w, Is.EqualTo(0.1f).Within(1e-4f), "a storm over half the line does darken it");
        var whole = new FarHaze();
        whole.Fill(new Vector3(0.3f, 0.3f, 0.3f));
        Assert.That(whole.ring[7].w, Is.EqualTo(0.3f).Within(1e-4f));
    }

    [Test]
    public void EachBearingIsTheMeanOfItsLooksSideBySide()
    {
        var line = Line();
        var looks = new Vector4[FarHaze.Ways * FarHaze.CloudLooks];
        for (int k = 0; k < FarHaze.CloudLooks; k++)
            for (int i = 0; i < FarHaze.Ways; i++)
            {
                float brighter = 1f + 0.1f * (k - (FarHaze.CloudLooks - 1) * 0.5f);
                looks[k * FarHaze.Ways + i] = new Vector4(line[i].x * brighter, line[i].y * brighter, line[i].z * brighter, 1f);
            }
        var haze = new FarHaze();
        haze.DrawnSideBySide(line);
        Assert.That(haze.IsDrawn, Is.False, "one look a bearing is not enough");
        haze.DrawnSideBySide(looks);
        Assert.That(haze.IsDrawn, Is.True);
        for (int i = 0; i < FarHaze.Ways; i++)
            Assert.That(Mathf.Abs(haze.ring[i].x - line[i].x) + Mathf.Abs(haze.ring[i].y - line[i].y) + Mathf.Abs(haze.ring[i].z - line[i].z), Is.LessThan(1e-5f), $"way {i}");
    }

    [Test]
    public void ARingHalfMadeOrBrokenIsNotTaken()
    {
        var haze = new FarHaze();
        haze.Fill(new Vector3(0.1f, 0.2f, 0.3f));
        haze.Drawn(new Vector4[FarHaze.Ways / 2]);
        var broken = Line();
        broken[7] = new Vector4(float.NaN, 0f, 0f, 1f);
        haze.Drawn(broken);
        broken[7] = new Vector4(-1f, 0f, 0f, 1f);
        haze.Drawn(broken);
        Assert.That(haze.IsDrawn, Is.False);
        Assert.That((haze.Mean - new Vector3(0.1f, 0.2f, 0.3f)).magnitude, Is.LessThan(1e-6f));
    }

    [Test]
    public void TheMeanIsTheRingsMean()
    {
        var haze = Drawn();
        Vector3 sum = Vector3.zero;
        for (int i = 0; i < FarHaze.Ways; i++) sum += haze.At(FarHaze.Way(i));
        Assert.That((sum / FarHaze.Ways - haze.Mean).magnitude, Is.LessThan(1e-5f));
    }

    [Test]
    public void ABearingBetweenTwoWaysFollowsASmoothCurveThroughFour()
    {
        var haze = Drawn();
        for (int i = 0; i < FarHaze.Ways; i++)
        {
            Vector3 Ring(int k) { var c = haze.ring[(k + FarHaze.Ways) % FarHaze.Ways]; return new Vector3(c.x, c.y, c.z); }
            Assert.That((haze.At(FarHaze.Way(i)) - Ring(i)).magnitude, Is.LessThan(1e-5f), $"way {i}");
            float mid = (i + 0.5f) * 2f * Mathf.PI / FarHaze.Ways;
            var m = haze.At(new Vector3(Mathf.Cos(mid), 0.3f, Mathf.Sin(mid)));
            var curve = (Ring(i) * 9f + Ring(i + 1) * 9f - Ring(i - 1) - Ring(i + 2)) / 16f;
            Assert.That((m - curve).magnitude, Is.LessThan(1e-4f), $"way {i}");
        }
    }

    [Test]
    public void UnderTheWaterEveryBearingIsTheWater()
    {
        var haze = new FarHaze();
        var water = new Vector3(0.02f, 0.1f, 0.12f);
        haze.Fill(water);
        for (int b = 0; b < 16; b++)
        {
            float a = b * 22.5f * Mathf.Deg2Rad;
            Assert.That((haze.At(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a))) - water).magnitude, Is.LessThan(1e-6f));
        }
    }

    [Test]
    public void TheRingIsAsLongAsTheShadersReadIt()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", "Air", "Shaders", "Air.hlsl"))) d = d.Parent;
        Assert.That(d, Is.Not.Null);
        var air = File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", "Air", "Shaders", "Air.hlsl"));
        var m = Regex.Match(air, @"static const int FarHazeWays = (\d+);");
        Assert.That(m.Success, "Air.hlsl names its FarHazeWays");
        Assert.That(new FarHaze().ring.Length, Is.EqualTo(int.Parse(m.Groups[1].Value)), "the ring handed to _FarHaze fills the shaders' array");
        Assert.That(FarHaze.WayOf(FarHaze.Way(FarHaze.Ways / 4)), Is.EqualTo(int.Parse(m.Groups[1].Value) / 4f).Within(1e-3f), "a quarter turn is the shaders' quarter of the ring");
    }
}
