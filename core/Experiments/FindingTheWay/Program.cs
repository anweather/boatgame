using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// Brief 535: 400 passages by scripted crews who know nothing, one sign, two, all, and all but one. Usage: dotnet run -c Release --project core/Experiments/FindingTheWay -- [file to write]
public static class Program
{
    const int Seeds = 40, Each = 10;

    const Knows All = Knows.LowSun | Knows.Board | Knows.Star | Knows.Swell | Knows.Mark | Knows.Foam | Knows.Log | Knows.Cord | Knows.Cloud | Knows.Green | Knows.Birds | Knows.Smoke | Knows.Lee | Knows.Search;

    const Knows Six = Knows.LowSun | Knows.Board | Knows.Star | Knows.Mark | Knows.Swell | Knows.Foam | Knows.Birds | Knows.Cloud;

    static string Row(string name, List<WayPassage> passages, Knows knows, bool two, PassageSigns.Settings by)
    {
        var told = new Told[passages.Count];
        Parallel.For(0, passages.Count, i => told[i] = Sailor.Sail(passages[i], knows, two, by));
        float arrived = 100f * told.Count(t => t.arrived) / told.Length;
        float Middle(IEnumerable<float> of) { var a = of.OrderBy(v => v).ToArray(); return a.Length == 0 ? float.NaN : a[a.Length / 2]; }
        return string.Format(CultureInfo.InvariantCulture, "| {0} | {1:0}% | {2:0.0} km | {3:0}% | {4:0} min | {5:0} min |", name, arrived, Middle(told.Where(t => !t.arrived).Select(t => t.off / 1000f)), 100f * told.Count(t => t.lost > 600f) / told.Length, Middle(told.Where(t => t.lost > 600f).Select(t => t.lost / 60f)), Middle(told.Where(t => t.arrived).Select(t => t.seconds / 60f)));
    }

    public static void Main(string[] args)
    {
        var passages = new List<WayPassage>();
        for (int s = 1; s <= Seeds; s++) for (int n = 0; n < Each; n++) passages.Add(new WayPassage(s, n));
        var by = PassageSigns.Settings.Usual;
        var said = new StringBuilder();
        void Head(string title) => said.Append($"\n## {title}\n\n| who | arrive | the rest are off by | lost over ten minutes | and those for, the middle one | under way, of those who arrive |\n|---|---|---|---|---|---|\n");
        void Say(string name, Knows k, bool two, PassageSigns.Settings? with = null) => said.AppendLine(Row(name, passages, k, two, with ?? by));
        Head("One pair of hands");
        Say("guesses", Knows.Nothing, false);
        foreach (Knows k in Enum.GetValues(typeof(Knows))) if (k != Knows.Nothing && k != Knows.Search && k != Knows.Mark) Say($"only {k}", k, false);
        Say("low sun and star", Knows.LowSun | Knows.Star, false);
        Say("swell and star", Knows.Swell | Knows.Star, false);
        Say("board and star", Knows.Board | Knows.Star, false);
        Say("board and swell", Knows.Board | Knows.Swell, false);
        Say("swell and birds", Knows.Swell | Knows.Birds, false);
        Say("swell and foam", Knows.Swell | Knows.Foam, false);
        Say("swell and mark", Knows.Swell | Knows.Mark, false);
        Say("star and mark", Knows.Star | Knows.Mark, false);
        Say("the six", Six, false);
        Say("the six, two who share", Six, true);
        Say("all of them", All, false);
        Say("all of them, two who share", All, true);
        Say("guesses, two of them", Knows.Nothing, true);
        foreach (bool two in new[] { false, true })
        {
            Head(two ? "The six but one, two who share" : "The six but one, alone");
            foreach (Knows k in Enum.GetValues(typeof(Knows))) if ((Six & k) != 0) Say($"without {k}", Six & ~k, two);
        }
        passages = passages.Select(p => new WayPassage(p.seed + 1000, p.number)).ToList();
        Head("Other worlds, never tuned on");
        Say("guesses", Knows.Nothing, false);
        Say("only Star", Knows.Star, false);
        Say("only Swell", Knows.Swell, false);
        Say("board and star", Knows.Board | Knows.Star, false);
        Say("the six", Six, false);
        Say("the six, two who share", Six, true);
        passages = passages.Select(p => new WayPassage(p.seed - 1000, p.number)).ToList();
        Head("If the game stays as it is, or a number is another");
        PassageSigns.Settings With(Func<PassageSigns.Settings, PassageSigns.Settings> of) => of(by);
        var birds = With(b => { b.birdsOut = 1500f; return b; });
        var cloud = With(b => { b.cloudSeen = 21000f; return b; });
        var far = With(b => { b.birdsOut = 6000f; return b; });
        Say("birds seen 1.5 km out, as in the game today: the six", Six, false, birds);
        Say("the same, two who share", Six, true, birds);
        Say("birds 6 km out: the six", Six, false, far);
        Say("an island's cloud from 21 km, as in the game today: guesses", Knows.Nothing, false, cloud);
        Say("the same: only the cloud", Knows.Cloud, false, cloud);
        Say("the same: the six", Six, false, cloud);
        Console.Write(said);
        Console.WriteLine($"\nof {passages.Count}: cloud {passages.Count(p => p.cloud)}, lagoon {passages.Count(p => p.lagoon)}, lived in {passages.Count(p => p.lived)}; land seen by day {passages.Average(p => PassageSigns.LandSeen(p, 0f, by)):0} m, by night {passages.Average(p => PassageSigns.LandSeen(p, 1f, by)):0} m; a stream crossed {passages.Count(p => Enumerable.Range(0, 20).Any(i => p.currents.StreamShare(Vector2.Lerp(p.start, p.isle, i / 19f)) > 0.5f))}");
        if (args.Length > 0) File.WriteAllText(args[0], said.ToString());
    }
}
