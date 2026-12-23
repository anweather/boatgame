// The valley isle's five places (#1557): each built at its dress's spot, in its circle, outside the valley and on land, inside its site kind's radius with its kind's count of rooms, whole, plain and block within their triangles; on the isle's own drawn ground a sailor walks in by its door, stands on every room's floor by its stairs, can walk back out from every spot they reach, and finds each room clear to a head and each doorway to its lintel; the ground is flat under each and unchanged in the valley; the pole star stands in the stargazer's slot from its foot stone, sitting or standing; and the mill's sails turn with the wind, alike however the clock comes to a moment, over every head.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ValleyIslePlacesTests
{
    const int WholeMost = 25000, PlainMost = 1500, BlockMost = 150;

    static readonly string[] Ids = { "windmill", "mine", "ruins", "observatory", "keep" };

    static readonly System.Lazy<ValleyIslePlaces> laid = new(() => ValleyIslePlaces.Of(ValleyIsleDress.Of(IsleFileGroundTests.Isle())));

    static readonly System.Lazy<IslandPlan> isle = new(() => IslandPlan.MakeValley(1, laid.Value.Ground));

    static PlacedSite The(string id) => laid.Value.all.Single(p => p.place.type.id == id);

    static System.Func<Vector2, float> DrawnGround(PlacedSite p)
    {
        int n = isle.Value.GridPoints(out float step);
        Assert.That(step, Is.EqualTo(ValleyIslePlaces.GridStep), "the mine's cut is set to the isle's drawn grid");
        var kept = new Dictionary<int, float>();
        return q => isle.Value.DrawnAt(isle.Value.centre + p.Local(q), n, step, kept) - p.level;
    }

    [Test]
    public void EachPlaceOfTheDressIsBuiltInItsCircleOutsideTheValleyOnLand()
    {
        var d = laid.Value.dress;
        Assert.That(laid.Value.all.Select(p => p.place.type.id), Is.EqualTo(d.places.Select(p => p.Id)));
        Assert.That(laid.Value.all.Select(p => p.place.type.id), Is.EquivalentTo(Ids));
        foreach (var p in laid.Value.all)
        {
            Assert.That((p.at - p.of.at).magnitude, Is.LessThanOrEqualTo(ValleyIslePlaces.GridStep * 0.5f), $"{p.of.Name} at the dress's spot");
            for (int k = 0; k <= 32; k++)
            {
                float a = k * Mathf.PI / 16f, r = k == 32 ? 0f : p.place.FarthestFromMiddle();
                var at = p.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                Assert.That(ValleyIsleDress.Circles[p.of.circle].Holds(at), $"{p.of.Name} in its circle at {at}");
                Assert.That(ValleyIsleDress.InTheValley(at), Is.False, $"{p.of.Name} outside the valley");
                var look = laid.Value.Ground.GroundAt(at);
                Assert.That(look != MadeLook.Sea && !MadeLooks.Water(look), $"{p.of.Name} on dry land, not {look}");
            }
        }
    }

    [TestCaseSource(nameof(Ids))]
    public void APlaceKeepsToItsKindsRadiusRoomsAndTriangles(string id)
    {
        var place = The(id).place;
        float reach = place.FarthestFromMiddle();
        TestContext.Out?.WriteLine($"{id}: {reach:0.0} m of {place.type.radius:0}, {place.rooms.Count} rooms, {place.WholeTriangles} whole, {place.PlainTriangles} plain, {place.BlockTriangles} block");
        Assert.That(reach, Is.LessThanOrEqualTo(place.type.radius));
        Assert.That(place.rooms.Count, Is.InRange(place.type.rooms.x, place.type.rooms.y));
        Assert.That(place.WholeTriangles, Is.LessThan(WholeMost));
        Assert.That(place.PlainTriangles, Is.LessThan(PlainMost));
        Assert.That(place.BlockTriangles, Is.InRange(1, BlockMost));
        foreach (var r in new[] { place.whole, place.plain }.Concat(place.moving.SelectMany(m => new[] { m.whole, m.plain })))
            foreach (var look in r.Looks) Assert.That(CityLooks.Known(look), $"{id}: the look {look}");
    }

    [TestCaseSource(nameof(Ids))]
    public void ASailorWalksIntoEveryRoomAndOutAgain(string id)
    {
        var p = The(id);
        var walk = new PlaceWalk(p.place, DrawnGround(p));
        foreach (var r in p.place.rooms) Assert.That(walk.ShareStoodOn(r.room), Is.GreaterThan(0.9f), $"{id}: {r.name} walked");
        Assert.That(walk.trapped, Is.Zero, $"{id}: no way back out from {walk.firstTrapped}");
        int lifted = walk.Lifted(out var first);
        TestContext.Out?.WriteLine($"{id}: {walk.states.Count} spots stood on, {p.place.stairs.Count} stairs, {lifted} where a jump's look passes the roof");
        if (id != "mine") Assert.That(lifted, Is.Zero, $"{id}: a jump at {first} would land on what is over it");
    }

    [Test]
    public void ARoomWithItsDoorWalledUpIsNotWalkedInto()
    {
        var p = The("windmill");
        var shut = SitePlaces.Make("windmill");
        shut.solids.Add(new PlaceSolid(shut.door + new Vector3(0f, 1f, 0.5f), new Vector3(2f, 6f, 1f), Quaternion.identity));
        var walk = new PlaceWalk(shut, DrawnGround(p));
        foreach (var r in shut.rooms) Assert.That(walk.ShareStoodOn(r.room), Is.Zero, r.name);
    }

    static bool InSolids(SitePlace place, Vector3 p) => place.whole.near.Any(s => InSolid(s, p));

    static bool InSolid(KitSolid s, Vector3 p)
    {
        var l = Quaternion.Inverse(s.turn) * (p - s.at);
        return Mathf.Abs(l.x) <= s.size.x * 0.5f && Mathf.Abs(l.y) <= s.size.y * 0.5f && Mathf.Abs(l.z) <= s.size.z * 0.5f;
    }

    static string InTheWay(KitRecipe r, Vector3 lo, Vector3 hi)
    {
        const float Every = 0.1f;
        var near = r.near.Concat(r.within).Where(s =>
        {
            s.Bounds(out var a, out var b);
            return b.y > lo.y && a.y < hi.y && b.x > lo.x && a.x < hi.x && b.z > lo.z && a.z < hi.z;
        }).ToList();
        for (float y = lo.y; y <= hi.y; y += Every)
            for (float x = lo.x; x <= hi.x; x += Every)
                for (float z = lo.z; z <= hi.z; z += Every)
                    foreach (var s in near)
                        if (InSolid(s, new Vector3(x, y, z))) return $"{s.look} at {x:0.0}, {y:0.0}, {z:0.0}";
        return null;
    }

    [TestCaseSource(nameof(Ids))]
    public void ItsRoomsAreClearToAHeadAndItsDoorwaysToTheirLintels(string id)
    {
        var r = The(id).place.whole;
        const float B = KitRecipe.Body;
        foreach (var room in The(id).place.rooms)
        {
            var q = room.room;
            Assert.That(Mathf.Min(q.hi.x - q.lo.x, q.hi.z - q.lo.z), Is.GreaterThan(0.599f), room.name);
            Assert.That(InTheWay(r, new Vector3(q.lo.x - B, q.lo.y + 0.1f, q.lo.z - B), new Vector3(q.hi.x + B, q.lo.y + KitRecipe.HeadRoom, q.hi.z + B)), Is.Null, $"{id}: in {room.name}");
            Assert.That(KitShell.Reached(r, q), $"{id}: {room.name} joined to a doorway");
        }
        Assert.That(r.thresholds, Is.Not.Empty);
        foreach (var t in r.thresholds)
        {
            Assert.That(Mathf.Min(t.hi.x - t.lo.x, t.hi.z - t.lo.z), Is.GreaterThanOrEqualTo(0.45f), id);
            Assert.That(t.hi.y - t.lo.y, Is.GreaterThanOrEqualTo(KitRecipe.HeadRoom), id);
            Assert.That(InTheWay(r, new Vector3(t.lo.x, t.lo.y + 0.1f, t.lo.z), new Vector3(t.hi.x, t.hi.y - 0.02f, t.hi.z)), Is.Null, $"{id}: in its doorway");
        }
    }

    [Test]
    public void TheDrawnGroundIsFlatUnderEachPlaceAndTheValleysIsItsOwn()
    {
        foreach (var p in laid.Value.all)
        {
            var ground = DrawnGround(p);
            foreach (var r in p.place.rooms)
                for (float z = r.room.lo.z; z <= r.room.hi.z; z += 0.5f)
                    for (float x = r.room.lo.x; x <= r.room.hi.x; x += 0.5f)
                    {
                        float h = ground(new Vector2(x - p.place.Middle.x, z - p.place.Middle.z));
                        Assert.That(h, Is.InRange(-0.02f, 0.02f), $"{p.of.Name}: under {r.name}");
                    }
        }
        var natural = laid.Value.dress.Ground;
        for (float y = -ValleyIsleDress.ValleyHalf; y <= ValleyIsleDress.ValleyHalf; y += 12f)
            for (float x = -ValleyIsleDress.ValleyHalf; x <= ValleyIsleDress.ValleyHalf; x += 12f)
                Assert.That(laid.Value.ground.HeightAt(new Vector2(x, y)), Is.EqualTo(natural.HeightAt(new Vector2(x, y))));
        foreach (var p in laid.Value.all)
            Assert.That(laid.Value.KeepsOff(p.at + new Vector2(0f, p.place.type.radius)) && !laid.Value.KeepsOff(p.at + new Vector2(0f, p.place.type.radius + 5f)), p.of.Name);
    }

    [Test]
    public void ThePoleStandsInTheStargazersSlotSittingOrStanding()
    {
        var p = The("observatory");
        float up = Warmth.Latitude(IslandPlan.ValleyCentre.y + p.at.y) * Mathf.Deg2Rad;
        var toPole = Quaternion.Inverse(p.Turn) * new Vector3(0f, Mathf.Sin(up), Mathf.Cos(up));
        bool Seen(Vector3 eye)
        {
            for (float t = 0f; t < 12f; t += 0.01f)
                if (InSolids(p.place, eye + toPole * t)) return false;
            return true;
        }
        foreach (float eyes in new[] { StargazerPlace.EyeLow, 1.35f, 1.6f, StargazerPlace.EyeHigh })
            Assert.That(Seen(p.place.sightFrom + Vector3.up * eyes), $"the pole from eyes {eyes} m up");
        Assert.That(Seen(p.place.sightFrom + new Vector3(0.4f, 1.6f, 0f)), Is.False, "a step aside the stone hides it");
    }

    static Vector2 Gusty(double t) => new Vector2(3f + 2f * Mathf.Sin((float)(t % 6000.0) * 0.011f), 5f + 2f * Mathf.Cos((float)(t % 6000.0) * 0.017f));

    [Test]
    public void TheSailsTurnWithTheWindAlikeOnEveryMachine()
    {
        Assert.That(MillSails.TurnsAMinute(1.5f), Is.Zero, "a calm");
        Assert.That(MillSails.TurnsAMinute(9f), Is.GreaterThan(MillSails.TurnsAMinute(5f)));
        Assert.That(MillSails.TurnsAMinute(14f), Is.LessThanOrEqualTo(MillSails.Fastest));
        Assert.That(MillSails.TurnsAMinute(24f), Is.Zero, "braked in a storm");
        var stayed = new MillSails(Gusty);
        float before = stayed.Sails(0.0), cap = stayed.Cap(0.0, 270f), most = 0f, capMost = 0f;
        for (int k = 1; k <= 6000; k++)
        {
            float now = stayed.Sails(k * 0.1), faces = stayed.Cap(k * 0.1, 270f);
            float step = Mathf.Repeat(now - before + 1f, 90f) - 1f;
            most = Mathf.Max(most, Mathf.Abs(step));
            Assert.That(step, Is.GreaterThan(-0.01f), $"never back, at {k * 0.1:0.0} s");
            capMost = Mathf.Max(capMost, Mathf.Abs(Mathf.DeltaAngle(cap, faces)));
            before = now;
            cap = faces;
            if (k % 500 != 0) continue;
            var came = new MillSails(Gusty);
            Assert.That(came.Sails(k * 0.1), Is.EqualTo(now), "one who came late");
            Assert.That(came.Cap(k * 0.1, 270f), Is.EqualTo(faces));
        }
        Assert.That(most, Is.LessThan(MillSails.Fastest * 0.6f * 1.3f), "no jump between spans");
        Assert.That(capMost, Is.LessThan(0.5f));
    }

    [Test]
    public void TheCapFacesTheWindAndTheSailsPassOverEveryHead()
    {
        var p = The("windmill");
        var sails = p.place.moving.Single(m => m.name == "sails");
        foreach (float to in new[] { 0f, 70f, 200f })
        {
            var blows = new Vector2(Mathf.Sin(to * Mathf.Deg2Rad), Mathf.Cos(to * Mathf.Deg2Rad)) * 6f;
            var mill = new MillSails(_ => blows);
            float lowest = float.MaxValue;
            for (int k = 0; k < 36; k++)
            {
                int turned = k * 10;
                sails.Placed(turned, m => m.name == "cap" ? mill.Cap(10.0, p.yaw) : turned, out var at, out var turn);
                var hub = p.Stands(at) - p.Stands(new Vector3(p.place.Middle.x, at.y, p.place.Middle.z));
                Assert.That(Vector2.Dot(new Vector2(hub.x, hub.z).normalized, blows.normalized), Is.LessThan(-0.999f), "the sails stand on the side the wind comes from");
                foreach (var s in sails.whole.near)
                    foreach (var q in s.Points()) lowest = Mathf.Min(lowest, (at + turn * q).y);
            }
            Assert.That(lowest, Is.GreaterThan(3f), "over a head at the top of a jump");
        }
    }
}
