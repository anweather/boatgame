using System;
using System.Globalization;
using System.Text;

// The crew's book of the three far towns (CityBook) as one text, a line a fact, for the save and for a friend's machine alike; a torn text leaves the book empty and says so.
public static class CityBookText
{
    public enum ReadAs { Read, Empty, Newer, WillNotRead }

    public const string Head = "towns";
    public const int Version = 2, WithoutDays = 1;

    static string N(double n) => n.ToString("0.###", CultureInfo.InvariantCulture);

    static string Row(params object[] words) => string.Join(" ", Array.ConvertAll(words, w => Convert.ToString(w, CultureInfo.InvariantCulture)));

    public static string Of(CityBook book, bool days = false)
    {
        var sb = new StringBuilder(Row(Head, days && book.days.Count > 0 ? Version : WithoutDays)).Append('\n');
        void Line(params object[] words) => sb.Append(Row(words)).Append('\n');
        for (int k = 0; k < CityBook.Towns; k++)
        {
            var t = book.Of((FarTown)k);
            if (t.visits == 0) continue;
            Line("came", k, t.visits, N(t.first), N(t.last), N(t.awayDays), t.spoken);
            foreach (var l in t.laid) Line("laid", k, (int)l.Key, l.Value.count, l.Value.onRack, N(l.Value.first), N(l.Value.last), l.Value.by);
            foreach (var g in t.given) Line("gave", k, (int)g.Key, g.Value);
            foreach (string d in t.deeds) Line("did", k, d);
            foreach (string s in t.said) Line("said", k, s);
        }
        if (book.shown is { } w) Line("shown", w.key, N(w.x), N(w.z), w.own ? 1 : 0, N(w.day), w.reached ? 1 : 0);
        if (days)
            foreach (var d in book.days) Line("day", d.Key, d.Value);
        return sb.ToString();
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

    public static ReadAs Into(CityBook book, string text)
    {
        book.Clear();
        if (string.IsNullOrEmpty(text)) return ReadAs.Empty;
        try
        {
            var lines = text.Split('\n');
            var head = lines[0].Split(' ');
            if (head.Length != 2 || head[0] != Head) return ReadAs.WillNotRead;
            if (I(head[1]) > Version) return ReadAs.Newer;
            for (int k = 1; k < lines.Length; k++)
                if (lines[k].Length > 0) Line(book, lines[k].Split(' '));
        }
        catch (Exception)
        {
            book.Clear();
            return ReadAs.WillNotRead;
        }
        return ReadAs.Read;
    }

    static void Line(CityBook book, string[] w)
    {
        if (w[0] == "shown")
        {
            book.shown = new ShownWreck { key = long.Parse(w[1], CultureInfo.InvariantCulture), x = (float)D(w[2]), z = (float)D(w[3]), own = w[4] == "1", day = D(w[5]), reached = w[6] == "1" };
            return;
        }
        if (w[0] == "day")
        {
            book.Keeps(w[1], string.Join(" ", w, 2, w.Length - 2));
            return;
        }
        var t = book.Of(Known<FarTown>(w[1]));
        switch (w[0])
        {
            case "came":
                t.visits = I(w[2]);
                t.first = D(w[3]);
                t.last = D(w[4]);
                t.awayDays = D(w[5]);
                t.spoken = I(w[6]);
                break;
            case "laid": t.laid[Known<Brought>(w[2])] = new CityBook.Laid { count = I(w[3]), onRack = I(w[4]), first = D(w[5]), last = D(w[6]), by = w[7] }; break;
            case "gave": t.given[Known<TownGift>(w[2])] = I(w[3]); break;
            case "did": t.deeds.Add(w[2]); break;
            case "said": t.said.Add(w[2]); break;
            default: throw new FormatException(w[0]);
        }
    }
}
