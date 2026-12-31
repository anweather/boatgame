using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

// The saves the game keeps by itself (#1730), beside the player's own and never over it: the newest under a name of its own and the two before it, each put whole and only then moved into place, so a game ended at any moment leaves at least the one before. What the start goes on from is the newest of them all, the player's own and its backup among them (Read), and one that will not read falls back to the one before; one from a newer game is never read past, nor pushed out (it is set aside, as SaveGame.Write does). What was gone on from as a new game was asked for is kept too, the last three times (Befores, SetBefore), for the new one is soon the newest of all and pushes the old out. A new one is always said to be made after the newest there is (After), so a clock set back, an hour in autumn or a flight west never makes an older evening the newest. What Load says of each is here too, in plain words (Rows).
public static class KeptSaves
{
    public const string Own = "save.json";

    public static readonly string[] Names = { "kept.json", "kept.2.json", "kept.3.json" };

    public static readonly string[] Befores = { "before.json", "before.2.json", "before.3.json" };

    const int HeadOf = 400;

    static readonly Regex When = new("\"when\"\\s*:\\s*\"([^\"]*)\""), VersionOf = new("\"version\"\\s*:\\s*(\\d+)");

    public readonly struct Held
    {
        public readonly string name;
        public readonly DateTime at;
        public readonly bool own, before;

        public Held(string name, DateTime at, bool own)
        {
            before = Array.IndexOf(Befores, name) >= 0;
            this.name = name;
            this.at = at;
            this.own = own;
        }

        public bool Dated => at != DateTime.MaxValue;
    }

    static string Head(string text) => text == null ? "" : text.Length > HeadOf ? text.Substring(0, HeadOf) : text;

    public static DateTime AtOf(string text)
    {
        var m = When.Match(Head(text));
        return m.Success ? AtSaid(m.Groups[1].Value) : DateTime.MaxValue;
    }

    public static DateTime AtSaid(string when) => DateTime.TryParse(when, CultureInfo.InvariantCulture, DateTimeStyles.None, out var at) ? at : DateTime.MaxValue;

    static bool FromANewerGame(string text)
    {
        var m = VersionOf.Match(Head(text));
        return m.Success && int.TryParse(m.Groups[1].Value, out int version) && version > SaveGame.Version;
    }

    public static void Keep(ISaveStore store, string text)
    {
        Push(store, Names, text);
    }

    static void Push(ISaveStore store, string[] names, string text)
    {
        string tmp = names[0] + ".tmp";
        store.Put(tmp, text);
        foreach (string name in names)
            if (store.Has(name) && FromANewerGame(store.Text(name))) store.Move(name, SaveGame.Aside(store, name, SaveGame.Newer));
        int free = 0;
        while (free < names.Length && store.Has(names[free])) free++;
        if (free == names.Length) store.Remove(names[--free]);
        for (; free > 0; free--) store.Move(names[free - 1], names[free]);
        store.Move(tmp, names[0]);
    }

    public static bool SetBefore(ISaveStore store, string own, ISaveFormat format)
    {
        foreach (var held in Of(store, own, true))
        {
            string text = SaveGame.TextOf(store, held.name);
            if (SaveGame.Parse(text, format, out _) == null) continue;
            if (held.before || SaveGame.TextOf(store, Befores[0]) == text) return false;
            Push(store, Befores, text);
            return true;
        }
        return false;
    }

    public static bool Any(ISaveStore store, string own) => SaveGame.Saved(store, own) || Array.Exists(Names, store.Has) || Array.Exists(Befores, store.Has);

    static List<Held> Of(ISaveStore store, string own, bool backup)
    {
        var all = new List<Held>();
        void Add(string name, bool his)
        {
            if (!store.Has(name)) return;
            var held = new Held(name, AtOf(SaveGame.TextOf(store, name)), his);
            if (held.before && held.Dated && all.Exists(h => h.at == held.at)) return;
            int at = all.FindIndex(h => h.at < held.at);
            all.Insert(at < 0 ? all.Count : at, held);
        }
        Add(own, true);
        if (backup) Add(SaveGame.BackupOf(own), true);
        foreach (string name in Names) Add(name, false);
        foreach (string name in Befores) Add(name, false);
        return all;
    }

