using System;
using System.Collections.Generic;

// The boulders beside a stream in a storm (#1819, -dirt-stays), moved step by step with its ground (StormGround): one whose bank is dug from under it rolls to the lowest ground by it, and one in the bed is rolled on while the flood is strong enough for its weight, so after the storm it lies lower down. Where each lies is in 256ths of a metre from the grid's corner, its breadth too; whole numbers only, so every machine leaves it at the same place.
public sealed class StormStones
{
    public const int LetsGo = WaterCuts.One / 5, Farthest = 8, RollsDown = WaterCuts.One / 12;

    public struct Stone
    {
        public int x, y, wide, stood;
        public bool moved;
    }

    static readonly int[] StepX = { 1, 0, -1, 0, 1, -1, -1, 1 }, StepY = { 0, 1, 0, -1, 1, 1, -1, -1 };

    public readonly StormGround storm;
    public readonly List<Stone> all = new List<Stone>();

    public StormStones(StormGround storm, IEnumerable<(int x, int y, int wide)> stones)
    {
        this.storm = storm;
        foreach (var (x, y, wide) in stones)
        {
            int i = CellOf(x, y);
            if (i >= 0) all.Add(new Stone { x = x, y = y, wide = wide, stood = storm.ground[i] });
        }
    }

    int CellOf(int x, int y) => x < storm.left || y < storm.low ? -1 : storm.At((x - storm.left + StormGround.Cell / 2) / StormGround.Cell, (y - storm.low + StormGround.Cell / 2) / StormGround.Cell);

    public int Height(Stone s) => storm.ground[CellOf(s.x, s.y)];

    public int Station(Stone s) => storm.station[CellOf(s.x, s.y)];

    public void Step(int high)
    {
        for (int n = 0; n < all.Count; n++)
        {
            var s = all[n];
            int i = CellOf(s.x, s.y), was = i;
            bool loose = s.moved || s.stood - (double)storm.ground[i] > LetsGo;
            if (!loose) continue;
            for (int roll = 0; roll < Farthest; roll++)
            {
                int next = Lowest(i);
                if (next < 0) break;
                i = next;
            }
            int k = storm.station[i];
            if (Math.Abs(storm.off[i]) <= storm.half[k] && k < storm.mouth && Strong(k, high, s.wide)) i = Onward(i, k);
            s.moved = true;
            if (i != was) Put(ref s, i);
            all[n] = s;
        }
    }

    bool Strong(int k, int high, int wide) => Math.Floor(storm.root[k] * (double)Math.Min(storm.slope[k], 700) * high / 256.0) > wide * 14.0;

    void Put(ref Stone s, int i)
    {
        s.x = storm.left + storm.cellX[i] * StormGround.Cell;
        s.y = storm.low + storm.cellY[i] * StormGround.Cell;
        s.stood = storm.ground[i];
    }

    int Lowest(int i)
    {
        int best = -1;
        for (int d = 0; d < 8; d++)
        {
            int o = storm.At(storm.cellX[i] + StepX[d], storm.cellY[i] + StepY[d]);
            if (o >= 0 && storm.ground[i] - (double)storm.ground[o] > RollsDown && (best < 0 || storm.ground[o] < storm.ground[best])) best = o;
        }
        return best;
    }

    int Onward(int i, int k)
    {
        int best = i;
        double least = double.MaxValue;
        for (int n = storm.starts[k + 1]; n < storm.starts[k + 2]; n++)
        {
            int o = storm.listed[n];
            double aside = Math.Abs(storm.off[o] - (double)storm.off[i]) * 16.0 + storm.ground[o] / 8.0;
            if (Math.Abs(storm.off[o]) > storm.half[k + 1] || storm.ground[o] > storm.ground[i] || aside >= least) continue;
            (best, least) = (o, aside);
        }
        return best;
    }
}
