// What makes an island alive (D37): every biome's plants come in layers (a ground layer always; a canopy and an understory where it is wooded) and name partners that grow in it too; its stone and sand cover the beach and more; its animals hold birds and prey, every hunter has prey in the same biome and a sign that warns of it, the beasts a hunt can name are among them (#1643), and of the creatures of myth no island's share holds any but the sleeping giant, five being met in ways of their own and twelve only told of; an islet carries no large land animals, every hunter an island keeps has prey there, and the same island always has the same life.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class NatureTests
{
    [Test]
    public void EveryKindOfRockIsAStoneOfItsBiome()
    {
        foreach (var b in Biomes.All)
        {
            var n = Natures.Of(b.id);
            foreach (IslandRocks.Kind kind in System.Enum.GetValues(typeof(IslandRocks.Kind)))
            {
                var stone = MadeGround.RockOf(n, kind);
                Assert.IsNotNull(stone, $"{b.id}: a stone for its {kind}");
                Assert.IsFalse(Nature.Loose(stone), $"{b.id}: its {kind} is {stone.name}, which lies loose");
                Assert.Contains(stone, n.stones, b.id);
            }
        }
        var downs = Natures.Of("downs");
        Assert.AreEqual("sarsen stones", MadeGround.RockOf(downs, IslandRocks.Kind.Boulder).name);
        Assert.AreEqual("sarsen stones", MadeGround.RockOf(downs, IslandRocks.Kind.Outcrop).name);
        Assert.AreEqual("flint nodules", MadeGround.RockOf(downs, IslandRocks.Kind.Scree).name);
        Assert.AreEqual("shingle", MadeGround.RockOf(downs, IslandRocks.Kind.Stone).name);
        Assert.AreEqual("chalk", MadeGround.RockOf(downs, IslandRocks.Kind.Block).name);
        Assert.AreEqual("granite boulders", MadeGround.RockOf(Natures.Of("pines"), IslandRocks.Kind.Boulder).name);
        Assert.AreEqual("vertebra boulders", MadeGround.RockOf(Natures.Of("whalefall"), IslandRocks.Kind.Boulder).name);
    }

    [Test]
    public void EveryBiomesPlantsGrowInLayersWithTheirPartners()
    {
        foreach (var b in Biomes.All)
        {
            var n = Natures.Of(b.id);
            Assert.AreEqual(b.id, n.biome, b.id);
            Assert.IsTrue(n.plants.Any(p => p.layer == PlantLayer.Ground), b.id + ": a ground layer");
            if (b.canopy > 0f)
            {
                Assert.IsTrue(n.plants.Any(p => p.layer == PlantLayer.Canopy), b.id + ": a canopy");
                Assert.IsTrue(n.plants.Any(p => p.layer == PlantLayer.Understory), b.id + ": an understory");
            }
            foreach (var p in n.plants)
            {
                Assert.Greater(p.with.Length, 0, $"{b.id}: {p.name} grows with something");
                foreach (var w in p.with) Assert.IsNotNull(n.Plant(w), $"{b.id}: {p.name}'s partner {w}");
                Assert.LessOrEqual(p.height.x, p.height.y, p.name);
                Assert.Greater(p.grounds.Length, 0, p.name);
            }
        }
    }

    [Test]
    public void EveryBiomeHasItsStoneFromTheBeachUp()
    {
        foreach (var b in Biomes.All)
        {
            var n = Natures.Of(b.id);
            Assert.GreaterOrEqual(n.stones.Count, 2, b.id);
            Assert.IsTrue(n.stones.Any(s => s.place == StonePlace.Beach), b.id + ": what the beach is made of");
            Assert.IsTrue(n.stones.Any(s => s.place != StonePlace.Beach), b.id + ": what the land is made of");
        }
    }

    [Test]
    public void EveryHunterHasPreyAndASign()
    {
        foreach (var b in Biomes.All)
        {
            var n = Natures.Of(b.id);
            Assert.IsTrue(n.animals.Any(a => a.role == LifeRole.Bird), b.id + ": birds");
            Assert.IsTrue(n.animals.Any(a => a.role == LifeRole.Prey), b.id + ": prey");
            foreach (var a in n.animals)
            {
                foreach (var e in a.eats) Assert.IsNotNull(n.Animal(e), $"{b.id}: {a.name} eats {e}");
                if (a.Hunts || a.role == LifeRole.Myth) Assert.IsNotEmpty(a.tell, $"{b.id}: {a.name} has a sign (D2)");
                if (a.role == LifeRole.Myth && a.name != "the giant") Assert.GreaterOrEqual(a.strangeFrom, 0.5f, $"{b.id}: {a.name} only on strange islands");
            }
        }
    }

    [Test]
    public void ABiomesBeastsLiveThereAndHaveASign()
    {
        int beasts = 0;
        foreach (var b in Biomes.All)
            foreach (var name in b.hunts)
            {
                beasts++;
                var a = Natures.Of(b.id).Animal(name);
                Assert.IsNotNull(a, $"{b.id}: a hunt can name the {name}, and no {name} lives there");
                Assert.IsTrue(a.Hunts, $"{b.id}: the {name} hunts");
                Assert.IsNotEmpty(a.tell, $"{b.id}: the {name} has a sign (D2)");
            }
        Assert.GreaterOrEqual(beasts, 7);
    }

    [Test]
    public void AHuntNamesOnlyABeastOfTheIslandsOwnLife()
    {
        int named = 0, none = 0;
        foreach (var b in Biomes.All)
            for (int k = 0; k < 40; k++)
            {
                var r = IslandRecipe.Of(b, 500 + k * 37);
                var life = IslandNature.For(r, (SiteSize)(k % 4));
                foreach (var name in life.Beasts)
                {
                    named++;
                    Assert.IsTrue(life.animals.Exists(a => a.name == name && a.Hunts), $"{b.id} {(SiteSize)(k % 4)}: {name}");
                    CollectionAssert.Contains(b.hunts, name);
                }
                if (b.hunts.Length > 0 && life.Beasts.Length == 0) none++;
            }
        Assert.Greater(named, 40);
        Assert.Greater(none, 40, "an islet of a tiger's biome holds no tiger, so no hunt names one there");
    }

    [Test]
    public void AnIslandsLifeFitsItsSize()
    {
        int differ = 0;
        foreach (var b in Biomes.All)
            for (int k = 0; k < 6; k++)
            {
                var r = IslandRecipe.Of(b, 500 + k * 37);
                r.strangeness = k % 2 == 0 ? 0.2f : 0.9f;
                var size = (SiteSize)(k % 4);
                var life = IslandNature.For(r, size);
                foreach (var a in life.animals)
                {
                    if (a.role == LifeRole.Bird || a.role == LifeRole.Fish) continue;
                    Assert.GreaterOrEqual(size, Nature.RoomFor(a.body), $"{b.id} {size}: {a.name} needs a bigger island");
                    if (a.strangeFrom > 0f) Assert.GreaterOrEqual(r.strangeness, a.strangeFrom, a.name);
                }
                foreach (var h in life.Predators) Assert.IsTrue(life.animals.Any(x => h.eats.Contains(x.name)), $"{b.id}: {h.name} has prey here");
                Assert.IsTrue(life.plants.Any(), b.id);
                var again = IslandNature.For(r, size);
                Assert.AreEqual(string.Join(",", life.animals.Select(a => a.name)), string.Join(",", again.animals.Select(a => a.name)));
                var other = IslandNature.For(IslandRecipe.Of(b, 9000 + k * 41), size);
                if (string.Join(",", other.animals.Select(a => a.name)) != string.Join(",", life.animals.Select(a => a.name))) differ++;
            }
        Assert.Greater(differ, Biomes.All.Length, "islands of one biome differ");
    }

    [Test]
    public void SeventeenCreaturesOfMythFiveMetAndTwelveToldOf()
    {
        var myths = Biomes.All.SelectMany(b => Natures.Of(b.id).animals).Where(a => a.role == LifeRole.Myth).ToList();
        Assert.AreEqual(17, myths.Count);
        CollectionAssert.AreEquivalent(new[] { Natures.Roc, Natures.Raptors, Natures.LongNeck, Natures.Unicorn, Natures.Giant }, myths.Where(a => a.met).Select(a => a.name));
        Assert.IsFalse(Biomes.All.SelectMany(b => Natures.Of(b.id).animals).Any(a => a.met && a.role != LifeRole.Myth), "met is said of a creature of myth alone");
    }

    [Test]
    public void NoIslandIsDealtACreatureOfMythButTheGiantItsOwn()
    {
        int giants = 0;
        foreach (var b in Biomes.All)
            foreach (SiteSize size in System.Enum.GetValues(typeof(SiteSize)))
                for (int k = 0; k < 20; k++)
                {
                    var r = IslandRecipe.Of(b, 77 + k * 53);
                    r.strangeness = 1f;
                    foreach (var a in IslandNature.For(r, size).animals.Where(a => a.role == LifeRole.Myth))
                    {
                        Assert.AreEqual(Natures.Giant, a.name, $"{b.id} {size}");
                        Assert.AreEqual(WorldSites.GiantBiome, b.id);
                        giants++;
                    }
                }
        int largeEnough = System.Enum.GetValues(typeof(SiteSize)).Cast<SiteSize>().Count(z => z >= SiteSize.Large);
        Assert.AreEqual(20 * largeEnough, giants, "every sleeping giant large or larger is one");
    }
}
