// #1330: the village canoe held (QuickRun.HeldInACrossing's holds) and sailed at each heading to the swell, each boom's largest and mean strain by the sum the game has and by the sum with the float's twist, side by side.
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
    const float Dt = CoreBody.PhysicsStep;

    static readonly (string name, float turn)[] Headings =
    {
        ("ahead", 0f), ("bow, float to lee", 45f), ("abeam, float to lee", 90f), ("quarter, float to lee", 135f), ("astern", 180f),
        ("quarter, float to weather", -135f), ("abeam, float to weather", -90f), ("bow, float to weather", -45f),
    };
    static readonly int[] Quartering = { 1, 3, 5, 7 };
    static readonly float[] Winds = { 2.5f, 3f };

    sealed class Hold
    {
        public int heading, start;
        public float wind, roll, apart, gameMost, evenMost, evenMean, foreMost, foreMean, aftMost, aftMean, liftMean, twistMean, creakEven, creakTwist, knots;
        public bool sailed, over;
        public float Most => Mathf.Max(foreMost, aftMost);
        public float Mean => Mathf.Max(foreMean, aftMean);
    }

    static Hold Run(int heading, float wind, int start, bool sailed)
    {
        QuickRun.SwellSaid(out var weather);
        weather.windStrength = wind;
        weather.gusts = 0f;
        weather.windToward = sailed ? weather.swellToward : new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, weather);
        var sea = new OpenSea(waves) { strength = wind };
        float yaw = Mathf.Atan2(-weather.swellToward.x, -weather.swellToward.y) * Mathf.Rad2Deg + Headings[heading].turn;
        var boat = QuickRun.SeatedCanoe(sea, Vector3.zero, yaw, true);
        boat.time = QuickRun.TourClock + start * QuickRun.CrestStartsApart;
        boat.wind = weather.Wind;
        boat.step.Sail.set = sailed ? 1f : 0f;
        boat.body.freezeYaw = !sailed;
        var want = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        var trial = new BoomTwistTrial(boat);
        var h = new Hold { heading = heading, wind = wind, start = start, sailed = sailed };
        int bailers = wind > 2.5f || sailed ? 1 : 0;
        for (int i = 0; i < Mathf.RoundToInt((sailed ? 30f : QuickRun.CrestSettle) / Dt); i++)
        {
            if (sailed) Steer(boat, want);
            trial.Tick(Dt);
        }
        boat.step.Bilge.Empty();
        boat.mostStrain = 0f;
        int steps = Mathf.RoundToInt(QuickRun.CrestHeld / Dt);
        double rr = 0, even = 0, fore = 0, aft = 0, lift = 0, twist = 0;
        var from = boat.body.position;
        float full = boat.beamStrength;
        for (int i = 0; i < steps; i++)
        {
            QuickRun.Hands(boat, boat.step.Bilge.Fill > 0.01f ? bailers : 0);
            float roll = Mathf.Atan2(boat.body.Right.y, boat.body.Up.y) * Mathf.Rad2Deg;
            rr += roll * roll;
            if (sailed) Steer(boat, want);
            trial.Tick(Dt);
            if (boat.body.Up.y < 0.17f) h.over = true;
            float e = trial.evenLoad / full, f = trial.loads[0] / full, a = trial.loads[1] / full;
            h.evenMost = Mathf.Max(h.evenMost, e);
            h.foreMost = Mathf.Max(h.foreMost, f);
            h.aftMost = Mathf.Max(h.aftMost, a);
            even += e;
            fore += f;
            aft += a;
            lift += trial.lift / full;
            twist += trial.twist / full;
            if (e >= StrainSign.BeamSignFrom) h.creakEven += Dt;
            if (Mathf.Max(f, a) >= StrainSign.BeamSignFrom) h.creakTwist += Dt;
        }
        var moved = boat.body.position - from;
        moved.y = 0f;
        h.knots = moved.magnitude / QuickRun.CrestHeld * 1.94384f;
        h.roll = (float)System.Math.Sqrt(rr / steps);
        h.gameMost = boat.mostStrain;
        h.apart = trial.mostApart;
        h.evenMean = (float)(even / steps);
        h.foreMean = (float)(fore / steps);
        h.aftMean = (float)(aft / steps);
        h.liftMean = (float)(lift / steps);
        h.twistMean = (float)(twist / steps);
        return h;
    }

    static void Steer(CoreBoat b, Vector3 want)
    {
        b.step.Sail.sheet = Mathf.MoveTowards(b.step.Sail.sheet, b.step.Sail.BestSheet(), 40f * Dt);
        var fwd = Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
        float error = Vector3.SignedAngle(fwd, want, Vector3.up);
        b.steer = Mathf.Clamp(error / 25f - b.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
    }

    static string F(string f, params object[] a) => string.Format(Inv, f, a);

    public static void Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "held", folder = args.Length > 1 ? args[1] : ".";
        int starts = args.Length > 2 ? int.Parse(args[2], Inv) : QuickRun.CrestTries;
        Directory.CreateDirectory(folder);
        bool sailed = what == "sailed";
        var headings = Enumerable.Range(0, Headings.Length).Where(h => !sailed || Mathf.Abs(Headings[h].turn) > 30f);
        var jobs = (from w in Winds from h in headings from s in Enumerable.Range(0, starts) select (h, w, s)).ToArray();
        var holds = new Hold[jobs.Length];
        Parallel.For(0, jobs.Length, i => holds[i] = Run(jobs[i].h, jobs[i].w, jobs[i].s, sailed));
        if (!sailed)
        {
            var kept = QuickRun.HeldInACrossing(true, 3, 2.5f, 0);
            var mine = holds.First(h => h.heading == 3 && h.start == 0 && h.wind == 2.5f);
            System.Console.WriteLine(F("check: QuickRun.HeldInACrossing on the quarter rolls {0:0.0000} deg rms, this hold {1:0.0000}", kept.rollRms, mine.roll));
        }
        System.Console.WriteLine(F("check: the second float's push is never more than {0:0.0000} N from the game's; the copy of the game's strain never more than {1:0.000000} from it", holds.Max(h => h.apart), holds.Max(h => Mathf.Abs(h.evenMost - h.gameMost))));
        var csv = new StringBuilder("wind,heading,start_s,game_most,game_mean,fore_most,fore_mean,aft_most,aft_mean,lift_mean,twist_mean,creak_game_s,creak_twist_s,roll_rms,knots,over\n");
        foreach (var h in holds)
            csv.Append(F("{0:0.0},\"{1}\",{2:0},{3:0.000},{4:0.000},{5:0.000},{6:0.000},{7:0.000},{8:0.000},{9:0.000},{10:0.000},{11:0.0},{12:0.0},{13:0.00},{14:0.00},{15}\n",
                h.wind, Headings[h.heading].name, h.start * QuickRun.CrestStartsApart, h.evenMost, h.evenMean, h.foreMost, h.foreMean, h.aftMost, h.aftMean, h.liftMean, h.twistMean, h.creakEven, h.creakTwist, h.roll, h.knots, h.over ? 1 : 0));
        File.WriteAllText(Path.Combine(folder, what + ".csv"), csv.ToString());
        foreach (float w in Winds)
        {
            System.Console.WriteLine(F("\nwind level {0:0.0}, {1}, {2} starts\n", w, what, starts));
            System.Console.WriteLine("| heading to the swell | the game's sum, largest (mean) | fore boom, largest (mean) | aft boom, largest (mean) | mean lift / mean twist | seconds creaking in 3 min, game / twist | holds reaching 1, game / twist |");
            System.Console.WriteLine("|---|---|---|---|---|---|---|");
            foreach (var g in holds.Where(h => h.wind == w).GroupBy(h => h.heading))
                System.Console.WriteLine(F("| {0} | {1:0.00} ({2:0.000}) | {3:0.00} ({4:0.000}) | {5:0.00} ({6:0.000}) | {7:0.000} / {8:0.000} | {9:0.0} / {10:0.0} | {11} / {12} |", Headings[g.Key].name,
                    g.Max(h => h.evenMost), g.Average(h => h.evenMean), g.Max(h => h.foreMost), g.Average(h => h.foreMean), g.Max(h => h.aftMost), g.Average(h => h.aftMean), g.Average(h => h.liftMean), g.Average(h => h.twistMean),
                    g.Average(h => h.creakEven), g.Average(h => h.creakTwist), g.Count(h => h.evenMost >= 1f), g.Count(h => h.Most >= 1f)));
            var by = holds.Where(h => h.wind == w).GroupBy(h => h.heading).ToArray();
            string Order(System.Func<IGrouping<int, Hold>, float> of) => string.Join(" > ", by.OrderByDescending(of).Select(g => F("{0} {1:0.000}{2}", Headings[g.Key].name, of(g), Quartering.Contains(g.Key) ? "*" : "")));
            System.Console.WriteLine("\nheadings by the heaviest boom's largest strain, each hold's averaged over the starts (* quartering)");
            System.Console.WriteLine("- the game's sum: " + Order(g => g.Average(h => h.evenMost)));
            System.Console.WriteLine("- with the twist: " + Order(g => g.Average(h => h.Most)));
            System.Console.WriteLine("headings by the heaviest boom's mean strain");
            System.Console.WriteLine("- the game's sum: " + Order(g => g.Average(h => h.evenMean)));
            System.Console.WriteLine("- with the twist: " + Order(g => g.Average(h => h.Mean)));
        }
    }
}
