using System.Collections.Generic;

// Whose hands are on her. One page sails her for all, and it is the page of whoever has the oar: who took it first keeps it, a second pair of hands gets the sheet, and one pair alone has both. When the one who sails her lets go for another, steps off, closes the page or is not heard of for a while, the next one sails her on from where they have her. Every page works this out by itself from what it hears, and two that take her in the same moment settle it by the count of takings and then by the lower number.
public sealed class Crew
{
    public const float Quiet = 3.6f;

    public sealed class One
    {
        public int id, term;
        public bool aboard, works, sails;
        public float silent;
    }

    readonly List<One> all = new List<One>();
    public int me, captain, term, oar, sheet;
    public bool heard;

    public void Counts() => all.Clear();

    public void Person(int id, bool aboard, bool works, bool sails, int term, float silent) =>
        all.Add(new One { id = id, aboard = aboard, works = works && aboard, sails = sails, term = term, silent = silent });

    One Of(int id)
    {
        foreach (var o in all)
            if (o.id == id) return o;
        return null;
    }

    static bool There(One o) => o.silent < Quiet;

    static bool Beats(int term, int id, int otherTerm, int other) => term > otherTerm || term == otherTerm && id < other;

    One First(bool works, bool aboard)
    {
        One best = null;
        foreach (var o in all)
        {
            if (!There(o) || works && !o.works || aboard && !o.aboard) continue;
            if (best == null || o.id < best.id) best = o;
        }
        return best;
    }

    public bool Decides()
    {
        int was = captain;
        One leads = null;
        foreach (var o in all)
        {
            if (!o.sails || !There(o)) continue;
            if (o.id != me) heard = true;
            if (leads == null || Beats(o.term, o.id, leads.term, leads.id)) leads = o;
        }
        captain = leads != null ? leads.id : 0;
        if (leads != null) term = leads.term > term ? leads.term : term;
        var next = Next(leads);
        if (next != null && next.id == me && captain != me)
        {
            captain = me;
            term++;
        }
        Shares();
        return captain != was;
    }

    One Next(One leads)
    {
        if (leads != null && leads.works) return null;
        var hands = First(true, true);
        if (hands != null) return hands;
        if (leads != null && leads.aboard) return null;
        var there = First(false, true);
        if (there != null) return there;
        return leads == null ? First(false, false) : null;
    }

    void Shares()
    {
        oar = sheet = 0;
        var c = Of(captain);
        if (c != null && c.works) oar = captain;
        One other = null;
        foreach (var o in all)
            if (o.works && There(o) && o.id != oar && (other == null || o.id < other.id)) other = o;
        if (oar == 0 && other != null) oar = sheet = other.id;
        else sheet = other != null ? other.id : oar;
    }

    public int Hands()
    {
        int n = 0;
        foreach (var o in all)
            if (o.works && There(o)) n++;
        return n;
    }
}
