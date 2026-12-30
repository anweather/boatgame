using System;
using System.Collections.Generic;

// The shore of an island that is to be worn (#1770), read once in plain sums, for the island's shape and its wearing alike, so both have the same beaches and cliffs on every machine: how far out the land comes on each whole bearing, how far each place stands out of the chord across its neighbours (a point) or in (a bay), the beaches in the deepest bays and the cliffs on what stands out most, as many of each as the recipe has. The rule is IslandShore's (I40), told on bearings.
public sealed class OldShore
{
    public const int Round = 360, Levels = 12;
    public const double SeaSpread = 2.5, Spreads = IslandRecipe.HeadlandSpread;
    const double Step = 8.0, Halvings = 14, LeastArc = 6.0, ShareLeast = 0.02;

    public readonly double[] bearings, halves;
    readonly double[] stand = new double[Round], far = new double[Round], x = new double[Round], y = new double[Round];
    readonly double[] beached = new double[Round], headlands = new double[(Levels + 1) * Round];
    readonly double cliffFrom, scale;

    public OldShore(IslandRecipe r)
    {
        var plain = new PlainHills(r, null);
        scale = Math.Max(30.0, Math.Min(150.0, r.radius * 0.45));
        double most = r.OwnLandReach * 1.05 + 20.0;
        for (int b = 0; b < Round; b++)
        {
            double wayX = PlainSums.Sin(b * PlainSums.Turn / Round), wayY = PlainSums.Cos(b * PlainSums.Turn / Round), off = most;
            while (off > 0.0 && plain.Inland(wayX * off, wayY * off, out _) <= 0.0) off -= Step;
            double land = Math.Max(0.0, off), sea = land + Step;
            for (int k = 0; k < Halvings; k++)
            {
                double half = (land + sea) * 0.5;
                if (plain.Inland(wayX * half, wayY * half, out _) > 0.0) land = half;
                else sea = half;
            }
            (far[b], x[b], y[b]) = (land, wayX * land, wayY * land);
        }
        double sum = 0.0;
        for (int b = 0; b < Round; b++) sum += stand[b] = Stands(b);
        for (int b = 0; b < Round; b++) stand[b] -= sum / Round;
        var bays = Bays(r.beaches);
        (bearings, halves) = (new double[bays.Count], new double[bays.Count]);
        for (int k = 0; k < bays.Count; k++) (bearings[k], halves[k]) = (Turned((bays[k].from + bays[k].to) * 0.5), Math.Max(LeastArc, (bays[k].to - bays[k].from) * 0.5));
        double share = r.cliffs > 0f ? plain.CliffShare() : 0.0;
        if (share < ShareLeast)
        {
            cliffFrom = 1000.0;
            Tell();
            return;
        }
        var sorted = (double[])stand.Clone();
        Array.Sort(sorted);
        cliffFrom = sorted[(int)Math.Max(0.0, Math.Min(Round - 1.0, Math.Floor((1.0 - share) * Round + 0.5)))];
        Tell();
    }

    static double Turned(double b) => b - Round * Math.Floor(b / Round);

    static int At(int b) => (b % Round + Round) % Round;

    int Along(int b, int way)
    {
        int k = 1;
        while (k < 60 && Apart(b, At(b + way * k)) < scale) k++;
        return k;
    }

    double Apart(int a, int b)
    {
        (a, b) = (At(a), At(b));
        return Math.Sqrt((x[a] - x[b]) * (x[a] - x[b]) + (y[a] - y[b]) * (y[a] - y[b]));
    }

    double Stands(int b)
    {
        int a = At(b - Along(b, -1)), c = At(b + Along(b, 1));
        double dx = x[c] - x[a], dy = y[c] - y[a], chord = Math.Max(1.0, Math.Sqrt(dx * dx + dy * dy));
        return (dx * (y[b] - y[a]) - dy * (x[b] - x[a])) / chord / scale;
    }

    struct Bay
    {
        public int from, to;
        public double deep;
    }

