using System;
using System.Collections.Generic;

// The crew's one book of the three far towns (D67): how often it came to each and when it was last there, what it laid down and on which day, which gifts it was handed, what it did there, which words were already said to it, how far a day's deed there had come (the rope, the chair: kept by their own rules, for the save alone), and the wreck a hand under the sea last pointed to. The machine that keeps the world writes it, a friend's reads the same text, and the save keeps it (CityBookText). Days are days of the world. No chance in it: the same deeds on the same days are the same book.
public sealed class CityBook
{
    public const int Towns = 3;
    public const double AwayDays = 0.5;

    public sealed class Laid
    {
        public int count, onRack;
        public double first, last;
        public string by = "";
    }

    public sealed class Town
    {
        public int visits, spoken;
        public double first = -1.0, last = -1.0, awayDays;
        public readonly SortedDictionary<Brought, Laid> laid = new();
        public readonly SortedDictionary<TownGift, int> given = new();
        public readonly SortedSet<string> deeds = new(StringComparer.Ordinal), said = new(StringComparer.Ordinal);

        public bool Untouched => visits == 0 && laid.Count == 0 && given.Count == 0 && deeds.Count == 0 && said.Count == 0;
    }

    readonly Town[] towns = { new(), new(), new() };

    public int Changes { get; private set; }

    public ShownWreck shown;

    public readonly SortedDictionary<string, string> days = new(StringComparer.Ordinal);

    public void Keeps(string deed, string day)
    {
        if (string.IsNullOrEmpty(day)) days.Remove(deed);
        else days[deed] = day;
    }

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
            t.spoken = 0;
            t.awayDays = t.last < 0.0 ? 0.0 : day - t.last;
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

    public bool Says(FarTown town, string line)
    {
        if (!Adds(Of(town).said, line)) return false;
        Of(town).spoken++;
        return true;
    }

    public bool Shows(FarTown town, Brought thing) => CityWants.Of(town, thing) is { } w && (Count(town, thing) > 0 || Of(town).visits >= w.shownFrom);

    public static string Word(string what, FarTown town, string word) => $"{what} {(int)town} {Plain(word)}";

    public bool Heard(string word)
    {
        var w = word?.Split(' ');
        if (w is not { Length: 3 } || w[1].Length != 1 || w[1][0] < '0' || w[1][0] >= '0' + Towns) return false;
        var town = (FarTown)(w[1][0] - '0');
        return w[0] == "said" ? Says(town, w[2]) : w[0] == "did" && Did(town, w[2]);
    }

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

    public void Clear()
    {
        for (int k = 0; k < Towns; k++) towns[k] = new Town();
        shown = null;
        days.Clear();
        Changes++;
    }
}
