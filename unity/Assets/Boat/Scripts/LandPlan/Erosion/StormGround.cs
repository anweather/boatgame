using System;
using System.Collections.Generic;

// The ground along a stream's last stretch, its beach and the sea before its mouth, on half-metre cells, cut by a storm in whole steps of a minute (#1770). The rule is WaterCuts', over the soil only: the outside of a bend is dug and undermined until its bank falls, what is cut is carried down and laid on the inside of bends and off the mouth as a bar, a closed beach is dug through and the sea fills it again over some days. Bounded for good by Least: a metre in a bed, two and a half metres of a bank, a hand's depth elsewhere. Whole numbers only; a step hangs on nothing but the ground and how high the stream runs, so the same steps give the same ground everywhere.
public sealed partial class StormGround
{
    public const int Cell = 128, Round = 14 * 256, MouthRound = 34 * 256, OutToSea = 24, BeachBack = 11;
    public const int DeepestBed = WaterCuts.One, DeepestBank = 640, DeepestSlope = WaterCuts.One / 10, Full = 256;
    static readonly int[] StepX = { 1, 0, -1, 0 }, StepY = { 0, 1, 0, -1 };

    public readonly StreamBeds beds;
    public readonly StreamBed bed;
    public readonly BankKept kept;
    public readonly int first, mouth, stations, left, low, wide, tall, many;
    public readonly int[] where, cellX, cellY, station, beside, share, off, bare, along, start, least, held, block, starts, listed;
    public readonly int[] ground;
    public readonly int[] surface, sill, slope, half, bend, root, settled;
    readonly int[] stationX, stationY, bank;
    readonly double[] load;
    readonly int[] undermined;
    public double cutAll, laidAll, seaAll;
    public int steps;

    public StormGround(StreamBeds beds, int[] island, int which, int stretch, BankKept kept, DirtLaid dirt = null)
    {
        this.beds = beds;
        this.kept = kept;
        bed = beds.all[which];
        first = Math.Max(0, bed.many - stretch);
        mouth = bed.many - 1 - first;
        stations = mouth + 1 + OutToSea;
        stationX = new int[stations];
        stationY = new int[stations];
        half = new int[stations];
        bend = new int[stations];
        bank = new int[stations];
        root = new int[stations];
        surface = new int[stations];
        sill = new int[stations];
        slope = new int[stations];
        settled = new int[stations];
        load = new double[stations];
        Stations();
        int right = int.MinValue, high = int.MinValue;
        left = int.MaxValue;
        low = int.MaxValue;
        for (int k = 0; k < stations; k++)
        {
            left = Math.Min(left, stationX[k] - MouthRound);
            low = Math.Min(low, stationY[k] - MouthRound);
            right = Math.Max(right, stationX[k] + MouthRound);
            high = Math.Max(high, stationY[k] + MouthRound);
        }
        left = left / Cell * Cell;
        low = low / Cell * Cell;
        wide = (right - left) / Cell + 1;
        tall = (high - low) / Cell + 1;
        where = new int[wide * tall];
        var nearest = Nearest(out var closest, out many);
        cellX = new int[many];
        cellY = new int[many];
        station = new int[many];
        beside = new int[many];
        share = new int[many];
        bare = new int[many];
        off = new int[many];
        along = new int[many];
        start = new int[many];
        least = new int[many];
        held = new int[many];
        block = new int[many];
        undermined = new int[many];
        Cells(nearest, closest, island);
        ground = (int[])start.Clone();
        if (dirt != null) Left(dirt);
        starts = new int[stations + 1];
        listed = new int[many];
        List();
        Runs(Full);
        for (int k = 0; k < stations; k++) settled[k] = (int)Math.Max(60.0, Math.Floor(root[k] * (double)Math.Min(slope[k], 700) * 256.0 / 4096.0));
        Runs(0);
    }

