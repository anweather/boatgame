using System;

// What a worn island's streams bring to the sea, laid before their mouths and along its shore (#1819, -dirt-stays), on cells twice as wide as the land's: the load leaves each mouth a little at a time and goes from cell to cell, by ways of its own so that a mouth's fan has arms, outward, and along the shore the way the waves drive it where they come in. Boulders come first and lie by the mouth, gravel builds a shelf that shallows to it, with bars between the arms the stream keeps open, mud goes on to the lee and lies there in flats; what comes past the shelf's edge lies on its foot, far under any keel, and the rest is gone to deep water. Whole numbers only (WaterCuts).
public sealed partial class SeaFilled
{
    public const double Metre = WaterCuts.One, OpenEdge = 13.0 * Metre, ReefEdge = 11.0 * Metre, Never = -1e9;
    const int Passes = 84, Way8 = 8;
    static readonly int[] StepX = { 1, 0, -1, 0, 1, -1, -1, 1 }, StepY = { 0, 1, 0, -1, 1, 1, -1, -1 };
    static readonly int[] Brings = { 12, 56, 56 };
    static readonly double[] Lies = { 900.0, 74.0, 15.0 }, LiesInLee = { 900.0, 96.0, 52.0 };

    readonly LongAges ages;
    public readonly int wide, many;
    public readonly double[] bed, top;
    readonly double[] was, foot, brink;
    public readonly double[][] laid, cap;
    public readonly int[] lee, landLee, toShore, toMouth, toArm, toReef, still, stones;
    readonly int[] shares;
    readonly double edge;

    public SeaFilled(LongAges ages, int[] ground, double[][] brought, bool[] keptDeep)
    {
        this.ages = ages;
        wide = (ages.wide - 1) / 2 + 1;
        many = wide * wide;
        bed = new double[many];
        top = new double[many];
        for (int c = 0; c < many; c++) bed[c] = ground[Fine(c)];
        was = (double[])bed.Clone();
        foot = new double[many];
        brink = new double[many];
        laid = new[] { new double[many], new double[many], new double[many], new double[many] };
        cap = new[] { new double[many], new double[many], new double[many] };
        lee = new int[many];
        landLee = new int[many];
        toReef = new int[many];
        toShore = new int[many];
        toMouth = new int[many];
        toArm = new int[many];
        still = new int[many];
        stones = new int[many];
        shares = new int[many * Way8];
        var mouths = Mouths(brought);
        Far(toShore, c => bed[c] > 0.0 ? 0 : int.MaxValue / 2);
        edge = OpenEdge;
        for (int c = 0; c < many; c++) if (OnAReef(c)) edge = ReefEdge;
        Lees(landLee, 0);
        Lees(lee, 236);
        Far(toReef, c => OnAReef(c) ? 0 : int.MaxValue / 2);
        double most = 1.0;
        for (int c = 0; c < many; c++) most = Math.Max(most, mouths[1][c]);
        Far(toMouth, c => mouths[1][c] <= 0.0 ? int.MaxValue / 2 : (int)Math.Floor(26.0 * (256.0 - WaterCuts.Root(Math.Floor(mouths[1][c] * 65536.0 / most))) / 256.0) * 10);
        var arms = new bool[many];
        for (int c = 0; c < many; c++) if (mouths[1][c] > most / 14.0) Arms(c, arms, mouths[1][c] > most / 5.0 ? 4 : 3);
        Far(toArm, c => arms[c] ? 0 : int.MaxValue / 2);
        Stills();
        Stones();
        Caps(keptDeep);
        Shares();
        Brought(mouths);
        for (int pass = 0; pass < 10; pass++) Slid(62.0);
        for (int pass = 0; pass < 10; pass++) Slid(26.0);
        Sanded();
        Shorewards();
    }

    int Fine(int c) => c / wide * 2 * ages.wide + c % wide * 2;

    bool Wet(int c) => bed[c] <= 0.0;

    bool OnAReef(int c) => toShore[c] > 100 && bed[c] <= 0.0 && was[c] > -1.3 * Metre;

