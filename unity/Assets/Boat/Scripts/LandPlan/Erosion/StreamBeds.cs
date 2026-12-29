using System;
using System.Collections.Generic;

// The beds of an island's streams after the long ages (#1770), and the ground with them in it: each led down the worn grid, eased, set swinging where it runs flat (a bend about eleven breadths long, as real ones are), falling all the way, with a bed deepest at the outside of a bend, a steep bank there and a shelving one inside, and a flat floor as wide as the stream has swung. Whole numbers only, as WaterCuts.
public sealed class StreamBeds
{
    public const int Bucket = 32 * 256, Sees = 40 * 256, WallRise = 230, Fades = 12;
    public readonly List<StreamBed> all = new List<StreamBed>();
    public readonly LongAges ages;
    readonly int buckets;
    readonly List<int>[] near;

    public StreamBeds(LongAges ages, double leastWater, List<StreamBed> led = null)
    {
        this.ages = ages;
        buckets = (ages.wide * ages.cell) / Bucket + 2;
        near = new List<int>[buckets * buckets];
        if (led == null) Found(leastWater);
        else
            foreach (var one in led)
            {
                all.Add(one);
                Note(all.Count - 1);
            }
    }

    void Found(double leastWater)
    {
        double each = (double)ages.cell * ages.cell / 65536.0 / 256.0;
        int n = ages.wide * ages.wide;
        var main = new int[n];
        for (int c = 0; c < n; c++) main[c] = -1;
        for (int c = 0; c < n; c++)
        {
            int o = ages.Into(c);
            if (o >= 0 && ages.ground[c] > 0 && (main[o] < 0 || ages.water[c] > ages.water[main[o]])) main[o] = c;
        }
        var heads = new List<int>();
        for (int c = 0; c < n; c++)
        {
            int o = ages.Into(c);
            if (o < 0 || ages.ground[c] <= 0 || ages.water[c] * each < leastWater) continue;
            if (ages.ground[o] <= 0 || main[o] != c) heads.Add(c);
        }
        heads.Sort((a, b) => ages.water[a] != ages.water[b] ? (ages.water[a] > ages.water[b] ? -1 : 1) : a - b);
        foreach (int foot in heads) Lead(foot, main, each, leastWater);
    }

    void Lead(int foot, int[] main, double each, double leastWater)
    {
        var up = new List<int>();
        for (int c = foot; c >= 0 && ages.water[c] * each >= leastWater; c = main[c]) up.Add(c);
        if (up.Count < 6) return;
        up.Reverse();
        int ends = ages.Into(foot);
        up.Add(ends);
        var x = new List<double>();
        var y = new List<double>();
        var w = new List<double>();
        foreach (int c in up)
        {
            x.Add(c % ages.wide * (double)ages.cell);
            y.Add(c / ages.wide * (double)ages.cell);
            w.Add(Math.Floor(ages.water[c] * each));
        }
        w[w.Count - 1] = w[w.Count - 2];
        bool sea = ages.ground[ends] <= 0;
        int joins = -1, at = -1;
        if (!sea)
        {
            joins = Nearest(x[x.Count - 1], y[y.Count - 1], out at);
            if (joins < 0) return;
            x[x.Count - 1] = all[joins].x[at];
            y[y.Count - 1] = all[joins].y[at];
        }
        for (int k = 0; k < 4; k++) Ease(x, y);
        Evenly(ref x, ref y, ref w);
        if (x.Count < 12) return;
        Swing(x, y, w, sea);
        for (int k = 0; k < 6; k++) Ease(x, y);
        Evenly(ref x, ref y, ref w);
        all.Add(Laid(x, y, w, joins, joins < 0 ? 0 : all[joins].bed[at]));
        Note(all.Count - 1);
    }

    static void Ease(List<double> x, List<double> y)
    {
        double ax = x[0], ay = y[0];
        for (int k = 1; k < x.Count - 1; k++)
        {
            double bx = x[k], by = y[k];
            x[k] = Math.Floor((ax + 2.0 * bx + x[k + 1]) / 4.0);
            y[k] = Math.Floor((ay + 2.0 * by + y[k + 1]) / 4.0);
            ax = bx;
            ay = by;
        }
    }