    List<Bay> Bays(int beaches)
    {
        var runs = new List<Bay>();
        for (int b = 0; b < Round; b++)
        {
            if (stand[b] >= -IslandShore.PointFrom || stand[At(b - 1)] < -IslandShore.PointFrom) continue;
            var bay = new Bay { from = b, to = b };
            for (; bay.to - b < Round && stand[At(bay.to)] < -IslandShore.PointFrom; bay.to++) bay.deep -= stand[At(bay.to)] * Apart(At(bay.to), At(bay.to + 1));
            bay.to--;
            runs.Add(bay);
        }
        runs.Sort((a, b) => a.deep != b.deep ? b.deep.CompareTo(a.deep) : a.from.CompareTo(b.from));
        var taken = new bool[Round];
        var bays = new List<Bay>();
        foreach (var run in runs)
            if (bays.Count < beaches) Take(new Bay { from = run.from - Highest(run.from, -1), to = run.to + Highest(run.to, 1) }, taken, bays);
        while (bays.Count < beaches)
        {
            int best = -1;
            for (int b = 0; b < Round; b++)
            {
                int a = Along(b, -1), c = Along(b, 1);
                bool clear = true;
                for (int k = -a; k <= c && clear; k++) clear = !taken[At(b + k)];
                if (clear && (best < 0 || stand[b] < stand[best])) best = b;
            }
            if (best < 0 || !Take(new Bay { from = best - Along(best, -1), to = best + Along(best, 1) }, taken, bays)) break;
        }
        return bays;
    }

    int Highest(int b, int way)
    {
        int best = 0, reach = Along(b, way) * 2;
        for (int k = 1; k <= reach; k++)
            if (stand[At(b + way * k)] > stand[At(b + way * best)]) best = k;
        return best;
    }

    static bool Take(Bay bay, bool[] taken, List<Bay> bays)
    {
        if (bay.to - bay.from >= Round / 3) return false;
        for (int k = bay.from; k <= bay.to; k++)
            if (taken[At(k)]) return false;
        for (int k = bay.from; k <= bay.to; k++) taken[At(k)] = true;
        bays.Add(bay);
        return true;
    }

    public double StandAt(double bearing)
    {
        bearing = Turned(bearing);
        int b = At((int)Math.Floor(bearing));
        return stand[b] + (stand[At(b + 1)] - stand[b]) * (bearing - Math.Floor(bearing));
    }

    public ShorePlace PlaceAt(double bearing) => StandAt(bearing) is var s && s > IslandShore.PointFrom ? ShorePlace.Point : s < -IslandShore.PointFrom ? ShorePlace.Bay : ShorePlace.Straight;

    public double Beach(double bearing)
    {
        double most = 0.0;
        for (int k = 0; k < bearings.Length; k++)
        {
            double off = bearing - bearings[k];
            most = Math.Max(most, 1.0 - PlainSums.Edge(IslandShore.BeachFrom, 1.0, Math.Abs(off - 360.0 * Math.Floor(off / 360.0 + 0.5)) / halves[k]));
        }
        return most;
    }

    public double Beached(double bearing)
    {
        bearing = Turned(bearing);
        int b = At((int)Math.Floor(bearing));
        return beached[b] + (beached[At(b + 1)] - beached[b]) * (bearing - Math.Floor(bearing));
    }

    public double Headland(double bearing, double spread)
    {
        double level = spread / Spreads * Levels;
        if (level > Levels) return Averaged(Cliff, bearing, spread);
        bearing = Turned(bearing);
        int l = Math.Min(Levels - 1, (int)level), b = At((int)Math.Floor(bearing)), c = At(b + 1);
        double u = bearing - Math.Floor(bearing), low = headlands[l * Round + b] + (headlands[l * Round + c] - headlands[l * Round + b]) * u, high = headlands[(l + 1) * Round + b] + (headlands[(l + 1) * Round + c] - headlands[(l + 1) * Round + b]) * u;
        return low + (high - low) * (level - l);
    }

    static double Averaged(Func<double, double> on, double bearing, double spread)
    {
        double sum = 0.0;
        for (int k = -IslandRecipe.HeadlandTaps; k <= IslandRecipe.HeadlandTaps; k++) sum += on(bearing + k * spread);
        return sum / (2 * IslandRecipe.HeadlandTaps + 1);
    }

    void Tell()
    {
        for (int b = 0; b < Round; b++)
        {
            beached[b] = Averaged(Beach, b, SeaSpread);
            for (int l = 0; l <= Levels; l++) headlands[l * Round + b] = Averaged(Cliff, b, l * Spreads / Levels);
        }
    }

    public double Cliff(double bearing) => PlainSums.Edge(-IslandShore.CliffSoft, IslandShore.CliffSoft, StandAt(bearing) - cliffFrom);
}
