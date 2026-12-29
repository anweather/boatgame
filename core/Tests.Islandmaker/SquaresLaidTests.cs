// A great city's squares lived in (SquaresLaid, #1790, -squares-lived-in): the feet's ways are kept free whatever a square is used for, its things are off every path and out of one another, a market is closed by houses and its stalls differ, every city makes what it does not say it goes without in few enough triangles, water falls down, and the people who are asked for come, each once.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SquaresLaidTests
{
    static readonly string[] Cities = { "chalk", "bone", "cap", "cone", "giant", "rookery", "salt", "stilt" };

    static SquareKit Kit(string city) => KitBuildings.City(city).squares;

    static SquareSite Site(string use, float radius, float[] ways, SquareKit kit, float half = 3f)
    {
        var s = new SquareSite { name = "Test Stone", use = use, trade = "bread", radius = radius, at = new Vector2(40f, -12f), seed = Mathf.RoundToInt(radius * 7f) + ways.Length, rows = kit.rows, without = kit.without };
        s.stones.Add((s.at, 0.8f));
        for (int k = 0; k < ways.Length; k++)
        {
            float a = ways[k] * Mathf.Deg2Rad;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            s.mouths.Add(new SquareMouth(s.at + way * radius, -way, k == ways.Length - 1 && ways.Length > 3 ? 1.2f : half, k != ways.Length - 1 || ways.Length <= 3));
        }
        return s;
    }

    static readonly float[][] Ways = { new[] { 10f, 190f }, new[] { 20f, 140f, 260f }, new[] { 0f, 80f, 170f, 250f, 310f }, new[] { 15f, 70f, 130f, 200f, 260f, 330f } };

    static IEnumerable<SquareLaid> All(SquareKit kit)
    {
        foreach (string use in SquareUse.All)
            foreach (float radius in use == SquareUse.Market ? new[] { 24f, 30f } : new[] { 6f, 8f, 10f, 12f, 16f, 20f, 24f })
                foreach (var ways in Ways) yield return SquareLaying.Lay(Site(use, radius, ways, kit));
    }

    [Test]
    public void ABodyWalksFromEveryWayInToEveryOtherAndToEveryCounter([ValueSource(nameof(Cities))] string city)
    {
        var kit = Kit(city);
        foreach (var l in All(kit))
        {
            var feet = new SquareFeet(l, l.things.Select(t => (t, piece: kit.make(t))).Where(x => x.piece != null).SelectMany(x => SquareFeet.Boxes(x.t, x.piece)));
            Assert.IsEmpty(feet.blocked, $"{l.site.use} of {l.site.radius} m with {l.site.mouths.Count} ways in");
            Assert.Greater(feet.asked, 0);
        }
    }

    [Test]
    public void EveryThingIsOffTheFeetsWaysAndOutOfTheOthers()
    {
        foreach (var l in All(Kit("chalk")))
            for (int i = 0; i < l.things.Count; i++)
            {
                var t = l.things[i];
                if (t.kind is SquareKind.Row or SquareKind.Arch or SquareKind.BackYard) continue;
                Assert.Greater(l.Still(t.on.mid), 0f, $"{t.kind} stands in the way, {l.site.use} {l.site.radius}");
                bool underTheWalk = t.kind == SquareKind.WallBench;
                foreach (var o in l.things.Skip(i + 1).Where(o => t.kind != SquareKind.GardenWall || o.kind != SquareKind.GardenWall).Where(o => !underTheWalk || o.kind != SquareKind.Row)) Assert.IsFalse(t.on.Meets(o.on, -0.05f) && !(o.kind == SquareKind.WallBench && t.kind == SquareKind.Row), $"{t.kind} in {o.kind}, {l.site.use} {l.site.radius}");
            }
    }

    [Test]
    public void AMarketIsARoomOfHousesWithItsMiddleFree()
    {
        var l = SquareLaying.Lay(Site(SquareUse.Market, 30f, Ways[2], Kit("chalk"), 4.5f));
        Assert.GreaterOrEqual(l.Count(SquareKind.Row), 14, "houses round it");
        Assert.AreEqual(1, l.Count(SquareKind.Fountain));
        Assert.AreEqual(1, l.Count(SquareKind.Hall), "the largest has its hall");
        Assert.GreaterOrEqual(l.Count(SquareKind.ClothStall), 8);
        Assert.AreEqual(3, l.Count(SquareKind.Kiosk));
        Assert.IsTrue(l.things.TrueForAll(t => t.on.Off(l.site.at) > 1.3f), "the stone's place is free");
        Assert.Greater((l.things.Find(t => t.kind == SquareKind.Fountain).on.mid - l.site.at).magnitude, 5f, "the fountain stands off the middle");
        foreach (var house in l.things.Where(t => t.kind == SquareKind.Row)) Assert.Greater(Vector2.Dot(house.on.front, (l.site.at - house.on.mid).normalized), 0.7f, "a house looks into the square");
    }

    [Test]
    public void AfterDarkASquareHasLampsLitWindowsAndOneKioskOpen()
    {
        var kit = Kit("chalk");
        var l = SquareLaying.Lay(Site(SquareUse.Market, 30f, Ways[2], kit, 4.5f));
        var made = l.things.Select(t => (t, piece: kit.make(t))).Where(x => x.piece != null).ToList();
        Assert.AreEqual(1, made.Count(x => x.t.kind == SquareKind.Kiosk && x.piece.lamps.Count > 0), "one kiosk's lamp burns");
        Assert.AreEqual(1, l.things.Count(t => t.late));
        Assert.GreaterOrEqual(made.Count(x => x.t.kind == SquareKind.Row && x.piece.lamps.Count > 0), 4, "lamps on the walk");
        Assert.GreaterOrEqual(made.Count(x => x.t.kind == SquareKind.Row && x.piece.recipe.windows.Count > 0), 10, "panes to light");
        var water = l.things.Find(t => t.kind == SquareKind.Fountain);
        Assert.IsTrue(made.Any(x => x.t.kind == SquareKind.Lamp && x.piece.lamps.Count > 0 && (x.t.on.mid - water.on.mid).magnitude < 8f), "a lamp by the fountain");
    }

    [Test]
    public void ASquareHasSeatsFacingItsWaterAndNoOpenEdgeOrBareBack()
    {
        foreach (float radius in new[] { 12f, 16f, 20f, 24f })
        {
            var l = SquareLaying.Lay(Site(SquareUse.Crossing, radius, Ways[0], Kit("chalk")));
            var water = l.things.Find(t => t.kind == SquareKind.Fountain);
            Assert.IsTrue(l.things.Any(t => t.kind == SquareKind.WallBench && Vector2.Dot(t.on.front, (water.on.mid - t.on.mid).normalized) > 0.9f && (t.on.mid - water.on.mid).magnitude < 7f), $"a seat facing the fountain, {radius}");
            Assert.GreaterOrEqual(l.Count(SquareKind.BackYard), l.Count(SquareKind.Row) / 2, $"a yard behind most houses, {radius}");
            Assert.GreaterOrEqual(l.Count(SquareKind.WallBench), radius < 14f ? 2 : 4, $"seats, {radius}");
        }
        var open = Site(SquareUse.Quiet, 8f, Ways[0], Kit("chalk"));
        Assert.GreaterOrEqual(SquareLaying.Lay(open).Count(SquareKind.GardenWall), 6, "a small square with no houses is closed by a wall");
    }

    [Test]
    public void NoTwoStallsBesideOneAnotherSellTheSameInTheSameColours()
    {
        var kit = Kit("chalk");
        var l = SquareLaying.Lay(Site(SquareUse.Market, 30f, Ways[1], kit));
        var stalls = l.things.Where(t => t.kind == SquareKind.ClothStall).ToList();
        Assert.IsTrue(stalls.Any(t => t.shut) && stalls.Any(t => !t.shut), "some are shut");
        for (int k = 1; k < stalls.Count; k++) Assert.AreNotEqual(stalls[k - 1].word, stalls[k].word);
        Assert.Greater(stalls.Select(t => string.Join(",", KitMesh.Of(kit.make(t).recipe).skins.Select(s => s.look + s.vertices.Count))).Distinct().Count(), stalls.Count - 1);
    }

    [Test]
    public void TheSameSquareIsLaidTheSame()
    {
        string Told(SquareLaid l) => string.Join(";", l.things.Select(t => $"{t.kind} {t.on.mid} {t.on.front} {t.word} {t.shut} {t.seed}"));
        foreach (string use in SquareUse.All) Assert.AreEqual(Told(SquareLaying.Lay(Site(use, 20f, Ways[2], Kit("chalk")))), Told(SquareLaying.Lay(Site(use, 20f, Ways[2], Kit("chalk")))));
    }

    static SquareThing Thing(string kind, int seed, string word)
    {
        var size = kind == SquareKind.Row ? new Vector2(5.3f, SquareRows.Deep) : kind == SquareKind.Arch ? new Vector2(5f, SquareRows.ArchDeep) : kind == SquareKind.Pipe ? new Vector2(0.42f, 1.6f) : kind == SquareKind.GardenWall ? new Vector2(2.6f, 0.42f) : kind == SquareKind.BackYard ? new Vector2(5.3f, 4.4f) : SquareSizes.Of(kind);
        return new SquareThing(kind, new SquareOblong(Vector2.zero, Vector2.up, size.x, size.y), seed, word);
    }

    [Test]
    public void EveryCityMakesWhatItDoesNotGoWithoutInFewTriangles([ValueSource(nameof(Cities))] string city)
    {
        var kit = Kit(city);
        var must = new[] { SquareKind.Fountain, SquareKind.WallFountain, SquareKind.Kiosk, SquareKind.ClothStall, SquareKind.TreeBench, SquareKind.Tree, SquareKind.WallBench, SquareKind.Notices, SquareKind.GoodsBeside, SquareKind.Table };
        foreach (string kind in SquareKind.All)
            for (int seed = 1; seed < 5; seed++)
            {
                var piece = kit.make(Thing(kind, seed * 71, kind == SquareKind.Kiosk ? SquareLaying.KioskTrades[seed % 3] : SquareLaying.Trades[seed * 2 % 8]));
                if (piece == null)
                {
                    CollectionAssert.DoesNotContain(must, kind, city);
                    continue;
                }
                var mesh = KitMesh.Of(piece.recipe);
                Assert.Greater(mesh.Triangles, 0, $"{city}'s {kind}");
                Assert.Less(mesh.Triangles, 4500, $"{city}'s {kind}");
                foreach (var k in mesh.skins)
                {
                    Assert.AreNotEqual(CityLooks.Missing, k.look, $"{city}'s {kind} is not drawn");
                    foreach (var v in k.vertices) Assert.IsFalse(float.IsNaN(v.x + v.y + v.z), $"{city}'s {kind} in {k.look}");
                    foreach (var n in k.normals) Assert.IsFalse(float.IsNaN(n.x + n.y + n.z), $"{city}'s {kind} in {k.look}");
                }
            }
    }

    [Test]
    public void AThingStandsOnItsOwnPlaceAndItsFlameInItsLamp([ValueSource(nameof(Cities))] string city)
    {
        foreach (string kind in new[] { SquareKind.WallBench, SquareKind.ClothStall, SquareKind.Lamp, SquareKind.Trough })
        {
            var t = Thing(kind, 71, "bread");
            var piece = Kit(city).make(t);
            if (piece == null) continue;
            var at = KitMesh.Of(piece.recipe).skins.SelectMany(k => k.vertices).ToList();
            float x0 = at.Min(v => v.x), x1 = at.Max(v => v.x), z0 = at.Min(v => v.z), z1 = at.Max(v => v.z);
            Assert.Less(Mathf.Abs((x0 + x1) * 0.5f - t.on.wide * 0.5f), 0.45f, $"{city}'s {kind} across its place");
            Assert.Less(Mathf.Abs((z0 + z1) * 0.5f - t.on.deep * 0.5f), 0.75f, $"{city}'s {kind} along its place");
            foreach (var flame in piece.lamps) Assert.IsTrue(at.Any(v => (v - flame).magnitude < 0.45f), $"{city}'s flame hangs in the air at {flame}");
        }
    }

    static readonly string[] Sold = SquareLaying.Trades.Concat(SquareLaying.KioskTrades).Distinct().ToArray();

    [Test]
    public void EveryGoodRestsOnItsBoard([ValueSource(nameof(Cities))] string city)
    {
        var wrong = new SortedSet<string>();
        int asked = 0;
        foreach (string kind in new[] { SquareKind.ClothStall, SquareKind.Kiosk, SquareKind.Row, SquareKind.Hall, SquareKind.Table })
            foreach (string trade in Sold)
                for (int seed = 1; seed < 6; seed++)
                {
                    var piece = Kit(city).make(Thing(kind, seed * 37, trade));
                    if (piece == null) continue;
                    int before = asked;
                    foreach (var g in piece.goods) asked += Rested(piece.recipe, g, $"{kind}, {trade}", wrong);
                    if (kind is SquareKind.ClothStall or SquareKind.Kiosk) Assert.Greater(asked - before, 2, $"{city}'s {kind} of {trade} sells nothing");
                }
        Assert.Greater(asked, 100, "goods were found");
        Assert.IsEmpty(wrong, $"{city}: {string.Join("; ", wrong.Take(12))}");
    }

    static IEnumerable<List<Vector3>> Grown(GrownSkin skin, int from, int to)
    {
        var root = new Dictionary<int, int>();
        int Root(int v)
        {
            while (root.TryGetValue(v, out int up) && up != v) v = up;
            return v;
        }
        for (int t = from; t < to; t++)
        {
            int v = skin.triangles[t], first = skin.triangles[t - t % 3];
            if (!root.ContainsKey(v)) root[v] = v;
            root[Root(v)] = Root(first);
        }
        return root.Keys.ToList().GroupBy(Root).Select(g => g.Select(v => skin.vertices[v]).ToList());
    }

    const float BoardGap = 0.02f;

    static int Rested(KitRecipe r, SquareGoods g, string said, ISet<string> wrong)
    {
        List<Vector3> Solid(KitSolid s)
        {
            var m = new KitMesh { plainBones = true };
            m.Add(s, Vector3.zero, Quaternion.identity);
            return m.skins.SelectMany(k => k.vertices).ToList();
        }
        var goods = Enumerable.Range(g.solidsFrom, g.solidsTo - g.solidsFrom).Select(i => Solid(r.near[i])).Concat(Enumerable.Range(0, g.grownTo.Count).SelectMany(i => Grown(r.grown[i], g.GrownFrom(i), g.grownTo[i]))).Where(v => v.Count > 0).Select(v => (lo: v.Aggregate(Vector3.Min), hi: v.Aggregate(Vector3.Max))).ToList();
        var boards = Enumerable.Range(0, r.near.Count).Where(i => i < g.solidsFrom || i >= g.solidsTo).Select(i => Solid(r.near[i])).Select(v => (lo: v.Aggregate(Vector3.Min), hi: v.Aggregate(Vector3.Max))).ToList();
        bool Over((Vector3 lo, Vector3 hi) a, (Vector3 lo, Vector3 hi) b) => a.lo.x < b.hi.x + BoardGap && a.hi.x > b.lo.x - BoardGap && a.lo.z < b.hi.z + BoardGap && a.hi.z > b.lo.z - BoardGap;
        foreach (var one in goods)
        {
            bool onAnother = goods.Any(o => !o.Equals(one) && Over(one, o) && o.lo.y < one.lo.y && o.hi.y > one.lo.y - 0.01f);
            if (onAnother) continue;
            float least = boards.Where(b => Over(one, b)).Select(b => one.lo.y - b.hi.y).DefaultIfEmpty(9f).OrderBy(Mathf.Abs).First();
            if (Mathf.Abs(least) > 0.0101f) wrong.Add($"{said} hangs {least * 100f:0} cm over its board (at {g.board:0.00}; {one.lo} to {one.hi})");
        }
        return goods.Count;
    }

    [Test]
    public void WaterFallsDownIntoWater([ValueSource(nameof(Cities))] string city)
    {
        foreach (string kind in new[] { SquareKind.Fountain, SquareKind.WallFountain })
        {
            var piece = Kit(city).make(Thing(kind, 71, null));
            Assert.IsNotEmpty(piece.falls, kind);
            foreach (var f in piece.falls)
            {
                Assert.Less(f.foot.y, f.lip.y - 0.1f, kind);
                Assert.IsTrue(piece.falls.Any(o => (o.lip - f.foot).magnitude < 0.6f) || piece.pools.Any(p => Mathf.Abs(p.middle.y - f.foot.y) < 0.08f && Mathf.Abs(p.middle.x - f.foot.x) < p.wide * 0.5f + 0.05f && Mathf.Abs(p.middle.z - f.foot.z) < p.deep * 0.5f + 0.05f), $"{city}'s {kind}: a fall ends at {f.foot} in no water");
            }
            var water = new SquareWater();
            foreach (var p in piece.pools) water.Still(p, Vector3.zero, Quaternion.identity);
            foreach (var f in piece.falls) water.Falls(f, Vector3.zero, Quaternion.identity);
            foreach (var part in new[] { water.still, water.falling })
            {
                Assert.AreEqual(part.at.Count, part.uv.Count);
                Assert.AreEqual(part.at.Count, part.more.Count);
                Assert.AreEqual(part.at.Count, part.tint.Count);
                Assert.IsTrue(part.tris.TrueForAll(t => t >= 0 && t < part.at.Count));
            }
            for (int k = 0; k < water.still.tris.Count; k += 3)
            {
                Vector3 a = water.still.at[water.still.tris[k]], b = water.still.at[water.still.tris[k + 1]], c = water.still.at[water.still.tris[k + 2]];
                Assert.GreaterOrEqual(Vector3.Cross(b - a, c - a).y, -1e-6f, "still water is seen from above");
            }
        }
    }

    [Test]
    public void ThePlansOwnThingsGiveWayOnlyWithinASquare()
    {
        var known = new SquaresKnown();
        known.squares.Add(new SquareLaid(Site(SquareUse.Quiet, 10f, Ways[0], Kit("chalk"))));
        var middle = known.squares[0].site.at;
        Assert.IsTrue(known.Holds("stall", middle + Vector2.right * 8f));
        Assert.IsFalse(known.Holds("stall", middle + Vector2.right * 20f));
        Assert.IsFalse(known.Holds("bollard", middle), "a bollard stays");
        known.squares[0].things.Add(Thing(SquareKind.Kiosk, 5, "bread"));
        Assert.IsTrue(known.Holds("lamp post", Vector2.up * 1.5f), "a lamp post does not stand before a counter");
        Assert.IsFalse(known.Holds("lamp post", Vector2.up * 6f), "and stays elsewhere");
        Assert.IsFalse(known.Holds(CitySquares.Stone, middle), "the old stones stay");
    }

    static TalkTown Town(int homes)
    {
        var t = new TalkTown { seed = 3, place = 5, name = "Test", voice = "chalk", kind = SettlementKind.City, people = homes * 2, ground = new TownGround() };
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Market, zone = TalkZone.Market, name = "the market", at = new Vector2(40f, -12f) });
        var street = new TalkStreet { name = "Test Street", half = 3f };
        for (int k = -6; k <= 6; k++) street.points.Add(new Vector2(40f + k * 12f, 25f));
        t.streets.Add(street);
        for (int k = 0; k < homes; k++) t.homes.Add(new TalkHome { at = new Vector2(-20f + 6f * (k % 20), 32f + 9f * (k / 20)), door = new Vector2(-20f + 6f * (k % 20), 28f + 9f * (k / 20)), front = Vector2.down, dwellers = 2, street = "Test Street" });
        return t;
    }

    [Test]
    public void TheSquaresPeopleComeEachOnceAndTheCountersAreKeptAtNoon()
    {
        var town = Town(60);
        int before = new Folk(Town(60)).people.Count;
        var known = new SquaresKnown();
        known.squares.Add(SquareLaying.Lay(Site(SquareUse.Market, 30f, Ways[2], Kit("chalk"))));
        SquaresTold.To(town, known);
        var folk = new Folk(town);
        Assert.AreEqual(before, folk.people.Count, "nobody is added");
        var calls = folk.people.SelectMany(folk.CallsOf).ToList();
        Assert.AreEqual(calls.Count, calls.Distinct().Count(), "no call is answered twice");
        var crowd = new CityCrowd(folk);
        var noon = crowd.Everyone(2, 12.25f);
        int counters = known.squares[0].things.Count(t => t.kind == SquareKind.Kiosk || t.kind == SquareKind.ClothStall && !t.shut);
        var kept = calls.Where(c => c.keeps).ToList();
        Assert.AreEqual(counters + 1, kept.Count, "a keeper asked for each open counter, and one for the evening");
        foreach (var c in kept.Where(c => c.from < 12f)) Assert.IsTrue(noon.Exists(f => f.pose == CrowdPose.Keeping && (f.at - c.stand).magnitude < 0.01f), "and behind it at noon");
        Assert.GreaterOrEqual(noon.Count(f => f.pose == CrowdPose.Buying), 4, "buyers");
        Assert.IsTrue(noon.Any(f => f.pose == CrowdPose.Sitting && (f.at - known.squares[0].site.at).magnitude < 30f), "somebody sits");
    }

    [Test]
    public void AtSevenInTheEveningAFewAreStillAbout()
    {
        var town = Town(90);
        var known = new SquaresKnown();
        known.squares.Add(SquareLaying.Lay(Site(SquareUse.Market, 30f, Ways[2], Kit("chalk"), 4.5f)));
        SquaresTold.To(town, known);
        var folk = new Folk(town);
        var crowd = new CityCrowd(folk);
        foreach (float hour in new[] { 18.5f, 19f, 19.4f })
        {
            var about = crowd.Everyone(2, hour).Where(f => f.Shown && folk.CallsOf(f.who).Any(c => c.from <= hour && c.to > hour && (f.at - c.stand).magnitude < 0.01f)).ToList();
            Assert.GreaterOrEqual(about.Count(f => f.pose == CrowdPose.Sitting), 2, $"sitting at {hour}");
            var standing = about.Where(f => f.pose == CrowdPose.Standing).ToList();
            Assert.IsTrue(standing.Any(a => standing.Any(b => a.who != b.who && (a.at - b.at).magnitude < 1.2f && Vector2.Dot(a.heading, b.heading) < -0.9f)), $"two talking at {hour}");
        }
        var lamps = Enumerable.Range(0, 60).Sum(k => crowd.Everyone(2, 18f + k * 0.05f).Count(f => f.pose == CrowdPose.Carrying && f.thing == TownCalls.CarriedLamp));
        Assert.Greater(lamps, 0, "somebody goes home with a lamp");
        Assert.AreEqual(0, crowd.Everyone(2, 14.2f).Count(f => f.thing == TownCalls.CarriedLamp), "and nobody by day");
    }

    [Test]
    public void ASmallSquaresThingsAreDrawnInToItsStone()
    {
        foreach (float radius in new[] { 10f, 12f, 16f })
        {
            var l = SquareLaying.Lay(Site(SquareUse.Crossing, radius, Ways[1], Kit("chalk")));
            int near = l.things.Count(t => (t.kind is SquareKind.WallBench or SquareKind.HandCart or SquareKind.ClothStall or SquareKind.Table or SquareKind.Kiosk) && t.on.Off(l.site.at) < radius * 0.5f);
            Assert.GreaterOrEqual(near, 3, $"{radius} m: {string.Join(", ", l.things.Select(t => $"{t.kind} {t.on.Off(l.site.at):0.0}"))}");
        }
    }

    [Test]
    public void ACitysPeopleWearUndyedWoolAndAFewMutedDyes([Values("cap", "cone", "giant", "rookery", "salt", "stilt", "hulks")] string city)
    {
        var people = CityCloths.Of(KitBuildings.City(city).dyes, KitBuildings.PeopleFor(false));
        Assert.AreEqual(6, people.clothes.Count);
        Assert.AreEqual(3, people.everyday, "three undyed for most");
        foreach (var cloth in people.clothes)
        {
            var c = cloth.dyed.Value;
            Assert.Less(Mathf.Max(c.r, Mathf.Max(c.g, c.b)) - Mathf.Min(c.r, Mathf.Min(c.g, c.b)), 0.37f, "muted");
        }
        Assert.AreEqual(6, people.clothes.Select(c => c.dyed.Value).Distinct().Count());
    }

    [Test]
    public void InTheEveningEveryOtherShopIsLitAndTheHousesBetweenHaveTheirLightUpstairs()
    {
        int up = 0, upLit = 0, all = 0;
        for (int seed = 1; seed <= 200; seed++)
        {
            var windows = Kit("chalk").make(Thing(SquareKind.Row, seed, "walk")).recipe.windows;
            bool Upstairs(int k) => windows[k].at.y > 2.7f;
            Assert.IsNotEmpty(windows, "no house is all dark");
            if (seed % 2 == 0) Assert.IsFalse(Upstairs(0), "the shop's, lit for certain");
            else Assert.IsTrue(Enumerable.Range(1, windows.Count - 1).All(Upstairs), "its shop is dark");
            for (int k = 0; k < windows.Count; k++)
                if (Upstairs(k)) (up, upLit) = (up + 1, upLit + (CityWindows.Pane(seed * 31, all + k * 24, k == 0, 0f).r > 0f ? 1 : 0));
            all += windows.Count * 24;
        }
        Assert.That(upLit / (float)up, Is.InRange(0.3f, 0.7f), "upstairs");
    }

    [Test]
    public void AFlameKeepsItsColour()
    {
        foreach (var night in new[] { CityNights.OwnOf("chalk"), CityNights.Warm })
            foreach (float up in new[] { 0f, 0.5f, 1f })
            {
                var c = PostFlame.At(night.flame, up) * (PostFlame.Bright * 2f);
                Assert.Less(c.r, 1f, "both its faces together are no brighter than the screen");
                Assert.Less(c.b, c.r * 0.45f, "and never white");
            }
        Assert.AreEqual(CityNights.HomeLamp, CityNights.OwnOf("chalk").light, "home's own lamp light");
        string shader = System.IO.File.ReadAllText(System.IO.Path.Combine(TestContext.CurrentContext.TestDirectory.Substring(0, TestContext.CurrentContext.TestDirectory.IndexOf("core", StringComparison.Ordinal)), "unity/Assets/Boat/Scripts/City/Game/Shaders/CityWindows.shader"));
        StringAssert.Contains($"_Bright (\"Brightness\", Float) = {PostFlame.PaneBright.ToString(System.Globalization.CultureInfo.InvariantCulture)}", shader, "the bench burns a pane as the game does");
    }

    [Test]
    public void RingsLieWhereWaterFallsAndNowhereElse()
    {
        var piece = Kit("chalk").make(Thing(SquareKind.Fountain, 71, null));
        var water = new SquareWater();
        foreach (var p in piece.pools) water.Still(p, Vector3.zero, Quaternion.identity);
        Assert.IsTrue(water.still.more.TrueForAll(m => m.y == 0f), "still where nothing falls");
        foreach (var f in piece.falls) water.Falls(f, Vector3.zero, Quaternion.identity);
        for (int k = 0; k < water.still.at.Count; k++)
            if (water.still.more[k].y > 0.5f) Assert.IsTrue(piece.falls.Any(f => (f.foot - water.still.at[k]).magnitude < SquareWater.RingsWithin + 0.05f));
        Assert.AreEqual(piece.falls.Count, Enumerable.Range(0, water.still.at.Count).Count(k => water.still.more[k].y > 0.5f && water.still.uv[k] == Vector2.zero));
    }

    [Test]
    public void ATownNothingIsAskedOfLivesAsItDid()
    {
        var folk = new Folk(Town(30));
        Assert.AreEqual(0, folk.Answered);
        Assert.IsTrue(folk.people.TrueForAll(p => folk.CallsOf(p).Count == 0));
    }

    sealed class Asked
    {
        readonly byte[] sums = new byte[1 << 20];

        public float Ground(Vector2 at) => sums[0] + 3f;
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    static (SquaresLaid laid, WeakReference asked) LaidOn(CityPlan plan)
    {
        var asked = new Asked();
        return (SquaresLaid.Lay(plan, new CityBlocks(), asked.Ground), new WeakReference(asked));
    }

    [Test]
    public void ALaidSquareLetsGoOfWhatItAskedTheGroundOf()
    {
        var plan = new CityPlan { theme = CityThemes.Find("chalk"), market = new Vector2(40f, -12f), marketRadius = 30f, quay = new Vector2(0f, 300f) };
        plan.areas.Add(new CityArea { kind = "market", at = plan.market, radius = 30f });
        var (laid, asked) = LaidOn(plan);
        Assert.Greater(laid.squares.Single().laid.things.Count, 0);
        for (int k = 0; k < 3; k++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        Assert.IsFalse(asked.IsAlive, "the squares, kept as long as their city stands, keep all of the city's sums with them");
        GC.KeepAlive(laid);
    }
}
