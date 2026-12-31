using System;

// An island worn by thousands of years of water (#1770): the rule of WaterCuts on a grid, solved from the sea upward (Braun and Willett 2013), so a step may be a thousand years long and a small nudge stays small. The ground is worn coarse first, then at half the cell, then at half again, what was worn laid each time under the island's own finer ground. The cells stand a little aside of their grid, or valleys would run along its lines. Whole numbers only (WaterCuts).
public sealed partial class LongAges
{
    public const int Aside = 90, Links = 8;
    static readonly int[] StepX = { 1, 0, -1, 0, 1, -1, -1, 1 }, StepY = { 0, 1, 0, -1, 1, 1, -1, -1 };

    public readonly AgesAsked asked;
    public int wide, cell;
    public int[] ground, soil, holds, rain, start;
    public int[] asideX, asideY, link, leans, flow, order;
    public double[] water, load, level;
    LowestFirst open;
    bool[] done, pooled;
    double[] softness;
    double[] steepest;

    public LongAges(AgesAsked asked)
    {
        this.asked = asked;
        int coarser = 1 << (asked.levels - 1);
        for (int l = 0; l < asked.levels; l++, coarser /= 2) Level(l, coarser);
    }

    void Level(int l, int coarser)
    {
        int had = wide;
        int[] was = null, soiled = soil;
        if (l > 0)
        {
            was = ground;
            for (int c = 0; c < was.Length; c++) was[c] -= start[c];
        }
        wide = (asked.wide - 1) / coarser + 1;
        cell = asked.cell * coarser;
        int n = wide * wide;
        start = Taken(asked.ground, coarser);
        holds = Taken(asked.holds, coarser);
        rain = Taken(asked.rain, coarser);
        ground = (int[])start.Clone();
        soil = new int[n];
        for (int c = 0; c < n; c++)
        {
            if (l == 0)
            {
                soil[c] = start[c] > 0 ? AgesAsked.FirstSoil : 0;
                continue;
            }
            ground[c] += (int)Math.Floor((double)Between(was, had, c) * holds[c] / 256.0);
            if (start[c] > 0) ground[c] = Math.Max(ground[c], Math.Min(start[c], AgesAsked.LeastLand));
            soil[c] = Between(soiled, had, c);
        }
        if (asked.dirtStays) Finer(l, had);
        Lay(l);
        int steps = asked.StepsOf(l), years = asked.YearsOf(l);
        for (int s = 0; s < steps; s++) Step(years / steps);
        Gathered();
    }

    int[] Taken(int[] from, int every)
    {
        var to = new int[wide * wide];
        for (int y = 0; y < wide; y++)
            for (int x = 0; x < wide; x++) to[y * wide + x] = from[y * every * asked.wide + x * every];
        return to;
    }

    int Between(int[] from, int had, int c)
    {
        int x = c % wide, y = c / wide, a = Math.Min(y / 2, had - 1) * had + Math.Min(x / 2, had - 1);
        int right = (x & 1) == 1 && x / 2 < had - 1 ? 1 : 0, down = (y & 1) == 1 && y / 2 < had - 1 ? had : 0;
        return (int)Math.Floor(((double)from[a] + from[a + right] + from[a + down] + from[a + right + down]) / 4.0);
    }

    void Lay(int l)
    {
        int n = wide * wide;
        asideX = new int[n];
        asideY = new int[n];
        link = new int[n * Links];
        leans = new int[n * Links];
        flow = new int[n];
        order = new int[n];
        water = new double[n];
        load = new double[n];
        level = new double[n];
        done = new bool[n];
        pooled = new bool[n];
        softness = new double[n];
        steepest = new double[n];
        open = new LowestFirst(n);
        for (int c = 0; c < n; c++)
        {
            asideX[c] = (int)((Seeded.Grain(asked.seed, c, 11 + l) * 2f - 1f) * Aside);
            asideY[c] = (int)((Seeded.Grain(asked.seed, c, 31 + l) * 2f - 1f) * Aside);
        }
        for (int c = 0; c < n; c++)
            for (int k = 0; k < Links; k++)
            {
                int x = c % wide + StepX[k], y = c / wide + StepY[k];
                if (x < 0 || y < 0 || x >= wide || y >= wide) continue;
                int o = y * wide + x;
                leans[c * Links + k] = 4096 - (int)(Seeded.Grain(asked.seed + 51 + l, c, k) * asked.wanders);
                double dx = StepX[k] * 256 + asideX[o] - asideX[c], dy = StepY[k] * 256 + asideY[o] - asideY[c];
                link[c * Links + k] = (int)Math.Floor(WaterCuts.Root((dx * dx + dy * dy) * 65536.0) * cell / 65536.0);
            }
    }

