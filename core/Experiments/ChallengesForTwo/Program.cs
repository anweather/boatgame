using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Plays the fifteen by two scripted friends and counts: `dotnet run -c Release -- count [which] [runs]` says how often each was done, how long it took, how often it stuck; `alone [which]` with one of the two standing still; `run <which> <seed>` tells one run a line a second.
public static class Program
{
    const float Most = 240f, Still = 45f;

    struct Told
    {
        public bool done, stuck;
        public float took;
        public int slips;
    }

    static Told Plays(int which, int seed, int idle)
    {
        Challenge c = AllFifteen.Begins(which, seed);
        float best = 0f, since = 0f, longest = 0f;
        while (!c.done && c.clock < Most)
        {
            c.Steps(idle == 0 ? new Wish() : c.Wants(0), idle == 1 ? new Wish() : c.Wants(1));
            c.sounds.Clear();
            if (c.Along > best + 0.01f)
            {
                best = c.Along;
                since = c.clock;
            }
            longest = Mathf.Max(longest, c.clock - since);
        }
        return new Told { done = c.done, took = c.doneAt, slips = c.slips, stuck = longest > Still };
    }

    static void Counts(int[] which, int runs, int idle)
    {
        Console.WriteLine("| # | Challenge | done of " + runs + " | seconds: quick, middle, slow | slips a run | stuck for 45 s |\n|---|---|---|---|---|---|");
        foreach (int i in which)
        {
            var all = new Told[runs];
            Parallel.For(0, runs, k => all[k] = Plays(i, k + 1, idle));
            var took = all.Where(t => t.done).Select(t => t.took).OrderBy(t => t).ToArray();
            string At(double share) => took.Length == 0 ? "-" : took[(int)(share * (took.Length - 1))].ToString("0", CultureInfo.InvariantCulture);
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "| {0} | {1} | {2} | {3}, {4}, {5} | {6:0.0} | {7} |", i, AllFifteen.Begins(i, 1).GetType().Name, took.Length, At(0.1), At(0.5), At(0.9), all.Average(t => t.slips), all.Count(t => t.stuck)));
        }
    }

    static void Runs(int which, int seed, float every)
    {
        Challenge c = AllFifteen.Begins(which, seed);
        int next = 0;
        int[] heard = { 0, 0 };
        while (!c.done && c.clock < Most)
        {
            c.Steps(c.Wants(0), c.Wants(1));
            c.sounds.Clear();
            if (c.clock < next * every) continue;
            next++;
            string One(int i) => string.Format(CultureInfo.InvariantCulture, "({0:0.0} {1:0.0} {2:0.0}){3}{4}{5}{6}", c.two[i].at.x, c.two[i].at.y, c.two[i].at.z, c.two[i].stands ? "" : "~", c.two[i].Able ? "" : "_", c.two[i].leftTook || c.two[i].rightTook ? "h" : "", c.saidTimes[i] != heard[i] ? " \"" + c.said[i] + "\"" : "");
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,5:0.0} {1:0.00} s{2} ", c.clock, c.Along, c.slips) + One(0) + " " + One(1));
            heard[0] = c.saidTimes[0];
            heard[1] = c.saidTimes[1];
        }
        Console.WriteLine(c.done ? "done " + c.doneAt : "not done");
    }

    public static int Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "count";
        int which = args.Length > 1 ? int.Parse(args[1]) : -1, n = args.Length > 2 ? int.Parse(args[2]) : what == "run" ? 1 : 100;
        int[] those = which >= 0 ? new[] { which } : Enumerable.Range(0, AllFifteen.Many).ToArray();
        if (what == "run") Runs(which, n, args.Length > 3 ? float.Parse(args[3], CultureInfo.InvariantCulture) : 1f);
        else if (what == "alone")
        {
            Counts(those, n, 0);
            Counts(those, n, 1);
        }
        else Counts(those, n, -1);
        return 0;
    }
}
