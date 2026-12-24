using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// The crew's one book of the three far towns (D67): how often it came to each and when it was last there, what it laid down and on which day, which gifts it was handed, what it did there, which words were already said to it, and the wreck a hand under the sea last pointed to. The machine that keeps the world writes it, a friend's reads the same text, and the save keeps it. Days are days of the world. No chance in it: the same deeds on the same days are the same book.
public sealed class CityBook
{
    public enum ReadAs { Read, Empty, Newer, WillNotRead }

    public const string Head = "towns";
    public const int Version = 1, Towns = 3;
    public const double AwayDays = 0.5;

    public sealed class Laid
    {
        public int count, onRack;
        public double first, last;
        public string by = "";
    }

    public sealed class Town
    {
        public int visits;
        public double first = -1.0, last = -1.0;
        public readonly SortedDictionary<Brought, Laid> laid = new();
        public readonly SortedDictionary<TownGift, int> given = new();
        public readonly SortedSet<string> deeds = new(StringComparer.Ordinal), said = new(StringComparer.Ordinal);
    }

    readonly Town[] towns = { new(), new(), new() };

    public int Changes { get; private set; }

    public ShownWreck shown;

    public Town Of(FarTown town) => towns[(int)town];

    public Laid LaidAt(FarTown town, Brought thing) => Of(town).laid.TryGetValue(thing, out var l) ? l : null;

    public int Count(FarTown town, Brought thing) => LaidAt(town, thing)?.count ?? 0;

    public bool Enough(FarTown town, Brought thing) => CityWants.Of(town, thing) is { } w && Count(town, thing) >= w.enough;

    public bool There(FarTown town, double day)
    {
        var t = Of(town);
        bool comes = t.last < 0.0 || day - t.last >= AwayDays;
        if (comes)
        {
            t.visits++;
            if (t.first < 0.0) t.first = day;
            Changes++;
        }
        t.last = Math.Max(t.last, day);
        return comes;
    }

    public int OnRack(FarTown town, Brought thing, double day)
    {
        var w = CityWants.Of(town, thing);
        var l = LaidAt(town, thing);
        if (w == null || l == null) return 0;
        return w.eatenDays <= 0.0 ? l.count : Math.Max(0, l.onRack - (int)Math.Floor(Math.Max(0.0, day - l.last) / w.eatenDays));
    }

    public bool RoomFor(FarTown town, Brought thing, double day) => CityWants.Of(town, thing) is { } w && OnRack(town, thing, day) < w.most;

    public bool Lay(FarTown town, Brought thing, double day, string by)
    {
        if (!RoomFor(town, thing, day)) return false;
        int rack = OnRack(town, thing, day);
        var t = Of(town);
        if (!t.laid.TryGetValue(thing, out var l)) t.laid[thing] = l = new Laid { first = day, by = Plain(by) };
        l.count++;
        l.onRack = rack + 1;
        l.last = day;
        Changes++;
        return true;
    }

    public TownGift Due(FarTown town)
    {
        foreach (var w in CityWants.Of(town))
            if (w.gives != TownGift.None && Enough(town, w.thing) && !Of(town).given.ContainsKey(w.gives)) return w.gives;
        return TownGift.None;
    }

    public void Gave(FarTown town, TownGift gift)
    {
        var given = Of(town).given;
        given[gift] = (given.TryGetValue(gift, out int had) ? had : 0) + 1;
        Changes++;
    }

    public bool Did(FarTown town, string deed) => Adds(Of(town).deeds, deed);

    public bool Says(FarTown town, string line) => Adds(Of(town).said, line);

    bool Adds(SortedSet<string> to, string word)
    {
        if (!to.Add(Plain(word))) return false;
        Changes++;
        return true;
    }

    public void Points(ShownWreck at)
    {
        shown = at;
        Changes++;
    }

    static string Plain(string word) => string.IsNullOrEmpty(word) ? "-" : word.Replace(' ', '_').Replace('\n', '_');

