// Prints the first hour (Walk): `first-hour <world> <crew> ...`, a crew one or two players, `s` when somebody told them to sit, `d` when they sail over the water only by day, `m` with -first-hour's mends, `e` with -first-evening's hens (`c` a clumsy pair): each new thing with its minute and the sun's hour, the minutes with who is awake, and every stretch of three minutes and more with nothing new.
using System;
using System.Linq;

public static class Program
{
    public const double Long = 180.0;

    public static void Main(string[] args)
    {
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        SeaInPlay.Begins();
        int seed = int.Parse(args[0]);
        if (args[1] == "people")
        {
            foreach (string line in new Walk(seed, 2, false, false, args.Contains("m")).People(16f, 24f, 0.25f)) Console.WriteLine(line);
            return;
        }
        if (args[1] == "hens-at")
        {
            foreach (string line in Evenings.At(seed, Enum.Parse<EveningKind>(args[2]), args[3], float.Parse(args[4], System.Globalization.CultureInfo.InvariantCulture), args[5])) Console.WriteLine(line);
            return;
        }
        if (args[1] is "boat" or "boats" or "slow")
        {
            foreach (string line in args[1] == "boat" ? BoatEvenings.Of(seed) : args[1] == "boats" ? BoatEvenings.Worlds(seed, args.Length > 2 ? int.Parse(args[2]) : 20) : BoatEvenings.Slow(seed)) Console.WriteLine(line);
            return;
        }
        if (args[1] == "after")
        {
            foreach (string line in DaysAfter.Of(seed)) Console.WriteLine(line);
            return;
        }
        if (args[1] == "boat-seen")
        {
            foreach (string line in BoatEvenings.Seen(seed, int.Parse(args[2]))) Console.WriteLine(line);
            return;
        }
        if (args[1] == "ways")
        {
            foreach (string line in GoodWays.Of(seed, int.Parse(args[2]))) Console.WriteLine(line);
            return;
        }
        if (args[1] == "boat-lamps")
        {
            Console.WriteLine(BoatEvenings.Lamps(seed, args[2]));
            return;
        }
        if (args[1] == "boat-shore")
        {
            Console.WriteLine(BoatEvenings.Shore(seed));
            return;
        }
        if (args[1] == "boat-at")
        {
            foreach (string line in BoatEvenings.At(seed, Enum.Parse<BoatKind>(args[2]), args[3], float.Parse(args[4], System.Globalization.CultureInfo.InvariantCulture), args[5])) Console.WriteLine(line);
            return;
        }
        if (args[1] == "hens")
        {
            foreach (string line in Evenings.Of(seed)) Console.WriteLine(line);
            return;
        }
        foreach (string crew in args.Skip(1)) Prints(seed, crew);
    }

    static void Prints(int seed, string crew)
    {
        var w = new Walk(seed, crew[0] - '0', crew.Contains('s'), crew.Contains('d'), crew.Contains('m'), !crew.Contains('e') ? null : crew[0] == '1' ? EveningKind.Alone : crew.Contains('c') ? EveningKind.Clumsy : EveningKind.Good);
        string who = $"# world {seed}, {(w.players == 1 ? "alone" : "two")}{(w.sits ? ", they know to sit" : "")}{(w.waits ? ", they sail by day" : "")}{(w.mended ? ", mended" : "")}{(crew.Contains('e') ? ", with the hens" : "")}{(crew.Contains('c') ? ", clumsy" : "")}";
        w.Plays();
        Console.WriteLine(who);
        foreach (var m in w.book) Console.WriteLine($"{Walk.Minute(m.played),5} {Clock(m.hour)} {m.kind,-7} {m.where}: {m.what}");
        Console.WriteLine("minutes: " + string.Join(" ", w.minutes.Select(m => $"{m.played / 60.0:0}:{Clock(m.hour)}/{m.near}/{m.village}/{m.sun:0}")));
        double last = 0.0;
        string was = "";
        foreach (var m in w.book.Where(m => m.kind is not (Kind.Again or Kind.Waits)).Append(new Moment(Walk.Hour, 0f, Kind.Sees, "the hour is over", "")))
        {
            if (m.played - last >= Long) Console.WriteLine($"GAP {Walk.Minute(last)} to {Walk.Minute(m.played)}: {(m.played - last) / 60.0:0.0} min after \"{was}\", till \"{m.what}\"");
            (last, was) = (m.played, m.what);
        }
    }

    static string Clock(float hour) => $"{(int)hour:00}:{(int)(hour % 1f * 60f):00}";
}
