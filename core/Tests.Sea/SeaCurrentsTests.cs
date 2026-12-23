using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The sea's steady currents as a player drifts in them (W15, W18): the streams of two belts side by side run opposite ways, fastest down each belt's middle and gone at its edge; between two islands close together the water runs through the gap the nearer stream's way (#1638: never against it, also where the stream itself has died away, seeds 1 to 20), faster the narrower it is, and is still again past its ends; islets, islands far apart and islands run together make no channel; and the open sea carries what floats on it with them.
public class SeaCurrentsTests
{
    static readonly WindBelts Belts = new WindBelts(1);
    static readonly float[] AcrossTheBelt = { 0.05f, 0.15f, 0.3f, 0.5f, 0.7f, 0.85f, 0.95f };
    static readonly Vector2[] FromOneToTheOther = { new Vector2(0f, 1f), new Vector2(0.6f, 0.8f), new Vector2(-0.6f, 0.8f) };

    static Vector2 Middle(int belt, float x = 0f) => new Vector2(x, Belts.offset + Belts.Edge(x) + Belts.width * (belt + 0.5f));

    static Vector2 Quiet => new Vector2(0f, Belts.offset + Belts.Edge(0f) + Belts.width * 0.12f);

    static SeaCurrents Between(float gap, float ra = 500f, float rb = 500f)
    {
        var m = Quiet;
        return new SeaCurrents(Belts, new[] { (m - new Vector2(gap * 0.5f + ra, 0f), ra), (m + new Vector2(gap * 0.5f + rb, 0f), rb) });
    }

    [Test]
    public void TheStreamsOfTwoBeltsSideBySideRunOppositeWaysAndDieAtTheEdge()
    {
        var currents = new SeaCurrents(Belts, new List<(Vector2, float)>());
        Vector2 one = currents.At(Middle(0)), next = currents.At(Middle(1));
        Assert.AreEqual(0.9f, one.magnitude, 0.01f, "nearly a metre a second down the middle");
        Assert.AreEqual(0.9f, next.magnitude, 0.01f);
        Assert.Less(Vector2.Dot(one, next), -0.7f);
        Assert.AreEqual(0f, currents.At(Middle(0) + new Vector2(0f, Belts.width * 0.5f)).magnitude, 1e-4f, "still between them");
        float near = currents.At(Middle(0) + new Vector2(0f, 2000f)).magnitude;
        Assert.That(near, Is.InRange(0.1f, 0.8f), "and weaker on the way there");
    }

    static Vector2 WorkedOutAtEverySpot(SeaCurrents c, Vector2 at)
    {
        var b = c.belts;
        var way = new Vector2(1f, (b.Edge(at.x + 200f) - b.Edge(at.x - 200f)) / 400f).normalized;
        if (b.Trade(at)) way = -way;
        float fromMiddle = Mathf.Abs(b.Across(at) - b.Band(at) - 0.5f) * b.width;
        var flow = way * SeaCurrents.StreamSpeed * (1f - Mathf.SmoothStep(0f, 1f, (fromMiddle - SeaCurrents.StreamHalf) / SeaCurrents.StreamFade));
        foreach (var gap in c.channels)
        {
            float share = c.ChannelShare(gap, at, out var through);
            if (share > 0f) flow += through * gap.speed * share;
        }
        return flow;
    }

