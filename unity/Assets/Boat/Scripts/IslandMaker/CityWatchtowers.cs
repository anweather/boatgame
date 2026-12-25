using System.Collections.Generic;
using UnityEngine;

// The watchtowers along a city's wall (C93): one near every WatchEvery metres of each stretch between what is strong already (a gate, a tower, a turret, a run's end), where the wall runs straight on the land side, off every way and on level ground.
internal sealed class CityWatchtowers
{
    public const float WatchEvery = 150f, WatchClear = 40f, WatchSearch = 30f, WatchFallMost = 2f, WatchStreetClear = 1f, WatchSample = 1f, WatchStraight = 6f, WatchBend = 10f;

    readonly CityWallSite site;
    readonly CityWallRun run;
    readonly WallStyle style;
    readonly float half;
    readonly List<Vector2> at = new(), dir = new();
    readonly List<float> along = new();
    readonly List<bool> landward = new();
    float length;

    public static void Lay(CityWallSite site)
    {
        if (site.wall.style.watchtower == null) return;
        foreach (var run in site.wall.runs) new CityWatchtowers(site, run).Lay();
    }

    CityWatchtowers(CityWallSite site, CityWallRun run)
    {
        this.site = site;
        this.run = run;
        style = site.wall.style;
        half = style.watchWide * 0.5f;
        int seg = 0;
        foreach (var (a, b) in run.Segments()) Sample(a, b, !run.ToTheShore(seg++));
    }

    void Sample(Vector2 a, Vector2 b, bool land)
    {
        float len = (b - a).magnitude;
        if (len < 1e-4f) return;
        int n = Mathf.Max(1, Mathf.CeilToInt(len / WatchSample));
        for (int k = 0; k < n; k++)
        {
            at.Add(Vector2.Lerp(a, b, (k + 0.5f) / n));
            along.Add(length + len * (k + 0.5f) / n);
            dir.Add((b - a) / len);
            landward.Add(land);
        }
        length += len;
    }

    void Lay()
    {
        var strong = new bool[at.Count];
        for (int i = 0; i < at.Count; i++) strong[i] = Strong(i);
        for (int a = 0; a < at.Count;)
        {
            if (strong[a]) { a++; continue; }
            int b = a;
            while (b < at.Count && !strong[b]) b++;
            Between(a, b);
            a = b;
        }
    }

    void Between(int a, int b)
    {
        float from = along[a], free = along[b - 1] - from;
        int count = Mathf.Max(0, Mathf.RoundToInt((free + (WatchClear + half) * 2f) / WatchEvery) - 1);
        for (int k = 1; k <= count; k++)
        {
            int best = Nearest(a, b, from + free * k / (count + 1));
            if (best >= 0) Stand(best);
        }
    }

    int Nearest(int a, int b, float want)
    {
        int best = -1;
        float bestOff = float.MaxValue;
        for (int i = a; i < b; i++)
        {
            float off = Mathf.Abs(along[i] - want);
            if (off <= WatchSearch && off < bestOff && Clear(i) && !site.wall.watchtowers.Exists(w => (w.at - at[i]).magnitude < WatchEvery * 0.5f))
            {
                bestOff = off;
                best = i;
            }
        }
        return best;
    }

    bool Strong(int i)
    {
        var p = at[i];
        if (!run.closed && (along[i] < WatchClear + half || along[i] > length - WatchClear - half)) return true;
        foreach (var g in site.wall.gates)
            if ((p - g.at).magnitude < g.width * 0.5f + style.pierWide + WatchClear + half) return true;
        foreach (var t in site.wall.towers)
            if ((p - t.at).magnitude < t.wide * 0.5f + WatchClear + half) return true;
        foreach (var t in site.wall.turrets)
            if ((p - t.at).magnitude < t.wide * 0.5f + WatchClear + half) return true;
        return false;
    }

    bool Clear(int i)
    {
        if (!landward[i] || CityClear.OnAWay(site.plan, at[i], half + WatchStreetClear)) return false;
        for (int j = i - 1; j >= 0 && along[i] - along[j] <= WatchStraight; j--)
            if (Vector2.Angle(dir[i], dir[j]) > WatchBend || !landward[j]) return false;
        for (int j = i + 1; j < at.Count && along[j] - along[i] <= WatchStraight; j++)
            if (Vector2.Angle(dir[i], dir[j]) > WatchBend || !landward[j]) return false;
        if (!run.closed && (along[i] < WatchStraight || along[i] > length - WatchStraight)) return false;
        float lo = float.MaxValue, hi = float.MinValue;
        for (int k = 0; k < 8; k++)
        {
            float h = site.shape.Height(at[i] + IslandShape.Compass(k * 45f) * (half * 1.41f));
            lo = Mathf.Min(lo, h);
            hi = Mathf.Max(hi, h);
        }
        return hi - lo <= WatchFallMost;
    }

    void Stand(int i)
    {
        var p = at[i];
        var n = new Vector2(dir[i].y, -dir[i].x);
        bool outIn = site.wall.Inside(p + n * 3f), inIn = site.wall.Inside(p - n * 3f);
        if (outIn != inIn ? outIn : Vector2.Dot(n, p - site.plan.market) < 0f) n = -n;
        site.wall.watchtowers.Add(new CityWallTower
        {
            at = p,
            facing = n,
            high = style.watchHigh,
            wide = style.watchWide,
            foot = CityWallTowers.LowestRound(site.shape, p, half),
            ground = site.shape.Height(p),
            stands = site.shape.GroundAt(p),
            run = run,
            fromEnd = run.closed ? -1f : Mathf.Min(along[i], length - along[i]),
        });
    }
}
