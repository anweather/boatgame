// `three-hours tilt <folder>` sails the raft at each sea first (SheTilts), `tilt-ship` the ship. Hours one to three of a new game as two friends live them, for docs/work/reviews/three-hours. `three-hours sky <folder> <world> <from day> <to day>` works the weather out ahead; `three-hours walk <folder> <world> <crew>` prints one crew of two, `c` curious or `b` easily bored, `t` with -three-hours, `s` with what lies on the way counted, `p` with that and somebody along (SomebodyAlong), `y` a crew that takes them wherever it goes, `g` a crew that has the great ship from the start, `2` as it was before the third and the evenings:  its strip, what could make it leave each time it stood ashore, all that was new, and its empty stretches.
using System;
using System.Collections.Generic;
using System.Linq;

public static class Program
{
    public const double Empty = 180.0;
    public const float Hours = 3f;

    public static void Main(string[] args)
    {
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        SeaInPlay.Begins();
        PassengerDecks.Fill();
        if (args[0] == "tilt")
        {
            SheTilts.Print(args[1]);
            return;
        }
        if (args[0] == "tilt-ship")
        {
            SheTilts.PrintShip(args[1]);
            return;
        }
        if (args[0] == "ashore")
        {
            if (args.Length > 3 && args[3] == "ship") ShoresTried.Ships(int.Parse(args[2]));
            else if (args.Length > 3 && args[3] == "ship-isles") ShoresTried.ShipsAtIsles(int.Parse(args[2]), 4);
            else if (args.Length > 3 && args[3] == "canoes") ShoresTried.Canoes(int.Parse(args[2]));
            else if (args.Length > 3 && args[3] == "villages") ShoresTried.Villages(int.Parse(args[2]));
            else ShoresTried.Prints(int.Parse(args[2]), args.Length > 3 ? int.Parse(args[3]) : 6);
            return;
        }
        KeptSkies.folder = args[1];
        int seed = int.Parse(args[2]);
        if (args[0] == "sky")
        {
            KeptSkies.Make(seed, int.Parse(args[3]), int.Parse(args[4]), new Walk(seed, 2, false, false, true).Pace);
            return;
        }
        Walk.Skies = KeptSkies.Of;
        Walk.Showers = KeptSkies.Showers;
        Walk.Hour = Hours * 3600f;
        Prints(seed, args[3]);
    }

    static string Clock(float hour) => $"{(int)hour:00}:{(int)(hour % 1f * 60f):00}";

    static void Prints(int seed, string crew)
    {
        var w = new Walk(seed, 2, false, false, true, EveningKind.Good) { three = crew.Contains('t') };
        w.alwaysYes = crew.Contains('y');
        if (crew.Contains('g')) w.sailsBy = AskBoat.Ship;
        (w.seaCounts, w.along) = (crew.Contains('s') || crew.Contains('p'), crew.Contains('p'));
        (w.thirdToo, w.evenings) = (!crew.Contains('2'), !crew.Contains('2'));
        w.LivesThree(crew.Contains('b') ? Temper.Bored : Temper.Curious);
        w.Plays();
        Console.WriteLine($"# world {seed}, two, {(crew.Contains('b') ? "easily bored" : "curious")}{(w.three ? ", with -three-hours" : "")}");
        var fresh = w.book.Where(w.IsNew).ToList();
        var strip = new char[(int)(Hours * 60)];
        for (int m = 0; m < strip.Length; m++)
        {
            var now = fresh.Where(b => (int)(b.played / 60.0) == m).ToList();
            var at = w.book.LastOrDefault(b => b.played < (m + 1) * 60.0).where;
            strip[m] = now.Exists(b => b.kind == Kind.Friend) ? 'F' : now.Count > 0 ? '#' : at is "at sea" or "the first crossing" ? '~' : '.';
        }
        for (int h = 0; h < Hours; h++) Console.WriteLine($"strip {h}: {string.Join(" ", Enumerable.Range(0, 6).Select(k => new string(strip, h * 60 + k * 10, 10)))}");
        foreach (var a in w.ashore) Console.WriteLine($"ASHORE {Walk.Minute(a.played),5} {Clock(a.hour)} {(a.pulls.Count == 0 ? "nothing at all" : string.Join("; ", a.pulls.Select(p => $"{p.kind}{(p.isNew ? "" : " again")}: {p.what}")))} -> {a.chose}");
        foreach (var m in w.book) Console.WriteLine($"{Walk.Minute(m.played),5} {Clock(m.hour)} {m.kind,-7} {m.where}: {m.what}");
        double last = 0.0;
        var was = default(Moment);
        foreach (var m in fresh.Append(new Moment(Walk.Hour, 0f, Kind.Sees, "the three hours are over", "")))
        {
            if (m.played - last >= Empty) Console.WriteLine($"GAP {(m.played - last) / 60.0:0.0} min, {Walk.Minute(last)} to {Walk.Minute(m.played)}, {was.where}, after \"{was.what}\", till \"{m.what}\"");
            (last, was) = (m.played, m);
        }
        var left = w.ashore.Where(a => !a.chose.StartsWith("asks") && a.chose != "lies down").GroupBy(a => a.chose).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} x{g.Count()}");
        Console.WriteLine($"CHOSE {string.Join("; ", left)}");
        double empty = Gaps(fresh).Where(g => g >= Empty).Sum();
        var (dull, times) = w.EmptyAtSea(Empty);
        Console.WriteLine($"SEA {seed} {crew} longest at sea {w.LongestAtSea() / 60.0:0.0} min; {times} stretches of three minutes, {dull / 60.0:0} of {w.atSea.Sum(a => a.to - a.from) / 60.0:0} min at sea; pointed {w.pointedAt}; along: {string.Join(", ", w.did.OrderByDescending(d => d.Value).Select(d => $"{d.Key} {d.Value / 60.0:0.0}"))}");
        Console.WriteLine($"ALONG {seed} {crew} {string.Join(", ", w.tookAlong.Select(t => $"{PassengerWords.Names[t.Key]} {t.Value}"))}");
        foreach (var (longest, with) in w.Longest()) Console.WriteLine($"PASSAGE {seed} {crew} {(with ? "with" : "without")} {longest / 60.0:0.0}");
        Console.WriteLine($"SUM {seed} {crew} new {fresh.Count} friend {fresh.Count(b => b.kind == Kind.Friend)} passages {w.sailings.Count} shores {w.ShoresStoodOn} lands {w.Lands} nothing {w.ashore.Count(a => a.chose.StartsWith("nothing"))}/{w.ashore.Count} empty {empty / 60.0:0} longest {Gaps(fresh).Max() / 60.0:0.0} put-down {(w.putDown.Count == 0 ? "never" : string.Join(",", w.putDown.Select(Walk.Minute)))}");
    }

    static IEnumerable<double> Gaps(List<Moment> fresh)
    {
        double last = 0.0;
        foreach (var m in fresh)
        {
            yield return m.played - last;
            last = m.played;
        }
        yield return Walk.Hour - last;
    }
}
