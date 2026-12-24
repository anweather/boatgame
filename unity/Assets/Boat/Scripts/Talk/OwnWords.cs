using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

// Which of somebody's own lines they say now (#1567), by plain rules and never a roll: only a line that fits the hour, the weather and what the crew has done; none twice in an evening; first something about what the crew did lately (one such line an evening from each, but a parcel of theirs always and before the rest), then the weather if it is any but fair, then the line longest unsaid, the few everybody knows coming round sooner; something said only once, only by somebody talked to on three days, and one such in a whole place an evening. One of home's or of the first landfall's own people has lines of their own, one of a city's who stand by name (PeopleLines.AlsoTheirCitys) has theirs and their city's, a line of the city's said by whoever comes to it first; everybody else has their city's. After the great storm over home nobody of home says anything but what they have to say of it (Hushed). A line that fits nothing is not said, and then nothing is.
public static class OwnWords
{
    public const int FreshEvenings = 3, KnownAfterDays = 3, OftenSooner = 6;
    public const float OnceShare = 0.4f;
    const int Salt = 5210;

    static readonly ConcurrentDictionary<string[], SpokenLine[]> read = new();
    static readonly SpokenLine[] none = { };

    public static SpokenLine[] Read(string[] texts) => texts == null ? none : read.GetOrAdd(texts, t => t.Select((x, i) => SpokenLine.Read(x, i)).ToArray());

    static readonly ConcurrentDictionary<string[], SpokenLine[]> joined = new();

    public static bool HasTheirOwn(Person p) => p.town.cast != null && PeopleLines.Of(p.town.cast, p.index) != null;

    public static SpokenLine[] Of(Person p)
    {
        if (!HasTheirOwn(p)) return Read(p.CityVoice?.says);
        var own = PeopleLines.Of(p.town.cast, p.index);
        return PeopleLines.AlsoTheirCitys(p.town.cast) && p.CityVoice?.says is { } citys ? joined.GetOrAdd(own, o => Read(o.Concat(citys).ToArray())) : Read(own);
    }

    static bool IsTheirOwn(Person p, SpokenLine line) => HasTheirOwn(p) && line.index < PeopleLines.Of(p.town.cast, p.index).Length;

    public static string KeyOf(Person p) => (p.town.cast ?? p.town.voice + "@" + p.town.place) + "/" + p.index;

    public static string KeyOf(Person p, SpokenLine line) => (IsTheirOwn(p, line) ? KeyOf(p) : p.town.voice) + "#" + StableOf(line.words);

    static string StableOf(string words)
    {
        ulong h = 14695981039346656037UL;
        foreach (char c in words) h = unchecked((h ^ c) * 1099511628211UL);
        return h.ToString("x16");
    }

    static bool Speaks(SpokenLine l, Person p) => l.SaidBy(p.age, p.job, IsTheirOwn(p, l));

    public static string[] Hellos(Person p) => TheirsFirst(p, l => l.hello);

    public static string[] Byes(Person p) => TheirsFirst(p, l => l.bye);

    public static SpokenLine Stranger(Person p, SpokenWhen now, SpokenBook book)
    {
        var may = Of(p).Where(l => l.stranger && Speaks(l, p) && book.LastSaid(KeyOf(p, l)) != now.evening).ToList();
        return may.Count > 0 ? First(may, p, now, book) : null;
    }

    static string[] TheirsFirst(Person p, System.Func<SpokenLine, bool> which)
    {
        var all = Of(p).Where(l => which(l) && Speaks(l, p)).ToList();
        if (all.Exists(l => IsTheirOwn(p, l))) all.RemoveAll(l => !IsTheirOwn(p, l));
        return all.Select(l => l.words).ToArray();
    }

    public static SpokenLine First(Person p, CrewLacks lacks) => lacks == CrewLacks.Nothing || p.age == AgeBand.Child ? null : System.Array.Find(Of(p), l => l.first == lacks);

    public static bool May(SpokenLine l, Person p, SpokenWhen now, SpokenBook book)
    {
        if (l.hello || l.bye || l.stranger || l.OfAJob || l.first != CrewLacks.Nothing || !Speaks(l, p) || !l.Fits(now)) return false;
        int last = book.LastSaid(KeyOf(p, l));
        if (last == now.evening || l.once && last != SpokenBook.Never) return false;
        foreach (var d in l.done)
            if (!book.Has(DeedAt(p, d)) || !l.since && book.Since(DeedAt(p, d), now.evening) > FreshEvenings) return false;
        foreach (var d in l.never)
            if (book.Has(DeedAt(p, d))) return false;
        if (l.done.Count > 0) return l.since || last < DoneOn(l, p, book);
        return true;
    }

