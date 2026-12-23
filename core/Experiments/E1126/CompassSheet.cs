using System;
using System.IO;
using System.Linq;
using UnityEngine;

// The star compass's sheet for the curator (#1598): a picture a seed, where each group rises (above the line) and sets (below) round home's horizon, bright in the dark and dim and without a number by day, over the four quarters at midnight from 0 to 30 degrees up with each group numbered; the numbers' names and hours are printed. Run by e1126 <folder> compass.
public static class CompassSheet
{
    const int Quarter = 640, High = 226, Left = 12, Ring = 150;
    const float Home = NightStars.HomeLatitude, Step = 0.02f, UpTo = 30f;
    static readonly string[] Quarters = { "N", "E", "S", "W" };

    public static int Draw(string folder, int[] seeds)
    {
        foreach (int seed in seeds)
        {
            var groups = StarCompass.Groups(seed);
            var png = new Png(Quarter * 2 + 8 + Left * 2, Ring + (High + 14) * 2);
            Horizon(png, seed, groups);
            for (int q = 0; q < 4; q++) LowSky(png, seed, groups, q, Left + q % 2 * (Quarter + 8), Ring + q / 2 * (High + 14));
            png.Save(Path.Combine(folder, $"star-compass-seed{seed}.png"));
        }
        return 0;
    }

    static bool Dark(float hour) => Mathf.Abs(Mathf.DeltaAngle(0f, hour * 15f)) / 15f <= StarCompass.HalfNight;

    static void Horizon(Png png, int seed, StarCompass.Group[] groups)
    {
        int wide = Quarter * 2 + 8, mid = 84;
        Console.WriteLine($"seed {seed}");
        Font.Write(png, Left, 4, $"seed {seed}: where each star group rises (above) and sets (below) round home's horizon; bright = in the dark, dim = by day", 1, 255, 255, 255);
        for (int x = 0; x < wide; x++) png.Set(Left + x, mid, 90, 90, 110);
        for (int k = 0; k <= 8; k++)
        {
            for (int y = -4; y <= 4; y++) png.Set(Left + k * wide / 8, mid + y, 200, 200, 200);
            if (k % 2 == 0) Font.Write(png, Mathf.Min(Left + k * wide / 8 + 3, Left + wide - 8), mid + 3, Quarters[k / 2 % 4], 1, 255, 255, 255);
        }
        for (int i = 0; i < groups.Length; i++)
        {
            string said = "";
            float before = NightStars.Altitude(NightStars.ToWorld(groups[i].place, 0f, Home));
            for (int n = 1; n <= 1200; n++)
            {
                float h = n * Step, up = NightStars.Altitude(NightStars.ToWorld(groups[i].place, h, Home));
                if (before < 0f != up < 0f)
                {
                    float at = h - Step * up / (up - before), bearing = NightStars.Bearing(NightStars.ToWorld(groups[i].place, at, Home));
                    bool rising = up >= 0f, dark = Dark(at);
                    said += $", {(rising ? "rises" : "sets")} {at:F1} h at {bearing:F0}{(dark ? " in the dark" : "")}";
                    var c = StarCompass.Tint(groups[i].stars[0].hue) * (dark ? 255f : 80f);
                    int x = Left + (int)(bearing / 360f * wide);
                    for (int y = 6; y < 22; y++)
                        for (int dx = 0; dx < 2; dx++) png.Set(x + dx, rising ? mid - y : mid + y, (byte)c.x, (byte)c.y, (byte)c.z);
                    if (dark) Font.Write(png, x - 3, rising ? mid - 32 - i % 2 * 10 : mid + 25 + i % 2 * 10, $"{i + 1}", 1, 255, 255, 255);
                }
                before = up;
            }
            Console.WriteLine($"  {i + 1,2} {groups[i].Name}{said}");
        }
    }

    static void LowSky(Png png, int seed, StarCompass.Group[] groups, int q, int ox, int oy)
    {
        Font.Write(png, ox + 2, oy + 2, $"{Quarters[q]} at midnight, 0-{UpTo:F0} deg up", 1, 255, 255, 255);
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Quarter; x++)
            {
                float up = Up(y), k = 1f - up / UpTo;
                if (up < 0f) png.Set(ox + x, oy + 12 + y, 6, 12, 20);
                else png.Set(ox + x, oy + 12 + y, (byte)(8 + 10 * k), (byte)(12 + 12 * k), (byte)(28 + 16 * k));
            }
        foreach (var s in NightStars.All(seed)) Star(png, s, StarCompass.Tint(StarCompass.Hue.White), q, ox, oy);
        for (int i = 0; i < groups.Length; i++)
        {
            foreach (var s in groups[i].stars.Reverse()) Star(png, s.star, StarCompass.Tint(s.hue), q, ox, oy);
            if (!On(groups[i].place, q, out float px, out float py)) continue;
            for (int a = 0; a < 90; a++)
            {
                float t = a * Mathf.PI / 45f;
                int x = (int)(px + 15f * Mathf.Cos(t)), y = (int)(py + 15f * Mathf.Sin(t));
                if (x >= 0 && x < Quarter && y >= 0 && y < High) png.Set(ox + x, oy + 12 + y, 80, 200, 80);
            }
            Font.Write(png, ox + (int)Mathf.Min(px + 18f, Quarter - 14f), oy + 9 + (int)py, $"{i + 1}", 1, 120, 230, 120);
        }
    }

    static float Up(float y) => UpTo - y * (UpTo + 2f) / High;

    static bool On(Vector3 place, int q, out float px, out float py)
    {
        var d = NightStars.ToWorld(place, 0f, Home);
        float up = NightStars.Altitude(d), off = Mathf.DeltaAngle(q * 90f, NightStars.Bearing(d));
        px = (off + 45f) / 90f * Quarter;
        py = (UpTo - up) / (UpTo + 2f) * High;
        return up >= 0f && up <= UpTo && Mathf.Abs(off) <= 45f;
    }

    static void Star(Png png, NightStars.Star s, Vector3 tint, int q, int ox, int oy)
    {
        if (!On(s.place, q, out float px, out float py)) return;
        float low = Mathf.Clamp01(NightStars.ToWorld(s.place, 0f, Home).y * 6f + 0.1f), bright = s.Shine * low * 0.5f, sigma = 0.6f + 0.25f * Mathf.Sqrt(s.Shine);
        for (int y = Mathf.Max(0, (int)py - 4); y <= Mathf.Min(High - 1, (int)py + 4); y++)
            for (int x = Mathf.Max(0, (int)px - 4); x <= Mathf.Min(Quarter - 1, (int)px + 4); x++)
            {
                float g = Mathf.Min(1f, bright * Mathf.Exp(-((x - px) * (x - px) + (y - py) * (y - py)) / (2f * sigma * sigma)));
                if (g < 0.05f) continue;
                var was = png.Get(ox + x, oy + 12 + y);
                png.Set(ox + x, oy + 12 + y, (byte)Mathf.Min(255f, was.x + tint.x * 255f * g), (byte)Mathf.Min(255f, was.y + tint.y * 255f * g), (byte)Mathf.Min(255f, was.z + tint.z * 255f * g));
            }
    }
}
