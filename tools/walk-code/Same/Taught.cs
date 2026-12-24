using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// What the page's turner was taught so that the towns' kit, the grass and the drift run in a browser, each at the corners where C# and JavaScript part: rows of two ways; a thing worked out the first time it is asked; an enum's names; patterns over pairs and parts; the question what something is; an interface's own method; sequences walked anew each time and only as far as they are asked; queues, stacks and sets; numbers that may be missing; numbers cut to small ones or written the same way in every land. Each answer is a number, held against .NET's.
public static class Taught
{
    class Hand
    {
        public virtual string Brow => null;
        public virtual int Many => 3;
        public int Told => (Brow?.Length ?? -1) + Many * 10;
    }

    sealed class Cap : Hand
    {
        public override string Brow { get; } = "the cap";
        public override int Many { get; } = 7;
    }

    struct Room
    {
        public Vector3 lo;
        public bool walled;
        public float face;
    }

    static int stepped;

    enum Look { Plain = 2, Wood = -1, Bone = 7 }

    struct Dab
    {
        public float x;
        public int n;

        public void Steps() => (x, n) = (x + 0.1f, n + 1);
    }

    static void Says(List<float> all, string s)
    {
        all.Add(s == null ? -1f : s.Length);
        if (s != null) foreach (char c in s) all.Add(c);
    }

    static float Throws(Action does)
    {
        bool fine = false;
        var work = Task.Run(() => { does(); fine = true; });
        while (!work.IsCompleted) { }
        return fine ? 0f : 1f;
    }

    static void Grids(List<float> all)
    {
        var at = new int[3, 4];
        for (int i = 0; i < at.GetLength(0); i++) for (int j = 0; j < at.GetLength(1); j++) at[i, j] = i * 10 + j;
        at[1, 2] += 100;
        at[2, 3]++;
        ref int lent = ref at[0, 1];
        lent = 77;
        var twin = (int[,])at.Clone();
        twin[0, 0] = 5;
        foreach (int v in at) all.Add(v);
        all.Add(at.Length + twin[0, 0] * 100);
        var dabs = new[,] { { new Dab { x = 1f }, new Dab { x = 2f } }, { new Dab { x = 3f }, new Dab { x = 4f } } };
        var kept = dabs[1, 0];
        dabs[1, 0].Steps();
        dabs[0, 1] = dabs[1, 0];
        dabs[1, 0].Steps();
        var copied = (Dab[,])dabs.Clone();
        copied[0, 0].Steps();
        all.Add(kept.x + dabs[1, 0].n * 10f + dabs[0, 1].n * 100f + dabs[0, 0].n * 1000f);
        all.Add(Throws(() => at[1, 4] = 0) + Throws(() => at[-1, 0] = 0) * 10f + Throws(() => at[2, 3] = 0) * 100f);
        var deep = new float[2, 3, 2];
        deep[1, 2, 0] = 0.7f;
        foreach (float v in deep) all.Add(v);
        var empty = new Vector2[0, 3];
        all.Add(empty.Length + empty.GetLength(1));
        var row = new[] { 4, 5, 6, 7 };
        var again = (int[])row.Clone();
        row[0] = 9;
        all.Add(again[0] + row[1..3].Length * 10 + row[^2..][0] * 100 + row[..^1][2] * 1000);
        all.Add("the rope"[4..].Length + "the rope"[..^5].Length * 10);
    }

    static int asked;

    static void Late(List<float> all)
    {
        var late = new Lazy<int[]>(() => new[] { ++asked, 4 });
        all.Add(asked + (late.IsValueCreated ? 10 : 0));
        all.Add(late.Value[0] + late.Value[1] * 10 + asked * 100);
        var dab = new Lazy<Dab>(() => new Dab { x = 1f });
        var mine = dab.Value;
        mine.Steps();
        all.Add(dab.Value.x + mine.x * 10f);
        int tries = 0;
        var broken = new Lazy<int>(() => ++tries > 5 ? tries : throw new InvalidOperationException());
        all.Add(Throws(() => all.Add(broken.Value)) + Throws(() => all.Add(broken.Value)) * 10f + tries * 100f);
        var sums = new float[9];
        Parallel.For(2, 7, i => sums[i] = i * 0.3f);
        foreach (float v in sums) all.Add(v);
    }