    public static string DeedAt(Person p, string deed) => IsOfOne(deed) ? deed + "/" + KeyOf(p) : CrewWatched.At(p.town.cast, deed);

    static bool IsOfOne(string deed) => System.Array.IndexOf(CrewWatched.OfOne, deed) >= 0;

    static int DoneOn(SpokenLine l, Person p, SpokenBook book) => l.done.Max(d => book.DoneOn(DeedAt(p, d)));

    static string OnceOf(Person p) => "once/" + (p.town.cast ?? p.town.voice);

    static string DeedOf(Person p) => "deed/" + KeyOf(p);

    static bool Opens(Person p, SpokenWhen now, SpokenBook book) =>
        book.DaysTalked(KeyOf(p)) >= KnownAfterDays && book.LastSaid(OnceOf(p)) != now.evening && Seeded.Unit(p.town.seed, p.town.place * 131 + p.index, Salt, now.evening) < OnceShare;

    public static bool Hushed(Person p, SpokenBook book) => p.town.cast == PeopleLines.Home && book != null && book.Has(DeedAt(p, CrewWatched.Ruin));

    public static SpokenLine Pick(Person p, SpokenWhen now, SpokenBook book)
    {
        var may = Of(p).Where(l => May(l, p, now, book)).ToList();
        if (Hushed(p, book)) may.RemoveAll(l => !l.done.Contains(CrewWatched.Ruin));
        else if (book.Has(DeedAt(p, CrewWatched.Swell)) && may.Exists(l => l.done.Contains(CrewWatched.Swell))) may.RemoveAll(l => !l.done.Contains(CrewWatched.Swell));
        var done = may.Where(l => l.done.Count > 0).ToList();
        var parcel = done.Where(l => l.done.Exists(IsOfOne)).ToList();
        if (parcel.Count > 0) return First(parcel, p, now, book);
        if (done.Count > 0 && book.LastSaid(DeedOf(p)) != now.evening) return First(done, p, now, book);
        var rest = may.Where(l => l.done.Count == 0).ToList();
        if (Opens(p, now, book) && rest.Exists(l => l.once)) return First(rest.Where(l => l.once), p, now, book);
        rest.RemoveAll(l => l.once);
        if (now.sign != TalkSign.Fair || now.after)
        {
            var weather = rest.Where(l => l.after ? now.after : now.sign != TalkSign.Fair && l.signs.Count == 1).ToList();
            if (weather.Count > 0) return First(weather, p, now, book);
        }
        return rest.Count > 0 ? First(rest, p, now, book) : null;
    }

    static SpokenLine First(IEnumerable<SpokenLine> of, Person p, SpokenWhen now, SpokenBook book) =>
        of.OrderBy(l => l.done.Count > 0 ? -DoneOn(l, p, book) : 0)
            .ThenBy(l => Weight(l, p, book))
            .ThenBy(l => Seeded.Unit(p.town.seed, p.town.place * 131 + p.index, Salt + 1 + l.index, now.evening)).First();

    static int Weight(SpokenLine l, Person p, SpokenBook book)
    {
        int last = book.LastSaid(KeyOf(p, l));
        return last == SpokenBook.Never ? SpokenBook.Never : l.often ? last - OftenSooner : last;
    }

    public static void Said(Person p, SpokenLine l, SpokenWhen now, SpokenBook book)
    {
        book.Say(KeyOf(p, l), now.evening);
        if (l.once && l.done.Count == 0) book.Say(OnceOf(p), now.evening);
        if (l.done.Count > 0) book.Say(DeedOf(p), now.evening);
        foreach (var g in l.gives) book.DoneFirst(g, now.evening);
    }

    public static string Words(Person p, SpokenLine l)
    {
        var slots = new Dictionary<string, string>();
        var names = p.town.calls;
        if (names != null)
            for (int k = 0; k < names.Length; k++) slots[k.ToString()] = names[k];
        return TalkWords.Fill(l.words, slots, false);
    }
}
