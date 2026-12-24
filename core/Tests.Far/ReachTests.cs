using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// How far things are drawn (B168, Reach) in the core and the Editor: each island's hand-over from itself to its far shape, inside where it is built, the island itself shown from the band's far edge and its far shape fading out across the band (F40); a far shape seen until the air has left less than one step of colour of it (Air.Seen) or its top has gone under the curve of the world; the islands wanted round an eye, nearest first; and the screen shares of the near and coarse ground and palms worked out for the camera's own field of view, so they hand over at the same distance whatever the view's width.
public class ReachTests
{
    const int Seed = 1;
    static readonly float[] Humidities = { 0f, 0.25f, 0.5f, 0.75f, 1f }, Darks = { 0f, 0.5f, 1f }, Fogs = { 0f, 0.004f, 0.02f, 0.08f };

    [Test]
    public void WhoStandsHighOnAMountainIsNearIt()
    {
        var peak = new IslandSeen(IslandPlan.MakeTownIsle(TownSpots.Of("peak-hanging").Value, Seed, new High()));
        foreach (var off in new[] { Vector2.zero, new Vector2(110f, -110f), new Vector2(-110f, 60f) })
        {
            Assert.AreEqual(0f, Reach.FarLeft(peak, Reach.Away(peak.centre, peak.centre + off, FarGrown.Over(2260f, peak.Extent.peak))), "its far shape is laid over it");
            Assert.IsTrue(Reach.ShownNear(peak, Reach.Away(peak.centre, peak.centre + off, FarGrown.Over(2260f, peak.Extent.peak))));
        }
        Assert.AreEqual(2200f, FarGrown.Over(2260f, 60f), "over a low island one is as high as before");
    }

    sealed class High : IMadeGround
    {
        public float Peak => 2430f;
        public float Shape(Vector2 local, out float coral, out float rock, out float ashore) => coral = rock = ashore = 0f;
        public MadeLook UnderAt(Vector2 local, out float sand)
        {
            sand = 0f;
            return MadeLook.Beach;
        }
        public MadeLook GroundAt(Vector2 local) => MadeLook.Beach;
        public Vector3 WayAt(Vector2 local) => Vector3.zero;
        public Color Look(MadeLook look) => Color.black;
        public Color Look(MadeLook look, Vector2 local) => Color.black;
        public Color LookAt(Vector2 local) => Color.black;
        public Color Stone(IslandRocks.Kind kind) => Color.black;
        public IReadOnlyList<WornPath> WornPaths(int seed) => System.Array.Empty<WornPath>();
    }

    static Vector2 Dock => IslandsSeen.Home(Seed).DockHead;

    [Test]
    public void EachIslandHandsOverInsideWhereItIsBuilt()
    {
        var near = new List<IslandSeen>();
        IslandsSeen.Near(Seed, Dock, 30000f, near);
        int tall = 0, low = 0;
        foreach (var p in near)
        {
            float within = Reach.NearWithin(p);
            Assert.AreEqual(p.Tall ? Reach.TallNear : Mathf.Max(Reach.LowNear, p.half + Reach.PastTheShore), within, $"{p.kind} at {p.centre}");
            float from = Reach.ShownFrom(p);
            Assert.That(from - p.half, Is.LessThan(Reach.BuildWithin), $"{p.kind} at {p.centre}: built before its hand-over");
            Assert.That(from + p.half, Is.LessThan(Reach.DropBeyond + p.half), $"{p.kind} at {p.centre}: dropped past it");
            Assert.That(Reach.ShownNear(p, from - 1f), Is.True);
            Assert.That(Reach.ShownNear(p, from), Is.False);
            if (p.Tall) tall++;
            else low++;
        }
        TestContext.Out?.WriteLine($"{near.Count} islands within 30 km of the dock: {tall} tall handed over at {Reach.TallNear} m, {low} low at {Reach.LowNear} m");
        Assert.AreEqual(1, tall);
        Assert.AreEqual(Reach.TallNear, Reach.NearWithin(IslandsSeen.Forest(Seed)));
        Assert.AreEqual(Reach.LowNear, Reach.NearWithin(IslandsSeen.Home(Seed)));
        Assert.AreEqual(Reach.LowNear, Reach.NearWithin(new IslandSeen(IslandPlan.Wreck(Seed))));
    }