    static float Paired(Look look, int n) => (look, n) switch
    {
        (Look.Wood, 1) => 1f,
        (Look.Wood, > 3) => 2f,
        (_, 0) => 3f,
        (Look.Bone, var k) when k < 0 => k,
        _ => 5f,
    };

    static float Parted(string s, Dab? dab) => (s, dab) switch
    {
        ({ Length: 0 }, _) => 1f,
        ({ Length: > 3 } l, { n: 2 }) => l.Length,
        (not null, { x: var x, n: var n }) => x * 10f + n,
        (null, null) => 6f,
        _ => 7f,
    };

    static void Named(List<float> all)
    {
        foreach (string s in new[] { "Plain", " Wood ", "Bone", "7", "-1", "3" }) all.Add((int)(Look)Enum.Parse(typeof(Look), s));
        foreach (Look l in Enum.GetValues(typeof(Look))) Says(all, l.ToString() + $"/{l}" + l);
        Says(all, ((Look)3).ToString());
        foreach (string s in Enum.GetNames(typeof(Look))) Says(all, s);
        all.Add(((Look[])Enum.GetValues(typeof(Look))).Length + Enum.GetValues(typeof(Look)).Cast<Look>().Count(l => (int)l > 0) * 10);
        all.Add(Throws(() => Enum.Parse(typeof(Look), "Stone")));
        foreach (var l in new[] { Look.Plain, Look.Wood, Look.Bone }) foreach (int n in new[] { -2, 0, 1, 4 }) all.Add(Paired(l, n));
        foreach (string s in new[] { null, "", "rope", "a" }) foreach (var d in new Dab?[] { null, new Dab { x = 0.5f, n = 2 }, new Dab { x = 1.5f } }) all.Add(Parted(s, d));
    }

    interface IFloats
    {
        float Lift { get; }
        float Under(float by) => Lift * by + Deep;
        float Deep => 0.25f;
    }

    interface ISteers { float Turn(float by); }

    class Log : IFloats { public virtual float Lift => 1.7f; }

    sealed class Spar : Log, ISteers
    {
        public override float Lift => 1.1f;
        public float Turn(float by) => -by;
    }

    sealed class Raft : IFloats, ISteers
    {
        public float Lift => 2f;
        public float Under(float by) => by;
        public float Turn(float by) => by * 3f;
    }

    struct Chip : IFloats { public float Lift => 0.1f; }

    static float Of(IFloats thing)
    {
        float v = thing is ISteers s ? s.Turn(0.5f) : 9f;
        if (thing is Spar) v += 100f;
        if (thing is not Log) v += 200f;
        if (thing as Raft != null) v += 400f;
        return v + thing.Under(3f) * 1000f;
    }

    static void Kinds(List<float> all)
    {
        foreach (var t in new IFloats[] { new Log(), new Spar(), new Raft(), new Chip() }) all.Add(Of(t));
        all.Add((IFloats)null is Log ? 1f : 0f);
        IFloats log = new Log();
        all.Add(((Log)log).Lift + Throws(() => all.Add(((Raft)log).Lift)) * 10f);
    }

    static IEnumerable<int> Counts(int from, List<int> told)
    {
        try
        {
            while (true)
            {
                if (from > 6) yield break;
                told.Add(from);
                yield return from++;
            }
        }
        finally { told.Add(-1); }
    }

    static float Over(IEnumerable<int> many)
    {
        float sum = 0f;
        foreach (int v in many) sum = sum * 3f + v;
        return sum;
    }

