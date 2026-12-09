// The test ground seen from straight above without the Editor (C143's overnight rounds): its heights lit from the north-west as a hillshade, tinted by its look and with the water blue, half a metre a pixel, and the time its heights took; testground <png>.
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using UnityEngine;

public static class TestGroundTool
{
    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "testground.png";
        var timer = Stopwatch.StartNew();
        TestGround.Height(200f, 300f);
        Console.WriteLine($"heights ready in {timer.Elapsed.TotalSeconds:0.00} s");
        const float step = 0.5f;
        int n = (int)(TestGround.Size / step);
        var h = new float[(n + 1) * (n + 1)];
        Parallel.For(0, n + 1, j =>
        {
            for (int i = 0; i <= n; i++) h[j * (n + 1) + i] = TestGround.Height(i * step, j * step);
        });
        var picture = new Picture(n, n);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        float deepest = 0f;
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float y = h[j * (n + 1) + i];
                float dx = (h[j * (n + 1) + i + 1] - y) / step, dz = (h[(j + 1) * (n + 1) + i] - y) / step;
                var normal = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(normal, light)) * 0.85f + 0.15f;
                float cut = TestGround.Gullied(i * step, j * step);
                if (cut < deepest) deepest = cut;
                float r = 0.55f, g = 0.62f, b = 0.4f;
                if (y < TestGround.Water) { r = 0.25f; g = 0.35f; b = 0.55f; }
                picture.Set(i, n - 1 - j, r * lit, g * lit, b * lit);
            }
        });
        picture.Save(into);
        Console.WriteLine($"{into}: {n} x {n}, the deepest cut {deepest:0.00} m, {timer.Elapsed.TotalSeconds:0.00} s");
        return 0;
    }
}
