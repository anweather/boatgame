// Plays the whole voyage from the command line (TheVoyage): `voyage [world] [players] [slow]` prints its chapters with their hours, all that was met, the dullest stretches and whatever broke; `voyage page <file>` plays the four crews and writes docs/design/studies/the-whole-voyage.md's tables.
using System;
using System.IO;
using System.Linq;

public static class VoyageTool
{
    public static PeopleFiles Files()
    {
        string root = IslandsKeptInTheCore.Root(), folder = Path.Combine(root, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName), people = Path.Combine(root, "unity", "Assets", "Boat", "People");
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        HomesLand.On = true;
        MadeIslands.Use();
        var isle = EveningDoorHanded.Read(folder, DoorRock.Read(folder));
        return new PeopleFiles
        {
            laid = NewHomeLaid.HandIn(isle, EveningDoorHanded.Ground(isle)), rows = new PeopleRows(File.ReadAllText(Path.Combine(people, "people.txt")), File.ReadAllText(Path.Combine(people, "parts.txt"))),
            frames = PersonFrame.Read(File.ReadAllText(Path.Combine(people, "bodies.txt"))),
        };
    }

    public static TheVoyage[] Four(int seed, PeopleFiles files)
    {
        var four = new[] { (2, false), (1, false), (2, true), (1, true) }.Select(c => new TheVoyage(seed, c.Item1, c.Item2, files)).ToArray();
        System.Threading.Tasks.Parallel.ForEach(four, v =>
        {
            try
            {
                v.Play();
            }
            catch (Exception e)
            {
                v.book.Wrong(0.0, e.ToString());
            }
        });
        return four;
    }

    public static int Run(string[] args)
    {
        var files = Files();
        if (args.Contains("four"))
        {
            var four = Four(args.Length > 1 ? int.Parse(args[1]) : 1, files);
            foreach (var one in four) Print(one);
            return four.All(one => one.book.wrong.Count == 0) ? 0 : 1;
        }
        int seed = args.Length > 1 ? int.Parse(args[1]) : 1, players = args.Length > 2 ? int.Parse(args[2]) : 2;
        var v = new TheVoyage(seed, players, args.Contains("slow"), files);
        try
        {
            v.Play();
        }
        finally
        {
            Print(v);
        }
        return v.book.wrong.Count == 0 ? 0 : 1;
    }

    public static void Print(TheVoyage v)
    {
        var b = v.book;
        Console.WriteLine($"world {v.seed}, {v.Crew}");
        foreach (var c in b.chapters) Console.WriteLine($"  {VoyageBook.Hour(c.began)} to {VoyageBook.Hour(c.ended)} {c.name}: {c.doing}; first {c.first}; {c.saves} saves, {c.friends} friends, worked out in {c.worked:0} s");
        foreach (var (at, what) in b.met) Console.WriteLine($"    {VoyageBook.Hour(at)} {what}");
        foreach (var l in b.lines.Take(60)) Console.WriteLine($"    {VoyageBook.Hour(l.played)} {l.who} ({l.where}): {l.said}");
        foreach (var q in b.Dullest(8)) Console.WriteLine($"  dull: {q.minutes:0.0} min from {VoyageBook.Hour(q.from)} in {q.chapter}: {q.doing}");
        foreach (var q in b.idle.OrderByDescending(x => x.minutes).Take(6)) Console.WriteLine($"  idle: {q.minutes:0.0} min from {VoyageBook.Hour(q.from)} in {q.chapter}: {q.doing}");
        foreach (string w in b.wrong) Console.WriteLine("  WRONG " + w);
    }
}