    [Test]
    public void StraightAboveAnIslandItHandsOverAtTheSameDistanceAsAcrossTheSea()
    {
        foreach (var p in new[] { IslandsSeen.Home(Seed), IslandsSeen.Forest(Seed) })
        {
            float within = Reach.NearWithin(p), from = Reach.ShownFrom(p);
            foreach (float up in new[] { 0f, 30f, 60f, 90f })
            {
                float a = up * Mathf.Deg2Rad;
                float At(float away) => Reach.Away(p.centre, p.centre + new Vector2(Mathf.Cos(a) * away, 0f), Mathf.Sin(a) * away);
                Assert.IsTrue(Reach.ShownNear(p, At(from - 1f)), $"{p.kind} from {up} degrees up");
                Assert.IsFalse(Reach.ShownNear(p, At(from + 1f)), $"{p.kind} from {up} degrees up");
                Assert.AreEqual(0.5f, Reach.FarLeft(p, At((within + from) * 0.5f)), 1e-3f);
            }
            var deck = p.centre + new Vector2(within, 0f);
            Assert.AreEqual(within, Reach.Away(p.centre, deck, 15f), 0.1f, "from a deck or a mast it is where it was");
        }
    }

    [Test]
    public void TheFarShapeFadesOutAcrossTheHandOver()
    {
        foreach (var p in new[] { IslandsSeen.Home(Seed), IslandsSeen.Forest(Seed) })
        {
            float within = Reach.NearWithin(p), from = Reach.ShownFrom(p);
            Assert.AreEqual(within * (1f + Reach.HandOverBand), from, 1e-3f);
            Assert.That(Reach.ShownNear(p, within + 1f), Is.True, $"{p.kind}: the island itself is under its far shape across the band");
            Assert.AreEqual(1f, Reach.FarLeft(p, from));
            Assert.AreEqual(1f, Reach.FarLeft(p, from + 500f));
            Assert.AreEqual(0f, Reach.FarLeft(p, within));
            Assert.AreEqual(0f, Reach.FarLeft(p, within - 500f));
            float last = 0f;
            for (int i = 1; i <= 20; i++)
            {
                float left = Reach.FarLeft(p, Mathf.Lerp(within, from, i / 20f));
                Assert.That(left - last, Is.InRange(0.01f, 0.06f), $"{p.kind}: a step of the fade at {i} of 20");
                last = left;
            }
            TestContext.Out?.WriteLine($"{p.kind}: shown from {from:0} m, its far shape gone at {within:0} m");
        }
    }

    static IEnumerable<Air> Airs()
    {
        var sky = new Color(0.66f, 0.77f, 0.88f);
        foreach (float h in Humidities)
            foreach (float dark in Darks)
                foreach (float fog in Fogs)
                    yield return Air.Of(Air.Clear, dark, dark * 0.5f, h, fog, 0f, 0f, 0f, sky);
        yield return Air.Of(Air.Clear, 0f, 0f, 0.5f, 0f, 0f, 0f, 0f, sky).Under(new Color(0.03f, 0.2f, 0.24f), 1.2f / 22f);
    }

    [Test]
    public void SeenUntilTheAirHasHiddenIt()
    {
        int n = 0;
        float least = float.MaxValue, most = 0f;
        foreach (var air in Airs())
        {
            float d = Reach.AirSeenTo(air);
            Assert.AreEqual(Reach.Faintest, air.Seen(d), Reach.Faintest * 1e-3f, $"reach {air.reach}, extra {air.Gaussian}");
            Assert.That(air.Seen(d * 0.99f), Is.GreaterThan(Reach.Faintest));
            Assert.That(air.Seen(d * 1.01f), Is.LessThan(Reach.Faintest));
            least = Mathf.Min(least, d);
            most = Mathf.Max(most, d);
            n++;
        }
        TestContext.Out?.WriteLine($"{n} airs: a shape seen to between {least:0} m and {most:0} m before the air hides it");
        Assert.AreEqual(float.MaxValue, Reach.AirSeenTo(default));
        var home = IslandsSeen.Home(Seed);
        foreach (var air in Airs()) Assert.That(Reach.SeenTo(home, air, 2f, 50f), Is.LessThanOrEqualTo(Reach.AirSeenTo(air)));
    }

