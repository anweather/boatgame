using UnityEngine;

// One thing told of a talk as a few numbers (#1567, TalkRound), from which any machine makes the same line (Said): who, to whom, what kind of line and what it is about; or that a talk opens or ends, that somebody stirs in their sleep, that a hand is held out to a stranger or taken back.
public readonly struct TalkSent
{
    public const int Opens = 100, Ends = 101, Stirs = 102, HandOut = 103, HandBack = 104, AtOnce = 1;

    public readonly int person, to, kind, about;
    public readonly bool read;
    public readonly double at;

    public TalkSent(int person, int to, int kind, int about, bool read, double at)
    {
        this.person = person;
        this.to = to;
        this.kind = kind;
        this.about = about;
        this.read = read;
        this.at = at;
    }

    public bool IsLine => kind < Opens;

    public static TalkSent Line(TalkSaid said, int about, double at) => new(said.line.who.index, said.to, (int)said.line.kind, about, said.words.Count > 0, at);

    public TalkLine Said(Folk folk, Vector2 from, TalkSettings s, System.Func<int, Ask> asked = null)
    {
        if (!IsLine || person < 0 || person >= folk.people.Count) return null;
        var p = folk.people[person];
        var town = p.town;
        switch ((TalkKind)kind)
        {
            case TalkKind.Greeting: return Speech.Greeting(p, at, s);
            case TalkKind.Nod: return Speech.Nod(p, at, s);
            case TalkKind.LeaveTaking: return Speech.LeaveTaking(p, at, s);
            case TalkKind.Yes: return Speech.Yes(p, at, s);
            case TalkKind.No: return Speech.No(p, at, s);
            case TalkKind.Thanks: return Speech.Thanks(p, at, s);
            case TalkKind.WhereILive: return Speech.WhereILive(p, at, s);
            case TalkKind.Weather: return Speech.Weather(p, (TalkSign)about, at, s);
            case TalkKind.Way: return about >= 0 && about < town.spots.Count ? Speech.Way(p, folk.routes.graph, from, town.spots[about], at, s) : Speech.Unknown(p, at, s);
            case TalkKind.WayFar: return about >= 0 && about < town.neighbours.Count ? Speech.WayFar(p, town.neighbours[about], at, s) : Speech.Unknown(p, at, s);
            case TalkKind.Unknown: return Speech.Unknown(p, at, s);
            case TalkKind.Ask: return asked?.Invoke(person) is { } ask ? Speech.Ask(p, ask, at, s) : null;
            case TalkKind.Taken: return Speech.Taken(p, at, s);
            case TalkKind.Refused: return Speech.Refused(p, at, s);
            case TalkKind.Done: return Speech.Paid(p, at, s);
            case TalkKind.Own: return Speech.Own(p, about, at, s);
            case TalkKind.Shore: return KnownHere.Numbered?.Invoke(about) is { } told ? Speech.Shore(p, told, at, s) : Speech.Unknown(p, at, s);
            case TalkKind.Echo: return Speech.Echo(p, at, s);
            case TalkKind.Whose: return KnownHere.Own(World.Of(town.centre)) is { } whose ? Speech.Whose(p, whose, at, s) : null;
            case TalkKind.First: return Speech.First(p, about, at, s);
            case TalkKind.Cloth: return Speech.Cloth(p, about, at, s);
            case TalkKind.Why: return Speech.Why(p, about, at, s);
            case TalkKind.Reason:
                int day = (int)s.Day(at, World.Of(town.centre));
                var parts = folk.Day(p, day).parts;
                return about >= 0 && about < parts.Count ? Speech.Reason(p, folk.ReasonOf(p, parts[about], day), at, s) : null;
            default: return null;
        }
    }
}
