using System.Collections.Generic;
using System.Globalization;
using System.Text;

// A thing's patches packed small (X17, D38), to send and to save: what changed since a moment (PatchPack.Changes against a Snapshot), skin by skin in runs of the patches that differ (each number as its change from the moment's, and a run of patches whose drying clocks alone moved, all by the same, as that one number), or the whole of them for one who joins and for the save (Whole); with the rules' numbers that differ from the built-in ones (PatchRules) and the dials (Patches.DialsRecord) when asked. A broken patch rides in the byte the drying clock and pitch do, so a pack with none broken is as before. Take puts what was packed into a thing cut the same way, so its Hash is the host's; a pack for another cut (CutOf: its skins by name, material, size and place in the list) or another version is refused. SaveText and Load are the whole of it as the save's text; a save with none loads as all dry and unburnt. Plain C#, built in the core.
public static class PatchPack
{
    public const byte Version = 1;
    public const int MergeGap = 2;

    public const int DriedTogether = 3;

    readonly struct Run
    {
        public readonly int gap, from, to, by;
        public readonly bool dried;

        public Run(int gap, int from, int to, bool dried, int by)
        {
            this.gap = gap;
            this.from = from;
            this.to = to;
            this.dried = dried;
            this.by = by;
        }
    }

    const byte WholeSet = 1, WithRules = 2, WithDials = 4;

    public sealed class Taken
    {
        public bool whole;
        public int patches;
        public PatchRules rules;
        public List<PaceRecord.Named> dials;
    }

    public static PatchState[] Snapshot(Patches set, PatchState[] into = null)
    {
        if (into == null || into.Length != set.Count) into = new PatchState[set.Count];
        for (int i = 0; i < set.Count; i++) into[i] = set.StateOf(i);
        return into;
    }

    public static byte[] Whole(Patches set, bool rules = true, bool dials = true) => Pack(set, null, true, rules, dials);

    public static byte[] Changes(Patches set, PatchState[] since, bool rules = false, bool dials = false) => Pack(set, since, false, rules, dials);

    public static bool AnyChange(Patches set, PatchState[] since)
    {
        for (int i = 0; i < set.Count; i++)
            if (!set.StateOf(i).Equals(since[i])) return true;
        return false;
    }

    static byte[] Pack(Patches set, PatchState[] since, bool whole, bool rules, bool dials)
    {
        var w = new Writer();
        w.Byte(Version);
        w.Byte((byte)((whole ? WholeSet : 0) | (rules ? WithRules : 0) | (dials ? WithDials : 0)));
        w.Var((ulong)set.Count);
        w.Var((ulong)set.Steps);
        w.Double(set.Seconds);
        if (whole) w.Long((long)CutOf(set));
        if (rules) w.Text(RulesText(set.Rules));
        if (dials)
        {
            var record = set.DialsRecord();
            w.Var((ulong)record.Count);
            foreach (var n in record)
            {
                w.Text(n.name);
                w.Float(n.value);
            }
        }
        var skins = new List<(int skin, List<Run> runs)>();
        var changed = new List<(int at, bool dryOnly, int by)>();
        foreach (var s in set.Skins)
        {
            changed.Clear();
            for (int i = s.first; i < s.End; i++)
            {
                var now = set.StateOf(i);
                if (whole ? now.Untouched : now.Equals(since[i])) continue;
                bool dryOnly = !whole && now.Equals(since[i].DriedBy(now.dryMs - since[i].dryMs));
                changed.Add((i, dryOnly, whole ? 0 : now.dryMs - since[i].dryMs));
            }
            var runs = new List<Run>();
            int end = s.first;
            for (int k = 0; k < changed.Count;)
            {
                var (at, dryOnly, by) = changed[k];
                int j = k;
                while (dryOnly && j + 1 < changed.Count && changed[j + 1].dryOnly && changed[j + 1].by == by && changed[j + 1].at == changed[j].at + 1) j++;
                if (dryOnly && j - k + 1 >= DriedTogether)
                {
                    runs.Add(new Run(at - end, at, changed[j].at + 1, true, by));
                    end = changed[j].at + 1;
                    k = j + 1;
                    continue;
                }
                if (runs.Count > 0 && !runs[^1].dried && at - end <= MergeGap) runs[^1] = new Run(runs[^1].gap, runs[^1].from, at + 1, false, 0);
                else runs.Add(new Run(at - end, at, at + 1, false, 0));
                end = at + 1;
                k++;
            }
            if (runs.Count > 0) skins.Add((s.index, runs));
        }
        w.Var((ulong)skins.Count);
        foreach (var (skin, runs) in skins)
        {
            w.Var((ulong)skin);
            w.Var((ulong)runs.Count);
            foreach (var run in runs)
            {
                w.Var((ulong)run.gap);
                w.Var(((ulong)(run.to - run.from) << 1) | (run.dried ? 1UL : 0UL));
                if (run.dried) w.Var(Zig(run.by));
                else
                    for (int i = run.from; i < run.to; i++) State(w, set.StateOf(i), whole ? default : since[i]);
            }
        }
        return w.ToArray();
    }

