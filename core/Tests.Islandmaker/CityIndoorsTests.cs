// The city's insides in play (C64, CityIndoors): every doorway's leaves gathered by their doorway, one each of every bone kind that hangs leaves; every walled room of every furnished kind furnished, its solid pieces inside its building and standing on its floor, none in a threshold; a hand's swing held until the people's day changes; a locked door not opened from its street side but opened from inside; the state's code round trip.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityIndoorsTests
{
    static List<CityIndoors.Kit> OneOfEach()
    {
        var kits = new List<CityIndoors.Kit>();
        float x = 0f;
        foreach (var t in BoneKit.City.types)
        {
            var r = KitBuildings.Make(BoneKit.City, t, 13, KitBuildings.Variants(13, 1)[0]);
            if (r == null) continue;
            kits.Add(new CityIndoors.Kit(r, new Vector3(x, 0f, 0f), Quaternion.identity, false, null));
            x += 40f;
        }
        return kits;
    }

    static CityIndoors Made(bool furnish = true) => new CityIndoors(OneOfEach(), null, furnish);

    [Test]
    public void ThePlaceOfADoorwayIsTheNearestOfItsOwnBuildings()
    {
        var c = Made(false);
        for (int kit = -1; kit <= c.kits.Count; kit++)
            for (float x = -2f; x < 24f; x += 0.7f)
            {
                var nearest = c.doorways.Where(d => d.kit == kit).OrderBy(d => Mathf.Abs(d.middle - x)).FirstOrDefault();
                Assert.That(c.DoorwayOf(kit, x), Is.EqualTo(nearest?.index ?? -1), $"building {kit} at {x}");
            }
    }

    [TestCase(289, 1f / 60f)]
    [TestCase(7, 1f / 60f)]
    [TestCase(289, 0.7f)]
    [TestCase(0, 0.1f)]
    public void ARoundAsksEachOnceInItsTime(int count, float step)
    {
        var turns = new InTurns();
        for (int round = 0; round < 3; round++)
        {
            turns.Begin();
            int next = 0, most = 0;
            float took = 0f;
            while (turns.Going)
            {
                var (from, to) = turns.Share(count, step, 0.5f);
                Assert.That(from, Is.EqualTo(next));
                next = to;
                most = Mathf.Max(most, to - from);
                took += step;
            }
            Assert.That(next, Is.EqualTo(count));
            Assert.That(took, Is.LessThanOrEqualTo(0.5f + step));
            Assert.That(most, Is.LessThanOrEqualTo(Mathf.CeilToInt(count * step / 0.5f) + 1));
        }
        turns.Begin();
        Assert.That(turns.Share(count, step, 0f), Is.EqualTo((0, count)), "all at once when no time is given");
    }

    [Test]
    public void EveryDoorwaysLeavesAreGatheredByTheirDoorway()
    {
        var c = Made(false);
        Assert.That(c.doorways.Count, Is.GreaterThan(8));
        foreach (var k in c.kits.Select((kit, i) => (kit, i)))
        {
            var mine = c.doorways.Where(d => d.kit == k.i).ToList();
            Assert.That(mine.Count, Is.EqualTo(k.kit.recipe.Doorways), k.kit.recipe.type);
            Assert.That(mine.Sum(d => d.leaves.Count), Is.EqualTo(k.kit.recipe.Leaves.Count), k.kit.recipe.type);
            foreach (var d in mine)
            {
                Assert.That(d.leaves.All(l => l.doorway == d.of), Is.True);
                Assert.That(d.leaves.Select(l => l.hinge.z).Distinct().Count(), Is.EqualTo(1), $"{k.kit.recipe.type}: one doorway's leaves hang in one plane");
                Assert.That(d.Outside(new Vector3(d.middle, 1f, d.face - 1f)), Is.True, k.kit.recipe.type);
                Assert.That(d.Outside(new Vector3(d.middle, 1f, d.Hinge + 1f)), Is.False, k.kit.recipe.type);
            }
        }
        Assert.That(c.doorways.Count(d => d.store), Is.EqualTo(2), "the two stores");
    }

    [Test]
    public void EveryWalledRoomIsFurnishedAndItsSolidPiecesStandOnItsFloorInsideItsBuilding()
    {
        var c = Made();
        var furnished = c.kits.Where(k => k.recipe.Walled && BoneRooms.Furnished(k.recipe.type)).Select(k => k.recipe.type).ToList();
        Assert.That(c.rooms.Select(r => c.kits[r.kit].recipe.type), Is.EquivalentTo(furnished));
        Assert.That(c.solidPieces, Is.GreaterThan(c.rooms.Count));
        foreach (var room in c.rooms)
        {
            var r = c.kits[room.kit].recipe;
            Assert.That(room.furnished.placed.Count, Is.GreaterThan(0), r.type);
            foreach (var (lo, hi, piece) in room.solid)
            {
                Assert.That(CityIndoors.Solid.Contains(piece), Is.True);
                Assert.That(lo.x >= 0f && hi.x <= r.frontage && lo.z >= 0f && hi.z <= r.depth, Is.True, $"{r.type}: {piece} inside its plot");
                Assert.That(hi.y - lo.y, Is.GreaterThanOrEqualTo(CityIndoors.SolidLeast - CityIndoors.SolidUnder), $"{r.type}: {piece}");
                Assert.That(lo.y, Is.EqualTo(r.rooms[0].lo.y + CityIndoors.SolidUnder).Within(0.2f), $"{r.type}: {piece} on its floor");
                foreach (var t in r.thresholds)
                    Assert.That(hi.x > t.lo.x && lo.x < t.hi.x && hi.z > t.lo.z && lo.z < t.hi.z, Is.False, $"{r.type}: {piece} in a doorway");
            }
        }
    }

    [Test]
    public void AWalkerHasAPlaceToStandInEveryFurnishedRoomClearOfItsSolidPieces()
    {
        var c = Made();
        int moved = 0;
        foreach (var room in c.rooms)
        {
            var r = c.kits[room.kit].recipe;
            foreach (var q in r.rooms.Where(x => x.walled))
            {
                var at = c.StandIn(room.kit, q);
                Assert.That(at.x >= q.lo.x - 1e-3f && at.x <= q.hi.x + 1e-3f && at.z >= q.lo.z - 1e-3f && at.z <= q.hi.z + 1e-3f, Is.True, r.type);
                if (!c.Clear(room.kit, (q.lo + q.hi) * 0.5f)) moved++;
                if (room.solid.Count > 0 && (q.hi.x - q.lo.x) * (q.hi.z - q.lo.z) > 2f) Assert.That(c.Clear(room.kit, at), Is.True, $"{r.type}: a place to stand in its room of {q.lo} to {q.hi}");
            }
        }
        TestContext.Out?.WriteLine($"{moved} rooms whose middle holds a piece");
    }

    [Test]
    public void EverySolidPieceIsAnIndoorPieceAndNoMatStoolOrHangingThingIs()
    {
        var names = BoneFurniture.All.Select(p => p.name).ToHashSet();
        foreach (var s in CityIndoors.Solid) Assert.That(names.Contains(s), Is.True, s);
        foreach (var s in new[] { BoneFurniture.Mat, BoneFurniture.Stool, BoneFurnitureParts.Hanging, BoneFurnitureParts.Lamp })
            Assert.That(CityIndoors.Solid.Contains(s), Is.False, s);
    }

    [Test]
    public void AHandsSwingHoldsUntilThePeoplesDayChangesIt()
    {
        var c = Made(false);
        int door = c.doorways.First(d => !d.store).index;
        var shut = new DoorNow(DoorState.Shut, LockSign.CordOut);
        var open = new DoorNow(DoorState.Open, LockSign.CordOut);
        Assert.That(c.Open(door, shut), Is.False);
        Assert.That(c.Swing(door, shut, true, out bool now), Is.True);
        Assert.That(now, Is.True);
        Assert.That(c.Open(door, shut), Is.True, "held open while the day says shut");
        Assert.That(c.Swing(door, shut, false, out now), Is.True);
        Assert.That(now, Is.False);
        Assert.That(c.Open(door, shut), Is.False);
        c.Swing(door, shut, true, out _);
        Assert.That(c.Open(door, open), Is.True, "the day changed: as the day says");
        Assert.That(c.Held(door), Is.False);
        Assert.That(c.Open(door, shut), Is.False, "and the swing is forgotten");
    }

    [Test]
    public void ASwingToldUnderAnotherDoorStateIsNeitherTakenNorToldAgain()
    {
        var c = Made(false);
        int door = c.doorways.First(d => !d.store).index;
        var shut = new DoorNow(DoorState.Shut, LockSign.CordOut);
        var locked = new DoorNow(DoorState.Locked, LockSign.Bar);
        c.Swing(door, shut, true, out _);
        Assert.That(CityIndoors.TakesTold(CityIndoors.Code(shut), shut), Is.True);
        Assert.That(CityIndoors.TakesTold(CityIndoors.Code(shut), locked), Is.False, "the night locked it since: a swing told under the day's open door is stale");
        Assert.That(c.StillSwung(_ => shut).Select(x => x.doorway), Is.EqualTo(new[] { door }));
        Assert.That(c.StillSwung(_ => locked), Is.Empty, "the host tells no swing the day has changed");
        Assert.That(c.Held(door), Is.False, "and forgets it");
    }

    [Test]
    public void ALockedDoorRattlesFromItsStreetSideAndOpensFromInside()
    {
        var c = Made(false);
        var locked = new DoorNow(DoorState.Locked, LockSign.Bar);
        int door = c.doorways.First(d => !d.store).index;
        Assert.That(c.Swing(door, locked, true, out bool open), Is.False);
        Assert.That(open, Is.False);
        Assert.That(c.Swing(door, locked, false, out open), Is.True);
        Assert.That(open, Is.True);
        int store = c.doorways.First(d => d.store).index;
        Assert.That(c.Swing(store, locked, false, out _), Is.False, "a store's never opens");
        Assert.That(c.Under(c.doorways[store], 3, 12f).Locked, Is.True);
    }

    [Test]
    public void ARoomIsSeenFromInsideOrThroughItsDoorwaysOpeningOnly()
    {
        var r = OneOfEach().First(k => k.recipe.type == "rib house").recipe;
        var t = r.thresholds.OrderBy(x => x.lo.z).First();
        var room = r.rooms.First(q => q.walled);
        var mid = new Vector3((t.lo.x + t.hi.x) * 0.5f, t.lo.y + 1f, (room.lo.z + room.hi.z) * 0.5f);
        Assert.That(CityIndoors.InsideOf(r, new Vector3(mid.x, 1.6f, mid.z)), Is.True);
        Assert.That(CityIndoors.InsideOf(r, new Vector3(mid.x, 1.6f, t.Face - 3f)), Is.False);
        Assert.That(CityIndoors.SeenThrough(t, new Vector3(mid.x, mid.y, t.Face - 6f), mid), Is.True, "lined up with the doorway");
        Assert.That(CityIndoors.SeenThrough(t, new Vector3(mid.x + 8f, mid.y, t.Face - 2f), mid), Is.False, "from aside, the doorway's edge hides it");
        Assert.That(CityIndoors.SeenThrough(t, new Vector3(mid.x, mid.y + 6f, t.Face - 2f), mid), Is.False, "from above, the lintel hides it");
        Assert.That(CityIndoors.SeenThrough(t, new Vector3(mid.x, mid.y, room.hi.z + 3f), mid), Is.False, "from behind the building");
    }

    [Test]
    public void ARoomIsDarkerAwayFromItsDoor()
    {
        string near = KitMesh.IndoorLook("bone.kelp", 0.5f), far = KitMesh.IndoorLook("bone.kelp", 3f), farthest = KitMesh.IndoorLook("bone.kelp", 6f);
        foreach (var l in new[] { near, far, farthest })
        {
            Assert.That(l.EndsWith(KitMesh.Indoors), Is.True, l);
            Assert.That(KitMesh.Outdoors(l), Is.EqualTo("bone.kelp"), l);
        }
        Assert.That(KitMesh.ColourOf(near).g, Is.GreaterThan(KitMesh.ColourOf(far).g));
        Assert.That(KitMesh.ColourOf(far).g, Is.GreaterThan(KitMesh.ColourOf(farthest).g));
        Assert.That(KitMesh.ColourOf(near).g, Is.LessThan(KitMesh.ColourOf("bone.kelp").g));
    }

    [Test]
    public void ADoorsStateCodeRoundTrips()
    {
        foreach (DoorState s in System.Enum.GetValues(typeof(DoorState)))
            foreach (LockSign g in System.Enum.GetValues(typeof(LockSign)))
            {
                var n = CityIndoors.FromCode(CityIndoors.Code(new DoorNow(s, g)));
                Assert.That(n.state, Is.EqualTo(s));
                Assert.That(n.sign, Is.EqualTo(g));
            }
    }

    [Test]
    public void ABuildingTurnedOrMirroredKeepsItsInsidesWhereItStands()
    {
        var recipe = OneOfEach().First(k => k.recipe.Walled).recipe;
        var corner = new Vector3(120f, 4f, -35f);
        foreach (float turn in new[] { 0f, 40f, 90f, 230f })
            foreach (bool mirrored in new[] { false, true })
            {
                var by = Quaternion.Euler(0f, turn, 0f);
                var kit = new CityIndoors.Kit(recipe, corner, by, mirrored, null);
                foreach (var at in new[] { new Vector3(0f, 0f, 0f), new Vector3(1.5f, 0.7f, 3f), new Vector3(recipe.frontage, 2f, 0.4f) })
                {
                    var drawn = corner + by * new Vector3(mirrored ? recipe.frontage - at.x : at.x, at.y, at.z);
                    Assert.That((kit.Placed(at.x, at.z) - new Vector2(drawn.x, drawn.z)).magnitude, Is.LessThan(1e-3f), $"turned {turn}, mirrored {mirrored}: {at} is not where it is drawn");
                    Assert.That((kit.Local(drawn) - at).magnitude, Is.LessThan(1e-3f), $"turned {turn}, mirrored {mirrored}: a player there is not known to be at {at}");
                }
            }
    }

    [Test]
    public void ADoorAskedForIsTheNearestOfItsOwnBuilding()
    {
        var c = Made(false);
        foreach (var d in c.doorways)
        {
            Assert.That(c.DoorwayOf(d.kit, d.middle), Is.EqualTo(d.index));
            Assert.That(c.DoorwayOf(d.kit, d.middle + 0.1f), Is.EqualTo(d.index));
            Assert.That(c.DoorwayOf(d.kit, d.middle - 0.1f), Is.EqualTo(d.index));
            Assert.That(d.middle, Is.InRange(0f, c.kits[d.kit].recipe.frontage));
        }
        Assert.That(c.DoorwayOf(-1, 1f), Is.EqualTo(-1), "no such building");
    }

    [Test]
    public void AHouseIsFurnishedForThePeopleWhoLiveInIt()
    {
        var recipe = OneOfEach().First(k => k.recipe.Walled).recipe;
        var plot = new CityPlot { type = new BuildingType("house", BuildingRole.PoorHouse, 6f, 8f), at = new Vector2(40f, 12f), dwellers = 5, standing = Standing.Middle };
        Person Living(Vector2 at, int flat, AgeBand age, int index, bool atDoor = false) => new() { home = new TalkHome { at = at, flat = flat }, age = age, index = index, atDoor = atDoor };
        var folk = new List<Person>
        {
            Living(plot.at, 0, AgeBand.Child, 1),
            Living(plot.at, 0, AgeBand.Old, 2),
            Living(plot.at, 0, AgeBand.Child, 3, true),
            Living(plot.at, 1, AgeBand.Old, 4),
            Living(plot.at + new Vector2(9f, 0f), 0, AgeBand.Child, 5),
            new() { age = AgeBand.Old, index = 6 },
        };
        var h = CityIndoors.HouseholdOf(plot, recipe, folk);
        Assert.That((h.people, h.children, h.old), Is.EqualTo((3, 2, 1)), "its own three, not the flat's above, the neighbour's or the lodger's of nowhere");
        Assert.That(h.craftAtDoor, Is.True);
        Assert.That(h.poor, Is.True);
        Assert.That(CityIndoors.HouseholdOf(plot, recipe, folk, 1).people, Is.EqualTo(1), "the flat above");
        Assert.That(CityIndoors.HouseholdOf(plot, recipe, new List<Person>()).people, Is.EqualTo(5), "none named yet: as many as its plan says");
    }
}