    void Step(int years)
    {
        Drained();
        Gathered();
        Hardness();
        if (asked.dirtStays)
        {
            Carried(years);
            return;
        }
        CutDown(years);
        if (asked.widens > 0) Widened(years);
        LaidDown(years);
        Crept(years);
    }

    void Drained()
    {
        int n = wide * wide;
        open.Clear();
        for (int c = 0; c < n; c++)
        {
            int x = c % wide, y = c / wide;
            bool edge = ground[c] <= 0 || x == 0 || y == 0 || x == wide - 1 || y == wide - 1;
            done[c] = edge;
            flow[c] = -1;
            if (!edge) continue;
            level[c] = ground[c];
            if (Shore(x, y)) open.Push(ground[c], c);
        }
        int reached = 0;
        while (open.Count > 0)
        {
            int c = open.Pop();
            order[reached++] = c;
            int x = c % wide, y = c / wide;
            double at = level[c];
            for (int k = 0; k < Links; k++)
            {
                int i = x + StepX[k], j = y + StepY[k];
                if (i < 0 || j < 0 || i >= wide || j >= wide) continue;
                int o = j * wide + i;
                if (done[o]) continue;
                done[o] = true;
                flow[o] = 0;
                level[o] = Math.Max(ground[o], at + 1.0);
                open.Push(level[o], o);
            }
        }
        reach = reached;
        for (int r = 0; r < reached; r++)
        {
            int c = order[r];
            pooled[c] = level[c] > ground[c];
            Steepest(c);
        }
    }

    int reach;

    bool Shore(int x, int y)
    {
        for (int k = 0; k < Links; k++)
        {
            int i = x + StepX[k], j = y + StepY[k];
            if (i >= 0 && j >= 0 && i < wide && j < wide && ground[j * wide + i] > 0) return true;
        }
        return false;
    }

    void Steepest(int c)
    {
        if (flow[c] < 0) return;
        int x = c % wide, y = c / wide, best = -1;
        double most = 0.0;
        for (int k = 0; k < Links; k++)
        {
            int o = (y + StepY[k]) * wide + x + StepX[k];
            double falls = level[c] - level[o];
            if (falls <= 0.0) continue;
            double slope = Math.Floor(falls * leans[c * Links + k] / link[c * Links + k]);
            if (slope < most || (slope == most && best >= 0)) continue;
            most = slope;
            best = k;
        }
        flow[c] = best;
    }

    public int Into(int c) => flow[c] < 0 ? -1 : c + StepY[flow[c]] * wide + StepX[flow[c]];

    void Gathered()
    {
        for (int r = 0; r < reach; r++) water[order[r]] = 0.0;
        for (int r = reach - 1; r >= 0; r--)
        {
            int c = order[r], o = Into(c);
            if (o < 0) continue;
            water[c] += rain[c];
            water[o] += water[c];
        }
    }

    void Hardness()
    {
        for (int r = 0; r < reach; r++)
        {
            int c = order[r];
            softness[c] = Math.Floor((double)asked.SoftnessAt(ground[c] - soil[c], c % wide * cell, c / wide * cell, out int stands) * holds[c] / 256.0);
            steepest[c] = stands;
        }
    }