    static void State(Writer w, in PatchState s, in PatchState was)
    {
        int heat = s.heat - was.heat, burnStep = s.burnStep - was.burnStep, dryMs = s.dryMs - was.dryMs;
        bool more = dryMs != 0 || s.pitch != was.pitch || s.broken != was.broken;
        w.Byte((byte)((int)s.wet | (s.burning ? 4 : 0) | (s.burnt ? 8 : 0) | (s.scorched ? 16 : 0) | (heat != 0 ? 32 : 0) | (burnStep != 0 ? 64 : 0) | (more ? 128 : 0)));
        if (more) w.Byte((byte)((dryMs != 0 ? 1 : 0) | (s.pitch != was.pitch ? 2 : 0) | (s.broken ? 4 : 0)));
        if (heat != 0) w.Var(Zig(heat));
        if (burnStep != 0) w.Var(Zig(burnStep));
        if (dryMs != 0) w.Var(Zig(dryMs));
        if (s.pitch != was.pitch) w.Byte(s.pitch);
    }

    static PatchState State(Reader r, in PatchState was)
    {
        byte a = r.Byte(), b = (a & 128) != 0 ? r.Byte() : (byte)0;
        int heat = was.heat + ((a & 32) != 0 ? Unzig(r.Var()) : 0);
        int burnStep = was.burnStep + ((a & 64) != 0 ? Unzig(r.Var()) : 0);
        int dryMs = was.dryMs + ((b & 1) != 0 ? Unzig(r.Var()) : 0);
        byte pitch = (b & 2) != 0 ? r.Byte() : was.pitch;
        if ((a & 3) > (int)Wetness.Soaked) throw new System.FormatException("a patch's wetness is past soaked");
        bool broken = (a & 128) != 0 ? (b & 4) != 0 : was.broken;
        return new PatchState(heat, (Wetness)(a & 3), (a & 4) != 0, (a & 8) != 0, (a & 16) != 0, pitch, burnStep, dryMs, broken);
    }

