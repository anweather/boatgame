using System.Collections.Generic;
using UnityEngine;

// A kept town's talk as plain rules, on the machine that decides: where each of its people is now goes into the round (TalkRound), a stranger who comes to one of its edges has a hand held out to them before anything is said (Edge; once a day at each, let go after GivesUp seconds or when they walk off), and the greeting is said when they are near enough to take it or raise their own; what the crew did here goes into the book of what is spoken of. What it answers is told to every machine (TalkSent).
public sealed class TownTalking : IRemembersTime
{
    public const float HeldFrom = 4.6f, TakenWithin = 1.9f, LetGo = 7f, KeepersWithin = 8.5f;
    public const double GivesUp = 14.0;

    public readonly TownTold told;
    public readonly Folk folk;
    public const int BothHands = 90;

    public readonly TalkRound round;
    public readonly List<(Vector3 at, int player)> wanting = new();
    readonly SpokenBook book;
    readonly TalkStand[] stands;
    readonly Dictionary<int, TalkSent> open = new();
    readonly HashSet<(int edge, int player, int day)> met = new();
    (int who, int to, int edge, double since)? held;

    public TownTalking(TownTold told, Folk folk, SpokenBook book)
    {
        this.told = told;
        this.folk = folk;
        this.book = book;
        WentBack.Tells(this);
        round = new TalkRound(folk, told.settings) { book = book, meetsFirst = false, partAt = told.partAt };
        stands = new TalkStand[folk.people.Count];
        for (int i = 0; i < stands.Length; i++) stands[i].mood = TalkMood.Away;
    }

    public static Folk PeopleOf(TownTold told, Vector3 corner, IReadOnlyList<TownPerson>[] kept) => told == null ? null : new Folk(told.Town(corner, System.Linq.Enumerable.ToArray(System.Linq.Enumerable.SelectMany(kept, k => k))));

    public IReadOnlyCollection<TalkSent> Open => open.Values;

    public bool Opened(int person) => open.ContainsKey(person);

    public void ClockWentBack(double was, double now)
    {
        if (held is { } h) held = (h.who, h.to, h.edge, h.since - (was - now));
    }

    public (int who, int to)? Held => held is { } h ? (h.who, h.to) : null;

    public static bool Upright(PlacePose p) => p is PlacePose.Stand or PlacePose.Wave or PlacePose.Give or PlacePose.Reach or PlacePose.Work or PlacePose.HandOut;

    public static TalkMood MoodOf(TownStoodOne s, bool child) =>
        !s.here ? TalkMood.Away :
        s.pose == PlacePose.Sleep ? TalkMood.Asleep :
        child ? TalkMood.Child :
        s.pose is PlacePose.Carry or PlacePose.Sack ? TalkMood.Laden :
        s.pose is PlacePose.Work or PlacePose.Squat or PlacePose.Mend or PlacePose.Pole ? TalkMood.Working : TalkMood.Free;

    int Day(double now) => (int)told.settings.Day(now, World.Of(folk.town.centre));

    public void Did(string deed, double now)
    {
        if (deed != null) book.Done(deed, round.WhenAt(now).evening);
    }

    public List<TalkSent> Decide(double now, IReadOnlyList<TownStoodOne> people, IReadOnlyList<Hearer> hearers, TalkSign atSea, Vector3 corner)
    {
        for (int i = 0; i < stands.Length; i++)
        {
            var p = i < people.Count ? people[i] : default;
            stands[i] = new TalkStand { at = new Vector2(p.at.x, p.at.z), high = p.at.y, mood = MoodOf(p, folk.people[i].age == AgeBand.Child), part = -1 };
        }
        round.sign = told.weather(atSea);
        foreach (var h in hearers)
            if (told.lookoutDeed != null && TalkSettings.Apart(h.at, h.high, Level(told.lookout + corner), told.lookout.y + corner.y) < told.lookoutWithin) Did(told.lookoutDeed, now);
        var sent = new List<TalkSent>();
        Hands(now, people, hearers, corner, sent);
        sent.AddRange(round.Step(now, stands, hearers));
        foreach (var s in sent)
        {
            if (s.kind == TalkSent.Opens) open[s.person] = s;
            if (s.kind == TalkSent.Ends) open.Remove(s.person);
        }
        return sent;
    }

