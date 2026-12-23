using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// More corners where C# and JavaScript part: whole numbers of 64 bits that wrap, are cut and turned to others; letters taken off a line's ends; tables in order and by pairs; the order a sort leaves equals in; parts of a row cleared, copied over themselves and lengthened; a class that readies itself; names for a place in a row, lent and written through; an interface; a choice by pattern. Each answer is a number, held against .NET's.
public static class MoreCornersRun
{
    enum Kind { None, Red, Blue, Green }

    static readonly Dictionary<string, int> ready = new();
    static readonly int[] first = { 3, 1, 2 };
    static int begun;

    static MoreCornersRun()
    {
        foreach (int v in first) ready[$"n{v}"] = v * 10;
        begun = ready.Count + first[0];
    }

    struct Spot
    {
        public float x;
        public int n;
        public Vector2 at;

        public void Steps() => (x, n) = (x + 0.1f, n + 1);
    }

    interface IMany
    {
        int Count { get; }
        Spot At(int i, float t);
    }

    sealed class Row : IMany
    {
        public readonly Spot[] all = new Spot[3];
        public int Count => all.Length;
        public Spot At(int i, float t) => new() { x = all[i].x + t, n = i };
        public ref readonly Spot Of(int i) => ref all[i];
    }

    static void Long(List<float> all, long v)
    {
        for (int k = 0; k < 4; k++) all.Add((float)((v >> (16 * k)) & 65535L));
    }

    static void Whole(List<float> all)
    {
        unchecked
        {
            long a = 0x7FFFFFFFFFFFFFF0L, b = -9223372036854775807L - 1L;
            for (int i = 0; i < 20; i += 7) Long(all, a + i);
            foreach (long v in new[] { a, b, -7L, 7L, 4294967301L, -4294967301L, 1234567890123456789L })
            {
                Long(all, v * 6364136223846793005L);
                Long(all, v / 3L);
                Long(all, v % 5L);
                Long(all, v << 13);
                Long(all, v >> 67);
                Long(all, ~v ^ 0x55AAL);
                Long(all, -v);
                Long(all, (long)((ulong)v * 0x9E3779B97F4A7C15UL >> 11));
                all.Add((int)v);
                all.Add((uint)v);
                all.Add((char)v);
                all.Add((byte)v);
                all.Add((short)v);
                all.Add((float)v);
                all.Add((float)((double)v * 0.5));
                all.Add((float)(ulong)v);
                all.Add((float)((double)(ulong)v * 0.5));
                all.Add(v.ToString().Length);
                all.Add($"{v} is".Length);
                all.Add(v < 5L ? v == -7L ? 1f : 2f : 3f);
            }
            foreach (long v in new[] { 9007199791611905L, 9007200328482816L, 144115205255725057L, -9007199791611905L, 16777217L, 9007199254740993L }) all.Add(v);
            foreach (double v in new[] { 1e30, -1e30, double.NaN, 9.3e18, -3.99, 3.99, 9007199254740994.0 }) Long(all, (long)v);
            foreach (float v in new[] { 1e30f, -2.5f, 8.5e17f }) Long(all, (long)v);
            long step = 5;
            step++;
            step -= 3;
            Long(all, step-- * step);
            uint cut = 4000000000u;
            Long(all, cut + step);
            Long(all, (long)(int)cut);
            Long(all, (long)((ulong)(int)cut ^ 77UL));
            var table = new Dictionary<long, int> { [5L] = 1, [4294967301L] = 2 };
            all.Add(table.TryGetValue(5L + 4294967296L, out int found) ? found : -1);
        }
    }