    [TestCase(150f), TestCase(20f), TestCase(4000f)]
    public void ManySpotsAtOnceFlowAsEachWorkedOutAlone(float spread)
    {
        var waters = new SeaCurrentWaters();
        const int Spots = 60;
        var places = new Vector3[Spots];
        var flow = new Vector3[Spots];
        var began = new Vector3(0.3f, -0.2f, 0.7f);
        int still = 0, streams = 0, looks = 600;
        for (int look = 0; look < looks; look++)
        {
            var middle = new Vector2(Seeded.Unit(1, look, 1) - 0.5f, Seeded.Unit(1, look, 2) - 0.5f) * 60000f;
            waters.Around(1, middle);
            for (int i = 0; i < Spots; i++)
            {
                places[i] = new Vector3(middle.x + (Seeded.Unit(look, i, 3) - 0.5f) * spread, 1f, middle.y + (Seeded.Unit(look, i, 4) - 0.5f) * spread);
                flow[i] = began;
            }
            waters.AddFlow(places, Spots, flow);
            bool any = false;
            for (int i = 0; i < Spots; i++)
            {
                var alone = WorkedOutAtEverySpot(waters.now, World.Of(new Vector2(places[i].x, places[i].z)));
                Assert.That(flow[i], Is.EqualTo(began + new Vector3(alone.x, 0f, alone.y)), $"look {look}, spot {i}");
                any |= waters.now.StreamShare(new Vector2(places[i].x, places[i].z)) > 0f;
            }
            if (any) streams++;
            else still++;
        }
        TestContext.Out?.WriteLine($"spots {spread} m apart: the same at every one, {streams} looks in a stream, {still} out of one");
        Assert.That(streams, Is.GreaterThan(20));
        Assert.That(still, Is.GreaterThan(20));
    }

    [Test]
    public void TheWaterRunsThroughANarrowGapFasterThanAWideOneAndIsStillPastItsEnds()
    {
        float At(SeaCurrents c, float along, float across) => c.At(Quiet + new Vector2(along, across)).magnitude;
        SeaCurrents narrow = Between(1000f), wide = Between(3000f);
        Assert.AreEqual(1.8f, At(narrow, 0f, 0f), 0.02f, "a kilometre of gap");
        Assert.AreEqual(0.72f, At(wide, 0f, 0f), 0.02f, "three kilometres");
        Assert.AreEqual(1.92f, At(Between(300f), 0f, 0f), 0.02f, "and no faster however narrow");
        Assert.AreEqual(1.8f, At(narrow, 450f, 0f), 0.05f, "right up to the shore");
        Assert.AreEqual(1.8f, At(narrow, 0f, 800f), 0.05f, "and for the islands' length");
        Assert.AreEqual(0f, At(narrow, 0f, -1700f), 0.02f, "gone past the ends of the gap");
        Assert.AreEqual(0f, At(narrow, 900f, 0f), 0.02f, "none under an island");
        Assert.AreEqual(0f, At(narrow, 9000f, 0f), 0.02f, "none beyond them");
    }

    [Test]
    public void TheWaterRunsThroughTheGapTheWayTheNearerStreamRuns()
    {
        for (int belt = 0; belt < 2; belt++)
        {
            var m = Middle(belt) - new Vector2(0f, 1500f);
            var across = new SeaCurrents(Belts, new[] { (m - new Vector2(0f, 1000f), 500f), (m + new Vector2(0f, 1000f), 500f) });
            Assert.Greater(Vector2.Dot(across.At(m), across.StreamWay(m)), 2f, $"belt {belt}");
        }
    }

    [Test]
    public void AnIslandBiggerThanItsNeighbourMakesNoWiderAChannelThanTheSmallerDoes()
    {
        var c = Between(1000f, 300f, 2500f).channels[0];
        Assert.AreEqual(300f * 0.8f + 500f, c.half, 0.5f);
        Assert.AreEqual(1f, c.way.magnitude, 1e-4f);
        Assert.AreEqual(1.8f, Between(1000f, 300f, 2500f).At(Quiet).magnitude, 0.05f, "its middle is the middle of the water, not of the islands");
    }

    [Test]
    public void IsletsIslandsFarApartAndIslandsRunTogetherMakeNoChannel()
    {
        Assert.AreEqual(1, Between(3900f).channels.Count);
        Assert.AreEqual(0, Between(4100f).channels.Count, "over four kilometres");
        Assert.AreEqual(0, Between(-100f).channels.Count, "one shore");
        Assert.AreEqual(0, Between(1000f, 140f, 500f).channels.Count, "an islet");
        var m = Quiet;
        var three = new SeaCurrents(Belts, new[] { (m, 500f), (m + new Vector2(2000f, 0f), 500f), (m + new Vector2(1000f, 1800f), 500f) });
        Assert.AreEqual(3, three.channels.Count, "three islands, a gap between each two");
    }

