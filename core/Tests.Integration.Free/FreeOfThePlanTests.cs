using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The far view, the sky and the sea built and run without the islands' plan (R40): this project compiles world, air, far, sky and sea alone, so a use of the plan in any of them fails its build; the test fills their faces with a world of one round mound and a sky with no lane, and the breeze, the swell's bend, the whirlpools' edge, the storms' lane and the far shape all answer from it.
[NonParallelizable]
public class FreeOfThePlanTests
{
    const int WorldSeed = 1;

    sealed class Mound
    {
        public readonly Vector2 centre = new(0f, 0f);
        public readonly float radius = 300f, peak = 40f;
    }

    sealed class OneMound : IIslandsSeen
    {
        public readonly Mound mound = new();

        public int FocusSeed => WorldSeed;
        public int AnySeed => WorldSeed;
        public int Sources => 0;
        public int Changes => 0;

        public void Near(int worldSeed, Vector2 xz, float range, List<IslandSeen> into)
        {
            into.Clear();
            if ((xz - mound.centre).magnitude <= range + mound.radius) into.Add(new IslandSeen(mound));
        }

        public void NearInWorld(int worldSeed, Vector2 xz, float range, List<IslandSeen> into) => Near(worldSeed, xz, range, into);
        public IslandSeen For(int worldSeed, int i, int j) => i == 0 && j == 0 ? new IslandSeen(mound) : default;
        public IslandSeen Home(int worldSeed) => new(mound);
        public IslandSeen Forest(int worldSeed) => default;
        public Vector2 ForestCentre(int worldSeed) => new(50000f, 50000f);
        public Vector2 Compass(float bearing) => new(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));
        public Vector2 Centre(IslandSeen island) => mound.centre;
        public float Half(IslandSeen island) => mound.radius * 1.5f;
        public int Seed(IslandSeen island) => 7;
        public IslandSeen.Kind KindOf(IslandSeen island) => IslandSeen.Kind.High;
        public float Peak(IslandSeen island) => mound.peak;
        public float Radius(IslandSeen island) => mound.radius;
        public float Stretch(IslandSeen island) => 1f;
        public float ReefAt(IslandSeen island) => 0f;
        public bool Outline(IslandSeen island) => false;
        public int Detail(IslandSeen island) => 0;
        public int FarPoints(IslandSeen island) => 0;
        public int FarDetail(IslandSeen island) => 0;
        public FarSmoke Smoke(IslandSeen island) => default;
        public ForestFar.Shape Kept(IslandSeen island, int worldSeed, System.Func<ForestFar.Shape> worked) => worked();
        public bool BirdsWheel(IslandSeen island) => false;
        public IslandSeen AsSeenFromAfar(IslandSeen island) => island;
        public bool Made(IslandSeen island) => false;
        public bool Tall(IslandSeen island) => false;
        public float TallHighest(IslandSeen island) => 0f;
        public Vector2 TallTop(IslandSeen island) => mound.centre;
        public Vector2 TallWeather(IslandSeen island) => Vector2.zero;
        public bool Grown(IslandSeen island) => false;
        public Vector2 GrownHighestAt(IslandSeen island) => mound.centre;
        public float GrownHighest(IslandSeen island) => mound.peak;
        public bool WoodsKnown(IslandSeen island) => true;
        public float CapBase(IslandSeen island) => 0f;
        public Vector2 DockHead(IslandSeen island) => mound.centre + new Vector2(mound.radius, 0f);
        public Vector2 Anchor(IslandSeen island) => DockHead(island);
        public Vector2 Village(IslandSeen island) => DockHead(island);
        public Vector2 VillageWay(IslandSeen island) => Vector2.up;
        public IslandBounds Extent(IslandSeen island) => new(mound.centre, mound.radius, 1f, 0f, 0f, 0f, mound.peak);
        public IslandSeen Original(IslandSeen island) => island;
        public float Height(IslandSeen island, Vector2 xz) => mound.peak * (1f - (xz - mound.centre).sqrMagnitude / (mound.radius * mound.radius)) - 2f;

        public float Shape(IslandSeen island, Vector2 xz, out float coral, out float rock, out float ashore)
        {
            coral = 0f;
            rock = 0f;
            float h = Height(island, xz);
            ashore = h > 0f ? 1f : 0f;
            return h;
        }

        public IslandSeen Moved(IslandSeen island, Vector2 by) => island;
        public Color MadeFar(IslandSeen island, Vector2 local, float mottle) => Color.white;
        public bool OwnGround(IslandSeen island) => false;
        public Color[] GroundColours(IslandSeen island, int worldSeed, float[] heights, float[] rock, float[] cover, int n, float step) => null;
        public List<IslandSeen.Roof> Roofs(IslandSeen island) => new();
        public List<IslandSeen.Tree> Trees(IslandSeen island) => new();
        public List<IslandSeen.Palm> Palms(IslandSeen island, int worldSeed, bool woods = true) => new();
    }

    sealed class NoLane : ISkyPlan
    {
        public Vector2 Steering(int seed) => new(1f, 0f);
        public Vector2 ToTheVillage(int seed) => new(0f, -1f);
        public LaneEnds Lane(int seed) => new(Vector2.zero, Vector2.zero, false);
    }

    IIslandsSeen wereSeen;
    ISkyPlan wereSky;

    [SetUp]
    public void FillWithOneMound()
    {
        wereSeen = IslandsSeen.Filled ? IslandsSeen.Plan : null;
        wereSky = SkyFaces.PlanFilled ? SkyFaces.Plan : null;
        IslandsSeen.Fill(new OneMound());
        SkyFaces.FillPlan(new NoLane());
    }

    [TearDown]
    public void TheFacesAsTheyWere()
    {
        IslandsSeen.Reset();
        if (wereSeen != null) IslandsSeen.Fill(wereSeen);
        if (wereSky != null) SkyFaces.FillPlan(wereSky);
        else SkyFaces.Reset();
    }

    [Test]
    public void TheFarViewTheSkyAndTheSeaAnswerFromTheirFacesAlone()
    {
        var mound = IslandsSeen.Home(WorldSeed);
        var p = PaceSettings.Default;
        var offshore = new Vector2(800f, 0f);

        var here = LandAndSeaBreeze.At(WorldSeed, offshore, p[LandAndSeaBreeze.SeaBreezeMost], p);
        Assert.That(here.island == mound, "the breeze is the mound's");
        Assert.AreEqual(500f, here.fromShore, 1e-3f);
        Assert.That(here.breeze.x, Is.LessThan(0f), "the sea breeze blows in toward the mound");

        Assert.AreEqual(new Vector2(1f, 0f), WeatherCells.Steering(WorldSeed));
        Assert.That(Storms.LaneOf(WorldSeed, p).ends.any, Is.False, "no lane in a world with no city");

        var bend = new SwellBend();
        bend.Find(WorldSeed, offshore, Vector2.right);
        Assert.AreEqual(1, bend.count);
        Assert.AreEqual(300f, bend.islands[0].width, 1e-3f);
        Assert.AreEqual(300f + 75f, Whirlpools.Edge(mound), 1e-3f);

        var far = IslandFar.For(mound, WorldSeed);
        Assert.That(far.tris.Length, Is.GreaterThan(0), "the mound's far shape has dry land");
        Assert.That(far.highest, Is.InRange(30f, 40f));
        Assert.AreEqual(Reach.LowNear, Reach.NearWithin(mound));
    }
}
