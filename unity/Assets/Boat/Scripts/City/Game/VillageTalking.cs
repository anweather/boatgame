using System.Collections.Generic;
using UnityEngine;

// One village's talk, as plain rules, the same for every village whose people have a Folk (#1567, #1724; LiveVillage): on the machine that decides, where each of its people stands and how they are goes into the round (TalkRound), what it answers is what is told, and the talks still open are kept to be told again to whoever joins late, and one shown that it did not open itself (the host's, who is gone) ends; on every machine what was told is shown (TalkShown). The book of what was said is handed in and is one for the whole crew, whichever village they are in. From the other village's beach the great storm over home is seen to come, by its long swell, and seen to have gone over, and nothing is known of it before. Nothing here is shared between two villages but that book.
public sealed class VillageTalking
{
    public const float HandUp = 1.02f, HandAhead = 0.3f, LongestLate = 30f;

    public readonly LiveVillage alive;
    public readonly TalkShown shown;
    public readonly TalkRound round;
    readonly SpokenBook book;
    readonly TalkStand[] stands;
    readonly Dictionary<int, TalkSent> open = new();

    public VillageTalking(LiveVillage alive, PersonActing acting, SpokenBook book, System.Func<int, Ask> asked = null)
    {
        this.alive = alive;
        this.book = book;
        shown = new TalkShown(alive, acting) { Asked = asked };
        round = new TalkRound(alive.Folk) { book = book, asked = asked, saysHowTimePasses = SaysHow };
        stands = new TalkStand[alive.life.people.Count];
    }

    bool SaysHow => FirstHour.On && alive.Number == LiveVillage.HomeNumber && !WhoseEvening.UnderWay;

    public IReadOnlyCollection<TalkSent> Open => open.Values;

    public IReadOnlyList<TalkStand> Stands => stands;

    public bool Hears(int player, Vector2 at) => (at - alive.middle).magnitude <= alive.TalksWithin || TalksWith(player) >= 0;

    public int TalksWith(int player)
    {
        for (int i = 0; i < stands.Length; i++)
            if (shown.Talks(i) && shown.TalksTo(i) == player) return i;
        return -1;
    }

    public void Sees(CrewSeen crew, double now)
    {
        round.saysHowTimePasses = SaysHow;
        if (alive.Number == LiveVillage.NearNumber) crew.landedNear = crew.anyHome;
        CrewWatched.Step(book, crew, round.WhenAt(now).evening, alive.Folk.town.cast);
    }

    public void ComesTo(int person, string deed, double now)
    {
        if (person >= 0 && person < alive.Folk.people.Count) book.Done(OwnWords.DeedAt(alive.Folk.people[person], deed), round.WhenAt(now).evening);
    }

    public void SeesTheStormOverHome(PaceSettings pace, double now)
    {
        string seen = RuiningStorm.StageAt(pace, now) switch
        {
            RuinStage.Signs when RuiningStorm.SignAt(RuinSign.Swell, pace, now) > 0.5f => CrewWatched.Swell,
            RuinStage.Past => CrewWatched.Ruin,
            _ => null,
        };
        if (seen != null) book.DoneFirst(CrewWatched.At(alive.Folk.town.cast, seen), round.WhenAt(now).evening);
    }

    readonly Dictionary<int, (DayPart part, int day, string reason)> reasons = new();

    string ReasonOf(int i, Person p, DayPart part)
    {
        if (reasons.TryGetValue(i, out var known) && ReferenceEquals(known.part, part) && known.day == alive.day) return known.reason;
        string reason = alive.Folk.ReasonOf(p, part, alive.day);
        reasons[i] = (part, alive.day, reason);
        return reason;
    }

    static int PartAt(List<DayPart> parts, float hour)
    {
        for (int k = 0; k < parts.Count; k++)
            if (hour >= parts[k].from && hour < parts[k].to) return k;
        return -1;
    }

    public List<TalkSent> Decide(double now, float t, IReadOnlyList<Hearer> hearers)
    {
        float hour = alive.HourAt(t);
        bool wet = round.sign is TalkSign.Rain or TalkSign.Storm || alive.WetAt(hour);
        for (int i = 0; i < stands.Length; i++)
        {
            var n = PassengersKept.Now.Elsewhere(alive, i) ? default : shown.Now(i, t, null);
            var p = alive.Folk.people[i];
            var parts = alive.Folk.Day(p, alive.day).parts;
            int part = PartAt(parts, hour);
            stands[i] = new TalkStand { at = new Vector2(n.at.x, n.at.z), mood = TalkShown.MoodOf(n, p.age == AgeBand.Child, wet), part = part, handsBusy = TalkShown.HandsBusy(n), byFire = n.stay is { Walks: false } && n.stay.post.circle == "fire", reason = part >= 0 && !wet && alive.SaysWhy ? ReasonOf(i, p, parts[part]) : null };
        }
        var sent = round.Step(now, stands, hearers);
        foreach (var s in sent)
        {
            if (s.kind == TalkSent.Opens) open[s.person] = s;
            if (s.kind == TalkSent.Ends) open.Remove(s.person);
        }
        return sent;
    }

    public void LetsGoOfTheUndecided(float t)
    {
        for (int i = 0; i < stands.Length; i++)
            if (shown.Talks(i) && !open.ContainsKey(i)) shown.Heard(new TalkSent(i, shown.TalksTo(i), TalkSent.Ends, TalkSent.AtOnce, false, 0.0), t);
    }

    public void DecidesNoMore(float t)
    {
        open.Clear();
        LetsGoOfTheUndecided(t);
    }

    public void Hear(TalkSent s, double now, float t) => shown.Heard(s, t - (float)System.Math.Max(0.0, System.Math.Min(now - s.at, LongestLate)), round.settings);

    public Vector3? HandOf(int person, float t)
    {
        if (person < 0 || person >= stands.Length) return null;
        var n = shown.Now(person, t, null);
        if (!n.seen || TalkShown.MoodOf(n, false, false) is TalkMood.Asleep or TalkMood.Away) return null;
        return n.at + Vector3.up * HandUp + Quaternion.Euler(0f, n.turn, 0f) * Vector3.forward * HandAhead;
    }
}
