// The village canoe's outrigger in the core (B200): the float lies out to port on two booms where LashPlan puts it (as Boat.Lash does in play), it adds its weight and the booms', and in still water the canoe and its seated paddler, let go heeled 60 degrees either way (the float pressed under or lifted clear), come back upright, where the bare dugout let go at the same heel goes over; at wind level 2.5, held at each heading and emptied first, she rolls as B202 had her (B316: the breaking crests' water, carried from heading to heading, put her over; since B323 less pours in at that wind, and carried it no longer does).
using NUnit.Framework;
using UnityEngine;

public class OutriggerTests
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
        public float High => 0.36f;
    }

    static CoreBoat Canoe(bool outrigger)
    {
        var d = BoatDesign.Canoe;
        var boat = new CoreBoat(d, new OpenSea(new SeaWaves()), Vector3.zero);
        if (outrigger) boat.Outrigger();
        boat.crew.Add(new Hand { Place = new Vector3(0f, 0f, -d.length * 0.25f) });
        boat.LayOnSea();
        for (int i = 0; i < 800; i++) boat.Tick();
        return boat;
    }

    static (float heel, string line) LetGoHeeled(CoreBoat boat, float heel, float seconds = 20f)
    {
        boat.body.rotation = Quaternion.Euler(0f, 0f, heel) * boat.body.rotation;
        boat.body.velocity = Vector3.zero;
        boat.body.angularVelocity = Vector3.zero;
        float most = 0f;
        for (int i = 0; i < seconds / CoreBody.PhysicsStep; i++)
        {
            boat.Tick();
            most = Mathf.Max(most, boat.Heel);
        }
        return (boat.Heel, $"let go at {heel:0} deg: at most {most:0} deg, {boat.Heel:0.0} deg after {seconds:0} s");
    }

    [Test]
    public void TheFloatLiesOutToPortOnTwoBoomsAcrossBothGunwales()
    {
        var boat = new CoreBoat(BoatDesign.Canoe, new OpenSea(new SeaWaves()), Vector3.zero);
        var bare = boat.body.mass;
        boat.Weigh();
        bare = boat.body.mass;
        var l = boat.Outrigger();
        boat.Weigh();
        Assert.AreEqual(-LashPlan.OutriggerOut, l.at.x, 1e-4f);
        Assert.AreEqual(2, l.beams.Count);
        Assert.Greater(l.beams[0].z, 0.5f);
        Assert.Less(l.beams[1].z, -0.5f);
        Assert.AreEqual(bare + BoatDesign.Float.mass + 2 * LashPlan.BeamMass, boat.body.mass, 0.01f);
        Assert.Less(boat.body.centerOfMass.x, 0f);
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void LetGoHeeledSixtyDegreesEitherWayTheCanoeComesBackUpright()
    {
        var heels = new[] { 45f, -45f, 60f, -60f };
        var ends = SideBySide.Each(heels, heel => LetGoHeeled(Canoe(true), heel));
        for (int i = 0; i < heels.Length; i++)
        {
            TestContext.Out?.WriteLine(ends[i].line);
            Assert.Less(ends[i].heel, 10f, $"let go at {heels[i]} deg");
        }
    }

    [Test]
    public void WithoutItTheDugoutLetGoAtTheSameHeelGoesOver()
    {
        var end = LetGoHeeled(Canoe(false), 70f);
        TestContext.Out?.WriteLine(end.line);
        Assert.Greater(end.heel, 60f);
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void AtWindLevelTwoAndAHalfHeldDryAtEachHeadingSheRollsAsBeforeTheCrestsBroke()
    {
        var ways = SideBySide.Each(new[] { true, false }, emptied => QuickRun.Feels(40f, true, QuickRun.RollWind, out _, true, emptied));
        var feels = ways[0];
        foreach (var f in feels)
        {
            TestContext.Out?.WriteLine(QuickRun.SaidWet(f));
            Assert.Less(f.overAt, 0f, f.name + ": not over");
            Assert.Less(f.rollRms, 10f, f.name);
        }
        var carried = ways[1];
        foreach (var f in carried) TestContext.Out?.WriteLine("the water carried from heading to heading: " + QuickRun.SaidWet(f));
        foreach (var f in carried)
        {
            Assert.Less(f.overAt, 0f, f.name + ": carried from heading to heading, the crests' water no longer puts her over");
            Assert.Less(f.waterMost, 0.2f, f.name + ": under a quarter of her 0.8 m3 hold");
        }
    }
}
