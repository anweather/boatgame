// A room is furnished by who lives or works there (C63, the owner: "variety in interior layout and choice furniture"): every indoor piece of the bone city has three forms of its own stuff that differ in shape; every walled kind is furnished with a way kept from the door to every piece a person uses, nothing in a doorway or its door's swing, nothing overlapping and nothing into the building over it; a home has its hearth and somewhere for each of its people to sleep (a kelp hut its sleeping mats first); no two of twenty rooms of a kind are alike; the same room comes from the same seed; and the walk-in rule's own checks still hold of every kind.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitFurnishTests
{
    static readonly int[] Seeds = { 3, 13 };

    static readonly HashSet<string> Stuff = new() { "bone.rib", "bone.vertebra", "bone.bonesand", "bone.shingle", "bone.baleen", "bone.kelp", "bone.rye", "bone.fish", "bone.soot", CityLooks.Rope };

    static KitHousehold Household(int n, bool hut)
    {
        int people = 1 + n % 4;
        string[] crafts = { "net", "basket", "band loom", "treenails", "cord", "quern", "carving", null };
        return new KitHousehold
        {
            people = people,
            children = people >= 3 ? (n / 4) % (people - 1) : 0,
            old = n % 5 == 0 ? 1 : 0,
            craft = crafts[n % crafts.Length],
            craftAtDoor = n % 3 == 0,
            standing = hut ? Standing.Low : (Standing)(n % 3),
            poor = hut,
            seed = 1000 + n * 37,
        };
    }

    public static IEnumerable<(KitRecipe room, KitHousehold h)> Rooms(int households = 3)
    {
        foreach (var t in BoneKit.City.types)
        {
            if (!BoneRooms.Furnished(t.name)) continue;
            int blueprints = KitBlueprints.Has(t.name) ? KitBlueprints.Count : 1;
            for (int b = 0; b < blueprints; b++)
                foreach (int seed in Seeds)
                {
                    KitRecipe r;
                    if (KitBlueprints.Has(t.name))
                    {
                        var p = KitBlueprints.PlotFor(t.name, b, t.frontage, t.depth);
                        r = KitBlueprints.Make(BoneKit.City.id, t.name, p.x, p.y, seed, b);
                    }
                    else r = KitBuildings.Make(BoneKit.City, t, seed, KitBuildings.Variants(seed, 1)[0]);
                    for (int n = 0; n < households; n++) yield return (r, Household(seed * 7 + n + b, t.name == "kelp hut"));
                }
        }
    }

    static readonly System.Lazy<List<(KitRecipe r, KitHousehold h, KitFurnished f)>> Furnished = new(() => Rooms().Select(x => (x.room, x.h, BoneRooms.Furnish(x.room, x.h))).ToList());

    static string Named(KitRecipe r, KitHousehold h, KitFurnished f) => $"{r.type} ({r.variant}, seed {r.seed}), {h}, {f?.layout}{(f != null && f.mirrored ? " mirrored" : "")}";

    [Test]
    public void EveryIndoorPieceHasThreeFormsOfTheCitysOwnStuffThatDifferInShape()
    {
        foreach (var p in BoneFurniture.All)
        {
            Assert.That(p.Forms, Is.GreaterThanOrEqualTo(3), p.name);
            var prints = new HashSet<string>();
            for (int form = 0; form < p.Forms; form++)
            {
                var r = BoneFurniture.Make(p.name, form, 1);
                Assert.That(r.near.Count, Is.GreaterThan(0), $"{p.name} {form}");
                foreach (var look in r.Looks) Assert.That(Stuff.Contains(look), Is.True, $"{p.name} form {form}: {look} is not the bone city's stuff");
                r.Footprint(out var lo, out var hi);
                Assert.That(hi.y, Is.LessThanOrEqualTo(KitRecipe.HeadRoom), $"{p.name} form {form} stands {hi.y:0.00} m");
                Assert.That(lo.x >= -0.05f && lo.z >= -0.05f && hi.x <= r.frontage + 0.05f && hi.z <= r.depth + 0.05f, Is.True, $"{p.name} form {form} past its footprint: {lo} to {hi} in {r.frontage} x {r.depth}");
                prints.Add(KindPicture.Fingerprint(KitMesh.Of(r)));
            }
            Assert.That(prints.Count, Is.EqualTo(p.Forms), $"{p.name}: two forms the same shape");
        }
    }

    [Test]
    public void EveryHomeCraftAndEveryFurnishedKindHasItsThings()
    {
        foreach (var craft in PeopleSettings.Default.homeCrafts.Values)
            Assert.That(BoneRooms.CraftPieces.ContainsKey(craft.thing), Is.True, $"no piece for the home craft {craft.thing}");
        foreach (var t in BoneKit.City.types)
        {
            var r = KitBuildings.Make(BoneKit.City, t, 3, KitBuildings.Variants(3, 1)[0]);
            if (r.Walled) Assert.That(BoneRooms.Furnished(t.name), Is.True, $"{t.name} is walled and not furnished");
            if (BoneRooms.Furnished(t.name)) Assert.That(BoneRooms.LayoutCount(t.name), Is.GreaterThanOrEqualTo(3), t.name);
        }
    }

    [Test]
    public void AFurnishedRoomKeepsAWayFromTheDoorToEveryPieceAPersonUsesAndItsDoorsSwingClear()
    {
        int rooms = 0, uses = 0;
        foreach (var (r, h, f) in Furnished.Value)
        {
            Assert.That(f, Is.Not.Null, Named(r, h, f));
            var faults = KitRoomPlan.Faults(f);
            Assert.That(faults, Is.Empty, $"{Named(r, h, f)}: {string.Join("; ", faults)}");
            foreach (var p in f.placed) Assert.That(f.uses.Any(u => u.piece == p.piece || u.piece == BoneFurniture.Mat), Is.True, $"{Named(r, h, f)}: the {p.piece} has no place to use it");
            rooms++;
            uses += f.uses.Count;
        }
        TestContext.Out?.WriteLine($"{rooms} rooms, {uses} places at their pieces, every one reached from the door");
    }

    [Test]
    public void AHomeHasItsHearthAndSomewhereForEachOfItsPeopleToSleep()
    {
        foreach (var (r, h, f) in Furnished.Value)
        {
            if (!BoneRooms.Home(r.type)) continue;
            if (r.type == "kelp hut")
            {
                Assert.That(KitRoomPlan.Sleeps(f), Is.GreaterThanOrEqualTo(1), $"{Named(r, h, f)}: nowhere to sleep");
                continue;
            }
            Assert.That(f.placed.Count(p => p.piece == BoneFurniture.Hearth), Is.EqualTo(1), $"{Named(r, h, f)}: {f.Pieces}");
            Assert.That(KitRoomPlan.Sleeps(f), Is.GreaterThanOrEqualTo(h.people), $"{Named(r, h, f)}: {f.Pieces}; left {string.Join(", ", f.left)}");
            if (h.craft != null) Assert.That(f.placed.Any(p => p.piece == BoneRooms.CraftPieces[h.craft]) || f.left.Contains(BoneRooms.CraftPieces[h.craft]), Is.True, Named(r, h, f));
        }
    }

    [Test]
    public void NoTwoOfTwentyRibHousesAreAlike() => NoTwoAlike("rib house");

    [Test, Category("Long")]
    public void NoTwoOfTwentyRoomsOfAKindAreAlike()
    {
        foreach (var t in BoneKit.City.types)
            if (BoneRooms.Furnished(t.name)) NoTwoAlike(t.name);
    }

    static void NoTwoAlike(string type)
    {
        {
            var t = BoneKit.City.Type(type);
            var prints = new Dictionary<string, string>();
            for (int n = 0; n < 20; n++)
            {
                int b = KitBlueprints.Has(t.name) ? n % KitBlueprints.Count : 0;
                int seed = 100 + n;
                KitRecipe r = KitBlueprints.Has(t.name) ? KitBlueprints.Make(BoneKit.City.id, t.name, KitBlueprints.PlotFor(t.name, b, t.frontage, t.depth).x, KitBlueprints.PlotFor(t.name, b, t.frontage, t.depth).y, seed, b) : KitBuildings.Make(BoneKit.City, t, seed, KitBuildings.Variants(seed, 1)[0]);
                var h = new KitHousehold { people = 2, seed = KitHousehold.SeedOf(r.seed, 0), poor = t.name == "kelp hut", standing = Standing.Middle, craft = "net" };
                var f = BoneRooms.Furnish(r, h);
                string print = f.Fingerprint + "|" + string.Join(",", f.placed.Select(p => p.form));
                Assert.That(prints.ContainsKey(print), Is.False, $"{t.name}: room {n} is room {(prints.TryGetValue(print, out var was) ? was : "")} again: {print}");
                prints[print] = n.ToString();
            }
        }
    }

    [Test]
    public void TheSameHouseholdInTheSameHouseIsTheSameRoomAndAnotherSeedAnother()
    {
        foreach (var (r, h, a) in Furnished.Value.Where((x, n) => n % 4 == 0))
        {
            var b = BoneRooms.Furnish(r, h);
            Assert.That(b.Fingerprint, Is.EqualTo(a.Fingerprint), Named(r, h, a));
            Assert.That(b.solids.Count, Is.EqualTo(a.solids.Count), Named(r, h, a));
            for (int k = 0; k < a.solids.Count; k++) Assert.That((b.solids[k].at - a.solids[k].at).sqrMagnitude, Is.LessThan(1e-10f), Named(r, h, a));
        }
    }

    [Test]
    public void TheWalkInRuleStillHoldsOfEveryKindFurnished()
    {
        var rules = new KitRoomTests();
        rules.EveryBoneKindIsEnteredOrSaysWhyNot();
        rules.EveryRoomIsReachedFromADoorByItsThreshold();
        foreach (var leaves in new[] { KitRoomTests.Leaves.Hung, KitRoomTests.Leaves.Open, KitRoomTests.Leaves.ShutUnlocked })
        {
            rules.EveryRoomIsClearToAFiguresHeadAndABodyInFromItsWalls(leaves);
            rules.EveryThresholdIsClearToItsLintel(leaves);
        }
        foreach (var (r, h, f) in Furnished.Value)
        {
            foreach (var t in r.thresholds)
                foreach (var s in f.solids)
                {
                    s.Bounds(out var lo, out var hi);
                    bool inside = hi.x > t.lo.x && lo.x < t.hi.x && hi.z > t.lo.z && lo.z < t.hi.z;
                    Assert.That(inside, Is.False, $"{Named(r, h, f)}: a piece in its doorway at {lo} to {hi}");
                }
        }
    }
}
