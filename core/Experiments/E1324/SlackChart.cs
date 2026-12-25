// E1324's chart from above: the belts' edge near home, the slack's bounds and where the weed ends, each piece of weed and drift as at least a pixel, the belts' wind as arrows and the places the views are drawn from with how far a weed mat is noticed from the crow's nest; beside it a cut across the edge of the belt's wind, the weed's thickness and how much longer a calm lasts.
using System.Collections.Generic;
using UnityEngine;

public static class SlackChart
{
    public const float Metres = 12f;
    public const int Half = 300, Rows = 1000, Graph = 320;

    public static void Draw(string path, WindBelts belts, SlackWeed weed, List<Piece> pieces, float edgeY, (Vector2 at, string label)[] marks, float noticed, int seed, PaceSettings pace)
    {
        var png = new Png(2 * Half + Graph, Rows);
        float top = edgeY + Rows * 0.5f * Metres;
        Vector2 At(int x, int y) => new((x - Half) * Metres, top - y * Metres);
        for (int y = 0; y < Rows; y++)
            for (int x = 0; x < 2 * Half; x++)
            {
                var at = At(x, y);
                float fe = belts.FromEdge(at);
                var c = Color.Lerp(new Color(0.06f, 0.2f, 0.33f), new Color(0.12f, 0.3f, 0.42f), belts.SlackShare(at));
                if (Mathf.Abs(fe - WindBelts.Slack) < Metres * 0.5f && (y / 6) % 2 == 0) c = new Color(0.7f, 0.8f, 0.9f);
                if (Mathf.Abs(fe - WindBelts.Slack - SlackWeed.Fades) < Metres * 0.5f && (y / 3) % 3 == 0) c = new Color(0.9f, 0.75f, 0.3f);
                if (fe < Metres * 0.5f) c = Color.white;
                SlackViews.Put(png, x, y, c);
            }
        foreach (var p in pieces)
        {
            int x = Mathf.RoundToInt(p.at.x / Metres + Half), y = Mathf.RoundToInt((top - p.at.y) / Metres);
            int n = Mathf.Max(1, Mathf.RoundToInt(p.length / Metres));
            var way = SlackWeed.Compass(p.turn);
            for (int k = 0; k < n; k++)
            {
                float s = n == 1 ? 0f : (k / (float)(n - 1) - 0.5f) * p.length / Metres;
                if (x + way.x * s < 2 * Half) SlackViews.Put(png, Mathf.RoundToInt(x + way.x * s), Mathf.RoundToInt(y - way.y * s), p.kind.colour * 1.25f);
            }
        }
        for (int y = 60; y < Rows; y += 160)
            for (int x = 60; x < 2 * Half; x += 160) Arrow(png, x, y, belts.BeltWind(At(x, y)));
        foreach (var (at, label) in marks)
        {
            int x = Mathf.RoundToInt(at.x / Metres + Half), y = Mathf.RoundToInt((top - at.y) / Metres);
            Ring(png, x, y, noticed / Metres, Color.white);
            Ring(png, x, y, 3f, Color.white);
            Font.Write(png, x + 8, y - 4, label, 2, 255, 255, 255);
        }
        Font.Write(png, 6, 6, "SEED 1  X = 0 IS HOME  1 PX = 12 M", 2, 255, 255, 255);
        Font.Write(png, 6, Rows / 2 - 14, "BELTS EDGE", 2, 255, 255, 255);
        float f = WindBelts.Slack / Metres, g = (WindBelts.Slack + SlackWeed.Fades) / Metres;
        Font.Write(png, 6, Mathf.RoundToInt(Rows / 2 - f) - 14, "SLACK 1.5 KM", 2, 190, 210, 230);
        Font.Write(png, 6, Mathf.RoundToInt(Rows / 2 - g) - 14, "WEED ENDS 2.5 KM", 2, 230, 190, 80);
        Font.Write(png, 6, Rows - 20, (belts.Trade(At(0, Rows - 1)) ? "TRADE BELT" : "RETURN BELT") + " (HOME SIDE)", 2, 255, 255, 255);
        Font.Write(png, 6, 26, belts.Trade(At(0, 0)) ? "TRADE BELT" : "RETURN BELT", 2, 255, 255, 255);
        Profile(png, belts, weed, top, seed, pace);
        png.Save(path);
    }

