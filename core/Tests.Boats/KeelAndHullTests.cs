using NUnit.Framework;
using UnityEngine;

// What a hull does in moving water: her keel pushes against her slide whichever way she slides and lies only along her middle; a boat carried by the current is not held back by it; a sea breaking all about her breaks at both her gunwales; a hull dropped flat is stopped harder than one let down gently; and a deck burnt through opens onto what is right under the hole.
public class KeelAndHullTests
{
    const float Step = 0.02f;

    [Test]
    public void AKeelPushesAgainstHerSlideWhicheverWaySheSlides()
    {
        var fin = new Fin(0f, -0.5f, 1f, 3f, 1f);
        Vector3 Pushed(Vector3 going, Vector3 water = default)
        {
            var body = new PlainBody { mass = 800f, velocity = going };
            fin.Apply(body, water);
            return body.Force;
        }
        var right = Pushed(new Vector3(0.3f, 0f, 3f));
        var left = Pushed(new Vector3(-0.3f, 0f, 3f));
        Assert.Less(right.x, -500f, "sliding to starboard, pushed to port");
        Assert.AreEqual(-right.x, left.x, 1e-2f);
        Assert.AreEqual(right, Pushed(new Vector3(0.3f, 2f, 3f)), "however she rises and falls");
        Assert.AreEqual(0f, Pushed(new Vector3(0f, 0f, 3f)).x, 1e-3f, "going straight, nothing sideways");
        Assert.AreEqual(Vector3.zero, Pushed(new Vector3(1f, 0f, 1f), new Vector3(1f, 0f, 1f)), "going with the water, nothing at all");
        Assert.Greater(Pushed(new Vector3(0f, 0f, 3f), new Vector3(0.3f, 0f, 0f)).x, 500f, "a current from port carries her to starboard");
    }

    [Test]
    public void AKeelFinLiesOnlyAlongHerMiddle()
    {
        var d = BoatDesign.Longship;
        float line = -d.depth * 0.4f, end = d.length * 0.5f * d.keelLength;
        float Under(float z) => Fin.UnderAt(d, line, z) - Mathf.Max(0f, line - HullPlan.BottomAt(d, z));
        Assert.AreEqual(d.keelDepth, Under(0f), 1e-4f);
        Assert.AreEqual(d.keelDepth, Under(-end + 0.1f), 1e-4f);
        Assert.AreEqual(d.keelDepth, Under(end - 0.1f), 1e-4f);
        Assert.AreEqual(0f, Under(end + 0.1f), 1e-4f, "none under her stem");
        Assert.AreEqual(0f, Under(-end - 0.1f), 1e-4f, "or her stern");
    }

    sealed class Moving : IWaterSurface, IBreakingWater
    {
        public Vector3 flow;
        public bool Breaks { get; set; }
        public float Reach => BreakingWater.Reach;
        public float Inflow => BreakingWater.Inflow;
        public float Surge => BreakingWater.Surge;
        public float Square => BreakingWater.Square;
        public Vector3 CrestVelocity => new Vector3(8f, 0f, 0f);
        public float HeightAt(Vector3 at) => 0f;
        public float BreakingAt(Vector3 at) => 0.6f;

        public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity)
        {
            for (int i = 0; i < n; i++)
            {
                height[i] = 0f;
                velocity[i] = flow;
            }
        }

        public void BreakingMany(Vector3[] at, int n, float[] into)
        {
            for (int i = 0; i < n; i++) into[i] = BreakingAt(at[i]);
        }
    }

    static (HullWater hull, PlainBody body) Laid(BoatDesign d, Vector3 going)
    {
        var hull = BoatFireTests.WaterOf(d);
        hull.waveDragAtHullSpeed = 0.05f;
        return (hull, new PlainBody { mass = d.mass, position = new Vector3(0f, hull.Afloat(d.mass), 0f), velocity = going });
    }

    [Test]
    public void ABoatCarriedByTheCurrentIsNotHeldBackByIt()
    {
        var with = new Vector3(0f, 0f, 3f);
        float Held(Vector3 going, Vector3 flow)
        {
            var (hull, body) = Laid(BoatDesign.Canoe, going);
            var sea = new Moving { flow = flow };
            hull.Step(body, sea, true, Step);
            hull.Step(body, sea, true, Step);
            return hull.ForceByKind[(int)HullWater.Kind.WaveDrag].z;
        }
        Assert.Less(Held(with, Vector3.zero), -1f, "driven through still water she raises waves and is held back");
        Assert.AreEqual(0f, Held(with, with), 1e-3f, "carried with it she raises none");
        Assert.Less(Held(with, -with), Held(with, Vector3.zero), "against it, held harder");
    }

    [Test]
    public void ASeaBreakingAllAboutHerBreaksAtBothHerGunwales()
    {
        var (hull, body) = Laid(BoatDesign.Canoe, Vector3.zero);
        hull.Step(body, new Moving { Breaks = true }, true, Step);
        Assert.IsTrue(hull.Breaking);
        var (port, starboard) = HullPlan.Gunwale();
        foreach (int i in port) Assert.AreEqual(0.6f, hull.BreakingOf(i), "to port");
        foreach (int i in starboard) Assert.AreEqual(0.6f, hull.BreakingOf(i), "to starboard");
        hull.Step(body, new Moving(), true, Step);
        Assert.IsFalse(hull.Breaking);
        Assert.AreEqual(Vector3.zero, hull.CrestVelocity, "the sea gone quiet");
    }

    [Test]
    public void AHullDroppedFlatIsStoppedHarderThanOneLetDownGently()
    {
        static float Slam(float falling)
        {
            var d = BoatDesign.Canoe;
            var (hull, body) = Laid(d, new Vector3(0f, -falling, 0f));
            float afloat = body.position.y;
            body.position.y = afloat + d.depth;
            float most = 0f;
            for (int i = 0; i < 100 && body.position.y > afloat; i++)
            {
                hull.Step(body, new Moving(), true, Step);
                most = Mathf.Max(most, hull.Slam);
                body.position.y -= falling * Step;
            }
            return most / (d.mass * 9.81f);
        }
        Assert.Greater(Slam(4f), 0.5f, "off a wave's top, more than half her weight at once");
        Assert.Less(Slam(0.3f), 0.05f, "let down, hardly felt");
    }

    [Test]
    public void ADeckBurntThroughOpensOntoWhatIsRightUnderTheHole()
    {
        var set = BoatPatches.Ship();
        var d = BoatDesign.Ship;
        var step = new BoatStep(d, d.sailArea, BoatFireTests.WaterOf(d), new System.Collections.Generic.List<ICrew>(), new PlainBody { mass = d.mass }, _ => 0f, _ => -100f, _ => Vector3.zero);
        var fire = new BoatFire(d, set, step.Bilge, step.Sails);
        int looked = 0;
        for (int i = 0; i < set.Count; i += 23)
        {
            if (!fire.IsFloor(i) || Mathf.Abs(set.PlaceOf(i).x) < 0.5f) continue;
            int under = fire.Beneath(i);
            if (under < 0) continue;
            looked++;
            Vector3 hole = set.PlaceOf(i), below = set.PlaceOf(under);
            Assert.Less(below.y, hole.y - 0.04f);
            Assert.LessOrEqual(new Vector2(below.x - hole.x, below.z - hole.z).magnitude, 0.31f, $"patch {i} at {hole}");
        }
        Assert.Greater(looked, 20);
    }
}
