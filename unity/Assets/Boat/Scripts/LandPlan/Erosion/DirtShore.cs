using System;
using System.Collections.Generic;

// The shore of an island where the water's dirt stays (#1819, -dirt-stays), the other half of DirtLaid: the waves wear the low ground behind a beach down to one (Planed), carry off what came down onto it and leave sand (Washed), and each stream goes on over its own fan to the sea in a bed of its own a hand over the water (Reached), what it digs there gone to deep water and gravel lying where the sea stood in it.
public sealed partial class DirtLaid
{
    const double WavesTo = 2.6 * WaterCuts.One, WavesFrom = 1.6 * WaterCuts.One, StreamKeeps = 2.5 * 256.0, StreamFades = 5.0 * 256.0;
    const double PlanedFrom = 1.1 * WaterCuts.One, PlanedTo = 7.5 * WaterCuts.One, PlanedMost = 10.0 * WaterCuts.One, PlanedKeeps = 46.0, PlanedReach = 190.0 * 256.0, PlanedFades = 70.0 * 256.0;

    void Planed(StreamBeds beds)
    {
        var off = FromTheSea();
        double flat = PlanedFrom + Math.Floor((PlanedTo - PlanedFrom) * PlanedKeeps / 256.0);
        for (int c = 0; c < ground.Length; c++)
        {
            double h = ground[c];
            if (ages.asked.strand[c] <= 0 || h <= PlanedFrom || h >= PlanedMost || off[c] >= PlanedReach) continue;
            double share = Math.Min(256.0, ages.asked.strand[c] * 2.0) * Math.Min(1.0, (PlanedReach - off[c]) / PlanedFades);
            int which = beds.Nearest(c % ages.wide * (double)ages.cell, c / ages.wide * (double)ages.cell, out int k);
            if (which >= 0) share = Math.Min(share, Math.Floor(Math.Max(0.0, Math.Min(StreamFades, Off(beds.all[which], k, c) - StreamKeeps)) * 256.0 / StreamFades));
            double to = h < PlanedTo ? PlanedFrom + Math.Floor((h - PlanedFrom) * PlanedKeeps / 256.0) : flat + Math.Floor((h - PlanedTo) * (PlanedMost - flat) / (PlanedMost - PlanedTo)), by = Math.Floor((h - to) * share / 256.0);
            if (by <= 0.0) continue;
            ground[c] -= (int)by;
            Dug(c, by);
        }
    }

    int[] FromTheSea()
    {
        int n = ages.wide, side = ages.cell, aslant = side * 362 / 256;
        var off = new int[ground.Length];
        for (int c = 0; c < off.Length; c++) off[c] = ages.start[c] <= 0 ? 0 : int.MaxValue / 2;
        for (int pass = 0; pass < 2; pass++)
            for (int m = 0; m < off.Length; m++)
            {
                int c = pass == 0 ? m : off.Length - 1 - m, x = c % n, y = c / n, s = pass == 0 ? -1 : 1;
                if (x < 1 || y < 1 || x >= n - 1 || y >= n - 1) continue;
                off[c] = Math.Min(off[c], Math.Min(Math.Min(off[c + s], off[c + s * n]) + side, Math.Min(off[c + s * n + s], off[c + s * n - s]) + aslant));
            }
        return off;
    }

    void Washed(StreamBeds beds)
    {
        for (int c = 0; c < ground.Length; c++)
        {
            double rests = Math.Min(ages.start[c], ground[c] - (double)lying[0][c] - lying[1][c] - lying[2][c]);
            if (ages.start[c] <= 0 || rests >= WavesTo || ground[c] <= 0) continue;
            double under = Math.Min(256.0, Math.Floor((WavesTo - rests) * 256.0 / (WavesTo - WavesFrom))), washes = Math.Floor((256.0 - sea.StonesAt(c)) * under / 256.0);
            int which = beds.Nearest(c % ages.wide * (double)ages.cell, c / ages.wide * (double)ages.cell, out int k);
            if (which >= 0) washes = Math.Min(washes, Math.Floor(Math.Max(0.0, Math.Min(StreamFades, Off(beds.all[which], k, c) - StreamKeeps)) * 256.0 / StreamFades));
            int went = 0;
            for (int s = 0; s < LongAges.Sizes; s++)
            {
                int off = (int)Math.Min(Math.Floor(lying[s][c] * washes / 256.0), Math.Max(0, ground[c] - Shore));
                lying[s][c] -= off;
                ground[c] -= off;
                onLand[s] -= off;
                went += off;
            }
            int back = Math.Min(went, WavesBring);
            if (onLand[Sand] + back > cut[Sand]) continue;
            lying[Sand][c] += back;
            ground[c] += back;
            onLand[Sand] += back;
        }
    }

    const int WavesBring = WaterCuts.One * 3 / 10;

    const int Shore = WaterCuts.One / 5;

    double Off(StreamBed s, int k, int c)
    {
        double x = c % ages.wide * (double)ages.cell - s.x[k], y = c / ages.wide * (double)ages.cell - s.y[k];
        return WaterCuts.Root(x * x + y * y) - s.half[k];
    }

