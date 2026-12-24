// The ship's hand who helps at the capstan: takes a bar whenever one or two people have one, walks when they walk and stands when they stand, so that a crew of any size can heave; swings the yard back to the rail when the bell hangs up out of the water and nobody has a hand on it; does nothing else and knows no pulls.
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
        bool braced = false;
        foreach (var m in r.crew)
        {
            if (m.id != me.id && m.Has(BellHold.Brace)) braced = true;
            if (m.id == me.id || m.place != BellPlace.Deck || !m.Has(BellHold.Bar)) continue;
            others++;
            push = m.push;
        }
        if (others == 0 && !braced && r.rim < -0.8f && r.yard < BellRound.YardOut - 0.02f)
        {
            me.left = BellHold.Brace;
            me.push = -1f;
        }
        if (others < 1 || others > 2) return;
        me.left = BellHold.Bar;
        me.push = push;
    }
}
