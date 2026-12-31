using System;

// The long ages when what the water carries off ends up somewhere (#1819, -dirt-stays): the same water, but what it cuts breaks into boulders, gravel and mud, hard rock into more of the large, and each lies down where the water no longer bears it, boulders first. What lies slides out over the ground beside it until it is no steeper than its kind lies, so a valley's floor fills and a fan opens. Soil that only creeps downhill stays soil. At every cell the ground is the start, less all that ever broke there, and what lies there of the three; whole numbers only (WaterCuts).
public sealed partial class LongAges
{
    public const int Boulders = 0, Gravel = 1, Mud = 2, Sizes = 3;
    static readonly double[] OfHard = { 60.0, 104.0 }, OfSoft = { 16.0, 90.0 }, OfSoil = { 0.0, 52.0 };
    static readonly double[] Bears = { 110000.0, 60000.0, 24000.0 }, LiesSteep = { 64.0, 40.0, 11.0 }, Settles = { 200.0, 230.0, 110.0 };
    static readonly double[] SlidesOver = { 120.0, 20.0, 5.0 };
    const double Tools = 520.0, ToolsFrom = 4000.0, Bare = 74.0, Covers = 190.0, Creeps = 100.0, Knocks = 2100.0, Floods = 1500.0, FloodSteep = 22.0, FloodDeep = 52000.0, FloodLays = 26000.0, Grinds = 110.0, Least = 16000.0, BlocksFrom = 56.0, BlocksWhole = 200.0;

    public int[][] lying, broken;
    public double cutAll, laidAll;
    double[][] loads;
    double[] rooted, covered;

    void Finer(int l, int had)
    {
        int n = wide * wide;
        var lay = lying;
        var broke = broken;
        lying = new int[Sizes][];
        broken = new int[Sizes][];
        for (int k = 0; k < Sizes; k++)
        {
            lying[k] = new int[n];
            broken[k] = new int[n];
        }
        if (l == 0) return;
        for (int c = 0; c < n; c++)
        {
            double under = start[c] - (double)ground[c];
            for (int k = 0; k < Sizes; k++)
            {
                lying[k][c] = (int)Math.Floor(Between(lay[k], had, c) * (double)holds[c] / 256.0);
                under += lying[k][c];
            }
            if (under < 0.0)
            {
                ground[c] += (int)under;
                under = 0.0;
            }
            broken[Boulders][c] = (int)Math.Floor(Between(broke[Boulders], had, c) * (double)holds[c] / 256.0);
            broken[Gravel][c] = (int)Math.Floor(Between(broke[Gravel], had, c) * (double)holds[c] / 256.0);
            broken[Mud][c] = (int)under - broken[Boulders][c] - broken[Gravel][c];
        }
    }

    double LyingAt(int c) => (double)lying[0][c] + lying[1][c] + lying[2][c];

    void Carried(int years)
    {
        if (loads == null || loads[0].Length != wide * wide)
        {
            loads = new[] { new double[wide * wide], new double[wide * wide], new double[wide * wide] };
            rooted = new double[wide * wide];
            covered = new double[wide * wide];
        }
        Breaks(years);
        Settled();
        CreptDown(years);
        for (int pass = 0; pass < 3; pass++) SlidOut();
    }

    void Breaks(int years)
    {
        double each = (double)cell * cell;
        for (int r = 0; r < reach; r++)
        {
            int c = order[r], o = Into(c);
            loads[0][c] = loads[1][c] = loads[2][c] = 0.0;
            if (o < 0) continue;
            double root = rooted[c] = Math.Floor(WaterCuts.Root(water[c] * each) / 256.0);
            double h = ground[c], below = Math.Max(ground[o], 0);
            if (h <= below || pooled[c]) continue;
            double way = link[c * Links + flow[c]], lies = LyingAt(c), loose = lies + soil[c];
            double armour = lies > 0.0 ? Math.Floor(lying[Boulders][c] * 150.0 / loose) : 0.0;
            double inSoil = WaterCuts.Cut(h, below, WaterCuts.Force(Math.Floor(asked.soil * (double)holds[c] * (256.0 - Math.Max(armour, covered[c])) * (256.0 - Bare + Math.Floor(Math.Min(1.0, root / ToolsFrom) * Tools)) / 16777216.0), years, root, way)), cut = h - inSoil, now = inSoil;
            if (cut > loose)
            {
                double left = Math.Floor(years * (cut - loose) / cut), rock = Math.Max(h - loose, below);
                now = WaterCuts.Cut(rock, below, WaterCuts.Force(Math.Floor(softness[c] * (256.0 - Bare + Math.Floor(Math.Min(1.0, root / ToolsFrom) * Tools)) * (256.0 - covered[c]) / 65536.0), left, root, way));
            }
            double holdsTo = WaterCuts.Stands(ground[o], way, steepest[c]);
            if (holds[c] > 0 && now > holdsTo) now -= Math.Floor((now - holdsTo) * holds[c] / 256.0);
            cutAll += Math.Floor((h - now) * each / 65536.0);
            Loosened(c, h - now, Math.Floor((h - below) / way), steepest[c] == AgesAsked.HardStands);
            ground[c] = (int)now;
        }
    }

