// The sheet of grey balls (#1136): a 0.18 grey ball seen across the sun, the sun to the right, a column a sun height and a row a light, each ball's brightest spot brought to the same brightness so only the fall into shade differs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class Sheet
{
    const int Ball = 150, Gap = 16, Left = 250, Top = 44;
    const float Brightest = 0.6f;

    static byte Screen(float linear)
    {
        float c = Mathf.Clamp01(linear);
        return (byte)Mathf.RoundToInt(255f * (c <= 0.0031308f ? c * 12.92f : 1.055f * Mathf.Pow(c, 1f / 2.4f) - 0.055f));
    }

    public static void Draw(string path, List<(string name, List<Light> lights)> rows)
    {
        int cols = rows[0].lights.Count;
        var png = new Png(Left + cols * (Ball + Gap), Top + rows.Count * (Ball + Gap + 14));
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < png.width; x++) png.Set(x, y, 70, 70, 70);
        for (int c = 0; c < cols; c++)
            Font.Write(png, Left + c * (Ball + Gap) + 8, 14, string.Format(CultureInfo.InvariantCulture, "SUN {0:0} UP", rows[0].lights[c].High), 2, 235, 235, 235);
        for (int r = 0; r < rows.Count; r++)
        {
            int y0 = Top + r * (Ball + Gap + 14);
            var words = rows[r].name.ToUpperInvariant().Split('/');
            for (int i = 0; i < words.Length; i++) Font.Write(png, 10, y0 + 50 + i * 20, words[i], 2, 235, 235, 235);
            for (int c = 0; c < cols; c++) One(png, Left + c * (Ball + Gap), y0, rows[r].lights[c]);
        }
        png.Save(path);
    }

    static void One(Png png, int x0, int y0, Light l)
    {
        var flat = new Vector3(l.way.x, 0f, l.way.z).normalized;
        var toEye = Vector3.Cross(flat, Vector3.up);
        var on = new Vector3[Ball * Ball];
        for (int y = 0; y < Ball; y++)
            for (int x = 0; x < Ball; x++)
            {
                float u = (x + 0.5f) / Ball * 2f - 1f, v = 1f - (y + 0.5f) / Ball * 2f, rr = u * u + v * v;
                if (rr < 1f) on[y * Ball + x] = l.On(flat * u + Vector3.up * v + toEye * Mathf.Sqrt(1f - rr));
            }
        float most = on.Max(Light.Lum);
        for (int i = 0; i < on.Length; i++)
            if (on[i] != Vector3.zero)
            {
                var c = on[i] * (Brightest / most);
                png.Set(x0 + i % Ball, y0 + i / Ball, Screen(c.x), Screen(c.y), Screen(c.z));
            }
        Font.Write(png, x0 + 8, y0 + Ball + 4, string.Format(CultureInfo.InvariantCulture, "GROUND {0:0.0}", Program.Of(l).ground), 1, 235, 235, 235);
    }
}
