using System.Collections.Generic;
using UnityEngine;

// The castle island's running water (#1823): each stream the long ages left, its bed cut a little into the ground and its surface never rising on the way down; the greatest one led through the pond, in over a fall and out by the weir; the channel from the western stream along the top of the fields. Before people the streams run where they always did.
public sealed class CastleWaters
{
    public readonly CastleShape shown = new();
    public readonly List<(Vector2 at, Vector2 along, float high, CastleIsleWay way, int station)> crossings = new();
    readonly CastleIsleLand land;

    public CastleWaters(CastleIsleLand land)
    {
        this.land = land;
        foreach (var s in land.worn.streams.all)
        {
            if (s.many < 40) continue;
            var line = new List<Vector2>();
            for (int k = 0; k < s.many; k++) line.Add(land.worn.Station(s, k));
            Cut(land.before, line, false);
            var runs = new List<List<Vector2>> { new() };
            foreach (var p in line)
            {
                if (CastleIsleLand.PondOff(p) > 0.4f) runs[^1].Add(p);
                else if (runs[^1].Count > 0) runs.Add(new List<Vector2>());
            }
            foreach (var r in runs) if (r.Count > 3) Cut(land.high, r, true);
        }
        Channel();
        Pond();
    }

    void Cut(float[] ground, List<Vector2> line, bool drawn)
    {
        int n = line.Count;
        var high = new float[n];
        float was = 1e9f;
        for (int k = 0; k < n; k++)
        {
            float low = 1e9f;
            foreach (float r in new[] { -1.2f, 0f, 1.2f }) low = Mathf.Min(low, CastleIsleLand.Read(ground, line[k] + Side(line, k) * r));
            was = high[k] = Mathf.Min(was - 0.004f, Mathf.Max(low - 0.22f, -0.6f));
            if (drawn && CastleIsleLand.PondOff(line[k]) < 1.6f) was = high[k] = k < 3 ? CastleIslePlan.WaterHigh : Mathf.Max(CastleIslePlan.WaterHigh + 0.02f, high[k]);
        }
        for (int k = 0; k < n; k++)
        {
            float half = Mathf.Lerp(0.55f, 1.35f, k / (float)n);
            for (int j = -5; j <= 5; j++)
                for (int i = -5; i <= 5; i++)
                {
                    int x = Mathf.RoundToInt(line[k].x) + i + CastleIsleLand.Wide / 2, y = Mathf.RoundToInt(line[k].y) + j + CastleIsleLand.Wide / 2, c = y * CastleIsleLand.Wide + x;
                    float off = (CastleIsleLand.At(x, y) - line[k]).magnitude - half;
                    ground[c] = Mathf.Min(ground[c], high[k] - 0.34f + Mathf.Max(0f, off) * Mathf.Max(0f, off) * 0.42f + Mathf.Max(0f, off) * 0.12f);
                }
        }
        if (drawn) Ribbon(line, high, 0.75f, 1.75f);
    }

    static Vector2 Side(List<Vector2> line, int k)
    {
        var d = (line[Mathf.Min(k + 1, line.Count - 1)] - line[Mathf.Max(k - 1, 0)]).normalized;
        return new Vector2(-d.y, d.x);
    }

    void Ribbon(List<Vector2> line, float[] high, float from, float to)
    {
        float run = 0f;
        int last = -1;
        for (int k = 0; k < line.Count; k++)
        {
            if (k > 0) run += (line[k] - line[k - 1]).magnitude;
            float half = Mathf.Lerp(from, to, k / (float)line.Count), fall = k > 0 ? (high[k - 1] - high[k]) / (line[k] - line[k - 1]).magnitude : 0f;
            var side = Side(line, k) * half;
            var d = new Vector3(-Side(line, k).y, 0f, Side(line, k).x);
            var n = (Vector3.up - d * Mathf.Min(fall, 2f)).normalized;
            int first = shown.at.Count;
            shown.Corner(new Vector3(line[k].x - side.x, high[k], line[k].y - side.y), n, new Vector2(-half, -run), CastleStuff.Fall, Color.white);
            shown.Corner(new Vector3(line[k].x + side.x, high[k], line[k].y + side.y), n, new Vector2(half, -run), CastleStuff.Fall, Color.white);
            if (last >= 0)
            {
                shown.Tri(last, last + 1, first + 1);
                shown.Tri(last, first + 1, first);
            }
            last = first;
        }
    }

    public void Cross()
    {
        foreach (var w in land.plan.ways)
            foreach (var s in land.worn.streams.all)
            {
                if (s.many < 40) continue;
                int best = -1;
                float near = 1.4f;
                for (int k = 3; k < w.at.Length - 3; k++)
                    for (int q = 0; q < s.many; q++)
                    {
                        var p = land.worn.Station(s, q);
                        float d = (p - w.at[k]).magnitude;
                        if (d >= near || CastleIsleLand.PondOff(p) < 3f) continue;
                        near = d;
                        best = k;
                    }
                if (best >= 0) crossings.Add((w.at[best], w.ahead[best], w.high[best], w, best));
            }
    }

    void Channel()
    {
        var w = land.plan.Way("the channel path");
        var line = new List<Vector2>();
        var high = new List<float>();
        for (int k = 14; k < w.at.Length - 6; k += 2)
        {
            line.Add(w.Beside(k, -(w.half + 0.75f)));
            high.Add(Mathf.Min(high.Count > 0 ? high[^1] : 1e9f, w.high[k] - 0.12f));
        }
        for (int k = 0; k < line.Count; k++)
            foreach (var (i, j) in new[] { (0, 0), (1, 0), (0, 1), (1, 1) })
            {
                int x = Mathf.FloorToInt(line[k].x) + i + CastleIsleLand.Wide / 2, y = Mathf.FloorToInt(line[k].y) + j + CastleIsleLand.Wide / 2, c = y * CastleIsleLand.Wide + x;
                if ((CastleIsleLand.At(x, y) - line[k]).magnitude < 0.75f) land.high[c] = Mathf.Min(land.high[c], high[k] - 0.18f);
            }
        Ribbon(line, high.ToArray(), 0.3f, 0.3f);
    }

    void Pond()
    {
        const int Around = 72;
        var mid = CastleIslePlan.PondAt;
        int first = shown.at.Count;
        var c = new Color(0.13f, 0.18f, 0.14f);
        shown.Corner(new Vector3(mid.x, CastleIslePlan.WaterHigh, mid.y), Vector3.up, mid, CastleStuff.Water, c);
        for (int k = 0; k <= Around; k++)
        {
            float a = k * 2f * Mathf.PI / Around, r = 13f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            while (r < 26f && CastleIsleLand.PondOff(mid + way * r) < 0.7f) r += 0.1f;
            var p = mid + way * r;
            shown.Corner(new Vector3(p.x, CastleIslePlan.WaterHigh, p.y), Vector3.up, p, CastleStuff.Water, c);
            if (k > 0) shown.Tri(first, first + k, first + k + 1);
        }
    }
}
