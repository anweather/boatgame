using System.Collections.Generic;
using UnityEngine;

// What a sea looks like, in numbers: how steep its faces are and how much of it folds over (the surface the shader draws, at
// one moment), how far its crests run across the way the waves go, and the waves a buoy would count (height, period, sets).
public struct FieldLook
{
    public float hs, q, foldShare, over20, over30, slope99, slopeMost, highest, lowest, crestRun, waveLength;
}

public struct BuoyLook
{
    public int waves;
    public float third, most, mostOverThird, period, steepest, bigShare, setRun, mean, setWaves, lullWaves, lullSeconds, groupWaves;
}

public static class Measure
{
    public const float FoldsUnder = 0.46f;

    public static FieldLook Field(SeaWaves sea, double time, float size = 512f, float step = 1f)
    {
        sea.Advance(time);
        int n = Mathf.Max(2, (int)(size / step));
        var bins = new int[901];
        long points = 0, folds = 0, over20 = 0, over30 = 0;
        float highest = float.MinValue, lowest = float.MaxValue;
        for (int iz = 0; iz < n; iz++)
            for (int ix = 0; ix < n; ix++)
            {
                var x0 = new Vector2((ix - n * 0.5f) * step, (iz - n * 0.5f) * step);
                var p = At(sea, x0);
                points++;
                highest = Mathf.Max(highest, p.height);
                lowest = Mathf.Min(lowest, p.height);
                if (p.det < FoldsUnder) folds++;
                float slope = p.det <= 0.05f ? 90f : p.slope;
                if (slope > 20f) over20++;
                if (slope > 30f) over30++;
                bins[Mathf.Clamp((int)(slope * 10f), 0, 900)]++;
            }
        var (run, length) = Crests(sea);
        return new FieldLook
        {
            hs = sea.SignificantHeight,
            q = sea.drawn > 0 ? sea.waves[0].q : 0f,
            foldShare = folds / (float)points,
            over20 = over20 / (float)points,
            over30 = over30 / (float)points,
            slope99 = Percentile(bins, points, 0.99f),
            slopeMost = Percentile(bins, points, 1f),
            highest = highest,
            lowest = lowest,
            crestRun = run,
            waveLength = length,
        };
    }

    public struct Point
    {
        public float height, slope, det;
    }

    public static Point At(SeaWaves sea, Vector2 x0)
    {
        float h = 0f, hx = 0f, hz = 0f, jxx = 1f, jxz = 0f, jzz = 1f;
        for (int i = 0; i < sea.drawn; i++)
        {
            var w = sea.waves[i];
            float f = w.k * (w.dir.x * x0.x + w.dir.y * x0.y) - sea.phase[i];
            float c = Mathf.Cos(f), s = Mathf.Sin(f);
            float ak = w.a * w.k;
            h += w.a * s;
            hx += ak * w.dir.x * c;
            hz += ak * w.dir.y * c;
            float fold = w.q * ak * s;
            jxx -= fold * w.dir.x * w.dir.x;
            jxz -= fold * w.dir.x * w.dir.y;
            jzz -= fold * w.dir.y * w.dir.y;
        }
        float det = jxx * jzz - jxz * jxz;
        float slope = 90f;
        if (det > 0.05f)
        {
            float gx = (jzz * hx - jxz * hz) / det, gz = (jxx * hz - jxz * hx) / det;
            slope = Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg;
        }
        return new Point { height = h, slope = slope, det = det };
    }

    public static Vector2 MeanWay(SeaWaves sea)
    {
        var way = Vector2.zero;
        for (int i = 0; i < sea.drawn; i++) way += sea.waves[i].dir * (sea.waves[i].a * sea.waves[i].a);
        return way.sqrMagnitude > 1e-12f ? way.normalized : new Vector2(1f, 0f);
    }

    public static (float run, float length) Crests(SeaWaves sea, int bases = 48, float spacing = 17f, int lags = 200, float lagStep = 4f)
    {
        var along = MeanWay(sea);
        var across = new Vector2(-along.y, along.x);
        var corrAlong = new double[lags + 1];
        var corrAcross = new double[lags + 1];
        double var0 = 0.0;
        for (int bz = 0; bz < bases; bz++)
            for (int bx = 0; bx < bases; bx++)
            {
                var b = new Vector2((bx - bases * 0.5f) * spacing, (bz - bases * 0.5f) * spacing);
                float h0 = Height(sea, b);
                var0 += h0 * h0;
                for (int r = 0; r <= lags; r++)
                {
                    corrAlong[r] += h0 * Height(sea, b + along * (r * lagStep));
                    corrAcross[r] += h0 * Height(sea, b + across * (r * lagStep));
                }
            }
        float half = lags * lagStep, zero = lags * lagStep;
        for (int r = 1; r <= lags; r++)
        {
            double was = corrAcross[r - 1] / var0, now = corrAcross[r] / var0;
            if (now < 0.5 && was >= 0.5)
            {
                half = (float)((r - 1 + (was - 0.5) / (was - now)) * lagStep);
                break;
            }
        }
        for (int r = 1; r <= lags; r++)
        {
            double was = corrAlong[r - 1] / var0, now = corrAlong[r] / var0;
            if (now < 0.0 && was >= 0.0)
            {
                zero = (float)((r - 1 + was / (was - now)) * lagStep);
                break;
            }
        }
        return (2f * half, 4f * zero);
    }

