using System.Collections.Generic;
using UnityEngine;

// A kept town's people by the hour (TownKept): who, where, how they stand and the way each walks, what they do, when they come and go and where they run to in the rain, and the suppers they sit round (#595), written and read again in the same order.
public static class TownFolkKept
{
    public static void Write(TownPacked w, IReadOnlyList<TownPerson>[] folk)
    {
        foreach (var hour in folk)
        {
            w.Say(hour.Count);
            foreach (var f in hour)
            {
                Person(w, f);
                Lives(w, f);
            }
        }
    }

    public static void Write(TownPacked w, IReadOnlyList<Supper> suppers)
    {
        w.Say(suppers.Count);
        foreach (var s in suppers)
        {
            w.Say((int)s.kind);
            TownWords.V(w, s.at);
            w.Say(s.turn);
            w.Say(s.round);
            w.Say(s.number);
        }
    }

    public static IReadOnlyList<Supper> Suppers(TownPacked.Read r)
    {
        var all = new Supper[r.Int()];
        for (int i = 0; i < all.Length; i++) all[i] = new Supper((SupperKind)r.Int(), r.V(), r.Float(), r.Float(), r.Int());
        return all;
    }

    static void Line(TownPacked w, Vector3[] line)
    {
        w.Say(line?.Length ?? 0);
        if (line == null) return;
        foreach (var p in line) TownWords.Centimetres(w, p);
    }

    static Vector3[] Line(TownPacked.Read r)
    {
        var line = new Vector3[r.Int()];
        for (int i = 0; i < line.Length; i++) line[i] = TownWords.Centimetres(r);
        return line.Length == 0 ? null : line;
    }

    static void Lives(TownPacked w, TownPerson f)
    {
        TownWords.Word(w, f.does ?? "");
        w.Say(f.dry ? 1 : 0);
        w.Say(f.visit == null ? 0 : float.IsNaN(f.visit.comes) ? 1 : 2);
        if (f.visit is { } v)
        {
            if (!float.IsNaN(v.comes)) w.Say(v.comes);
            w.Say(v.goes);
            Line(w, v.way);
        }
        w.Say(f.rain == null ? 0 : f.rain.open ? 1 : f.rain.indoors ? 3 : 2);
        if (f.rain == null) return;
        w.Say(f.rain.faces);
        Line(w, f.rain.path);
    }

    static TownPerson Lives(TownPacked.Read r, TownPerson f)
    {
        f.does = TownWords.Word(r) is { Length: > 0 } does ? does : null;
        f.dry = r.Int() == 1;
        int visits = r.Int();
        if (visits > 0) f.visit = new TownVisit(visits == 2 ? r.Float() : float.NaN, r.Float(), Line(r));
        int runs = r.Int();
        if (runs == 0) return f;
        float faces = r.Float();
        f.rain = new RainRun(Line(r), faces, runs == 1, runs == 3);
        return f;
    }

    public static IReadOnlyList<TownPerson>[] Read(TownPacked.Read r)
    {
        var folk = new IReadOnlyList<TownPerson>[TownKept.Hours];
        for (int i = 0; i < folk.Length; i++)
        {
            var hour = new TownPerson[r.Int()];
            for (int p = 0; p < hour.Length; p++) hour[p] = Lives(r, Person(r));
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
