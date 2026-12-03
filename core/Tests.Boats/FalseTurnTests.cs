// A hull lying at rest in still water is not turned by its own buoyancy (B274): each face's push acts where the water pushes on it (its centre of pressure), not at its middle, so the ship, the raft, each canoe, the longship and the outrigger's float feel under 0.1 kN m about the upright, and the ship with her helm aboard too.
using NUnit.Framework;
using UnityEngine;

public class FalseTurnTests
{
    sealed class Helm : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => true;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    public const float Most = 100f;

    static (float mean, float most, float yaw) AtRest(BoatDesign d, bool helm)
    {
        var boat = new CoreBoat(d, new OpenSea(new SeaWaves()), Vector3.zero, 0f);
        if (helm) boat.crew.Add(new Helm { Place = ShipPlan.Helm });
        boat.LayOnSea();
        double sum = 0, most = 0;
        int n = 0;
        int steps = Mathf.RoundToInt(30f / CoreBody.PhysicsStep), from = Mathf.RoundToInt(10f / CoreBody.PhysicsStep);
        for (int i = 0; i < steps; i++)
        {
            boat.Tick();
            if (i < from) continue;
            sum += boat.water.Torque.y;
            most = System.Math.Max(most, System.Math.Abs(boat.water.Torque.y));
            n++;
        }
        return ((float)(sum / n), (float)most, boat.Yaw);
    }

    [Test]
    public void AHullAtRestIsNotTurnedByItsOwnBuoyancy()
    {
        foreach (var (d, helm) in new[] { (BoatDesign.Ship, false), (BoatDesign.Ship, true), (BoatDesign.Raft, false), (BoatDesign.Canoe, false), (BoatDesign.MotorCanoe, false), (BoatDesign.Longship, false), (BoatDesign.Float, false) })
        {
            var (mean, most, yaw) = AtRest(d, helm);
            TestContext.Out?.WriteLine($"{d.name}{(helm ? " with her helm aboard" : "")}, at rest in still water from 10 to 30 s: the water turns her {mean:0.0} N m on average, at most {most:0.0}; turned {yaw:0.00} degrees");
            Assert.Less(most, Most, d.name);
        }
    }
}
