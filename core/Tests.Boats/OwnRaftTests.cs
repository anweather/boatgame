// A raft of one's own (B182, OwnRaftPlan): laid beside a player on deep enough water, or at the nearest such water off the shore they stand on, never on the sand, nor on the dock or another raft (B246); two moored along the village dock for a player to take (B215); and each owner keeps their own raft, a second asking gets the same one, none is given twice, the stowed ones first.
using NUnit.Framework;
using UnityEngine;

public class OwnRaftTests
{
    const float Level = 0f;

    static float Beach(Vector2 p) => 2f - 0.1f * p.x;

    [Test]
    public void OnTheSeaItLiesBesideYou()
    {
        Assert.IsTrue(OwnRaftPlan.Where(new Vector2(100f, 0f), new Vector2(0f, 1f), Beach, Level, out var at));
        Assert.AreEqual(OwnRaftPlan.Beside, (at - new Vector2(100f, 0f)).magnitude, 1e-3f);
        Assert.IsTrue(OwnRaftPlan.Afloat(at, Beach, Level));
    }

    [Test]
    public void AshoreItLiesAtTheNearestWaterDeepEnough()
    {
        var feet = new Vector2(-10f, 0f);
        Assert.IsTrue(OwnRaftPlan.Where(feet, new Vector2(0f, 1f), Beach, Level, out var at));
        Assert.IsTrue(OwnRaftPlan.Afloat(at, Beach, Level));
        Assert.That(Beach(at), Is.LessThanOrEqualTo(Level - OwnRaftPlan.Deep));
        Assert.That(at.x, Is.InRange(32f, 34f), "the nearest water 1.2 m deep is 12 m past the shore line at 20 m");
        Assert.That((at - feet).magnitude, Is.LessThan(44.1f));
        TestContext.Out?.WriteLine($"ashore at ({feet.x}, {feet.y}): laid at ({at.x:0.0}, {at.y:0.0}), {(at - feet).magnitude:0.0} m off, the ground {Beach(at):0.00} m");
    }

    [Test]
    public void AskedOnTheDockItLiesClearOfTheDockAndTheMooredRafts()
    {
        static float Deep(Vector2 p) => -4f;
        var dockFrom = new Vector2(0f, 0f);
        var toSea = new Vector2(1f, 0f);
        const float dockLength = 20f, half = 2.3f;
        var moored = new[] { (new Vector2(14f, -3.8f), half), (new Vector2(20f, -6f), half) };
        var feet = new Vector2(18f, 0f);
        bool Clear(Vector2 p) => OwnRaftPlan.ClearOfDock(p, dockFrom, toSea, dockLength, half) && OwnRaftPlan.ClearOfBoats(p, half, moored);
        Assert.IsTrue(OwnRaftPlan.Where(feet, toSea, Deep, Level, out var before));
        Assert.IsFalse(Clear(before), "without the check it lies on the dock or a moored raft, as in the playtest");
        Assert.IsTrue(OwnRaftPlan.Where(feet, toSea, Deep, Level, Clear, out var at));
        Assert.IsTrue(OwnRaftPlan.ClearOfDock(at, dockFrom, toSea, dockLength, half), $"({at.x:0.0}, {at.y:0.0}) off the dock");
        foreach (var (m, h) in moored) Assert.That((at - m).magnitude, Is.GreaterThanOrEqualTo(half + h + OwnRaftPlan.ClearOfOthers), $"({at.x:0.0}, {at.y:0.0}) clear of the raft at ({m.x}, {m.y})");
        Assert.That((at - feet).magnitude, Is.LessThan(20f), "still near");
        TestContext.Out?.WriteLine($"asked on the dock at ({feet.x}, {feet.y}): laid at ({before.x:0.0}, {before.y:0.0}) before, ({at.x:0.0}, {at.y:0.0}) now, {(at - feet).magnitude:0.0} m off");
    }