    static void Said(List<float> all)
    {
        foreach (string s in new[] { "  well! ", "\t\u00a0well\u0085", "\ufeffwell ", "...", "", " ,'no,", "x" })
        {
            all.Add(s.Trim().Length);
            all.Add(s.Trim('.', ',', '\'').Length);
            all.Add(s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length);
            if (s.Length > 0) all.Add(s[^1]);
        }
        var words = new[] { "one", "two", "one" };
        all.Add(Array.IndexOf(words, "two") * 10 + Array.IndexOf(words, "three"));
        all.Add(words[^2].Length);
        var list = new List<int> { 4, 5, 6, 7, 8 };
        all.Add(list[^1]);
        list.RemoveRange(1, 2);
        foreach (int v in list) all.Add(v);
        all.Add(list.Find(v => v > 6) * 10 + list.Find(v => v > 60));
    }

    static void Tables(List<float> all)
    {
        var sorted = new SortedDictionary<string, int>(StringComparer.Ordinal);
        foreach (string s in new[] { "b", "a", "B", "\u00e9", "ab", "\ud83d\ude00", "\uffee", "" }) sorted[s] = s.Length * 7 + sorted.Count;
        sorted.Remove("ab");
        sorted["c"] = 99;
        foreach (var kv in sorted) all.Add(kv.Value + kv.Key.Length * 1000);
        all.Add(sorted.TryGetValue("B", out int b) ? b : -1);
        var pairs = new Dictionary<(string place, int beat), int>();
        for (int k = 0; k < 9; k++) pairs[(k % 2 == 0 ? "yard" : "inn", k / 3)] = k;
        pairs.Remove(("inn", 0));
        pairs[("loft", 1)] = 44;
        foreach (var kv in pairs) all.Add(kv.Value * 100 + kv.Key.beat + kv.Key.place.Length);
        foreach (var kv in ready) all.Add(kv.Value);
        all.Add(begun);
    }

