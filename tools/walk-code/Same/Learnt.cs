using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the page's turner learnt after its first round, each at the corners where C# and JavaScript part: whole numbers of 64 bits that wrap, are cut and turned to others; letters taken off a line's ends; tables in order and by pairs; the order a sort leaves equals in; parts of a row cleared, copied over themselves and lengthened; a class that readies itself; names for a place in a row, lent and written through; an interface; a choice by pattern. Each answer is a number, held against .NET's.
public static class Learnt
{
    enum Kind { None, Sail, Oar, Pole }

    static readonly Dictionary<string, int> ready = new();
    static readonly int[] first = { 3, 1, 2 };
    static int begun;

    static Learnt()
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

    interface IFolk
    {
        int Count { get; }
        Spot At(int i, float t);
    }

    sealed class Row : IFolk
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
            foreach (int k in new[] { 3, 4 }) all.Add(Seeded.Calm(k, k * 1000003L, -k, 9L, 4) + Seeded.Storm(k, 5L, -9L * k, 77L, 1) + Seeded.Fog(k, 1L, 2L, 3L, 4L, 5));
        }
    }

    static void Said(List<float> all)
    {
        foreach (string s in new[] { "  hail! ", "\t\u00a0hail\u0085", "\ufeffhail ", "...", "", " ,'no,", "x" })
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
        for (int k = 0; k < 9; k++) pairs[(k % 2 == 0 ? "quay" : "inn", k / 3)] = k;
        pairs.Remove(("inn", 0));
        pairs[("mast", 1)] = 44;
        foreach (var kv in pairs) all.Add(kv.Value * 100 + kv.Key.beat + kv.Key.place.Length);
        foreach (var kv in ready) all.Add(kv.Value);
        all.Add(begun);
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
                keys[i] = i == 7 ? float.NaN : (float)Math.Floor(Seeded.Unit(n, i) * n * 0.3f);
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
        IFolk folk = row;
        for (int i = 0; i < folk.Count; i++) all.Add(folk.At(i, 0.25f).x + folk.At(i, 0f).n);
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
            case Kind.Sail when v > 2f: return 1f;
            case Kind.Sail or Kind.Oar: return 2f;
            case Kind.None: return 3f;
            default: return kept == null ? 4f : 5f;
        }
    }

    abstract class Beast
    {
        public readonly float weight;
        protected float ran = 1f;
        public string named = "beast";

        protected Beast(float weight)
        {
            this.weight = weight * 1.1f;
            ran += Pace(0.5f);
        }

        protected Beast() : this(2f) => ran += 0.25f;

        public abstract int Legs { get; }
        public virtual float Loud => weight * 0.3f;
        public abstract float Pace(float dt);
        public virtual void Turns(ref Spot s) => s.x += 1f;
        public virtual float Pace(float dt, int times) => Pace(dt) * times;
        public float Went(float dt) => ran = ran * 0.9f + Pace(dt) + Legs;
        protected virtual Spot Home(Spot s) => new() { x = s.x + 0.3f, n = 1 };
        public Spot Homes(Spot s) => Home(s);
        public virtual float Kept { get; set; } = 3f;
    }

    class Goat : Beast
    {
        float hops = 2f;

        public override int Legs => 4;
        public override float Pace(float dt) => dt * hops++;
        public override float Loud => base.Loud + 0.1f;
        public override void Turns(ref Spot s)
        {
            base.Turns(ref s);
            s.Steps();
        }
    }

    sealed class Kid : Goat
    {
        readonly int age;

        public Kid(int age)
        {
            this.age = age;
            ran *= 2f;
            named = "kid";
        }

        public override float Pace(float dt) => base.Pace(dt) * 0.7f + age;
        public override float Pace(float dt, int times) => base.Pace(dt, times + 1);
        protected override Spot Home(Spot s)
        {
            s.x *= 0.1f;
            return base.Home(s);
        }
    }

    sealed class Crab : Beast
    {
        public Crab() : base(0.3f) => named += "s";

        public override int Legs { get; } = 10;
        public override float Pace(float dt) => -dt;
    }

    static void InOtherWords(List<float> all)
    {
        foreach (var b in new Beast[] { new Goat(), new Kid(3), new Crab() })
        {
            var s = new Spot { x = 0.7f };
            all.Add(b.weight);
            all.Add(b.Loud * b.Legs);
            for (int i = 0; i < 3; i++) all.Add(b.Went(0.1f * i));
            all.Add(b.Pace(0.3f, 2));
            b.Turns(ref s);
            all.Add(b.Homes(s).x + s.x * 10f + s.n * 100f);
            b.Kept *= 1.1f;
            all.Add(b.Kept + b.named.Length);
            Func<float, float> pace = b.Pace;
            all.Add(pace(0.2f));
        }
    }

    interface IKeeps<T>
    {
        T Last(int back);
    }

    sealed class Shelf<T> : IKeeps<T>
    {
        readonly List<T> things = new();
        public T held;
        public T[] row = new T[2];

        public Shelf(T first) => Put(first);

        public void Put(T thing)
        {
            things.Add(thing);
            row[things.Count % 2] = thing;
            held = thing;
        }

        public T Last(int back) => back >= things.Count ? default : things[things.Count - 1 - back];
        public TOut Told<TOut>(Func<T, TOut> says) => says(held);
    }

    sealed class Pair<TA, TB>
    {
        public TA a;
        public TB b;
        public List<TA> all;
    }

    static T Any<T>(int k, params T[] of) => of[k % of.Length];

    static T Within<T>(List<int> log, Func<T> makes)
    {
        log.Add(1);
        try { return makes(); }
        finally { log.Add(2); }
    }

    static T Bigger<T>(T a, T b, Func<T, float> by) => by(a) > by(b) ? a : b;

    struct Dab
    {
        public float x;
        public int n;

        public void Steps() => (x, n) = (x + 0.1f, n + 1);
    }

    static void Given(List<float> all)
    {
        var spot = new Dab { x = 1.1f, n = 2 };
        var shelf = new Shelf<Dab>(spot);
        spot.x = 5f;
        shelf.Put(spot);
        spot.Steps();
        var last = shelf.Last(0);
        last.x += 3f;
        shelf.row[0].Steps();
        shelf.held.x *= 2f;
        IKeeps<Dab> kept = shelf;
        all.Add(last.x + kept.Last(0).x * 10f + kept.Last(1).x * 100f + kept.Last(9).x);
        all.Add(shelf.row[0].x + shelf.row[1].x * 10f + shelf.held.x * 100f + shelf.Told(s => s.n * 3));
        var rows = new[] { 4, 5 };
        Bigger(rows, new[] { 1 }, r => r.Length)[0] = 9;
        all.Add(rows[0]);
        var pair = new Pair<Dab, float> { a = spot, b = 0.3f };
        spot.Steps();
        var other = Any(3, pair.a, spot);
        other.Steps();
        all.Add(pair.a.x + spot.x * 10f + other.x * 100f + pair.b);
        all.Add(Any(4, 0.1f, 0.2f, 0.7f) + Any(1, "one", "three").Length + Any(5, (1, 2f), (3, 4f)).Item2);
        var log = new List<int>();
        var made = Within(log, () => new Vector2(log.Count, 3f));
        all.Add(made.x + log.Count * 10f + Within(log, () => log.Count) * 100f);
        var big = Bigger(spot, other, s => s.x);
        big.x = 0f;
        all.Add(other.x + big.n + Bigger(2, 7, v => -v));
    }

    static void Shared(List<float> all)
    {
        var one = new Dab { x = 1f };
        var row = new Dab[2];
        row[0] = one;
        row[0].Steps();
        var made = new[] { one, one };
        made[1].Steps();
        var pair = (one, 3);
        pair.one.x = 7f;
        row[1] = row[0];
        row[1].Steps();
        all.Add(one.x + row[0].x * 10f + made[0].x * 100f + pair.one.x * 1000f + row[1].n * 10000f);
    }

    static readonly object door = new();

    static void AtOnce(List<float> all)
    {
        var sums = new float[40];
        LowWork.For(3, 33, i => sums[i] = i * 0.1f);
        LowWork.For(5, 5, i => sums[i] = 99f);
        foreach (float v in sums) all.Add(v);
        var work = LowWork.Run(() => sums[9] * 3f);
        var spot = LowWork.Run(() => new Spot { x = work.Result, n = 1 });
        spot.Wait();
        var seen = spot.Result;
        seen.Steps();
        all.Add(spot.Result.x + seen.x * 10f);
        int done = 0;
        LowWork.Run(() => { lock (door) done += 4; }).Wait();
        all.Add(done + (work.IsCompleted ? 1f : 0f));
    }

    static float Counted(params int[] many) => many.Length;

    static void Empty(List<float> all)
    {
        var none = Array.Empty<Spot>();
        var asked = none.Length > 0 ? none : Array.Empty<Spot>();
        all.Add(asked.Length + Counted() * 10f + Counted(Array.Empty<int>()) * 100f);
        foreach (var s in asked) all.Add(s.x);
        Array.Resize(ref asked, 2);
        asked[1].Steps();
        all.Add(asked.Length + asked[1].x + none.Length * 100f + Array.Empty<Spot>().Length * 1000f);
        float[] maybe = null;
        foreach (float v in maybe ?? Array.Empty<float>()) all.Add(v);
        all.Add(new List<int>(Array.Empty<int>()).Count);
    }

    readonly struct Spell : IEquatable<Spell>
    {
        readonly int seed;
        readonly long at;
        readonly Dials dials;

        public Spell(int seed, long at, Dials dials)
        {
            this.seed = seed;
            this.at = at;
            dials[1] = 0f;
            this.dials = dials;
        }

        public bool Equals(Spell o) => seed == o.seed && at == o.at && dials.Equals(o.dials);

        public override bool Equals(object o) => o is Spell s && Equals(s);

        public override int GetHashCode() => HashCode.Combine(seed, at);
    }

    struct Dials : IEquatable<Dials>
    {
        public float a, b;

        public float this[int i]
        {
            get => i == 0 ? a : b;
            set
            {
                if ((uint)i > 1) throw new ArgumentOutOfRangeException(nameof(i));
                if (i == 0) a = value;
                else b = value;
            }
        }

        public bool Equals(Dials o) => a == o.a && b == o.b;
    }

    static readonly System.Collections.Concurrent.ConcurrentDictionary<Spell, float> spells = new();
    static readonly System.Collections.Concurrent.ConcurrentDictionary<Spell, Lazy<float>> spelling = new();
    static int spelt;

    static readonly System.Collections.Concurrent.ConcurrentDictionary<Dials, string> dialled = new();
    static readonly System.Threading.ThreadLocal<List<int>> own = new(() => new List<int> { 3 });

    readonly struct Slot
    {
        public int At { get; }

        public Slot(int at) => At = at;
    }

    struct Dialled
    {
        public Dials dials;

        public float this[Slot s]
        {
            get => dials[s.At];
            set => dials[s.At] = value;
        }
    }

    static void Threaded(List<float> all)
    {
        own.Value.Add(4);
        all.Add(own.Value.Count);
        var one = new Dialled();
        one[new Slot(1)] = 6f;
        var two = one;
        two[new Slot(0)] = -0f;
        all.Add(one[new Slot(1)] + two[new Slot(0)] * 10f);
        all.Add(dialled.GetOrAdd(one.dials, "one").Length + dialled.GetOrAdd(two.dials, "another").Length * 10f);
        two[new Slot(0)] = float.PositiveInfinity;
        all.Add(dialled.GetOrAdd(two.dials, "another").Length + dialled.Count * 10f);
        for (int i = 0; i < 40; i++) all.Add(Seeded.Storm(i, long.MaxValue / (i + 1), long.MinValue / (i + 3), 9007199254740993L * i, int.MaxValue - i));
    }

    static float SpeltOf(int seed, long at, Dials dials)
    {
        var key = new Spell(seed, at, dials);
        if (spells.TryGetValue(key, out float known)) return known;
        var shared = spelling.GetOrAdd(key, _ => new Lazy<float>(() => { System.Threading.Interlocked.Increment(ref spelt); return seed * 10f + at; }));
        using (Cost.Of("Learnt.Spelt")) known = shared.Value;
        spells[key] = known;
        spelling.TryRemove(key, out _);
        return known;
    }

    static void Sums(Span<double> into, float by)
    {
        for (int i = 0; i < into.Length; i++) into[i] = i * by;
    }

    static readonly Dictionary<int, float> kept = new();

    static float Kept(int key, float value) => kept[key] = value;

    static void Weathered(List<float> all)
    {
        all.Add(Kept(3, 4.5f) + Kept(3, 5.5f) * 10f);
        var dials = new Dials { a = 2f };
        dials[1] = 7f;
        var other = dials;
        other[1] = 8f;
        other[0] += 1f;
        all.Add(dials[0] + dials[1] * 10f + other[0] * 100f);
        all.Add(SpeltOf(1, 5L, dials) + SpeltOf(1, 5L, dials) + SpeltOf(1, 5L, other) + SpeltOf(2, 5L, dials));
        all.Add(spelt + spells.Count * 10f + spelling.Count * 100f);
        Span<double> row = stackalloc double[5];
        Sums(row, 1.5f);
        row[2] += 0.25;
        all.Add((float)(row[2] + row[4] + row.Length));
        var some = new List<int> { 5, 2, 9, 4, 7 };
        all.Add(some.RemoveAll(v => v > 4) + some.Count * 10f);
        foreach (string v in some.ConvertAll(v => "n" + v)) all.Add(v.Length);
        all.Add(Math.Max(7L, -3L) + Math.Min(9007199254740993L, 11L) * 100f);
        all.Add((float)Math.Clamp(3.7, 0.0, 2.5) + Math.Sign(string.CompareOrdinal("deep", "deck")) + 5.CompareTo(9) * 10f);
        all.Add((uint)(Seeded.Unit(3, 4) * 16777216f) % 1000u);
        System.Threading.Tasks.Parallel.For(0, 1, i => some.Add(i));
        all.Add(some.Count);
        for (int i = 0; i < 400; i++)
        {
            long far = (i - 200) * 35184372088L * (i % 3 + 1);
            all.Add(Seeded.Storm(i - 7, far, -i, i * 77L, i % 13));
            all.Add(Seeded.Calm(i * 7919, i, far, -far / 3, 3));
            all.Add(Seeded.Fog(-i, -far, i, 4L, far / 5, i));
        }
    }

    public static List<float> All()
    {
        var all = new List<float>();
        Whole(all);
        Said(all);
        Tables(all);
        Sorted(all);
        Lent(all);
        Empty(all);
        InOtherWords(all);
        Given(all);
        Shared(all);
        AtOnce(all);
        Weathered(all);
        Threaded(all);
        all.Add(Named(high: 5f));
        all.Add(Named(high: 5f, wide: begun));
        for (int k = 0; k < Enum.GetValues(typeof(Kind)).Length; k++) all.Add(Of(null, (Kind)k, k + 1.5f));
        return all;
    }
}
