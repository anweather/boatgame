using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The raft and the ship in the core, sailed in a fresh wind until a storm's wind takes them: today's (rising with the rain, its direction kept) and the trial front's (rising in a few seconds, turned), her sails left up or let down at a set moment from the wind's first rise; how far she heels, whether she goes over and whether her mast breaks.
public static class BoatsTrial
{
    const float Dt = CoreBody.PhysicsStep, Settle = 12f, Before = 4f, Watch = 60f, Over = 75f, FreshLevel = 2f, StormGusts = 0.7f;

    public static readonly float[] Drops = { 0f, 5f, 10f, 20f, 30f };
    public static readonly float[] Courses = { 60f, 90f, 135f };
    public static readonly float[] Turns = { -90f, 0f, 90f };

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High { get; set; } = BoatWeight.CrewHigh;
    }

    public struct Fate
    {
        public float heel;
        public bool over, broken;
        public float at;
    }

    static CoreBoat Afloat(bool ship, OpenSea sea, float yaw)
    {
        var d = ship ? BoatDesign.Ship : BoatDesign.Raft;
        var b = new CoreBoat(d, sea, Vector3.zero, yaw);
        b.crew.Add(new Hand { Place = ship ? ShipPlan.Helm : new Vector3(0f, -d.deckBelow, -d.length * 0.4f), HasTiller = true });
        b.LayOnSea();
        return b;
    }

    public static Fate Sail(bool ship, float course, float rise, float turn, float level, float drop, int start)
    {
        var w = SeaWeather.Default;
        w.windStrength = FreshLevel;
        w.windToward = new Vector2(0f, 1f);
        w.gusts = 0.15f;
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        var want = Quaternion.Euler(0f, course, 0f) * new Vector3(0f, 0f, -1f);
        var boat = Afloat(ship, new OpenSea(waves) { strength = w.windStrength }, Mathf.Atan2(want.x, want.z) * Mathf.Rad2Deg);
        boat.time = QuickRun.TourClock + start * 211.0;
        var gusts = new WindGusts();
        float share = 0f;
        var felt = w;
        boat.windAt = p =>
        {
            gusts.Set(QuickRun.Seed, boat.time);
            return felt.Wind * gusts.At(p, felt.gusts);
        };
        boat.step.SetAll(1f);
        var fate = new Fate { at = -1f };
        int steps = Mathf.RoundToInt((Settle + Before + Watch) / Dt);
        for (int i = 0; i < steps; i++)
        {
            float t = i * Dt - Settle - Before;
            share = Mathf.SmoothStep(0f, 1f, t / rise);
            felt.windStrength = Mathf.Lerp(FreshLevel, level, share);
            felt.gusts = Mathf.Lerp(0.15f, StormGusts, share);
            float a = turn * share * Mathf.Deg2Rad;
            felt.windToward = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            var fwd = Vector3.ProjectOnPlane(boat.body.Forward, Vector3.up).normalized;
            float error = Vector3.SignedAngle(fwd, want, Vector3.up), yawRate = boat.body.angularVelocity.y * Mathf.Rad2Deg;
            boat.steer = Mathf.Clamp(error / 25f - yawRate / 40f, -1f, 1f);
            foreach (var sail in boat.step.Sails)
            {
                sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * Dt);
                if (t >= drop) sail.set = Mathf.MoveTowards(sail.set, 0f, WheelOrders.HaulRate * Dt);
            }
            boat.bailing = boat.step.Bilge.Fill > 0.01f ? 1 : 0;
            boat.Tick(Dt);
            if (t < 0f) continue;
            fate.heel = Mathf.Max(fate.heel, boat.Heel);
            if (boat.step.MastBroken && !fate.broken)
            {
                fate.broken = true;
                if (fate.at < 0f) fate.at = t;
            }
            if (boat.Heel < Over) continue;
            fate.over = true;
            if (fate.at < 0f) fate.at = t;
            break;
        }
        return fate;
    }

    public static IEnumerable<string> Table(bool ship)
    {
        yield return "| boat | the wind | the storm | runs | heel at most, median (worst) | mast broken | gone over | first harm, median | of those harmed, still harmed when the sails come down from the first rise | 5 s after | 10 s | 20 s | 30 s |";
        yield return "|---|---|---|---|---|---|---|---|---|---|---|---|---|";
        foreach (bool front in new[] { false, true })
            foreach (var (name, size) in new[] { ("light, 0.2", 0.2f), ("middling, 0.55", 0.55f), ("great, 0.9", 0.9f) })
            {
                float level = WeatherHere.StormWind(size), speed = Storms.Speed(size);
                float rise = front ? GustFrontTrial.RiseMetres / speed : 0.75f * 2f * Storms.RainEdge / speed;
                var cases = (from c in Courses from turn in front ? Turns : new[] { 0f } select (c, turn)).ToArray();
                var up = new Fate[cases.Length];
                Parallel.For(0, cases.Length, k => up[k] = Sail(ship, cases[k].c, rise, cases[k].turn, level, float.PositiveInfinity, 0));
                var harmed = Enumerable.Range(0, cases.Length).Where(k => up[k].at >= 0f).ToArray();
                var still = new bool[Drops.Length, Mathf.Max(harmed.Length, 1)];
                Parallel.For(0, Drops.Length * harmed.Length, k =>
                {
                    int d = k / harmed.Length, h = k % harmed.Length;
                    var (c, turn) = cases[harmed[h]];
                    still[d, h] = up[harmed[h]].at > Drops[d] ? Sail(ship, c, rise, turn, level, Drops[d], 0).at >= 0f : true;
                });
                var heels = up.Select(f => f.heel).OrderBy(x => x).ToArray();
                var at = harmed.Select(k => up[k].at).OrderBy(x => x).ToArray();
                yield return $"| {(ship ? "ship" : "raft")} | {(front ? "the trial front, up in " : "today, up in ")}{rise:0} s | {name} (level {level:0.0}, {SeaWeather.Table(SeaWeather.Speeds, level):0} m/s) | {cases.Length} | {heels[heels.Length / 2]:0} ({heels[^1]:0}) | {up.Count(f => f.broken)} | {up.Count(f => f.over)} | {(at.Length > 0 ? at[at.Length / 2].ToString("0") + " s" : "none")} | "
                    + string.Join(" | ", Enumerable.Range(0, Drops.Length).Select(d => harmed.Length == 0 ? "" : Enumerable.Range(0, harmed.Length).Count(h => still[d, h]).ToString())) + " |";
            }
    }
}
