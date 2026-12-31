using System.Collections.Generic;

// What home's people say to a crew of the crew's own wall (-our-shelf, KnownHere.Wall), with nobody else talking: of an evening one who sits by the fire asks once where a thing there is from, whoever of the crew did not carry it before the one who did, and answers nothing, for the answer is the crew's; the evening after they tell it, a little wrong, to the one beside them, near enough for the crew to hear; and now and then by day one who stands near the wall wonders at a kind of thing that is not there. What is asked is said by the keeper of the wall, and that it was said is told to it.
public sealed class ShelfTalk
{
    public const float NearTheWall = 9f;

    readonly Folk folk;
    readonly TalkSettings settings;
    readonly SaidOfTheBoard near;

    public ShelfTalk(Folk folk, TalkSettings settings, SaidOfTheBoard near) => (this.folk, this.settings, this.near) = (folk, settings, near);

    static CrewsWall Wall => KnownHere.Wall;

    public static int About(int number, bool carriedByThem) => number * 2 + (carriedByThem ? 1 : 0);

    public bool Says(double now, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, SpokenWhen when, ref double lastCall, List<TalkSent> sent)
    {
        if (Wall.Asks == null || folk.town.voice != TaleWords.Home || now - lastCall < settings.callGapSeconds) return false;
        var place = World.Of(folk.town.centre);
        float hour = settings.HourAt(now, place);
        int day = (int)settings.Day(now, place);
        bool evening = hour >= TalkRound.OverhearsFrom && hour <= TalkRound.OverhearsTo;
        if (!(evening ? TellsWrong(now, day, stands, hearers, sent) || Asks(now, day, stands, hearers, sent) : Wonders(now, day, hour, stands, hearers, sent))) return false;
        lastCall = now;
        return true;
    }

    int Sitting(IReadOnlyList<TalkStand> stands, Hearer h, int but)
    {
        int says = -1;
        float least = TalkRound.OverhearsWithin;
        for (int i = 0; i < stands.Count; i++)
        {
            if (i == but || !TalkRound.Sits(stands[i]) || folk.people[i].age == AgeBand.Child) continue;
            float far = TalkSettings.Apart(stands[i].at, stands[i].high, h.at, h.high);
            if (far < least) (least, says) = (far, i);
        }
        return says;
    }

    bool Asks(double now, int day, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, List<TalkSent> sent)
    {
        int number = Wall.Asks(day);
        if (number <= 0) return false;
        Hearer to = null;
        int says = -1;
        bool theirs = false;
        for (int nth = 0; nth < hearers.Count; nth++)
        {
            var h = hearers[nth];
            int who = Sitting(stands, h, -1);
            if (who < 0) continue;
            bool carried = Wall.CarriedBy != null && Wall.CarriedBy(h.id, number);
            if (to != null && (!theirs || carried)) continue;
            (to, says, theirs) = (h, who, carried);
        }
        if (to == null) return false;
        sent.Add(new TalkSent(says, to.id, (int)TalkKind.AsksOfTheWall, About(number, theirs), true, now));
        Wall.Asked?.Invoke(number, says, day);
        return true;
    }

    bool TellsWrong(double now, int day, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, List<TalkSent> sent)
    {
        if (Wall.Wrong?.Invoke(day) is not { number: > 0 } told) return false;
        int says = told.who >= 0 && told.who < stands.Count && TalkRound.Sits(stands[told.who]) && stands[told.who].Nearest(hearers) < TalkRound.OverhearsWithin ? told.who : -1;
        for (int k = 0; says < 0 && k < hearers.Count; k++) says = Sitting(stands, hearers[k], -1);
        if (says < 0 || near.Beside(says, stands, TalkRound.SitsBeside) is not (>= 0 and var beside)) return false;
        sent.Add(new TalkSent(says, KnownHere.Neighbour + beside, (int)TalkKind.WrongOfTheWall, told.number, true, now));
        Wall.ToldWrong?.Invoke(day);
        return true;
    }

    bool Wonders(double now, int day, float hour, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, List<TalkSent> sent)
    {
        if (Wall.At == null || Wall.Lacks?.Invoke(day, hour) is not (>= 0 and var lacks)) return false;
        var wall = Wall.At();
        for (int nth = 0; nth < hearers.Count; nth++)
        {
            var h = hearers[nth];
            if ((h.at - wall).magnitude > NearTheWall || near.GrownNearest(h, stands, settings.callMetres) is not (>= 0 and var says) || (stands[says].at - wall).magnitude > NearTheWall) continue;
            sent.Add(new TalkSent(says, h.id, (int)TalkKind.WondersAtTheWall, lacks, true, now));
            Wall.Wondered?.Invoke(day);
            return true;
        }
        return false;
    }
}