    static void Evenly(ref List<double> x, ref List<double> y, ref List<double> w)
    {
        List<double> a = new List<double> { x[0] }, b = new List<double> { y[0] }, c = new List<double> { w[0] };
        double left = StreamBed.Apart;
        for (int k = 1; k < x.Count; k++)
        {
            double dx = x[k] - x[k - 1], dy = y[k] - y[k - 1], way = WaterCuts.Root(dx * dx + dy * dy), gone = 0.0;
            while (way - gone >= left && way > 0.0)
            {
                gone += left;
                a.Add(x[k - 1] + Math.Floor(dx * gone / way));
                b.Add(y[k - 1] + Math.Floor(dy * gone / way));
                c.Add(w[k]);
                left = StreamBed.Apart;
            }
            left -= way - gone;
        }
        if (left < StreamBed.Apart / 2)
        {
            a.Add(x[x.Count - 1]);
            b.Add(y[y.Count - 1]);
            c.Add(w[w.Count - 1]);
        }
        x = a;
        y = b;
        w = c;
    }

    public static double Half(double water) => 200.0 + Math.Floor(WaterCuts.Root(water) * 1.75);

    int Falls(List<double> x, List<double> y, int k, int over)
    {
        int a = Math.Max(0, k - over), b = Math.Min(x.Count - 1, k + over);
        double falls = Math.Max(0.0, GroundAt(x[a], y[a]) - GroundAt(x[b], y[b]));
        return (int)Math.Floor(falls * 256.0 / ((b - a) * 2.0 * WaterCuts.One));
    }

    public static int Flat(int slope) => Math.Max(0, Math.Min(256, (36 - slope) * 9));

    void Swing(List<double> x, List<double> y, List<double> w, bool sea)
    {
        int many = x.Count;
        var toX = new double[many];
        var toY = new double[many];
        double phase = 0.0;
        for (int k = 1; k < many - 1; k++)
        {
            double half = Half(w[k]), flat = Flat(Falls(x, y, k, 8));
            phase += Math.Floor(StreamBed.Apart * 65536.0 / (half * 22.0));
            double turn = phase - Math.Floor(phase / 65536.0) * 65536.0, side = turn < 32768.0 ? 1.0 : -1.0, p = turn < 32768.0 ? turn : turn - 32768.0;
            double wave = Math.Floor(4.0 * p * (32768.0 - p) / (32768.0 * 128.0)) * side, ends = Math.Min(256.0, Math.Min(k, sea ? Math.Max(0, many - 9 - k) : many - 1 - k) * 18.0);
            double far = Math.Floor(half * 3.2 * wave / 256.0 * flat / 256.0 * ends / 256.0);
            double dx = x[k + 1] - x[k - 1], dy = y[k + 1] - y[k - 1], long1 = Math.Max(1.0, WaterCuts.Root(dx * dx + dy * dy));
            for (int tries = 0; tries < 3 && GroundAt(x[k] - dy * far / long1, y[k] + dx * far / long1) - GroundAt(x[k], y[k]) > 3.0 * WaterCuts.One; tries++) far = Math.Floor(far / 2.0);
            toX[k] = x[k] - Math.Floor(dy * far / long1);
            toY[k] = y[k] + Math.Floor(dx * far / long1);
        }
        for (int k = 1; k < many - 1; k++)
        {
            x[k] = toX[k];
            y[k] = toY[k];
        }
    }

