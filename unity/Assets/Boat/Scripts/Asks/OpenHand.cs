// The one hand that has the purse out (#1563, D7), and no new button: an empty hand closed on the purse at one's hip and kept closed for HoldsFor brings it out and lies open with the coins in it for as long as it is held; let go, it is away, or what is in it goes where it was held over, which whoever steps this says. Let go sooner and nothing has happened. The other hand is free all the while. A hand that takes hold of something else, or a body that can hold nothing (in the water, hanging, both hands at a log), has put it away with nothing poured.
public sealed class OpenHand
{
    public enum Did { Nothing, CameOut, LetGo, PutAway }

    public const float HoldsFor = 0.35f;

    readonly bool[] was = new bool[2];
    float since;
    int reaching = -1;

    public int Hand { get; private set; } = -1;

    public int Reaching => Hand >= 0 ? -1 : reaching;

    public Did Step(float now, bool atPurse, bool able, bool[] down, bool[] free)
    {
        var did = Did.Nothing;
        if (!able)
        {
            if (Hand >= 0) did = Did.PutAway;
            Hand = reaching = -1;
        }
        else if (Hand >= 0)
        {
            if (!free[Hand]) (did, Hand) = (Did.PutAway, -1);
            else if (!down[Hand]) (did, Hand) = (Did.LetGo, -1);
        }
        else
        {
            if (reaching >= 0 && (!down[reaching] || !free[reaching])) reaching = -1;
            for (int h = 1; h >= 0 && reaching < 0; h--)
                if (atPurse && free[h] && down[h] && !was[h]) (reaching, since) = (h, now);
            if (reaching >= 0 && now - since >= HoldsFor) (did, Hand, reaching) = (Did.CameOut, reaching, -1);
        }
        (was[0], was[1]) = (down[0], down[1]);
        return did;
    }
}
