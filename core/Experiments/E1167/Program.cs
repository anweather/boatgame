// #1167: flax with two uses for the boat. The paper kit P12 (docs/design/paper/P12-flax-sail-or-rope.md) played out by search, every craft, lane, cut-through and job each turn, on its three forecast strips and on blows that start and last otherwise; and the game's own numbers behind it: two dugouts and two log rafts lashed with today's beams, held in a sea at each wind level (their beams' most strain), and the raft running before it under her own sail and the woven one.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static int Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "all", folder = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(folder);
        var md = new StringBuilder();
        md.AppendLine("# #1167: the numbers").AppendLine();
        if (what == "all" || what == "paper") PaperKit.Report(md);
        if (what == "all" || what == "pairs") Pairs(md);
        if (what == "one") md.AppendLine(HeldPair(args[2] == "raft" ? BoatDesign.Raft : BoatDesign.Canoe, float.Parse(args[3], Inv), 90f, 0).ToString());
        if (what == "all" || what == "sail") Sails(md);
        File.WriteAllText(Path.Combine(folder, "numbers.md"), md.ToString());
        System.Console.WriteLine(md.ToString());
        return 0;
    }

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => true;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => Rest.SitHigh;
    }

    const float Dt = CoreBody.PhysicsStep, Held = 180f, Settle = 8f, StartsApart = 60f;
    const int Starts = 2;
    static readonly float[] Levels = { 3f, 4f, 5f, 6f };

    static OpenSea Sea(float level, out SeaWeather w)
    {
        QuickRun.SwellSaid(out w);
        w.windStrength = level;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        return new OpenSea(waves) { strength = level };
    }

    static (float strain, bool over, float strength) HeldPair(BoatDesign d, float level, float turn, int start)
    {
        var sea = Sea(level, out var w);
        float swellYaw = Mathf.Atan2(-w.swellToward.x, -w.swellToward.y) * Mathf.Rad2Deg;
        var boat = new CoreBoat(d, sea, Vector3.zero, swellYaw + turn);
        var hull = boat.Lash(d, new Vector3(d.beam, 0f, 0f), LashPlan.MostBeams);
        boat.beamStrength = LashPlan.Strength(800f, d, hull.at.x);
        boat.crew.Add(new Hand { Place = new Vector3(0f, 0f, -d.length * 0.25f) });
        boat.Weigh();
        boat.time = QuickRun.TourClock + start * StartsApart;
        boat.wind = w.Wind;
        boat.step.Sail.set = 0f;
        boat.body.freezeYaw = true;
        boat.LayOnSea();
        int settle = Mathf.RoundToInt(Settle / Dt), steps = Mathf.RoundToInt(Held / Dt);
        for (int i = 0; i < settle; i++) boat.Tick(Dt);
        boat.mostStrain = 0f;
        boat.step.Bilge.Empty();
        bool over = false;
        for (int i = 0; i < steps; i++)
        {
            boat.bailing = boat.step.Bilge.Fill > 0.01f ? 1 : 0;
            boat.Tick(Dt);
            if (boat.body.Up.y < 0.17f) { over = true; break; }
        }
        return (boat.mostStrain, over, boat.beamStrength);
    }

    static void Pairs(StringBuilder md)
    {
        var designs = new[] { BoatDesign.Canoe, BoatDesign.Raft };
        var turns = new (string name, float turn)[] { ("abeam", 90f), ("on the quarter", 135f), ("astern", 180f) };
        var jobs = new List<(int d, float level, int h, int s)>();
        for (int d = 0; d < designs.Length; d++)
            foreach (float l in Levels)
                for (int h = 0; h < turns.Length; h++)
                    for (int s = 0; s < Starts; s++) jobs.Add((d, l, h, s));
        var got = new Dictionary<(int, float, int, int), (float strain, bool over, float strength)>();
        Parallel.ForEach(jobs, j =>
        {
            var r = HeldPair(designs[j.d], j.level, turns[j.h].turn, j.s);
            lock (got) got[j] = r;
        });
        md.AppendLine("## Two hulls lashed side by side, held in a sea (the core)").AppendLine();
        md.AppendLine(string.Format(Inv, "Four beams as the game lashes them, their strength `LashPlan.Strength(800, ...)`: two dugouts {0:0} N m, two log rafts {1:0} N m. Held {2:0} s at each heading to the swell, sail down, one bailing, from {3} starts {4:0} s apart. Each cell: the most strain on a beam as a share of its strength (1 snaps it), the most of the {3} starts; the greatest at any heading last.",
            got[(0, Levels[0], 0, 0)].strength, got[(1, Levels[0], 0, 0)].strength, Held, Starts, StartsApart)).AppendLine();
        md.AppendLine("| pair | wind level | " + string.Join(" | ", turns.Select(t => t.name)) + " | most | over |").AppendLine("|---|---|" + string.Concat(Enumerable.Repeat("---|", turns.Length + 2)));
        for (int d = 0; d < designs.Length; d++)
            foreach (float l in Levels)
            {
                var cells = Enumerable.Range(0, turns.Length).Select(h => Enumerable.Range(0, Starts).Max(s => got[(d, l, h, s)].strain)).ToList();
                int over = jobs.Count(j => j.d == d && j.level == l && got[j].over);
                md.AppendLine(string.Format(Inv, "| two {0}s | {1:0} | {2} | {3:0.00} | {4} |", designs[d].name.ToLowerInvariant(), l, string.Join(" | ", cells.Select(c => c.ToString("0.00", Inv))), cells.Max(), over == 0 ? "" : over + " of " + turns.Length * Starts));
            }
        md.AppendLine();
    }

    static (float knots, bool broken, bool over) Ran(SailCloth cloth, float level, int start)
    {
        var sea = Sea(level, out var w);
        var d = BoatDesign.Raft;
        var boat = new CoreBoat(d, sea, Vector3.zero, 0f);
        boat.crew.Add(new Hand { Place = new Vector3(0f, 0f, -d.length * 0.3f) });
        boat.Fit(cloth);
        boat.step.Sail.set = 1f;
        boat.Weigh();
        boat.time = QuickRun.TourClock + start * StartsApart;
        boat.wind = w.Wind;
        boat.body.freezeYaw = true;
        boat.LayOnSea();
        int settle = Mathf.RoundToInt(60f / Dt), steps = Mathf.RoundToInt(120f / Dt);
        for (int i = 0; i < settle; i++) boat.Tick(Dt);
        float from = boat.body.position.z;
        bool over = false;
        for (int i = 0; i < steps; i++)
        {
            boat.bailing = 0;
            boat.Tick(Dt);
            over |= boat.body.Up.y < 0.17f;
        }
        return ((boat.body.position.z - from) / 120f * 1.94384f, boat.step.MastBroken, over);
    }

    static void Sails(StringBuilder md)
    {
        var levels = new[] { 1f, 2f, 3f, 4f, 5f, 6f };
        var jobs = new List<(int c, float level, int s)>();
        for (int c = 0; c < 2; c++)
            foreach (float l in levels)
                for (int s = 0; s < Starts; s++) jobs.Add((c, l, s));
        var got = new Dictionary<(int, float, int), (float knots, bool broken, bool over)>();
        Parallel.ForEach(jobs, j =>
        {
            var r = Ran(j.c == 0 ? SailCloth.Own : SailCloth.Woven, j.level, j.s);
            lock (got) got[j] = r;
        });
        var d = BoatDesign.Raft;
        md.AppendLine("## The raft running before the wind, her own sail and the woven one (the core)").AppendLine();
        md.AppendLine(string.Format(Inv, "Her heading held downwind, sail full, 60 s to settle, then 120 s measured, from {0} starts. The mast holds {1:0} N m under her own sail and {2:0} N m under the woven one ({3:0.0} times her sail's area).",
            Starts, d.MastStrengthUnder(SailCloth.Own), d.MastStrengthUnder(SailCloth.Woven), BoatDesign.WovenSailShare)).AppendLine();
        md.AppendLine("| wind level | own sail (knots) | woven sail (knots) | woven over own | mast broken (own / woven, of " + Starts + ") | over (own / woven) |").AppendLine("|---|---|---|---|---|---|");
        foreach (float l in levels)
        {
            float own = Enumerable.Range(0, Starts).Average(s => got[(0, l, s)].knots), woven = Enumerable.Range(0, Starts).Average(s => got[(1, l, s)].knots);
            int ob = Enumerable.Range(0, Starts).Count(s => got[(0, l, s)].broken), wb = Enumerable.Range(0, Starts).Count(s => got[(1, l, s)].broken);
            int oo = Enumerable.Range(0, Starts).Count(s => got[(0, l, s)].over), wo = Enumerable.Range(0, Starts).Count(s => got[(1, l, s)].over);
            md.AppendLine(string.Format(Inv, "| {0:0} | {1:0.00} | {2:0.00} | {3:+0%;-0%} | {4} / {5} | {6} / {7} |", l, own, woven, woven / Mathf.Max(own, 0.01f) - 1f, ob, wb, oo, wo));
        }
        md.AppendLine();
    }
}
