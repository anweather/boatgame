// Where the ship is put to sea before a place (SeaStarts): only the places that stand are offered and the game opens at the one its flag names; and off every kind of island she lies in open water deep enough for her, no farther from its landing or its crack than is said, so nobody begins aground.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SeaStartsTests
{
    const float Draws = 2.5f;

    static float BedUnder(IMadeGround ground, Vector2 centre, SeaStart.OffShore berth) => ground.Shape(new Vector2(berth.at.x, berth.at.z) - centre, out _, out _, out _);

    [Test]
    public void OnlyThePlacesThatStandAreOfferedAndTheGameOpensAtTheOneItsFlagNames()
    {
        Assert.IsFalse(SeaStarts.All(new[] { "game", "-door-start" }).Any(v => v.stands || v.starts));
        Assert.AreEqual("Sail to the Evening Door", SeaStarts.All(new[] { "game", DoorRockSwitch.Asked, "-door-start" }).Single(v => v.starts).row);
        Assert.IsFalse(SeaStarts.All(new[] { "game", DoorRockSwitch.Asked }).Any(v => v.starts));
    }

    [Test]
    public void BeforeTheDoorSheLiesWestOfItWithItsArchAsideOfHerBow()
    {
        var berth = SeaStarts.ToTheDoor(1);
        Assert.AreEqual(SeaStarts.DoorOff, EveningDoorPlace.Centre.x - berth.at.x, 0.01f);
        Assert.AreEqual(SeaStarts.DoorAside, Mathf.DeltaAngle(90f, berth.bearing), 0.01f);
    }

    [Test]
    public void OffPoolsSpiresAndStemsSheLiesInDeepWater()
    {
        var before = IslandWorld.Use(new IslandWorld());
        try
        {
            new SpireIslesHanded(IslandWorld.Current).HandIn();
            new PoolIslesHanded(IslandWorld.Current).HandIn();
            new StemIslesHanded(IslandWorld.Current).HandIn();
            var pools = PoolIslesHanded.Current.Nearest(1, World.HomeCentre);
            Assert.Less(BedUnder(pools.Ground, pools.place.centre, SeaStarts.ToThePools(1)), -Draws);
            var spires = SpireIslesHanded.Current.Nearest(1, SpireSize.Small, World.HomeCentre);
            var small = SeaStarts.ToTheSpires(1, SpireSize.Small);
            Assert.Less(BedUnder(spires.Ground, spires.place.centre, small), -Draws);
            Assert.IsNull(small.cloud);
            var stem = StemIslesHanded.Current.Nearest(1, World.HomeCentre);
            Assert.AreEqual(SeaStarts.CrackOff, (SeaStarts.UnderTheStem(1).at - stem.MooredInWorld).magnitude, 0.1f);
        }
        finally
        {
            IslandWorld.Use(before);
        }
    }
}