    void CutDown(int years)
    {
        double each = (double)cell * cell;
        for (int r = 0; r < reach; r++)
        {
            int c = order[r], o = Into(c);
            load[c] = 0.0;
            if (o < 0) continue;
            double h = ground[c], below = Math.Max(ground[o], 0);
            if (h <= below || pooled[c]) continue;
            double root = Math.Floor(WaterCuts.Root(water[c] * each) / 256.0), way = link[c * Links + flow[c]];
            double inSoil = WaterCuts.Cut(h, below, WaterCuts.Force(Math.Floor(asked.soil * (double)holds[c] / 256.0), years, root, way)), cut = h - inSoil, now = inSoil;
            if (cut > soil[c])
            {
                double left = Math.Floor(years * (cut - soil[c]) / cut), rock = Math.Max(h - soil[c], below);
                now = WaterCuts.Cut(rock, below, WaterCuts.Force(softness[c], left, root, way));
            }
            double holdsTo = WaterCuts.Stands(ground[o], way, steepest[c]);
            if (holds[c] > 0 && now > holdsTo) now -= Math.Floor((now - holdsTo) * holds[c] / 256.0);
            load[c] = h - now;
            soil[c] = (int)Math.Max(0.0, soil[c] - load[c]);
            ground[c] = (int)now;
        }
    }

    void Widened(int years)
    {
        double each = (double)cell * cell, from = Math.Floor(asked.widensFrom * 65536.0 * 256.0 / each);
        for (int r = 0; r < reach; r++)
        {
            int c = order[r];
            if (flow[c] < 0 || water[c] < from || pooled[c]) continue;
            double root = Math.Floor(WaterCuts.Root(water[c] * each) / 256.0);
            for (int k = 0; k < Links; k++)
            {
                int o = c + StepY[k] * wide + StepX[k];
                if (ground[o] <= ground[c] || holds[o] == 0 || water[o] >= water[c]) continue;
                double now = WaterCuts.Cut(ground[o], ground[c], WaterCuts.Force(Math.Floor(asked.widens * (double)holds[o] / 256.0), years, root, link[c * Links + k]));
                load[c] += ground[o] - now;
                soil[o] = (int)Math.Max(0.0, soil[o] - (ground[o] - now));
                ground[o] = (int)now;
            }
        }
    }

    void LaidDown(int years)
    {
        for (int r = reach - 1; r >= 0; r--)
        {
            int c = order[r], o = Into(c);
            if (o < 0) continue;
            double carried = load[c], lies;
            if (pooled[c]) lies = Math.Min(carried, level[c] - ground[c]);
            else
            {
                lies = WaterCuts.Lies(carried, Math.Floor(water[c] / 256.0), asked.slack);
                double room = Math.Floor(link[c * Links + flow[c]] * (double)AgesAsked.LiesTo) - (ground[c] - Math.Max(ground[o], 0));
                lies = Math.Max(0.0, Math.Min(lies, Math.Floor(room / 2.0)));
            }
            lies = Math.Floor(lies * holds[c] / 256.0);
            ground[c] += (int)lies;
            soil[c] += (int)lies;
            load[o] += carried - lies;
        }
    }

    void Crept(int years)
    {
        double share = Math.Min(40.0, Math.Floor(asked.creep * (double)years * 256.0 / ((double)cell * cell / 65536.0) / 1048576.0));
        if (share <= 0.0) return;
        for (int r = 0; r < reach; r++)
        {
            int c = order[r], x = c % wide, y = c / wide;
            if (flow[c] < 0 || holds[c] == 0) continue;
            double round = 0.0;
            int beside = 0;
            for (int k = 0; k < 4; k++)
            {
                int o = (y + StepY[k]) * wide + x + StepX[k];
                if (ground[o] <= 0) continue;
                round += ground[o];
                beside++;
            }
            level[c] = beside < 4 ? 0.0 : Math.Floor((round - 4.0 * ground[c]) * share * holds[c] / 65536.0);
        }
        for (int r = 0; r < reach; r++)
        {
            int c = order[r];
            if (flow[c] < 0 || holds[c] == 0) continue;
            ground[c] += (int)level[c];
            soil[c] = (int)Math.Max(0.0, soil[c] + level[c]);
        }
    }

    public int Metres(double metres) => (int)Math.Floor(metres * 256.0 / cell);
}