    static Vector2 Level(Vector3 v) => new(v.x, v.z);

    void Hands(double now, IReadOnlyList<TownStoodOne> people, IReadOnlyList<Hearer> hearers, Vector3 corner, List<TalkSent> sent)
    {
        if (held is { } h)
        {
            StillHeld(h, now, people, hearers, sent);
            return;
        }
        foreach (var w in wanting)
        {
            int who = NearestTo(w.at + corner, people);
            if (who < 0) continue;
            held = (who, w.player, -BothHands, now);
            sent.Add(new TalkSent(who, w.player, TalkSent.HandOut, BothHands, false, now));
            return;
        }
        foreach (var one in hearers)
            for (int e = 0; e < told.edges.Length; e++)
            {
                int who = KeeperOf(e, one, now, people, corner);
                if (who < 0) continue;
                held = (who, one.id, e, now);
                sent.Add(new TalkSent(who, one.id, TalkSent.HandOut, e, false, now));
                return;
            }
    }

    int KeeperOf(int edge, Hearer one, double now, IReadOnlyList<TownStoodOne> people, Vector3 corner)
    {
        var at = told.edges[edge].at + corner;
        if (TalkSettings.Apart(one.at, one.high, Level(at), at.y) > HeldFrom || met.Contains((edge, one.id, Day(now)))) return -1;
        foreach (int who in told.edges[edge].who)
            if (Free(who, people, at)) return who;
        return told.edges[edge].who.Length > 0 ? -1 : NearestTo(at, people);
    }

    int NearestTo(Vector3 edge, IReadOnlyList<TownStoodOne> people)
    {
        int best = -1;
        float least = KeepersWithin;
        for (int i = 0; i < people.Count; i++)
        {
            if (!people[i].here || folk.people[i].age == AgeBand.Child || !Free(i, people, edge)) continue;
            float far = TalkSettings.Apart(Level(people[i].at), people[i].at.y, Level(edge), edge.y);
            if (far < least) (least, best) = (far, i);
        }
        return best;
    }

    void StillHeld((int who, int to, int edge, double since) h, double now, IReadOnlyList<TownStoodOne> people, IReadOnlyList<Hearer> hearers, List<TalkSent> sent)
    {
        if (h.edge == -BothHands)
        {
            if (wanting.Exists(w => w.player == h.to) && people[h.who].here && round.talkers[h.who].talkingTo < 0) return;
            sent.Add(new TalkSent(h.who, h.to, TalkSent.HandBack, -1, false, now));
            held = null;
            return;
        }
        Hearer to = null;
        foreach (var one in hearers)
            if (one.id == h.to) to = one;
        float far = to == null || !people[h.who].here ? float.PositiveInfinity : TalkSettings.Apart(to.at, to.high, Level(people[h.who].at), people[h.who].at.y);
        bool taken = far <= TakenWithin || far <= told.settings.waveMetres && (to.waving || to.handOut);
        if (!taken && far <= LetGo && now - h.since < GivesUp && round.talkers[h.who].talkingTo < 0) return;
        met.Add((h.edge, h.to, Day(now)));
        sent.Add(new TalkSent(h.who, h.to, TalkSent.HandBack, -1, false, now));
        if (taken && round.talkers[h.who].talkingTo < 0) round.MeetsAStranger(h.who, h.to, now);
        held = null;
    }

    bool Free(int who, IReadOnlyList<TownStoodOne> people, Vector3 edge) =>
        who < people.Count && people[who].here && (Upright(people[who].pose) || people[who].walks && people[who].pose == PlacePose.Walk) && round.talkers[who].talkingTo < 0 &&
        TalkSettings.Apart(Level(people[who].at), people[who].at.y, Level(edge), edge.y) < KeepersWithin;
}