    static float Height(SeaWaves sea, Vector2 x0)
    {
        float h = 0f;
        for (int i = 0; i < sea.drawn; i++)
        {
            var w = sea.waves[i];
            h += w.a * Mathf.Sin(w.k * (w.dir.x * x0.x + w.dir.y * x0.y) - sea.phase[i]);
        }
        return h;
    }

    static float Percentile(int[] bins, long total, float share)
    {
        long want = (long)System.Math.Ceiling(total * share), seen = 0;
        for (int i = 0; i < bins.Length; i++)
        {
            seen += bins[i];
            if (seen >= want) return i * 0.1f;
        }
        return 90f;
    }

    public static BuoyLook Buoy(SeaWaves sea, double from, float minutes = 30f, float dt = 0.2f)
    {
        var places = new[] { new Vector2(0f, 0f), new Vector2(700f, 0f), new Vector2(0f, 700f), new Vector2(-500f, -500f) };
        var heights = new List<float>();
        var periods = new List<float>();
        var order = new List<List<float>>();
        var counted = new List<List<float>>();
        var countedTimes = new List<List<float>>();
        float countedSum = 0f;
        int countedWaves = 0;
        int steps = (int)(minutes * 60f / dt);
        foreach (var place in places)
        {
            var series = new float[steps];
            for (int t = 0; t < steps; t++)
            {
                sea.Advance(from + t * (double)dt);
                series[t] = sea.Sample(place).height;
            }
            var (run, spans) = Count(series, dt, 0f);
            heights.AddRange(run);
            periods.AddRange(spans);
            order.Add(run);
            var (whole, wholeSpans) = Count(series, dt, RippleShare * sea.SignificantHeight);
            counted.Add(whole);
            countedTimes.Add(wholeSpans);
            foreach (var h in whole) countedSum += h;
            countedWaves += whole.Count;
        }
        if (heights.Count < 3) return new BuoyLook();
        var sorted = new List<float>(heights);
        sorted.Sort();
        int topThird = Mathf.Max(1, sorted.Count / 3);
        float third = 0f;
        for (int i = sorted.Count - topThird; i < sorted.Count; i++) third += sorted[i];
        third /= topThird;
        float most = sorted[sorted.Count - 1], periodSum = 0f, steepest = 0f;
        int big = 0;
        for (int i = 0; i < heights.Count; i++)
        {
            periodSum += periods[i];
            float length = 9.81f * periods[i] * periods[i] / (2f * Mathf.PI);
            if (periods[i] > 2f) steepest = Mathf.Max(steepest, heights[i] / length);
            if (heights[i] > 1.5f * third) big++;
        }
        int runs = 0, inRuns = 0;
        foreach (var run in order)
        {
            int length = 0;
            foreach (var h in run)
            {
                if (h > third) length++;
                else if (length > 0)
                {
                    runs++;
                    inRuns += length;
                    length = 0;
                }
            }
            if (length > 0)
            {
                runs++;
                inRuns += length;
            }
        }
        float mean = countedWaves > 0 ? countedSum / countedWaves : 0f;
        var sets = Runs(counted, countedTimes, mean);
        return new BuoyLook
        {
            waves = heights.Count,
            third = third,
            most = most,
            mostOverThird = most / third,
            period = periodSum / heights.Count,
            steepest = steepest,
            bigShare = big / (float)heights.Count,
            setRun = runs > 0 ? inRuns / (float)runs : 0f,
            mean = mean,
            setWaves = sets.setWaves,
            lullWaves = sets.lullWaves,
            lullSeconds = sets.lullSeconds,
            groupWaves = sets.setWaves + sets.lullWaves,
        };
    }

    public const float RippleShare = 0.1f;

    public static (List<float> heights, List<float> periods) Count(float[] series, float dt, float ripple)
    {
        var heights = new List<float>();
        var periods = new List<float>();
        int last = -1;
        bool below = series.Length > 0 && series[0] < -0.5f * ripple;
        float high = float.MinValue, low = float.MaxValue;
        for (int t = 1; t < series.Length; t++)
        {
            high = Mathf.Max(high, series[t]);
            low = Mathf.Min(low, series[t]);
            if (series[t] < -0.5f * ripple) below = true;
            if (below && series[t - 1] < 0.5f * ripple && series[t] >= 0.5f * ripple)
            {
                if (last >= 0)
                {
                    heights.Add(high - low);
                    periods.Add((t - last) * dt);
                }
                last = t;
                below = false;
                high = float.MinValue;
                low = float.MaxValue;
            }
        }
        return (heights, periods);
    }

    public static (float setWaves, float lullWaves, float lullSeconds) Runs(List<List<float>> order, List<List<float>> times, float over)
    {
        int sets = 0, inSets = 0, lulls = 0, inLulls = 0;
        float lullTime = 0f;
        for (int b = 0; b < order.Count; b++)
        {
            var run = order[b];
            int start = 0;
            while (start < run.Count && run[start] > over) start++;
            while (start < run.Count && run[start] <= over) start++;
            int i = start;
            while (i < run.Count)
            {
                bool high = run[i] > over;
                int j = i;
                float span = 0f;
                while (j < run.Count && (run[j] > over) == high)
                {
                    span += times[b][j];
                    j++;
                }
                if (j >= run.Count) break;
                if (high)
                {
                    sets++;
                    inSets += j - i;
                }
                else
                {
                    lulls++;
                    inLulls += j - i;
                    lullTime += span;
                }
                i = j;
            }
        }
        return (sets > 0 ? inSets / (float)sets : 0f, lulls > 0 ? inLulls / (float)lulls : 0f, lulls > 0 ? lullTime / lulls : 0f);
    }
}