    void Loosened(int c, double less, double steep, bool ofHard)
    {
        double lies = LyingAt(c), off = Math.Min(less, lies);
        if (off > 0.0)
        {
            double a = Math.Floor(off * lying[Boulders][c] / lies), b = Math.Floor(off * lying[Gravel][c] / lies), m = Math.Min(off - a - b, lying[Mud][c]);
            b += Math.Min(off - a - b - m, lying[Gravel][c] - b);
            a = off - b - m;
            Moved(c, Boulders, a);
            Moved(c, Gravel, b);
            Moved(c, Mud, m);
            less -= off;
        }
        if (less <= 0.0) return;
        double earth = Math.Min(less, soil[c]);
        soil[c] -= (int)earth;
        Broke(c, earth, 0.0, OfSoil);
        Broke(c, less - earth, Math.Max(0.0, Math.Min(256.0, Math.Floor((steep - BlocksFrom) * 256.0 / (BlocksWhole - BlocksFrom)))), ofHard ? OfHard : OfSoft);
    }

    void Moved(int c, int size, double by)
    {
        lying[size][c] -= (int)by;
        loads[size][c] += by;
    }

    void Broke(int c, double by, double blocks, double[] shares)
    {
        if (by <= 0.0) return;
        double a = Math.Floor(by * shares[0] * blocks / 65536.0), b = Math.Floor(by * shares[1] / 256.0), m = by - a - b;
        broken[Boulders][c] += (int)a;
        broken[Gravel][c] += (int)b;
        broken[Mud][c] += (int)m;
        loads[Boulders][c] += a;
        loads[Gravel][c] += b;
        loads[Mud][c] += m;
    }

    void Settled()
    {
        double each = (double)cell * cell;
        for (int r = reach - 1; r >= 0; r--)
        {
            int c = order[r], o = Into(c);
            if (o < 0) continue;
            double way = link[c * Links + flow[c]], falls = ground[c] - (double)Math.Max(ground[o], 0), pool = pooled[c] ? level[c] - ground[c] : 0.0;
            double bears = pooled[c] ? 0.0 : Math.Floor(rooted[c] * Math.Max(0.0, falls) / way);
            covered[c] = pooled[c] ? 0.0 : Math.Floor(Covers * Math.Max(0.0, Bears[Gravel] - bears) / Bears[Gravel] * Math.Min(1.0, loads[Gravel][c] / 8192.0));
            Ground(c, way);
            for (int k = 0; k < Sizes; k++)
            {
                double carried = loads[k][c];
                if (carried <= 0.0) continue;
                double lies = 0.0;
                if (bears < Bears[k] && holds[c] > 0)
                {
                    double room = pooled[c] ? pool : Math.Floor((Math.Floor(way * LiesSteep[k]) - falls) / 2.0);
                    lies = Math.Floor(Math.Min(Math.Max(0.0, room), Math.Floor(carried * Settles[k] * (Bears[k] - bears) / (Bears[k] * 256.0))) * holds[c] / 256.0);
                    lying[k][c] += (int)lies;
                    ground[c] += (int)lies;
                    falls += lies;
                    laidAll += Math.Floor(lies * each / 65536.0);
                    pool -= lies;
                }
                loads[k][o] += carried - lies;
            }
            if (rooted[c] > Floods && falls < way * FloodSteep && loads[Mud][c] > 4096.0) Overbank(c, o);
        }
    }

