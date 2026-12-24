// What becomes of a friend's old raft: a save written by 0.0.13's own code (core/Tests/save-0.0.13-on-the-forest-island.json: the raft in the forest island's cove, the player at its spring, a friend on its hill, an own raft tied at the dock, things at home, on the waking island and on the forest island) loaded in the world as it is now, where the forest island stands 11 km from where it stood and has another shape; and the save itself kept beside the new one.
using System.IO;
using NUnit.Framework;
using UnityEngine;

public class OldRaftTests
{
    const int Seed = 1;
    static readonly ISaveFormat Json = new SaveJson();

    static string Text => File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "save-0.0.13-on-the-forest-island.json"));

    static SaveGame Old()
    {
        var save = SaveGame.Parse(Text, Json, out string problem);
        Assert.IsNull(problem);
        Assert.AreEqual(20, save.version);
        Assert.AreEqual("0.0.13", save.game);
        return save;
    }

    static SaveGame Loaded(IslandWorld world, out SaveGame old)
    {
        var save = Old();
        old = Old();
        var before = OldWorld.For(save.version, Seed, world);
        save.Lifted(before.Person, before.Afloat);
        var lift = HomeLift.For(Seed, save.homeGrown, world);
        if (lift != null) save.Lifted(lift.Onto);
        return save;
    }

    static Vector2 Flat(Vector3 at) => new(at.x, at.z);

    static void OnDryGround(string what, IslandPlan island, Vector3 at)
    {
        Assert.IsTrue(island.Covers(Flat(at)), what + ": on the island");
        float ground = island.Height(Flat(at));
        TestContext.Out?.WriteLine($"{what}: {at}, the ground {ground:0.00}");
        Assert.Greater(ground, 0.2f, what + ": dry ground");
        Assert.That(at.y - ground, Is.InRange(-0.01f, OldWorld.Clear + 0.5f), what + ": on it, not under it nor up in the air");
    }

    [Test]
    public void WithoutTheMendHeStandsInTheOpenSeaWhereTheForestIslandWas()
    {
        var world = new IslandWorld(new IslandOptions());
        var old = Old();
        Assert.Greater(old.standing.y, 100f, "saved high on the forest island");
        Assert.IsFalse(world.Forest(Seed).Covers(Flat(old.standing)), "the forest island stands elsewhere now");
        Assert.Greater((world.Forest(Seed).centre - Flat(old.standing)).magnitude, 10000f);
        Assert.Less(OldWorld.For(old.version, Seed, world).Ground(Flat(old.standing), out _), -OldWorld.Ashore, "open sea");
    }

    [Test]
    public void TheRaftThePlayerAndTheirThingsGoWithTheForestIsland([Values(false, true)] bool everythingNew)
    {
        var world = new IslandWorld(new IslandOptions(cayMade: everythingNew));
        var save = Loaded(world, out var old);
        var forest = world.Forest(Seed);
        OnDryGround("the player who saved at the spring", forest, save.standing);
        OnDryGround("the friend on the hill", forest, save.crew[0].standing);
        OnDryGround("the timber at the landing", forest, save.loose[1].at);
        OnDryGround("the resin on the top", forest, save.loose[2].at);
        Assert.AreEqual(old.raftAt.y, save.raftAt.y, "the raft floats at the height she did");
        Assert.Less(forest.Height(Flat(save.raftAt)), -0.5f, "with water under her");
        Assert.Less((Flat(save.raftAt) - forest.tall.landingWater).magnitude, 1f, "in the same cove");
        Assert.AreEqual(1, save.raftCloth, "under the sail they wove");
        Assert.AreEqual(1, save.loomWoven);
        Assert.AreEqual(2, save.canoeLogs, "the logs brought to the canoe yard still count");
        Assert.IsFalse(save.PolesSaved, "it knew of no boat hook and no oar, so the village's stay on its dock");
        Assert.IsTrue(new SaveGame().PolesSaved);
    }

    [Test]
    public void WhatWasAtHomeIsAtHome([Values(false, true)] bool everythingNew)
    {
        var world = new IslandWorld(new IslandOptions(cayMade: everythingNew));
        var save = Loaded(world, out var old);
        Assert.AreEqual(old.ownRafts[0].at, save.ownRafts[0].at, "the raft tied at the dock is where she was tied");
        Assert.AreEqual(0, save.ownRafts[0].tiedTo);
        Assert.Less(world.Home(Seed).Height(Flat(save.ownRafts[0].at)), 0f, "afloat");
        OnDryGround("the flax on home's old west beach", world.Home(Seed), save.loose[0].at);
        var isle = world.Wreck(Seed);
        Assert.GreaterOrEqual(save.loose[3].at.y, isle.Height(Flat(save.loose[3].at)), "the torch on the waking island is not under its ground");
        Assert.AreEqual(old.loose[4].at, save.loose[4].at, "what lies aboard lies aboard");
    }

    [Test]
    public void ABoatWhereTheForestIslandStandsNowIsInOpenSea()
    {
        var world = new IslandWorld(new IslandOptions());
        var before = OldWorld.For(20, Seed, world);
        var forest = world.Forest(Seed);
        var inTheHill = new Vector3(forest.tall.top.x, 0.3f, forest.tall.top.y);
        var at = before.Afloat(inTheHill);
        Assert.AreEqual(0.3f, at.y);
        Assert.Less(before.Ground(Flat(at), out _), -OldWorld.Ashore);
        var wave = new Vector3(3000f, 2.5f, 3000f);
        Assert.AreEqual(wave, before.Afloat(wave), "a raft high on a swell at sea is left where she is");
    }

    [Test]
    public void WhoeverStoodOnAnIslandThatIsGoneComesToByTheDock()
    {
        var world = new IslandWorld(new IslandOptions());
        var before = OldWorld.For(20, Seed, world);
        var gone = new Vector3(5239f, 2.3f, -5614f);
        OnDryGround("the first", world.Home(Seed), before.Person(gone));
        var second = before.Person(gone);
        OnDryGround("the second", world.Home(Seed), second);
        Assert.Less((Flat(second) - world.Home(Seed).dockFrom).magnitude, 12f, "by the dock");
    }

    [Test]
    public void ARaftHalfBuiltHasItsLogsOnTheBeachOfTheIslandAsItIsNow([Values(1, 2, 3)] int seed)
    {
        var was = new IslandWorld(new IslandOptions()).Wreck(seed);
        var world = new IslandWorld(new IslandOptions(cayMade: true));
        var now = world.Wreck(seed);
        OldWorld before = null;
        int intoTheSea = 0;
        for (int bearing = 0; bearing < 360; bearing += 5)
        {
            if (bearing % 50 == 0) before = OldWorld.For(20, seed, world);
            var way = IslandPlan.Compass(bearing);
            float r = 2f;
            while (r < was.radius * 2f && was.Height(was.centre + way * r) > 0.6f) r += 0.5f;
            var log = was.centre + way * r;
            if (now.Height(log) < 0f) intoTheSea++;
            var at = before.Person(new Vector3(log.x, was.Height(log) + 0.17f, log.y));
            Assert.Greater(now.Height(Flat(at)), 0f, $"a log {bearing} degrees round the old beach is on land");
            Assert.Less((Flat(at) - now.dockFrom).magnitude, 200f, "on the island where the raft is built");
        }
        TestContext.Out?.WriteLine($"seed {seed}: {intoTheSea} of 72 places on the old beach are sea now");
        Assert.Greater(intoTheSea, 0);
    }

    [Test]
    public void ASaveSinceTheForestIslandMovedIsLeftAlone()
    {
        var world = new IslandWorld(new IslandOptions());
        Assert.IsNull(OldWorld.For(OldWorld.ForestMovedAt, Seed, world));
        Assert.IsNull(OldWorld.For(SaveGame.Version, Seed, world));
        Assert.IsNotNull(OldWorld.For(OldWorld.ForestMovedAt - 1, Seed, world));
    }

    [Test]
    public void TheOldSaveIsKeptBesideTheNewOneHoweverOftenOneSaves()
    {
        var store = new MemorySaveStore();
        store.Put("save.json", Text);
        for (int i = 0; i < 3; i++) SaveGame.Write(store, "save.json", new SaveGame { game = "0.0.14", world = i }, Json);
        Assert.AreEqual(Text, store.Text("save.from-0.0.13.json"), "to the letter, for whoever goes back");
        Assert.AreEqual(2.0, SaveGame.Read(store, "save.json", Json, out _).world);
        CollectionAssert.AreEquivalent(new[] { "save.json", "save.bak", "save.from-0.0.13.json" }, store.Texts.Keys);
    }
}
