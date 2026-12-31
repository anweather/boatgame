// The one island of dinosaurs in a world (K44): each world has one, a large, strange cloud jungle the ship can anchor off, no city, with nobody living on it; a world with no such jungle has one made with its land kept as placed; the same on a second making, and every other island's grant and recipe as they would be without it.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class DinosaurIslandTests
{
    static (List<PlacedIsland> placed, WorldSites w) World1(int seed)
    {
        var placed = IslandLayout.All(seed, new IslandWorld(IslandWorld.Current.Options).HandMade(seed));
        return (placed, WorldSites.Make(seed, placed));
    }

    static void HasOne(int seed)
    {
        var (placed, w) = World1(seed);
        var wild = placed.Where(p => w.GrantOf(p) == SiteGrant.Wild).ToList();
        Assert.AreEqual(1, wild.Count, $"seed {seed}: one island of dinosaurs");
        var p = wild[0];
        Assert.AreEqual(w.dinosaurKey, p.key);
        Assert.AreEqual(DinosaurIsland.Jungle, p.recipe.biome.id, $"seed {seed}");
        Assert.GreaterOrEqual(p.recipe.strangeness, DinosaurIsland.StrangeFrom, $"seed {seed}");
        Assert.AreEqual(SiteSize.Large, SiteRules.SizeOf(p.recipe.EstimatedLand), $"seed {seed}");
        var again = WorldSites.Make(seed, placed);
        Assert.AreEqual(w.dinosaurKey, again.dinosaurKey, $"seed {seed}: the same made again");
        Assert.AreEqual(DinosaurIsland.Jungle, p.recipe.biome.id, $"seed {seed}: and still a jungle");
    }

    [Test]
    public void EachWorldHasOneIslandOfDinosaurs([Values(1, 2, 3, 4)] int seed) => HasOne(seed);

    [Test, Category("Long")]
    public void EachOfSixtyWorldsHasOne() => Enumerable.Range(1, 60).AsParallel().ForAll(HasOne);

    [Test]
    public void NobodyLivesThereAndTheShipCanAnchorOff([Values(1, 2, 4)] int seed)
    {
        var (placed, w) = World1(seed);
        var (shape, sites) = IslandsKeptInTheCore.Settled(seed, placed.First(p => p.key == w.dinosaurKey), w);
        CollectionAssert.IsEmpty(sites.sites.Where(s => s.type.peopled).Select(s => s.type.id));
        CollectionAssert.IsEmpty(SiteRules.Faults(sites));
        var best = ShipAccess.Best(shape);
        Assert.IsNotNull(best);
        Assert.LessOrEqual(best.row, ShipAccess.LongestRow);
    }

    [Test]
    public void AWorldWithNoSuchJungleHasOneMadeWithItsLandKept()
    {
        var (placed, w) = World1(4);
        var p = placed.First(x => x.key == w.dinosaurKey);
        Assert.IsNotNull(p.asPlaced);
        Assert.AreNotEqual(DinosaurIsland.Jungle, p.asPlaced.biome.id);
        var was = new IslandShape(p.asPlaced);
        var now = new IslandShape(p.recipe);
        for (int k = 0; k < 200; k++)
        {
            var at = new Vector2(Mathf.Cos(k * 2.4f), Mathf.Sin(k * 2.4f)) * (k * 4f);
            Assert.AreEqual(was.Height(at), now.Height(at));
        }
    }

    [Test]
    public void TheJunglesOtherAnimalsLiveThereTooButNoJaguar()
    {
        for (int seed = 1; seed < 40; seed++)
        {
            var recipe = IslandRecipe.Of(Biomes.Find(DinosaurIsland.Jungle), seed * 31);
            var names = DinosaurIsland.NatureOf(recipe).animals.Select(a => a.name).ToList();
            CollectionAssert.Contains(names, Natures.LongNeck);
            CollectionAssert.Contains(names, Natures.Raptors);
            CollectionAssert.DoesNotContain(names, DinosaurIsland.Jaguar);
            CollectionAssert.IsSubsetOf(IslandNature.For(recipe, SiteSize.Large).animals.Select(a => a.name).Where(n => n != DinosaurIsland.Jaguar), names);
        }
    }

    [Test]
    public void EveryoneWhoLivesInASiteIsKnown()
    {
        foreach (var t in SiteTypes.All)
            if (t.kind == SiteKind.Settlement) Assert.IsTrue(t.peopled, t.id);
        Assert.IsTrue(SiteTypes.Find("lighthouse").peopled);
        Assert.IsFalse(SiteTypes.Find("ruins").peopled);
    }
}
