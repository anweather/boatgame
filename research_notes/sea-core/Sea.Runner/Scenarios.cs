using System;
using System.Collections.Generic;
using System.Linq;

namespace Sea.Runner
{
    /// <summary>A scenario's numbers, by name.</summary>
    public sealed class Result
    {
        public string Scenario;
        public string Boat;
        public readonly SortedDictionary<string, double> Metrics = new SortedDictionary<string, double>();
        public readonly SortedDictionary<string, bool> Flags = new SortedDictionary<string, bool>();

        public double this[string key]
        {
            get => Metrics[key];
            set => Metrics[key] = Math.Round(value, 3);
        }

        public override string ToString() =>
            $"{Scenario} {Boat}: " + string.Join(", ", Metrics.Select(m => $"{m.Key}={m.Value}"))
            + (Flags.Count > 0 ? "; " + string.Join(", ", Flags.Select(f => $"{f.Key}={f.Value}")) : "");
    }

    /// <summary>A ridge rising from deep water: a reef across the way, its top <c>top</c> below the mean sea level.</summary>
    public sealed class Reef : ISeabed
    {
        public double X = 20, Width = 4, Top = -0.4;

        public double Height(double x, double z) => Math.Abs(x - X) < Width / 2 ? Top : -30;
    }

    /// <summary>
    /// The scenarios that say whether the water and the boats behave: each puts a boat on a
    /// sea, runs it on a fixed step and measures. The tests (Sea.Tests) hold them to what the
    /// design says each boat should do; the runner prints them for tuning.
    /// </summary>
    public static class Scenarios
    {
        public const double Dt = 0.01;

        public static SeaRules SeaRules => cachedSea ??= RulesFile.Sea();
        public static BoatsRules BoatRules => cachedBoats ??= RulesFile.Boats();
        static SeaRules cachedSea;
        static BoatsRules cachedBoats;

        public static IEnumerable<string> BoatIds => BoatRules.boats.Select(b => b.id);

        public static Boat Make(string id, int crew = 99)
        {
            var r = BoatRules.boats.First(b => b.id == id);
            return new Boat(r, SeaRules, BoatRules.crew, crew);
        }

        /// <summary>Runs the boat for <paramref name="seconds"/>, calling <paramref name="each"/> before every step.</summary>
        public static void Run(Boat boat, SeaState sea, double seconds, Action<double> each = null, double start = 0)
        {
            int steps = (int)Math.Round(seconds / Dt);
            for (int i = 0; i < steps; i++)
            {
                double t = start + i * Dt;
                each?.Invoke(t);
                boat.Step(sea, t, Dt);
            }
        }

        /// <summary>Holds a heading with the rudder (and the paddles' turn, for boats without one).</summary>
        public static void Steer(Boat boat, double heading)
        {
            double err = Wrap(heading - boat.Heading);
            double yaw = boat.Body.AngularVelocity.Y * 180 / Math.PI;
            // Heading grows toward +Z, which is a turn about -Y.
            double turn = Math.Max(-1, Math.Min(1, err / 25 + yaw / 15));
            boat.Controls.Rudder = turn;
            boat.Controls.PaddleTurn = turn;
        }

        /// <summary>
        /// A sail hand who knows the boat: leans the crew out to windward as it heels, and eases
        /// the sail (spilling wind) once the heel passes <paramref name="comfort"/> degrees,
        /// until at twice that the sail is all but spilled.
        /// </summary>
        public static void Hand(Boat boat, double comfort = 15)
        {
            double heel = boat.Heel;
            boat.Controls.Lean = -Math.Max(-1, Math.Min(1, heel / comfort));
            double over = Math.Abs(heel) - comfort;
            boat.Controls.Sail = over <= 0 ? 1 : Math.Max(0.1, 1 - over / comfort);
        }

        public static double Wrap(double degrees)
        {
            double d = (degrees + 180) % 360;
            if (d < 0) d += 360;
            return d - 180;
        }

        // ---- The scenarios ----