    StreamBed Laid(List<double> x, List<double> y, List<double> w, int joins, int joinsAt)
    {
        int n = x.Count;
        var s = new StreamBed { many = n, into = joins, x = new int[n], y = new int[n], bed = new int[n], bank = new int[n], half = new int[n], floor = new int[n], bend = new int[n], slope = new int[n], water = w.ToArray() };
        var high = new double[n];
        for (int k = 0; k < n; k++)
        {
            s.x[k] = (int)x[k];
            s.y[k] = (int)y[k];
            s.half[k] = (int)Half(w[k]);
            high[k] = GroundAt(x[k], y[k]);
        }
        for (int k = 1; k < n; k++) high[k] = Math.Min(high[k], high[k - 1]);
        for (int pass = 0; pass < 20; pass++)
            for (int k = 1; k < n - 1; k++) high[k] = Math.Floor((high[k - 1] + 2.0 * high[k] + high[k + 1]) / 4.0);
        double last = double.MaxValue;
        for (int k = 0; k < n; k++)
        {
            int before = Math.Max(0, k - 6), after = Math.Min(n - 1, k + 6);
            s.slope[k] = (int)Math.Max(1.0, Math.Floor((high[before] - high[after]) * 256.0 / ((after - before) * 2.0 * WaterCuts.One)));
            double comes = Math.Min(256.0, k * 256.0 / Fades), stands = Math.Floor((26000.0 + s.half[k] * 80.0) * comes / 256.0);
            double bed = Math.Min(last, high[k] - Math.Floor(stands * 0.75)), goal = joins >= 0 ? joinsAt : -WaterCuts.One / 4;
            bed = Math.Max(bed, goal);
            last = bed;
            s.bed[k] = (int)bed;
            s.bank[k] = (int)stands;
            double ax = x[k] - x[Math.Max(0, k - 4)], ay = y[k] - y[Math.Max(0, k - 4)], bx = x[Math.Min(n - 1, k + 4)] - x[k], by = y[Math.Min(n - 1, k + 4)] - y[k];
            double longs = Math.Max(1.0, WaterCuts.Root(ax * ax + ay * ay) * WaterCuts.Root(bx * bx + by * by));
            s.bend[k] = (int)Math.Max(-256.0, Math.Min(256.0, Math.Floor(-(ax * by - ay * bx) * 420.0 / longs)));
            int flat = Flat(s.slope[k]);
            s.floor[k] = s.half[k] + (int)Math.Floor((s.half[k] * 2.6 + 700.0) * flat * comes / 65536.0);
        }
        return s;
    }

    void Note(int which)
    {
        var s = all[which];
        for (int k = 0; k < s.many; k++)
        {
            int b = Bucketed(s.y[k]) * buckets + Bucketed(s.x[k]);
            near[b] = near[b] ?? new List<int>();
            near[b].Add(which * 65536 + k);
        }
    }

    int Bucketed(double v) => (int)Math.Max(0.0, Math.Min(buckets - 1.0, Math.Floor(v / Bucket)));

    public int Nearest(double x, double y, out int station) => Nearest(x, y, -1, out station);

    public int Nearest(double x, double y, int only, out int station)
    {
        int found = -1, bx = Bucketed(x), by = Bucketed(y);
        double least = (double)Sees * Sees;
        for (int b = 0; b < 9; b++)
        {
            int i = bx + b % 3 - 1, j = by + b / 3 - 1;
            if (i >= 0 && j >= 0 && i < buckets && j < buckets) found = Nearer(near[j * buckets + i], x, y, only, found, ref least);
        }
        station = found < 0 ? -1 : found & 65535;
        return found < 0 ? -1 : found >> 16;
    }

    int Nearer(List<int> here, double x, double y, int only, int found, ref double least)
    {
        if (here == null) return found;
        foreach (int key in here)
        {
            var s = all[key >> 16];
            double dx = s.x[key & 65535] - x, dy = s.y[key & 65535] - y, off = dx * dx + dy * dy;
            if (off >= least || (only >= 0 && key >> 16 != only)) continue;
            least = off;
            found = key;
        }
        return found;
    }

    public double GroundAt(double x, double y) => On(ages.ground, x, y);

