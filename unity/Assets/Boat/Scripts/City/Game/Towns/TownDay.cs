using System;
using System.Collections.Generic;
using System.Linq;

// The hours of a kept town's people (TownInWorld, HollowInWorld): the day in parts, each with who is out, in which of the three places the town's file has for them, and who sits down where they work. Whoever is not out is indoors and asleep. Nothing is made at run time but the choice of a part by the hour; a town with no day of its own keeps the file's three.
public sealed class TownStretch
{
    public readonly string name;
    public readonly float from;
    public readonly PlaceHour set;
    public readonly int[] who;
    public readonly bool rests;

    public TownStretch(string name, float from, PlaceHour set, int[] who = null, bool rests = false)
    {
        this.name = name;
        this.from = from;
        this.set = set;
        this.who = who;
        this.rests = rests;
    }

    public bool Has(int number) => who == null || Array.IndexOf(who, number) >= 0;
}

public sealed class TownDay
{
    public readonly TownStretch[] parts;
    readonly int[] walksOn;

    public TownDay(int[] walksOn, params TownStretch[] parts)
    {
        this.walksOn = walksOn;
        this.parts = parts;
    }

    public int PartAt(float hour)
    {
        hour -= (float)Math.Floor(hour / 24f) * 24f;
        for (int i = parts.Length - 1; i >= 0; i--)
            if (hour >= parts[i].from) return i;
        return parts.Length - 1;
    }

    static bool Works(PlacePose p) => p is PlacePose.Work or PlacePose.Reach or PlacePose.Squat or PlacePose.Carry or PlacePose.Sack or PlacePose.Pole;

    public List<TownPerson> Folk(int part, IReadOnlyList<TownPerson>[] kept)
    {
        var now = parts[part];
        return kept[(int)now.set].Where(p => now.Has(p.who.number)).Select(p => now.rests && Works(p.who.pose) && Array.IndexOf(walksOn, p.who.number) < 0 ? new TownPerson(Seated(p.who)) : p).ToList();
    }

    static PlacePerson Seated(PlacePerson p) => new(p.at, p.turn, PlacePose.Floor, p.number, p.tall, p.cloth, p.old, p.dress);
}