    [Test]
    public void TheOpenSeaCarriesWhatFloatsOnItWithTheCurrent()
    {
        var currents = new SeaCurrents(Belts, new List<(Vector2, float)>());
        var waters = new SeaCurrentWaters(currents);
        waters.Around(9, new Vector2(1e5f, 0f));
        Assert.AreSame(currents, waters.now, "a set given stays");
        var sea = new OpenSea(new SeaWaves()) { currents = waters };
        var m = Middle(0);
        var at = new[] { new Vector3(m.x, 0f, m.y), new Vector3(m.x, 0f, m.y + Belts.width * 0.5f) };
        var height = new float[2];
        var velocity = new Vector3[2];
        sea.SampleMany(at, 2, height, velocity);
        var flow = currents.At(m);
        Assert.Less((velocity[0] - new Vector3(flow.x, 0f, flow.y)).magnitude, 1e-4f);
        Assert.AreEqual(velocity[0], sea.SteadyFlow(at[0]));
        Assert.Less(velocity[1].magnitude, 1e-4f, "still at the belt's edge");
        Assert.AreEqual(Vector3.zero, new OpenSea(new SeaWaves()).SteadyFlow(at[0]), "a sea with none");
    }

    [Test]
    public void AWhirlpoolsMiddleLiesLowInTheOpenSeaOnTheWorldsClock()
    {
        var pool = new Whirlpool { centre = new Vector2(300f, 0f) };
        double peak = pool.NextPeak(0.0);
        var sea = new OpenSea(new SeaWaves()) { whirlpools = new WhirlpoolWaters(pool), worldFrom = peak - 100.0, now = 100.0 };
        Assert.AreEqual(-0.5f, sea.HeightAt(new Vector3(300f, 0f, 0f)), 0.01f, "half a metre at its strongest");
        Assert.AreEqual(0f, sea.HeightAt(new Vector3(600f, 0f, 0f)), 1e-3f);
        sea.now = 100.0 + Whirlpool.Period * 0.5;
        Assert.AreEqual(-0.06f, sea.HeightAt(new Vector3(300f, 0f, 0f)), 0.01f, "and hardly any a quarter of an hour on");
    }

    [Test]
    public void NoGapBetweenIslandsRunsAgainstTheStreamOfItsBelt()
    {
        var against = new List<string>();
        int gaps = 0, beyondTheStream = 0;
        for (int seed = 1; seed <= 20; seed++)
        {
            var belts = new WindBelts(seed);
            for (int band = 0; band < 2; band++)
                foreach (float share in AcrossTheBelt)
                    foreach (var way in FromOneToTheOther)
                        foreach (float order in new[] { 1f, -1f })
                        {
                            var gap = new Vector2(0f, belts.offset + belts.Edge(0f) + belts.width * (band + share));
                            var middle = new Vector2(0f, belts.offset + belts.Edge(0f) + belts.width * (band + 0.5f));
                            var off = way * (order * 1000f);
                            var currents = new SeaCurrents(belts, new[] { (gap - off, 500f), (gap + off, 500f) });
                            Assert.AreEqual(1, currents.channels.Count);
                            var stream = currents.Stream(middle);
                            Assert.AreEqual(SeaCurrents.StreamSpeed, stream.magnitude, 0.01f, "the stream runs whole down the belt's middle");
                            gaps++;
                            if (currents.StreamShare(gap) <= 0f) beyondTheStream++;
                            if (Vector2.Dot(currents.channels[0].way, stream) <= 0f)
                                against.Add($"seed {seed} belt {band} at {share:0.00} of its width, {way} by {order}");
                        }
        }
        TestContext.Out?.WriteLine($"{gaps} gaps, {beyondTheStream} beyond the stream's reach, {against.Count} against it");
        Assert.Greater(beyondTheStream, gaps / 3, "many gaps lie where the stream itself no longer runs");
        Assert.IsEmpty(against, $"{against.Count} of {gaps} run against their stream");
    }
}
