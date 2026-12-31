using System.Collections.Generic;

// Who is still to be told of a shore for the crew's first job (TalkRound): whoever did it; and, once a save is opened, when nobody knows who that was, the first of the crew to come near, for that it is owed is in the crew's book.
public sealed class ShoreOwed
{
    readonly HashSet<int> players = new();
    readonly string deed;

    public ShoreOwed(Folk folk) => deed = (folk.town.cast ?? PeopleLines.Home) + "/owed-a-shore";

    public void To(int player, SpokenBook book, int evening)
    {
        players.Add(player);
        book?.DoneFirst(deed, evening);
    }

    public bool Waits(int player, SpokenBook book) => players.Count > 0 ? players.Contains(player) : book != null && book.Has(deed);

    public void Told(int player, SpokenBook book)
    {
        players.Remove(player);
        if (players.Count == 0) book?.Undo(deed);
    }

    public void Forget() => players.Clear();
}