    void Stations()
    {
        int back = Math.Max(0, bed.many - 7), last = bed.many - 1;
        double dx = bed.x[last] - bed.x[back], dy = bed.y[last] - bed.y[back], way = Math.Max(1.0, WaterCuts.Root(dx * dx + dy * dy));
        for (int k = 0; k < stations; k++)
        {
            int b = Math.Min(first + k, last), past = Math.Max(0, first + k - last);
            stationX[k] = bed.x[b] + (int)Math.Floor(dx * past * StreamBed.Apart / way);
            stationY[k] = bed.y[b] + (int)Math.Floor(dy * past * StreamBed.Apart / way);
            half[k] = bed.half[b] + past * 90;
            bend[k] = past > 0 ? 0 : bed.bend[b];
            bank[k] = bed.bank[b];
            root[k] = (int)WaterCuts.Root(bed.water[b]);
        }
    }

    int RoundOf(int k) => k <= mouth - 16 ? Round : k >= mouth ? MouthRound : Round + (MouthRound - Round) * (k - mouth + 16) / 16;

    int[] Nearest(out double[] closest, out int count)
    {
        var nearest = new int[wide * tall];
        closest = new double[wide * tall];
        for (int c = 0; c < nearest.Length; c++) nearest[c] = -1;
        for (int k = 0; k < stations; k++) Claim(k, nearest, closest);
        count = 0;
        for (int c = 0; c < nearest.Length; c++) where[c] = nearest[c] < 0 ? -1 : count++;
        return nearest;
    }

    void Claim(int k, int[] nearest, double[] closest)
    {
        int round = RoundOf(k), i = (stationX[k] - left) / Cell, j = (stationY[k] - low) / Cell, reach = round / Cell;
        for (int y = Math.Max(0, j - reach); y <= Math.Min(tall - 1, j + reach); y++)
            for (int x = Math.Max(0, i - reach); x <= Math.Min(wide - 1, i + reach); x++)
            {
                double dx = left + x * Cell - stationX[k], dy = low + y * Cell - stationY[k], d = dx * dx + dy * dy;
                int c = y * wide + x;
                if (d > (double)round * round || (nearest[c] >= 0 && d >= closest[c])) continue;
                nearest[c] = k;
                closest[c] = d;
            }
    }

    void Cells(int[] nearest, double[] closest, int[] island)
    {
        for (int c = 0; c < nearest.Length; c++)
        {
            int i = where[c];
            if (i < 0) continue;
            int k = nearest[c], a = Math.Max(0, k - 1), b = Math.Min(stations - 1, k + 1);
            double x = left + c % wide * Cell, y = low + c / wide * Cell, dx = stationX[b] - stationX[a], dy = stationY[b] - stationY[a], way = Math.Max(1.0, WaterCuts.Root(dx * dx + dy * dy));
            cellX[i] = c % wide;
            cellY[i] = c / wide;
            station[i] = k;
            along[i] = (int)Math.Floor(((x - stationX[k]) * dx + (y - stationY[k]) * dy) / way);
            off[i] = (int)Math.Floor(((y - stationY[k]) * dx - (x - stationX[k]) * dy) / way);
            double natural = beds.GroundAt(x, y), bedded = beds.Bedded(x, y, natural), coarse = beds.On(island, x, y), edge = Math.Max(0.0, Math.Min(256.0, Math.Floor((RoundOf(k) - WaterCuts.Root(closest[c])) / 2.0)));
            double down = k * 256.0 + Math.Max(-256.0, Math.Min(256.0, Math.Floor(along[i] / 2.0))), shut = Math.Max(0.0, Math.Min(256.0, Math.Floor((down - (mouth - BeachBack) * 256.0) / 5.0)));
            bedded = Math.Floor((bedded * (256.0 - shut) + Beach(natural, down, off[i], x, y) * shut) / 256.0);
            start[i] = (int)Math.Floor((bedded * edge + coarse * (256.0 - edge)) / 256.0);
            beside[i] = Math.Max(0, Math.Min(stations - 1, along[i] < 0 ? k - 1 : k + 1));
            share[i] = (int)Math.Min(256.0, Math.Floor(Math.Abs(along[i]) / 2.0));
            double far = Math.Abs((double)off[i]);
            block[i] = (int)Math.Floor(Seeded.Unit(bed.many + 1770, (k * 2 + (int)Math.Floor(along[i] / 256.0 + 0.5)) / 3, off[i] > 0 ? 1 : 2) * 256.0);
            held[i] = kept == null || far < half[k] - 200.0 || far > half[k] + 1100.0 || k > mouth ? 0 : kept.Holds(k + first, off[i], along[i]);
            bare[i] = kept != null && held[i] < 200 && k + first >= kept.from && k + first <= kept.to ? 256 + (256 - kept.kept) * 2 : 256;
            double may = far <= half[k] ? DeepestBed : far <= half[k] + DeepestBank * (0.35 + block[i] / 400.0) * bare[i] / 400.0 && k <= mouth ? DeepestBed * 1.3 : DeepestSlope;
            if (k > mouth - BeachBack) may = Math.Max(may, DeepestBed * 1.2 * Math.Max(0.0, Math.Min(1.0, (half[k] + 1900.0 - far) / 1100.0)));
            least[i] = (int)Math.Floor(start[i] - may * edge / 256.0);
        }
    }

