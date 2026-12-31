using System.Collections.Generic;

// Who says how time passes to a crew, and when (-first-hour, FirstHour): a crew bound over the water (told of a shore, or with a job there taken) hears once that it goes by for who sits down, and one that is about by night that it is morning for who lies down by the fire; from the grown one nearest within a call, or in a talk already going (Talker.how). Nothing before anybody of the place has been talked to. TalkRound says when nobody else is talking. That somebody is bound is in the crew's book too: once a save is opened nobody knows who it was, and the first to come near hears it.
public sealed class HowTimePasses
{
    readonly Folk folk;
    readonly TalkSettings settings;
    readonly HashSet<int> bound = new();
    public readonly ShoreOwed owed;

    public HowTimePasses(Folk folk, TalkSettings settings) => (this.folk, this.settings, owed) = (folk, settings, new ShoreOwed(folk));

    public void Bound(int player, SpokenBook book, int evening)
    {
        bound.Add(player);
        book?.DoneFirst(FirstHour.OverTheWater, evening);
    }

    public void Forget()
    {
        bound.Clear();
        owed.Forget();
    }

    bool GoesOver(int player, SpokenBook book) => bound.Count > 0 ? bound.Contains(player) : book != null && book.Has(FirstHour.OverTheWater);

    public CrewLacks For(int player, double now, SpokenBook book) => FirstHour.Left(book, settings.HourAt(now, World.Of(folk.town.centre)), GoesOver(player, book));

    public bool Says(double now, IReadOnlyList<Hearer> hearers, System.Func<Hearer, int> nearest, Talker[] talkers, SpokenBook book, SpokenWhen when, List<TalkSent> sent)
    {
        foreach (var h in hearers)
        {
            var how = For(h.id, now, book);
            if (how == CrewLacks.Nothing || nearest(h) is not (>= 0 and var says)) continue;
            var one = talkers[says];
            (one.book, one.when, one.how) = (book, when, how);
            if (one.HowTimePasses(now, settings) is not { } line) continue;
            sent.Add(new TalkSent(says, h.id, (int)TalkKind.First, line.about, true, now));
            return true;
        }
        return false;
    }
}