    static void Profile(Png png, WindBelts belts, SlackWeed weed, float top, int seed, PaceSettings pace)
    {
        int x0 = 2 * Half;
        for (int y = 0; y < Rows; y++)
            for (int x = x0; x < x0 + Graph; x++) SlackViews.Put(png, x, y, new Color(0.1f, 0.1f, 0.1f));
        int left = x0 + 20, span = Graph - 40;
        for (int k = 0; k <= 3; k++)
            for (int y = 40; y < Rows; y += 2) SlackViews.Put(png, left + k * span / 3, y, new Color(0.3f, 0.3f, 0.3f));
        Font.Write(png, left - 2, 8, "0", 2, 200, 200, 200);
        Font.Write(png, left + span - 14, 8, "3", 2, 200, 200, 200);
        Font.Write(png, left, 22, "WIND LEVEL", 2, 255, 255, 255);
        int was = -1, wasW = -1, wasC = -1;
        for (int y = 40; y < Rows; y++)
        {
            var at = new Vector2(0f, top - y * SlackChart.Metres);
            int lv = left + Mathf.RoundToInt(belts.BeltLevel(at) / 3f * span);
            int w = left + Mathf.RoundToInt(weed.Thickness(at) * span * 2f / 3f);
            int c = left + Mathf.RoundToInt((1f + Calm.LongerBy * Calm.Slack(seed, at, pace)) * span / 3f);
            Line(png, was, lv, y, Color.white);
            Line(png, wasW, w, y, new Color(0.95f, 0.75f, 0.25f));
            if (y % 4 < 2) Line(png, wasC, c, y, new Color(0.4f, 0.85f, 0.95f));
            was = lv;
            wasW = w;
            wasC = c;
        }
        Font.Write(png, left, Rows - 52, "WHITE: BELT WIND", 2, 255, 255, 255);
        Font.Write(png, left, Rows - 36, "GOLD: WEED (2/3 = THICKEST)", 2, 240, 190, 64);
        Font.Write(png, left, Rows - 20, "BLUE: CALM LASTS X (1/3 = 1)", 2, 100, 216, 240);
    }

    static void Line(Png png, int from, int to, int y, Color c)
    {
        if (from < 0) from = to;
        for (int x = Mathf.Min(from, to); x <= Mathf.Max(from, to); x++) { SlackViews.Put(png, x, y, c); SlackViews.Put(png, x + 1, y, c); }
    }

    static void Ring(Png png, int x, int y, float r, Color c)
    {
        int n = Mathf.Max(16, Mathf.RoundToInt(r * 6f));
        for (int k = 0; k < n; k++)
        {
            float a = k * Mathf.PI * 2f / n;
            SlackViews.Put(png, Mathf.RoundToInt(x + r * Mathf.Cos(a)), Mathf.RoundToInt(y + r * Mathf.Sin(a)), c);
        }
    }

    static void Arrow(Png png, int x, int y, Vector2 wind)
    {
        float len = Mathf.Clamp(wind.magnitude * 4f, 0f, 60f);
        if (len < 2f) return;
        var d = wind.normalized;
        for (float s = -len / 2f; s <= len / 2f; s += 0.5f) SlackViews.Put(png, Mathf.RoundToInt(x + d.x * s), Mathf.RoundToInt(y - d.y * s), new Color(0.85f, 0.9f, 1f));
        var tip = new Vector2(x + d.x * len / 2f, y - d.y * len / 2f);
        var back = new Vector2(-d.x, d.y);
        var side = new Vector2(back.y, -back.x);
        for (float s = 0f; s <= 7f; s += 0.5f)
        {
            SlackViews.Put(png, Mathf.RoundToInt(tip.x + (back.x + side.x * 0.6f) * s), Mathf.RoundToInt(tip.y + (back.y + side.y * 0.6f) * s), new Color(0.85f, 0.9f, 1f));
            SlackViews.Put(png, Mathf.RoundToInt(tip.x + (back.x - side.x * 0.6f) * s), Mathf.RoundToInt(tip.y + (back.y - side.y * 0.6f) * s), new Color(0.85f, 0.9f, 1f));
        }
    }
}
