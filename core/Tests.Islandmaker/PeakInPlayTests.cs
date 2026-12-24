// The city above the clouds as the game raises it (-town peak-hanging): the mountain under it (PeakMountain) nowhere shows where the rock is seen nor fills the air under the town; the rock (PeakCliffs) is cut in chunks the graphics card takes, is solid everywhere it is drawn but where the town's own cells hold what a foot meets, and is handed to that isle alone; the town is walked whole on what is kept for play, and nobody it holds is lost over the edge.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PeakInPlayTests
{
    static readonly TownSpot spot = TownSpots.Of(PeakHanging.Key).Value;
    static readonly PeakMountain mountain = new();
    static readonly Vector3 off = PeakCliffs.OffOf(spot);
    const float Step = 4f;
    static readonly System.Lazy<PeakCliffs> rock = new(Raised);

    static PeakCliffs Raised()
    {
        int n = Mathf.RoundToInt(spot.Half * 2f / Step) + 1;
        var high = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) high[j * n + i] = mountain.Height(i * Step - spot.rim, j * Step - spot.rim) - spot.sea;
        });
        return new PeakCliffs(spot, high, n, Step, spot.Half);
    }

    [Test]
    public void TheMountainStandsInTheSeaAndNoHigherThanTheRock()
    {
        float edge = float.MinValue, top = float.MinValue;
        for (float a = -spot.rim; a <= spot.size + spot.rim; a += 10f)
        {
            foreach (var p in new[] { new Vector2(a, -spot.rim), new Vector2(a, spot.size + spot.rim), new Vector2(-spot.rim, a), new Vector2(spot.size + spot.rim, a) }) edge = Mathf.Max(edge, mountain.Height(p.x, p.y));
            for (float b = -spot.rim; b <= spot.size + spot.rim; b += 10f) top = Mathf.Max(top, mountain.Height(a, b));
        }
        Assert.Less(edge, PeakMountain.Sea - 1f, "the isle's rim is dry");
        Assert.That(top, Is.InRange(900f, 1100f));
    }

    [Test]
    public void AStepSoundsOfWhatTheWayIsMadeOf()
    {
        foreach (var w in PeakWays.All)
        {
            bool boards = w.footing is PeakFooting.Planks or PeakFooting.Stair or PeakFooting.Bridge;
            for (int i = 1; i < w.line.Length; i++)
            {
                var middle = (w.line[i - 1] + w.line[i]) * 0.5f;
                bool crossed = PeakWays.All.Any(o => o != w && PeakWays.Near(o, middle, out float floor) < o.half + 0.35f && Mathf.Abs(floor - middle.y) < 0.9f) || PeakWays.Decks.Any(d => middle.x >= d.x0 && middle.x <= d.x1 && middle.z >= d.z0 && middle.z <= d.z1 && Mathf.Abs(middle.y - d.high) < 0.9f);
                if (!crossed) Assert.AreEqual(boards, PeakWays.OnBoards(middle), $"{w.name} at {middle}");
            }
        }
        Assert.IsTrue(PeakWays.OnBoards(new Vector3(95f, 12.04f, 84f)), "the market's deck");
        Assert.IsFalse(PeakWays.OnBoards(new Vector3(95f, 40f, 84f)), "high over it");
    }

    [Test]
    public void TheLiftHurriesInTheMiddleAndStandsAtItsHead()
    {
        Assert.AreEqual(0f, PlaceLift.Hurries(PlaceLift.Lasts));
        Assert.That(PlaceLift.Hurries(10f), Is.InRange(0.1f, 0.3f));
        float most = 0f;
        for (float t = 0f; t < PlaceLift.Lasts; t += 0.5f) most = Mathf.Max(most, PlaceLift.Hurries(t));
        Assert.That(most, Is.InRange(0.95f, 1f));
    }

    [Test]
    public void TheCloudIsRoundOneInTheBeltAndNotInTheTown()
    {
        var m = InClouds();
        Assert.AreEqual(1f, m.Grey(1650f, 1500f, 1f, 0f), 1e-4f);
        Assert.AreEqual(0f, m.Grey(1200f, 1500f, 1f, 1f), "under it");
        Assert.AreEqual(0f, m.Grey(2237f, 1500f, 1f, 0.3f), "in the town on a fair day");
        Assert.Greater(m.Grey(2237f, 1500f, 1f, 1f), 0.9f, "in the town, a great storm through it");
        Assert.AreEqual(1f, m.Grey(2237f, 2000f, 1f, 0f), 1e-4f, "in the town, the cloud risen to it");
    }

    static float Across(float level, float from)
    {
        var right = new Vector2(-Mathf.Cos(from * Mathf.Deg2Rad), Mathf.Sin(from * Mathf.Deg2Rad));
        float lo = float.MaxValue, hi = float.MinValue;
        for (float x = -spot.rim; x <= spot.size + spot.rim; x += 40f)
            for (float z = -spot.rim; z <= spot.size + spot.rim; z += 40f)
                if (mountain.Height(x, z) - PeakMountain.Sea >= level) (lo, hi) = (Mathf.Min(lo, Vector2.Dot(new Vector2(x, z), right)), Mathf.Max(hi, Vector2.Dot(new Vector2(x, z), right)));
        return hi - lo;
    }

    [Test]
    public void FromEverySideItIsAMountainAndNoStem([Values(20f, 65f, 110f, 155f, 200f, 245f, 290f, 335f)] float from)
    {
        float foot = Across(1f, from);
        Assert.Greater(Across(1500f, from), 0.45f * foot, "narrow where the clouds lie");
        Assert.Greater(Across(1900f, from), 0.28f * foot, "narrow over the clouds");
        Assert.Greater(Across(2300f, from), 0.12f * foot);
    }

    [Test]
    public void TheLandIsNoWiderThanItsSeatInTheVoyage()
    {
        for (float x = -spot.rim; x <= spot.size + spot.rim; x += 20f)
            for (float z = -spot.rim; z <= spot.size + spot.rim; z += 20f)
                if (mountain.Height(x, z) > PeakMountain.Sea) Assert.LessOrEqual((new Vector2(x, z) - PeakMountain.Middle).magnitude, 2850f, $"{x} {z}");
    }

    [Test]
    public void AThirdOfItStandsOverTheBelt()
    {
        var m = InClouds();
        Assert.Greater((m.summit - m.BeltTop(1500f)) / m.summit, 0.33f);
        Assert.That(m.BeltTop(1500f) - 1500f, Is.InRange(200f, 400f));
    }

    [Test]
    public void TheMountainLiesInsideTheRockWhereTheRockIsSeen()
    {
        int seen = 0;
        for (float x = -40f; x < 330f; x += 3f)
            for (float z = 20f; z < 200f; z += 3f)
            {
                float high = mountain.Height(x, z);
                if (high < -650f) continue;
                seen++;
                Assert.Greater(PeakRock.Rock(new Vector3(x, high, z)), 0f, $"the mountain shows at {x} {high} {z}");
            }
        Assert.Greater(seen, 500);
    }

    [Test]
    public void ThereIsOnlyAirUnderTheTownForSixHundredMetres()
    {
        foreach (var w in PeakWays.All)
            foreach (var p in w.line) Assert.IsTrue(mountain.Height(p.x, p.z) < -600f || PeakRock.Rock(new Vector3(p.x, mountain.Height(p.x, p.z), p.z)) > 0f, w.name);
        Assert.Less(mountain.Height(PeakHanging.BasketAt.x, PeakHanging.BasketAt.z), -600f);
    }

    [Test]
    public void EveryChunkIsWholeAndSolidWhereTheTownIsNot([Values(0, 1, 2, 3)] int level)
    {
        var of = rock.Value;
        var keys = rock.Value.Chunks.At(level);
        Assert.Greater(keys.Count, 30);
        LowWork.For(0, keys.Count, k =>
        {
            var piece = of.Piece(keys[k], out var met);
            Assert.Less(piece.rock.corners.Length, CliffPacked.MostCorners);
            Assert.IsTrue(piece.ground.Empty);
            if (level is CliffKey.Coarsest or CliffKey.Finest)
            {
                Assert.IsNull(met);
                return;
            }
            for (int t = 0; t < met.tris.Length; t += 3) Assert.IsFalse(PeakCliffs.Walked((met.at[met.tris[t]] + met.at[met.tris[t + 1]] + met.at[met.tris[t + 2]]) / 3f + off));
            Assert.LessOrEqual(met.tris.Length, piece.rock.tris.Length);
        });
    }

    [Test]
    public void TheRockIsHandedToItsOwnIsleAlone()
    {
        IMadeGround mine = new Named(), other = new Named();
        RockHanded.HandIn(PlaceRocks.Handed(spot, mine));
        try
        {
            Assert.IsNotNull(RockHanded.Of(IslandPlan.MakeTownIsle(spot, 1, mine)));
            Assert.IsNull(RockHanded.Of(IslandPlan.MakeTownIsle(spot, 1, other)));
            Assert.IsNull(PlaceRocks.Handed(TownSpots.Of("fjord-town").Value, mine));
        }
        finally
        {
            RockHanded.HandIn(null);
        }
    }

    static MountainCloud InClouds()
    {
        var m = PlaceRocks.Mountain(spot);
        return MountainCloud.Of(spot.centre + m.off, m.reach, m.high);
    }

    [Test]
    public void TheCloudsAreHandedAMountainHigherThanTheirFloorAndTheTownStandsOverItsBelt()
    {
        var m = InClouds();
        Assert.IsTrue(CloudsBeforeLand.LooksRound(m, 1500f, spot.centre));
        Assert.Less(m.BeltTop(1500f), PeakRock.LiftHigh - PeakMountain.Sea - 40f, "the lift's head is in the belt");
        Assert.That(m.summit, Is.InRange(3100f, 3300f));
        Assert.IsNull(PlaceRocks.Mountain(TownSpots.Of("fjord-town").Value));
    }

    [Test]
    public void WhatTheCloudsTakeForTheGroundHoldsTheRocksOwnFace()
    {
        var m = InClouds();
        int seen = 0, missed = 0;
        foreach (float y in new[] { -100f, -250f, -500f })
            for (float x = 50f; x < 340f; x += 10f)
            {
                float z = PeakRock.FaceAt(x, y, 60f);
                if (z >= 140f) continue;
                seen++;
                if (m.ground(new Vector2(x, z) - Vector2.one * (spot.size * 0.5f) - PlaceRocks.Mountain(spot).off) < y - PeakMountain.Sea) missed++;
            }
        Assert.Greater(seen, 60);
        Assert.Less(missed, seen / 20, "cloud before the cliff would be cut away at its edge");
    }

    [Test]
    public void EveryDoorRoomAndWayIsWalkedOnWhatIsKeptForPlay()
    {
        var place = PlaceList.Find(PeakHanging.Key);
        var town = TownKeepTool.Make(place, () => 0.0, out var walked);
        Assert.IsEmpty(walked.faults, string.Join("\n", walked.faults.Select(f => $"{f.kind} {f.what} at {f.at}")));
        Assert.AreEqual(PeakHanging.Buildings.Count, walked.counted["room"].tried);
        Assert.AreEqual(PeakWays.All.Length, walked.counted["way"].tried);
        Assert.AreEqual(PeakHangingGround.Eyes.Length, town.start.eyes.Length);
        foreach (var eye in PeakHangingGround.Eyes) Assert.IsTrue(walked.feet.Near(eye, 0.7f, 0.6f, 0.6f).Any(walked.Mine), $"nobody comes from the lift to the eye at {eye}");
        foreach (var hour in town.folk)
        {
            Assert.Greater(hour.Count, 25);
            foreach (var p in hour) Assert.Greater(p.who.at.y, place.lostUnder + 5f);
        }
        Assert.Less(place.lostUnder, PeakWays.All.Min(w => w.line.Min(p => p.y)) - 5f);
    }

    sealed class Named : IMadeGround
    {
        public float Peak => 1f;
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
        public System.Collections.Generic.IReadOnlyList<WornPath> WornPaths(int seed) => System.Array.Empty<WornPath>();
    }
}
