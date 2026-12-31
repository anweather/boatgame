// How much of what throws a village's shade the sun meets first (602, SunMeets): `where <seed> --sun-meets <hours>` cuts ShadeCells' shapes down to it for a stretch of the day round each hour, says what is left at each fineness, and leaves the cells so cut for the counting that follows.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class SunMeetsSaid
{
    static List<SunMeets.Part> Parts(ShadeCells shade, int level) => shade.cells.SelectMany((c, k) => new SunMeets.Part[] { new(c.shapes[level].at, c.shapes[level].ways, c.shapes[level].tris, k), new(c.shapes[level].at, c.shapes[level].ways, c.shapes[level].sheets, k) }).ToList();

    public static void Said(ShadeCells shade, string hours, float latitude)
    {
        var always = Parts(shade, ShadeCells.From.Length);
        if (hours == "day")
        {
            for (int l = 0; l <= ShadeCells.From.Length; l++)
            {
                var parts = Parts(shade, l);
                var clock = System.Diagnostics.Stopwatch.StartNew();
                var left = Enumerable.Range(0, 12).Select(s => SunMeets.First(parts, Enumerable.Range(0, SunStretches.WaysOf(s)).Select(k => Sky.SunDirection(6f + s + Mathf.Clamp(k / (SunStretches.WaysOf(s) - 1f), s == 0 ? 0.1f : 0f, s == 11 ? 0.9f : 1f), latitude)).ToList(), always).Sum(m => m.LongCount(x => x))).ToList();
                Console.WriteLine($"level {l}: {string.Join(" ", left)}; {clock.Elapsed.TotalSeconds:0.00} s, {parts.Sum(p => p.at.Length)} corners");
            }
            return;
        }
        foreach (string word in hours.Split(','))
            foreach (var (wide, ways) in new[] { (15f, SunStretches.WaysOf((int)(float.Parse(word, CultureInfo.InvariantCulture) - SunStretches.Rises))) })
            {
                float hour = float.Parse(word, CultureInfo.InvariantCulture);
                var clock = System.Diagnostics.Stopwatch.StartNew();
                var light = Enumerable.Range(0, ways).Select(k => Sky.SunDirection(hour + (ways == 1 ? 0f : wide * (k / (ways - 1f) - 0.5f)) / 15f, latitude)).ToList();
                var left = new List<string>();
                for (int l = 0; l <= ShadeCells.From.Length; l++)
                {
                    var parts = Parts(shade, l);
                    var met = SunMeets.First(parts, light, always);
                    left.Add($"{met.Sum(m => m.LongCount(x => x))} of {parts.Sum(p => p.tris.Length / 3)}");
                }
                var checkedWith = Parts(shade, 0);
                var kept = SunMeets.First(checkedWith, light, always);
                var between = new List<string>();
                foreach (float off in new[] { 0f, 1.25f, 2.5f, 3.75f, 6.25f })
                {
                    var (differ, all) = Differs(checkedWith, kept, Sky.SunDirection(hour + off / 15f, latitude));
                    between.Add($"{off}: {1e6 * differ / all:0} in a million");
                }
                if (ways > 1) Console.WriteLine($"  dots of the shadow another so many degrees on: {string.Join(", ", between)}");
                Console.WriteLine($"{hour} h, {wide} degrees by {ways} ways: {string.Join("; ", left)}; {clock.Elapsed.TotalSeconds:0.00} s");
            }
    }

    static (long differ, long all) Differs(List<SunMeets.Part> parts, bool[][] kept, Vector3 light)
    {
        const float Fine = 0.01f;
        const float Told = 0.02f;
        Vector3 right = Vector3.Cross(Vector3.up, light).normalized, up = Vector3.Cross(light, right);
        var on = parts.Select(p => p.at.Select(q => new Vector3(Vector3.Dot(q, right), Vector3.Dot(q, up), Vector3.Dot(q, light))).ToArray()).ToList();
        var used = parts.Select((p, k) => (p, k)).SelectMany(x => x.p.tris.Select(t => on[x.k][t])).ToList();
        float left = used.Min(q => q.x), foot = used.Min(q => q.y);
        int wide = (int)((used.Max(q => q.x) - left) / Fine) + 2, high = (int)((used.Max(q => q.y) - foot) / Fine) + 2;
        float[] Laid(bool all)
        {
            var into = new float[(long)wide * high];
            Array.Fill(into, float.MinValue);
            System.Threading.Tasks.Parallel.For(0, 16, band =>
            {
                int from = high * band / 16, to = high * (band + 1) / 16;
                for (int p = 0; p < parts.Count; p++)
                    for (int t = 0; t < parts[p].tris.Length; t += 3)
                    {
                        if (!all && !kept[p][t / 3]) continue;
                        Vector3 At(int c)
                        {
                            var q = on[p][parts[p].tris[t + c]];
                            return new Vector3((q.x - left) / Fine, (q.y - foot) / Fine, q.z);
                        }
                        Vector3 a = At(0), b = At(1), c = At(2);
                        float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
                        if (Mathf.Abs(area) < 1e-6f || p % 2 == 1 && area < 0f) continue;
                        int y0 = Mathf.Max(from, Mathf.CeilToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)) - 0.5f)), y1 = Mathf.Min(to - 1, Mathf.FloorToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y)) - 0.5f));
                        int x0 = Mathf.CeilToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - 0.5f), x1 = Mathf.FloorToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)) - 0.5f);
                        for (int y = y0; y <= y1; y++)
                            for (int x = x0; x <= x1; x++)
                            {
                                float px = x + 0.5f, py = y + 0.5f, u = ((c.x - b.x) * (py - b.y) - (c.y - b.y) * (px - b.x)) / area, v = ((a.x - c.x) * (py - c.y) - (a.y - c.y) * (px - c.x)) / area;
                                if (u < 0f || v < 0f || u + v > 1f) continue;
                                float z = u * a.z + v * b.z + (1f - u - v) * c.z;
                                if (z > into[y * wide + x]) into[y * wide + x] = z;
                            }
                    }
            });
            return into;
        }
        var (whole, cut) = (Laid(true), Laid(false));
        long differ = 0, any = 0;
        for (int k = 0; k < whole.Length; k++)
        {
            if (whole[k] == float.MinValue) continue;
            any++;
            if (whole[k] - cut[k] > Told) differ++;
        }
        return (differ, any);
    }
}
