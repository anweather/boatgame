using System;
using System.Collections.Generic;

// Which places of a hulk city's ways hang on one joint alone (#1794): walked from a root, a place is cut off when some one joint between it and the root is let go. The low-link walk over the net's joints, on a list of its own instead of the call stack.
public static class HulkNetRounds
{
    public static bool[] OneWay(this HulkNet net, int root)
    {
        int n = net.at.Count, time = 0;
        int[] seen = new int[n], low = new int[n], from = new int[n], next = new int[n];
        var cut = new bool[n];
        Array.Fill(from, -1);
        var order = new List<int>();
        var stack = new Stack<int>();
        stack.Push(root);
        seen[root] = low[root] = ++time;
        order.Add(root);
        while (stack.Count > 0)
        {
            int a = stack.Peek();
            if (next[a] < net.next[a].Count)
            {
                int b = net.next[a][next[a]++].to;
                if (b == from[a]) continue;
                if (seen[b] > 0)
                {
                    low[a] = Math.Min(low[a], seen[b]);
                    continue;
                }
                from[b] = a;
                seen[b] = low[b] = ++time;
                order.Add(b);
                stack.Push(b);
                continue;
            }
            stack.Pop();
            if (from[a] >= 0) low[from[a]] = Math.Min(low[from[a]], low[a]);
        }
        foreach (int b in order)
            if (from[b] >= 0) cut[b] = cut[from[b]] || low[b] > seen[from[b]];
        return cut;
    }
}
