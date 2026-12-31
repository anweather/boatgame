using System.Collections.Generic;
using UnityEngine;

// What a place's people say of an evening to who sits by them, with nobody asked (TalkRound): one tells their neighbour of a shore and the neighbour answers, and one says why the cloth was given.
public sealed partial class TalkRound
{
    void ByTheFire(double now, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, List<TalkSent> sent)
    {
        if (echo.who >= 0)
        {
            if (now < echo.at) return;
            if (Sits(stands[echo.who])) sent.Add(ThreeHours.FromBeside(echo.who, echo.to, shore, other, now));
            echo = (-1, -1, double.PositiveInfinity);
            return;
        }
        float hour = settings.HourAt(now, World.Of(folk.town.centre));
        if (shore == null || KnownHere.Overheard == null || KnownHere.Overheard() >= when.evening || hour < OverhearsFrom || hour > OverhearsTo || now - lastCall < settings.callGapSeconds) return;
        int says = -1, hears = -1;
        float least = OverhearsWithin;
        for (int i = 0; i < stands.Count; i++)
        {
            float far = stands[i].Nearest(hearers);
            if (far >= least || !Sits(stands[i]) || folk.people[i].age == AgeBand.Child) continue;
            int beside = aboutTheBoard.Beside(i, stands, SitsBeside);
            if (beside < 0) continue;
            least = far;
            says = i;
            hears = beside;
        }
        if (says < 0) return;
        KnownHere.Overhears?.Invoke(when.evening);
        lastCall = now;
        var tale = ThreeHours.TaleOf(says, shore, other);
        sent.Add(new TalkSent(says, KnownHere.Neighbour + hears, (int)TalkKind.Shore, tale.number, true, now));
        echo = (hears, says, now + Murmur.Seconds(Murmur.Said(Speech.Shore(folk.people[says], tale, now, settings))) + 1.6);
    }

    bool SaysWhy(double now, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, List<TalkSent> sent)
    {
        int gift = folk.town.voice == TaleWords.Home && KnownHere.WhyUnsaid != null && echo.who < 0 ? KnownHere.WhyUnsaid() : KnownHere.NoCloth;
        float hour = settings.HourAt(now, World.Of(folk.town.centre)), least = OverhearsWithin;
        if (gift == KnownHere.NoCloth || hour < OverhearsFrom || hour > OverhearsTo || now - lastCall < settings.callGapSeconds) return false;
        int says = -1, to = -1;
        for (int i = 0; i < stands.Count; i++)
        {
            if (!Sits(stands[i]) || folk.people[i].age == AgeBand.Child) continue;
            for (int nth = 0; nth < hearers.Count; nth++)
                if (Apart(stands[i], hearers[nth]) is var far && far < least) (least, says, to) = (far, i, hearers[nth].id);
        }
        if (says < 0) return false;
        lastCall = now;
        sent.Add(new TalkSent(says, to, (int)TalkKind.Why, gift, true, now));
        KnownHere.SaysWhy?.Invoke(gift);
        return true;
    }
}
