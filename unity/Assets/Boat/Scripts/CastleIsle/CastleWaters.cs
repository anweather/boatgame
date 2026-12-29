using System.Collections.Generic;
using UnityEngine;

// The castle island's running water (#1823): each stream the long ages left, its bed cut a little into the ground and its surface never rising on the way down; the greatest one led through the pond, in over a fall and out by the weir; the channel from the western stream along the top of the fields. Before people the streams run where they always did.
public sealed class CastleWaters
{
    public readonly CastleShape shown = new(), edge = new();
    public readonly List<(Vector2 at, Vector2 along, float high, CastleIsleWay way, int station)> crossings = new();
    readonly CastleIsleLand land;
    readonly List<StreamBed> shownStreams = new();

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
                if (CastlePond.Off(p) > 0.4f) runs[^1].Add(p);
                else if (runs[^1].Count > 0) runs.Add(new List<Vector2>());
            }
            if (!line.Exists(p => p.x > CastleIslePlan.CourtMin.x - 22f && p.y > CastleIslePlan.CourtMin.y - 14f && p.x < CastleIslePlan.CourtMax.x + 14f && p.y < CastleIslePlan.CourtMax.y + 14f)) shownStreams.Add(s);
            else continue;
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
            if (drawn && CastlePond.Off(line[k]) < 1.6f) was = high[k] = k < 3 ? CastlePond.Water : Mathf.Max(CastlePond.Water + 0.02f, high[k]);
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
            foreach (var s in shownStreams)
                if (Meets(w, s) is var k and >= 0) crossings.Add((w.at[k], w.ahead[k], w.high[k], w, k));
    }

    int Meets(CastleIsleWay w, StreamBed s)
    {
        int best = -1;
        float near = 1.4f;
        for (int q = 0; q < s.many; q++)
        {
            var p = land.worn.Station(s, q);
            float d = CastlePond.Off(p) < 3f ? 9f : w.Off(p, out float at) + (at < 3f || at > w.at.Length - 4f ? 9f : 0f);
            if (d >= near) continue;
            near = d;
            w.Off(p, out float station);
            best = Mathf.RoundToInt(station);
        }
        return best;
    }

    void Channel()
    {
        var w = land.plan.Way("the channel path");
        var line = new List<Vector2>();
        var high = new List<float>();
        for (int k = 14; k < w.at.Length - 6; k += 2)
        {
            line.Add(w.Beside(k, -(w.half + 0.95f)));
            high.Add(Mathf.Min(high.Count > 0 ? high[high.Count - 1] : 1e9f, w.high[k] + 0.07f));
        }
        Levelled(line, high);
        Ribbon(line, high.ToArray(), 0.24f, 0.24f);
        edge.Frame(Vector3.zero);
        for (int k = 1; k < line.Count; k++)
            foreach (float s in new[] { -0.3f, 0.3f }) Kerb(line, high, k, s);
    }

    void Levelled(List<Vector2> line, List<float> high)
    {
        for (int n = 0; n < line.Count * 25; n++)
        {
            int k = n / 25, x = Mathf.RoundToInt(line[k].x) + n % 5 - 2 + CastleIsleLand.Wide / 2, y = Mathf.RoundToInt(line[k].y) + n / 5 % 5 - 2 + CastleIsleLand.Wide / 2, c = y * CastleIsleLand.Wide + x;
            float off = (CastleIsleLand.At(x, y) - line[k]).magnitude, share = CastleIsleRock.Smooth(2.2f, 1.1f, off);
            land.high[c] = off < 1f ? high[k] - 0.05f : Mathf.Lerp(land.high[c], Mathf.Min(land.high[c], high[k] - 0.05f), share);
        }
    }

    void Kerb(List<Vector2> line, List<float> high, int k, float s)
    {
        Vector2 l = Side(line, k - 1), m = Side(line, k);
        Vector3 P(int q, Vector2 side, float off, float up) => new(line[q].x + side.x * off, high[q] + up, line[q].y + side.y * off);
        float o = s + Mathf.Sign(s) * 0.09f, i = s - Mathf.Sign(s) * 0.07f;
        var look = new Vector3(m.x, 0f, m.y) * s;
        edge.Quad(P(k - 1, l, i, 0.07f), P(k, m, i, 0.07f), P(k, m, o, 0.07f), P(k - 1, l, o, 0.07f), CastleStuff.Rock, CastleColours.Granite, Vector3.up);
        edge.Quad(P(k - 1, l, o, -0.5f), P(k, m, o, -0.5f), P(k, m, o, 0.07f), P(k - 1, l, o, 0.07f), CastleStuff.Rock, CastleColours.Granite, look);
        edge.Quad(P(k - 1, l, i, -0.12f), P(k, m, i, -0.12f), P(k, m, i, 0.07f), P(k - 1, l, i, 0.07f), CastleStuff.Rock, CastleColours.Granite * 0.8f, -look);
    }

    void Pond()
    {
        const int Around = 72;
        var mid = CastlePond.At;
        int first = shown.at.Count;
        var c = new Color(0.13f, 0.18f, 0.14f);
        shown.Corner(new Vector3(mid.x, CastlePond.Water, mid.y), Vector3.up, mid, CastleStuff.Water, c);
        for (int k = 0; k <= Around; k++)
        {
            float a = k * 2f * Mathf.PI / Around, r = 13f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            while (r < 26f && CastlePond.Off(mid + way * r) < 0.7f) r += 0.1f;
            var p = mid + way * r;
            shown.Corner(new Vector3(p.x, CastlePond.Water, p.y), Vector3.up, p, CastleStuff.Water, c);
            if (k > 0) shown.Tri(first, first + k, first + k + 1);
        }
    }
}
