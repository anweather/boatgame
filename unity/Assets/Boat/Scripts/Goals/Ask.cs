using System.Collections.Generic;

// An ask (D25): what someone wants done, made of steps that each count one kind of deed (what, where, how many), taken in order or in any order, by a time or not (a race's runs for `lasts` seconds from when it is taken, #1641; a feast's to a moment fixed when it is hung), and what it pays, and who gives it (`by`, a person of the place: every ask comes from someone, K32), and, where the board names one, the place it sends the crew to (`sends`, #1568) and the sign over the sea it asks about (`sign`, WhyThere). "Bring me ten bundles of flax" is one step, Gave flax x10 at the asker's island; "take this parcel to the forest island" is Got parcel here, then Gave parcel there.
public enum AskState
{
    Offered,
    Taken,
    Done,
    Failed,
    Paid,
}

public sealed class AskStep
{
    public const string AnyThing = "*";

    public DeedKind kind;
    public string what = AnyThing;
    public int where = Deed.Anywhere, need = 1, done;

    public bool Done => done >= need;

    public bool Counts(Deed d) => d.kind == kind && (what == AnyThing || what == d.what) && (where == Deed.Anywhere || where == d.where);

    public AskStep Copy() => (AskStep)MemberwiseClone();

    public override string ToString() => $"{kind} {what} x{need}{(where == Deed.Anywhere ? "" : $" at {where}")} ({done}/{need})";
}

public sealed class Reward
{
    public int coins, standing;
    public List<KeyValuePair<string, int>> goods = new();
    public string unlock;

    public override string ToString() => $"{Coins.Say(coins)}{(standing != 0 ? $", standing {standing:+0;-0}" : "")}{(goods.Count > 0 ? ", " + string.Join(", ", goods.ConvertAll(g => $"{g.Value} {g.Key}")) : "")}{(unlock != null ? $", {unlock}" : "")}";
}

public sealed class Ask
{
    public string id, archetype, words, by, sign;
    public const int Nowhere = -1;

    public int giver, standingGot, standingThere, sends = Nowhere;
    public bool inOrder = true, onDelivery;
    public double offered, until = double.PositiveInfinity, lasts = double.PositiveInfinity;
    public List<AskStep> steps = new();
    public Reward reward = new();
    public AskState state = AskState.Offered;

    public double DueBy(double taken) => state == AskState.Offered ? System.Math.Min(until, taken + lasts) : until;

    public int PaysAt => onDelivery && steps.Count > 0 && steps[steps.Count - 1].where != Deed.Anywhere ? steps[steps.Count - 1].where : giver;

    public int StandingWith(int place) => state != AskState.Paid ? 0 : (giver == place ? standingGot : 0) + (PaysAt == place && giver != place ? standingThere : 0);

    public int Current
    {
        get
        {
            for (int k = 0; k < steps.Count; k++)
                if (!steps[k].Done) return k;
            return steps.Count;
        }
    }

    public bool Take(Deed d)
    {
        if (state != AskState.Taken) return false;
        if (d.when > until)
        {
            state = AskState.Failed;
            return true;
        }
        bool moved = false;
        for (int k = 0; k < steps.Count; k++)
        {
            var s = steps[k];
            if (s.Done || !s.Counts(d)) continue;
            if (inOrder && k != Current) continue;
            s.done = System.Math.Min(s.need, s.done + d.count);
            moved = true;
            if (inOrder) break;
        }
        if (Current == steps.Count) state = AskState.Done;
        return moved;
    }

    public bool Lapse(double now)
    {
        if (state != AskState.Taken || now <= until) return false;
        state = AskState.Failed;
        return true;
    }

    public override string ToString() => $"{id} [{archetype}] \"{words}\" {state}: {string.Join("; ", steps)} -> {reward}";
}