    double Beach(double natural, double down, int aside, double x, double y)
    {
        double crest = WaterCuts.One * 0.62 + Math.Floor((beds.GroundAt(x + 700.0, y - 300.0) - natural) / 16.0);
        double back = Math.Abs(mouth - 3.0 - down / 256.0);
        double falls = down > (mouth - 3.0) * 256.0 ? 14.0 : 70.0, wide1 = Math.Max(0.0, Math.Abs((double)aside) - 1100.0);
        double berm = Math.Floor(crest - back * back * WaterCuts.One / falls - wide1 * 16.0);
        return Math.Max(natural, berm);
    }

    void List()
    {
        for (int i = 0; i < many; i++) starts[station[i] + 1]++;
        for (int k = 0; k < stations; k++) starts[k + 1] += starts[k];
        var put = (int[])starts.Clone();
        for (int i = 0; i < many; i++) listed[put[station[i]]++] = i;
    }

    public int At(int x, int y) => x < 0 || y < 0 || x >= wide || y >= tall ? -1 : where[y * wide + x];

    public void Runs(int high)
    {
        for (int k = 0; k < stations; k++)
        {
            int lowest = int.MaxValue;
            for (int n = starts[k]; n < starts[k + 1]; n++)
            {
                int i = listed[n];
                if (Math.Abs(off[i]) <= half[k] && ground[i] < lowest) lowest = ground[i];
            }
            sill[k] = lowest == int.MaxValue ? (k > 0 ? sill[k - 1] : 0) : lowest;
        }
        int crest = 0;
        for (int k = Math.Max(0, mouth - BeachBack); k <= mouth; k++) crest = Math.Max(crest, sill[k]);
        bool shut = high == 0 && crest > WaterCuts.One * 0.42;
        double below = high > 0 ? WaterCuts.One * 0.12 : 0.0;
        for (int k = stations - 1; k >= 0; k--)
        {
            double deep = Math.Floor(bank[k] * (34.0 + high * 0.76) / 256.0);
            if (k > mouth) deep = 0.0;
            if (shut && k > mouth - BeachBack) deep = -WaterCuts.One * 0.07;
            else below = Math.Max(below + 1.0, sill[k] + deep);
            surface[k] = (int)below;
        }
        for (int pass = 0; pass < 6; pass++)
            for (int k = 1; k < mouth; k++) surface[k] = (int)Math.Floor((surface[k - 1] + 2.0 * surface[k] + surface[k + 1]) / 4.0);
        for (int k = 0; k < stations; k++)
        {
            int a = Math.Max(0, k - 3), b = Math.Min(stations - 1, k + 3);
            slope[k] = (int)Math.Max(k > mouth ? 0.0 : 6.0, Math.Floor((surface[a] - (double)surface[b]) * 4096.0 / ((b - a) * 2.0 * WaterCuts.One)));
        }
    }

    public void Step(int high)
    {
        Runs(high);
        Dig();
        Fall();
        Carry(high);
        steps++;
    }

