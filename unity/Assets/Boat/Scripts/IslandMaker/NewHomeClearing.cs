using System.Collections.Generic;
using UnityEngine;

// Where on an island the village can stand (S05): the gentle dry ground above a landing on a lattice of 5 m, the round of it that is gentle enough for the fire's place, room beside it for as much again, and a walk up from the shore.
internal static class NewHomeClearing
{
    public const float Cell = 5f;
    const float Around = 340f;
    const int FireStep = 2;
    const int RoundCells = (int)(NewHomeRules.VillageRound / Cell);

    public sealed class Lattice
    {
        public readonly IslandShape shape;
        public readonly int half, across;
        readonly float[] heights;
        readonly sbyte[] gentle;

        public Lattice(IslandShape shape)
        {
            this.shape = shape;
            half = Mathf.CeilToInt(shape.recipe.Reach / Cell);
            across = 2 * half + 1;
            heights = new float[across * across];
            gentle = new sbyte[across * across];
            for (int c = 0; c < heights.Length; c++) heights[c] = float.NaN;
        }

        public Vector2 At(int i, int j) => new Vector2((i - half) * Cell, (j - half) * Cell);

        public float Height(int i, int j)
        {
            int c = j * across + i;
            if (float.IsNaN(heights[c])) heights[c] = shape.Height(At(i, j));
            return heights[c];
        }

        public bool Gentle(int i, int j)
        {
            if (i < 1 || j < 1 || i >= across - 1 || j >= across - 1) return false;
            int c = j * across + i;
            if (gentle[c] != 0) return gentle[c] > 0;
            float h = Height(i, j);
            bool good = Lies(h) && Eases(Height(i + 1, j) - Height(i - 1, j), Height(i, j + 1) - Height(i, j - 1)) && Dry(shape, At(i, j), h);
            gentle[c] = (sbyte)(good ? 1 : -1);
            return good;
        }
    }

    static bool Lies(float h) => h >= NewHomeRules.LowestGround && h <= NewHomeRules.HighestGround;

    static bool Eases(float gx, float gz) => gx * gx + gz * gz <= NewHomeRules.SteepestGround * NewHomeRules.SteepestGround * 4f * Cell * Cell;

    static bool Dry(IslandShape shape, Vector2 p, float h)
    {
        if (shape.LakeOn(p) != null) return false;
        foreach (var r in shape.rivers)
            if (r.InWater(p, h)) return false;
        return true;
    }

    static int Wide(int dj) => Mathf.FloorToInt(Mathf.Sqrt(RoundCells * RoundCells - dj * dj));

    public static float GentleAt(IslandShape shape, Vector2 middle)
    {
        int cells = 0, good = 0;
        for (int dj = -RoundCells; dj <= RoundCells; dj++)
            for (int di = -Wide(dj); di <= Wide(dj); di++)
            {
                cells++;
                var p = middle + new Vector2(di, dj) * Cell;
                float h = shape.Height(p);
                if (!Lies(h) || !Dry(shape, p, h)) continue;
                if (Eases(shape.Height(p + new Vector2(Cell, 0f)) - shape.Height(p - new Vector2(Cell, 0f)), shape.Height(p + new Vector2(0f, Cell)) - shape.Height(p - new Vector2(0f, Cell)))) good++;
            }
        return good / (float)cells;
    }

    public static NewHomeGround GroundAbove(Lattice lattice, Landing landing)
    {
        int n = 2 * Mathf.RoundToInt(Around / Cell) + 1;
        int left = Mathf.RoundToInt(landing.shore.x / Cell) + lattice.half - n / 2, low = Mathf.RoundToInt(landing.shore.y / Cell) + lattice.half - n / 2;
        var shares = Shares(lattice, n, left, low);
        var best = new NewHomeGround();
        float bestScore = float.MinValue;
        for (int c = 0; c < shares.Length; c++)
        {
            if (shares[c] <= 0f) continue;
            int i = c % n, j = c / n;
            var fire = lattice.At(left + i, low + j);
            float from = (fire - landing.shore).magnitude;
            if (from < NewHomeRules.FireFrom || from > NewHomeRules.FireTo) continue;
            bool room = shares[c] >= NewHomeRules.GentleShare;
            float score = (room ? 10f : 0f) + shares[c] - from / 1000f;
            if (score + 11f < bestScore) continue;
            var ground = new NewHomeGround { fire = fire, height = lattice.Height(left + i, low + j), share = shares[c], room = room };
            if (room) Grown(shares, n, i, j, ground, (x, y) => lattice.At(left + x, low + y));
            score += ground.roomToGrow ? 10f + ground.growShare : 0f;
            if (score <= bestScore || !Walked(lattice.shape, landing.shore, fire)) continue;
            bestScore = score;
            best = ground;
        }
        if (best.roomToGrow) best.growHeight = lattice.shape.Height(best.grow);
        return best;
    }

    static float[] Shares(Lattice lattice, int n, int left, int low)
    {
        var sums = new int[(n + 1) * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) sums[j * (n + 1) + i + 1] = sums[j * (n + 1) + i] + (lattice.Gentle(left + i, low + j) ? 1 : 0);
        var across = new int[2 * RoundCells + 1];
        int cells = 0;
        for (int dj = -RoundCells; dj <= RoundCells; dj++)
        {
            across[dj + RoundCells] = Wide(dj);
            cells += 2 * Wide(dj) + 1;
        }
        var shares = new float[n * n];
        for (int j = RoundCells; j < n - RoundCells; j += FireStep)
            for (int i = RoundCells; i < n - RoundCells; i += FireStep)
            {
                if (!lattice.Gentle(left + i, low + j)) continue;
                int sum = 0;
                for (int dj = -RoundCells; dj <= RoundCells; dj++)
                {
                    int row = (j + dj) * (n + 1), wide = across[dj + RoundCells];
                    sum += sums[row + i + wide + 1] - sums[row + i - wide];
                }
                shares[j * n + i] = sum / (float)cells;
            }
        return shares;
    }

    static void Grown(float[] shares, int n, int i, int j, NewHomeGround ground, System.Func<int, int, Vector2> at)
    {
        int reach = Mathf.FloorToInt(NewHomeRules.GrowWithin / Cell);
        reach -= reach % FireStep;
        for (int dj = -reach; dj <= reach; dj += FireStep)
            for (int di = -reach; di <= reach; di += FireStep)
            {
                float apart = Mathf.Sqrt(di * di + dj * dj) * Cell;
                if (apart < NewHomeRules.GrowApart || apart > NewHomeRules.GrowWithin || i + di < 0 || j + dj < 0 || i + di >= n || j + dj >= n) continue;
                float share = shares[(j + dj) * n + i + di];
                if (share < NewHomeRules.GentleShare || share <= ground.growShare) continue;
                ground.roomToGrow = true;
                ground.growShare = share;
                ground.grow = at(i + di, j + dj);
            }
    }

    public static bool Walked(IslandShape shape, Vector2 shore, Vector2 fire)
    {
        float run = (fire - shore).magnitude, last = 0f;
        for (float t = Cell; t <= run; t += Cell)
        {
            float h = shape.Height(Vector2.Lerp(shore, fire, t / run));
            if (h <= 0f || Mathf.Abs(h - last) > NewHomeRules.SteepestWalk * Cell) return false;
            last = h;
        }
        return true;
    }
}
