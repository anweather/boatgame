using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Plays the fifteen by two scripted friends and counts: `dotnet run -c Release -- count [which] [runs]` says how often each was done, how long it took, how often it stuck; `alone [which]` with one of the two standing still; `keys [which] [runs]` the same with nothing but the page's keys for two; `run <which> <seed>` tells one run a line a second.
public static class Program
{
    const float Most = 240f, Still = 45f;

    struct Told
    {
        public bool done, stuck;
        public float took;
        public int slips;
    }

    sealed class Keys
    {
        float tilt, decided = -1f;
        Wish kept;
        int turns;

        public Wish Presses(Challenge c, int who, Wish w)
        {
            Body b = c.two[who];
            if (c.clock - decided > 0.12f)
            {
                decided = c.clock;
                Vector3 to = b.Ahead * w.ahead + b.Aside * w.aside;
                float much = to.magnitude, aim = much > 0.15f && (Mathf.Abs(w.aside) > 0.03f || w.ahead < 0f || Mathf.Abs(w.turn) < 0.005f) ? Mathf.Atan2(to.x, to.z) : b.yaw + w.turn * 12f, off = Mathf.Repeat(aim - b.yaw + Mathf.PI, 2f * Mathf.PI) - Mathf.PI;
                bool back = much > 0.15f && Mathf.Abs(off) > 2f && Mathf.Abs(w.turn) < 0.03f;
                if (back) off = Mathf.Repeat(off + 2f * Mathf.PI, 2f * Mathf.PI) - Mathf.PI;
                turns = Mathf.Abs(off) < 0.12f ? 0 : off > 0f ? 1 : -1;
                kept = w;
                bool taps = much > 0.6f || Mathf.Repeat(c.clock, 0.4f) < 0.4f * much + 0.1f;
                kept.ahead = much > 0.15f && taps && Mathf.Abs(off) < 0.7f ? (back ? -1f : 1f) : 0f;
                kept.aside = 0f;
            }
            tilt += (turns - tilt) * 0.22f;
            kept.turn = tilt * 2.3f * Challenge.Tick;
            kept.look = (c.Restful(who) - b.pitch) * 0.06f;
            kept.jump = w.jump;
            kept.left = w.left;
            kept.right = w.right;
            return kept;
        }
    }

    static bool keyed;

    static Told Plays(int which, int seed, int idle)
    {
        Challenge c = AllFifteen.Begins(which, seed);
        float best = 0f, since = 0f, longest = 0f;
        Keys left = new Keys(), right = new Keys();
        while (!c.done && c.clock < Most)
        {
            Wish a = idle == 0 ? new Wish() : c.Wants(0), b = idle == 1 ? new Wish() : c.Wants(1);
            if (keyed) (a, b) = (left.Presses(c, 0, a), right.Presses(c, 1, b));
            c.Steps(a, b);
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
        Keys left = new Keys(), right = new Keys();
        int[] heard = { 0, 0 };
        while (!c.done && c.clock < Most)
        {
            c.Steps(keyed ? left.Presses(c, 0, c.Wants(0)) : c.Wants(0), keyed ? right.Presses(c, 1, c.Wants(1)) : c.Wants(1));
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
        keyed = what.StartsWith("keys");
        if (what == "keysrun") what = "run";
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
