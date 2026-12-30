using System;

// A storm over ground that still holds what the long ages left (#1819, -dirt-stays): what it digs is the boulders, gravel and mud that lie there, or the soil's own under them, and each is carried by itself. Boulders the water bears only where it is strong, and they lie down first; gravel goes on to the inside of the next bends; mud goes with the water to the bar and the sea. For each size what was dug is what lies again, in the bed or on the bar, and what is gone out. Without what was left (dirt null) a storm is as it was to the bit.
public sealed partial class StormGround
{
    static readonly double[] BearsOf = { 0.5, 9.0, 160.0 }, LiesIn = { 1.0, 4.0, 10.0 };
    const double SoilsGravel = 84.0;

    public int[][] leaves;
    public readonly double[] dug = new double[LongAges.Sizes], again = new double[LongAges.Sizes], onTheBar = new double[LongAges.Sizes], gone = new double[LongAges.Sizes];
    double[][] loads;

    void Left(DirtLaid dirt)
    {
        leaves = new int[LongAges.Sizes][];
        loads = new double[LongAges.Sizes][];
        int side = beds.ages.cell, across = beds.ages.wide;
        for (int s = 0; s < LongAges.Sizes; s++)
        {
            leaves[s] = new int[many];
            loads[s] = new double[stations];
            for (int i = 0; i < many; i++)
            {
                int x = Math.Max(0, Math.Min(across - 1, (left + cellX[i] * Cell + side / 2) / side)), y = Math.Max(0, Math.Min(across - 1, (low + cellY[i] * Cell + side / 2) / side));
                leaves[s][i] = dirt.lying[s][y * across + x];
            }
        }
    }

    void Loosened(int from, int to, double falls, double lies)
    {
        double all = (double)leaves[0][from] + leaves[1][from] + leaves[2][from], loose = Math.Min(all, falls), leftOver = lies, taken = 0.0;
        double soil = falls - loose, soilGravel = Math.Floor(soil * SoilsGravel / 256.0);
        for (int s = 0; s < LongAges.Sizes; s++)
        {
            double part = s == LongAges.Mud ? loose - taken : Math.Floor(loose * leaves[s][from] / Math.Max(all, 1.0));
            part = Math.Min(part, leaves[s][from]);
            leaves[s][from] -= (int)part;
            taken += part;
            if (s == LongAges.Mud && taken < loose) soil += loose - taken;
            double whole = part + (s == LongAges.Gravel ? soilGravel : s == LongAges.Mud ? soil - soilGravel : 0.0), stays = s == LongAges.Mud ? leftOver : Math.Floor(lies * whole / Math.Max(falls, 1.0));
            leaves[s][to] += (int)stays;
            leftOver -= stays;
            loads[s][station[to]] += whole - stays;
            dug[s] += whole - stays;
        }
    }

    void CarryEach(int high)
    {
        Array.Clear(load, 0, load.Length);
        for (int s = 0; s < LongAges.Sizes; s++)
        {
            double comes = 0.0;
            for (int k = 0; k <= mouth; k++)
            {
                comes += loads[s][k];
                loads[s][k] = 0.0;
                double bears = Math.Floor(root[k] * (double)slope[k] * (high + 20.0) * 6.0 * BearsOf[s] / 256.0);
                if (comes <= bears) continue;
                double laid = Lay(k, Math.Floor((comes - bears) / LiesIn[s]), s);
                again[s] += laid;
                comes -= laid;
            }
            for (int k = mouth + 1; k < stations; k++)
            {
                comes += loads[s][k];
                loads[s][k] = 0.0;
            }
            double bar = Bar(comes, s);
            onTheBar[s] += bar;
            gone[s] += comes - bar;
            seaAll += comes;
        }
    }
}