    [Test]
    public void TheShipIsMooredWhereEverySwingOfHerRopeIsDeepEnoughUnderHerKeel()
    {
        var dockFrom = new Vector2(0f, 0f);
        var toSea = new Vector2(1f, 0f);
        const float dockLength = 20f, length = 28f, beam = 7f, draft = 2.9f;
        static float Shelf(Vector2 p) => 1f - 0.06f * p.x;
        var m = OwnRaftPlan.ShipMooring(dockFrom, toSea, dockLength, length, beam, draft, Shelf, Level);
        float reach = OwnRaftPlan.SwingReach(length, beam), below = Level - OwnRaftPlan.ShipDeep(draft);
        Assert.IsTrue(OwnRaftPlan.DeepAround(m.post, reach, Shelf, below), "deep all round the pile");
        for (float a = 0f; a < 360f; a += 5f)
            for (float r = 0f; r <= reach; r += 1f)
            {
                var p = m.post + new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad)) * r;
                Assert.That(Level - Shelf(p), Is.GreaterThanOrEqualTo(draft + OwnRaftPlan.ShipUnderKeel + OwnRaftPlan.LowestSea - 0.3f), $"water at {a} degrees, {r} m from the pile");
                Assert.IsTrue(OwnRaftPlan.ClearOfDock(p, dockFrom, toSea, dockLength, 0f), $"her swing at {a} degrees, {r} m clear of the dock");
            }
        Assert.That((m.at - m.post).magnitude, Is.EqualTo(OwnRaftPlan.ShipRope + length * 0.5f).Within(1e-3f), "her middle a rope and half her length off the pile");
        Assert.AreEqual(-1f, Vector2.Dot(m.facing, toSea), 1e-4f, "her bow to the pile");
        var deep = OwnRaftPlan.ShipMooring(dockFrom, toSea, dockLength, length, beam, draft, _ => -10f, Level);
        Assert.That(deep.post.x, Is.LessThan(m.post.x), "nearer the dock where it is deep at once");
        TestContext.Out?.WriteLine($"the ship's pile: ({m.post.x:0.0}, {m.post.y:0.0}) on the shelf, ({deep.post.x:0.0}, {deep.post.y:0.0}) in deep water; swing {reach:0.0} m");
    }

    [Test]
    public void TheShipLiesAlongsideHerPierWhereItIsDeepEnoughUnderHerKeelAllAlongHer()
    {
        var dockFrom = new Vector2(0f, 0f);
        var toSea = new Vector2(1f, 0f);
        const float dockLength = 20f, head = 2.6f, length = 28f, beam = 7f, draft = 2.9f;
        static float Shelf(Vector2 p) => 1f - 0.06f * p.x;
        var pier = OwnRaftPlan.ShipPier(dockFrom, toSea, dockLength, head, length, beam, draft, Shelf, Level);
        Assert.IsTrue(pier.deep, "a berth deep enough is found");
        float below = Level - OwnRaftPlan.ShipDeep(draft);
        var m = pier.berth;
        for (float along = -length * 0.5f; along <= length * 0.5f; along += 0.5f)
            for (float across = -beam * 0.5f; across <= beam * 0.5f; across += 0.5f)
                Assert.That(Shelf(m.at + toSea * along + pier.side * across), Is.LessThanOrEqualTo(below + 0.03f * beam), $"under her at {along}, {across}");
        Assert.AreEqual(1f, Vector2.Dot(m.facing, toSea), 1e-4f, "her bow to the sea");
        float aftEnd = Vector2.Dot(m.at - dockFrom, toSea) - length * 0.5f;
        Assert.That(aftEnd, Is.GreaterThanOrEqualTo(dockLength + head + OwnRaftPlan.BerthClearOfHead - 1e-3f), "her stern clear of the dock's head");
        float off = Vector2.Dot(m.at - pier.from, pier.side);
        Assert.AreEqual(OwnRaftPlan.PierWidth * 0.5f + OwnRaftPlan.Fender + beam * 0.5f, off, 1e-3f, "alongside the pier with a fender's room");
        float foot = Vector2.Dot(pier.gangwayFoot - pier.from, pier.side);
        Assert.That(foot, Is.InRange(-OwnRaftPlan.PierWidth * 0.5f, OwnRaftPlan.PierWidth * 0.5f), "the gangway's foot on the pier");
        Assert.That(Vector2.Dot(m.at - pier.from, toSea) + length * 0.5f, Is.LessThanOrEqualTo(pier.length + 1e-3f), "her bow no further out than the pier's end");
        var deep = OwnRaftPlan.ShipPier(dockFrom, toSea, dockLength, head, length, beam, draft, _ => -10f, Level);
        Assert.That(deep.length, Is.LessThan(pier.length), "shorter where it is deep at once");
        TestContext.Out?.WriteLine($"the ship's pier: {pier.length:0} m on the shelf ({deep.length:0} m in deep water); she lies at ({m.at.x:0.0}, {m.at.y:0.0}), the gangway's foot at ({pier.gangwayFoot.x:0.0}, {pier.gangwayFoot.y:0.0})");
    }

    [Test]
    public void FarInlandThereIsNone()
    {
        Assert.IsFalse(OwnRaftPlan.Where(new Vector2(-1000f, 0f), new Vector2(0f, 1f), Beach, Level, out _));
    }

    [Test]
    public void EachKeepsTheirOwn()
    {
        var book = new OwnRaftBook(3);
        Assert.AreEqual(0, book.Take("host"));
        Assert.AreEqual(1, book.Take("client 1"));
        Assert.AreEqual(0, book.Take("host"), "asked again, the same raft");
        Assert.AreEqual(2, book.Take("client 2"));
        Assert.AreEqual(-1, book.Take("client 3"), "none left");
        Assert.AreEqual(1, book.Of("client 1"));
        Assert.AreEqual(-1, book.Take(""));
        book.Set(1, null);
        Assert.AreEqual(1, book.Take("client 3"));
        book.Clear();
        Assert.AreEqual(-1, book.Of("host"));
    }

    [Test]
    public void TheBellBringsTheRaftOfWhoeverRingsItAndNeverAnothers()
    {
        const string host = "player 11", friend = "player 22", third = "player 33";
        var book = new OwnRaftBook(3);
        book.Set(0, host);
        book.Set(1, friend);
        var stowed = new[] { false, false, true };
        var left = new[] { true, true, false };
        int Rings(string who) => book.BroughtTo(who, i => stowed[i], i => left[i]);
        Assert.AreEqual((0, 1, 2), (Rings(host), Rings(friend), Rings(third)), "each their own, and who has none the one that is nobody's");
        left[1] = false;
        Assert.AreEqual(-1, Rings(friend), "somebody is aboard it: not brought, and no other instead");
        stowed[0] = true;
        book.Set(2, third);
        Assert.AreEqual((0, -1, -1), (Rings(host), Rings("player 44"), Rings(null)), "one of the host's lies stowed: nobody else gets it");
    }

    [Test]
    public void WhoseRaftIsWhoseIsTheHostsForAFriendWhoComesLateAndStaysWhenTheHostIsGone()
    {
        const string host = "player 11", friend = "player 22";
        OwnRaftBook hosts = new(5), friends = new(5);
        hosts.Set(0, host);
        friends.Set(0, friend);
        friends.Set(3, "player 77");
        string own = friends.Text;
        friends.Hears(hosts.Text);
        Assert.AreEqual((host, -1, -1), (friends.OwnerOf(0), friends.Of(friend), friends.Of("player 77")), "the host's list, and nothing of one's own world's");
        hosts.Set(1, friend);
        friends.Hears(hosts.Text);
        Assert.AreEqual((0, 1), (friends.Of(host), friends.Of(friend)));
        Assert.AreEqual(1, friends.BroughtTo(friend, _ => true, _ => true), "the host gone, the bell brings the friend's");
        Assert.AreEqual(2, friends.BroughtTo("player 33", _ => true, _ => true), "and the host's to nobody");
        Assert.AreEqual(hosts.Text, friends.Text);
        friends.Hears(own);
        Assert.IsNull(friends.OwnerOf(1));
        Assert.AreEqual((0, "player 77"), (friends.Of(friend), friends.OwnerOf(3)), "one's own again");
        hosts.Clear();
        Assert.Greater(hosts.Text.Length, 0, "a list with nobody on it is told too");
        friends.Hears(hosts.Text);
        Assert.AreEqual(-1, friends.Of(friend));
    }

    [Test]
    public void AskedForARaftTheStowedOnesGoFirst()
    {
        var book = new OwnRaftBook(3);
        Assert.AreEqual(0, book.Take("host", i => i == 0));
        Assert.AreEqual(1, book.Take("client 1", i => i == 0), "none stowed left: a moored one");
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    [TestCase(4)]
    [TestCase(5)]
    [TestCase(6)]
    [TestCase(7)]
    [TestCase(8)]
    public void TwoLieMooredAlongTheVillageDock(int seed)
    {
        var plan = IslandPlan.Home(seed);
        const float width = 2.4f, length = 4f, beam = 2.4f, deep = OwnRaftPlan.MooredDeep;
        var spots = OwnRaftPlan.Moorings(plan.dockFrom, plan.villageWay, plan.dockLength, width, length, beam, plan.Height, 0f);
        Assert.AreEqual(2, spots.Length);
        Assert.Less(OwnRaftPlan.Berth, spots.Length, "the bell's berth is one of them (B255)");
        var way = plan.villageWay.normalized;
        var side = new Vector2(way.y, -way.x);
        foreach (var m in spots)
        {
            var rel = m.at - plan.dockFrom;
            float along = Vector2.Dot(rel, way), across = Vector2.Dot(rel, side);
            bool besideTheHead = along + length * 0.5f > plan.dockLength;
            Assert.That(-across - beam * 0.5f, Is.GreaterThan(besideTheHead ? OwnRaftPlan.HeadHalfWidth : width * 0.5f), "clear of the walk and the head, on the side away from the canoe's yard");
            foreach (var end in new[] { -0.5f, 0.5f })
                foreach (var edge in new[] { -0.5f, 0.5f })
                {
                    float ground = plan.Height(m.at + m.facing * (end * length) + side * (edge * beam));
                    Assert.That(ground, Is.LessThan(-deep), $"afloat at each corner (seed {seed}: {ground:0.00})");
                }
            Assert.That((m.at + m.facing * (length * 0.5f) - m.post).magnitude, Is.LessThan(6f), "the bow within the mooring rope's reach of its post");
            TestContext.Out?.WriteLine($"seed {seed}: moored at {along:0.0} m along the dock of {plan.dockLength:0.0}, {-across:0.0} m off it, the ground {plan.Height(m.at):0.00} m");
        }
        Assert.That((spots[0].at - spots[1].at).magnitude, Is.GreaterThan(length + 1f), "one behind the other along the dock, a metre and more between them");
    }
}
