// How much water the ship needs ahead of her stem (#1696): the game's whole ship on its own sea, let go at a speed toward a reef, then turned with the wheel hard over, or stopped with the sails furled and every oar backed; how far ahead of where her stem was her stem ever gets.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class ShipRuns
{
    public const float Knot = 0.514444f, Longest = 120f, Off = 150f;
    static float Dt => CoreBody.PhysicsStep;

    public enum Doing { Turn, TurnRowing, TurnAndFurl, TurnWithOars, TurnWithOarsAndFurl, Stop }

    public readonly struct Went
    {
        public readonly float past45, past90, farthest, seconds, from;

        public Went(float past45, float past90, float farthest, float seconds, float from)
        {
            this.past45 = past45;
            this.past90 = past90;
            this.farthest = farthest;
            this.seconds = seconds;
            this.from = from;
        }
    }

    static float Yaw(CoreBoat s) => Mathf.Atan2(s.body.Forward.x, s.body.Forward.z) * Mathf.Rad2Deg;

    static Vector3 Stem(CoreBoat s) => s.body.position + s.body.Forward * ShipPlan.Bow;

    static CoreBoat Laid(float wind, SailOrder order, float clock)
    {
        QuickRun.SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        var ship = new CoreBoat(BoatDesign.Ship, new OpenSea(waves) { strength = wind }, Vector3.zero, 180f - Off);
        ship.LayOnSea();
        ship.time = QuickRun.TourClock + clock;
        ship.wind = w.Wind;
        ship.step.Orders.Want(WheelOrders.SetOf(order));
        ship.step.SetAll(WheelOrders.SetOf(order));
        return ship;
    }

    static void Steer(CoreBoat ship, float want)
    {
        float error = Mathf.DeltaAngle(Yaw(ship), want);
        ship.steer = Mathf.Clamp(error / 25f - ship.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
    }

    static List<QuickRun.Rower> Crewed(CoreBoat ship, int rowing)
    {
        ship.crew.Clear();
        ship.crew.Add(new QuickRun.WheelHand { Place = ShipPlan.Helm });
        var rowers = Enumerable.Range(0, rowing).Select(i => new QuickRun.Rower { Place = ShipPlan.RowingPlaces[i] }).ToList();
        ship.crew.AddRange(rowers);
        return rowers;
    }

    public static float Settled(float wind, SailOrder order, int rowing)
    {
        var ship = Laid(wind, order, 0f);
        foreach (var r in Crewed(ship, rowing)) r.OarPort = r.OarStarboard = 1f;
        ship.body.velocity = ship.body.Forward * 2f;
        double sum = 0;
        int n = 0;
        for (float t = 0f; t < 120f; t += Dt)
        {
            Steer(ship, 180f - Off);
            ship.Tick(Dt);
            if (t < 60f) continue;
            sum += new Vector2(ship.body.velocity.x, ship.body.velocity.z).magnitude;
            n++;
        }
        return (float)(sum / n) / Knot;
    }

    public static Went Run(float knots, float wind, SailOrder order, Doing doing, int rowing, float clock)
    {
        var ship = Laid(wind, order, clock);
        var rowers = Crewed(ship, rowing);
        float heading = 180f - Off;
        for (float t = 0f; t < 8f; t += Dt)
        {
            var flat = ship.body.Forward;
            flat.y = 0f;
            var v = flat.normalized * (knots * Knot);
            ship.body.velocity = new Vector3(v.x, ship.body.velocity.y, v.z);
            Steer(ship, heading);
            ship.Tick(Dt);
        }
        var ahead = ship.body.Forward;
        ahead.y = 0f;
        ahead = ahead.normalized;
        var from = Stem(ship);
        float began = Yaw(ship), last = began, turned = 0f, farthest = 0f, past45 = float.NaN, past90 = float.NaN;
        if (doing is Doing.Stop or Doing.TurnAndFurl or Doing.TurnWithOarsAndFurl) ship.step.Orders.Want(0f);
        for (float t = 0f; t < Longest; t += Dt)
        {
            ship.steer = doing == Doing.Stop ? 0f : 1f;
            foreach (var r in rowers) (r.OarPort, r.OarStarboard) = doing == Doing.Stop ? (-1f, -1f) : doing == Doing.TurnRowing ? (1f, 1f) : (1f, -1f);
            ship.bailing = ship.step.Bilge.Fill > 0.01f ? 1 : 0;
            ship.Tick(Dt);
            float now = Yaw(ship);
            turned += Mathf.DeltaAngle(last, now);
            last = now;
            float gone = Vector3.Dot(Stem(ship) - from, ahead);
            farthest = Mathf.Max(farthest, gone);
            if (float.IsNaN(past45) && Mathf.Abs(turned) >= 45f) past45 = gone;
            if (float.IsNaN(past90) && Mathf.Abs(turned) >= 90f) past90 = gone;
            bool over = doing == Doing.Stop ? Vector3.Dot(ship.body.velocity, ahead) <= 0.05f : Mathf.Abs(turned) >= 95f;
            if (over) return new Went(past45, past90, farthest, t, knots);
        }
        return new Went(past45, past90, farthest, Longest, knots);
    }

    public static string Table()
    {
        var inv = CultureInfo.InvariantCulture;
        var ways = new List<(string said, float knots, float wind, SailOrder order, Doing doing, int rowing)>
        {
            ("wheel hard over, sails furled, drifting on", 4f, 1f, SailOrder.Furled, Doing.Turn, 0),
            ("wheel hard over, the oars turning her", 4f, 1f, SailOrder.Furled, Doing.TurnWithOars, 1),
            ("every oar backed", 4f, 1f, SailOrder.Furled, Doing.Stop, 1),
            ("wheel hard over, half sail", 4f, 1f, SailOrder.Half, Doing.Turn, 0),
            ("rowed in, wheel hard over, the oars still pulling", 4f, 1f, SailOrder.Furled, Doing.TurnRowing, 1),
            ("rowed in, wheel hard over, the oars still pulling", 8f, 1f, SailOrder.Furled, Doing.TurnRowing, 1),
            ("rowed in, wheel hard over and the oars turning her", 8f, 1f, SailOrder.Furled, Doing.TurnWithOars, 1),
            ("rowed in, every oar backed", 8f, 1f, SailOrder.Furled, Doing.Stop, 1),
            ("wheel hard over, half sail", 8f, 2f, SailOrder.Half, Doing.Turn, 0),
            ("wheel hard over, sails furling", 8f, 2f, SailOrder.Half, Doing.TurnAndFurl, 0),
            ("wheel hard over, sails furling, the oars turning her", 8f, 2f, SailOrder.Half, Doing.TurnWithOarsAndFurl, 1),
            ("sails furling, every oar backed", 8f, 2f, SailOrder.Half, Doing.Stop, 1),
            ("wheel hard over, full sail", 16f, 4f, SailOrder.Full, Doing.Turn, 0),
            ("wheel hard over, sails furling, the oars turning her", 16f, 4f, SailOrder.Full, Doing.TurnWithOarsAndFurl, 1),
            ("sails furling, every oar backed", 16f, 4f, SailOrder.Full, Doing.Stop, 1),
        };
        var speeds = new (string said, float wind, SailOrder order, int rowing)[] { ("rowed, a calm", 0f, SailOrder.Furled, 1), ("rowed, wind 1", 1f, SailOrder.Furled, 1), ("rowed, wind 2", 2f, SailOrder.Furled, 1), ("half sail, wind 1", 1f, SailOrder.Half, 0), ("full sail, wind 1", 1f, SailOrder.Full, 0), ("half sail, wind 2", 2f, SailOrder.Half, 0), ("full sail, wind 2", 2f, SailOrder.Full, 0), ("full sail, wind 4", 4f, SailOrder.Full, 0) };
        var made = new float[speeds.Length];
        var went = new Went[ways.Count, 4];
        Parallel.For(0, speeds.Length + ways.Count * 4, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i =>
        {
            if (i < speeds.Length) made[i] = Settled(speeds[i].wind, speeds[i].order, speeds[i].rowing);
            else
            {
                int k = (i - speeds.Length) / 4, c = (i - speeds.Length) % 4;
                var w = ways[k];
                went[k, c] = Run(w.knots, w.wind, w.order, w.doing, w.rowing, c * 37f);
            }
        });
        var lines = new List<string> { "What she makes 30 degrees off dead before the wind (knots):" };
        for (int i = 0; i < speeds.Length; i++) lines.Add(string.Format(inv, "  {0}: {1:0.0}", speeds[i].said, made[i]));
        lines.Add("Metres her stem goes on toward the reef: till turned 45 degrees | till turned 90 | the farthest it ever gets, middle and worst of 4 | seconds");
        for (int k = 0; k < ways.Count; k++)
        {
            var four = Enumerable.Range(0, 4).Select(c => went[k, c]).ToArray();
            float Middle(Func<Went, float> of)
            {
                var v = four.Select(of).Where(x => !float.IsNaN(x)).OrderBy(x => x).ToArray();
                return v.Length == 0 ? float.NaN : v[v.Length / 2];
            }
            lines.Add(string.Format(inv, "  {0:0} knots, {1}: {2:0} | {3:0} | {4:0}, {5:0} | {6:0}", ways[k].knots, ways[k].said, Middle(w => w.past45), Middle(w => w.past90), Middle(w => w.farthest), four.Max(w => w.farthest), Middle(w => w.seconds)));
        }
        return string.Join("\n", lines);
    }
}