    static void Walked(List<float> all)
    {
        var told = new List<int>();
        var counts = Counts(3, told);
        all.Add(told.Count);
        all.Add(counts.First() + told.Count * 10);
        all.Add(Over(counts) + Over(counts.Take(2)));
        all.Add(told.Count);
        var list = new List<int> { 5, 3, 8, 3, 1 };
        var odd = list.Where(v => v % 2 == 1).Select((v, i) => v * 10 + i);
        list.Add(9);
        all.Add(Over(odd));
        list.RemoveAt(0);
        all.Add(Over(odd));
        var set = new HashSet<int>(list) { 40, 3 };
        set.Remove(8);
        set.Add(41);
        foreach (var many in new IEnumerable<int>[] { list, set, list.ToArray(), list.Distinct(), list.OrderBy(v => v), list.Skip(1).Take(3), list.Concat(set), list.AsEnumerable2(), Enumerable.Range(4, 3), Enumerable.Repeat(2, 3), Enumerable.Reverse(list), list.SelectMany(v => new[] { v, v + 1 }) }) all.Add(Over(many) + many.Count() * 0.5f);
        var table = list.Distinct().ToDictionary(v => $"n{v}", v => v * 2);
        table.Remove("n3");
        table["late"] = 4;
        all.Add(Over(table.Values) + table.Values.Count + Over(table.Where(p => p.Value > 5).Select(p => p.Value)) + table.Keys.Sum(k => k.Length));
        all.Add(list.Sum() + list.Min() * 100 + list.Max() * 1000);
        var floats = new[] { 0.1f, 0.7f, 1e8f, -1e8f, 0.3f };
        all.Add(floats.Sum());
        all.Add(floats.Sum(v => v * 0.5f) + floats.Min(v => v * v));
        all.Add(floats.First(v => v > 0.5f) + floats.LastOrDefault(v => v > 1e9f) + floats.Last());
        all.Add((list.All(v => v > 0) ? 1 : 0) + (list.Contains(9) ? 10 : 0) + (list.SequenceEqual(list.ToArray()) ? 100 : 0) + (list.Any() ? 1000 : 0));
        all.Add(Throws(() => all.Add(new List<int>().First())) + new List<int>().FirstOrDefault() + Throws(() => all.Add(new[] { int.MaxValue, 1 }.Sum())) * 10f);
        var dabs = new[] { new Dab { x = 3f }, new Dab { x = 1f }, new Dab { x = 2f } };
        var found = Array.Find(dabs, d => d.x < 2f);
        var first = dabs.First(d => d.x < 2f);
        dabs[1].Steps();
        foreach (var d in dabs.Where(d => d.x > 0f))
        {
            var own = d;
            own.Steps();
            all.Add(own.x);
        }
        all.Add(found.x + first.x * 10f + dabs[1].x * 100f + Array.FindIndex(dabs, d => d.x == 2f) * 1000f + (Array.Exists(dabs, d => d.n == 1) ? 1e4f : 0f));
        Array.Sort(dabs, (a, b) => a.x.CompareTo(b.x));
        foreach (var d in dabs) all.Add(d.x);
        var sorted = new List<float> { 3f, float.NaN, -1f, 2f, 0f };
        sorted.Sort();
        foreach (float v in sorted) all.Add(float.IsNaN(v) ? -5f : v);
        sorted.Reverse();
        all.Add(sorted[0] + sorted.FindAll(v => v > 0f).Count * 10f + sorted.ConvertAll(v => (int)v)[1] * 100f + sorted.FindIndex(v => v == 2f) * 1000f);
    }

    static IEnumerable<int> AsEnumerable2(this List<int> list)
    {
        foreach (int v in list) if (v != 1) yield return v;
    }

    sealed class Skin { public int n; }

