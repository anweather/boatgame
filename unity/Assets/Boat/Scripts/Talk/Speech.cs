using System.Collections.Generic;
using UnityEngine;

// What a person says (D50): each kind of line made from a small grammar the person's city's voice fills (its greeting, leave-taking, yes, no and thanks; where they live; the way to a place by the town's streets and landmarks, or to another island by the sun; the weather's sign they see; what they need, an ask from the board said aloud, taken, refused and paid; what they heard of another place; why they are about, said in passing, K31's reason). At most two short sentences, never a word of the interface. Which of a voice's frames is said comes from Seeded with the person, the kind and the moment (TalkSettings.momentSeconds), so the same person in the same moment says the same line, and variety comes from the person, the hour and what they know.
public enum TalkKind
{
    Greeting,
    Nod,
    LeaveTaking,
    Yes,
    No,
    Thanks,
    WhereILive,
    Way,
    WayFar,
    Unknown,
    Weather,
    Ask,
    Taken,
    Refused,
    Done,
    Heard,
    Reason,
    Own,
    First,
    Shore,
    Echo,
    Whose,
    Cloth,
    Why,
    Sent,
    Answered,
    Wonders,
    Settles,
    Knows,
    AsksOfTheWall,
    WrongOfTheWall,
    WondersAtTheWall,
}

public enum TalkSign
{
    Fair,
    WindRising,
    Storm,
    Fog,
    Calm,
    Rain,
}

public sealed class TalkLine
{
    public TalkKind kind;
    public Person who;
    public string words = "", gesture;
    public long moment;
    public TalkRoute route;
    public SpokenAsk ask;
    public int about = -1;

    public int Sentences => TalkWords.Sentences(words);

    public override string ToString() => (words.Length > 0 ? words : "") + (gesture != null ? (words.Length > 0 ? " " : "") + "(" + gesture + ")" : "");
}

public static class Speech
{
    public static readonly TalkKind[] Every = (TalkKind[])System.Enum.GetValues(typeof(TalkKind));

    public static bool Danger(TalkSign sign) => sign == TalkSign.WindRising || sign == TalkSign.Storm || sign == TalkSign.Fog;

    public static string Key(TalkSign sign) => sign switch
    {
        TalkSign.Fair => "fair",
        TalkSign.WindRising => "windRising",
        TalkSign.Storm => "storm",
        TalkSign.Fog => "fog",
        TalkSign.Calm => "calm",
        _ => "rain",
    };

    public static int Pick(Person p, TalkKind kind, long moment, int count, int salt = 0)
    {
        if (count <= 1) return 0;
        float u = Seeded.Unit(p.town.seed, p.town.place * 131 + p.index, (int)kind * 64 + salt, (int)(moment % 1000003));
        return System.Math.Min(count - 1, (int)(u * count));
    }

    static TalkLine Make(Person p, TalkKind kind, long moment, string[] frames, Dictionary<string, string> slots, int salt = 0)
    {
        var line = new TalkLine { kind = kind, who = p, moment = moment };
        if (frames == null || frames.Length == 0) return line;
        string f = frames[Pick(p, kind, moment, frames.Length, salt)];
        if (TalkWords.Gesture(f) && slots == null) line.gesture = f;
        else line.words = TalkWords.Fill(f, slots);
        return line;
    }

    static Dictionary<string, string> Slots(params string[] kv)
    {
        var d = new Dictionary<string, string>();
        for (int k = 0; k + 1 < kv.Length; k += 2) d[kv[k]] = kv[k + 1];
        return d;
    }

    public static TalkLine Greeting(Person p, double now, TalkSettings s) => Make(p, TalkKind.Greeting, s.Moment(now), With(OwnWords.Hellos(p), p, p.CityVoice.greetings), null);

    static string[] With(string[] own, Person p, string[] theirs)
    {
        if (own.Length == 0) return theirs;
        if (OwnWords.HasTheirOwn(p)) return own;
        var all = new List<string>(theirs);
        all.AddRange(own);
        return all.ToArray();
    }

    public static TalkLine Own(Person p, int index, double now, TalkSettings s)
    {
        var lines = OwnWords.Of(p);
        return new TalkLine { kind = TalkKind.Own, who = p, moment = s.Moment(now), about = index, words = index >= 0 && index < lines.Length ? OwnWords.Words(p, lines[index]) : "" };
    }

    public static TalkLine First(Person p, int index, double now, TalkSettings s)
    {
        var line = Own(p, index, now, s);
        line.kind = TalkKind.First;
        return line;
    }

    public static TalkLine Paid(Person p, double now, TalkSettings s)
    {
        var lines = OwnWords.Of(p);
        int own = System.Array.FindIndex(lines, l => l.paid);
        if (own < 0) return Thanks(p, now, s);
        return new TalkLine { kind = TalkKind.Done, who = p, moment = s.Moment(now), about = own, words = OwnWords.Words(p, lines[own]) };
    }

