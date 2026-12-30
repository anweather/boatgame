using System.Collections.Generic;

// A picture of letters (CastlePictures) made fine enough to hang (#1824): each letter into four by four by the rule that keeps corners round and lines whole (a letter takes its two neighbours' where they agree and the others do not), then as few rectangles as will cover it.
public static class CastleStitch
{
    public const int Finer = 4;

    static readonly Dictionary<string[], List<(int x, int y, int w, int h, char c)>> made = new();

    public static List<(int x, int y, int w, int h, char c)> Of(string[] rows)
    {
        lock (made)
        {
            if (made.TryGetValue(rows, out var known)) return known;
            return made[rows] = Covered(Twice(Twice(rows.Length, rows[0].Length, (r, k) => rows[r][k])));
        }
    }

    static char[,] Twice(char[,] from) => Twice(from.GetLength(0), from.GetLength(1), (r, k) => from[r, k]);

    static char[,] Twice(int high, int wide, System.Func<int, int, char> at)
    {
        var to = new char[high * 2, wide * 2];
        for (int r = 0; r < high; r++)
            for (int k = 0; k < wide; k++)
            {
                char own = at(r, k), up = r > 0 ? at(r - 1, k) : own, down = r + 1 < high ? at(r + 1, k) : own, left = k > 0 ? at(r, k - 1) : own, right = k + 1 < wide ? at(r, k + 1) : own;
                to[r * 2, k * 2] = left == up && left != down && up != right ? up : own;
                to[r * 2, k * 2 + 1] = up == right && up != left && right != down ? right : own;
                to[r * 2 + 1, k * 2] = down == left && down != right && left != up ? left : own;
                to[r * 2 + 1, k * 2 + 1] = right == down && right != up && down != left ? right : own;
            }
        return to;
    }

    static List<(int, int, int, int, char)> Covered(char[,] of)
    {
        int high = of.GetLength(0), wide = of.GetLength(1);
        var done = new bool[high, wide];
        var all = new List<(int, int, int, int, char)>();
        for (int r = 0; r < high; r++)
            for (int k = 0; k < wide; k++)
            {
                char c = of[r, k];
                if (done[r, k] || c == ' ') continue;
                int w = 1, h = 1;
                while (k + w < wide && !done[r, k + w] && of[r, k + w] == c) w++;
                while (r + h < high && Row(of, done, r + h, k, w, c)) h++;
                Mark(done, r, k, h, w);
                all.Add((k, r, w, h, c));
            }
        return all;
    }

    static void Mark(bool[,] done, int r, int k, int h, int w)
    {
        for (int n = 0; n < h * w; n++) done[r + n / w, k + n % w] = true;
    }

    static bool Row(char[,] of, bool[,] done, int r, int k, int w, char c)
    {
        for (int i = 0; i < w; i++)
            if (done[r, k + i] || of[r, k + i] != c) return false;
        return true;
    }
}
