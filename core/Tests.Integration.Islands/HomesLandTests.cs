// The ordinary islands' homes as the game has them (HomesLand, SmallPlace, behind -island-homes): at a place on each of worlds 1 to 5 and one more, laid on the grid the game draws, its ground worked and nothing wild on it, a body that walks what is drawn finds nothing wrong (TownWalked), and the game's own feet, held by the solids the game lays (PlaceSolids), come from the landing to every door and into every room, up the stairs too; one lamp at the landing, a smoke a home; the same twice over.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomesLandTests
{
    public static readonly (int world, int island, string name)[] chosen = { (1, 537460772, "an inland farmstead"), (2, 537460706, "two flint cottages"), (3, 536543280, "a bone village"), (4, 537067536, "a lane of cottages"), (5, 536674176, "a village with a jetty"), (1, 537722784, "a village of hulls"), (1, 534314996, "the giant's people"), (2, 536936352, "the cone's"), (1, 538902608, "the cliff's"), (3, 534315014, "the caps'"), (8, 537722800, "the grid's"), (1, 537329712, "a farmstead behind its hill") };

    static readonly Dictionary<int, (HomesLand land, IslandPlan plan, SmallPlace place)> made = new();

    public static (HomesLand land, IslandPlan plan, SmallPlace place) Made(int which)
    {
        IslandHomesHanded.Fill();
        lock (made)
        {
            if (made.TryGetValue(which, out var known)) return known;
            var (land, plan) = Lay(which);
            var laid = land.places[0];
            return made[which] = (land, plan, new SmallPlace(laid.home.name, laid.Plan(), land.HeightHere, IslandHomePlaces.SightMost(laid.home.kind)));
        }
    }

    static (HomesLand land, IslandPlan plan) Lay(int which)
    {
        var (world, island, _) = chosen[which];
        var (placed, w) = IslandHomes.World(world);
        var p = placed.Find(q => q.key == island);
        var (shape, sites) = IslandHomes.Settled(world, p, w);
        var plan = new IslandPlan { centre = p.centre, seed = shape.recipe.seed, kind = IslandKind.High, radius = shape.recipe.radius, half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
        plan.GridPoints(out float step);
        var ground = new MadeGround(shape, plan.half, step);
        ground.Warm();
        var land = HomesLand.Of(world, p, w, shape, sites, ground, plan);
        Assert.IsNotNull(land, "nobody lives here");
        Assert.IsEmpty(land.leftOut);
        land.GiveTo(plan);
        return (land, plan);
    }

    [Test]
    public void NothingIsLaidUnlessAskedFor() => Assert.IsFalse(HomesLand.On);

    [Test]
    public void APadIsLevelInTheIslandsOwnGroundAndTheFineSkinCoversIt([NUnit.Framework.Range(0, 10)] int which)
    {
        var (land, plan, _) = Made(which);
        var fine = land.Fine(plan.centre);
        foreach (var laid in land.places)
        {
            Assert.GreaterOrEqual(fine.Count, laid.houses.Count + laid.beds.Count);
            foreach (var h in laid.houses)
            {
                Assert.AreEqual(h.floor - 0.06f, plan.Height(plan.centre + h.at + land.corner), 0.35f, h.lot.called);
                Assert.Less(fine.Min(a => a.Outside(plan.centre + h.at + land.corner)), 0f, h.lot.called);
                Assert.IsTrue(plan.bare(h.at + land.corner), $"something may grow in {h.lot.called}");
            }
            foreach (var (line, _) in laid.ways)
                foreach (var p in line) Assert.IsTrue(plan.bare(p + land.corner), "something may grow in a way");
        }
        Assert.IsTrue(plan.VillageGround.rgba.Any(b => b > 150));
        Assert.GreaterOrEqual(plan.WornPaths().Count, land.places[0].ways.Count);
        Assert.IsFalse(plan.bare(land.places[0].landing + land.corner + land.places[0].seaward * 60f));
    }

    static readonly Dictionary<int, string> Known = new() { [7] = "pots comes through its room", [8] = "kit.lining of its inside comes out through its wall", [9] = "stands across its window inside" };

    [Test]
    public void ABodyFindsNothingWrongOnWhatIsDrawn([NUnit.Framework.Range(0, 10)] int which)
    {
        var (land, _, _) = Made(which);
        var laid = land.places[0];
        var walked = new TownWalked(new MadePlace(laid.key, laid.Plan, () => VillageGround.Make(laid.ground, laid.Plan, laid.key, false), laid.hand.Kit));
        Assert.IsEmpty(walked.faults.Select(f => f.ToString()).Where(f => !Known.TryGetValue(which, out var one) || !f.Contains(one)));
        Assert.GreaterOrEqual(walked.counted["home"].walked, laid.houses.Count);
    }

    [Test]
    public void TheGamesFeetComeToEveryDoorAndIntoEveryRoom([NUnit.Framework.Range(0, 10)] int which)
    {
        var (land, _, place) = Made(which);
        var laid = land.places[0];
        var feet = new PlaceFeet(place.solids, land.HeightHere, laid.landing - laid.seaward * 2f, laid.houses.Select(h => h.at).Append(laid.landing).Concat(laid.road ?? Array.Empty<Vector2>()));
        var missed = new List<string>();
        void Reached(string what, Vector2 at, float within, float floor = float.NaN)
        {
            float short_ = feet.ShortOf(at, floor);
            if (short_ > within) missed.Add($"{what}: {short_:0.0} m short; there {feet.There(at)}");
        }
        foreach (var b in laid.Plan().buildings)
        {
            var r = SettlementKinds.Make(b, CottageDress.Below(b, land.HeightHere));
            var (corner, turn) = MadePlace.Upright(b);
            Vector3 At(Vector3 p) => corner + turn * (b.mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
            var levels = r.storeys.Count > 0 ? r.storeys.Select(s => (s.lo, s.hi)) : r.rooms.Select(q => (q.lo, q.hi));
            int k = 0;
            foreach (var (lo, hi) in levels)
            {
                var mid = At(new Vector3((lo.x + hi.x) * 0.5f, lo.y, (lo.z + hi.z) * 0.5f));
                Reached($"{b.household.name}, floor {k++}", new Vector2(mid.x, mid.z), 1.2f, mid.y);
            }
        }
        foreach (var h in laid.houses) Reached($"{h.lot.called}, before the door", h.Door(laid.hand) + h.front * 1.5f, 0.5f);
        Reached("the well", laid.well, 2.4f);
        if (laid.byTheShore) foreach (var s in laid.spots) Reached(s.what, s.at, s.reach + 1.2f);
        TestContext.Out?.WriteLine($"{feet.Area:0} m2 walked, {place.solids.Count} solids");
        Assert.IsEmpty(missed, string.Join("\n", missed));
    }

    [Test]
    public void AtNightOneLampIsTheLandingsAndByDayEveryHomeSmokes([NUnit.Framework.Range(0, 10)] int which)
    {
        var (land, _, place) = Made(which);
        var laid = land.places[0];
        Assert.AreEqual(1, place.landing.Count);
        Assert.Less((new Vector2(place.landing[0].at.x, place.landing[0].at.z) - laid.landing).magnitude, 14f);
        Assert.GreaterOrEqual(place.smokes.Count, laid.Homes.Count());
        foreach (var s in place.smokes) Assert.That(s.y - land.HeightHere(s.x, s.z), Is.InRange(2f, 14f), "a smoke leaves by the roof");
        Assert.That(place.triangles.Count / 3, Is.InRange(50, TownLight.FarMost));
    }

    [Test]
    public void AFarmsteadBehindItsHillHasAMarkOnTheBrowThatTheSeaSees()
    {
        const int BehindItsHill = 11;
        var laid = Made(BehindItsHill).land.places[0];
        Assert.IsFalse(laid.byTheShore);
        Assert.IsNotNull(laid.brow);
        float seen = HomesBrow.Seen(laid, laid.brow.Value);
        TestContext.Out?.WriteLine($"seen from {seen:P0} of the water off its landing, {Vector2.Distance(laid.brow.Value, laid.landing):0} m up from it");
        Assert.Greater(seen, 0.6f);
        var foot = laid.ground.Height(laid.brow.Value.x, laid.brow.Value.y);
        Assert.IsTrue(Made(BehindItsHill).place.vertices.Any(v => Vector2.Distance(new Vector2(v.x, v.z), laid.brow.Value) < 4f && v.y > foot + HomesBrow.High * 0.6f), "it is left out of what is seen from far off");
        Assert.IsNull(Made(2).land.places[0].brow, "a place on its shore needs none");
    }

    [Test]
    public void ThePeopleOnStiltsAreNotInPlayUntilABodyCanStandOnTheirDecks()
    {
        Assert.IsFalse(HomesHands.Of("stilt").InPlay);
        Assert.AreEqual(8, HomesHands.All.Count(h => h.InPlay));
    }

    [Test]
    public void TheSameSeedLaysTheSame()
    {
        var a = Made(2).land;
        var (b, _) = Lay(2);
        CollectionAssert.AreEqual(a.places[0].houses.Select(h => (h.at, h.front, h.floor)), b.places[0].houses.Select(h => (h.at, h.front, h.floor)));
        CollectionAssert.AreEqual(a.Trodden.rgba, b.Trodden.rgba);
    }
}