    static float Unit(int a, int b)
    {
        unchecked
        {
            uint h = (uint)(a * 374761393 + b * 668265263);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xFFFFFFu) / 16777216f;
        }
    }

    static void Sorted(List<float> all)
    {
        for (int n = 0; n < 90; n = n * 3 / 2 + 1)
        {
            var keys = new float[n + 2];
            var items = new int[n + 2];
            var list = new List<(float cost, int who)>();
            for (int i = 0; i < keys.Length; i++)
            {
                keys[i] = i == 7 ? float.NaN : (float)Math.Floor(Unit(n, i) * n * 0.3f);
                items[i] = i;
                list.Add((i == 7 ? 0f : keys[i], i));
            }
            Array.Sort(keys, items, 1, n);
            list.Sort((a, b) => a.cost.CompareTo(b.cost));
            foreach (int v in items) all.Add(v);
            foreach (float v in keys) all.Add(float.IsNaN(v) ? -5f : v);
            foreach (var (_, who) in list) all.Add(who);
        }
        var organ = new List<int>();
        for (int i = 0; i < 300; i++) organ.Add(i < 150 ? i / 2 : (300 - i) / 2);
        var by = new List<int>(organ);
        by.Sort((a, b) => a % 7 == b % 7 ? 0 : a % 7 < b % 7 ? -1 : 1);
        foreach (int v in by) all.Add(v);
        foreach (int v in organ.OrderByDescending(v => v % 10 * 0.5).ThenBy(v => $"{v}", StringComparer.Ordinal).Take(40).ToList()) all.Add(v);
        all.Add(organ.Any(v => v > 74) ? 1f : 0f);
        all.Add((float)first.Max(v => v * 0.25));
        foreach (float v in new[] { float.NaN, 1f, 2f }) all.Add(v.CompareTo(1f) * 10 + 1f.CompareTo(v));
    }

    static void Adds(ref float to, ref int times, float by)
    {
        to += by;
        times++;
        to *= 1.5f;
    }

    static void Moves(ref Spot s, in Spot from)
    {
        s.at = from.at + new Vector2(1f, 0f);
        s.Steps();
        if (s.n > 3) s = new Spot { x = 9f, n = from.n };
    }

    static void Lent(List<float> all)
    {
        var row = new Row();
        ref var s = ref row.all[1];
        s.x = 4f;
        s.at.y = 7f;
        s.Steps();
        var kept = row.all[1];
        var seen = row.Of(1);
        ref readonly var looked = ref row.Of(1);
        s = new Spot { x = 2f, n = 3 };
        row.all[2] = s;
        s.n = 8;
        row.all[1] = row.all[2];
        s.x += 0.5f;
        all.Add(kept.x + seen.at.y * 10f);
        all.Add(looked.x + looked.n * 10f);
        all.Add(row.all[1].x + row.all[2].x * 10f + row.all[1].n * 100f + row.all[2].n * 1000f);
        var alone = new Spot { x = 1f, n = 2 };
        var other = alone;
        Moves(ref alone, other);
        all.Add(alone.x + alone.at.x * 10f + other.x * 100f);
        Moves(ref alone, alone);
        Moves(ref row.all[0], alone);
        all.Add(alone.x + alone.n * 10f + row.all[0].at.x * 100f);
        float sum = 0.1f;
        var many = new int[3];
        var sums = new float[] { 1f, 2f };
        ref int one = ref many[1];
        Adds(ref sum, ref one, 0.2f);
        Adds(ref sums[1], ref many[1], sum);
        one += 5;
        all.Add(sum + many[1] * 10f);
        all.Add(sums[1]);
        void Better(float v, ref float least, ref Vector2 to, Vector2 by)
        {
            if (v < least) (least, to) = (v, by);
        }
        var start = new Vector2(1f, 2f);
        var best = start;
        float cost = 5f;
        foreach (float v in new[] { 6f, 3f, 4f }) Better(v, ref cost, ref best, new Vector2(v, v));
        all.Add(best.x + start.x * 10f + cost * 100f);
        IMany told = row;
        for (int i = 0; i < told.Count; i++) all.Add(told.At(i, 0.25f).x + told.At(i, 0f).n);
        Array.Clear(row.all, 1, 2);
        s.x = 6f;
        all.Add(row.all[1].x + row.all[2].x);
        var rows = row.all;
        Array.Resize(ref rows, 5);
        rows[1].x = 3f;
        all.Add(rows.Length * 100f + rows[1].x * 10f + row.all[1].x + rows[4].x);
        var numbers = new int[8];
        for (int i = 0; i < 8; i++) numbers[i] = i;
        Array.Copy(numbers, 0, numbers, 2, 5);
        foreach (int v in numbers) all.Add(v);
        Array.Copy(numbers, numbers, 3);
        Array.Fill(numbers, 6);
        Array.Clear(numbers, 2, 3);
        foreach (int v in numbers) all.Add(v);
        var from = new Spot[2];
        var into = new Spot[2];
        from[0].x = 1f;
        Array.Copy(from, into, 2);
        from[0].Steps();
        into[0].n = 5;
        all.Add(from[0].x + from[0].n * 10f + into[0].x * 100f + into[0].n * 1000f);
        bool? asked = null;
        int asks = 0;
        for (int i = 0; i < 3; i++) if ((asked ??= ++asks > 0) == true) all.Add(asks);
    }

    static float Named(float wide = 1f, float high = 2f, params string[] more) => wide * 10f + high + more.Length;

    static float Of(object kept, Kind k, float v)
    {
        switch (k)
        {
            case Kind.Red when v > 2f: return 1f;
            case Kind.Red or Kind.Blue: return 2f;
            case Kind.None: return 3f;
            default: return kept == null ? 4f : 5f;
        }
    }

    public static List<float> Numbers()
    {
        var all = new List<float>();
        Whole(all);
        Said(all);
        Tables(all);
        Sorted(all);
        Lent(all);
        all.Add(Named(high: 5f));
        all.Add(Named(high: 5f, wide: begun));
        for (int k = 0; k < Enum.GetValues(typeof(Kind)).Length; k++) all.Add(Of(null, (Kind)k, k + 1.5f));
        return all;
    }
}