    public double Level(int i) => Math.Floor(surface[station[i]] + (surface[beside[i]] - (double)surface[station[i]]) * share[i] / 256.0);

    double Outside(int i, int k) => Math.Max(-256.0, Math.Min(256.0, Math.Floor(off[i] * (double)bend[k] / half[k])));

    double Roots(int i, double out1, double sand) => sand > 1.0 ? 0.3 : out1 < 70.0 ? 1.04 : bare[i] > 256 ? 225.0 / bare[i] : 0.92;

    void Dig()
    {
        for (int i = 0; i < many; i++)
        {
            int k = station[i];
            double level = Level(i), deep = level - ground[i];
            if (deep <= 0.0 || k > mouth + 3) continue;
            double part = Math.Min(384.0, Math.Floor(deep * 256.0 / Math.Max(bank[k], 4096.0))), out1 = Outside(i, k), sand = k > mouth - BeachBack ? 3.0 : 1.0;
            double over = WaterCuts.Bites(1.0, root[k], Math.Min(slope[k], 700.0), Math.Floor(part * (256.0 + out1 * 0.8) / 256.0), Math.Floor(settled[k] * Roots(i, out1, sand))), bites = Math.Min(Math.Floor(over * 1500.0 * sand / settled[k]), 1300.0 * sand);
            double cut = Math.Min(Math.Floor(bites * (256.0 - held[i]) / 256.0), Math.Max(0.0, ground[i] - (double)least[i]));
            ground[i] -= (int)cut;
            load[k] += cut;
            if (leaves != null) Loosened(i, i, cut, 0.0);
            cutAll += cut;
            if (held[i] >= 200 || out1 < -60.0) continue;
            for (int d = 0; d < 4; d++)
            {
                int o = At(cellX[i] + StepX[d], cellY[i] + StepY[d]);
                if (o < 0 || ground[o] <= level - 2000.0 || ground[o] - ground[i] < WaterCuts.One / 5 || held[o] >= 200) continue;
                undermined[o] += (int)Math.Floor(Math.Min(bites, 900.0) * (200.0 + out1 * 1.8) / 256.0 * (256.0 - held[o]) / 256.0 * bare[o] / 256.0);
            }
        }
    }

    void Fall()
    {
        for (int i = 0; i < many; i++)
        {
            if (undermined[i] > 900 + block[i] * 14)
            {
                undermined[i] = 0;
                int toe = Lowest(i);
                if (toe < 0) continue;
                double falls = Math.Min(ground[i] - (double)least[i], Math.Floor((ground[i] - (double)ground[toe]) * 0.8));
                if (falls > 0.0) Drop(i, toe, falls);
            }
            int below = Lowest(i);
            if (below < 0) continue;
            double stands = (held[i] >= 200 ? 1.4 : 0.42 + block[i] * 0.0012) * WaterCuts.One, over = ground[i] - (double)ground[below] - stands;
            if (over <= 0.0) continue;
            Drop(i, below, Math.Min(Math.Floor(over * 0.6), Math.Max(0.0, ground[i] - (double)least[i])));
        }
    }

    int Lowest(int i)
    {
        int best = -1;
        for (int d = 0; d < 4; d++)
        {
            int o = At(cellX[i] + StepX[d], cellY[i] + StepY[d]);
            if (o >= 0 && ground[o] < ground[i] && (best < 0 || ground[o] < ground[best])) best = o;
        }
        return best;
    }

    void Drop(int from, int to, double falls)
    {
        double lies = Math.Floor(falls * 0.45);
        ground[from] -= (int)falls;
        if (leaves != null) Loosened(from, to, falls, lies);
        ground[to] += (int)lies;
        load[station[to]] += falls - lies;
        cutAll += falls - lies;
    }

    void Carry(int high)
    {
        if (leaves != null)
        {
            CarryEach(high);
            return;
        }
        double comes = 0.0;
        for (int k = 0; k <= mouth; k++)
        {
            comes += load[k];
            load[k] = 0.0;
            double bears = Math.Floor(root[k] * (double)slope[k] * (high + 20.0) * 6.0);
            if (comes <= bears) continue;
            double lies = Math.Floor((comes - bears) / 6.0);
            comes -= Lay(k, lies, -1);
        }
        seaAll += comes;
        Bar(comes, -1);
    }