        /// <summary>Dropped on a calm sea with its full crew: where it floats, and how still it comes to rest.</summary>
        public static Result Settle(string id)
        {
            var boat = Make(id);
            var sea = new SeaState(SeaRules, 0, 0);
            boat.Place(0, 0, 0, 0.2);
            Run(boat, sea, 30);
            var r = new Result { Scenario = "settle", Boat = id };
            r["mass_kg"] = boat.Body.Mass;
            r["displaced_kg"] = boat.DisplacedVolume * SeaRules.waterDensity;
            // The gunwale's height above the water, midship.
            var gunwale = boat.Body.ToWorld(-boat.CentreOfMass);
            r["freeboard_m"] = gunwale.Y - sea.Height(gunwale.X, gunwale.Z, 30);
            r["heel_deg"] = boat.Heel;
            r["hold_m3"] = boat.HoldVolume;
            r["water_m3"] = boat.Water;
            return r;
        }

        /// <summary>Tipped 15° and let go in a calm: does it come back, and how fast does it roll.</summary>
        public static Result Roll(string id)
        {
            var boat = Make(id);
            var sea = new SeaState(SeaRules, 0, 0);
            boat.Place(0, 0, 0);
            Run(boat, sea, 20);
            boat.Body.Orientation = Quat.FromAxisAngle(Vec3.Forward, -15 * Math.PI / 180) * boat.Body.Orientation;
            double t0 = 20, lastCross = -1, period = 0;
            double prev = boat.Heel;
            int crossings = 0;
            double maxAfter = 0;
            Run(boat, sea, 20, t =>
            {
                double h = boat.Heel;
                if (Math.Sign(h) != Math.Sign(prev) && prev != 0)
                {
                    if (lastCross >= 0 && crossings < 3) period += (t - lastCross) * 2;
                    lastCross = t;
                    crossings++;
                }
                if (t > t0 + 15) maxAfter = Math.Max(maxAfter, Math.Abs(h));
                prev = h;
            }, t0);
            var r = new Result { Scenario = "roll", Boat = id };
            r["roll_period_s"] = crossings > 1 ? period / Math.Min(crossings - 1, 2) : 0;
            r["heel_after_15s_deg"] = maxAfter;
            r.Flags["rights_itself"] = !boat.Capsized && maxAfter < 5;
            return r;
        }

        /// <summary>The whole crew paddling ahead on a calm, for a minute.</summary>
        public static Result Paddle(string id)
        {
            var boat = Make(id);
            var sea = new SeaState(SeaRules, 0, 0);
            boat.Place(0, 0, 0);
            boat.Controls.Paddle = 1;
            Run(boat, sea, 60, _ => Steer(boat, 0));
            var r = new Result { Scenario = "paddle", Boat = id };
            r["speed_ms"] = boat.Speed;
            r["distance_m"] = boat.Body.Position.X;
            return r;
        }

        /// <summary>
        /// Sailing in a fresh wind at <paramref name="offWind"/> degrees off where the wind comes from,
        /// for two minutes: speed, leeway and how fast it gains to windward (velocity made good).
        /// </summary>
        public static Result Sail(string id, double offWind, int strength = 2)
        {
            var boat = Make(id);
            // The wind comes from +X (0°); the boat heads offWind degrees off it.
            var sea = new SeaState(SeaRules, strength, 0);
            boat.Place(0, 0, offWind);
            double maxHeel = 0;
            Run(boat, sea, 120, t =>
            {
                Steer(boat, offWind);
                Hand(boat);
                if (t > 30) maxHeel = Math.Max(maxHeel, Math.Abs(boat.Heel));
            });
            var v = boat.Body.Velocity.Flat;
            var bow = boat.Body.Orientation.Rotate(Vec3.Forward).Flat.Normalized();
            var r = new Result { Scenario = $"sail_{offWind:0}", Boat = id };
            r["speed_ms"] = v.Length;
            // Upwind is toward +X here.
            r["upwind_ms"] = boat.Body.Position.X / 120;
            r["leeway_deg"] = v.Length > 0.05 ? Math.Acos(Math.Max(-1, Math.Min(1, Vec3.Dot(v.Normalized(), bow)))) * 180 / Math.PI : 0;
            r["heel_max_deg"] = maxHeel;
            r.Flags["capsized"] = boat.Capsized;
            r.Flags["rig_broken"] = boat.Sail.Broken;
            return r;
        }

