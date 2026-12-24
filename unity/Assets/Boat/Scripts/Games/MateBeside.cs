// The ship's hand who helps at the capstan: takes a bar whenever one person alone has one, walks when that one walks and stands when that one stands, so that two can always heave what two can; does nothing else and knows no pulls.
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
            if (m.id == me.id || m.place != BellPlace.Deck || !m.Has(BellHold.Bar)) continue;
            others++;
            push = m.push;
        }
        if (others != 1) return;
        me.left = BellHold.Bar;
        me.push = push;
    }
}
