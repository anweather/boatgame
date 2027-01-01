using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

// A rock close to the eye keeps its bumps far from home (#1819), by the shaders' own 32-bit sums: the slope of its grain worked out from its place in the world comes to no number past some 12 km, where that place is the same from one dot of the picture to the next, and a dot with no number is drawn black (Land.shader had it so until 667); from where it lies to the eye, and its grain from its own island, it is what it is at home. The leaves cut from their sheet and the drifting ice take their faces the same way.
public class StoneFarFromHomeTests
{
    const float Dot = 0.0007f;
    const int Side = 48;

    static float Hash(float x, float y)
    {
        static float Frac(float v) => (float)(v - Mathf.Floor(v));
        float a = Frac((float)(x * 0.1031f)), b = Frac((float)(y * 0.1030f)), d = (float)((float)(a * (float)(b + 33.33f)) + (float)(b * (float)(a + 33.33f)));
        (a, b) = ((float)(a + d), (float)(b + d));
        return Frac((float)((float)(a + b) * b));
    }

    static float Noise(float x, float y)
    {
        float i = Mathf.Floor(x), j = Mathf.Floor(y), fx = (float)(x - i), fy = (float)(y - j), u = fx * fx * (3f - 2f * fx), v = fy * fy * (3f - 2f * fy);
        return Mathf.Lerp(Mathf.Lerp(Hash(i, j), Hash(i + 1f, j), u), Mathf.Lerp(Hash(i, j + 1f), Hash(i + 1f, j + 1f), u), v);
    }

    static float StoneNoise(Vector3 p, float scale, Vector3 w) =>
        Noise((float)(p.z * scale) + 3f, (float)(p.y * scale) + 3f) * w.x + Noise((float)(p.x * scale) + 11f, (float)(p.z * scale) + 11f) * w.y + Noise((float)(p.x * scale) + 23f, (float)(p.y * scale) + 23f) * w.z;

    static float High(Vector3 p, Vector3 w) => 0.16f * StoneNoise(p, 2.3f, w) + 0.05f * StoneNoise(p, 7f, w);

    static readonly Vector3 N = new Vector3(0.5f, 0.6f, -0.62f).normalized;

    static Vector3 On(Vector3 from, int i, int j)
    {
        var right = Vector3.Cross(Vector3.up, N).normalized;
        var up = Vector3.Cross(N, right);
        return from + right * (i * Dot) + up * (j * Dot);
    }

    static Vector3 Bent(Func<int, int, Vector3> grain, Func<int, int, Vector3> place, int i, int j, bool kept)
    {
        var w = new Vector3(N.x * N.x * N.x * N.x, N.y * N.y * N.y * N.y, N.z * N.z * N.z * N.z);
        w /= w.x + w.y + w.z;
        float high = High(grain(i, j), w), dx = High(grain(i + 1, j), w) - high, dy = High(grain(i, j + 1), w) - high;
        Vector3 across = place(i + 1, j) - place(i, j), up = place(i, j + 1) - place(i, j), r1 = Vector3.Cross(up, N), r2 = Vector3.Cross(N, across);
        float area = Vector3.Dot(across, r1);
        if (kept && area == 0f) return N;
        var bent = Mathf.Abs(area) * N - Math.Sign(area) * (dx * r1 + dy * r2);
        return bent / (float)Math.Sqrt(Vector3.Dot(bent, bent));
    }

    static (int lost, float mostOff) Seen(float far, bool mended)
    {
        var island = new Vector3(far, 0f, -far * 0.7f);
        var local = new Vector3(31.7f, 2.2f, -18.4f);
        var eye = island + local + N * 0.6f;
        Vector3 World(int i, int j) => island + On(local, i, j);
        var corner = World(0, 0) - eye;
        Func<int, int, Vector3> grain = mended ? (i, j) => On(local, i, j) : World, place = mended ? (i, j) => On(corner, i, j) : World;
        int lost = 0;
        float most = 0f;
        for (int i = 0; i < Side; i++)
            for (int j = 0; j < Side; j++)
            {
                var n = Bent(grain, place, i, j, mended);
                if (float.IsNaN(n.x) || float.IsNaN(n.y) || float.IsNaN(n.z)) lost++;
                else most = Mathf.Max(most, (n - Bent((a, b) => On(local, a, b), (a, b) => On(default, a, b), i, j, true)).magnitude);
            }
        return (lost, most);
    }

    [Test]
    public void ARockHasItsBumpsHoweverFarFromHome([Values(0f, 12000f, 40000f, 80000f)] float far)
    {
        var (lost, most) = Seen(far, true);
        Assert.AreEqual(0, lost);
        Assert.Less(most, 0.05f);
    }

    [Test]
    public void FromItsPlaceInTheWorldItWentBlackInSpecks([Values(12000f, 40000f, 80000f)] float far) => Assert.Greater(Seen(far, false).lost, Side * Side / 20);

    static string Shader(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", file));
    }

    [Test]
    public void TheShadersTakeASlopeFromTheEye()
    {
        string land = Shader("Land/Shaders/Land.shader");
        StringAssert.Contains("RockClose(lerp(_Rock.rgb, input.made.rgb, saturate(input.made.a)), float3(qm.x, p.y, qm.y),", land, "a loose rock's grain is not from its own island");
        StringAssert.Contains("float rockPixel = max(length(ddx(input.fromEye)), length(ddy(input.fromEye)))", land);
        string loose = Shader("Land/Shaders/RockClose.hlsl").Replace("ddx(fromEye)", "").Replace("ddy(fromEye)", "");
        foreach (string of in new[] { "ddx", "ddy", "fwidth" }) StringAssert.DoesNotContain(of, loose, "a loose rock's bumps are leant by its noise's own slope (667), not by the dots beside it");
        foreach (string file in new[] { "Land/Shaders/Land.shader", "Look/Shaders/CutLeaf.shader", "Ice/Shaders/IceDrift.shader", "Land/Shaders/BrokenCliff.shader", "Land/Shaders/CliffRock.shader", "Look/Shaders/ForestTree.shader" })
        {
            string said = Shader(file);
            foreach (string of in new[] { "ddx(p)", "ddx(input.positionWS)", "ddx(at)", "ddx(input.trueWS)" }) StringAssert.DoesNotContain(of, said, file);
        }
    }
}
