// A map of one sleeping hill from above (brief 407), lit from the north-west: its heights by shade, the sea, the tarn, the holes, the springs, a line each 100 m, and the city's hall and its ways where the greatest has them.
using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public static class HillMap
{
    public static void Write(string file, SleepingHill hill, int wide, Vector2 middle, float half)
    {
        var rgb = new byte[wide * wide * 3];
        float step = 2f * half / wide;
        var h = new float[(wide + 1) * (wide + 1)];
        Parallel.For(0, wide + 1, j =>
        {
            for (int i = 0; i <= wide; i++) h[j * (wide + 1) + i] = hill.Height(middle + new Vector2(-half + i * step, half - j * step));
        });
        Parallel.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                int k = j * (wide + 1) + i;
                float at = h[k], gx = (h[k + 1] - at) / step, gy = (at - h[k + wide + 1]) / step;
                var n = new Vector3(-gx, 1f, -gy).normalized;
                float lit = Mathf.Clamp01(0.25f + 0.85f * Vector3.Dot(n, new Vector3(-0.5f, 0.62f, 0.6f)));
                var p = middle + new Vector2(-half + (i + 0.5f) * step, half - (j + 0.5f) * step);
                float slope = Mathf.Sqrt(gx * gx + gy * gy);
                Color c = at < 0f ? Color.Lerp(new Color(0.35f, 0.62f, 0.68f), new Color(0.1f, 0.25f, 0.4f), -at / 20f) : hill.InLake(p) ? new Color(0.2f, 0.4f, 0.55f) : Color.Lerp(Color.Lerp(new Color(0.32f, 0.42f, 0.22f), new Color(0.55f, 0.46f, 0.38f), at / hill.peak), new Color(0.78f, 0.77f, 0.72f), SleepingHill.Eased(0.6f, 1.1f, slope)) * lit * 1.3f;
                if (at > 0f && Mathf.Floor(at / 100f) != Mathf.Floor(h[k + 1] / 100f)) c *= 0.55f;
                if (at >= 0f && hill.SpringOff(p) < step) c = new Color(0.2f, 0.5f, 0.9f);
                if (hill.cape != null && (p - HillCape.Hall).magnitude is var off && Mathf.Abs(off - 150f) < step) c = new Color(1f, 0f, 0f);
                int o = (j * wide + i) * 3;
                rgb[o] = (byte)(Mathf.Clamp01(c.r) * 255f);
                rgb[o + 1] = (byte)(Mathf.Clamp01(c.g) * 255f);
                rgb[o + 2] = (byte)(Mathf.Clamp01(c.b) * 255f);
            }
        });
        using var f = File.Create(file);
        f.Write(System.Text.Encoding.ASCII.GetBytes($"P6\n{wide} {wide}\n255\n"));
        f.Write(rgb);
    }
}