    bool Inside(int c)
    {
        int x = c % wide, y = c / wide;
        return x > 0 && y > 0 && x < wide - 1 && y < wide - 1;
    }

    double[][] Mouths(double[][] brought)
    {
        var to = new[] { new double[many], new double[many], new double[many] };
        for (int c = 0; c < brought[0].Length; c++)
        {
            if (brought[0][c] + brought[1][c] + brought[2][c] <= 0.0) continue;
            int at = SeaBy(c % ages.wide / 2, c / ages.wide / 2);
            if (at < 0) continue;
            for (int k = 0; k < LongAges.Sizes; k++) to[k][at] += brought[k][c];
        }
        return to;
    }

    int SeaBy(int x, int y)
    {
        int found = -1, nearest = int.MaxValue;
        for (int n = 0; n < 121; n++)
        {
            int i = n % 11 - 5, j = n / 11 - 5, off = Math.Max(Math.Abs(i), Math.Abs(j)), c = (y + j) * wide + x + i;
            if (off >= nearest || x + i < 1 || y + j < 1 || x + i >= wide - 1 || y + j >= wide - 1 || !Wet(c)) continue;
            (found, nearest) = (c, off);
        }
        return found;
    }

    void Lees(int[] lee, int byAReef)
    {
        double e = ages.asked.fromEast, n = ages.asked.fromNorth, big = Math.Max(1.0, Math.Max(Math.Abs(e), Math.Abs(n)));
        bool across = Math.Abs(e) >= Math.Abs(n);
        int ahead = across ? Math.Sign(e) : Math.Sign(n);
        double aside = Math.Floor((across ? n : e) * 256.0 / big);
        int fades = Math.Max(1, ages.cell * 2 * 256 / (420 * 256));
        for (int a = 0; a < wide; a++)
        {
            int along = ahead > 0 ? wide - 1 - a : a;
            for (int b = 0; b < wide; b++)
            {
                int c = across ? b * wide + along : along * wide + b, from = along + ahead;
                if (!Wet(c))
                {
                    lee[c] = 256;
                    continue;
                }
                if (OnAReef(c)) lee[c] = byAReef;
                if (from < 0 || from >= wide) continue;
                double at = b * 256.0 + aside;
                int low = (int)Math.Floor(at / 256.0), part = (int)(at - low * 256.0);
                if (low < 0 || low + 1 >= wide) continue;
                int p = across ? low * wide + from : from * wide + low, q = across ? p + wide : p + 1;
                lee[c] = Math.Max(lee[c], (lee[p] * (256 - part) + lee[q] * part) / 256 - fades);
            }
        }
    }

    void Far(int[] to, Func<int, int> at)
    {
        for (int c = 0; c < many; c++) to[c] = at(c);
        for (int pass = 0; pass < 2; pass++)
            for (int m = 0; m < many; m++)
            {
                int c = pass == 0 ? m : many - 1 - m, x = c % wide, y = c / wide, s = pass == 0 ? -1 : 1, least = to[c];
                bool side = x + s >= 0 && x + s < wide, up = y + s >= 0 && y + s < wide, other = x - s >= 0 && x - s < wide;
                if (side) least = Math.Min(least, to[c + s] + 10);
                if (up) least = Math.Min(least, to[c + s * wide] + 10);
                if (up && side) least = Math.Min(least, to[c + s * wide + s] + 14);
                if (up && other) least = Math.Min(least, to[c + s * wide - s] + 14);
                to[c] = least;
            }
    }

    double Rough(int x, int y, int size, int salt)
    {
        int i = x / size, j = y / size, u = (x - i * size) * 256 / size, v = (y - j * size) * 256 / size;
        double a = Of(i, j, salt) * (256.0 - u) + Of(i + 1, j, salt) * u, b = Of(i, j + 1, salt) * (256.0 - u) + Of(i + 1, j + 1, salt) * u;
        return Math.Floor((a * (256.0 - v) + b * v) / 65536.0) - 128.0;
    }

    int Of(int i, int j, int salt) => (int)(Seeded.Grain(ages.asked.seed + salt, i, j) * 256f);

