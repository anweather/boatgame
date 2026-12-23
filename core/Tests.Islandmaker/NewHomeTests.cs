// The island the old song leads to (S05): the rules give way in their written order, each weighing more than all before it; an island kept for the village has nobody on it and nothing built or grown on the village's ground, and is otherwise a sound island; no board, person or trader names it; and on whole worlds (long) every one has a new home with fresh water, a landing and gentle ground above it, the same on a second run and the same island the game makes when the ground is handed to it.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class NewHomeTests
{
    static readonly NewHomeRule[] Rules = (NewHomeRule[])System.Enum.GetValues(typeof(NewHomeRule));

    [Test]
    public void EachRuleWeighsMoreThanAllThatGiveWayBeforeIt()
    {
        int before = 0;
        foreach (var rule in Rules)
        {
            Assert.Greater(NewHomeRules.Weight(rule), before, rule.ToString());
            before += NewHomeRules.Weight(rule);
        }
        Assert.AreEqual(Rules.Length, Rules.Select(NewHomeRules.Words).Distinct().Count());
    }

    [Test]
    public void ItIsSeenOverTheNewGamesWorld() => Assert.AreEqual(WorldShapes.NewGameKm * 1000f, NewHomeRules.SeenOver);

    [Test]
    public void NothingIsBuiltOrGrownOnTheKeptGroundAndNobodyLivesOnItsIsland()
    {
        int settledBefore = 0, onItBefore = 0;
        foreach (var biome in new[] { "palms", "downs", "thorn" })
            for (int seed = 1; seed <= 4; seed++)
            {
                var recipe = IslandRecipe.Of(System.Array.Find(Biomes.All, b => b.id == biome), seed * 977, IslandScale.Large);
                var plain = IslandMaker.Fitted(recipe, out _);
                var was = SitePlanner.Plan(plain, SiteGrant.None);
                var land = new KeptLand { radius = NewHomeRules.VillageRound };
                land.middles.Add(was.sites[0].at);
                settledBefore += was.sites.Count(s => s.type.kind == SiteKind.Settlement);
                onItBefore += was.sites.Count(s => land.Touches(s.at, s.type.radius));
                var shape = IslandMaker.Fitted(recipe, out _);
                shape.kept = land;
                var sites = IslandMaker.Settle(shape, SiteGrant.None);
                foreach (var s in sites.sites)
                {
                    Assert.AreNotEqual(SiteKind.Settlement, s.type.kind, $"{biome} {seed}: {s.type.id}");
                    if (s.type.work != SiteWork.Gorge) Assert.IsFalse(land.Touches(s.at, s.type.radius), $"{biome} {seed}: {s.type.id} on the village's ground");
                }
                foreach (var v in sites.views.sights.Where(v => v.type.place != SightPlace.Sky && v.type.place != SightPlace.GorgeFalls && v.type.place != SightPlace.GorgeWall && !v.type.teaser)) Assert.IsFalse(land.Holds(v.at), $"{biome} {seed}: {v.type.id}");
                for (int k = 0; k < 200; k++)
                {
                    var p = land.middles[0] + IslandShape.Compass(k * 137.5f) * (land.radius * 0.99f * Mathf.Sqrt(k / 200f));
                    Assert.IsFalse(shape.FieldAt(p, out _, out _));
                    Assert.AreNotEqual(IslandGround.Field, shape.GroundAt(p));
                }
                Assert.IsNotEmpty(IslandCheck.Landings(shape));
            }
        Assert.Greater(settledBefore, 0, "someone lived on some of them before");
        Assert.Greater(onItBefore, 0);
    }

    [Test]
    public void TheIslandCacheTellsAKeptIslandFromAPlainOne()
    {
        var recipe = IslandRecipe.Of(Biomes.All[0], 5);
        var a = new KeptLand { radius = 55f };
        var b = new KeptLand { radius = 55f };
        b.middles.Add(new Vector2(10f, 20f));
        var keys = new[] { null, a, b }.Select(k => IslandsKept.KeyOf(1, 16, recipe, SiteGrant.None, null, k)).ToList();
        Assert.AreEqual(3, keys.Distinct().Count());
        Assert.AreEqual(keys[0], IslandsKept.KeyOf(1, 16, recipe, SiteGrant.None, null));
    }

    sealed class PlacedSea : IAskWorld
    {
        readonly Dictionary<int, PlacedIsland> at;

        public PlacedSea(List<PlacedIsland> placed) => at = placed.ToDictionary(p => p.key);

        public IReadOnlyList<int> Near(int place, int most) => at.Values.Where(p => p.key != place).OrderBy(p => World.Distance(at[place].centre, p.centre)).ThenBy(p => p.key).Take(most).Select(p => p.key).ToList();
        public bool Charted(int place) => place % 3 == 0;
        public bool Sighted(int place) => true;
        public string[] GoodsOf(int place) => at[place].recipe.biome.goods;
        public string[] FishOf(int place) => at[place].recipe.biome.fish;
        public string[] BeastsOf(int place) => at[place].recipe.biome.hunts;
        public string[] WrecksOf(int place) => at[place].recipe.biome.wrecks;
        public bool Peopled(int place) => true;
        public float KmBetween(int a, int b) => World.Distance(at[a].centre, at[b].centre) / 1000f;
    }

    const int Boards = 10, Days = 30;

    static (int named, int lines) Named(int seed, List<PlacedIsland> placed, WorldSites world, PlacedIsland quiet, bool kept)
    {
        int key = quiet.key, untold = kept ? key : Untold.None, named = 0, lines = 0;
        string name = world.NameOf(key);
        IAskWorld sea = new PlacedSea(placed);
        if (kept) sea = new Untold(sea, key);
        foreach (var from in placed.Where(p => p != quiet).OrderBy(p => World.Distance(p.centre, quiet.centre)).Take(Boards))
        {
            var town = TalkTests.Little("chalk", seed);
            town.place = from.key;
            town.neighbours.Clear();
            town.names.Clear();
            TalkTowns.Neighbours(town, from.centre, placed.Select(p => (p.key, world.NameOf(p.key), p.centre, true)), 12, untold);
            var people = Townsfolk.Of(town);
            void Hear(TalkLine line)
            {
                lines++;
                if (TalkWords.HasWord(line.words ?? "", name)) named++;
            }
            for (int day = 0; day < Days; day++)
                foreach (var ask in AskBoard.For(seed, from.key, day, sea))
                {
                    if (ask.steps.Any(s => s.where == key) || ask.PaysAt == key) named++;
                    Hear(Speech.Ask(people[(day * 7) % people.Count], ask, ask.offered, TalkSettings.Default));
                }
            for (int k = 0; k < town.neighbours.Count; k++)
            {
                Hear(Speech.WayFar(people[k], town.neighbours[k], 0.0, TalkSettings.Default));
                Hear(Speech.Heard(people[k], new TalkNews { kind = NewsKind.Short, good = "resin", place = town.neighbours[k].place }, 0.0, TalkSettings.Default));
            }
        }
        return (named, lines);
    }

    [Test]
    public void KeptUntoldNoBoardOrPersonNamesAnIslandTheyWouldOtherwise()
    {
        var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1));
        var world = WorldSites.Make(1, placed);
        var quiet = placed.First(p => world.GrantOf(p) != SiteGrant.City && World.Distance(p.centre, World.HomeCentre) > 30000f);
        Assert.Greater(Named(1, placed, world, quiet, false).named, 0, "spoken of when it is not kept untold");
        Assert.AreEqual(0, Named(1, placed, world, quiet, true).named);
    }

    [Test, Category("Long")]
    public void SeedsOneToFiveEachHaveANewHomeThatNobodyNames()
    {
        var said = new string[5];
        Parallel.For(1, 6, seed =>
        {
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var world = WorldSites.Make(seed, placed);
            var h = NewHome.Of(seed, placed, world);
            Assert.IsNotNull(h, $"seed {seed}");
            Assert.IsNotNull(h.water);
            Assert.IsNotNull(h.anchorage);
            Assert.IsTrue(IslandCheck.Landings(h.shape).Exists(l => l.shore == h.landing.shore));
            Assert.LessOrEqual(h.anchorage.row, NewHomeRules.LongestRow);
            Assert.IsFalse(h.sites.sites.Exists(s => s.type.kind == SiteKind.Settlement));
            Assert.GreaterOrEqual(NewHomeSearch.GentleAt(h.shape, h.ground.fire), NewHomeRules.GentleShare);
            Assert.GreaterOrEqual(h.sites.land, NewHomeRules.SmallestLand);
            Assert.AreNotEqual(SiteGrant.City, world.GrantOf(h.island));
            Assert.IsTrue(h.gaveWay.Contains(NewHomeRule.ClearOfTheLanes) || h.laneKm >= NewHomeRules.LaneClearKm, "no trader sails by it");
            var (shape, sites) = IslandsKept.SettledIn(null, "", seed, h.island.key, h.island.recipe, world.GrantOf(h.island), world.OrderOf(h.island), out _, h.shape.kept);
            CollectionAssert.AreEqual(h.sites.sites.Select(s => s.Line()), sites.sites.Select(s => s.Line()), "the game makes the same island when handed the kept ground");
            for (int k = 0; k < 50; k++)
            {
                var p = h.ground.fire + IslandShape.Compass(k * 137.5f) * (2f * k);
                Assert.AreEqual(h.shape.Height(p), shape.Height(p));
            }
            var (named, lines) = Named(seed, placed, world, h.island, true);
            Assert.AreEqual(0, named, $"seed {seed}: {world.NameOf(h.island.key)}");
            said[seed - 1] = $"seed {seed}: {h.shape.recipe.biome.name} {h.km:0.0} km off, {lines} lines and none names it; gave way: {string.Join("; ", h.gaveWay.Select(NewHomeRules.Words))}";
        });
        foreach (var s in said) TestContext.Out?.WriteLine(s);
    }

    [Test, Category("Long")]
    public void ASecondRunFindsTheSameIsland()
    {
        var found = new NewHome[2];
        Parallel.For(0, 2, k => found[k] = NewHome.Of(10, IslandWorld.Current.HandMade(10)));
        Assert.AreEqual(found[0].island.key, found[1].island.key);
        Assert.AreEqual(found[0].ground.fire, found[1].ground.fire);
        Assert.AreEqual(found[0].ground.grow, found[1].ground.grow);
        Assert.AreEqual(found[0].landing.shore, found[1].landing.shore);
        Assert.AreEqual(found[0].water, found[1].water);
        CollectionAssert.AreEqual(found[0].gaveWay, found[1].gaveWay);
    }
}
