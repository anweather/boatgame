using System;
using System.Collections.Generic;
using UnityEngine;

// The game's own raft on the black river with no Unity: her hull in the water and her step (CoreBoat) on the core's open sea, which answers with the river where the river is (CavesHere, WaysHere) as the drawn sea does; her corners and her edges held off the very shapes the game collides with, as wet wood is; her mast against the roof; and on her the pages' pilot with the pages' hands (RiverPilot, RiverCrew), who only ever asks and pushes.
public sealed class WaysFloated
{
    public const float Grip = 0.3f, Slop = 0.01f, MastHigh = 4.2f, Head = 1.72f;

    public readonly CoreBoat boat;
    public readonly RiverRaft asks;
    public readonly RiverCrew crew;
    public readonly WaysHere here;
    readonly ICaveRock shape;
    readonly List<Vector3> hull = new();

    public float time, touched, hardest, most, lowest = float.MaxValue, mastMet = -1f;
    public bool pinned;

    public WaysFloated(HollowWays ways, ICaveRock shape, Vector3 at, float yaw)
    {
        this.shape = shape;
        here = new WaysHere(ways, Vector3.zero, () => time, shape);
        CavesHere.Give(here);
        var waves = new SeaWaves();
        var weather = SeaWeather.Default;
        weather.windStrength = 0f;
        waves.Build(1, weather);
        waves.LayFlat();
        var world = here.Out(at);
        boat = new CoreBoat(BoatDesign.Raft, new OpenSea(waves, -60f), world, yaw * Mathf.Rad2Deg - 45f);
        boat.LayOnSea();
        asks = new RiverRaft(ways.run, at, yaw);
        crew = new RiverCrew(asks, new RiverLamp(), new Vector3(0f, 0f, -0.6f)) { yaw = yaw };
        for (int x = -1; x <= 1; x++)
            for (int z = -4; z <= 4; z++)
                foreach (float y in new[] { 0f, -0.4f })
                    if (x != 0 || Mathf.Abs(z) == 4) hull.Add(new Vector3(x * 1.2f, y, z * 0.5f));
    }

    public Vector3 At => here.In(boat.body.position);

    public float Yaw
    {
        get
        {
            var way = HollowWays.TurnedToWays(boat.body.Forward);
            return Mathf.Atan2(way.x, way.z);
        }
    }

    public void Step(Func<RiverCrew, float, BodyAsks> hands, float dt)
    {
        var goes = HollowWays.TurnedToWays(boat.body.velocity);
        float level = here.ways.run.Level(At.x, At.y, At.z);
        asks.Follow(new Vector3(At.x, level > PassageRock.Dry ? Mathf.Lerp(level, At.y, 0.5f) : At.y, At.z), Yaw, new Vector2(goes.x, goes.z), boat.body.angularVelocity.y, dt);
        crew.Step(dt, hands(crew, dt));
        var (force, turn, press) = asks.Asked;
        var feet = here.Out(crew.Feet);
        var push = HollowWays.TurnedToHall(new Vector3(force.x, 0f, force.y));
        boat.passengers.Clear();
        boat.passengers.Add((75f, boat.body.InverseTransformPoint(feet) + Vector3.up * 0.8f));
        for (float left = dt; left > 1e-5f; left -= CoreBody.PhysicsStep)
        {
            boat.body.AddForce(push);
            boat.body.AddTorque(Vector3.up * turn);
            if (press > 0f) boat.body.AddForceAtPosition(Vector3.down * (press * 250f), feet);
            boat.Tick();
            Meets(CoreBody.PhysicsStep);
        }
        time += dt;
        Mast();
    }

    void Mast()
    {
        if (asks.mast <= 0.35f || asks.mastBroken) return;
        for (float up = 0.8f; up < MastHigh * asks.mast; up += 0.35f)
        {
            var top = here.In(boat.body.TransformPoint(new Vector3(0f, up, RiverRaft.MastAt)));
            if (shape.Air(top.x, top.y, top.z) > 0f) continue;
            asks.mastBroken = true;
            asks.mast = 0f;
            mastMet = time;
            boat.step.BreakMast();
            return;
        }
    }

    void Meets(float dt)
    {
        var b = boat.body;
        pinned = false;
        bool met = false;
        foreach (var local in hull)
        {
            var world = b.TransformPoint(local);
            var p = here.In(world);
            float air = shape.Air(p.x, p.y, p.z);
            if (air >= Slop) continue;
            var n = HollowWays.TurnedToHall(shape.Out(p.x, p.y, p.z, 0.05f)).normalized;
            met = true;
            pinned |= n.y < -0.6f;
            var arm = world - b.WorldCenterOfMass;
            var goes = b.GetPointVelocity(world);
            float into = Vector3.Dot(goes, n), wants = Mathf.Min((Slop - air) * 0.2f / dt, 0.6f);
            if (into >= wants) continue;
            float press = (wants - into) * Heft(arm, n);
            hardest = Mathf.Max(hardest, -into);
            Strike(arm, n * press);
            var slides = b.GetPointVelocity(world);
            slides -= n * Vector3.Dot(slides, n);
            float fast = slides.magnitude;
            if (fast > 1e-4f) Strike(arm, slides / fast * -Mathf.Min(fast * Heft(arm, slides / fast), press * Grip));
        }
        if (met) touched += dt;
    }

    Vector3 Turned(Vector3 torque)
    {
        var axes = boat.body.rotation * boat.body.inertiaTensorRotation;
        var t = CoreBody.Inverse(axes) * torque;
        var i = boat.body.inertiaTensor;
        return axes * new Vector3(t.x / i.x, t.y / i.y, t.z / i.z);
    }

    float Heft(Vector3 arm, Vector3 way) => 1f / (1f / boat.body.mass + Vector3.Dot(way, Vector3.Cross(Turned(Vector3.Cross(arm, way)), arm)));

    void Strike(Vector3 arm, Vector3 impulse)
    {
        boat.body.velocity += impulse / boat.body.mass;
        boat.body.angularVelocity += Turned(Vector3.Cross(arm, impulse));
    }
}
