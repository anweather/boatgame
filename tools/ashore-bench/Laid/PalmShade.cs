// How much of a palm the sun meets first, still and swaying (614), and how alike the shade of a palm's lighter shape is to its whole one's (602): both laid from the sun at 9, 12 and 17 h in dots as wide as a square of the sun's shadow has them, softened as the shader reads them, and held against each other. `palm-shade <dot in metres>`.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class PalmShade
{
    public static int Said(int seed, float dot)
    {
        for (int i = 0; i < PalmPlan.Shapes; i++)
        {
            float height = PalmPlan.Height(i);
            Mesh whole = PalmShape.Build(PalmPlan.Seed(seed, i), height), plain = PalmShape.Build(PalmPlan.Seed(seed, i), height, PalmShape.Detail.Plain);
            var said = new List<string>();
            foreach (float hour in new[] { 9f, 12f, 17f })
            {
                var sun = Sky.SunDirection(hour, 15f);
                float[] a = Soft(Laid(whole, sun, dot, out int n), n), b = Soft(Laid(plain, sun, dot, out _), n);
                float all = a.Sum(), off = a.Zip(b, (x, y) => Mathf.Abs(x - y)).Sum();
                said.Add($"{hour} h: {100f * b.Sum() / all:0}% as much shade, {100f * off / all:0}% of it elsewhere");
            }
            foreach (float hour in new[] { 9f, 12f, 17f }) said.Add($"{hour} h: the sun meets {Met(whole, Ways(hour, 0f)):0}% of it first, {Met(whole, Ways(hour, 6f)):0}% with 6 degrees of sway, {Met(whole, Ways(hour, 12f)):0}% with 12");
            Console.WriteLine($"palm {i}: {Tris(whole)} and {Tris(plain)} triangles; {string.Join("; ", said)}");
        }
        return 0;
    }

    static List<Vector3> Ways(float hour, float sway)
    {
        var sun = Sky.SunDirection(hour, 15f);
        var ways = new List<Vector3> { sun };
        for (int k = 0; k < 8 && sway > 0f; k++) ways.Add(Quaternion.AngleAxis(sway, Quaternion.Euler(0f, k * 45f, 0f) * Vector3.right) * sun);
        return ways;
    }

    static float Met(Mesh whole, List<Vector3> ways)
    {
        var tris = PalmStand.OneSided(whole.triangles[0].ToArray(), whole.triangles[1].ToArray());
        var met = SunMeets.First(new[] { new SunMeets.Part(whole.vertices.ToArray(), new Vector3[whole.vertices.Count()], tris) }, ways);
        return 100f * met[0].Count(x => x) / met[0].Length;
    }

    static int Tris(Mesh m)
    {
        int[] trunk = m.triangles[0].ToArray(), fronds = m.triangles[1].ToArray();
        return PalmStand.OneSided(trunk, fronds).Length / 3;
    }

    static float[] Laid(Mesh m, Vector3 light, float dot, out int n)
    {
        const float Wide = 26f;
        n = (int)(Wide / dot);
        var into = new float[n * n];
        Vector3 right = Vector3.Cross(Vector3.up, light).normalized, up = Vector3.Cross(light, right);
        float half = n * 0.5f;
        var at = m.vertices.Select(v => new Vector2(Vector3.Dot(v, right) / dot + half, Vector3.Dot(v - Vector3.up * 4f, up) / dot + half)).ToArray();
        foreach (var tris in new[] { m.triangles[0].ToArray(), m.triangles[1].ToArray() })
            for (int t = 0; t < tris.Length; t += 3)
            {
                Vector2 a = at[tris[t]], b = at[tris[t + 1]], c = at[tris[t + 2]];
                float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
                if (Mathf.Abs(area) < 1e-6f) continue;
                for (int y = Mathf.Max(0, (int)Mathf.Min(a.y, Mathf.Min(b.y, c.y))); y <= Mathf.Min(n - 1, Mathf.Max(a.y, Mathf.Max(b.y, c.y))); y++)
                    for (int x = Mathf.Max(0, (int)Mathf.Min(a.x, Mathf.Min(b.x, c.x))); x <= Mathf.Min(n - 1, Mathf.Max(a.x, Mathf.Max(b.x, c.x))); x++)
                    {
                        float u = ((c.x - b.x) * (y + 0.5f - b.y) - (c.y - b.y) * (x + 0.5f - b.x)) / area, v = ((a.x - c.x) * (y + 0.5f - c.y) - (a.y - c.y) * (x + 0.5f - c.x)) / area;
                        if (u >= 0f && v >= 0f && u + v <= 1f) into[y * n + x] = 1f;
                    }
            }
        return into;
    }

    static float[] Soft(float[] from, int n)
    {
        float[] tent = { 1f, 2f, 3f, 4f, 3f, 2f, 1f };
        float[] Once(float[] of, int step)
        {
            var into = new float[of.Length];
            for (int k = 3 * step; k < of.Length - 3 * step; k++)
                for (int d = -3; d <= 3; d++) into[k] += of[k + d * step] * tent[d + 3] / 16f;
            return into;
        }
        return Once(Once(from, 1), n);
    }
}