    public static Taken Take(Patches set, byte[] bytes)
    {
        var r = new Reader(bytes);
        if (r.Byte() != Version) throw new System.FormatException($"the patches were packed by another version than {Version}");
        byte parts = r.Byte();
        if ((int)r.Var() != set.Count) throw new System.FormatException("the patches were packed for a thing cut otherwise");
        long steps = (long)r.Var();
        double seconds = r.Double();
        var taken = new Taken { whole = (parts & WholeSet) != 0 };
        if (taken.whole && (ulong)r.Long() != CutOf(set)) throw new System.FormatException("the patches were packed for a thing cut otherwise");
        if ((parts & WithRules) != 0) taken.rules = PatchRules.FromJson(r.Text());
        if ((parts & WithDials) != 0)
        {
            int n = (int)r.Var();
            taken.dials = new List<PaceRecord.Named>(n);
            for (int k = 0; k < n; k++) taken.dials.Add(new PaceRecord.Named { name = r.Text(), value = r.Float() });
        }
        var puts = new List<(int at, PatchState s)>();
        int skins = (int)r.Var();
        for (int k = 0; k < skins; k++)
        {
            int si = (int)r.Var();
            if (si < 0 || si >= set.Skins.Count) throw new System.FormatException($"no skin {si}");
            var skin = set.Skins[si];
            int runs = (int)r.Var(), at = skin.first;
            for (int j = 0; j < runs; j++)
            {
                at += (int)r.Var();
                ulong head = r.Var();
                int len = (int)(head >> 1);
                if (at < skin.first || at + len > skin.End) throw new System.FormatException($"a run past the end of {skin.name}");
                if ((head & 1) != 0)
                {
                    if (taken.whole) throw new System.FormatException("a whole set has no runs dried together");
                    int by = Unzig(r.Var());
                    for (int q = 0; q < len; q++, at++) puts.Add((at, set.StateOf(at).DriedBy(by)));
                }
                else
                    for (int q = 0; q < len; q++, at++) puts.Add((at, State(r, taken.whole ? default : set.StateOf(at))));
            }
        }
        if (!r.AtEnd) throw new System.FormatException("bytes after the end");
        if (taken.rules != null) set.Rules = taken.rules;
        if (taken.dials != null) set.UseDials(taken.dials);
        if (taken.whole)
            for (int i = 0; i < set.Count; i++) set.Put(i, default);
        foreach (var (at, s) in puts) set.Put(at, s);
        set.Settle(steps, seconds);
        taken.patches = puts.Count;
        return taken;
    }

    public static string SaveText(Patches set) => Text64(Whole(set, false, false));

    public static string WithoutClock(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        var b = Bytes64(text);
        var r = new Reader(b);
        r.Byte();
        r.Byte();
        r.Var();
        int from = r.At;
        r.Var();
        r.Double();
        int to = r.At;
        var o = new byte[from + 9 + b.Length - to];
        System.Array.Copy(b, o, from);
        System.Array.Copy(b, to, o, from + 9, b.Length - to);
        return Text64(o);
    }