    static void Held(List<float> all)
    {
        var next = new Queue<int>();
        for (int i = 0; i < 300; i++)
        {
            next.Enqueue(i);
            if (i % 3 > 0) all.Add(next.Dequeue());
        }
        all.Add(next.Count + next.Peek() * 1000f);
        foreach (int v in next) all.Add(v);
        all.Add(next.TryDequeue(out int got) ? got : -1);
        next.Clear();
        all.Add(next.TryDequeue(out got) ? 1f : got);
        var pile = new Stack<Dab>();
        var dab = new Dab { x = 1f };
        for (int i = 0; i < 4; i++)
        {
            pile.Push(dab);
            dab.Steps();
        }
        pile.Pop();
        foreach (var d in pile) all.Add(d.x);
        all.Add(pile.Count + pile.Peek().n * 10f);
        Skin a = new() { n = 1 }, b = new() { n = 1 };
        var placed = new Dictionary<(Skin, int, int), int>();
        foreach (var s in new[] { a, b, a }) for (int i = 0; i < 3; i++) placed[(s, i, 0)] = placed.Count;
        foreach (var p in placed) all.Add(p.Value * 10 + p.Key.Item2);
        all.Add(placed.TryGetValue((b, 2, 0), out int v2) ? v2 : -1);
        var pairs = new HashSet<(int i, bool yes, string s)> { (1, true, "a"), (1, true, "a"), (1, false, "a"), (1, true, null) };
        foreach (var (i, yes, s) in pairs) all.Add(i + (yes ? 10 : 0) + (s?.Length ?? 5) * 100);
    }

    static void Missing(List<float> all)
    {
        foreach (int? a in new int?[] { null, 0, 4 })
            foreach (int? b in new int?[] { null, 4 })
            {
                all.Add((a + b) ?? -1);
                all.Add((a < b ? 1 : 0) + (a >= b ? 10 : 0) + (a == b ? 100 : 0) + (a != b ? 1000 : 0) + (a > 2 ? 10000 : 0));
            }
        Vector2? at = new Vector2(1f, 2f), none = null;
        all.Add((at + at)?.y ?? -1f);
        all.Add((at + none)?.y ?? -1f);
    }

