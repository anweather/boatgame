using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

// A made-up round headland with one cliff all round it, broken with a kept set of walls, for the tests of the broken cliffs in play (#1660).
public static class CliffHeadland
{
    public const int N = 101;
    public const float Step = 2f, Half = 100f;

    static string Folder
    {
        get
        {
            var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity/Assets/StreamingAssets"))) at = at.Parent;
            return Path.Combine(at.FullName, "unity/Assets/StreamingAssets", WallSets.FolderName);
        }
    }

    public static BrokenCliffs Made(string rock = "basalt", float tall = 38f, float wide = 9f)
    {
        var h = new float[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                float x = i * Step - Half, z = j * Step - Half, inland = 60f + 6f * BrokenCliffs.Noise(x / 30f, z / 30f, 9) - Mathf.Sqrt(x * x + z * z);
                h[j * N + i] = inland < 0f ? Mathf.Max(-12f, inland * 0.12f) : 0.5f + tall * Mathf.Clamp01((inland - 6f) / wide) + 0.04f * inland;
            }
        return new BrokenCliffs(h, N, Step, Half, 7, WallSets.Of(Folder, rock));
    }

    public static CliffStream Stream(BrokenCliffs of)
    {
        var stream = new CliffStream(of);
        foreach (var key in stream.Coarsest) stream.Standing(key, false);
        foreach (var key in stream.Feet) stream.Standing(key, false);
        return stream;
    }

    public static List<CliffKey> Leaves(BrokenCliffs of, int level)
    {
        var all = new List<CliffKey>();
        foreach (var (x, y, z) in BrokenSkin.Chunks(of, CliffKey.CellOf(level))) all.Add(new CliffKey(level, x, y, z));
        return all;
    }

    public static int Settle(CliffStream stream, Vector3 eye, int most = 4000)
    {
        List<CliffKey> on = new(), off = new();
        for (int frame = 0; frame < most; frame++)
        {
            stream.Look(eye);
            bool asked = false;
            while (stream.Asks(out var key))
            {
                stream.Made(key, false);
                asked = true;
            }
            var job = stream.Next();
            if (job.work == CliffWork.Nothing && !asked) return frame;
            stream.Did(job, on, off);
        }
        return -1;
    }
}
