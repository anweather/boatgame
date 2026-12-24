using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// How the ship loses her way by her own sums (#1693), from a reach in a fresh and a strong wind on the core's sea: everything let go and steered straight, the wheel hard over toward the wind with the sails coming down, the same with the sails kept up and lying aback; and how fast her rudder hard over turns her at one knot and at more.
public static class HerWay
{
    static CoreBoat Ship(float wind, float off, float speed, float set, out QuickRun.WheelHand wheel)
    {
        QuickRun.SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        var ship = new CoreBoat(BoatDesign.Ship, new OpenSea(waves) { strength = wind }, Vector3.zero, 180f - off);
        wheel = new QuickRun.WheelHand { Place = ShipPlan.Helm };
        ship.crew.Add(wheel);
        ship.LayOnSea();
        ship.time = QuickRun.TourClock;
        ship.wind = w.Wind;
        ship.step.SetAll(set);
        ship.step.Orders.Want(set);
        ship.body.velocity = ship.body.Forward * speed;
        return ship;
    }

    static float Off(CoreBoat s) => Mathf.Atan2(s.body.Forward.x, -s.body.Forward.z) * Mathf.Rad2Deg;

    static float Straight(CoreBoat s, float off) => Mathf.Clamp(-Mathf.DeltaAngle(Off(s), off) / 25f - s.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);

    static string Stops(float wind, string name, bool over, bool kept)
    {
        var s = Ship(wind, 90f, wind < 2.5f ? 8f : 11f, 1f, out var wheel);
        for (float t = 0f; t < 25f; t += CoreBody.PhysicsStep)
        {
            s.steer = Straight(s, 90f);
            s.Tick();
        }
        var from = s.body.position;
        if (!kept) s.step.Orders.Want(0f);
        var said = new List<string>();
        int seconds = 0;
        for (float t = 0f; t < 90.01f; t += CoreBody.PhysicsStep)
        {
            if (t >= seconds)
            {
                var d = s.body.position - from;
                d.y = 0f;
                if (seconds is 0 or 10 or 20 or 40 or 60 or 90) said.Add(FormattableString.Invariant($"{Vector3.Dot(s.body.velocity, s.body.Forward),4:0.0} m/s {d.magnitude,3:0} m"));
                seconds++;
            }
            s.steer = over ? 0f : Straight(s, 90f);
            wheel.Steer = over ? 1f : 0f;
            s.Tick();
        }
        return FormattableString.Invariant($"  {(wind < 2.5f ? "fresh " : "strong")} {name,-44} {string.Join("   ", said)}");
    }

    static string Bites(float knots)
    {
        var s = Ship(0f, 90f, knots / 1.94384f, 0f, out _);
        s.step.Rudder.set = Rudder.Most;
        float yaw = s.Yaw;
        for (float t = 0f; t < 10f; t += CoreBody.PhysicsStep) s.Tick();
        return FormattableString.Invariant($"  {knots:0} knots: {Mathf.Abs(Mathf.DeltaAngle(yaw, s.Yaw)):0.0} degrees in ten seconds");
    }

    public static IEnumerable<string> Rows()
    {
        var jobs = new List<Func<string>>();
        foreach (float wind in new[] { 2f, 3f })
        {
            jobs.Add(() => Stops(wind, "all let go, steered straight", false, false));
            jobs.Add(() => Stops(wind, "wheel hard over to the wind, sails down", true, false));
            jobs.Add(() => Stops(wind, "wheel hard over to the wind, sails kept up", true, true));
        }
        foreach (float knots in new[] { 1f, 3f, 6f, 12f }) jobs.Add(() => Bites(knots));
        var rows = new string[jobs.Count];
        Parallel.For(0, rows.Length, i => rows[i] = jobs[i]());
        return new[] { "Her way ahead and how far from where it began, at 0, 10, 20, 40, 60 and 90 s, from a reach (90 degrees off the wind):" }.Concat(rows.Take(6)).Append("Her rudder hard over in a calm, no sail:").Concat(rows.Skip(6));
    }
}
