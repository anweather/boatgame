using System.Collections.Generic;
using UnityEngine;

// A kept town's people by the hour (TownKept): who, where, how they stand and the way each walks, written and read again in the same order.
public static class TownFolkKept
{
    public static void Write(TownPacked w, IReadOnlyList<TownPerson>[] folk)
    {
        foreach (var hour in folk)
        {
            w.Say(hour.Count);
            foreach (var f in hour) Person(w, f);
        }
    }

    public static IReadOnlyList<TownPerson>[] Read(TownPacked.Read r)
    {
        var folk = new IReadOnlyList<TownPerson>[TownKept.Hours];
        for (int i = 0; i < folk.Length; i++)
        {
            var hour = new TownPerson[r.Int()];
            for (int p = 0; p < hour.Length; p++) hour[p] = Person(r);
            folk[i] = hour;
        }
        return folk;
    }

    static void Person(TownPacked w, TownPerson f)
    {
        TownWords.V(w, f.who.at);
        w.Say(f.who.turn);
        w.Say(f.who.tall);
        w.Say((int)f.who.pose);
        w.Say(f.who.number);
        w.Say(f.who.old ? 1 : 0);
        w.Say(f.who.cloth.HasValue ? 1 : 0);
        if (f.who.cloth is { } c) TownWords.C(w, c);
        w.Say(f.path?.Length ?? 0);
        if (f.path == null) return;
        w.Say(f.along);
        foreach (var p in f.path) TownWords.Centimetres(w, p);
    }

    static TownPerson Person(TownPacked.Read r)
    {
        var at = r.V();
        float turn = r.Float(), tall = r.Float();
        var pose = (PlacePose)r.Int();
        int number = r.Int();
        bool old = r.Int() == 1;
        Color? cloth = r.Int() == 1 ? TownWords.C(r) : null;
        var who = new PlacePerson(at, turn, pose, number, tall, cloth, old);
        var path = new Vector3[r.Int()];
        if (path.Length == 0) return new TownPerson(who);
        float along = r.Float();
        for (int i = 0; i < path.Length; i++) path[i] = TownWords.Centimetres(r);
        return new TownPerson(who, path, along);
    }
}
