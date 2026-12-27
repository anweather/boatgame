using System;
using UnityEngine;

// A painting of the kit worked out and pressed small for the graphics card with no Unity object, so all of it can be done on a worker (#1785): its pixels, every smaller level and their blocks (BlockPacked, opaque, half the bytes). Its brightness is brought to one mean known beforehand (Held, in linear light), channel by channel: the wall that waits for it wears that mean, its material's tint is worked out from it at once, and the wall keeps its colour when the picture comes.
public static class PaintingPacked
{
    public const float Held = 0.35f;

    public static Color Mean => new(Held, Held, Held, 1f);

    public static int Levels(int wide, int high)
    {
        int levels = 1;
        while (Math.Max(wide, high) >> levels > 0) levels++;
        return levels;
    }

    public static byte[] Of(KitPainting p) => BlockPacked.Packed(Lit(p.Pixels(), p.width, p.height), p.width, p.height, true);

    public static Color[][] Lit(Color[] pixels, int wide, int high)
    {
        var sum = Vector3.zero;
        var all = new Color[Levels(wide, high)][];
        all[0] = new Color[pixels.Length];
        LowWork.For(0, high, y =>
        {
            for (int k = y * wide; k < (y + 1) * wide; k++) all[0][k] = pixels[k].linear;
        });
        foreach (var c in all[0]) sum += new Vector3(c.r, c.g, c.b) / pixels.Length;
        Vector3 by = new(Held / Mathf.Max(1e-4f, sum.x), Held / Mathf.Max(1e-4f, sum.y), Held / Mathf.Max(1e-4f, sum.z));
        LowWork.For(0, high, y =>
        {
            for (int k = y * wide; k < (y + 1) * wide; k++) all[0][k] = new Color(all[0][k].r * by.x, all[0][k].g * by.y, all[0][k].b * by.z, 1f);
        });
        for (int m = 1; m < all.Length; m++) all[m] = Halved(all[m - 1], Math.Max(1, wide >> (m - 1)), Math.Max(1, high >> (m - 1)));
        return all;
    }

    static Color[] Halved(Color[] from, int wide, int high)
    {
        int w = Math.Max(1, wide / 2), h = Math.Max(1, high / 2);
        var into = new Color[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int x0 = Math.Min(x * 2, wide - 1), x1 = Math.Min(x * 2 + 1, wide - 1), y0 = Math.Min(y * 2, high - 1) * wide, y1 = Math.Min(y * 2 + 1, high - 1) * wide;
                Color a = from[y0 + x0], b = from[y0 + x1], c = from[y1 + x0], d = from[y1 + x1];
                into[y * w + x] = new Color((a.r + b.r + c.r + d.r) * 0.25f, (a.g + b.g + c.g + d.g) * 0.25f, (a.b + b.b + c.b + d.b) * 0.25f, 1f);
            }
        return into;
    }
}
