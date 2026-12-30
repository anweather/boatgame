using System;
using System.Collections.Generic;
using UnityEngine;

// The little picture one chart of a shape seen from afar wears (#1766): what was told of each of its dots (Told), each dot's colour answered for the facing the shape has there (Painted), what nobody saw filled from beside it (Spread) and the margin of a band that goes round taken from its other end (Joined).
public sealed class AfarPicture
{
    static readonly Vector3 Unseen = new(0.1f, 0.08f, 0.05f), Dark = new(0.0024f, 0.002f, 0.0016f);

    readonly AfarShape.Chart chart;
    readonly AfarTold[] told;
    readonly int wide, high, suns;
    readonly Vector3[] dots;
    readonly bool[] known, knownWere;
    readonly AfarRoom room;

    public AfarPicture(AfarShape.Chart chart, int suns = AfarLight.Few, AfarRoom room = null)
    {
        (this.suns, this.room) = (suns, room);
        this.chart = chart;
        told = new AfarTold[chart.wide * chart.high];
        wide = chart.wide + 2 * AfarSheet.Gutter;
        high = chart.high + 2 * AfarSheet.Gutter;
        dots = new Vector3[wide * high];
        known = new bool[wide * high];
        knownWere = new bool[wide * high];
    }

    public AfarTold Told(Vector2 on) => told[Mathf.Clamp((int)on.y, 0, chart.high - 1) * chart.wide + Mathf.Clamp((int)on.x, 0, chart.wide - 1)] ??= room?.looks.Told() ?? new AfarTold(suns);

    int Dot(int x, int y) => (y + AfarSheet.Gutter) * wide + x + AfarSheet.Gutter;

    public void Painted(Vector2[] on, Func<int, Vector3> facing) => Painted(on, facing, Vector3.one);

    public void Painted(Vector2[] on, Func<int, Vector3> facing, Vector3 times)
    {
        for (int t = 1; t + 1 < on.Length; t++)
        {
            var flat = new AfarTriangle(on[0], on[t], on[t + 1]);
            if (Mathf.Abs(flat.twice) > 1e-6f) Painted(flat, facing(0), facing(t), facing(t + 1), times);
        }
    }

    void Painted(AfarTriangle flat, Vector3 a, Vector3 b, Vector3 c, Vector3 times)
    {
        var (x0, x1, y0, y1) = flat.Within(chart.wide, chart.high);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                var shares = flat.Shares(x, y);
                if (!AfarTriangle.Holds(shares) || told[y * chart.wide + x] is not { Known: true } of) continue;
                dots[Dot(x, y)] = AfarLight.Times(of.Answer((a * shares.x + b * shares.y + c * shares.z).normalized), times);
                known[Dot(x, y)] = true;
            }
    }

    public Vector3 Colour(Vector2 on) => chart.dark ? Dark : dots[Dot(Mathf.Clamp((int)on.x, 0, chart.wide - 1), Mathf.Clamp((int)on.y, 0, chart.high - 1))];

    public void Blank() => Array.Fill(known, false);

    public void Sharpened(float by)
    {
        if (Array.IndexOf(known, true) < 0) return;
        while (Spread())
        {
        }
        var were = (Vector3[])dots.Clone();
        for (int at = 0; at < dots.Length; at++)
            if (Beside(known, at % wide, at / wide, were) is { } around) dots[at] = Vector3.Min(Vector3.one, Vector3.Max(Vector3.zero, were[at] + (were[at] - around) * by));
        for (int at = 0; at < dots.Length; at++) dots[at] = dots[Dot(Mathf.Clamp(at % wide - AfarSheet.Gutter, 0, chart.wide - 1), Mathf.Clamp(at / wide - AfarSheet.Gutter, 0, chart.high - 1))];
    }

    public (int wide, int high, Color32[] dots) Whole(Vector3 facing)
    {
        if (Array.IndexOf(known, true) < 0)
        {
            var instead = new AfarTold(suns);
            foreach (var one in told)
                if (one != null) instead.Add(one);
            Array.Fill(dots, chart.dark ? Dark : instead.Known ? instead.Answer(facing) : Unseen);
            Array.Fill(known, true);
        }
        if (chart.round) Joined();
        while (Spread())
        {
        }
        return (wide, high, Array.ConvertAll(dots, d => (Color32)new Color(Mathf.Clamp01(d.x), Mathf.Clamp01(d.y), Mathf.Clamp01(d.z), 1f).gamma));
    }

    void Joined()
    {
        void Same(int to, int from) => (dots[to], known[to]) = (dots[from], known[from]);
        for (int y = 0; y < chart.high; y++)
            for (int k = 0; k < AfarSheet.Gutter; k++)
            {
                Same(Dot(-1 - k, y), Dot(chart.wide - 1 - k % chart.wide, y));
                Same(Dot(chart.wide + k, y), Dot(k % chart.wide, y));
            }
    }

    bool Spread()
    {
        var were = knownWere;
        Array.Copy(known, were, known.Length);
        bool left = false;
        for (int at = 0; at < dots.Length; at++)
        {
            if (were[at]) continue;
            left = true;
            if (Beside(were, at % wide, at / wide, dots) is not { } colour) continue;
            dots[at] = colour;
            known[at] = true;
        }
        return left;
    }

    Vector3? Beside(bool[] were, int x, int y, Vector3[] of)
    {
        var sum = Vector3.zero;
        int count = 0;
        for (int j = Mathf.Max(0, y - 1); j <= Mathf.Min(high - 1, y + 1); j++)
            for (int i = Mathf.Max(0, x - 1); i <= Mathf.Min(wide - 1, x + 1); i++)
            {
                if (!were[j * wide + i]) continue;
                sum += of[j * wide + i];
                count++;
            }
        return count == 0 ? null : sum / count;
    }
}