    void Arms(int mouth, bool[] arms, int many1)
    {
        double outX = 0.0, outY = 0.0;
        for (int n = 0; n < 81; n++)
        {
            int i = n % 9 - 4, j = n / 9 - 4, c = mouth + j * wide + i;
            if (c < 0 || c >= many || !Wet(c)) continue;
            outX += i;
            outY += j;
        }
        double length = WaterCuts.Root(Math.Max(1.0, outX * outX + outY * outY));
        for (int a = 0; a < many1; a++)
        {
            double turn = Math.Floor((a - (many1 - 1) * 0.5) * 210.0 + Seeded.Grain(ages.asked.seed + 76, mouth, a) * 120.0 - 60.0);
            double x = mouth % wide * 256.0, y = mouth / wide * 256.0, goes = 9.0 + Math.Floor(Seeded.Grain(ages.asked.seed + 77, mouth, a) * 8f);
            for (int step = 0; step < goes * 2.0; step++)
            {
                turn += Math.Floor(Seeded.Grain(ages.asked.seed + 78, mouth, a * 64 + step) * 90f) - 45.0;
                x += Math.Floor((outX * 256.0 - outY * turn) * 128.0 / (length * 256.0));
                y += Math.Floor((outY * 256.0 + outX * turn) * 128.0 / (length * 256.0));
                int i = (int)Math.Floor(x / 256.0), j = (int)Math.Floor(y / 256.0), c = j * wide + i;
                if (i < 1 || j < 1 || i >= wide - 1 || j >= wide - 1 || !Wet(c)) break;
                arms[c] = true;
            }
        }
    }

    void Caps(bool[] keptDeep)
    {
        for (int c = 0; c < many; c++)
        {
            int x = c % wide, y = c / wide;
            if (!Wet(c)) continue;
            double rough = Math.Floor((Rough(x, y, 9, 71) * 2.0 + Rough(x, y, 4, 72)) / 3.0), open = 256.0 - lee[c], off = toShore[c] * 0.8, mouth = Math.Max(0.0, Math.Min(toMouth[c] * 0.8, 4000.0) + Rough(x, y, 11, 79) * 0.6 + rough * 0.15);
            double near = Math.Max(0.0, 256.0 - Math.Floor(mouth * 256.0 / 165.0)), shelf = Math.Floor((90.0 + off * 4.6 + Math.Max(0.0, Math.Min(mouth, 330.0) - 60.0) * 3.2 + open * 0.42 - rough * 1.1) * Metre / 256.0);
            double front = Math.Floor(near * (rough * 1.7 + Rough(x, y, 3, 81) * 0.7 + 104.0 - open * 0.06) * Metre / 65536.0 * 1.5 - (256.0 - near) * Metre / 330.0), arm = Math.Min(256.0, toArm[c] * 11.0);
            double bars = Math.Floor((front * arm - Metre * 0.75 * (256.0 - arm)) / 256.0);
            cap[LongAges.Gravel][c] = Math.Min(Math.Floor(Metre * 0.9), Math.Max(bars, arm < 256.0 && near > 0.0 ? Math.Min(-shelf, bars) : -shelf));
            cap[LongAges.Mud][c] = arm < 128.0 && near > 40.0 ? bars : Math.Min(Math.Floor(Metre * 0.12), Math.Floor((lee[c] * 0.55 - 150.0 - open * 3.0 - off * 4.2 + rough * 1.3) * Metre / 256.0));
            cap[LongAges.Boulders][c] = cap[LongAges.Gravel][c];
            if (edge < OpenEdge) Lagoon(c, off, mouth);
            if (was[c] > OutOfSight) Sorted(c);
            if (OnAReef(c) || keptDeep != null && keptDeep[Fine(c)]) cap[0][c] = cap[1][c] = cap[2][c] = Never;
            brink[c] = Math.Floor(edge * (216.0 + Rough(x, y, 13, 75) * 1.1 + rough * 0.4) / 256.0);
            foot[c] = -edge - Math.Floor((1500.0 + off * 9.0 - rough * 6.0) * Metre / 256.0);
            top[c] = was[c] < -edge ? foot[c] : Math.Max(cap[1][c], cap[2][c]);
        }
    }