    public double On(int[] g, double x, double y)
    {
        double side = ages.cell, far = (ages.wide - 1.0) * side - 1.0, u = Math.Max(0.0, Math.Min(far, x)), v = Math.Max(0.0, Math.Min(far, y));
        int i = (int)Math.Floor(u / side), j = (int)Math.Floor(v / side), c = j * ages.wide + i;
        u = Math.Floor(u - i * side);
        v = Math.Floor(v - j * side);
        if (u + v <= side) return Math.Floor(g[c] + ((g[c + 1] - (double)g[c]) * u + (g[c + ages.wide] - (double)g[c]) * v) / side);
        double last = g[c + ages.wide + 1];
        return Math.Floor(last + ((g[c + ages.wide] - last) * (side - u) + (g[c + 1] - last) * (side - v)) / side);
    }

    public double Off(StreamBed s, int k, double x, double y, out double along)
    {
        int a = Math.Max(0, k - 1), b = Math.Min(s.many - 1, k + 1);
        double dx = s.x[b] - s.x[a], dy = s.y[b] - s.y[a], way = Math.Max(1.0, WaterCuts.Root(dx * dx + dy * dy));
        along = Math.Floor(((x - s.x[k]) * dx + (y - s.y[k]) * dy) / way);
        return Math.Floor(((y - s.y[k]) * dx - (x - s.x[k]) * dy) / way);
    }

    static double Between(int[] v, int k, int o, double share) => Math.Floor(v[k] + (v[o] - (double)v[k]) * share / 256.0);

    public double Bedded(double x, double y, double height)
    {
        int which = Nearest(x, y, out int k);
        if (which < 0 || height <= -WaterCuts.One) return height;
        double first = InBed(which, k, x, y, height), least = first;
        if (all[which].into >= 0 && k > all[which].many - 12)
        {
            int trunk = Nearest(x, y, all[which].into, out int at);
            if (trunk >= 0) least = Math.Min(first, InBed(trunk, at, x, y, height));
        }
        return least;
    }

    double InBed(int which, int k, double x, double y, double height)
    {
        var s = all[which];
        double off = Off(s, k, x, y, out double along), share = Math.Min(256.0, Math.Floor(Math.Abs(along) * 256.0 / StreamBed.Apart));
        int o = Math.Max(0, Math.Min(s.many - 1, along < 0.0 ? k - 1 : k + 1));
        if ((k == 0 && along < 0.0) || (k == s.many - 1 && along > 0.0)) off = Math.Abs(off) + Math.Abs(along);
        double bed = Between(s.bed, k, o, share), bank = Between(s.bank, k, o, share), half = Between(s.half, k, o, share), floor = Between(s.floor, k, o, share), bend = Between(s.bend, k, o, share);
        double far = Math.Abs(off), outside = off * bend >= 0.0 ? Math.Abs(bend) : -Math.Abs(bend), level = bed + bank;
        if (far <= half)
        {
            double across = Math.Floor(off * 256.0 / half) - Math.Floor(bend * 0.45), rises = Math.Floor(bank * 0.42 * across * across / 65536.0);
            return Math.Min(height, bed + Math.Min(rises, Math.Floor(bank * 0.6)));
        }
        double run = 150.0 + Math.Floor((256.0 - outside) * 1.7), edge = Math.Floor(off < 0.0 ? -256.0 : 256.0) - Math.Floor(bend * 0.45), foot = bed + Math.Min(Math.Floor(bank * 0.42 * edge * edge / 65536.0), Math.Floor(bank * 0.6));
        double past = far - half, up = past >= run ? level : foot + Math.Floor((level - foot) * past / run);
        if (past > run) up += Math.Floor((past - run) * 6.0);
        if (far <= floor || past < run) return up;
        double beyond = far - Math.Max(floor, half + run);
        return height > up ? Math.Min(height, up + Math.Floor(beyond * WallRise)) : Math.Max(height, up - Math.Floor(beyond * 110.0));
    }

    public int[] Whole()
    {
        var to = new int[ages.ground.Length];
        for (int c = 0; c < to.Length; c++) to[c] = ages.holds[c] == 0 && ages.ground[c] > 3 * WaterCuts.One ? ages.ground[c] : (int)Bedded(c % ages.wide * (double)ages.cell, c / ages.wide * (double)ages.cell, ages.ground[c]);
        return to;
    }
}
