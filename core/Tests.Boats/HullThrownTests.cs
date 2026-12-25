// A hull thrown hard never runs away to NaN (B332): flung through still water at 20 and 60 m/s, with and without her sea anchor's line, or spun at the most a boat may spin (BoatDesign.MostSpin, the game's Rigidbody and the core's alike), every boat slows and stays finite, and a spin dies away (a raft pitched at 7 rad/s is turned back at 1.8 by her buoyancy, as before; it dies). Before B332 the drag and eddies of a face (quadratic in its speed, no cap) and the wave-making drag (the fifth power of the speed past her hull speed) pushed a fast face back past still, faster each step: the canoe flung at 20 m/s went to NaN within 10 s, and the game's bodies spun to Unity's own 50 rad/s, where the canoe spun at 20 rad/s threw herself.
using NUnit.Framework;
using UnityEngine;

public class HullThrownTests
{
    static readonly BoatDesign[] Designs = { BoatDesign.Canoe, BoatDesign.Raft, BoatDesign.Ship, BoatDesign.Longship, BoatDesign.MotorCanoe, BoatDesign.Float };

    static CoreBoat Afloat(BoatDesign d)
    {
        var b = new CoreBoat(d, new OpenSea(new SeaWaves()), Vector3.zero);
        b.LayOnSea();
        return b;
    }

    static bool Finite(Vector3 v) => !float.IsNaN(v.x + v.y + v.z) && !float.IsInfinity(v.x + v.y + v.z);

    [Test]
    public void FlungThroughStillWaterEveryBoatSlowsAndStaysFinite()
    {
        foreach (var d in Designs)
            foreach (float speed in new[] { 20f, 60f })
                foreach (bool cone in new[] { false, true })
                {
                    var b = Afloat(d);
                    var a = b.step.SeaAnchor;
                    var stem = b.body.TransformPoint(a.stem);
                    b.step.ConeOnLine = cone && d.seaAnchorArea > 0f;
                    a.Restore(new Vector3(stem.x + 3f, -SeaAnchor.Hang, stem.z + a.line), a.line);
                    b.body.velocity = new Vector3(0f, 0f, -speed);
                    float fastest = 0f;
                    for (int i = 0; i < 800; i++)
                    {
                        b.Tick();
                        Assert.IsTrue(Finite(b.body.position) && Finite(b.body.velocity) && Finite(b.body.angularVelocity), $"{d.name} flung at {speed} m/s{(cone ? " on her cone" : "")}: finite at step {i}");
                        fastest = Mathf.Max(fastest, b.body.velocity.magnitude);
                    }
                    Assert.LessOrEqual(fastest, speed + 0.5f, $"{d.name} flung at {speed} m/s never gains speed");
                    TestContext.Out?.WriteLine($"{d.name} flung at {speed} m/s{(cone ? " on her cone" : "")}: {b.body.velocity.magnitude:0.0} m/s after 10 s");
                }
    }

    [Test]
    public void SpunAsHardAsABoatMaySpinTheSpinDiesAway()
    {
        Assert.AreEqual(BoatDesign.MostSpin, new CoreBody().maxAngularVelocity, "the core's bodies spin no faster than the game's boats");
        foreach (var d in Designs)
            foreach (var axis in new[] { Vector3.forward, Vector3.right, Vector3.up })
            {
                var b = Afloat(d);
                b.body.angularVelocity = axis * BoatDesign.MostSpin;
                float least = float.MaxValue;
                for (int i = 0; i < 80; i++)
                {
                    b.Tick();
                    Assert.IsTrue(Finite(b.body.angularVelocity), $"{d.name} spun about {axis}: finite");
                    if (i == 0) least = Vector3.Dot(b.body.angularVelocity, axis);
                }
                float end = b.body.angularVelocity.magnitude;
                TestContext.Out?.WriteLine($"{d.name} spun at {BoatDesign.MostSpin} rad/s about {axis}: {least:0.00} rad/s after one step, {end:0.00} after 1 s");
                Assert.Greater(least, -BoatDesign.MostSpin * 0.5f, $"{d.name} spun about {axis}: never thrown back the other way harder than half as fast");
                Assert.Less(end, BoatDesign.MostSpin * 0.5f, $"{d.name} spun about {axis}: the spin dies away");
            }
    }

    [Test]
    public void ABoatIsSaneOnlyAsANumberInTheWorldAndNoFasterThanABoatGoes()
    {
        Assert.IsNull(BoatSane.Why(new Vector3(100f, 0f, 200f), new Vector3(3f, 0f, 1f), Vector3.one));
        Assert.AreEqual("not a number", BoatSane.Why(new Vector3(float.NaN, 0f, 0f), Vector3.zero, Vector3.zero));
        Assert.AreEqual("not a number", BoatSane.Why(Vector3.zero, Vector3.zero, new Vector3(0f, float.PositiveInfinity, 0f)));
        Assert.AreEqual("out of the world", BoatSane.Why(new Vector3(0f, 0f, 1.19e7f), Vector3.zero, Vector3.zero), "the ship thrown 12,000 km");
        Assert.AreEqual("faster than any boat", BoatSane.Why(Vector3.zero, new Vector3(0f, 0f, 70f), Vector3.zero));
    }
}