    void Lagoon(int c, double off, double mouth)
    {
        double reef = Math.Min(toReef[c] * 0.8, 4000.0), way = Math.Max(0.0, Math.Min(256.0, Math.Floor(400.0 - off * 780.0 / Math.Max(1.0, off + reef)))), tongue = Math.Max(0.0, Math.Min(256.0, Math.Floor(350.0 - mouth * 1.35)));
        double inLee = Math.Max(0.0, Math.Min(256.0, (landLee[c] - 80.0) * 2.4)), fills = Math.Floor(way * tongue / 256.0), muds = Math.Max(fills, Math.Floor(way * inLee / 256.0));
        cap[LongAges.Gravel][c] = was[c] + Math.Floor((cap[LongAges.Gravel][c] - was[c]) * fills / 256.0);
        cap[LongAges.Boulders][c] = cap[LongAges.Gravel][c];
        cap[LongAges.Mud][c] = was[c] + Math.Floor((cap[LongAges.Mud][c] - was[c]) * muds / 256.0);
    }

    void Shares()
    {
        double e = -ages.asked.fromEast, n = -ages.asked.fromNorth, big = Math.Max(1.0, WaterCuts.Root(e * e + n * n));
        var weighs = new double[Way8];
        for (int c = 0; c < many; c++)
        {
            if (!Wet(c) || !Inside(c)) continue;
            double all = 0.0, here = Leads(c), wave = Math.Max(20.0, 150.0 + Rough(c % wide, c / wide, 6, 80) * 1.3);
            int first = -1;
            for (int k = 0; k < Way8; k++)
            {
                int o = c + StepY[k] * wide + StepX[k];
                weighs[k] = 0.0;
                if (!Wet(o)) continue;
                double w0 = 4.0, grain = Math.Floor(Seeded.Grain(ages.asked.seed + 73, c, k) * 256f), out1 = Math.Max(-14, Math.Min(14, toShore[o] - toShore[c]));
                double drives = Math.Floor((StepX[k] * e + StepY[k] * n) * (k < 4 ? 256.0 : 181.0) / big), surf = Math.Max(0.0, 256.0 - toShore[c] * 3.0);
                if (OnAReef(o)) w0 = 40.0;
                double leads = Leads(o) - here;
                double w = 26.0 + Math.Floor(grain * grain / 1024.0) + Math.Max(-24.0, Math.Min(90.0, leads * 3.0)) + Math.Max(-20.0, out1 * (toShore[c] > 60 ? 22.0 : 9.0)) + Math.Floor(Math.Max(0.0, drives) * (256.0 - lee[c]) * (60.0 + surf) * wave / 15360000.0);
                weighs[k] = OnAReef(o) ? w0 : Math.Max(4.0, w);
                all += weighs[k];
                if (first < 0) first = k;
            }
            if (first < 0) continue;
            int left = 65536;
            for (int k = 0; k < Way8; k++)
            {
                int part = (int)Math.Floor(weighs[k] * 65536.0 / all);
                shares[c * Way8 + k] = part;
                left -= part;
            }
            shares[c * Way8 + first] += left;
        }
    }

    double Leads(int c) => Rough(c % wide, c / wide, 5, 74);

    void Brought(double[][] mouths)
    {
        var goes = new[] { new double[many], new double[many], new double[many] };
        var next = new[] { new double[many], new double[many], new double[many] };
        for (int pass = 0; pass < Passes; pass++)
        {
            for (int c = 0; c < many; c++) if (Leaving(c, pass, mouths, goes) > 0.0) Passing(c, goes, next);
            (goes, next) = (next, goes);
            for (int k = 0; k < LongAges.Sizes; k++) Array.Clear(next[k], 0, many);
        }
    }

    static double Leaving(int c, int pass, double[][] mouths, double[][] goes)
    {
        double all = 0.0;
        for (int k = 0; k < LongAges.Sizes; k++)
        {
            if (pass < Brings[k]) goes[k][c] += Math.Floor(mouths[k][c] / Brings[k]);
            all += goes[k][c];
        }
        return all;
    }

