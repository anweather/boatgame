using NUnit.Framework;
using UnityEngine;

// Held weapons (D24, B294): fending off a drifting canoe with the boat hook stops it and pushes it off by a push of at most 300 N, its speed changing smoothly and by what the push gives it; a slow touch harms nothing, a fast swing past the mark knocks a sailor down.
public class HeldPoleTests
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

    static CoreBoat Afloat(BoatDesign d, Vector3 at)
    {
        var b = new CoreBoat(d, new OpenSea(new SeaWaves()), at);
        b.crew.Add(new Hand { Place = Vector3.zero });
        b.LayOnSea();
        for (int i = 0; i < 400; i++) b.Tick();
        return b;
    }

    const float ArmReach = 0.6f;

    [Test]
    public void FendingOffADriftingCanoeMovesItByThePush()
    {
        var hook = HeldPole.BoatHook;
        var raft = Afloat(BoatDesign.Raft, Vector3.zero);
        float half = BoatDesign.Canoe.beam * 0.5f, reach = BoatDesign.Raft.beam * 0.5f + hook.length;
        var start = new Vector3(raft.body.position.x + reach + half + 0.6f, 0f, 0f);
        var canoe = Afloat(BoatDesign.Canoe, start);
        var twin = Afloat(BoatDesign.Canoe, start + new Vector3(0f, 0f, 40f));
        canoe.body.velocity = twin.body.velocity = new Vector3(-0.8f, 0f, 0f);
        float most = 0f, biggestStep = 0f, impulse = 0f, nearest = float.MaxValue;
        bool touched = false;
        int ticks = 0;
        float reachOut = 0f;
        for (; ticks < 80 * 20; ticks++)
        {
            if (touched) reachOut = Mathf.Min(ArmReach, reachOut + CoreBody.PhysicsStep * ArmReach);
            var hand = raft.body.position + new Vector3(BoatDesign.Raft.beam * 0.5f + reachOut, 0.8f, 0f);
            float side = canoe.body.position.x - half;
            var f = hook.Fend(raft.body, hand, canoe.body, Vector3.right, hand.x + hook.length - side);
            touched |= f.sqrMagnitude > 0f;
            most = Mathf.Max(most, f.magnitude);
            impulse += f.x * CoreBody.PhysicsStep;
            var before = canoe.body.position;
            raft.Tick();
            canoe.Tick();
            twin.Tick();
            biggestStep = Mathf.Max(biggestStep, (canoe.body.position - before).magnitude);
            nearest = Mathf.Min(nearest, side - hand.x);
            if (touched && f.sqrMagnitude <= 0f) break;
        }
        float pushed = canoe.body.mass * (canoe.body.velocity.x - twin.body.velocity.x);
        TestContext.Out?.WriteLine($"the canoe drifting at 0.8 m/s onto the raft's side, fended off with the {hook.name} ({hook.length} m), the arm then straightened {ArmReach} m in a second: the push at most {most:0} N, its side came within {nearest:0.00} m of the hand, it leaves at {canoe.body.velocity.x:0.00} m/s after {ticks * CoreBody.PhysicsStep:0.0} s (its twin left alone {twin.body.velocity.x:0.00}); the push gave {impulse:0} N s, its momentum against its twin's {pushed:0} N s; the most it moved in a step {biggestStep * 1000f:0.0} mm");
        Assert.IsTrue(touched);
        Assert.LessOrEqual(most, HeldPole.MostPush + 1e-3f, "a sailor's arm");
        Assert.Greater(canoe.body.velocity.x, 0f, "pushed off");
        Assert.Greater(nearest, 0.5f * hook.length, "kept off the raft's side by the hook");
        Assert.Less(biggestStep, 0.8f * CoreBody.PhysicsStep * 1.5f, "never a jump: no step further than its drift");
        Assert.AreEqual(impulse, pushed, 0.15f * Mathf.Abs(impulse), "its speed changed by what the push gave it");
    }

    [Test]
    public void ASlowTouchHarmsNothingAFastSwingKnocksDown()
    {
        foreach (var pole in new[] { HeldPole.BoatHook, HeldPole.Oar })
        {
            var sailor = new CoreBody { mass = 80f };
            var still = sailor.velocity;
            float touch = pole.Strike(sailor, Vector3.zero, new Vector3(1f, 0f, 0f), Vector3.right, CoreBody.PhysicsStep);
            Assert.IsFalse(touch >= HeldPole.KnocksFrom, $"{pole.name}: a touch at 1 m/s");
            float swing = 12f;
            var tipSpeed = pole.TipVelocity(Vector3.zero, Vector3.forward, new Vector3(0f, swing / pole.length, 0f));
            float blow = pole.Strike(sailor, Vector3.zero, tipSpeed, tipSpeed.normalized, CoreBody.PhysicsStep);
            TestContext.Out?.WriteLine($"the {pole.name} ({pole.mass} kg, {pole.length} m): a touch at 1 m/s {touch:0.0} J, a swing turning {swing / pole.length:0.0} rad/s, its tip at {tipSpeed.magnitude:0.0} m/s, {blow:0} J; it knocks down from {pole.SlowestKnock:0.0} m/s at the tip ({HeldPole.KnocksFrom} J)");
            Assert.IsTrue(pole.Knocks(tipSpeed.magnitude) && blow >= HeldPole.KnocksFrom, $"{pole.name}: a fast swing knocks down");
            Assert.IsFalse(pole.Knocks(pole.SlowestKnock * 0.95f));
            Assert.IsTrue(pole.Knocks(pole.SlowestKnock * 1.01f));
        }
        Assert.Less(HeldPole.Oar.SlowestKnock, HeldPole.BoatHook.SlowestKnock, "the heavier oar knocks down at a slower swing");
    }
}
