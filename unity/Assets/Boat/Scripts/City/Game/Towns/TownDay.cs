using System;
using System.Collections.Generic;
using System.Linq;

// The hours of a kept town's people (TownInWorld, HollowInWorld): the day in parts, each with who is out (all, some by name, or a share of them always the same), in which of the three places the town's file has for them, and who sits down where they work. Whoever is not out is indoors and asleep. Nothing is made at run time but the choice of a part by the hour; a town with no day of its own keeps the file's three.
public sealed class TownStretch
{
    public readonly string name;
    public readonly float from;
    public readonly PlaceHour set;
    public readonly int[] who;
    public readonly bool rests;
    public float share = 1f;
    public int byNameOnly;
    public (int who, PlaceHour from)[] also = { };

    public TownStretch(string name, float from, PlaceHour set, int[] who = null, bool rests = false)
    {
        this.name = name;
        this.from = from;
        this.set = set;
        this.who = who;
        this.rests = rests;
    }

    public bool Has(int id) => (who == null || Array.IndexOf(who, id) >= 0) && (share >= 1f || id >= byNameOnly && Seeded.Unit(Salt, id, 0) < share);

    const int Salt = 415;
}

public sealed class TownDay
{
    public readonly TownStretch[] parts;
    readonly int[] walksOn;
    public float firstAgainFrom = 24f;

    public TownDay(int[] walksOn, params TownStretch[] parts)
    {
        this.walksOn = walksOn;
        this.parts = parts;
    }

    public int PartAt(float hour)
    {
        hour -= (float)Math.Floor(hour / 24f) * 24f;
        if (hour >= firstAgainFrom) return 0;
        for (int i = parts.Length - 1; i >= 0; i--)
            if (hour >= parts[i].from) return i;
        return parts.Length - 1;
    }

    static bool Works(PlacePose p) => p is PlacePose.Work or PlacePose.Reach or PlacePose.Squat or PlacePose.Carry or PlacePose.Sack or PlacePose.Pole;

    public List<TownPerson> Folk(int part, IReadOnlyList<TownPerson>[] kept, Func<PlacePerson, bool, int> ids = null)
    {
        var now = parts[part];
        int Id(TownPerson p) => ids?.Invoke(p.who, p.Walks) ?? p.who.number;
        var also = now.also.SelectMany(a => kept[(int)a.from].Where(p => Id(p) == a.who && !kept[(int)now.set].Any(q => Id(q) == a.who && now.Has(a.who))));
        return kept[(int)now.set].Where(p => now.Has(Id(p))).Concat(also).Select(p => now.rests && Works(p.who.pose) && Array.IndexOf(walksOn, p.who.number) < 0 ? new TownPerson(Seated(p.who)) : p).ToList();
    }

    static PlacePerson Seated(PlacePerson p) => new(p.at, p.turn, PlacePose.Floor, p.number, p.tall, p.cloth, p.old, p.dress);
}