    static float RisesOverTheHorizon(float eye, float top, float d)
    {
        float toTop = (top - eye) / d - d / (2f * WorldShapes.Now.Radius);
        float horizon = -Mathf.Sqrt(2f * eye / WorldShapes.Now.Radius);
        return toTop - horizon;
    }

    [TestCase(2f, 14f)]
    [TestCase(2f, 50f)]
    [TestCase(30f, 20f)]
    [TestCase(150f, 60f)]
    public void SeenUntilItsTopGoesUnderTheCurveOfTheWorld(float eye, float top)
    {
        float d = Reach.OverHorizon(eye, top);
        TestContext.Out?.WriteLine($"from {eye} m up, a top {top} m high goes under the horizon at {d / 1000f:0.0} km");
        Assert.That(RisesOverTheHorizon(eye, top, d * 0.98f), Is.GreaterThan(0f));
        Assert.That(RisesOverTheHorizon(eye, top, d * 1.02f), Is.LessThan(0f));
        var clear = Air.Of(Air.Clear, 0f, 0f, 0f, 0f, 0f, 0f, 0f, Color.white);
        Assert.AreEqual(Mathf.Min(d, Reach.LowSeenTo), Reach.SeenTo(IslandsSeen.Home(Seed), clear, eye, top), 1f);
    }

    [Test]
    public void TheIslandsWantedRoundAnEyeNearestFirst()
    {
        var near = new List<IslandSeen>();
        var low = new List<IslandSeen>();
        var high = new List<IslandSeen>();
        Reach.Wanted(Seed, Dock, 2f, near, low);
        Reach.Wanted(Seed, Dock, 150f, near, high);
        TestContext.Out?.WriteLine($"from the dock 2 m up {low.Count} islands want a far shape, from 150 m up {high.Count}");
        bool Holds(List<IslandSeen> l, IslandSeen p)
        {
            foreach (var q in l)
                if (q.centre == p.centre) return true;
            return false;
        }
        Assert.That(Holds(low, IslandsSeen.Home(Seed)), Is.True);
        Assert.That(Holds(low, new IslandSeen(IslandPlan.Wreck(Seed))), Is.True);
        Assert.That(Holds(low, IslandsSeen.Forest(Seed)), Is.True);
        Assert.That(high.Count, Is.GreaterThan(low.Count));
        for (int i = 1; i < low.Count; i++) Assert.That((low[i].centre - Dock).magnitude, Is.GreaterThanOrEqualTo((low[i - 1].centre - Dock).magnitude));
        foreach (var p in low) Assert.That((p.centre - Dock).magnitude - p.half, Is.LessThanOrEqualTo(Reach.LooksTo(p, 2f)));
        IslandsSeen.Near(Seed, Dock, Reach.LowSeenTo, near);
        foreach (var p in near)
            if (!Holds(low, p)) Assert.That((p.centre - Dock).magnitude - p.half, Is.GreaterThan(Reach.LooksTo(p, 2f)), $"{p.kind} at {p.centre} left out");
    }

    [Test]
    public void SharesFromTheRealFieldOfView()
    {
        foreach (float size in new[] { 6f, 40f, 400f })
            foreach (float d in new[] { Reach.PalmNear, Reach.GroundNear, Reach.PalmsSimpleTo, Reach.NearDrawnTo })
            {
                Assert.AreEqual(Mathf.Clamp(size / (d * 1.1547f), 0.0005f, 0.99f), ViewSums.Share(size, d, 60f), 1e-4f * ViewSums.Share(size, d, 60f));
                foreach (float fov in new[] { 60f, 75f, 90f, 100f })
                {
                    float share = ViewSums.Share(size, d, fov), onScreen = size / (2f * d * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad));
                    if (share > 0.0005f && share < 0.99f) Assert.AreEqual(onScreen, share, 1e-5f, $"{size} m at {d} m, {fov} degrees");
                }
            }
        float wide = ViewSums.Share(40f, Reach.GroundNear, 100f), narrow = ViewSums.Share(40f, Reach.GroundNear, 60f);
        TestContext.Out?.WriteLine($"a 40 m island hands its full ground over at {Reach.GroundNear} m: at {narrow:0.0000} of the screen in a 60 degree view, {wide:0.0000} in 100");
        Assert.That(wide, Is.LessThan(narrow));
    }
}
