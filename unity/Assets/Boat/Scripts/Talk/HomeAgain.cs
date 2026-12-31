using System.Collections.Generic;

// What is said to a crew that is home again (-three-hours, ThreeHours), by the grown one nearest within a call and with nobody else talking: of a thing in a hand that somebody left on a far shore, whose it may be, once for each thing; and the question somebody had about a shore the crew has stood on since, put again and answered ThinksFor seconds after it is out, so that those who have been there can say it first. An answer nobody stayed for is not given, and the question comes again.
public sealed class HomeAgain
{
    readonly Folk folk;
    readonly TalkSettings settings;
    readonly SaidOfTheBoard near;
    (int who, int to, int number, double at) answers;

    public HomeAgain(Folk folk, TalkSettings settings, SaidOfTheBoard near)
    {
        (this.folk, this.settings, this.near) = (folk, settings, near);
        Forget();
    }

    public void Forget() => answers = (-1, -1, 0, double.PositiveInfinity);

    public bool Says(double now, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, SpokenBook book, SpokenWhen when, ref double lastCall, List<TalkSent> sent)
    {
        if (answers.who >= 0)
        {
            if (now < answers.at) return true;
            Answers(now, stands, hearers, sent);
            Forget();
        }
        else if (now - lastCall < settings.callGapSeconds || !Knows(now, stands, hearers, book, when, sent) && !Asks(now, stands, hearers, sent)) return false;
        lastCall = now;
        return true;
    }

    bool Knows(double now, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, SpokenBook book, SpokenWhen when, List<TalkSent> sent)
    {
        if (KnownHere.Two.Found == null || book == null) return false;
        for (int nth = 0; nth < hearers.Count; nth++)
        {
            var h = hearers[nth];
            if (h.holds == 0 || book.Has(ThreeHours.KnewIt(h.holds)) || KnownHere.Two.Found(h.holds) == null || near.GrownNearest(h, stands, settings.callMetres) is not (>= 0 and var says)) continue;
            book.Done(ThreeHours.KnewIt(h.holds), when.evening);
            sent.Add(new TalkSent(says, h.id, (int)TalkKind.Knows, h.holds, true, now));
            return true;
        }
        return false;
    }

    bool Asks(double now, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, List<TalkSent> sent)
    {
        if (KnownHere.Two.ToAnswer?.Invoke(World.Of(folk.town.centre)) is not (> 0 and var open)) return false;
        for (int nth = 0; nth < hearers.Count; nth++)
        {
            var h = hearers[nth];
            if (near.GrownNearest(h, stands, settings.callMetres) is not (>= 0 and var says) || Speech.Wonders(folk.people[says], open, now, settings) is not { } asks) continue;
            sent.Add(new TalkSent(says, h.id, (int)TalkKind.Wonders, open, true, now));
            answers = (says, h.id, open, now + Murmur.Seconds(Murmur.Said(asks)) + ThreeHours.ThinksFor);
            return true;
        }
        return false;
    }

    void Answers(double now, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, List<TalkSent> sent)
    {
        var (who, to, number, _) = answers;
        for (int nth = 0; nth < hearers.Count; nth++)
        {
            var h = hearers[nth];
            if (h.id != to || TalkSettings.Apart(stands[who].at, stands[who].high, h.at, h.high) > settings.leaveMetres || !TalkRound.Answers(stands[who].mood)) continue;
            sent.Add(new TalkSent(who, to, (int)TalkKind.Settles, number, true, now));
            KnownHere.Two.Answers?.Invoke(number);
        }
    }
}
