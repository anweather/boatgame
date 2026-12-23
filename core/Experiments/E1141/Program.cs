using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// Experiment #1141: should the heaped clouds' base sit at about 600 m in damp trade-wind air, where now it is 1500 m everywhere? Draws the game's fair-weather clouds at both bases from the deck and a hilltop, measures how high a base 10 km off stands, how wide the heaps are for their height and what each march costs, and tries a base from the seed's own damp. Run: dotnet run -c Release --project core/Experiments/E1141 -- <folder> [angles heaps damp views].
public static class Program
{
    const float Deck = 1.8f, Wheel = 6.7f, Hill = 165f;
    const float Fair = 0.35f, DampAir = 0.8f, DampDeck = 0.3f;
    static readonly float[] Bases = { 1500f, 1000f, 600f };

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args.Length > 0 ? args[0] : ".";
        var parts = args.Skip(1).ToArray();
        bool Do(string part) => parts.Length == 0 || parts.Contains(part);
        Directory.CreateDirectory(folder);
        if (Do("angles")) Write(folder, "angles.md", Angles());
        if (Do("heaps")) Write(folder, "heaps.md", Heaps());
        if (Do("damp")) Write(folder, "damp.md", Damp.Table());
        if (Do("views")) Write(folder, "views.md", Views(folder));
    }

    static void Write(string folder, string name, IEnumerable<string> lines)
    {
        using var file = new StreamWriter(Path.Combine(folder, name)) { NewLine = "\n", AutoFlush = true };
        foreach (var l in lines)
        {
            file.WriteLine(l);
            Console.WriteLine(l);
        }
        Console.WriteLine();
    }

    static float Up(float height, float eye, float far) => Mathf.Atan((height - eye) / far - far / (2f * View.Radius)) * Mathf.Rad2Deg;

    static IEnumerable<string> Angles()
    {
        yield return "How many degrees above the level a cloud's base stands, over the world's drawn curve (its radius " + $"{View.Radius / 1000f:0} km), and how far off a base looks if its watcher takes it for a real trade cumulus (600 m):";
        yield return "";
        yield return "| base | eye | 5 km off | 10 km off | 20 km off | 40 km off | one 10 km off looks | the farthest base over the horizon |";
        yield return "|---|---|---|---|---|---|---|---|";
        foreach (var (what, height) in new[] { ("ours, 1500 m", 1500f), ("1000 m", 1000f), ("real, highest: 700 m", 700f), ("600 m", 600f), ("real, lowest: 500 m", 500f) })
            foreach (var (name, eye) in new[] { ("raft's deck", Deck), ("ship's wheel", Wheel), ("hilltop, 165 m", Hill) })
            {
                float ten = Up(height, eye, 10000f), d = 100f;
                while (Up(600f, eye, d) > ten) d += 10f;
                float past = Mathf.Sqrt(2f * eye * View.Radius) + Mathf.Sqrt(2f * height * View.Radius);
                yield return $"| {what} | {name} | {Up(height, eye, 5000f):0.0} | {ten:0.0} | {Up(height, eye, 20000f):0.0} | {Up(height, eye, 40000f):0.0} | {d / 1000f:0.0} km | {past / 1000f:0} km |";
            }
    }

    static IEnumerable<string> Heaps()
    {
        const int n = 480;
        const float cell = 125f;
        yield return "The heaps at their base over 60 km of sea (each patch of cloud whose own body is a tenth solid or more, its width that of a circle as large), and how wide one overhead looks:";
        yield return "";
        yield return "| the damp | sky covered | heaps | width, median (a tenth to nine tenths) | looks at a 1500 m base | at 600 m | thickness, median, 1500 m base | 600 m |";
        yield return "|---|---|---|---|---|---|---|---|";
        var clouds = new CloudTrial();
        foreach (float damp in new[] { 0.35f, 0.5f, 0.65f })
        {
            var on = new bool[n * n];
            var top = new float[n * n];
            System.Threading.Tasks.Parallel.For(0, n, y =>
            {
                for (int x = 0; x < n; x++)
                {
                    var c = clouds.Over(new Vector2(x, y) * cell, damp, 0f);
                    on[y * n + x] = c.solid * Mathf.Lerp(2.2f, 1.3f, c.type) > 0.25f && c.top > 0.012f;
                    top[y * n + x] = c.top;
                }
            });
            var widths = new List<float>();
            var thick = new List<float>();
            var todo = new Stack<int>();
            int covered = on.Count(b => b);
            for (int i = 0; i < on.Length; i++)
            {
                if (!on[i]) continue;
                int size = 0;
                float high = 0f;
                on[i] = false;
                todo.Push(i);
                while (todo.Count > 0)
                {
                    int k = todo.Pop(), x = k % n, y = k / n;
                    size++;
                    high = Mathf.Max(high, top[k]);
                    foreach (var (a, b) in new[] { (x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1) })
                        if (a >= 0 && b >= 0 && a < n && b < n && on[b * n + a])
                        {
                            on[b * n + a] = false;
                            todo.Push(b * n + a);
                        }
                }
                if (size < 4) continue;
                widths.Add(2f * Mathf.Sqrt(size * cell * cell / Mathf.PI));
                thick.Add(high);
            }
            widths.Sort();
            thick.Sort();
            float w = widths[widths.Count / 2], t = thick[thick.Count / 2];
            string Looks(float b) => $"{2f * Mathf.Atan(0.5f * w / b) * Mathf.Rad2Deg:0} deg";
            yield return $"| {damp} | {100f * covered / (n * n):0}% | {widths.Count} | {w / 1000f:0.0} km ({widths[widths.Count / 10] / 1000f:0.0} to {widths[widths.Count * 9 / 10] / 1000f:0.0}) | {Looks(1500f)} | {Looks(600f)} | {t * 9500f:0} m | {t * 10400f:0} m |";
        }
    }

    static IEnumerable<string> Views(string folder)
    {
        const int W = 480, H = 270;
        yield return "| view | base | the sky's cloud: 0 to 5 degrees up | 5 to 15 | 15 to 30 | steps of the march a pixel | pixels that run out of steps |";
        yield return "|---|---|---|---|---|---|---|";
        foreach (var (sky, damp, deck) in new[] { ("fair", Fair, 0f), ("damp", DampAir, DampDeck) })
        {
            var sheet = new Png(2 * W + 10, 4 * (H + 26));
            int row = 0;
            foreach (var (place, eye) in new[] { ("deck", Deck), ("hill", Hill) })
                foreach (float hour in new[] { 10f, 17f })
                {
                    int col = 0;
                    foreach (float height in new[] { 1500f, 600f })
                    {
                        var v = View.Draw(new CloudTrial { cloudBase = height }, eye, hour, damp, deck, 200f, 14f, W, H);
                        v.Into(sheet, col * (W + 10), row * (H + 26) + 22);
                        Font.Write(sheet, col * (W + 10) + 4, row * (H + 26) + 5, $"{sky} {place} {hour:0} H  BASE {height:0} M".ToUpperInvariant(), 2, 255, 255, 255);
                        string Between(float a, float b)
                        {
                            float sum = 0f, k = 0f;
                            for (int y = 0; y < H; y++)
                            {
                                float e = 14f + Mathf.Atan((H * 0.5f - (y + 0.5f)) / (H * 0.5f) * Mathf.Tan(View.Fov * 0.5f * Mathf.Deg2Rad)) * Mathf.Rad2Deg;
                                if (e < a || e >= b) continue;
                                for (int x = W / 4; x < W * 3 / 4; x++)
                                {
                                    sum += v.cover[y * W + x];
                                    k++;
                                }
                            }
                            return $"{100f * sum / k:0}%";
                        }
                        yield return $"| {sky}, {place}, {hour:0} h | {height:0} m | {Between(0f, 5f)} | {Between(5f, 15f)} | {Between(15f, 30f)} | {v.steps:0} | {100f * v.ranOut:0}% |";
                        col++;
                    }
                    row++;
                }
            sheet.Save(Path.Combine(folder, $"sheet-{sky}.png"));
        }
    }
}