    void Passing(int c, double[][] goes, double[][] next)
    {
        if (!Inside(c)) return;
        bool apron = was[c] < -edge;
        double keeps = apron ? 236.0 : 256.0;
        for (int k = 0; k < LongAges.Sizes; k++)
        {
            double here = goes[k][c];
            if (here < 64.0) continue;
            double shelf = Math.Max(0.0, Math.Min(256.0, Math.Floor((brink[c] + was[c]) * 460.0 / brink[c]))), room = Math.Floor(Math.Max(0.0, was[c] + Math.Floor((cap[k][c] - was[c]) * shelf / 256.0) - bed[c])), settles = Math.Floor((Lies[k] * (256.0 - lee[c]) + LiesInLee[k] * lee[c]) / 256.0);
            if (apron) (room, settles) = (Math.Max(0.0, foot[c] - bed[c]), Math.Max(settles, 260.0));
            double lies = Math.Min(Math.Min(Math.Floor(here * settles / 1024.0), Math.Floor(room / 2.0)), Math.Floor(Metre * 0.4));
            bed[c] += lies;
            laid[k][c] += lies;
            here = Math.Floor((here - lies * 4.0) * keeps / 256.0);
            for (int w = 0; w < Way8; w++)
            {
                int part = shares[c * Way8 + w];
                if (part > 0) next[k][c + StepY[w] * wide + StepX[w]] += Math.Floor(here * part / 65536.0);
            }
        }
    }

    double All(int c) => laid[0][c] + laid[1][c] + laid[2][c];

    void Slid(double steep)
    {
        double rests = Math.Floor(ages.cell * 2.0 * steep), restsAcross = Math.Floor(rests * 1.4);
        for (int c = 0; c < many; c++)
        {
            double lies = All(c);
            if (lies < 1024.0 || !Inside(c)) continue;
            for (int w = 0; w < Way8; w++)
            {
                int o = c + StepY[w] * wide + StepX[w];
                if (toShore[o] == 0 || top[o] <= Never) continue;
                double over = bed[c] - bed[o] - (w < 4 ? rests : restsAcross);
                if (over <= 256.0) continue;
                double by = Math.Floor(Math.Min(over / 4.0, lies / 3.0));
                for (int k = 0; k < LongAges.Sizes; k++)
                {
                    double part = Math.Floor(by * laid[k][c] / lies);
                    laid[k][c] -= part;
                    laid[k][o] += part;
                    bed[c] -= part;
                    bed[o] += part;
                }
                lies = All(c);
                if (lies < 1024.0) break;
            }
        }
    }

    void Shorewards()
    {
        for (int round = 1; round <= 2; round++)
            for (int c = 0; c < many; c++) if (toShore[c] == 0 && Inside(c) && top[c] == 0.0) Beside(c, round);
    }

    void Beside(int c, int round)
    {
        double n = 0.0, a = 0.0, b = 0.0, m = 0.0, w1 = 0.0, t = 0.0;
        for (int w = 0; w < Way8; w++)
        {
            int o = c + StepY[w] * wide + StepX[w];
            if (toShore[o] == 0 && (round == 1 || top[o] == 0.0) || top[o] <= Never) continue;
            n++;
            a += laid[0][o];
            b += laid[1][o];
            m += laid[2][o];
            w1 += laid[3][o];
            t += top[o];
        }
        if (n > 0.0) (laid[0][c], laid[1][c], laid[2][c], laid[3][c], top[c]) = (Math.Floor(a / n), Math.Floor(b / n), Math.Floor(m / n), Math.Floor(w1 / n), Math.Min(-1.0, Math.Floor(t / n)));
    }

    public double At(double[] of, int fine)
    {
        int x = fine % ages.wide, y = fine / ages.wide, a = y / 2 * wide + x / 2, right = (x & 1) == 1 ? 1 : 0, down = (y & 1) == 1 ? wide : 0;
        return Math.Floor((of[a] + of[a + right] + of[a + down] + of[a + right + down]) / 4.0);
    }
}
