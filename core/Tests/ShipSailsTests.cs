// The ship's sails only for speed (B259): every set of its three sails, each alone, each pair and all three, sailed a minute at 40 to 180 degrees off a fresh wind with the rudder centred and nobody at the tiller; the heading's drift over the minute for each, and the speed each set makes.
using System.Text;
using NUnit.Framework;
using UnityEngine;

public class ShipSailsTests
{
    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => false;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    public const float MostDrift = 6f;
    const float FreshWind = 2f;
    const float Seconds = 60f;

    static readonly int[] Angles = { 40, 60, 80, 100, 120, 140, 160, 180 };

    static readonly (string name, bool middle, bool fore, bool aft)[] Sets =
    {
        ("middle", true, false, false),
        ("fore", false, true, false),
        ("aft", false, false, true),
        ("middle+fore", true, true, false),
        ("middle+aft", true, false, true),
        ("fore+aft", false, true, true),
        ("all three", true, true, true),
    };

    public static (float drift, float knots) Sail(float offWind, bool middle, bool fore, bool aft, float seconds = Seconds)
    {
        var design = BoatDesign.Ship;
        float from = offWind * Mathf.Deg2Rad;
        var weather = new SeaWeather { windStrength = FreshWind, windToward = new Vector2(-Mathf.Sin(from), -Mathf.Cos(from)), gusts = 0f };
        var waves = new SeaWaves();
        waves.Build(7, weather);
        var boat = new CoreBoat(design, new OpenSea(waves), Vector3.zero, 0f);
        boat.wind = weather.Wind;
        boat.crew.Add(new Hand { Place = new Vector3(0f, 0f, -2f) });
        var sails = boat.step.Sails;
        sails[0].set = middle ? 1f : 0f;
        sails[1].set = fore ? 1f : 0f;
        sails[2].set = aft ? 1f : 0f;
        boat.LayOnSea();
        float start = boat.Yaw;
        int ticks = Mathf.RoundToInt(seconds / CoreBody.PhysicsStep);
        float speed = 0f;
        int counted = 0;
        for (int i = 0; i < ticks; i++)
        {
            foreach (var s in sails) s.sheet = Mathf.MoveTowards(s.sheet, s.BestSheet(), 40f * CoreBody.PhysicsStep);
            boat.Tick();
            if (i >= ticks / 2)
            {
                speed += new Vector2(boat.body.velocity.x, boat.body.velocity.z).magnitude;
                counted++;
            }
        }
        return (Mathf.Abs(Mathf.DeltaAngle(start, boat.Yaw)), speed / counted * 1.9438f);
    }

    [Test]
    public void TheMiddleAndForeSailsHoldTheHeadingCloseToTheWind()
    {
        var (drift, knots) = Sail(60f, true, true, false, 30f);
        TestContext.Out?.WriteLine($"the middle and fore sails at 60 degrees off a fresh wind, 30 s: the heading drifted {drift:0.0} degrees, {knots:0.0} knots");
        Assert.Less(drift, MostDrift);
    }

    [Test]
    [Category("Long")]
    public void EverySetOfTheShipsSailsHoldsTheHeadingWithTheRudderCentred()
    {
        var t = new StringBuilder();
        t.AppendLine($"the ship, a fresh wind (level {FreshWind}), the rudder centred, {Seconds:0} s: the heading's drift in degrees (knots over the second half)");
        t.AppendLine("set | " + string.Join(" | ", Angles));
        float worst = 0f;
        string worstAt = "";
        foreach (var set in Sets)
        {
            var row = new StringBuilder(set.name);
            foreach (int a in Angles)
            {
                var (drift, knots) = Sail(a, set.middle, set.fore, set.aft);
                row.Append($" | {drift:0.0} ({knots:0.0})");
                if (drift > worst)
                {
                    worst = drift;
                    worstAt = $"{set.name} at {a}";
                }
            }
            t.AppendLine(row.ToString());
        }
        TestContext.Out?.WriteLine(t.ToString());
        TestContext.Out?.WriteLine($"the worst drift {worst:0.0} degrees ({worstAt})");
        Assert.Less(worst, MostDrift, $"the worst drift, {worstAt}");
    }
}
