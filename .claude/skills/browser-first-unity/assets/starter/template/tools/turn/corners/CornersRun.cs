using System.Collections.Generic;
using UnityEngine;

// The corners where C# and JavaScript part: whole numbers that wrap, sums cut to 32 bits, values copied and not shared, a table's order after something is taken out, letters as numbers, halves rounded to even. Each answer is a number, held against .NET's.
public static class CornersRun
{
    struct Pair
    {
        public int a;
        public Vector2 at;

        public void Doubles()
        {
            a *= 2;
            at.x += 1f;
        }
    }

    sealed class Held
    {
        public Pair pair;
        public Vector2 Spot { get; private set; } = new(2f, 3f);
        public int Turns { get; set; }

        public void Moves() => Spot = Spot * 2f;
    }

    static Pair kept = new() { a = 3, at = new Vector2(1f, 1f) };

    static Pair Kept() => kept;

    static int Tells(int v) => v switch { < 0 => -1, 0 => 0, > 0 and < 10 => 1, 10 or 20 => 2, _ => 3 };

    static string Named(int v)
    {
        switch (v)
        {
            case 1:
            case 2: return "few";
            case 3: return "three";
            default: return $"{v} of them";
        }
    }

    static int? Found(int[] all, int what)
    {
        for (int i = 0; i < all.Length; i++) if (all[i] == what) return i;
        return null;
    }

    static void Changed(Pair p) => p.Doubles();

    public static List<float> Numbers()
    {
        var all = new List<float>();
        int big = int.MaxValue - 2;
        for (int i = 0; i < 5; i++) all.Add(big++);
        unchecked
        {
            uint h = 2166136261u;
            foreach (char c in "Mind the third step, ñ!") h = (h ^ c) * 16777619u;
            all.Add(h);
            all.Add((int)h);
            all.Add((int)h >> 7);
            all.Add(h >> 7);
            all.Add((int)h * 31 + 17);
        }
        foreach (int v in new[] { -7, 7 }) foreach (int w in new[] { -2, 2 }) { all.Add(v / w); all.Add(v % w); }
        foreach (float v in new[] { -2.5f, -1.5f, -0.5f, 0.5f, 1.5f, 2.5f, 3.4999998f, 2000000000f, -2000000000f }) { all.Add(Mathf.RoundToInt(v)); all.Add((int)v); all.Add(Mathf.FloorToInt(v)); }
        all.Add(0.1f + 0.2f);
        all.Add(16777216f + 1f);
        all.Add((float)(0.1 + 0.2));
        all.Add(1f / 3f * 3f);
        all.Add(-7.25f % 2f);

        var a = kept;
        a.Doubles();
        all.Add(kept.a + a.a * 100);
        all.Add(kept.at.x + a.at.x * 100f);
        var b = Kept();
        b.at.y = 9f;
        all.Add(kept.at.y);
        Changed(kept);
        all.Add(kept.a);
        var held = new Held { pair = kept, Turns = 4 };
        held.pair.Doubles();
        held.Moves();
        held.Turns += 3;
        all.Add(held.pair.a + kept.a * 100 + held.Spot.x * 1000f + held.Turns * 1e5f);
        var row = new Pair[2];
        row[0] = held.pair;
        row[1] = row[0];
        row[0].Doubles();
        row[1].at.x = 40f;
        all.Add(row[0].a + row[1].a * 100);
        all.Add(row[0].at.x + row[1].at.x * 100f);
        var (one, two) = (row[0].a, row[1].a);
        (one, two) = (two, one);
        all.Add(one * 1000 + two);

        var table = new Dictionary<int, float>();
        for (int i = 0; i < 6; i++) table[i * 7] = i;
        table.Remove(14);
        table.Remove(28);
        table[99] = 9f;
        table[100] = 10f;
        foreach (var kv in table) all.Add(kv.Key * 100 + kv.Value);
        all.Add(table.TryGetValue(14, out float gone) ? 1f : gone);
        all.Add(table.TryGetValue(99, out float there) ? there : 0f);
        var had = new HashSet<string> { "a", "b" };
        all.Add((had.Add("a") ? 1 : 0) + (had.Add("c") ? 10 : 0) + had.Count * 100);

        foreach (int v in new[] { -5, 0, 5, 10, 20, 30 }) all.Add(Tells(v));
        foreach (int v in new[] { 1, 3, 12 }) all.Add(Named(v).Length);
        all.Add(Found(new[] { 4, 5, 6 }, 6) ?? -1);
        all.Add(Found(new[] { 4, 5, 6 }, 7) ?? -1);
        string words = "Well, " + 'x' + 7;
        foreach (char c in words) all.Add(c);
        all.Add(words.ToLowerInvariant()[0]);
        all.Add(words.Substring(2, 3).Length + words.LastIndexOf('l') * 10);
        System.Func<int, int> adds = v => v + one;
        one = 1;
        all.Add(adds(2));
        return all;
    }
}
