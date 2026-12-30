using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// What is known of the things on the crew's wall (-our-shelf, OurShelf): of each where it was first taken up, on which day of the world and by whom (TakenUpAt, which goes with the thing wherever it is carried and in its own line of a save), and of the wall itself since when something hangs there, who of home hangs the crew's first thing up for them (ShelfErrand), who has one in the hand (ShelfHeld), and what was asked of an evening and told wrong the day after. The machine that keeps the world writes it; its text is what is told and saved, so a friend, one who comes late and a save have the same wall. Every name of a player has no space in it here (Key).
public struct TakenUpAt
{
    public const string Sea = "sea", Home = "home", Nowhere = "-";

    public int number, day;
    public Vector2 at;
    public string land, who;

    public bool Known => number > 0;

    public static string Key(string s) => string.IsNullOrEmpty(s) ? Nowhere : s.Replace(' ', '_').Replace(';', '_').Replace('|', '_');

    public string Text => !Known ? "" : string.Join(" ", number.ToString(CultureInfo.InvariantCulture), day.ToString(CultureInfo.InvariantCulture), at.x.ToString("0.#", CultureInfo.InvariantCulture), at.y.ToString("0.#", CultureInfo.InvariantCulture), Key(land), Key(who));

    public static TakenUpAt Read(string text)
    {
        var w = (text ?? "").Split(' ');
        if (w.Length != 6 || !int.TryParse(w[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) || n <= 0 || !int.TryParse(w[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int day)) return default;
        if (!Number(w[2], out double x) || !Number(w[3], out double z)) return default;
        return new TakenUpAt { number = n, day = day, at = new Vector2((float)x, (float)z), land = w[4], who = w[5] };
    }

    public static bool Number(string s, out double v) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && !double.IsNaN(v) && !double.IsInfinity(v);
}

public struct ShelfRow
{
    public int thing;
    public LooseKind kind;
    public TakenUpAt from;
}

public struct ShelfErrand
{
    public int thing, who, day;
    public float leaves;
    public Vector2 lies;

    public bool Any => thing > 0;
}

public struct ShelfHeld
{
    public int thing, who;
    public double from, to;
    public bool worn;

    public bool At(double world) => thing > 0 && world >= from && world < to;
}

public sealed class ShelfBook
{
    public const int Version = 1;

    public readonly List<ShelfRow> rows = new();
    public int next = 1, sinceDay = -1, asked, askedBy = -1, askedDay = -1, toldWrongDay = -1, wonderedDay = -1;
    public float sinceSeconds;
    public bool helped;
    public ShelfErrand errand;
    public ShelfHeld held;

    public bool Any => sinceDay >= 0;

    public int Stamp => (Any ? 1 : 0) + (errand.Any ? 2 : 0);

    public ShelfRow? Of(int number)
    {
        foreach (var r in rows)
            if (r.from.number == number) return r;
        return null;
    }

    public float? LookedAtFrom(int day) => !Any || day < sinceDay ? null : day == sinceDay ? sinceSeconds : 0f;

    public void Begins(int day, float seconds)
    {
        if (Any) return;
        (sinceDay, sinceSeconds, helped) = (day, seconds, true);
    }

    public TakenUpAt Took(Vector2 at, string land, int day, string who) => new() { number = next++, at = at, land = land, day = day, who = who };

    static string N(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    public string Text => Said(true);

    public string Saved => Said(false);

    string Said(bool whole)
    {
        if (next == 1 && !Any && !errand.Any) return "";
        var text = new StringBuilder(string.Join(" ", N(Version), N(next), N(sinceDay), N(sinceSeconds), helped ? "1" : "0", N(asked), N(askedBy), N(askedDay), N(toldWrongDay), N(wonderedDay)));
        if (!whole) return text.ToString();
        text.Append(';').Append(string.Join(" ", N(errand.thing), N(errand.who), N(errand.day), N(errand.leaves), N(errand.lies.x), N(errand.lies.y)));
        text.Append(';').Append(string.Join(" ", N(held.thing), N(held.who), N(held.from), N(held.to), held.worn ? "1" : "0"));
        foreach (var r in rows) text.Append('|').Append(N(r.thing)).Append(' ').Append(N((int)r.kind)).Append(' ').Append(r.from.Text);
        return text.ToString();
    }

    static double[] Numbers(string part, int many)
    {
        var w = part.Split(' ');
        if (w.Length != many) return null;
        var n = new double[many];
        for (int k = 0; k < many; k++)
            if (!TakenUpAt.Number(w[k], out n[k])) return null;
        return n;
    }

    public static ShelfBook Read(string text)
    {
        var book = new ShelfBook();
        if (string.IsNullOrEmpty(text)) return book;
        var parts = text.Split('|');
        var head = parts[0].Split(';');
        if (Numbers(head[0], 10) is not { } h || h[0] != Version || h[1] < 1) return null;
        (book.next, book.sinceDay, book.sinceSeconds, book.helped, book.asked, book.askedBy, book.askedDay, book.toldWrongDay, book.wonderedDay) = ((int)h[1], (int)h[2], (float)h[3], h[4] != 0, (int)h[5], (int)h[6], (int)h[7], (int)h[8], (int)h[9]);
        if (head.Length == 1) return book;
        if (head.Length != 3 || Numbers(head[1], 6) is not { } e || Numbers(head[2], 5) is not { } d) return null;
        book.errand = new ShelfErrand { thing = (int)e[0], who = (int)e[1], day = (int)e[2], leaves = (float)e[3], lies = new Vector2((float)e[4], (float)e[5]) };
        book.held = new ShelfHeld { thing = (int)d[0], who = (int)d[1], from = d[2], to = d[3], worn = d[4] != 0 };
        for (int k = 1; k < parts.Length; k++)
        {
            int one = parts[k].IndexOf(' '), two = one < 0 ? -1 : parts[k].IndexOf(' ', one + 1);
            if (two < 0 || !TakenUpAt.Number(parts[k].Substring(0, one), out double thing) || !TakenUpAt.Number(parts[k].Substring(one + 1, two - one - 1), out double kind)) return null;
            book.rows.Add(new ShelfRow { thing = (int)thing, kind = (LooseKind)(int)kind, from = TakenUpAt.Read(parts[k].Substring(two + 1)) });
        }
        return book;
    }
}
