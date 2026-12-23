using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Flax (B09) without Play mode: its stands are the seed's and the same every time (D2), it grows on the first high island west of the village and not on the home island or the starting island, a stand's bundles come back a day after each is pulled, a save keeps the bundles and the pulls, and the rack has a place for each of its 24.
public class FlaxTests
{
    [Test]
    public void TheStandsAreTheSameEveryTime()
    {
        var isle = Flax.FirstIsland(1);
        Assert.IsNotNull(isle, "a high island with flax near the village");
        var a = Flax.Stands(isle);
        var b = Flax.Stands(Flax.FirstIsland(1));
        Assert.Greater(a.Count, 2, "a few stands");
        Assert.LessOrEqual(a.Count, Flax.MostStands);
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++) Assert.AreEqual(a[i], b[i]);
    }

    [Test]
    public void ItGrowsWestOfTheVillageAndNotAtHome()
    {
        var home = IslandPlan.Home(1);
        var isle = Flax.FirstIsland(1);
        Assert.AreEqual(IslandKind.High, isle.kind);
        Assert.Less(isle.centre.x, World.HomeCentre.x - 5000f, "to the west");
        Assert.AreEqual(5900f, (isle.centre - World.HomeCentre).magnitude, 300f, "about 5.9 km off the village");
        Assert.AreEqual(0, Flax.Stands(home).Count, "none on the home island");
        Assert.AreEqual(0, Flax.Stands(IslandPlan.Wreck(1)).Count, "none on the starting island");
        foreach (var at in Flax.Stands(isle))
        {
            float h = isle.Shape(new Vector2(at.x, at.z), out _, out _, out float ashore);
            Assert.Greater(h, 0.5f, "on land");
            Assert.That(ashore, Is.InRange(5f, 46f), "behind the beach");
        }
    }

    [Test]
    public void ThereIsWaterToLandFrom()
    {
        Assert.IsTrue(Flax.Landing(Flax.FirstIsland(1), out var stand, out var water));
        Assert.Less(Flax.FirstIsland(1).Height(new Vector2(water.x, water.z)), -1.4f, "a raft floats there");
        Assert.Less((new Vector2(stand.x - water.x, stand.z - water.z)).magnitude, 160f);
    }

    [Test]
    public void ABundlePulledGrowsBackInADay()
    {
        var kept = new List<FlaxPull>(Flax.Pulls);
        try
        {
            Flax.Pulls.Clear();
            Assert.AreEqual(Flax.Bundles, Flax.Left(42, 3));
            Flax.Pulls.Add(new FlaxPull { island = 42, stand = 3, at = GameClock.World - Pace.DaySeconds * 0.5 });
            Flax.Pulls.Add(new FlaxPull { island = 42, stand = 3, at = GameClock.World - Pace.DaySeconds * 0.1 });
            Flax.Pulls.Add(new FlaxPull { island = 42, stand = 3, at = GameClock.World - Pace.DaySeconds * 1.5 });
            Flax.Pulls.Add(new FlaxPull { island = 42, stand = 4, at = GameClock.World });
            Assert.AreEqual(Flax.Bundles - 2, Flax.Left(42, 3), "two pulled within the day");
            Assert.AreEqual(Flax.Bundles - 1, Flax.Left(42, 4));
            for (int i = 0; i < 6; i++) Flax.Pulls.Add(new FlaxPull { island = 7, stand = 0, at = GameClock.World });
            Assert.AreEqual(0, Flax.Left(7, 0), "never fewer than none");
            Flax.Prune();
            Assert.AreEqual(9, Flax.Pulls.Count, "the one a day and a half old is gone");
        }
        finally
        {
            Flax.Pulls.Clear();
            Flax.Pulls.AddRange(kept);
        }
    }

    [Test]
    public void ASaveKeepsTheFlax()
    {
        var a = new SaveGame
        {
            loose = new List<LooseSaved>
            {
                new() { kind = (int)LooseKind.Flax, state = (int)LooseState.Aboard, at = new Vector3(0.3f, 0.08f, 0.9f), turn = Quaternion.Euler(0f, 30f, 0f) },
                new() { kind = (int)LooseKind.Flax, state = (int)LooseState.Hung, slot = 5, at = new Vector3(1f, 2f, 3f), turn = Quaternion.identity },
            },
            pulls = new List<FlaxPull> { new() { island = (2L << 32) ^ 5, stand = 1, at = 123.25 } },
        };
        var b = SaveGame.Parse(JsonUtility.ToJson(a, true), new UnitySaveJson(), out string problem);
        Assert.IsNull(problem);
        Assert.AreEqual(2, b.loose.Count);
        Assert.AreEqual((int)LooseState.Aboard, b.loose[0].state);
        Assert.AreEqual(new Vector3(0.3f, 0.08f, 0.9f), b.loose[0].at);
        Assert.AreEqual(5, b.loose[1].slot);
        Assert.AreEqual(1, b.pulls.Count);
        Assert.AreEqual((2L << 32) ^ 5, b.pulls[0].island);
        Assert.AreEqual(123.25, b.pulls[0].at);
        var older = SaveGame.Parse("{\"version\":5,\"world\":10}", new UnitySaveJson(), out _);
        Assert.IsNotNull(older.loose, "an older save has none");
        Assert.AreEqual(0, older.loose.Count);
        Assert.AreEqual(0, older.pulls.Count);
    }

    [Test]
    public void TheRackHasAPlaceForEach()
    {
        var rack = FlaxRack.Make(new Vector3(10f, 1f, 20f), Vector3.right);
        try
        {
            var at = new List<Vector3>();
            for (int i = 0; i < FlaxRack.Slots; i++) at.Add(rack.SlotAt(i));
            for (int i = 0; i < at.Count; i++)
            {
                Assert.Greater(at[i].y, 1.1f, "hanging off the ground");
                for (int j = 0; j < i; j++) Assert.Greater((at[i] - at[j]).magnitude, 0.2f, "apart");
            }
        }
        finally
        {
            Object.DestroyImmediate(rack.gameObject);
        }
    }
}
