// The outline of a sleeping hill against the sky from eight bearings, black on white, as an eye 25 km off sees it (brief 407), and what each measures: how wide, how high, how far the top falls from one end to the other, how steep from the shore to the first place of nine tenths of the top.
using System;
using System.IO;
using UnityEngine;

public static class HillOutlines
{
    const int Wide = 640, High = 180;
    const float Off = 25000f, Pixel = 10f;

    public static void Write(string file, SleepingHill hill)
    {
        var page = new byte[Wide * 2 * High * 4 * 3];
        Array.Fill(page, (byte)255);
        for (int n = 0; n < 8; n++)
        {
            float bearing = n * 45f * Mathf.Deg2Rad;
            Vector2 from = new(Mathf.Sin(bearing), Mathf.Cos(bearing)), right = new(-from.y, from.x);
            var top = new float[Wide];
            float shoreAt = 0f, steepest = 0f;
            for (float r = hill.reach; r > 0f; r -= 6f)
            {
                float h = hill.Height(hill.middle + from * r);
                if (shoreAt <= 0f && h > 0f) shoreAt = r;
                if (shoreAt - r > 60f) steepest = Mathf.Max(steepest, h / (shoreAt - r));
            }
            for (int x = 0; x < Wide; x++)
                for (float d = -hill.reach; d < hill.reach; d += 12f)
                    top[x] = Mathf.Max(top[x], hill.Height(hill.middle + right * ((x - Wide / 2) * Pixel * (Off - d) / Off) + from * d) * Off / (Off - d));
            int left = Array.FindIndex(top, h => h > 0f), last = Array.FindLastIndex(top, h => h > 0f);
            float most = 0f, west = 0f, east = 0f;
            for (int x = left; x <= last; x++) most = Mathf.Max(most, top[x]);
            for (int x = left; x <= last; x++) if (top[x] > 0.55f * most) (west, east) = (west == 0f ? top[Mathf.Min(last, x + 8)] : west, top[Mathf.Max(left, x - 8)]);
            Console.WriteLine($"from {n * 45,3}: {(last - left) * Pixel:0} m wide, {most:0} m high, its left end {west:0} m, its right {east:0}; the steepest from the shore {Mathf.Atan(steepest) * Mathf.Rad2Deg:0} degrees");
            for (int x = 0; x < Wide; x++)
                for (int y = 0; y < Mathf.Min(High - 20, top[x] / Pixel); y++)
                {
                    int at = ((n / 2 * High + High - 10 - y) * Wide * 2 + n % 2 * Wide + x) * 3;
                    page[at] = page[at + 1] = page[at + 2] = 0;
                }
        }
        using var f = File.Create(file);
        f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {Wide * 2} {High * 4} 255\n"));
        f.Write(page);
    }
}
