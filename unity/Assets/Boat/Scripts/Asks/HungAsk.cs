// What an ask is to the board it hangs on (#1554, #1728), said of one ask and nothing else: whether it still has a peg, and at which village's board (a job done hangs where it is paid, which for a parcel is the board it came to); whether its giver owes for it; whether it waits for a thing on a village's mat; and that the giving is the whole of it, so that a thing gathered or caught may be laid two at a time and in any order, and a parcel in the hand that took its token has been got already.
public static class HungAsk
{
    public static bool Owed(Ask ask) => ask.state == AskState.Taken || ask.state == AskState.Done;

    public static bool Hangs(Ask ask) => ask.state == AskState.Offered || Owed(ask);

    public static bool HangsAt(Ask ask, int place)
    {
        if (!Hangs(ask)) return false;
        int at = ask.state == AskState.Done ? ask.PaysAt : ask.giver;
        return at == place;
    }

    public static bool Awaits(Ask ask, string good, int place, double now)
    {
        if (ask.state != AskState.Taken || now > ask.until) return false;
        foreach (var step in ask.steps)
            if (step.what == good && step.where == place && step.done < step.need) return true;
        return false;
    }

    public static void GivingIsAll(Ask ask)
    {
        var last = ask.steps[ask.steps.Count - 1];
        if (last.kind != DeedKind.Gave || last.where != ask.giver && !Parcels.Is(ask)) return;
        for (int k = ask.steps.Count - 1; k >= 0; k--)
        {
            var step = ask.steps[k];
            if (step.what == last.what && (step.kind == DeedKind.Got || step.kind == DeedKind.Caught)) ask.steps.RemoveAt(k);
        }
    }
}
