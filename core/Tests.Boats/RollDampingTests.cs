// The water damps a boat's roll (B284): each wet face's motion square to it from the hull turning meets the eddies off it (HullWater.eddy), and the body's own turn damping is near nothing. Going ahead without turning they add nothing; rolling, they push against the roll; and every boat heeled 15 degrees in still water is back within 5 degrees in 15 s, none rolling past 60 lying beam-on in a fresh sea.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RollDampingTests
{
    static readonly OpenSea Still = new OpenSea(new SeaWaves());

    static HullWater Water(BoatDesign d, float eddy)
    {
        var (verts, tris) = HullPlan.Shell(d);
        var w = new HullWater { slips = d.slips, slipsAcross = d.slipsAcross, eddy = eddy, waterlineLength = d.WaterlineLength, dragMass = d.mass };
        w.Load(verts.ToArray(), tris.ToArray(), d.length);
        return w;
    }

    static PlainBody Afloat(BoatDesign d, HullWater w) => new PlainBody
    {
        mass = d.mass,
        position = new Vector3(0f, w.Afloat(d.mass), 0f),
        centre = new Vector3(0f, -d.depth + d.centreOfMassHeight, 0f),
    };

    static (Vector3 force, Vector3 torque) Pushed(BoatDesign d, float eddy, Vector3 velocity, Vector3 turning)
    {
        var w = Water(d, eddy);
        var body = Afloat(d, w);
        body.velocity = velocity;
        body.angularVelocity = turning;
        w.Step(body, Still, true, 0.0125f);
        return (body.Force, body.Torque);
    }

    [Test]
    public void GoingAheadWithoutTurningTheEddiesAddNothing()
    {
        foreach (var d in new[] { BoatDesign.Raft, BoatDesign.Canoe, BoatDesign.Ship })
        {
            var (without, _) = Pushed(d, 0f, new Vector3(0.3f, 0.1f, 3f), Vector3.zero);
            var (with, _) = Pushed(d, 0.5f, new Vector3(0.3f, 0.1f, 3f), Vector3.zero);
            Assert.Less((with - without).magnitude, 1e-3f * Mathf.Max(1f, without.magnitude), d.name);
        }
    }

    [Test]
    public void RollingTheEddiesPushAgainstTheRoll()
    {
        foreach (var d in new[] { BoatDesign.Raft, BoatDesign.Canoe, BoatDesign.Ship })
        {
            var roll = new Vector3(0f, 0f, 0.3f);
            var (_, without) = Pushed(d, 0f, Vector3.zero, roll);
            var (_, with) = Pushed(d, 0.5f, Vector3.zero, roll);
            float eddies = with.z - without.z;
            TestContext.Out?.WriteLine($"{d.name} rolling at 0.3 rad/s: the water's turn against it {-without.z:0.0} N m without the eddies, {-with.z:0.0} with them");
            Assert.Less(eddies, 0f, d.name);
            if (d.name != BoatDesign.Canoe.name) Assert.Greater(-eddies, 0.05f * Mathf.Abs(without.z), d.name);
        }
    }

    [Test]
    public void TheBodyIsDampedInTurningByAlmostNothing()
    {
        var boat = new CoreBoat(BoatDesign.Canoe, Still, Vector3.zero);
        Assert.LessOrEqual(boat.body.angularDamping, 0.005f);
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void EveryBoatHeeledFifteenDegreesIsBackWithinFiveInFifteenSeconds()
    {
        foreach (var r in SideBySide.Each(Enumerable.Range(0, QuickRun.SeaBoats.Length), b => QuickRun.RollsInStillWater(b)))
        {
            TestContext.Out?.WriteLine(r.line);
            Assert.Less(r.backWithin, 15f, r.boat);
        }
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void NoBoatRollsPastSixtyLyingBeamOnInAFreshSea()
    {
        foreach (var r in SideBySide.Each(Enumerable.Range(0, QuickRun.SeaBoats.Length), b => QuickRun.Lies(b, 0, 90f)))
        {
            TestContext.Out?.WriteLine(r.line);
            Assert.Less(r.rollMost, 60f, r.boat);
        }
    }
}