    double Lay(int k, double lies, int size)
    {
        double weights = 0.0, laid = 0.0;
        for (int pass = 0; pass < 2; pass++)
            for (int n = starts[k]; n < starts[k + 1]; n++)
            {
                int i = listed[n];
                double deep = Level(i) - ground[i], inside = 90.0 - Outside(i, k);
                if (deep < 5000.0 || inside <= 0.0 || Math.Abs(off[i]) > half[k] + 256) continue;
                double weight = Math.Floor(inside * Math.Min(deep, 40000.0) / 4096.0);
                if (pass == 0) weights += weight;
                else
                {
                    double here = Math.Min(Math.Min(Math.Floor(lies * weight / Math.Max(weights, 1.0)), Math.Floor(deep / 3.0)), 2600.0);
                    ground[i] += (int)here;
                    laid += here;
                    if (size >= 0) leaves[size][i] += (int)here;
                }
            }
        laidAll += laid;
        return laid;
    }

    double Bar(double comes, int size)
    {
        double weights = 0.0, laid = 0.0;
        for (int pass = 0; pass < 2; pass++)
            for (int n = starts[mouth + 1]; n < starts[stations]; n++)
            {
                int i = listed[n];
                double weight = BarAt(i, out double most);
                if (weight <= 0.0 || ground[i] >= most) continue;
                if (pass == 0) weights += weight;
                else
                {
                    int here = (int)Math.Min(Math.Floor(comes * weight / Math.Max(weights, 1.0)), Math.Floor((most - ground[i]) / 5.0) + 1.0);
                    ground[i] += here;
                    laid += here;
                    if (size >= 0) leaves[size][i] += here;
                }
            }
        return laid;
    }

    double BarAt(int i, out double most)
    {
        double outTo = (station[i] - mouth) * 2.0 + along[i] / 256.0, side = Math.Abs(off[i] + 500.0) / 256.0, ridge = Math.Abs(outTo - 13.0 + side * side / 26.0), wide1 = 15.0 - Math.Min(15.0, side);
        most = Math.Floor(WaterCuts.One * (0.34 - ridge * ridge * 0.02 - Math.Max(0.0, 2.6 - Math.Abs(off[i] / 256.0 - 3.0)) * 0.2));
        return ridge > 7.0 ? 0.0 : Math.Floor((7.0 - ridge) * wide1);
    }

    public void Day()
    {
        for (int i = 0; i < many; i++)
        {
            int k = station[i];
            double back = start[i] - (double)ground[i];
            if (k > mouth - BeachBack - 1 && start[i] < 2 * WaterCuts.One) ground[i] += (int)Math.Floor(back * (k > mouth ? 0.18 : 0.34));
            else if (Math.Abs(off[i]) < half[k] && back > 0.0) ground[i] += (int)Math.Floor(back * 0.04);
        }
        Runs(0);
    }

    public static int Flood(int step, int all)
    {
        double at = (step + 0.5) / all, rises = at < 0.3 ? at / 0.3 : (1.0 - at) / 0.7;
        return (int)Math.Floor(Full * 1.15 * rises * (2.0 - rises));
    }

    public static BankKept Town(StreamBed bed, int kept, int seed)
    {
        int best = Math.Max(0, bed.many - 60), long1 = 26;
        double most = double.MinValue;
        for (int a = Math.Max(0, bed.many - 120); a + long1 < bed.many - 16; a++)
        {
            double worth = 0.0;
            for (int k = a; k < a + long1; k++) worth += Math.Abs(bed.bend[k]) * 0.5 + StreamBeds.Flat(bed.slope[k]);
            if (worth <= most) continue;
            most = worth;
            best = a;
        }
        return new BankKept(best, Math.Min(bed.many - 1, best + long1), kept, seed);
    }
}