    static void Written(List<float> all)
    {
        foreach (float v in new[] { 0f, 1.9f, 254.99f, 255f, 256f, 300.5f, -1f, -300f, 70000f, 1e10f, -1e10f, float.NaN })
        {
            all.Add((byte)v);
            all.Add((sbyte)v);
            all.Add((short)v);
            all.Add((ushort)v);
            all.Add(Math.Max((byte)v, (byte)9) + Math.Min((byte)v, (byte)200) * 1000f);
        }
        all.Add(Math.Max(5L, -7L) + Math.Min(5L, -7L) * 10L);
        all.Add((float)Math.Clamp(2.5, 0.0, 1.0) + Math.Clamp(-3, -2, 9) * 10f + Math.Clamp(0.5f, 0f, 1f) * 100f);
        var land = CultureInfo.InvariantCulture;
        foreach (double v in new[] { 0, -0.0, 0.05, 0.04, -0.04, 0.25, 0.35, 2.5, -2.5, 1234.5678, 99.95, 0.000049, 1e20, 123456789012345678.0, 1.005, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            foreach (string s in new[] { v.ToString("0.0", land), v.ToString("0", land), v.ToString("000.00", land), v.ToString("0.0##", land), v.ToString("0.###", land), v.ToString("F1", land), v.ToString("F0", land), FormattableString.Invariant($"at {v:0.00} s") }) Says(all, s);
            float f = (float)v;
            foreach (string s in new[] { f.ToString("0.0", land), f.ToString("0.0000", land), f.ToString("F2", land) }) Says(all, s);
        }
        Says(all, 7.ToString("000", land) + (-7).ToString("00", land) + 12345.ToString("00", land) + 12.ToString(land));
        var b = new StringBuilder("a");
        b.Append('b').Append("cd").Append(12).Append((string)null);
        Says(all, b.ToString() + b.Length);
        Says(all, string.Join(", ", new[] { "one", null, "two" }) + string.Join("+", new List<int> { 1, 2 }.Select(v => $"{v}")));
        Says(all, "a-b-c".Replace("-", "$&") + "a-b".Replace('-', '+') + ("rope".Contains("op") ? "y" : "n"));
        foreach (double v in new[] { 0.5, 1.5, 2.5, 0.75, 1.25, 0.125, 0.375, -2.125, 2.675 }) Says(all, v.ToString("F0", land) + v.ToString("F1", land) + v.ToString("F2", land) + ((float)v).ToString("F1", land));
        foreach (string s in new[] { "1.5", " -2e3 ", "0.1", "1,234.5", "+7", ".5", "5.", "x", "", "1 2", "12345678901" })
        {
            all.Add(float.TryParse(s, NumberStyles.Float, land, out float f) ? f : -99f);
            all.Add(int.TryParse(s, NumberStyles.Integer, land, out int n) ? n : -99f);
            all.Add(Throws(() => all.Add(double.Parse(s, land) > 2.0 ? 1f : 0f)));
            all.Add(string.IsNullOrWhiteSpace(s) ? 1f : 0f);
            all.Add(s.TrimEnd('5').Length + s.TrimStart().Length * 10 + s.TrimEnd().Length * 100);
        }
        int apart = 0;
        for (int c = 0; c < 0x2000; c++) if (c != 0x19b && c != 0x264 && (c < 0x1c80 || c > 0x1c90)) apart = unchecked(apart * 31 + char.ToUpperInvariant((char)c) * 7 + (char.IsDigit((char)c) ? 1 : 0));
        all.Add(apart >> 16);
        all.Add(apart & 65535);
    }

    sealed class Shelf
    {
        readonly float[] all = new float[4];
        public float this[int i] { get => all[i]; set => all[i] = value * 2f; }
    }

    class Kept
    {
        public Dab dab;
        public int[] row = { 1, 2 };
        public int[][] rows = { new[] { 1 }, new[] { 2, 3 } };
        public Kept Twin() => (Kept)MemberwiseClone();
        public override string ToString() => $"kept {dab.n}";
    }

    sealed class More : Kept { public Vector2 at; }

    readonly struct Key
    {
        public readonly int a, b;
        public Key(int a, int b = 5) => (this.a, this.b) = (a, b);
    }

    static class Oak { public enum Kind { Young, Old } }
    static class Elm { public enum Kind { Bare, Leafed } }

    static float Stands(Oak.Kind k) => k == Oak.Kind.Old ? 2f : 1f;
    static float Stands(Elm.Kind k) => k == Elm.Kind.Leafed ? 20f : 10f;

    static float Order(float a, float b, Func<float, float> by, float c = 1f) => by(a * 100f + b * 10f + c);

    static void Changed(List<float> all)
    {
        int calls = 0;
        int Next() => calls++;
        var row = new[] { 1, 2, 3, 4, 5 };
        row[Next()] += 10;
        row[Next()]++;
        all.Add(row[Next()]-- * 100 + calls);
        var lists = new List<int>[3];
        foreach (int i in row) (lists[i % 3] ??= new List<int>()).Add(i);
        foreach (var l in lists) all.Add(l == null ? -1f : l.Count * 10 + l[0]);
        var dabs = new[] { new Dab(), new Dab() };
        dabs[Next() - 2].x += 4f;
        var list = new List<float> { 1f, 2f };
        list[Next() - 4] *= 3f;
        foreach (int v in row) all.Add(v);
        all.Add(dabs[1].x + list[0] * 10f + calls * 100f);
        var table = new Dictionary<Vector2Int, int>();
        for (int i = 0; i < 6; i++) table[new Vector2Int(i % 2, i % 3 / 2)] = table.TryGetValue(new Vector2Int(i % 2, i % 3 / 2), out int had) ? had + 1 : i;
        foreach (var p in table) all.Add(p.Key.x * 100 + p.Key.y * 10 + p.Value);
        all.Add(new HashSet<Key> { new(1, 2), new(1, 2), new(2, 1) }.Count);
        all.Add(Stands(Oak.Kind.Old) + Stands(Elm.Kind.Bare));
        all.Add(Convert.ToInt32("ff", 16) + "a, b, c".Split(", ", StringSplitOptions.None).Length * 1000);
        var last = new Key(b: Next(), a: Next());
        all.Add(last.a - last.b + new Key(b: 3, a: 1).a * 10 + new Key(7).b * 100);
        var kept = new Dictionary<int, int>();
        int Keeps(int k) => kept.TryGetValue(k, out int v) ? v : kept[k] = k * 2;
        all.Add(Keeps(4) + Keeps(4) * 100);
        float seq = 0f;
        float Told(float v) => seq = seq * 10f + v;
        all.Add(Order(c: Told(1f), by: v => v + 0.5f, b: Told(2f), a: Told(3f)));
        all.Add(seq);
        var one = new More { at = new Vector2(1f, 2f), dab = new Dab { x = 1f } };
        var two = (More)one.Twin();
        two.at.x = 9f;
        two.dab.Steps();
        two.row[0] = 7;
        all.Add(one.at.x + one.dab.n * 10f + one.row[0] * 100f + two.at.x * 1000f + two.dab.n * 1e4f);
        Says(all, one.ToString() + two.ToString().Length);
        all.Add(((1, "a") == (1, "a") ? 1 : 0) + ((calls, 2) != (calls, 3) ? 10 : 0));
        Span<float> span = stackalloc float[3];
        var shares = new[] { 1f, 2f, 3f };
        span[1] = 0.1f;
        span[1] += 0.2f;
        for (int i = 0; i < span.Length; i++) all.Add(span[i]);
        var first = new Dictionary<string, Dab> { ["a"] = new Dab { x = 1f }, ["b"] = new Dab { x = 2f }, ["c"] = new Dab { x = 3f } };
        first.Remove("a");
        var then = new Dictionary<string, Dab>(first) { ["d"] = new Dab { x = 4f }, ["b"] = new Dab { x = 5f } };
        foreach (var p in then) all.Add(p.Value.x + first.Count * 10f + p.Key[0] * 100f);
        foreach (int least in new[] { 1, 9 }) all.Add(new[] { 3f, 5f }.Where(v => v > least).Cast<float?>().FirstOrDefault() is { } found ? found : -1f);
        ReadOnlySpan<float> seen = span, whole = shares, part = new ReadOnlySpan<float>(shares, 1, 2);
        span[2] = 5f;
        shares[2] = 8f;
        all.Add(seen[2] + whole.Length * 10f + part[1] * 100f + part.Length * 1000f);
        int at = 0;
        var places = new[] { new Vector3(1f, 2f, 3f), new Vector3(4f, 5f, 6f) };
        places[at++] += new Vector3(0.1f, 0.2f, 0.3f);
        places[at--] *= 1.1f;
        places[at++].y += 0.7f;
        shares[at++] *= 3f;
        all.Add(places[0].x + places[0].y * 10f + places[1].z * 100f + at * 1000f + shares[1]);
        foreach (float v in new[] { 0f, 1f, -0f, float.NaN, 1f, float.NaN, 0.1f }.Distinct()) all.Add(float.IsNaN(v) ? 77f : v);
        foreach (var (a, (b, _), (c, (d, e))) in new[] { (1f, (2, "x"), (3f, (4, 5))), (6f, (7, "y"), (8f, (9, 10))) }) all.Add(a + b * 10f + c * 100f + d * 1000f + e * 1e4f);
        Func<float, float, float> none = (_, _) => 2f;
        all.Add(none(1f, 3f));
        foreach (float v in new[] { 0.1f, -0f, 1e-5f, 1.5e-4f, 123456789f, 1e8f, 1e9f, 1.5e9f, 1e15f, 9.99e14f, 3.4e38f, 1f / 3f, float.NaN }) Says(all, FormattableString.Invariant($"{v}") + v.ToString(CultureInfo.InvariantCulture));
        var sorted = new SortedDictionary<int, float> { [5] = 1f, [-2] = 2f, [3] = 3f };
        foreach (float v in sorted.Values) all.Add(v);
        foreach (var p in sorted) all.Add(p.Key);
        var many = new[] { 4, 7, 1, 7, 3 };
        foreach (var some in new[] { many.SkipWhile(v => v != 7), many.TakeWhile(v => v != 1), many.SkipLast(2), many.Zip(row, (a, b) => a * b) }) all.Add(Over(some));
        all.Add((float)many.Average() + many.Average(v => v * 0.1f) + many.Aggregate(1, (a, b) => a * 2 + b) + many.Aggregate((a, b) => a * 2 - b));
        var rest = new List<int>(many);
        all.Add((rest.Remove(7) ? 1 : 0) + (rest.Remove(70) ? 10 : 0) + rest.GetRange(1, 2)[1] * 100);
        var rooms = new List<Room> { new Room { walled = true }, new Room { lo = new Vector3(1f, 0f, 2f), face = float.NaN }, new Room { lo = new Vector3(1f, 0f, 2f) } };
        all.Add(rooms.IndexOf(new Room { lo = new Vector3(1f, -0f, 2f), face = float.NaN }) + rooms.IndexOf(rooms[2]) * 10f + rooms.IndexOf(new Room()) * 100f);
        var purse = new SortedDictionary<string, int>(new Dictionary<string, int> { ["b"] = 2, ["a"] = 1, ["B"] = 3 }, StringComparer.Ordinal) { ["aa"] = 4 };
        foreach (var p in purse) all.Add(p.Key[0] * 10 + p.Value);
        var coins = new int[6];
        purse.Values.CopyTo(coins, 1);
        foreach (int v in coins) all.Add(v);
        coins[^2] = 70;
        coins[^1] = coins[^2] + 1;
        foreach (int v in coins) all.Add(v);
        foreach (var (a, b) in new[] { ("a", "B"), (null, "a"), ("a", null), ("ab", "a"), ("é", "z"), ("x", "x"), (null, null) }) all.Add(Math.Sign(string.CompareOrdinal(a, b)));
        var open = new SortedSet<(float far, int at)> { (2.5f, 1), (0.5f, 9), (2.5f, 0), (0.5f, 9), (float.NaN, 3), (-0f, 2), (0f, 1) };
        all.Add(open.Count + (open.Add((0f, 2)) ? 10 : 0) + (open.Remove((2.5f, 0)) ? 100 : 0) + (open.Remove((7f, 0)) ? 1000 : 0) + (open.Contains((2.5f, 1)) ? 1e4f : 0f));
        while (open.Count > 0)
        {
            var (_, next) = open.Min;
            all.Add(next + open.Max.at * 10);
            open.Remove(open.Min);
        }
        all.Add(open.Min.at + new SortedSet<int>().Max);
        var words = new SortedSet<string>(StringComparer.Ordinal) { "b", "a", "B", "ab", "" };
        foreach (string s in words) Says(all, s);
        all.Add(words.Select(s => s.Length).Sum() + words.ToList()[1][0] * 10);
        var numbers = new SortedSet<int> { 5, 2, 9, 4 };
        all.Add(numbers.RemoveWhere(v => v % 2 == 0) * 10 + numbers.Count + System.Threading.Interlocked.Increment(ref stepped) * 100 + System.Threading.Interlocked.Decrement(ref stepped) * 1000);
        var pairs = new List<(float, float)> { (2f, 1f), (0.5f, 9f), (2f, -1f), (float.NaN, 0f), (0.5f, 3f) };
        pairs.Sort();
        foreach (var (a, b) in pairs) all.Add((float.IsNaN(a) ? 77f : a) + b * 100f);
        var by = new Dictionary<(float, float), int> { [(0f, 1f)] = 1, [(0.1f, float.PositiveInfinity)] = 2, [(0.1f, float.NaN)] = 3 };
        all.Add(by[(-0f, 1f)] + by[(0.1f, float.PositiveInfinity)] * 10 + by[(0.1f, float.NaN)] * 100 + (by.ContainsKey((0.1f, float.NegativeInfinity)) ? 1000 : 0));
        var places2 = new Dictionary<(Vector3, Vector3), int> { [(new Vector3(1f, 2f, 3f), new Vector3(4f, 5f, 6f))] = 7 };
        all.Add(places2.TryGetValue((new Vector3(1f, 2f, 3f), new Vector3(4f, 5f, 6f)), out int seven) ? seven : -1f);
        all.Add(new HashSet<Room> { new Room { face = 1f }, new Room { face = 1f }, new Room { walled = true, face = 1f }, rooms[1], rooms[1] }.Count + new HashSet<float> { 0f, -0f, float.NaN, float.NaN, 1f }.Count * 10);
        foreach (var hand in new[] { new Hand(), new Cap() }) all.Add(hand.Told + (hand.Brow == null ? 1000 : 0));
        var keys = new List<string> { "b", "a", "B", "ab" };
        keys.Sort(string.CompareOrdinal);
        keys[^1] = keys[^2] + "!";
        Says(all, string.Concat(keys) + string.Concat(new[] { "x", null, "y" }));
        all.Add((rooms.Remove(rooms[2]) ? 1 : 0) + rooms.Count * 10 + (rooms.Remove(new Room { face = 5f }) ? 100 : 0));
        var laid = new float[6];
        new List<float> { 1f, 2f, 3f }.CopyTo(laid);
        new List<float> { 7f, 8f }.CopyTo(laid, 4);
        foreach (float v in laid) all.Add(v);
        var union = new HashSet<int> { 3, 1 };
        union.UnionWith(new[] { 4, 1, 5 });
        foreach (int v in union) all.Add(v);
        all.Add((int)Math.Abs(-5000000000L / 1000L) + Throws(() => all.Add(Math.Abs(long.MinValue + coins[0]))));
        var shelf = new Shelf();
        shelf[places2.Count] = 3f;
        all.Add(shelf[1]);
        var weak = new System.Runtime.CompilerServices.ConditionalWeakTable<int[], Skin>();
        int makes = 0;
        for (int i = 0; i < 2; i++) all.Add(weak.GetValue(many, k => new Skin { n = ++makes + k.Length }).n);
        all.Add((weak.TryGetValue(coins, out var none0) ? 1 : 0) + (none0 == null ? 10 : 0) + (weak.TryGetValue(many, out var some0) ? some0.n * 100 : 0));
        var added = new Dictionary<string, float> { ["a"] = 1f };
        all.Add((added.TryAdd("a", 2f) ? 1 : 0) + (added.TryAdd("b", 3f) ? 10 : 0) + added["a"] * 100f + added["b"] * 1000f + added.GetValueOrDefault("c") + added.GetValueOrDefault("d", 0.5f));
        rest.TrimExcess();
        var pair = new KeyValuePair<string, int>("rope", 3);
        all.Add(pair.Key.Length * 10 + pair.Value);
        string held = "a";
        Says(all, System.Threading.Interlocked.Exchange(ref held, "b") + held + System.Threading.Interlocked.CompareExchange(ref held, "c", "a") + held + System.Threading.Interlocked.CompareExchange(ref held, "d", "b") + held);
        foreach (string s in new[] { "12", " -7 ", "+4", "1.5", "", null, "99999999999", "x" }) all.Add(int.TryParse(s, out int number) ? number : 0.5f + number);
        all.Add(rest.IndexOf(3) * 10 + rest.IndexOf(70));
        many.CopyTo(row, 0);
        all.Add(row[1]);
    }

    static void Shelved(List<float> all)
    {
        var s = new Shelf();
        s[1] = 3f;
        s[1] += 1f;
        all.Add(s[1] + s[0]);
    }

    public static List<float> All()
    {
        var all = new List<float>();
        Grids(all);
        Late(all);
        Named(all);
        Kinds(all);
        Walked(all);
        Held(all);
        Missing(all);
        Written(all);
        Shelved(all);
        Changed(all);
        return all;
    }
}
