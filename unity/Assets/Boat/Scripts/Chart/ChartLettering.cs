using System.Collections.Generic;
using UnityEngine;

// The settlements visited and the names learned on the chart (H10): huts for a village and more within a ring for a city, and each name lettered in strokes under its place, left out where it would fall over another or the border.
public static class ChartLettering
{
    static readonly Dictionary<char, string> Letters = new()
    {
        ['A'] = "062046 1333",
        ['E'] = "40000646 0333",
        ['I'] = "2026 0040 0646",
        ['O'] = "103041453616050110",
        ['U'] = "000516364540",
        ['K'] = "0006 400346",
        ['M'] = "0600234046",
        ['N'] = "06004640",
        ['P'] = "06003041423303",
        ['R'] = "06003041423303 2346",
        ['T'] = "0040 2026",
        ['V'] = "002640",
        ['H'] = "0006 4046 0343",
        ['L'] = "000646",
        ['F'] = "400006 0333",
        ['G'] = "41301001051636454323",
        ['W'] = "0016233640",
        ['S'] = "4030100102334445363606",
        ['B'] = "0006 003041423303 3344453606",
        ['C'] = "4130100105163645",
        ['D'] = "0006 003041453606",
        ['J'] = "4045361605",
        ['Q'] = "103041453616050110 3346",
        ['X'] = "0046 4006",
        ['Y'] = "0023 4023 2326",
        ['Z'] = "00400646",
    };

    internal static void Places(Chart chart, ChartCanvas cv, System.Func<float, float> PX, System.Func<float, float> PY, List<SheetBox> boxes)
    {
        int g = cv.look.glyph;
        foreach (var p in chart.visited.Values)
        {
            float x = PX(p.x), y = PY(p.y);
            int huts = p.city ? 5 : 3;
            for (int k = 0; k < huts; k++)
            {
                float hx = x + (k - (huts - 1) * 0.5f) * g * 1.1f, hy = y + (k % 2 == 0 ? 0f : -g * 0.5f);
                cv.Triangle(new Vector2(hx - g * 0.55f, hy), new Vector2(hx + g * 0.55f, hy), new Vector2(hx, hy - g), 0.85f);
                cv.Line(hx - g * 0.4f, hy, hx - g * 0.4f, hy + g * 0.5f, 1.2f, 0.85f);
                cv.Line(hx + g * 0.4f, hy, hx + g * 0.4f, hy + g * 0.5f, 1.2f, 0.85f);
            }
            if (p.city)
                for (int k = 0; k < 48; k++)
                {
                    float a = k / 48f * 2f * Mathf.PI;
                    cv.Dot(x + Mathf.Cos(a) * g * 3.6f, y - g * 0.2f + Mathf.Sin(a) * g * 2.2f, 0.9f, 0.8f);
                }
            boxes.Add(new SheetBox(Mathf.RoundToInt(x - g * 3), Mathf.RoundToInt(y - g * 1.5f), g * 6, g * 3));
        }
    }

    internal static void Names(Chart chart, ChartCanvas cv, float mpp, System.Func<float, float> PX, System.Func<float, float> PY, Dictionary<long, float> grown)
    {
        var taken = new List<SheetBox>();
        int size = cv.look.letter;
        foreach (var p in chart.visited.Values)
        {
            float below = size * 1.2f;
            foreach (var island in chart.islands.Values)
                if (Mathf.Abs(p.x - island.x) < island.half && Mathf.Abs(p.y - island.y) < island.half)
                    below = Mathf.Max(below, (island.y - p.y + island.width * 0.5f * grown[island.key]) / mpp + size * 0.6f);
            Label(cv, chart.NameOf(p).ToUpperInvariant(), PX(p.x), PY(p.y) + below, size + 2, taken, true);
        }
        foreach (var island in chart.islands.Values)
        {
            if (!island.named || chart.Settled(island)) continue;
            float below = Mathf.Max(island.width * 0.5f * grown[island.key] / mpp, 3f) + size * 0.6f;
            Label(cv, chart.NameOf(island).ToUpperInvariant(), PX(island.x), PY(island.y) + below, size, taken, false);
        }
    }

    public const float LetterWide = 5.2f, LetterHigh = 6f;

    public static List<(Vector2 from, Vector2 to)> StrokesOf(string text)
    {
        var all = new List<(Vector2, Vector2)>();
        for (int c = 0; c < text.Length; c++)
        {
            if (!Letters.TryGetValue(char.ToUpperInvariant(text[c]), out var strokes)) continue;
            Vector2 At(string stroke, int k) => new(c * LetterWide + stroke[k] - '0', LetterHigh - stroke[k + 1] + '0');
            foreach (var stroke in strokes.Split(' '))
                for (int k = 2; k + 1 < stroke.Length; k += 2) all.Add((At(stroke, k - 2), At(stroke, k)));
        }
        return all;
    }

    static void Label(ChartCanvas cv, string text, float x, float y, int size, List<SheetBox> taken, bool red)
    {
        float scale = size / 6f, advance = 5.2f * scale;
        float width = text.Length * advance - scale;
        var box = new SheetBox(Mathf.RoundToInt(x - width * 0.5f) - 4, Mathf.RoundToInt(y) - 3, Mathf.RoundToInt(width) + 8, size + 6);
        if (box.xMin < cv.look.border || box.xMax > cv.w - cv.look.border || box.yMin < cv.look.border || box.yMax > cv.h - cv.look.border) return;
        foreach (var t in taken)
            if (t.Overlaps(box)) return;
        taken.Add(box);
        float left = x - width * 0.5f;
        for (int c = 0; c < text.Length; c++)
        {
            if (!Letters.TryGetValue(text[c], out var strokes)) continue;
            float ox = left + c * advance, oy = y + 0.6f * ChartDrawing.Noise(c * 0.7f, x * 0.01f);
            foreach (var stroke in strokes.Split(' '))
                for (int k = 2; k + 1 < stroke.Length; k += 2)
                    cv.Line(ox + (stroke[k - 2] - '0') * scale, oy + (stroke[k - 1] - '0') * scale, ox + (stroke[k] - '0') * scale, oy + (stroke[k + 1] - '0') * scale, Mathf.Max(1.2f, scale * 0.55f), 0.95f, red);
        }
    }
}