    public static TalkLine Nod(Person p, double now, TalkSettings s) => new TalkLine { kind = TalkKind.Nod, who = p, moment = s.Moment(now), gesture = p.CityVoice.nod };

    public static TalkLine LeaveTaking(Person p, double now, TalkSettings s) => Make(p, TalkKind.LeaveTaking, s.Moment(now), With(OwnWords.Byes(p), p, p.CityVoice.leaveTakings), null);

    public static TalkLine Yes(Person p, double now, TalkSettings s) => Make(p, TalkKind.Yes, s.Moment(now), p.CityVoice.yes, null);

    public static TalkLine No(Person p, double now, TalkSettings s) => Make(p, TalkKind.No, s.Moment(now), p.CityVoice.no, null);

    public static TalkLine Thanks(Person p, double now, TalkSettings s) => Make(p, TalkKind.Thanks, s.Moment(now), p.CityVoice.thanks, null);

    public static TalkLine WhereILive(Person p, double now, TalkSettings s)
    {
        var at = p.home != null ? p.home.at : p.work != null ? p.work.at : Vector2.zero;
        string quarter = p.home?.quarter ?? p.town.QuarterAt(at);
        string street = p.home?.street ?? p.town.NearestStreet(at)?.TalkSaid ?? p.town.name;
        var near = p.town.NearestSpot(at);
        return Make(p, TalkKind.WhereILive, s.Moment(now), p.CityVoice.whereILive, Slots("quarter", quarter, "street", street, "near", near != null ? near.TalkSaid(p.CityVoice) : p.town.name, "city", p.town.name));
    }

    public static TalkLine Weather(Person p, TalkSign sign, double now, TalkSettings s)
    {
        p.CityVoice.weather.TryGetValue(Key(sign), out var frames);
        return Make(p, TalkKind.Weather, s.Moment(now), frames, Slots("city", p.town.name));
    }

    public static TalkLine Heard(Person p, TalkNews news, double now, TalkSettings s)
    {
        p.CityVoice.heard.TryGetValue(news.kind == NewsKind.Short ? "short" : "plenty", out var frames);
        return Make(p, TalkKind.Heard, s.Moment(now), frames, Slots("good", news.good, "place", p.town.NameOf(news.place)));
    }

    public static TalkLine Reason(Person p, string words, double now, TalkSettings s) => new TalkLine { kind = TalkKind.Reason, who = p, moment = s.Moment(now), words = words ?? "" };

    public static TalkLine Shore(Person p, ShoreTold told, double now, TalkSettings s) => new TalkLine { kind = TalkKind.Shore, who = p, moment = s.Moment(now), about = told.number, words = KnownHere.Words(p.town.voice, told) };

    public static TalkLine Sent(Person p, int place, double now, TalkSettings s) => OfASentAsk(p, TalkKind.Sent, KnownHere.Board.Question, place, now, s);

    public static TalkLine Answered(Person p, int place, double now, TalkSettings s) => OfASentAsk(p, TalkKind.Answered, KnownHere.Board.Answer, place, now, s);

    public static TalkLine Wonders(Person p, int number, double now, TalkSettings s) => OfASentAsk(p, TalkKind.Wonders, KnownHere.Two.Question, number, now, s);

    public static TalkLine Settles(Person p, int number, double now, TalkSettings s) => OfASentAsk(p, TalkKind.Settles, KnownHere.Two.Answer, number, now, s);

    public static TalkLine Knows(Person p, int thing, double now, TalkSettings s) => OfASentAsk(p, TalkKind.Knows, KnownHere.Two.Found, thing, now, s);

    public static TalkLine OfTheWall(Person p, TalkKind kind, int about, double now, TalkSettings s) =>
        OfASentAsk(p, kind, kind switch { TalkKind.AsksOfTheWall => KnownHere.Wall.Question, TalkKind.WrongOfTheWall => KnownHere.Wall.Mistaken, _ => KnownHere.Wall.Lacking }, about, now, s);

    static TalkLine OfASentAsk(Person p, TalkKind kind, System.Func<int, string> words, int place, double now, TalkSettings s) => words?.Invoke(place) is { } said ? new TalkLine { kind = kind, who = p, moment = s.Moment(now), about = place, words = said } : null;

    public static TalkLine Echo(Person p, double now, TalkSettings s) => new TalkLine { kind = TalkKind.Echo, who = p, moment = s.Moment(now), words = TaleWords.Echo(p.town.voice) };

    public static TalkLine Whose(Person p, string words, double now, TalkSettings s) => new TalkLine { kind = TalkKind.Whose, who = p, moment = s.Moment(now), words = words };

    public static TalkLine Cloth(Person p, int gift, double now, TalkSettings s) => new TalkLine { kind = TalkKind.Cloth, who = p, moment = s.Moment(now), about = gift, words = ClothWords.Lies(p.town.voice) };

