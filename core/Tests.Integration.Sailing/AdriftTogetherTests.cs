// What floats in a steady current goes with it (#1688): a swimmer who only floats, an empty raft, a timber log and a short thing, in streams of 0.3, 0.6 and 0.9 m/s with no waves and the air going with the water, are together a minute after (in still air the wind of her own way holds the raft back 3 m a minute at 0.9 m/s, #1698); under waves the swing still carries a swimmer by six tenths.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class AdriftTogetherTests
{
    const float Carried = 0.6f, Dt = CoreBody.PhysicsStep, Damping = 0.4f;
    static readonly int Minute = Mathf.RoundToInt(60f / Dt);

    static (OpenSea sea, Vector3 at) Stream(float speed)
    {
        var belts = new WindBelts(1);
        var currents = new SeaCurrents(belts, new List<(Vector2, float)>());
        float middle = belts.offset + belts.Edge(0f) + belts.width * 0.5f, near = 0f, far = SeaCurrents.StreamHalf + SeaCurrents.StreamFade;
        for (int i = 0; i < 40; i++)
        {
            float mid = 0.5f * (near + far);
            if (currents.At(new Vector2(0f, middle + mid)).magnitude >= speed - 1e-4f) near = mid;
            else far = mid;
        }
        return (new OpenSea(new SeaWaves()) { currents = new SeaCurrentWaters(currents) }, new Vector3(0f, 0f, middle + near));
    }

    static Vector3 Swum(OpenSea sea, Vector3 at, float seconds)
    {
        var place = new Vector3[1];
        var height = new float[1];
        var flow = new Vector3[1];
        for (float t = 0f; t < seconds; t += Dt)
        {
            place[0] = at;
            sea.SampleMany(place, 1, height, flow);
            at += SailorDeeds.Drifted(flow[0], sea.SteadyFlow(at), Carried, Dt, 0f);
        }
        return at;
    }

    static float Apart(Vector3 a, Vector3 b) => SailorDeeds.Flat(a - b).magnitude;

    [Test]
    public void ASwimmerWhoOnlyFloatsAndAnEmptyRaftStayTogether([Values(0.3f, 0.6f, 0.9f)] float speed)
    {
        var (sea, at) = Stream(speed);
        Assert.AreEqual(speed, sea.SteadyFlow(at).magnitude, 0.01f);
        var raft = new CoreBoat(BoatDesign.Raft, sea, at, 0f);
        raft.step.SetAll(0f);
        raft.wind = sea.SteadyFlow(at);
        raft.LayOnSea();
        for (int i = 0; i < 4 * Minute; i++) raft.Tick();
        var over = raft.body.position;
        for (int i = 0; i < Minute; i++) raft.Tick();
        var swimmer = Swum(sea, over, 60f);
        TestContext.Out?.WriteLine($"{speed:0.0} m/s: the raft went {Apart(raft.body.position, over):0.0} m, the swimmer {Apart(swimmer, over):0.0} m, apart {Apart(raft.body.position, swimmer):0.00} m");
        Assert.Less(Apart(raft.body.position, swimmer), 2f);
    }

    [Test]
    public void ALooseThingGoesWithTheSwimmer([Values(0.3f, 0.6f, 0.9f)] float speed, [Values(true, false)] bool timber)
    {
        var (sea, at) = Stream(speed);
        var body = new CoreBody { mass = timber ? Haul.TimberMass : 8f, linearDamping = Damping, angularDamping = 3f, position = at, inertiaTensor = Vector3.one * 10f };
        float radius = timber ? Haul.TimberRadius : 0.2f;
        var afloat = new FlotsamFloat(radius, Vector3.zero, new Vector3(0f, 0f, timber ? Haul.TimberLength * 0.5f : 0.35f)) { bodyDamping = Damping };
        void Adrift(int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                body.AddTorque(FlotsamFloat.SpinSlowing(afloat.Step(body, sea, true, Dt), body.mass, body.angularVelocity));
                body.Integrate(Dt);
            }
        }
        Adrift(Minute / 2);
        var from = body.position;
        Adrift(Minute);
        var swimmer = Swum(sea, from, 60f);
        TestContext.Out?.WriteLine($"{speed:0.0} m/s: it went {Apart(body.position, from):0.0} m, apart {Apart(body.position, swimmer):0.00} m");
        Assert.Less(Apart(body.position, swimmer), 2f);
    }

    [Test]
    public void TheWavesSwingStillCarriesASwimmerBySixTenths()
    {
        var swing = new Vector3(1f, 0.5f, -2f);
        var steady = new Vector3(0.3f, 0f, 0.4f);
        Assert.Less((SailorDeeds.Drifted(swing, Vector3.zero, Carried, 1f, 0f) - new Vector3(0.6f, 0f, -1.2f)).magnitude, 1e-5f);
        Assert.Less((SailorDeeds.Drifted(swing + steady, steady, Carried, 1f, 0f) - new Vector3(0.9f, 0f, -0.8f)).magnitude, 1e-5f);
        Assert.Less((SailorDeeds.Drifted(steady, steady, Carried, 1f, 6f) - steady).magnitude, 1e-5f, "a diver goes with the current too");
    }
}