    const int LedMost = 90;
    const double LedBed = -WaterCuts.One * 0.35, LedInto = -WaterCuts.One * 0.3, LedOver = WaterCuts.One * 0.07;
    const int LedDips = 3;

    StreamBeds Reached(StreamBeds beds)
    {
        var led = new List<StreamBed>();
        foreach (var s in beds.all) led.Add(s.into >= 0 ? s : Led(s, beds));
        return new StreamBeds(ages, 0.0, led);
    }

    StreamBed Led(StreamBed s, StreamBeds beds)
    {
        int last = s.many - 1, back = Math.Max(0, last - 6);
        double x = s.x[last], y = s.y[last], wayX = s.x[last] - s.x[back], wayY = s.y[last] - s.y[back], turn = 0.0;
        var xs = new List<int>();
        var ys = new List<int>();
        while (xs.Count < LedMost && beds.On(ground, x, y) > LedInto)
        {
            double long1 = Math.Max(1.0, WaterCuts.Root(wayX * wayX + wayY * wayY)), best = double.MaxValue, nextX = 0.0, nextY = 0.0;
            turn = Math.Floor(Math.Max(-90.0, Math.Min(90.0, turn + Math.Floor(Seeded.Grain(ages.asked.seed + 96, last, xs.Count) * 60f) - 30.0)));
            for (int k = -2; k <= 2; k++)
            {
                double lean = k * 70.0 + turn, toX = Math.Floor((wayX * 256.0 - wayY * lean) / long1), toY = Math.Floor((wayY * 256.0 + wayX * lean) / long1);
                double off = sea.OffShore(x + toX * 40.0, y + toY * 40.0), worth = Math.Floor(beds.On(ground, x + toX * 24.0, y + toY * 24.0) / 256.0) - off * 6.0 + Math.Abs(k) * 20.0;
                if (worth < best) (best, nextX, nextY) = (worth, toX, toY);
            }
            double step = Math.Max(1.0, WaterCuts.Root(nextX * nextX + nextY * nextY));
            (wayX, wayY) = (nextX, nextY);
            x += Math.Floor(nextX * StreamBed.Apart / step);
            y += Math.Floor(nextY * StreamBed.Apart / step);
            if (x < 0.0 || y < 0.0 || x >= (ages.wide - 1.0) * ages.cell || y >= (ages.wide - 1.0) * ages.cell) break;
            xs.Add((int)x);
            ys.Add((int)y);
        }
        var to = s.Longer(xs, ys, (int)LedBed);
        for (int k = 0; k < to.many - LedDips; k++) to.bed[k] = Math.Max(to.bed[k], (int)LedOver);
        for (int k = last; k < to.many; k++) Opened(to, k);
        for (int k = 0; k < to.many - LedDips; k++) Bedded(to, k);
        return to;
    }

    void Bedded(StreamBed s, int k)
    {
        int cell = ages.cell, reach = s.half[k] / cell + 2, i0 = s.x[k] / cell, j0 = s.y[k] / cell;
        for (int n = 0; n < (2 * reach + 1) * (2 * reach + 1); n++)
        {
            int i = i0 + n % (2 * reach + 1) - reach, j = j0 + n / (2 * reach + 1) - reach, c = j * ages.wide + i;
            if (i < 0 || j < 0 || i >= ages.wide || j >= ages.wide || Off(s, k, c) > 3.0 * 256.0) continue;
            int by = (int)LedOver - ground[c];
            if (by <= 0 || by > deep[LongAges.Gravel] || keptDeep != null && keptDeep[c]) continue;
            lying[LongAges.Gravel][c] += by;
            ground[c] += by;
            deep[LongAges.Gravel] -= by;
            (ages.start[c] > 0 ? onLand : inSea)[LongAges.Gravel] += by;
        }
    }

    void Opened(StreamBed s, int k)
    {
        int cell = ages.cell, reach = (s.half[k] + 3 * 256) / cell + 2, across = 2 * reach + 1, i0 = s.x[k] / cell, j0 = s.y[k] / cell;
        for (int m = 0; m < across * across; m++)
        {
            int i = i0 + m % across - reach, j = j0 + m / across - reach, c = j * ages.wide + i;
            if (i < 0 || j < 0 || i >= ages.wide || j >= ages.wide || keptDeep != null && keptDeep[c]) continue;
            double off = Off(s, k, c);
            if (off <= 5.0 * 256.0) TakenOff(c, ground[c] - s.bed[k] - Math.Floor(Math.Max(0.0, off) * 45.0));
        }
    }

    void TakenOff(int c, double by)
    {
        for (int n = Dirts - 1; n >= 0 && by > 0.0; n--)
        {
            int part = (int)Math.Min(by, lying[n][c]);
            lying[n][c] -= part;
            ground[c] -= part;
            by -= part;
            (ages.start[c] > 0 ? onLand : inSea)[n] -= part;
            deep[n] += part;
        }
    }
}