    public static TalkLine Why(Person p, int gift, double now, TalkSettings s) => new TalkLine { kind = TalkKind.Why, who = p, moment = s.Moment(now), about = gift, words = ClothWords.Why(gift) };

    public static TalkLine Unknown(Person p, double now, TalkSettings s) => Make(p, TalkKind.Unknown, s.Moment(now), p.CityVoice.unknown, null);

    public static string LegWords(CityVoice v, TalkLeg leg)
    {
        string toward = leg.toward > 0 ? v.toward["up"] : leg.toward < 0 ? v.toward["down"] : v.toward["along"];
        var slots = Slots("toward", toward, "street", leg.street.TalkSaid, "mark", leg.mark != null ? leg.mark.TalkSaid(v) : "");
        string f = leg.mark != null ? v.leg : v.legEnd;
        return TalkWords.Fill(f, slots, false).TrimEnd('.');
    }

    public static string SideWords(CityVoice v, TalkRoute r)
    {
        if (v.BySun) return (r.target - r.End).x >= 0f ? v.left : v.right;
        return r.Side < 0 ? v.left : v.right;
    }

    public static bool Landmark(TalkSpot sp) => sp.kind != TalkSpotKind.Works && sp.kind != TalkSpotKind.Store && sp.kind != TalkSpotKind.Quarter;

    public static TalkLine Way(Person p, StreetGraph graph, Vector2 from, TalkSpot to, double now, TalkSettings s)
    {
        var v = p.CityVoice;
        long m = s.Moment(now);
        var r = Directions.Way(p.town, graph, from, to.at, s);
        if (!r.found)
        {
            var u = Unknown(p, now, s);
            u.route = r;
            return u;
        }
        if (r.here)
        {
            var h = Make(p, TalkKind.Way, m, v.here, Slots("place", to.TalkSaid(v)));
            h.route = r;
            return h;
        }
        var said = new List<string>();
        for (int k = 0; k < r.legs.Count && k < s.mostLegs; k++) said.Add(LegWords(v, r.legs[k]));
        string legs = string.Join(v.then, said);
        string rest;
        if (r.legs.Count > s.mostLegs)
        {
            var last = r.legs[s.mostLegs - 1];
            var at = last.mark != null && Landmark(last.mark) ? last.mark : p.town.NearestSpot(last.To, float.PositiveInfinity, Landmark);
            rest = TalkWords.Fill(v.askAgain, Slots("mark", at != null ? at.TalkSaid(v) : p.town.name));
        }
        else rest = TalkWords.Fill(v.arrive[Pick(p, TalkKind.Way, m, v.arrive.Length)], Slots("side", SideWords(v, r)));
        return new TalkLine { kind = TalkKind.Way, who = p, moment = m, route = r, words = TalkWords.Capitalised(legs + ". " + rest) };
    }

    public static TalkLine WayFar(Person p, TalkNeighbour to, double now, TalkSettings s)
    {
        var past = Directions.Past(p.town, to, s);
        var slots = Slots("place", to.name, "bearing", Directions.Sun(to.Bearing), "past", past != null ? ", past " + past.name : "", "time", Directions.Sail(to.Km, s));
        return Make(p, TalkKind.WayFar, s.Moment(now), p.CityVoice.wayFar, slots);
    }

    public static TalkLine Ask(Person p, Ask ask, double now, TalkSettings s)
    {
        var spoken = SpokenAsk.Of(ask, p.town, now, s);
        var v = p.CityVoice;
        var slots = Slots("want", spoken.want, "by", spoken.By(v), "pays", spoken.pays, "token", v.token);
        var line = Make(p, TalkKind.Ask, s.Moment(now), v.ask, slots);
        line.ask = spoken;
        line.gesture = "holds out " + v.token;
        return line;
    }

    public static TalkLine Taken(Person p, double now, TalkSettings s) => Make(p, TalkKind.Taken, s.Moment(now), p.CityVoice.taken, null);

    public static TalkLine Refused(Person p, double now, TalkSettings s)
    {
        var line = Make(p, TalkKind.Refused, s.Moment(now), p.CityVoice.refused, null);
        line.gesture = "puts away " + p.CityVoice.token;
        return line;
    }

    public static TalkLine Done(Person p, Ask ask, double now, TalkSettings s, Reward paid = null)
    {
        var v = p.CityVoice;
        long m = s.Moment(now);
        string thanks = v.thanks[Pick(p, TalkKind.Thanks, m, v.thanks.Length)];
        string gesture = null;
        if (TalkWords.Gesture(thanks))
        {
            gesture = thanks;
            thanks = "";
        }
        var line = Make(p, TalkKind.Done, m, v.done, Slots("thanks", thanks, "pays", TalkWords.Reward(paid ?? ask.reward)));
        line.ask = SpokenAsk.Of(ask, p.town, now, s);
        line.gesture = gesture;
        return line;
    }
}
