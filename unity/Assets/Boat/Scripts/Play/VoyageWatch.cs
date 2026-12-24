using System.Collections.Generic;
using UnityEngine;

// The crew's boats this machine runs, looked after while everybody sits (#1667): each boat under way with somebody aboard has a HurryBoat of its own, and what they find is one Voyage, for the host. Whether a boat is under way is settled as the last of the crew sits, so that one that strikes while hurried is still a passage that struck, and not a boat at rest.
public sealed class VoyageWatch
{
    readonly ISky theSky;
    readonly Dictionary<Boat, HurryBoat> looks = new();
    readonly HashSet<Boat> sails = new();
    readonly List<Boat> gone = new();

    public Voyage Now { get; private set; } = Voyage.None;
    public Boat Boat { get; private set; }

    public VoyageWatch(ISky sky) => theSky = sky;

    public void Step(bool everybody, int waitingAshore)
    {
        Now = Voyage.None;
        Boat = null;
        if (!everybody) sails.Clear();
        gone.Clear();
        foreach (var b in looks.Keys)
            if (b == null || b.remote || b.Crew.Count == 0) gone.Add(b);
        foreach (var b in gone) looks.Remove(b);
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.remote || b.Stowed || b.Root != b || !Manned(b)) continue;
            bool under = SitTogether.UnderWay(b.Afloat.TiedTo != null, b.Afloat.Aground, b.Anchor != null && b.Anchor.Holding, HurryBoat.Speed(b));
            if (!under && !sails.Contains(b)) continue;
            Now = Voyage.Both(Now, everybody ? Looks(b, waitingAshore) : new Voyage { underway = true, top = Hurry.Top, landAhead = Voyage.FarAway });
        }
        if (everybody) return;
        foreach (var l in looks.Values) l.Rests();
    }

    Voyage Looks(Boat b, int waitingAshore)
    {
        sails.Add(b);
        if (!looks.TryGetValue(b, out var l)) looks[b] = l = new HurryBoat(theSky);
        var why = l.Why(b);
        if (Boat == null || Hurry.StopsFor(why)) Boat = b;
        return new Voyage { underway = true, why = why, top = l.TopWhileOneWaits(b, waitingAshore), landAhead = l.LandAhead };
    }

    static bool Manned(Boat root)
    {
        foreach (var b in root.Craft)
            if (b.Crew.Count > 0) return true;
        return false;
    }
}
