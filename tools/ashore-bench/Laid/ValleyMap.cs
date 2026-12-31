// What grows where on the Valley Island (#1770, ValleyLife), as one picture from above in a few seconds: `ashorelaid.dll valley-map <file.ppm> [half, 440]`; the ground in its own colours and light, water blue, tracks brown, great oaks, alders and willows as dots, and the seconds each step took.
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class ValleyMap
{
    public static void Run(string[] args)
    {
        float half = args.Length > 2 ? float.Parse(args[2], CultureInfo.InvariantCulture) : 440f;
        var clock = Stopwatch.StartNew();
        var world = new IslandWorld(new IslandOptions());
        ValleyIsleDress.HandIn(world, "unity/Assets/StreamingAssets/ValleyIsle", true, true);
        double handed = clock.Elapsed.TotalSeconds;
        var plan = world.Valley(1);
        var ground = (RiverGround)plan.made;
        var life = (ValleyLife)plan.planted.living;
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"handed in {handed:0.00} s; {life.grown.tracks.Count} tracks of {life.grown.tracks.Sum(t => t.line.Count) * 2.4f:0} m, {life.drinks.Count} drinking places; {string.Join(", ", life.Stood.GroupBy(t => t.kind).Select(g => g.Key + " " + g.Count()))}"));
        int inside = 0;
        var many = new int[8];
        for (int c = 0; c < life.grows.Length; c++)
            if (ValleyIsleDress.InTheValley(life.land.At(c)) && life.land.v[c] > 0.3f) (inside, many[(int)life.grows[c]]) = (inside + 1, many[(int)life.grows[c]] + 1);
        Console.WriteLine(string.Join(", ", Enum.GetValues<Grows>().Select(g => $"{g} {100 * many[(int)g] / inside}%")));
        const int Wide = 900;
        var px = new byte[Wide * Wide * 3];
        void Put(int x, int y, Color c)
        {
            if (x < 0 || y < 0 || x >= Wide || y >= Wide) return;
            int k = (y * Wide + x) * 3;
            (px[k], px[k + 1], px[k + 2]) = ((byte)(255f * Mathf.Clamp01(c.r)), (byte)(255f * Mathf.Clamp01(c.g)), (byte)(255f * Mathf.Clamp01(c.b)));
        }
        GridRows.Each(Wide, y =>
        {
            for (int x = 0; x < Wide; x++)
            {
                var p = new Vector2((x + 0.5f) / Wide * 2f - 1f, 1f - (y + 0.5f) / Wide * 2f) * half;
                float h = ground.HeightAt(p), e = ground.HeightAt(p + new Vector2(2f, 0f)) - h, n = ground.HeightAt(p + new Vector2(0f, 2f)) - h;
                float light = Mathf.Clamp((1f + e * 0.7f - n * 0.5f) / Mathf.Sqrt(1f + (e * e + n * n) * 0.25f), 0.25f, 1.5f);
                var look = plan.made.GroundAt(p);
                var c = h < 0f || MadeLooks.Water(look) ? new Color(0.25f, 0.45f, 0.6f) : plan.made.LookAt(p) * light;
                var grows = life.At(p).grows;
                if (grows == Grows.Wood && (x + y) % 4 == 0) c = new Color(0.12f, 0.25f, 0.08f);
                if (grows == Grows.Scrub && (x + 2 * y) % 9 == 0) c = new Color(0.45f, 0.35f, 0.1f);
                if (grows == Grows.Reed && y % 3 == 0) c = new Color(0.7f, 0.65f, 0.25f);
                Put(x, y, c);
            }
        });
        (int, int) On(Vector2 p) => ((int)((p.x / half + 1f) * 0.5f * Wide), (int)((1f - p.y / half) * 0.5f * Wide));
        foreach (var t in life.grown.tracks)
            foreach (var p in t.line)
            {
                var (x, y) = On(p);
                for (int k = 0; k < 4; k++) Put(x + k % 2, y + k / 2, new Color(0.45f, 0.25f, 0.1f));
            }
        foreach (var s in life.Stood)
        {
            var (x, y) = On(s.at);
            int r = s.kind == IslandPlant.Oak ? 6 : s.kind == IslandPlant.Willow ? 3 : 2;
            var c = s.kind == IslandPlant.Oak ? new Color(0.9f, 0.2f, 0.1f) : s.kind == IslandPlant.Willow ? new Color(0.7f, 0.95f, 0.5f) : new Color(0.02f, 0.3f, 0.15f);
            for (int k = 0; k < r * r; k++) Put(x + k % r - r / 2, y + k / r - r / 2, c);
        }
        using var to = new BinaryWriter(File.Create(args[1]));
        to.Write(System.Text.Encoding.ASCII.GetBytes($"P6\n{Wide} {Wide}\n255\n"));
        to.Write(px);
    }
}