    public static DateTime? Newest(ISaveStore store, string own)
    {
        DateTime? newest = null;
        foreach (var held in Of(store, own, true))
            if (held.Dated && (newest == null || held.at > newest)) newest = held.at;
        return newest;
    }

    public static DateTime After(DateTime? newest, DateTime now) => newest is { } before && before >= now ? before.AddSeconds(1) : now;

    public static List<Held> All(ISaveStore store, string own)
    {
        var all = Of(store, own, false);
        return all.Count > 0 ? all : Of(store, own, true);
    }

    public static SaveGame Read(ISaveStore store, string own, ISaveFormat format, out string said) => Read(store, own, format, null, out said);

    public static SaveGame Read(ISaveStore store, string own, ISaveFormat format, string from, out string said)
    {
        said = null;
        var all = Of(store, own, true);
        int at = from == null ? 0 : Math.Max(0, all.FindIndex(h => h.name == from));
        for (; at < all.Count; at++)
        {
            var save = SaveGame.Parse(SaveGame.TextOf(store, all[at].name), format, out string problem);
            if (save != null)
            {
                if (said != null) said = SaveGame.Broken;
                return save;
            }
            said ??= problem;
            if (problem != SaveGame.Newer) continue;
            said = problem;
            return null;
        }
        said ??= SaveGame.NothingSaved;
        return null;
    }

    public static string Refused(ISaveStore store, string own, ISaveFormat format, string running)
    {
        string unread = null;
        foreach (var held in Of(store, own, true))
        {
            if (SaveGame.Parse(SaveGame.TextOf(store, held.name), format, out string problem) != null) return null;
            if (problem == SaveGame.Newer) return SaveGame.Refused(store, held.name, format, running);
            unread = held.name == own ? own : unread ?? held.name;
        }
        return unread == null ? null : unread == own ? SaveGame.Refused(store, own, format, running) : SaveGame.WillNotRead + ", so this is a new game.";
    }

    public static List<(string name, string words)> Rows(List<Held> all, DateTime now)
    {
        var words = all.ConvertAll(held => Says(held, now, false));
        var rows = new List<(string name, string words)>();
        for (int i = 0; i < all.Count; i++)
        {
            bool alike = words.IndexOf(words[i]) != words.LastIndexOf(words[i]);
            rows.Add((all[i].name, alike ? Says(all[i], now, true) : words[i]));
        }
        return rows;
    }

    public static string OneRow(string words) => "Load: " + char.ToLowerInvariant(words[0]) + words.Substring(1);

    static string Says(Held held, DateTime now, bool clock)
    {
        if (held.before) return held.Dated ? "Before the new game, " + Ago(held.at, now, clock) : "Before the new game";
        if (!held.Dated) return held.own ? "Your own save" : "As it was";
        string ago = Ago(held.at, now, clock);
        return held.own ? "Your own save, from " + ago : "As it was " + ago;
    }

    public static string Clock(DateTime at) => at.ToString("HH:mm", CultureInfo.InvariantCulture);

    static string Date(DateTime at, DateTime now) => at.ToString(at.Year == now.Year ? "d MMMM" : "d MMMM yyyy", CultureInfo.InvariantCulture);

    static string PartOf(DateTime at) => at.Hour < 5 ? "night" : at.Hour < 12 ? "morning" : at.Hour < 18 ? "afternoon" : "evening";

    public static string Ago(DateTime at, DateTime now, bool clock = false)
    {
        double minutes = (now - at).TotalMinutes;
        if (minutes is >= 0.0 and < 1.0) return "a moment ago";
        if (minutes is >= 1.0 and < 2.0) return "a minute ago";
        if (minutes is >= 2.0 and < 60.0) return (int)minutes + " minutes ago";
        int days = (now.Date - at.Date).Days;
        string part = PartOf(at);
        string day = minutes < 0.0 || days > 1 ? Date(at, now) : days == 1 ? "yesterday " + part : part == "night" ? "last night" : "this " + part;
        return clock ? day + ", " + Clock(at) : day;
    }

    public static string GoesOnFrom(DateTime at, DateTime now)
    {
        int days = (now.Date - at.Date).Days;
        return days == 0 ? Clock(at) : (days == 1 ? "yesterday, " : Date(at, now) + ", ") + Clock(at);
    }
}
