// Where a boat can go on the bank (#1760): the share of it deep enough for a keel, how much of that hangs together with the open sea, and whether one can go right through from the deep side to the other.
using System.Collections.Generic;
using UnityEngine;

public static class Crossed
{
    public static (float deepEnough, float reached, bool through) By(SandBank bank, float[] high, int n, float needs, float water)
    {
        const int Every = 2;
        int m = (n - 1) / Every;
        bool Open(int i, int j) => water - high[j * Every * n + i * Every] >= needs;
        Vector2 At(int i, int j) => new(i * Every * SandBank.Step - SandBank.Half, j * Every * SandBank.Step - SandBank.Half);
        int all = 0, open = 0, got = 0;
        var seen = new bool[m * m];
        var next = new Queue<(int, int)>();
        for (int k = 0; k < m; k++)
            foreach (var (i, j) in new[] { (k, 0), (k, m - 1), (0, k), (m - 1, k) })
                if (!seen[j * m + i] && Open(i, j)) { seen[j * m + i] = true; next.Enqueue((i, j)); }
        while (next.Count > 0)
        {
            var (x, y) = next.Dequeue();
            foreach (var (i, j) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
            {
                if (i < 0 || j < 0 || i >= m || j >= m || seen[j * m + i] || !Open(i, j)) continue;
                seen[j * m + i] = true;
                next.Enqueue((i, j));
            }
        }
        for (int j = 0; j < m; j++)
            for (int i = 0; i < m; i++)
            {
                if (!bank.OnBank(At(i, j))) continue;
                all++;
                if (Open(i, j)) open++;
                if (seen[j * m + i]) got++;
            }
        bool through = true;
        foreach (var p in bank.channels[0].line)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt((p.x + SandBank.Half) / (Every * SandBank.Step)), 1, m - 2), j = Mathf.Clamp(Mathf.RoundToInt((p.y + SandBank.Half) / (Every * SandBank.Step)), 1, m - 2);
            bool any = false;
            for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) any |= seen[(j + b) * m + i + a];
            through &= any;
        }
        return (open / (float)all, got / (float)all, through);
    }
}
