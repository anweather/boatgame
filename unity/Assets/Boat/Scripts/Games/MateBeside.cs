// The ship's hand who helps when only one of the friends is on deck: takes a bar when that one does and walks the same way, so that two can always heave what two can; does nothing else and knows no words.
public sealed class MateBeside
{
    public readonly BellMan me;

    public MateBeside(BellRound round, int id)
    {
        me = round.Man(id);
        me.at = new UnityEngine.Vector3(-5.6f, BellRound.DeckHigh, 9.6f);
    }

    public void Step(BellRound r)
    {
        me.left = BellHold.Nothing;
        me.push = 0f;
        int others = 0;
        float push = 0f;
        foreach (var m in r.crew)
        {
            if (m.id == me.id || m.place != BellPlace.Deck) continue;
            others++;
            if (m.Has(BellHold.Bar)) push = m.push;
        }
        if (others != 1 || push == 0f) return;
        me.left = BellHold.Bar;
        me.push = push;
    }
}
