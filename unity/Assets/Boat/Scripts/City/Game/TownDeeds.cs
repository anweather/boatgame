using System.Collections.Generic;
using UnityEngine;

// What the crew's hands did to the small goods and the bells of a town (-town-hands), kept by the town's middle whether that town stands on this machine or not, so all friends have the same: who holds a loaf, where it was laid, what rang and when. Every machine works the same answer out of the same deeds with their stamps, in whatever order they come: of two who took one loaf, whoever was first has it. Nothing is sent again and again: whoever comes to a town late asks once and the host tells all of it.
public enum TownDeed { Takes, PutsBack, Lays, CarriesOff, Rings, Warns, Asks }

public struct TownDone
{
    public TownDeed deed;
    public int which, who, day;
    public double stamp;
    public Vector3 at;
    public float with;

    public readonly bool Struck => deed is TownDeed.Rings or TownDeed.Warns;

    public readonly int Hand => (int)with & 1;

    public readonly bool Seen => ((int)with & 2) != 0;

    public static float With(int hand, bool seen) => hand + (seen ? 2 : 0);
}

public sealed class TownDeeds
{
    public const int Nobody = -1;
    public const double Settles = 10.0, RingsKept = TownStruck.Forgets + TownStruck.Holds, Ahead = 5.0, HeardWithin = 3.0;

    sealed class Town
    {
        public Vector2 middle;
        public readonly List<TownDone> done = new();
    }

    readonly List<Town> towns = new();

    public int Me { get; private set; }

    Town At(Vector2 middle)
    {
        foreach (var t in towns)
            if (KeptDoors.SameCity(t.middle, middle)) return t;
        return null;
    }

    static int Before(TownDone a, TownDone b) => a.stamp != b.stamp ? a.stamp.CompareTo(b.stamp) : a.who != b.who ? a.who.CompareTo(b.who) : (int)a.deed - (int)b.deed;

    public bool Hears(Vector2 middle, in TownDone d, double now)
    {
        if (d.deed == TownDeed.Asks || d.which < 0 || double.IsNaN(d.stamp) || d.stamp > now + Ahead) return false;
        var town = At(middle);
        if (town == null) towns.Add(town = new Town { middle = middle });
        int at = town.done.Count;
        while (at > 0 && Before(d, town.done[at - 1]) < 0) at--;
        for (int i = at - 1; i >= 0 && town.done[i].stamp == d.stamp; i--)
            if (Before(d, town.done[i]) == 0 && town.done[i].which == d.which) return false;
        town.done.Insert(at, d);
        Forgets(town, now);
        return true;
    }

    void Forgets(Town town, double now)
    {
        for (int i = town.done.Count - 1; i >= 0; i--)
        {
            var d = town.done[i];
            if (d.stamp > now + Ahead || (d.Struck ? now - d.stamp > RingsKept : now - d.stamp > Settles && !Last(town, i, now))) town.done.RemoveAt(i);
        }
    }

    static bool Last(Town town, int i, double now)
    {
        TownDone? last = null;
        foreach (var d in town.done)
            if (!d.Struck && d.which == town.done[i].which && now - d.stamp > Settles && Holds(last, d)) last = d;
        return last is { } l && Before(l, town.done[i]) == 0;
    }

    static bool Holds(TownDone? before, in TownDone d) => before is not { deed: TownDeed.Takes or TownDeed.CarriesOff } b || b.who == d.who;

    public TownDone? Of(Vector2 middle, int good)
    {
        TownDone? last = null;
        if (At(middle) is { } town)
            foreach (var d in town.done)
                if (!d.Struck && d.which == good && Holds(last, d)) last = d;
        return last;
    }

    public static int Holder(TownDone? of) => of is { deed: TownDeed.Takes or TownDeed.CarriesOff } d ? d.who : Nobody;

    public IReadOnlyList<TownDone> All(Vector2 middle) => At(middle)?.done ?? (IReadOnlyList<TownDone>)System.Array.Empty<TownDone>();

    public bool Becomes(int now)
    {
        if (now == Me) return false;
        foreach (var town in towns)
            for (int i = town.done.Count - 1; i >= 0; i--)
            {
                var d = town.done[i];
                if (d.Struck) continue;
                if (d.who == Me) d.who = now;
                else if (Holder(d) != Nobody) d.deed = TownDeed.PutsBack;
                town.done[i] = d;
            }
        foreach (var town in towns) town.done.Sort(Before);
        Me = now;
        return true;
    }

    public void Forgets(Vector2 middle) => towns.Remove(At(middle));

    public void Clear()
    {
        towns.Clear();
        Me = 0;
    }
}
