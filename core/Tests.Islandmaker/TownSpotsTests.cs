using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Where every town of the list lies on the sea (TownSpots, -town): each has an isle as wide as the ground it was drawn on, no isle touches another nor any other fixed island whether its ground is handed in or not, all lie a short sail apart, and no island of the world's own making is left in a stood town's water.
public class TownSpotsTests
{
    static IEnumerable<(string name, Vector2 centre, float half)> Fixed(int seed)
    {
        foreach (var (name, p) in new[] { ("home", IslandPlan.Home(seed)), ("the wreck", IslandWorld.Current.Wreck(seed)), ("the forest", IslandPlan.MakeForest(seed, IslandPlan.Home(seed))) }) yield return (name, p.centre, p.half);
        yield return ("the valley isle", IslandPlan.ValleyCentre, IslandPlan.ValleyReach);
        yield return ("the near isle", IslandPlan.NearIsleCentre, IslandPlan.NearIsleReach);
        yield return ("the caps' isle", IslandPlan.CapsIsleCentre, IslandPlan.CapsIsleHalf);
    }

    [Test]
    public void EveryPlaceHasAnIsleOfItsOwnSize()
    {
        foreach (var p in PlaceList.All.Where(p => p.standsOn == null && !p.aloft && p.key != PeakHanging.Key && p.key != HomeVillageMade.Key && p.key != HomeVillageAfter.Key && p.key != HomeVillageAfter.EyeKey && p.key != NearVillageMade.Key && !IslandHomePlaces.Places.Contains(p)))
        {
            Assert.IsNotNull(TownSpots.Of(p.key), $"{p.key} has no line in TownSpots");
            Assert.AreEqual(p.Ground.Size, TownSpots.Of(p.key).Value.size, p.key);
        }
        CollectionAssert.AllItemsAreUnique(TownSpots.All.Select(s => s.key));
        foreach (var s in TownSpots.All) Assert.IsTrue(PlaceList.All.Any(p => p.key == s.key), $"no place {s.key}");
        Assert.IsNull(TownSpots.Of(HomeVillageMade.Key), "the home village stands on the home island, the near village and the islands' homes on theirs");
    }

    [Test]
    public void NoIsleTouchesAnother([Values(1, 2, 7)] int seed)
    {
        foreach (var a in TownSpots.All)
        {
            foreach (var b in TownSpots.All.Where(b => b.key != a.key)) Apart(a.key, a.centre, a.Half, b.key, b.centre, b.Half);
            foreach (var (name, centre, half) in Fixed(seed).Where(f => a.key != "cap-landing" || f.name != "the caps' isle")) Apart(a.key, a.centre, a.Half, name, centre, half);
        }
    }

    static void Apart(string a, Vector2 at, float half, string b, Vector2 to, float other)
    {
        var d = to - at;
        Assert.Greater(Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y)) - half - other, 200f, $"{a} and {b}");
    }

    [Test]
    public void AShortSailLiesBetweenNeighbours()
    {
        foreach (var a in TownSpots.All.Where(a => !a.OverTheCloud))
            Assert.Less(TownSpots.All.Where(b => b.key != a.key).Min(b => Vector2.Distance(a.centre, b.centre) - a.Half - b.Half), 3500f, a.key);
    }

    [Test]
    public void TheCityAboveTheCloudsLiesFarEnoughNorthForItsNoonToReachUnderTheRockAndShortOfTheIce()
    {
        var at = TownSpots.All.Single(s => s.OverTheCloud).centre;
        Assert.AreEqual(48f, Warmth.SunAtNoon(at.y), 2f, "the page it was made on has its noon 44 degrees high");
        Assert.GreaterOrEqual(World.North - at.y, CloudPeakPlace.FromTheIce);
        Assert.Greater(World.Distance(at, World.HomeCentre), 30000f);
        Assert.Less(World.Distance(at, World.HomeCentre), 60000f);
    }

    sealed class Flat : IMadeGround
    {
        public float Peak => 5f;
        public float Shape(Vector2 local, out float coral, out float rock, out float ashore) => coral = rock = ashore = -5f;
        public MadeLook UnderAt(Vector2 local, out float sand)
        {
            sand = 0f;
            return MadeLook.Sea;
        }
        public Vector3 WayAt(Vector2 local) => Vector3.zero;
        public Color Look(MadeLook look) => Color.white;
        public Color Look(MadeLook look, Vector2 local) => Color.white;
        public Color LookAt(Vector2 local) => Color.white;
        public MadeLook GroundAt(Vector2 local) => MadeLook.Sea;
        public Color Stone(IslandRocks.Kind kind) => Color.white;
        public IReadOnlyList<WornPath> WornPaths(int seed) => System.Array.Empty<WornPath>();
    }

    [Test]
    public void AStoodTownIsAloneInItsWaterAndGoneWhenTakenAway()
    {
        var world = new IslandWorld();
        var near = new List<IslandPlan>();
        foreach (var s in TownSpots.All)
        {
            var ground = new Flat();
            world.StandTown(s, ground);
            world.NearInWorld(1, s.centre, 1500f, near);
            var isle = near.Single(p => p.made == ground);
            Assert.AreEqual(s.centre, isle.centre);
            Assert.AreEqual(s.Half, isle.half);
            foreach (var p in near.Where(p => p != isle)) Assert.Greater((p.centre - s.centre).magnitude - p.half - s.Half, 0f, $"an island in {s.key}'s water");
            Assert.IsTrue(world.HandMade(1).Any(a => new Vector2(a.x, a.y) == s.centre), s.key);
        }
        world.StandTown(default, null);
        world.NearInWorld(1, TownSpots.All[1].centre, 100f, near);
        Assert.IsFalse(near.Any(p => p.made is Flat));
    }
}
