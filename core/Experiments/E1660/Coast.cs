// A long straight coast of one rock, looked at from a boat 150 m off (#1660): how deep the wall is broken at every metre of it as a picture 3 km long, then every stretch of 32 m by 32 m compared with every other, as it lies and mirrored, to find the same rock come round again.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Coast
{
    const int Long = 3000, Tall = 40, Patch = 32;

    public static BrokenCliffs Straight(string walls, string rock, out float half)
    {
        const float step = 4f;
        half = 1600f;
        int n = 801;
        var h = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float x = i * step - half, z = j * step - half, inland = z + 14f * BrokenCliffs.Noise(x / 170f, 0f, 3);
                h[j * n + i] = inland < 0f ? Mathf.Max(-8f, inland * 0.3f) : 52f * Mathf.Clamp01(inland / 14f) + 0.02f * inland;
            }
        return new BrokenCliffs(h, n, step, half, 11, WallSets.Of(walls, rock));
    }

    public static int Run(string walls, string rock, string picture = null)
    {
        var of = Straight(walls, rock, out float half);
        int wide = Long;
        var deep = new float[Tall * wide];
        Parallel.For(0, wide, () => new BrokenCliffs.Seen(), (i, state, seen) =>
        {
            float x = i - wide / 2, front = -14f * BrokenCliffs.Noise(x / 170f, 0f, 3);
            for (int y = 0; y < Tall; y++)
            {
                float up = 9f + y, z = front + 14f * up / 52f - 1f;
                float at = z;
                while (at < z + 17f && of.At(new Vector3(x, up, at), seen, out _) == RockSide.Air) at += 0.5f;
                deep[y * wide + i] = at - z;
            }
            return seen;
        }, _ => { });
        Console.WriteLine($"{rock}: broken {deep.Average():0.0} m deep on average");
        if (picture != null)
        {
            using var f = System.IO.File.Create(picture);
            f.Write(System.Text.Encoding.ASCII.GetBytes($"P5 {wide} {Tall} 255\n"));
            for (int y = Tall - 1; y >= 0; y--)
                for (int x = 0; x < wide; x++) f.WriteByte((byte)(255 - Mathf.Min(255, (int)(deep[y * wide + x] * 15f))));
        }
        const int each = 8, few = Patch / 2;
        var patches = new List<(int x, int y, float[] v)>();
        float[] Cut(int x, int y, bool mirrored)
        {
            var v = new float[few * few];
            for (int b = 0; b < few; b++)
                for (int a = 0; a < few; a++) v[b * few + a] = deep[(y + 2 * b) * wide + (mirrored ? x + Patch - 1 - 2 * a : x + 2 * a)];
            float mean = v.Average(), size = Mathf.Sqrt(v.Sum(d => (d - mean) * (d - mean)));
            if (size < few * 0.6f) return null;
            for (int k = 0; k < v.Length; k++) v[k] = (v[k] - mean) / size;
            return v;
        }
        for (int x = 0; x + Patch < wide; x += 16) if (Cut(x, 4, false) is { } v) patches.Add((x, 4, v));
        var others = new List<(int x, int y, bool m, float[] v)>();
        for (int y = 0; y + Patch <= Tall; y += 4)
            for (int x = 0; x + Patch < wide; x += 2)
                foreach (bool m in new[] { false, true }) if (Cut(x, y, m) is { } v) others.Add((x, y, m, v));
        var best = new (float like, int x, int y, bool m)[patches.Count];
        Parallel.For(0, patches.Count, k =>
        {
            var p = patches[k];
            foreach (var o in others)
            {
                if (Math.Abs(o.x - p.x) < Patch + each) continue;
                float dot = 0f;
                for (int c = 0; c < p.v.Length; c++) dot += p.v[c] * o.v[c];
                if (dot > best[k].like) best[k] = (dot, o.x, o.y, o.m);
            }
        });
        var likes = best.Select(b => b.like).OrderByDescending(v => v).ToArray();
        Console.WriteLine($"  {patches.Count} stretches of 32 m: the likeness of each to its nearest twin elsewhere is {likes[likes.Length / 2]:0.00} in the middle, {likes[likes.Length / 20]:0.00} for the twentieth most alike, {likes[0]:0.00} at most; {likes.Count(l => l > 0.8f)} have a twin over 0.8, {likes.Count(l => l > 0.7f)} over 0.7");
        foreach (int k in Enumerable.Range(0, best.Length).OrderByDescending(k => best[k].like).Take(4)) Console.WriteLine($"    {patches[k].x - wide / 2} m and {best[k].x - wide / 2} m, {(best[k].m ? "mirrored" : "as it lies")}, {best[k].y - 4} m higher: {best[k].like:0.00}");
        return 0;
    }
}
