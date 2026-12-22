using System.Collections.Generic;
using UnityEngine;

// The experiment's two sheets of swatches: each step of today's chain for every sun, look and height, and the changes tried beside today's, the sky away from and across from the sun.
public static class Sheet
{
    const int Sw = 30, Sh = 16, Label = 86, Head = 22, Scale = 2;

    static void Box(Png png, int x, int y, int w, int h, Vector3 bytes)
    {
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) png.Set(x + i, y + j, (byte)bytes.x, (byte)bytes.y, (byte)bytes.z);
    }

    static void Fill(Png png, byte v)
    {
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < png.width; x++) png.Set(x, y, v, v, v);
    }

    public static void Draw(string path, Chain chain)
    {
        int steps = Chain.StepNames.Length, looks = Program.Bearings.Length * Program.UpDegrees.Length;
        int panelW = Label + steps * Sw + 16, panelH = Head + looks * Sh + 12;
        var suns = new List<(string, Vector3)>(Program.Suns());
        int cols = 4, rows = (suns.Count + cols - 1) / cols;
        int legend = 12 * (steps + 1);
        var png = new Png(cols * panelW, rows * panelH + legend + 8);
        Fill(png, 32);
        for (int k = 0; k < suns.Count; k++)
        {
            var (label, sun) = suns[k];
            int ox = k % cols * panelW, oy = k / cols * panelH;
            var light = chain.LightFor(sun);
            Font.Write(png, ox + 4, oy + 4, "SUN " + label.ToUpperInvariant(), Scale, 230, 230, 230);
            for (int s = 0; s < steps; s++) Font.Write(png, ox + Label + s * Sw + 10, oy + 4, (s + 1).ToString(), Scale, 160, 160, 160);
            int row = 0;
            foreach (var (bearing, around) in Program.Bearings)
                foreach (var up in Program.UpDegrees)
                {
                    int y = oy + Head + row * Sh;
                    Font.Write(png, ox + 4, y + 3, $"{bearing} {up}", Scale, 200, 200, 200);
                    var values = chain.Steps(Program.View(around, up, sun), light);
                    for (int s = 0; s < steps; s++) Box(png, ox + Label + s * Sw, y, Sw - 2, Sh - 2, Chain.Bytes(values[s]));
                    row++;
                }
        }
        int ly = rows * panelH + 4;
        for (int s = 0; s < steps; s++) Font.Write(png, 8, ly + s * 12, $"{s + 1} {Chain.StepNames[s]}", Scale, 220, 220, 220);
        png.Save(path);
    }

    public static void DrawTrials(string path, Chain today, List<Chain> trials)
    {
        var all = new List<Chain> { today };
        all.AddRange(trials);
        var looks = new (float around, float up)[] { (180f, 80f), (180f, 45f), (180f, 20f), (90f, 45f), (0f, 20f) };
        var suns = new List<(string, Vector3)>(Program.Suns());
        int cellW = looks.Length * 22 + 14, nameW = 150, rowH = 40;
        var png = new Png(nameW + suns.Count * cellW + 8, Head + all.Count * rowH + 40);
        Fill(png, 32);
        for (int k = 0; k < suns.Count; k++) Font.Write(png, nameW + k * cellW + 4, 6, "SUN " + suns[k].Item1.ToUpperInvariant(), Scale, 230, 230, 230);
        for (int t = 0; t < all.Count; t++)
        {
            var c = all[t];
            int y = Head + t * rowH;
            Font.Write(png, 4, y + 6, c.name, Scale, 220, 220, 220);
            for (int k = 0; k < suns.Count; k++)
            {
                var sun = suns[k].Item2;
                var light = c.LightFor(sun);
                int x = nameW + k * cellW;
                for (int l = 0; l < looks.Length; l++)
                {
                    var bytes = Chain.Bytes(c.Steps(Program.View(looks[l].around, looks[l].up, sun), light)[^1]);
                    Box(png, x + l * 22, y, 20, 20, bytes);
                }
                var away = Chain.Bytes(c.Steps(Program.View(180f, 45f, sun), light)[^1]);
                Font.Write(png, x, y + 24, $"{Chain.Saturation(away):F2}", Scale, 200, 200, 200);
            }
        }
        Font.Write(png, 4, png.height - 30, "SWATCHES: AWAY 80, AWAY 45, AWAY 20, ACROSS 45, TOWARD 20. NUMBER: SATURATION AWAY 45", Scale, 200, 200, 200);
        png.Save(path);
    }
}
