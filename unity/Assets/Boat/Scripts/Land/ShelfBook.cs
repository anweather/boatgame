using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// What is known of the things on the crew's wall (-our-shelf, OurShelf): of each where it was first taken up, on which day of the world and by whom (TakenUpAt, which goes with the thing wherever it is carried and in its own line of a save), and of the wall itself since when something hangs there, whether the great storm has it down (down), whom of home it sends with which thing from where to where on this day (ShelfErrand: the crew's first thing hung up for them, one saved out of the wreck, one hung again at the new home), who has one in the hand and where it goes back to (ShelfHeld, ShelfReach), and what was asked of an evening and told wrong the day after. The machine that keeps the world writes it; its text is what is told and saved, so a friend, one who comes late and a save have the same wall. Every name of a player has no space in it here (Key).
public struct TakenUpAt
{
    public const string Sea = "sea", Home = "home", Nowhere = "-", OneOfHome = "one-of-home";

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

public enum ShelfJob { HangsTheFirst, SavesIt, HangsItAgain }

public struct ShelfErrand
{
    public int thing, who, day;
    public ShelfJob job;
    public float leaves;
    public Vector2 lies, to;
    public Vector3 goesAt;
    public Quaternion goesTurn;
}

public struct ShelfHeld
{
    public int thing, who;
    public double from, to;
    public bool worn, back;
    public Vector3 at, goesAt;
    public Quaternion turn, goesTurn;

    public bool At(double world) => thing > 0 && world >= from && world < to;
}

public sealed class ShelfBook
{
    public const int Version = 1;

    public readonly List<ShelfRow> rows = new();
    public int next = 1, brought, sinceDay = -1, asked, askedBy = -1, askedDay = -1, toldWrongDay = -1, wonderedDay = -1;
    public float sinceSeconds;
    public bool helped;
    public bool down;
    public readonly List<ShelfErrand> errands = new();
    public readonly List<ShelfHeld> held = new();

    public bool Any => sinceDay >= 0;

    public int Stamp
    {
        get
        {
            int stamp = (Any ? 1 : 0) + (down ? 2 : 0);
            foreach (var e in errands) stamp = unchecked(stamp * 31 + e.thing * 7 + e.day * 3 + (int)e.job + 5);
            return stamp;
        }
    }

    public ShelfHeld? HeldOf(int thing)
    {
        foreach (var h in held)
            if (h.thing == thing) return h;
        return null;
    }

    public ShelfHeld? HeldBy(int who, double world)
    {
        foreach (var h in held)
            if (h.who == who && h.At(world)) return h;
        return null;
    }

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
        if (next == 1 && !Any && errands.Count == 0 && !down) return "";
        var text = new StringBuilder(string.Join(" ", N(Version), N(next), N(sinceDay), N(sinceSeconds), helped ? "1" : "0", N(asked), N(askedBy), N(askedDay), N(toldWrongDay), N(wonderedDay), N(brought)));
        if (!whole) return text.ToString();
        text.Append(';').Append(down ? '1' : '0');
        foreach (var e in errands) text.Append(";e ").Append(string.Join(" ", N(e.thing), N(e.who), N(e.day), N((int)e.job), N(e.leaves), N(e.lies.x), N(e.lies.y), N(e.to.x), N(e.to.y), Said(e.goesAt), Said(e.goesTurn)));
        foreach (var h in held) text.Append(";h ").Append(string.Join(" ", N(h.thing), N(h.who), N(h.from), N(h.to), h.worn ? "1" : "0", Said(h.at), Said(h.turn), Said(h.goesAt), Said(h.goesTurn)));
        foreach (var r in rows) text.Append('|').Append(N(r.thing)).Append(' ').Append(N((int)r.kind)).Append(' ').Append(r.from.Text);
        return text.ToString();
    }

    static string Said(Vector3 v) => string.Join(" ", N(v.x), N(v.y), N(v.z));

    static string Said(Quaternion q) => string.Join(" ", q.x.ToString("0.#####", CultureInfo.InvariantCulture), q.y.ToString("0.#####", CultureInfo.InvariantCulture), q.z.ToString("0.#####", CultureInfo.InvariantCulture), q.w.ToString("0.#####", CultureInfo.InvariantCulture));

    static Vector3 PlaceIn(double[] n, int k) => new((float)n[k], (float)n[k + 1], (float)n[k + 2]);

    static Quaternion TurnIn(double[] n, int k) => Quaternion.Slerp(new Quaternion((float)n[k], (float)n[k + 1], (float)n[k + 2], (float)n[k + 3]), new Quaternion((float)n[k], (float)n[k + 1], (float)n[k + 2], (float)n[k + 3]), 0f);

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
        if ((Numbers(head[0], 11) ?? Numbers(head[0], 10)) is not { } h || h[0] != Version || h[1] < 1) return null;
        (book.next, book.sinceDay, book.sinceSeconds, book.helped, book.asked, book.askedBy, book.askedDay, book.toldWrongDay, book.wonderedDay) = ((int)h[1], (int)h[2], (float)h[3], h[4] != 0, (int)h[5], (int)h[6], (int)h[7], (int)h[8], (int)h[9]);
        book.brought = h.Length > 10 ? (int)h[10] : 0;
        if (head.Length == 1) return book;
        book.down = head[1] == "1";
        for (int k = 2; k < head.Length; k++)
        {
            if (head[k].Length < 3) return null;
            if (head[k][0] == 'e' && Numbers(head[k].Substring(2), 16) is { } e) book.errands.Add(new ShelfErrand { thing = (int)e[0], who = (int)e[1], day = (int)e[2], job = (ShelfJob)(int)e[3], leaves = (float)e[4], lies = new Vector2((float)e[5], (float)e[6]), to = new Vector2((float)e[7], (float)e[8]), goesAt = PlaceIn(e, 9), goesTurn = TurnIn(e, 12) });
            else if (head[k][0] == 'h' && Numbers(head[k].Substring(2), 19) is { } h_) book.held.Add(new ShelfHeld { thing = (int)h_[0], who = (int)h_[1], from = h_[2], to = h_[3], worn = h_[4] != 0, at = PlaceIn(h_, 5), turn = TurnIn(h_, 8), goesAt = PlaceIn(h_, 12), goesTurn = TurnIn(h_, 15) });
            else return null;
        }
        for (int k = 1; k < parts.Length; k++)
        {
            int one = parts[k].IndexOf(' '), two = one < 0 ? -1 : parts[k].IndexOf(' ', one + 1);
            if (two < 0 || !TakenUpAt.Number(parts[k].Substring(0, one), out double thing) || !TakenUpAt.Number(parts[k].Substring(one + 1, two - one - 1), out double kind)) return null;
            book.rows.Add(new ShelfRow { thing = (int)thing, kind = (LooseKind)(int)kind, from = TakenUpAt.Read(parts[k].Substring(two + 1)) });
        }
        return book;
    }
}