    public static string Load(Patches set, string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            Clear(set);
            return null;
        }
        try
        {
            Take(set, Bytes64(text));
            return null;
        }
        catch (System.FormatException e)
        {
            Clear(set);
            return e.Message;
        }
    }

    public static void Clear(Patches set)
    {
        for (int i = 0; i < set.Count; i++) set.Put(i, default);
        set.Settle(0, 0.0);
    }

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string RulesText(PatchRules rules)
    {
        var d = PatchRules.Default;
        var t = new StringBuilder("{\"rules\":{");
        bool first = true;
        foreach (var r in PatchRule.All)
            if (rules[r] != d[r])
            {
                t.Append(first ? "" : ",").Append('"').Append(r.name).Append("\":").Append(rules[r].ToString("R", Inv));
                first = false;
            }
        t.Append("},\"materials\":{");
        first = true;
        foreach (var m in rules.Materials)
        {
            PatchMaterial was = null;
            foreach (var x in d.Materials)
                if (x.name == m.name) was = x;
            if (was != null && was.Equals(m)) continue;
            t.Append(first ? "" : ",").Append('"').Append(m.name).Append("\":{");
            first = false;
            bool firstNumber = true;
            foreach (var n in PatchMaterial.Numbers)
                if (was == null || was[n] != m[n])
                {
                    t.Append(firstNumber ? "" : ",").Append('"').Append(n).Append("\":").Append(m[n].ToString("R", Inv));
                    firstNumber = false;
                }
            t.Append('}');
        }
        return t.Append("}}").ToString();
    }

    public static ulong CutOf(Patches set)
    {
        ulong h = 14695981039346656037UL;
        void Mix(int v)
        {
            for (int b = 0; b < 4; b++)
            {
                h ^= (byte)(v >> (8 * b));
                h *= 1099511628211UL;
            }
        }
        Mix(set.Count);
        foreach (var s in set.Skins)
        {
            foreach (char ch in s.name) Mix(ch);
            foreach (char ch in s.material.name) Mix(ch);
            Mix(s.first);
            Mix(s.Count);
            Mix(s.cols);
            Mix(s.rows);
        }
        return h;
    }

    static ulong Zig(int v) => (ulong)(uint)((v << 1) ^ (v >> 31));

    static int Unzig(ulong v) => (int)((uint)v >> 1) ^ -(int)((uint)v & 1);

    static string Text64(byte[] b) => System.Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    static byte[] Bytes64(string t)
    {
        var s = t.Replace('-', '+').Replace('_', '/');
        try { return System.Convert.FromBase64String(s.PadRight(s.Length + (4 - s.Length % 4) % 4, '=')); }
        catch (System.FormatException) { throw new System.FormatException("the saved patches are not their text"); }
    }

    sealed class Writer
    {
        byte[] b = new byte[256];
        int n;

        void Room(int k)
        {
            if (n + k > b.Length) System.Array.Resize(ref b, System.Math.Max(b.Length * 2, n + k));
        }

        public void Byte(byte v)
        {
            Room(1);
            b[n++] = v;
        }

        public void Var(ulong v)
        {
            Room(10);
            while (v >= 0x80)
            {
                b[n++] = (byte)(v | 0x80);
                v >>= 7;
            }
            b[n++] = (byte)v;
        }

        public void Long(long v)
        {
            for (int k = 0; k < 8; k++) Byte((byte)(v >> (8 * k)));
        }

        public void Double(double v) => Long(System.BitConverter.DoubleToInt64Bits(v));

        public void Float(float v)
        {
            int bits = System.BitConverter.SingleToInt32Bits(v);
            for (int k = 0; k < 4; k++) Byte((byte)(bits >> (8 * k)));
        }

        public void Text(string s)
        {
            var bytes = Encoding.UTF8.GetBytes(s);
            Var((ulong)bytes.Length);
            Room(bytes.Length);
            System.Array.Copy(bytes, 0, b, n, bytes.Length);
            n += bytes.Length;
        }

        public byte[] ToArray()
        {
            var r = new byte[n];
            System.Array.Copy(b, r, n);
            return r;
        }
    }

    sealed class Reader
    {
        readonly byte[] b;
        int n;

        public Reader(byte[] b) => this.b = b ?? throw new System.FormatException("no patches");

        public bool AtEnd => n == b.Length;

        public int At => n;

        public byte Byte()
        {
            if (n >= b.Length) throw new System.FormatException("the patches end too soon");
            return b[n++];
        }

        public ulong Var()
        {
            ulong v = 0;
            for (int shift = 0; shift < 64; shift += 7)
            {
                byte x = Byte();
                v |= (ulong)(x & 0x7F) << shift;
                if (x < 0x80) return v;
            }
            throw new System.FormatException("a number too long");
        }

        public long Long()
        {
            long v = 0;
            for (int k = 0; k < 8; k++) v |= (long)Byte() << (8 * k);
            return v;
        }

        public double Double() => System.BitConverter.Int64BitsToDouble(Long());

        public float Float()
        {
            int bits = 0;
            for (int k = 0; k < 4; k++) bits |= Byte() << (8 * k);
            return System.BitConverter.Int32BitsToSingle(bits);
        }

        public string Text()
        {
            int len = (int)Var();
            if (len < 0 || n + len > b.Length) throw new System.FormatException("the patches end too soon");
            var s = Encoding.UTF8.GetString(b, n, len);
            n += len;
            return s;
        }
    }
}
