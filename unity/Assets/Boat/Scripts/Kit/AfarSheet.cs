using System;
using System.Collections.Generic;
using UnityEngine;

// The one picture several buildings seen from afar wear (#1766): every chart of theirs with a margin round it, packed in rows (Pack), and its smaller sizes made by halving in linear light (Mips). It widens before it grows taller than Most, and where even Most by Most is too small every chart is halved (Halvings), so no card refuses it.
public sealed class AfarSheet
{
    public const string Look = "kit.afarsheet";
    public const int Narrowest = 512, Most = 4096, Gutter = 3;

    readonly List<(int wide, int high, Color32[] dots, KitMesh.Skin skin, int from, int to)> laid = new();
    public Color32[][] Mips { get; private set; }

    public Color32[] Pixels => Mips[0];

    public int Wide { get; private set; } = Narrowest;
    public int High { get; private set; }
    public int Halvings { get; private set; }

    public void Take(KitMesh.Skin skin, int from, int to, int wide, int high, Color32[] dots) => laid.Add((wide, high, dots, skin, from, to));

    public void Take(AfarSheet other) => laid.AddRange(other.laid);

    public void Pack()
    {
        var order = new List<int>();
        for (int i = 0; i < laid.Count; i++) order.Add(i);
        order.Sort((a, b) => laid[b].high != laid[a].high ? laid[b].high.CompareTo(laid[a].high) : a.CompareTo(b));
        var at = new (int x, int y)[laid.Count];
        int rows = Rows(order, at);
        while (rows > Most)
        {
            if (Wide < Most) Wide *= 2;
            else Halve();
            rows = Rows(order, at);
        }
        High = 1;
        while (High < rows) High *= 2;
        var pixels = new Color32[Wide * High];
        Array.Fill(pixels, new Color32(128, 110, 80, 255));
        for (int i = 0; i < laid.Count; i++)
        {
            var c = laid[i];
            for (int row = 0; row < c.high; row++) Array.Copy(c.dots, row * c.wide, pixels, (at[i].y + row) * Wide + at[i].x, c.wide);
            for (int v = c.from; v < c.to; v++) c.skin.uvs[v] = new Vector2((c.skin.uvs[v].x + at[i].x) / Wide, (c.skin.uvs[v].y + at[i].y) / High);
        }
        Mipped(pixels);
    }

    int Rows(List<int> order, (int x, int y)[] at)
    {
        int x = 0, y = 0, tall = 0;
        foreach (int i in order)
        {
            if (x + laid[i].wide > Wide) (x, y, tall) = (0, y + tall, 0);
            at[i] = (x, y);
            x += laid[i].wide;
            tall = Mathf.Max(tall, laid[i].high);
        }
        return y + tall;
    }

    void Halve()
    {
        Halvings++;
        for (int i = 0; i < laid.Count; i++)
        {
            var c = laid[i];
            for (int v = c.from; v < c.to; v++) c.skin.uvs[v] *= 0.5f;
            laid[i] = (Mathf.Max(1, c.wide / 2), Mathf.Max(1, c.high / 2), Halved(c.dots, c.wide, c.high), c.skin, c.from, c.to);
        }
    }

    public void Read(int wide, int high, Color32[] pixels)
    {
        (Wide, High) = (wide, high);
        Mipped(pixels);
    }

    void Mipped(Color32[] pixels)
    {
        var mips = new List<Color32[]> { pixels };
        for (int wide = Wide, high = High; wide > 1 || high > 1;)
        {
            mips.Add(Halved(mips[^1], wide, high));
            (wide, high) = (Mathf.Max(1, wide / 2), Mathf.Max(1, high / 2));
        }
        Mips = mips.ToArray();
    }

    static Color32[] Halved(Color32[] from, int wide, int high)
    {
        int w = Mathf.Max(1, wide / 2), h = Mathf.Max(1, high / 2);
        var half = new Color32[w * h];
        Color At(int x, int y) => ((Color)from[Mathf.Min(high - 1, y) * wide + Mathf.Min(wide - 1, x)]).linear;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color a = At(2 * x, 2 * y), b = At(2 * x + 1, 2 * y), c = At(2 * x, 2 * y + 1), d = At(2 * x + 1, 2 * y + 1);
                half[y * w + x] = new Color((a.r + b.r + c.r + d.r) * 0.25f, (a.g + b.g + c.g + d.g) * 0.25f, (a.b + b.b + c.b + d.b) * 0.25f, 1f).gamma;
            }
        return half;
    }
}
