// The raft's sail does not flip from side to side (B186): the raft under sail at each point of sailing, steered on a course as a helmsman steers or left with the tiller amidships, over a minute or two in a steady wind on a sea; how many times its sail crosses from one side to the other and how often its heading swings through dead downwind.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SailSideTests
{
    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    public static (int crossings, int downwind, float seconds) Sail(float offTheWind, float level, bool steered, float sheet, float seconds = 60f)
    {
        var toward = new Vector2(0f, 1f);
        var weather = new SeaWeather { windStrength = level, windToward = toward };
        var waves = new SeaWaves();
        waves.Build(7, weather);
        var sea = new OpenSea(waves);
        float yaw = 180f - offTheWind;
        var boat = new CoreBoat(BoatDesign.Raft, sea, Vector3.zero, yaw) { wind = weather.Wind };
        boat.crew.Add(new Hand { Place = new Vector3(0f, 0f, -1.2f), HasTiller = steered });
        boat.LayOnSea();
        boat.step.Sail.set = 1f;
        boat.step.Sail.sheet = sheet;
        var course = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        int crossings = 0, downwind = 0;
        float side = 0f, lastOff = float.NaN;
        int steps = Mathf.RoundToInt(seconds / CoreBody.PhysicsStep), settle = 80 * 10;
        for (int i = 0; i < steps + settle; i++)
        {
            var fwd = Vector3.ProjectOnPlane(boat.body.Forward, Vector3.up).normalized;
            float yawRate = boat.body.angularVelocity.y * Mathf.Rad2Deg;
            boat.steer = steered ? Mathf.Clamp(Vector3.SignedAngle(fwd, course, Vector3.up) / 40f - yawRate / 60f, -1f, 1f) : 0f;
            boat.Tick();
            if (i < settle) continue;
            float boom = boat.step.Sail.Boom;
            float now = Mathf.Abs(boom) > 1f ? Mathf.Sign(boom) : side;
            if (side != 0f && now != side) crossings++;
            side = now;
            float off = Vector3.SignedAngle(new Vector3(weather.Wind.x, 0f, weather.Wind.z), fwd, Vector3.up);
            if (!float.IsNaN(lastOff) && Mathf.Abs(off) < 90f && Mathf.Sign(off) != Mathf.Sign(lastOff)) downwind++;
            lastOff = off;
        }
        return (crossings, downwind, seconds);
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void SteeredOnACourseTheSailNeverCrossesAtAnyPointOfSailing()
    {
        var courses = (from off in new[] { 90f, 150f, 175f, 180f } from sheet in new[] { 60f, 88f } select (off, sheet)).ToArray();
        var sailed = SideBySide.Each(courses, x => Sail(x.off, 2f, true, x.sheet));
        for (int i = 0; i < courses.Length; i++)
        {
            var (off, sheet) = courses[i];
            var (c, d, s) = sailed[i];
            TestContext.Out?.WriteLine($"steered {off:0} deg off the wind, wind level 2, sheet {sheet:0}: the sail crossed {c * 60f / s:0.0} times a minute, the heading through dead downwind {d * 60f / s:0.0}");
            Assert.AreEqual(0, c, $"{off} deg off, sheet {sheet}");
        }
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void LeftToItselfBeforeTheWindWithTheYardSquareTheSailHoldsItsSide()
    {
        var (c, d, s) = Sail(180f, 2f, false, 88f);
        TestContext.Out?.WriteLine($"the tiller amidships, before the wind, sheet 88: the sail crossed {c * 60f / s:0.0} times a minute, the heading through dead downwind {d * 60f / s:0.0}");
        Assert.AreEqual(0, c);
    }
}