        /// <summary>The best it can do to windward: the best velocity made good over a range of headings.</summary>
        public static Result Windward(string id)
        {
            var best = double.NegativeInfinity;
            double bestAngle = 0;
            foreach (double a in new double[] { 45, 60, 75, 90 })
            {
                var s = Sail(id, a);
                if (s["upwind_ms"] > best)
                {
                    best = s["upwind_ms"];
                    bestAngle = a;
                }
            }
            var r = new Result { Scenario = "windward", Boat = id };
            r["best_upwind_ms"] = best;
            r["best_angle_deg"] = bestAngle;
            return r;
        }

        /// <summary>
        /// Three minutes in a sea of <paramref name="strength"/> with the sail down. Lying beam on,
        /// every crew member but the helm bails. Head to sea (<paramref name="headToSea"/>), the
        /// sea anchor is out if the boat has one, half the rest paddle gently to hold the bow into
        /// the waves and the others bail: what seamanship says to do. Does it swamp, capsize or
        /// ride it out?
        /// </summary>
        public static Result Weather(string id, int strength, bool headToSea = false)
        {
            var boat = Make(id);
            var sea = new SeaState(SeaRules, strength, 0);
            boat.Place(0, 0, headToSea ? 0 : 90);
            boat.Controls.Sail = 0;
            int hands = Math.Max(0, boat.Crew - 1);
            boat.Controls.Bailers = headToSea ? hands / 2 : hands;
            boat.Controls.Paddle = headToSea ? 0.5 : 0;
            boat.Controls.Drogue = headToSea;
            double maxHeel = 0, maxWater = 0, swampedAt = -1, capsizedAt = -1, awash = 0;
            Run(boat, sea, 180, t =>
            {
                if (headToSea) Steer(boat, 0);
                awash += boat.Awash * Dt / 180;
                maxHeel = Math.Max(maxHeel, Math.Abs(boat.Heel));
                maxWater = Math.Max(maxWater, boat.Water);
                if (swampedAt < 0 && boat.Swamped) swampedAt = t;
                if (capsizedAt < 0 && boat.Capsized) capsizedAt = t;
            });
            var r = new Result { Scenario = $"weather_{strength}" + (headToSea ? "_head" : "_beam"), Boat = id };
            r["heel_max_deg"] = maxHeel;
            r["water_max_m3"] = maxWater;
            r["water_fraction"] = boat.HoldVolume > 0 ? maxWater / boat.HoldVolume : 0;
            r["swamped_at_s"] = swampedAt;
            r["capsized_at_s"] = capsizedAt;
            r["awash_mean"] = awash;
            r.Flags["swamped"] = swampedAt >= 0;
            r.Flags["capsized"] = capsizedAt >= 0;
            return r;
        }

        /// <summary>Paddled at a reef whose top is <paramref name="reefTop"/> under the surface; then left to fill, no one bailing.</summary>
        public static Result Grounding(string id, double reefTop)
        {
            var boat = Make(id);
            var sea = new SeaState(SeaRules, 0, 0) { Seabed = new Reef { X = 25, Top = reefTop } };
            boat.Place(0, 0, 0);
            boat.Controls.Paddle = 1;
            double hitSpeed = 0;
            Run(boat, sea, 40, t =>
            {
                Steer(boat, 0);
                if (boat.Holes.Count == 0) hitSpeed = boat.Speed;
            });
            boat.Controls.Paddle = 0;
            double swampedAt = -1;
            Run(boat, sea, 300, t => { if (swampedAt < 0 && boat.Swamped) swampedAt = t; }, 40);
            var r = new Result { Scenario = "grounding", Boat = id };
            r["speed_at_reef_ms"] = hitSpeed;
            r["holes"] = boat.Holes.Count;
            r["swamped_after_s"] = swampedAt < 0 ? -1 : swampedAt - 40;
            r["water_m3"] = boat.Water;
            r.Flags["holed"] = boat.Holes.Count > 0;
            return r;
        }
    }
}
