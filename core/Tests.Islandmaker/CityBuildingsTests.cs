// The great cities' buildings and furniture as building kit recipes (C31): every recipe uses only kit parts and its own city's looks or the kit's shared ones, every look is coloured by its own biome entry and no two looks share one, every part lies within its plot and above the ground, a door on the street side, an open building's inside walked from its door to every seat, bed and most of its floor, a street of houses no two alike and the same seed the same street, and the city's cost reckoned.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityBuildingsTests
{
    const float Slack = 0.02f, Cell = 0.25f, Head = 1.9f, Feet = 0.3f, FloorWalked = 0.6f;

    static IEnumerable<(KitCity city, KitRecipe recipe)> Buildings()
    {
        foreach (var c in KitBuildings.All)
            foreach (var t in c.types)
                foreach (int seed in new[] { 1, 2, 3 })
                    yield return (c, KitBuildings.Make(c, t, seed));
    }

    static IEnumerable<(KitCity city, KitRecipe recipe)> Pieces()
    {
        foreach (var c in KitBuildings.All)
            foreach (var f in c.furniture)
                yield return (c, KitBuildings.Furniture(c.id, f.name));
    }

    [Test]
    public void NineCitiesEachWithFiveOrMoreBuildingTypesAndSixOrMorePiecesOfFurniture()
    {
        Assert.AreEqual(9, KitBuildings.All.Length);
        Assert.AreEqual(9, KitBuildings.All.Select(c => c.id).Distinct().Count());
        foreach (var c in KitBuildings.All)
        {
            Assert.That(c.types.Length, Is.GreaterThanOrEqualTo(5), c.id);
            Assert.That(c.furniture.Length, Is.GreaterThanOrEqualTo(6), c.id);
            foreach (var role in new[] { BuildingRole.House, BuildingRole.Great, BuildingRole.Market, BuildingRole.Shop })
                Assert.IsTrue(c.types.Any(t => t.role == role), $"{c.id} has a {role}");
            Assert.IsTrue(c.types.Count(t => t.open) >= 3, $"{c.id}: the great building, the market and a shop are open");
            Assert.IsTrue(c.furniture.Any(f => f.name == "sign"), $"{c.id} has a sign");
            Assert.IsTrue(c.furniture.Any(f => KitBuildings.Furniture(c.id, f.name).rests.Any(r => !r.lying)), $"{c.id} has a seat");
            Assert.IsTrue(c.furniture.Any(f => KitBuildings.Furniture(c.id, f.name).rests.Any(r => r.lying)), $"{c.id} has a bed");
            Assert.IsFalse(string.IsNullOrEmpty(c.lettering), c.id);
        }
    }

    [Test]
    public void ACityIsFoundByItsNameItsBiomeOrItsSiteAndATypeByItsNameOrRole()
    {
        Assert.AreEqual("chalk", KitBuildings.City("downs").id);
        Assert.AreEqual("stilt", KitBuildings.City("stiltcity").id);
        Assert.AreEqual("rookery", KitBuildings.City("rookerycity").id);
        Assert.AreEqual("cap", KitBuildings.City("Cap").id);
        foreach (var c in KitBuildings.All)
        {
            Assert.AreEqual(BuildingRole.House, c.Type("house").role, c.id);
            Assert.AreEqual(BuildingRole.Great, c.Type("great building").role, c.id);
            Assert.AreEqual(BuildingRole.Market, c.Type("market").role, c.id);
        }
        var r = KitBuildings.Make("chalk", "house", 8f, 14f, 9);
        Assert.AreEqual(8f, r.frontage);
        Assert.AreEqual(14f, r.depth);
        Assert.IsNull(KitBuildings.Make("chalk", "no such thing", 8f, 14f, 9));
    }

    [Test]
    public void EveryRecipeUsesOnlyKitPartsAndItsOwnCitysLooks()
    {
        var kinds = System.Enum.GetValues(typeof(KitPart)).Cast<KitPart>().ToHashSet();
        foreach (var (c, r) in Buildings().Concat(Pieces()))
        {
            Assert.Greater(r.Parts, 0, $"{c.id} {r.type}");
            foreach (var s in r.All)
            {
                Assert.That(s.part, Is.InRange(0, r.Parts - 1), $"{c.id} {r.type}: a shape outside any part");
                Assert.IsTrue(kinds.Contains(r.parts[s.part]), $"{c.id} {r.type}");
                Assert.IsTrue(CityLooks.Known(s.look), $"{c.id} {r.type}: look {s.look}");
                Assert.IsTrue(CityLooks.IsShared(s.look) || CityLooks.Of(s.look).city == c.id, $"{c.id} {r.type} uses {s.look}, another city's");
            }
            foreach (var s in r.block)
                Assert.IsTrue(CityLooks.IsShared(s.look) || CityLooks.Of(s.look)?.city == c.id, $"{c.id} {r.type}'s block: {s.look}");
        }
    }

    [Test]
    public void EveryLookIsTheLibrarysInItsKindOrUnderItsCitysLayerLandingOnItsEntryToTheBit()
    {
        static int Bits(float f) => System.BitConverter.SingleToInt32Bits(f);
        foreach (var l in CityLooks.All)
        {
            var entry = CityLookSources.ColourOf(l.biome, l.source, l.entry);
            var c = l.Colour;
            Assert.AreEqual((Bits(entry.r), Bits(entry.g), Bits(entry.b), Bits(1f)), (Bits(c.r), Bits(c.g), Bits(c.b), Bits(c.a)), $"{l.id}: {entry} against {c}");
            Assert.AreEqual(KitPalette.SwatchOf(l.Painted, l.kind).Under(l.layer).colour, c, l.id + " is the library's look under its layer");
            if (l.kind != null) Assert.AreEqual(KitPalette.RecipeOf(l.Painted).substance, l.kind.family, l.id);
        }
        foreach (var id in new[] { "chalk.flint", "chalk.chalk", "chalk.sarsen", "chalk.oak", "chalk.wool" })
            Assert.IsTrue(CityLooks.Of(id).kind != null && CityLooks.Of(id).layer.ratio.IsSame, id + " is its kind, with no layer of the city's");
        var was = new (string id, float r, float g, float b, string paint)[]
        {
            (CityLooks.Opening, 0.09f, 0.08f, 0.08f, "Opening"), (CityLooks.Rope, 0.62f, 0.5f, 0.33f, "Rope"), (CityLooks.Cloth, 0.86f, 0.83f, 0.74f, "Cloth"),
            (CityLooks.SailLook, 0.88f, 0.84f, 0.72f, "Sail"), (CityLooks.WornPlank, 0.6f, 0.55f, 0.46f, "WornPlank"), (CityLooks.Tarred, 0.3f, 0.18f, 0.13f, "Tarred"),
            (CityLooks.FreshPlank, 0.74f, 0.6f, 0.42f, "FreshPlank"), (CityLooks.Stone, 0.62f, 0.6f, 0.56f, "Stone"),
        };
        foreach (var w in was) Assert.IsTrue(CityLooks.IsShared(w.id), w.id + " is still shared");
        foreach (var w in was)
        {
            var c = KitMesh.ColourOf(w.id);
            Assert.AreEqual((Bits(w.r), Bits(w.g), Bits(w.b), Bits(1f)), (Bits(c.r), Bits(c.g), Bits(c.b), Bits(c.a)), w.id + ", the city's colour before M04");
            Assert.AreEqual(w.paint, KitMesh.PaintOf(w.id), w.id);
        }
    }

    [Test]
    public void EveryLookIsColouredByItsOwnBiomeEntryAndNoEntryGivesTwoLooks()
    {
        var entries = new HashSet<string>();
        foreach (var l in CityLooks.All)
        {
            Assert.IsTrue(CityLookSources.Has(l.biome, l.source, l.entry), $"{l.id}: {l.source} {l.entry} in {l.biome}");
            Assert.IsTrue(entries.Add(l.biome + "/" + l.source + "/" + l.entry), $"{l.id}: {l.entry} gives two looks");
            Assert.AreEqual(KitBuildings.City(l.city).biome, l.biome, l.id);
            Assert.IsTrue(System.Enum.TryParse<KitLook>(l.paint, out _), $"{l.id} is painted as {l.paint}, not a kit look");
            var c = l.Colour;
            Assert.AreEqual(1f, c.a, l.id);
            Assert.AreEqual(CityLookSources.ColourOf(l.biome, l.source, l.entry), c, l.id);
        }
        Assert.AreEqual(CityLooks.All.Length, CityLooks.All.Select(l => l.id).Distinct().Count());
        Assert.AreEqual(new Color(0.25f, 0.24f, 0.26f, 1f), CityLooks.Of("chalk.flint").Colour);
        Assert.AreEqual(new Color(0.14f, 0.13f, 0.12f, 1f), CityLooks.Of("bone.baleen").Colour);
    }

    [Test]
    public void EveryLookIsUsedBySomeRecipeOfItsCity()
    {
        foreach (var c in KitBuildings.All)
        {
            var used = new HashSet<string>();
            foreach (var t in c.types) used.UnionWith(KitBuildings.Make(c, t, 1).Looks);
            foreach (var f in c.furniture) used.UnionWith(KitBuildings.Furniture(c.id, f.name).Looks);
            if (c.id == StiltQuarterKit.Id) foreach (var b in TestGroundVillages.Plan(StiltQuarter.Key).buildings) used.UnionWith(SettlementKinds.Make(b).Looks);
            if (c.id == SaltParts.Id)
            {
                var salt = TestGroundVillages.Plan(SaltQuarter.Key);
                foreach (var r in salt.buildings.Select(b => SettlementKinds.Make(b))) used.UnionWith(r.Looks.Concat(r.grown.Select(g => g.look)));
                foreach (var (recipe, _, _) in salt.pieces) used.UnionWith(recipe.Looks.Concat(recipe.grown.Select(g => g.look)));
            }
            foreach (var l in CityLooks.For(c.id)) Assert.IsTrue(used.Contains(l.id), $"{l.id} is never used");
        }
    }

    static bool Within(KitRecipe r, KitSolid s, out string what)
    {
        s.Bounds(out var lo, out var hi);
        what = $"{r.city} {r.type} {r.frontage:0.0}x{r.depth:0.0} {(s.part >= 0 ? r.parts[s.part].ToString() : "block")} {s.look} at {s.at}: {lo} to {hi}";
        return lo.y >= -Slack && lo.x >= -Slack && lo.z >= -Slack && hi.x <= r.frontage + Slack && hi.z <= r.depth + Slack;
    }

    static void None(List<string> faults) => Assert.IsEmpty(faults, string.Join(System.Environment.NewLine, faults.Take(30)) + $" ({faults.Count} in all)");

    [Test]
    public void EveryPartLiesWithinItsPlotAndAboveTheGround()
    {
        var faults = new List<string>();
        foreach (var (c, r) in Buildings().Concat(Pieces()))
            foreach (var s in r.All.Concat(r.block))
                if (!Within(r, s, out var what)) faults.Add(what);
        None(faults);
    }

    [Test]
    public void EveryRecipeFitsOtherPlotsOfItsKind()
    {
        var faults = new List<string>();
        foreach (var c in KitBuildings.All)
            foreach (var t in c.types)
                foreach (float grow in new[] { 1.15f, 1.4f })
                {
                    var r = KitBuildings.Make(c.id, t.name, t.frontage * grow, t.depth * grow, 4);
                    foreach (var s in r.All)
                        if (!Within(r, s, out var what)) faults.Add(what);
                }
        None(faults);
    }

    [Test]
    public void EveryBuildingHasADoorOnTheStreetSide()
    {
        var faults = new List<string>();
        foreach (var (c, r) in Buildings())
        {
            if (r.role == BuildingRole.Street) continue;
            if (r.doors.Count == 0) faults.Add($"{c.id} {r.type} has no door");
            foreach (var d in r.doors)
            {
                if (d.at.z >= r.depth * 0.4f) faults.Add($"{c.id} {r.type}: its door at {d.at} is not on the street side");
                if (d.at.x < 0f || d.at.x > r.frontage || d.wide < 0.8f || d.high < 1f) faults.Add($"{c.id} {r.type}: its door {d.at} {d.wide} x {d.high}");
                if (Blocked(r, d.at + new Vector3(0f, 0f, 0.05f), d.at.y, Mathf.Min(Head, d.high - 0.05f))) faults.Add($"{c.id} {r.type}: something stands in its door at {d.at}: {Blocker(r, d.at + new Vector3(0f, 0f, 0.05f), d.at.y)}");
            }
        }
        None(faults);
    }

    static string Blocker(KitRecipe r, Vector3 p, float floor)
    {
        foreach (var s in r.All)
        {
            if (s.look == CityLooks.Opening) continue;
            s.Bounds(out var lo, out var hi);
            if (hi.y < floor + Feet || lo.y > floor + Head) continue;
            if (p.x > lo.x && p.x < hi.x && p.z > lo.z && p.z < hi.z) return $"{r.parts[s.part]} {s.look} {lo} {hi}";
        }
        return "";
    }

    static bool Blocked(KitRecipe r, Vector3 p, float floor, float head = Head)
    {
        foreach (var (lo, hi) in Standing(r, floor, head))
            if (p.x > lo.x && p.x < hi.x && p.z > lo.z && p.z < hi.z) return true;
        return false;
    }

    static List<(Vector3, Vector3)> Standing(KitRecipe r, float floor, float head = Head)
    {
        var list = new List<(Vector3, Vector3)>();
        foreach (var s in r.All)
        {
            if (s.look == CityLooks.Opening) continue;
            s.Bounds(out var lo, out var hi);
            if (hi.y < floor + Feet || lo.y > floor + head) continue;
            if (s.shape == SolidShape.Box && Mathf.Abs(s.turn.w) < 0.9999f) list.AddRange(Slices(s, floor + Feet, floor + head));
            else list.Add((lo, hi));
        }
        return list;
    }

    static IEnumerable<(Vector3, Vector3)> Slices(KitSolid s, float y0, float y1)
    {
        var back = new Quaternion(-s.turn.x, -s.turn.y, -s.turn.z, s.turn.w);
        s.Bounds(out var lo, out var hi);
        const float step = 0.125f;
        for (float x = Mathf.Floor(lo.x / step) * step; x <= hi.x; x += step)
            for (float z = Mathf.Floor(lo.z / step) * step; z <= hi.z; z += step)
                for (float y = y0; y <= y1; y += 0.1f)
                {
                    var l = back * (new Vector3(x + step * 0.5f, y, z + step * 0.5f) - s.at);
                    if (Mathf.Abs(l.x) <= s.size.x * 0.5f && Mathf.Abs(l.y) <= s.size.y * 0.5f && Mathf.Abs(l.z) <= s.size.z * 0.5f)
                    {
                        yield return (new Vector3(x, y, z), new Vector3(x + step, y + 0.1f, z + step));
                        break;
                    }
                }
    }

    [Test]
    public void AnOpenBuildingsInsideIsWalkedFromItsDoorToEverySeatAndBedAndMostOfItsFloor()
    {
        var faults = new List<string>();
        foreach (var (c, r) in Buildings())
        {
            if (!r.open) continue;
            if (r.inside.Count == 0) faults.Add($"{c.id} {r.type} has no inside");
            var door = r.doors[0];
            float floor = door.at.y;
            int nx = Mathf.CeilToInt(r.frontage / Cell), nz = Mathf.CeilToInt(r.depth / Cell);
            var free = new bool[nx, nz];
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                    free[i, j] = true;
            foreach (var (lo, hi) in Standing(r, floor))
                for (int i = Mathf.Max(0, Mathf.FloorToInt(lo.x / Cell - 0.5f)); i < nx && (i + 0.5f) * Cell < hi.x; i++)
                    for (int j = Mathf.Max(0, Mathf.FloorToInt(lo.z / Cell - 0.5f)); j < nz && (j + 0.5f) * Cell < hi.z; j++)
                        if ((i + 0.5f) * Cell > lo.x && (j + 0.5f) * Cell > lo.z) free[i, j] = false;
            var seen = new bool[nx, nz];
            var queue = new Queue<(int, int)>();
            int si = Mathf.Clamp(Mathf.FloorToInt(door.at.x / Cell), 0, nx - 1), sj = Mathf.Clamp(Mathf.FloorToInt(door.at.z / Cell), 0, nz - 1);
            if (!free[si, sj]) faults.Add($"{c.id} {r.type}: its door's cell is blocked");
            seen[si, sj] = true;
            queue.Enqueue((si, sj));
            int steps = 0;
            while (queue.Count > 0 && steps++ < nx * nz)
            {
                var (i, j) = queue.Dequeue();
                foreach (var (di, dj) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    int a = i + di, b = j + dj;
                    if (a < 0 || b < 0 || a >= nx || b >= nz || seen[a, b] || !free[a, b]) continue;
                    seen[a, b] = true;
                    queue.Enqueue((a, b));
                }
            }
            r.Footprint(out var flo, out var fhi);
            int inside = 0, reached = 0;
            foreach (var s in r.inside)
            {
                if (s.part < 0 || r.parts[s.part] != KitPart.Floor) continue;
                s.Bounds(out var lo, out var hi);
                if (hi.y > floor + Feet) continue;
                for (int i = Mathf.CeilToInt(lo.x / Cell); i < Mathf.FloorToInt(hi.x / Cell); i++)
                    for (int j = Mathf.CeilToInt(lo.z / Cell); j < Mathf.FloorToInt(hi.z / Cell); j++)
                    {
                        if (i < 0 || j < 0 || i >= nx || j >= nz || !free[i, j]) continue;
                        inside++;
                        if (seen[i, j]) reached++;
                    }
            }
            if (inside > 0 && reached < inside * FloorWalked) faults.Add($"{c.id} {r.type}: {reached} of {inside} free floor cells reached from the door");
            foreach (var rest in r.rests)
            {
                var front = rest.at + rest.Way * 0.45f;
                if (rest.lying) front = rest.at + Quaternion.Euler(0f, 90f, 0f) * rest.Way * 0.75f;
                bool near = false;
                for (int i = Mathf.FloorToInt(front.x / Cell) - 2; i <= Mathf.FloorToInt(front.x / Cell) + 2 && !near; i++)
                    for (int j = Mathf.FloorToInt(front.z / Cell) - 2; j <= Mathf.FloorToInt(front.z / Cell) + 2 && !near; j++)
                        near = i >= 0 && j >= 0 && i < nx && j < nz && seen[i, j];
                if (!near) faults.Add($"{c.id} {r.type}: the {rest.piece} at {rest.at} is not reached from the door");
            }
        }
        None(faults);
    }

    [Test]
    public void EverySeatAndBedSaysWhereOneSitsOrLiesAndWhichWayOneFaces()
    {
        foreach (var (c, r) in Pieces())
            foreach (var rest in r.rests)
            {
                Assert.That(rest.at.y, Is.InRange(KitRest.Lowest(rest.pose), KitRest.Highest(rest.pose)), $"{c.id} {r.type}, {rest.pose}");
                Assert.AreEqual(rest.pose == RestPose.Lying, rest.lying, $"{c.id} {r.type}");
                Assert.That(rest.at.x, Is.InRange(0f, r.frontage), $"{c.id} {r.type}");
                Assert.That(rest.at.z, Is.InRange(0f, r.depth), $"{c.id} {r.type}");
                Assert.GreaterOrEqual(rest.takes, 1);
                Assert.AreEqual(1f, rest.Way.magnitude, 1e-3f);
            }
    }

    [Test]
    public void EveryCityHasEachCommonPieceOfFurnitureAndItsSeatsAndBedsSayHowOneRests()
    {
        foreach (var c in KitBuildings.All)
        {
            foreach (var kind in new[] { FurnitureKind.Seat, FurnitureKind.Bed, FurnitureKind.Table, FurnitureKind.Store, FurnitureKind.Lamp, FurnitureKind.Hearth, FurnitureKind.MarketStall, FurnitureKind.Sign })
                Assert.IsTrue(c.furniture.Any(f => f.Kind == kind), $"{c.id} has a {kind}");
            foreach (var f in c.furniture.Where(f => f.Kind == FurnitureKind.Seat || f.Kind == FurnitureKind.Bed))
            {
                var r = KitBuildings.Furniture(c.id, f.name);
                Assert.IsNotEmpty(r.rests, $"{c.id} {f.name}");
                Assert.IsTrue(r.rests.All(x => x.lying == (f.Kind == FurnitureKind.Bed)), $"{c.id} {f.name}");
            }
        }
    }

    [Test]
    public void EveryCityHasThreePiecesOfAKindNoOtherCityHasEachSayingWhereItStandsAndWhatAHandDoesAtIt()
    {
        foreach (var c in KitBuildings.All)
        {
            var own = KitFurnitureFade.Own(c).Where(f => f.stands.Length > 0 && f.use.Length > 0).ToList();
            Assert.That(own.Count, Is.GreaterThanOrEqualTo(3), $"{c.id}: {string.Join(", ", own.Select(f => f.name))}");
            foreach (var f in own)
                foreach (var other in KitBuildings.All.Where(o => o != c))
                    Assert.IsFalse(other.furniture.Any(o => o.Kind == f.Kind), $"{c.id} {f.name} has a match in {other.id}");
        }
    }

    [Test]
    public void TheLikenessOfShapesIgnoresLooksAndTurnsAndTellsShapesApart()
    {
        var bed = KitBuildings.Furniture("chalk", "box bed");
        Assert.AreEqual(1f, KitLikeness.Between(bed, bed), 1e-4f);
        Assert.AreEqual(1f, KitLikeness.Between(bed, bed.Restyled(_ => CityLooks.Stone)), 1e-4f);
        var turned = new KitRecipe("chalk", "turned", BuildingRole.Furniture, false, bed.depth, bed.frontage, 0);
        turned.Place(bed, bed.depth * 0.5f, bed.frontage * 0.5f, 90f, 0f);
        Assert.That(KitLikeness.Between(bed, turned), Is.GreaterThan(0.95f));
        Assert.That(KitLikeness.Between(bed, KitBuildings.Furniture("hulks", "rope coil")), Is.LessThan(0.4f));
    }

    [Test]
    public void NoTwoCitiesPiecesOfTheSameKindAreAlikeInShape()
    {
        var faults = new List<string>();
        var all = KitBuildings.All.SelectMany(c => c.furniture.Where(f => f.Common).Select(f => (c, f, s: KitLikeness.Of(KitBuildings.Furniture(c.id, f.name))))).ToList();
        float most = 0f;
        for (int i = 0; i < all.Count; i++)
            for (int j = i + 1; j < all.Count; j++)
            {
                if (all[i].c == all[j].c || all[i].f.Kind != all[j].f.Kind) continue;
                float l = KitLikeness.Between(all[i].s, all[j].s);
                most = Mathf.Max(most, l);
                if (l >= KitLikeness.Bound) faults.Add($"{all[i].c.id} {all[i].f.name} and {all[j].c.id} {all[j].f.name}: {l:0.00}");
            }
        TestContext.Out?.WriteLine($"the likeliest two pieces of a kind: {most:0.00} (bound {KitLikeness.Bound:0.00})");
        None(faults);
    }

    [Test]
    public void TownsTakeTheirCitysFurnitureByTheFadingRuleInTheirOwnLooks()
    {
        foreach (var c in KitBuildings.All)
        {
            CollectionAssert.AreEquivalent(c.furniture, KitFurnitureFade.Takes(c, 0.2f, false, 1), c.id);
            CollectionAssert.AreEquivalent(c.furniture.Where(f => f.Common), KitFurnitureFade.Takes(c, 0.5f, false, 1), c.id);
            var own = KitFurnitureFade.Own(c);
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 40; seed++)
            {
                var edge = KitFurnitureFade.Takes(c, 0.9f, false, seed);
                Assert.AreEqual(1, edge.Count, c.id);
                Assert.IsTrue(own.Contains(edge[0]), $"{c.id}: {edge[0].name}");
                Assert.AreEqual(edge[0], KitFurnitureFade.Takes(c, 0.9f, false, seed)[0]);
                Assert.AreEqual(edge[0], KitFurnitureFade.Takes(c, 0.2f, true, seed)[0], "between two cities a town takes a curiosity only");
                seen.Add(edge[0].name);
            }
            Assert.Greater(seen.Count, 1, $"{c.id}: the edge's towns borrow different pieces");
            Assert.IsEmpty(KitFurnitureFade.Takes(c, 1.2f, false, 1), c.id);
            var paints = new Dictionary<string, string>();
            foreach (var l in CityLooks.For(c.id)) paints[l.paint] = "town." + l.paint;
            foreach (var f in c.furniture)
            {
                var piece = KitBuildings.Furniture(c.id, f.name);
                var town = KitFurnitureFade.InOwnLooks(piece, paints);
                Assert.IsFalse(town.Looks.Any(l => CityLooks.Of(l)?.city == c.id), $"{c.id} {f.name} keeps a look of the city's");
                CollectionAssert.AreEqual(piece.All.Select(s => s.at), town.All.Select(s => s.at), $"{c.id} {f.name}");
                Assert.AreEqual(1f, KitLikeness.Between(piece, town), 1e-4f);
            }
        }
    }

    [Test]
    public void AStreetsHousesAreNeverTwoAlikeAndTheSameSeedGivesTheSameStreet()
    {
        foreach (var c in KitBuildings.All)
        {
            var house = c.types.First(t => t.role == BuildingRole.House);
            var plots = Enumerable.Range(0, KitVariant.Count).Select(_ => new Vector2(house.frontage, house.depth)).ToList();
            foreach (int seed in new[] { 1, 7, 123 })
            {
                var a = KitBuildings.Street(c.id, house.name, plots, seed);
                var b = KitBuildings.Street(c.id, house.name, plots, seed);
                Assert.AreEqual(a.Count, a.Select(r => r.variant.Index).Distinct().Count(), $"{c.id} seed {seed}");
                for (int i = 0; i < a.Count; i++)
                {
                    Assert.AreEqual(a[i].Signature, b[i].Signature);
                    Assert.AreEqual(a[i].NearTriangles, b[i].NearTriangles);
                    CollectionAssert.AreEqual(a[i].near.Select(s => s.at), b[i].near.Select(s => s.at), $"{c.id} house {i}");
                }
                int alike = 0;
                for (int i = 1; i < a.Count; i++)
                    if (Shape(a[i]) == Shape(a[i - 1])) alike++;
                Assert.AreEqual(0, alike, $"{c.id}: neighbours drawn the same");
            }
            Assert.AreNotEqual(string.Join(",", KitBuildings.Variants(1, 12)), string.Join(",", KitBuildings.Variants(2, 12)), c.id);
        }
    }

    static string Shape(KitRecipe r) => string.Join(";", r.near.Select(s => $"{s.look}{s.at.x:0.00},{s.at.y:0.00},{s.at.z:0.00}")) + r.variant.age;

    [Test]
    public void ShopsHangAThingAndANameBoard()
    {
        foreach (var c in KitBuildings.All)
            foreach (var t in c.types.Where(t => t.role == BuildingRole.Shop))
            {
                var r = KitBuildings.Make(c, t, 1);
                Assert.IsFalse(string.IsNullOrEmpty(r.sign), $"{c.id} {t.name} hangs nothing");
            }
    }

    [Test]
    public void TheHulksAreTheBoatsOwnHulls()
    {
        foreach (var (lines, design) in new[] { (HulkKit.Ship, BoatDesign.Ship), (HulkKit.Longship, BoatDesign.Longship), (HulkKit.MotorCanoe, BoatDesign.MotorCanoe) })
        {
            Assert.AreEqual(design.length, lines.length, 1e-3f, lines.name);
            Assert.AreEqual(design.beam, lines.beam, 1e-3f, lines.name);
            Assert.AreEqual(design.depth, lines.depth, 1e-3f, lines.name);
            Assert.AreEqual(design.sheer, lines.sheer, 1e-3f, lines.name);
            for (int i = 0; i < KitHullLines.Stations; i++)
            {
                float z = lines.Z(i);
                Assert.AreEqual(HullPlan.HalfWidth(design, z), lines.HalfWidth(i), 0.01f, $"{lines.name} station {i}");
                Assert.AreEqual(HullPlan.TopAt(design, z) - HullPlan.BottomAt(design, z), lines.height[i], 0.01f, $"{lines.name} station {i}");
            }
        }
    }

    [Test]
    public void AHulkRidesAsOneBodyASpanIsHingedAtOneEndAndAPileStandsFixed()
    {
        var c = KitBuildings.City("hulks");
        Assert.AreEqual("hulks", KitBuildings.City("shipgraveyard").id);
        foreach (var t in c.types)
        {
            var r = KitBuildings.Make(c, t, 1);
            bool span = t.name == "boardwalk" || t.name == "gangway";
            Assert.AreEqual(span, r.hinge != null, t.name);
            if (span)
            {
                Assert.IsFalse(r.Rides, t.name);
                Assert.Greater(Vector3.Distance(r.hinge.at, r.hinge.restsOn), 1f, t.name);
            }
            else if (t.name == "mooring pile" || t.name == "half-sunk hull" || t.name == "small hull" || t.name == "fish landing" || t.name == "drowned bell") Assert.IsFalse(r.Rides, t.name);
            else
            {
                Assert.IsTrue(r.Rides, t.name);
                r.Footprint(out var lo, out var hi);
                if (t.name != "lantern mast") Assert.That(r.waterline, Is.InRange(lo.y, hi.y), t.name);
            }
        }
        foreach (var other in KitBuildings.All.Where(k => k.id != "hulks"))
            foreach (var t in other.types) Assert.IsFalse(KitBuildings.Make(other, t, 1).Rides, $"{other.id} {t.name}");
    }

    [Test]
    public void TheKitsThatchCostsWhatItsShapeHas()
    {
        Assert.That(ThatchShape.Build(4, 1).Tris, Is.InRange(KitCost.ThatchFourSided * 0.7f, KitCost.ThatchFourSided * 1.3f));
        Assert.That(ThatchShape.Build(12, 1).Tris, Is.InRange(KitCost.ThatchRound * 0.7f, KitCost.ThatchRound * 1.3f));
    }

    [Test]
    public void AWholeCityIsReckonedForEveryCity()
    {
        foreach (var c in KitBuildings.All)
        {
            var k = KitCityCost.For(c);
            Assert.Greater(k.houses, KitCityCost.Buildings / 2, c.id);
            Assert.Greater(k.nearTris, 0);
            Assert.Greater(k.middleTris, 0);
            Assert.Greater(k.farTris, 0);
            Assert.LessOrEqual(k.nearDraws, KitCityCost.NearDrawsBar, c.id);
        }
        TestContext.Out?.WriteLine(KitCityCost.Table());
    }

    [Test]
    public void EveryThemesTypeNamesARecipeOfItsOwnNameThatNoOtherTypeUsesButTheMergedNames()
    {
        var faults = new List<string>();
        foreach (var theme in CityThemes.All)
        {
            foreach (var b in theme.buildings)
                if (!CityThemes.OwnRecipe(theme, b)) faults.Add($"{theme.id}: {b.name} is raised as {b.kit ?? "nothing"}, not a recipe of its own name nor one it is merged into");
            var merged = theme.buildings.Where(b => CityThemes.SameAs(theme, b) != null).Select(b => $"{b.name} into {b.kit}");
            TestContext.Out?.WriteLine($"{theme.id}: {theme.buildings.Count(b => b.kit == b.name)} of {theme.buildings.Length} types raised from a recipe of their own name; merged: {string.Join(", ", merged)}");
        }
        None(faults);
    }

    static IEnumerable<(string city, KitRecipe recipe)> Yards(List<string> faults)
    {
        foreach (var theme in CityThemes.All)
        {
            var kit = CityThemes.KitOf(theme);
            var yards = theme.buildings.Where(b => b.role == BuildingRole.Shipyard).Select(b => (b.kit, b.width, b.depth)).ToList();
            if (!theme.shipyard) yards.AddRange(kit.types.Where(t => t.role == BuildingRole.Shipyard).Select(t => (t.name, t.frontage, t.depth)));
            if (yards.Count == 0) faults.Add($"{theme.id} has no yard nor a recipe the ship is mended at");
            foreach (var (name, w, d) in yards)
            {
                var t = kit.Type(name);
                if (t == null || t.name != name || t.role != BuildingRole.Shipyard)
                {
                    faults.Add($"{theme.id}: {name} is not a yard recipe of the kit");
                    continue;
                }
                foreach (var (fw, fd) in new[] { (w, d), (t.frontage, t.depth), (w * 1.15f, d * 1.15f), (w * 1.4f, d * 1.4f) })
                    foreach (int seed in new[] { 1, 2 })
                        yield return (theme.id, KitBuildings.Make(kit.id, t.name, fw, fd, seed));
            }
        }
    }

    [Test]
    public void EveryYardHoldsTheShipByHerLengthAndBeamWithNothingInHerRoom()
    {
        var faults = new List<string>();
        var needs = ShipBerth.Needs;
        Assert.AreEqual(new Vector3(ShipPlan.Breadth, ShipPlan.Depth + ShipPlan.KeelDepth + ShipPlan.Rail, ShipPlan.Length), needs, "the ship's room is her beam, her hull's height with its keel and rail, and her length");
        foreach (var (city, r) in Yards(faults))
        {
            string what = $"{city} {r.type} {r.frontage:0.0}x{r.depth:0.0}";
            if (!r.HoldsShip) { faults.Add($"{what} keeps no room for the ship"); continue; }
            var room = r.shipHi - r.shipLo;
            if (room.x < needs.x - Slack || room.y < needs.y - Slack || room.z < needs.z - Slack) faults.Add($"{what}: her room {room} is less than {needs}");
            if (r.shipLo.x < -Slack || r.shipLo.z < -Slack || r.shipLo.y < -Slack || r.shipHi.x > r.frontage + Slack || r.shipHi.z > r.depth + Slack) faults.Add($"{what}: her room {r.shipLo} to {r.shipHi} leaves the plot");
            foreach (var s in r.All)
            {
                if (s.look == CityLooks.Opening) continue;
                s.Bounds(out var lo, out var hi);
                if (lo.x < r.shipHi.x - Slack && hi.x > r.shipLo.x + Slack && lo.y < r.shipHi.y - Slack && hi.y > r.shipLo.y + Slack && lo.z < r.shipHi.z - Slack && hi.z > r.shipLo.z + Slack)
                    faults.Add($"{what}: {r.parts[s.part]} {s.look} {lo} to {hi} stands in her room {r.shipLo} to {r.shipHi}");
            }
        }
        None(faults);
    }

    [Test]
    public void NoTwoBuildingTypesOfACityAreAlikeInShape()
    {
        var faults = new List<string>();
        foreach (var c in KitBuildings.All)
        {
            var made = c.types.Select(t => KitBuildings.Make(c, t, 1)).ToList();
            float most = 0f;
            string pair = "";
            for (int i = 0; i < made.Count; i++)
                for (int j = i + 1; j < made.Count; j++)
                {
                    float l = KitLikeness.Between(made[i], made[j]);
                    if (l > most) (most, pair) = (l, $"{made[i].type} and {made[j].type}");
                    if (l >= KitLikeness.TypeBound) faults.Add($"{c.id}: {made[i].type} and {made[j].type} are {l:0.00} alike");
                }
            TestContext.Out?.WriteLine($"{c.id}: the likeliest two types {pair}, {most:0.00} (bound {KitLikeness.TypeBound:0.00})");
        }
        None(faults);
    }

    [Test]
    public void EveryThemesBuildingTypeIsRaisedFromARecipeOfItsOwnCitysKit()
    {
        Assert.AreEqual(9, CityThemes.All.Length);
        Assert.AreEqual(CityThemes.All.Length, CityThemes.All.Select(t => t.kit).Distinct().Count());
        foreach (var theme in CityThemes.All)
        {
            var kit = CityThemes.KitOf(theme);
            Assert.IsNotNull(kit, theme.id);
            foreach (var b in theme.buildings)
            {
                Assert.IsTrue(CityThemes.HasRecipe(theme, b), $"{theme.id}: {b.name} ({b.kit ?? "no recipe named"})");
                var t = kit.Type(b.kit);
                var r = t != null ? KitBuildings.Make(kit.id, t.name, b.width, b.depth, 1) : KitBuildings.Furniture(kit.id, b.kit);
                Assert.IsNotNull(r, $"{theme.id}: {b.name}");
                if (t != null) Assert.AreEqual(b.width, r.frontage, $"{theme.id}: {b.name} sized to its plot");
            }
        }
        Assert.AreEqual("flint house", CityThemes.Find("chalk").Of(BuildingRole.House).kit);
        Assert.AreEqual("drowned bell", System.Array.Find(CityThemes.Find("hulks").buildings, b => b.name == "drowned bell").kit);
    }
}