    void Overbank(int c, int into)
    {
        double left = Math.Floor(Math.Min(loads[Mud][into], loads[Mud][c]) / 6.0), high = ground[c] + FloodDeep;
        for (int k = 0; k < Links; k++)
        {
            int o = c + StepY[k] * wide + StepX[k];
            if (o == into || flow[o] < 0 || ground[o] >= high || Into(o) == c && rooted[o] > Floods) continue;
            double lies = Math.Floor(Math.Min(Math.Min(left, FloodLays), Math.Floor((high - ground[o]) / 3.0)) * holds[o] / 256.0);
            lying[Mud][o] += (int)lies;
            ground[o] += (int)lies;
            loads[Mud][into] -= lies;
            left -= lies;
        }
    }

    void Ground(int c, double way)
    {
        double a = Math.Floor(loads[Boulders][c] * Math.Min(128.0, Math.Floor(way * Knocks / 262144.0)) / 256.0), b = Math.Floor(loads[Gravel][c] * Math.Floor(way * Grinds / 1024.0) / 65536.0);
        loads[Boulders][c] -= a;
        loads[Gravel][c] += a - b;
        loads[Mud][c] += b;
        broken[Boulders][c] -= (int)a;
        broken[Gravel][c] += (int)(a - b);
        broken[Mud][c] += (int)b;
    }

    void CreptDown(int years)
    {
        double share = Math.Min(40.0, Math.Floor(asked.creep * Creeps * years / ((double)cell * cell / 65536.0) / 1048576.0));
        if (share <= 0.0) return;
        for (int r = 0; r < reach; r++) level[order[r]] = 0.0;
        for (int r = 0; r < reach; r++)
        {
            int c = order[r];
            if (flow[c] < 0) continue;
            for (int k = 0; k < 2; k++)
            {
                int o = c + (k == 0 ? 1 : wide);
                if (flow[o] < 0 || ground[o] <= 0) continue;
                double by = Math.Floor((ground[c] - (double)ground[o]) * share * Math.Min(holds[c], holds[o]) / 65536.0);
                level[c] -= by;
                level[o] += by;
            }
        }
        for (int pass = 0; pass < 2; pass++)
            for (int r = 0; r < reach; r++)
            {
                int c = order[r];
                if (flow[c] < 0 || level[c] == 0.0 || level[c] > 0.0 != (pass == 1)) continue;
                if (pass == 0)
                {
                    double less = -level[c], lies = Math.Min(less, lying[Mud][c]);
                    lying[Mud][c] -= (int)lies;
                    broken[Mud][c] += (int)(less - lies);
                    soil[c] = (int)Math.Max(0.0, soil[c] - (less - lies));
                }
                else
                {
                    broken[Mud][c] -= (int)level[c];
                    soil[c] += (int)level[c];
                }
                ground[c] += (int)level[c];
            }
    }

    void SlidOut()
    {
        for (int r = reach - 1; r >= 0; r--)
        {
            int c = order[r];
            double lies = LyingAt(c);
            if (lies < Least || flow[c] < 0) continue;
            double rests = Math.Floor((lying[0][c] * SlidesOver[0] + lying[1][c] * SlidesOver[1] + lying[2][c] * SlidesOver[2]) / lies);
            for (int k = 0; k < Links; k++)
            {
                int o = c + StepY[k] * wide + StepX[k];
                if (flow[o] < 0 || holds[o] == 0) continue;
                double over = ground[c] - (double)ground[o] - Math.Floor(link[c * Links + k] * rests);
                if (over <= 64.0) continue;
                double by = Math.Floor(Math.Min(over / 5.0, (lies - Least) / 3.0) * holds[o] / 256.0);
                for (int s = 0; s < Sizes; s++)
                {
                    int part = (int)Math.Floor(by * lying[s][c] / lies);
                    lying[s][c] -= part;
                    lying[s][o] += part;
                    ground[c] -= part;
                    ground[o] += part;
                }
                lies = LyingAt(c);
                if (lies < Least) break;
            }
        }
    }

    public void Down(double[] goes)
    {
        for (int r = reach - 1; r >= 0; r--)
        {
            int c = order[r], o = Into(c);
            if (o < 0) continue;
            goes[o] += goes[c];
            goes[c] = 0.0;
        }
    }
}
