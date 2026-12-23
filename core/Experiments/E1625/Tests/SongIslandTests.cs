// The three islands the old song could end on (#1625), each held to what the end of the story needs: its size and height, a landing and water for the ship close in, fresh water heard from the camp, level ground for the village and as much again, a high place walked to; the same island every time it is made; and held by the game's island file and read back by the game's own reader.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[TestFixture("sail")]
[TestFixture("sisters")]
[TestFixture("door")]
public class SongIslandTests
{
    static readonly Dictionary<string, SongIsland> made = new();
    readonly string key;
    SongIsland land;

    public SongIslandTests(string key) => this.key = key;

    [OneTimeSetUp]
    public void Make()
    {
        lock (made)
        {
            if (!made.TryGetValue(key, out land)) made[key] = land = SongIsland.Of(key).Made();
        }
    }

    [Test]
    public void ItIsAsBigAndAsHighAsTheEndOfAStoryNeeds()
    {
        var (hectares, highest, _) = land.Size();
        Assert.That(hectares, Is.InRange(60f, 150f));
        Assert.That(highest, Is.InRange(200f, 400f));
    }

    [Test]
    public void TheVillageAndAsMuchAgainHaveLevelGround()
    {
        Assert.That(land.Gentle(land.Village), Is.GreaterThan(0.9f), "the village");
        Assert.That(land.Gentle(land.Growing), Is.GreaterThan(0.9f), "as much again");
        Assert.That((land.Village - land.Growing).magnitude, Is.GreaterThan(2f * SongIsland.VillageRound - 12f), "the two apart");
        Assert.That(land.Height(land.Camp), Is.GreaterThan(2.5f), "the camp over the tide and the surf");
    }

    [Test]
    public void TheCampIsAMinuteFromTheLandingAndTheHighPlaceAQuarterOfAnHour()
    {
        Assert.That(land.ways[0].minutes, Is.LessThan(2f));
        var up = land.ways.Find(w => w.name.Contains("high place"));
        Assert.That(up.minutes, Is.LessThan(15f));
        foreach (var w in land.ways) Assert.That(w.steepest, Is.LessThan(SongIsland.SteepestWay), w.name);
        Assert.That(land.Surface(land.High), Is.GreaterThan(120f));
    }

    [Test]
    public void FreshWaterFallsWithinHearingOfTheCamp()
    {
        Assert.That(land.falls, Is.Not.Empty);
        Assert.That(land.falls[0].top - land.falls[0].bottom, Is.GreaterThan(12f));
        Assert.That((land.falls[0].foot - land.Camp).magnitude, Is.LessThan(250f));
        Assert.That(land.WaterOff(land.WaterDrawn), Is.LessThan(12f), "water to draw near the camp");
    }

    [Test]
    public void AStreamNeverRunsUphill()
    {
        foreach (var s in land.streams)
            for (int k = 1; k < s.level.Count; k++) Assert.That(s.level[k], Is.LessThan(s.level[k - 1]));
    }

    [Test]
    public void TheShipSailsInAndLiesARowFromTheLanding()
    {
        Assert.That(Walked.WayIn(land, out float wide), Is.True);
        Assert.That(wide, Is.GreaterThan(40f));
        Assert.That((land.Anchorage - land.Landing).magnitude, Is.LessThan(300f));
        Assert.That(-land.Height(land.Anchorage), Is.GreaterThan(4.5f));
    }

    [Test]
    public void ARaftLandsFromTheOpenSea() =>
        Assert.That(IslandCheck.Landings(land.Height, p => land.Height(p) > 0f && land.Slope(p) < 0.3f ? IslandGround.Beach : IslandGround.Cliff, SongIsland.HalfSide - 20f), Is.Not.Empty);

    [Test]
    public void MadeAgainItIsTheSame() => Assert.That(SongIsland.Of(key).Made().heights, Is.EqualTo(land.heights));

    [Test]
    public void TheGamesIslandFileHoldsIt()
    {
        var (header, rows) = IslandHeld.Of(land);
        var read = IsleFileGround.Of(header, rows);
        Assert.That(IslandHeld.FarthestOff(land, read), Is.LessThan(IslandHeld.Unit));
        Assert.That(read.Peak, Is.EqualTo(land.Size().highest).Within(IslandHeld.Unit));
        Assert.That(read.GroundAt(land.Village), Is.EqualTo(MadeLook.Low));
        Assert.That(read.GroundAt(land.Anchorage), Is.EqualTo(MadeLook.Sea));
    }
}

public class EveningDoorTests
{
    [Test]
    public void TheShipPassesUnderTheArchWithHerMastsStanding()
    {
        var door = SongIsland.Of("door").Made();
        float lowest = float.MaxValue, deepest = float.MinValue;
        for (float x = -340f; x < -270f; x += 2f)
            for (float z = -20f; z <= 20f; z += 4f)
            {
                var p = new Vector2(x, DoorIsland.DoorNorth + z);
                deepest = Mathf.Max(deepest, door.Height(p));
                if (door.Vaulted(p, out float under, out _)) lowest = Mathf.Min(lowest, under);
            }
        Assert.That(lowest, Is.InRange(60f, 120f), "the stone over the water where she passes");
        Assert.That(deepest, Is.LessThan(-4.5f), "the water under her");
    }

    [Test]
    public void TheEveningSunComesInByTheDoorToTheVillage()
    {
        var door = SongIsland.Of("door").Made();
        var village = door.Village;
        var way = (new Vector2(-312f, DoorIsland.DoorNorth) - village).normalized;
        for (float t = 60f; t < 900f; t += 3f)
        {
            var p = village + way * t;
            float ray = door.Height(village) + 1.7f + t * Mathf.Tan(3f * Mathf.Deg2Rad);
            bool vault = door.Vaulted(p, out float under, out _);
            if (vault) Assert.That(ray, Is.LessThan(under), $"{t} m off, under the arch");
            Assert.That(ray, Is.GreaterThan(door.Height(p)), $"{t} m off, over the ground");
        }
    }
}