    static string N(double n) => n.ToString("0.###", CultureInfo.InvariantCulture);

    public string Text()
    {
        var sb = new StringBuilder(Head).Append(' ').Append(Version).Append('\n');
        for (int k = 0; k < Towns; k++)
        {
            var t = towns[k];
            if (t.visits == 0) continue;
            sb.Append("came ").Append(k).Append(' ').Append(t.visits).Append(' ').Append(N(t.first)).Append(' ').Append(N(t.last)).Append('\n');
            foreach (var l in t.laid) sb.Append("laid ").Append(k).Append(' ').Append((int)l.Key).Append(' ').Append(l.Value.count).Append(' ').Append(l.Value.onRack).Append(' ').Append(N(l.Value.first)).Append(' ').Append(N(l.Value.last)).Append(' ').Append(l.Value.by).Append('\n');
            foreach (var g in t.given) sb.Append("gave ").Append(k).Append(' ').Append((int)g.Key).Append(' ').Append(g.Value).Append('\n');
            foreach (string d in t.deeds) sb.Append("did ").Append(k).Append(' ').Append(d).Append('\n');
            foreach (string s in t.said) sb.Append("said ").Append(k).Append(' ').Append(s).Append('\n');
        }
        if (shown != null) sb.Append("shown ").Append(shown.key.ToString(CultureInfo.InvariantCulture)).Append(' ').Append(N(shown.x)).Append(' ').Append(N(shown.z)).Append(' ').Append(shown.own ? 1 : 0).Append(' ').Append(N(shown.day)).Append(' ').Append(shown.reached ? 1 : 0).Append('\n');
        return sb.ToString();
    }

    void Clear()
    {
        for (int k = 0; k < Towns; k++) towns[k] = new Town();
        shown = null;
        Changes++;
    }

    static int I(string s) => int.Parse(s, CultureInfo.InvariantCulture);

    static double D(string s)
    {
        double d = double.Parse(s, CultureInfo.InvariantCulture);
        return double.IsNaN(d) || double.IsInfinity(d) ? throw new FormatException(s) : d;
    }

    static T Known<T>(string s) where T : struct, Enum
    {
        int n = I(s);
        return Enum.IsDefined(typeof(T), n) ? (T)Enum.ToObject(typeof(T), n) : throw new FormatException(s);
    }

    public ReadAs Take(string text)
    {
        Clear();
        if (string.IsNullOrEmpty(text)) return ReadAs.Empty;
        try
        {
            var lines = text.Split('\n');
            var head = lines[0].Split(' ');
            if (head.Length != 2 || head[0] != Head) return ReadAs.WillNotRead;
            if (I(head[1]) > Version) return ReadAs.Newer;
            for (int k = 1; k < lines.Length; k++)
                if (lines[k].Length > 0) Line(lines[k].Split(' '));
        }
        catch (Exception)
        {
            Clear();
            return ReadAs.WillNotRead;
        }
        return ReadAs.Read;
    }

    void Line(string[] w)
    {
        if (w[0] == "shown")
        {
            shown = new ShownWreck { key = long.Parse(w[1], CultureInfo.InvariantCulture), x = (float)D(w[2]), z = (float)D(w[3]), own = w[4] == "1", day = D(w[5]), reached = w[6] == "1" };
            return;
        }
        var t = towns[I(w[1])];
        switch (w[0])
        {
            case "came":
                t.visits = I(w[2]);
                t.first = D(w[3]);
                t.last = D(w[4]);
                break;
            case "laid": t.laid[Known<Brought>(w[2])] = new Laid { count = I(w[3]), onRack = I(w[4]), first = D(w[5]), last = D(w[6]), by = w[7] }; break;
            case "gave": t.given[Known<TownGift>(w[2])] = I(w[3]); break;
            case "did": t.deeds.Add(w[2]); break;
            case "said": t.said.Add(w[2]); break;
            default: throw new FormatException(w[0]);
        }
    }
}
