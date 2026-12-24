// The trails that lead to a view (D35, D36, -trails-to-views, TrailsToViews): the near isle's goes on past the tern to a seat, and the raft on the far reef is seen from there and not from the landing, the way in or the path before its end; about one ordinary island in three has one, each gives away something big enough to notice that the landing and the water did not show, and with the switch off nothing of it is there.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class TrailsToViewsTests
{
    static NearIsleLaid with, without;
    static List<PalmGroves.Palm> palms;
    static List<(PlacedIsland isle, IslandShape shape, IslandGrowth growth, ViewTrail trail)> ordinary;

    [OneTimeSetUp]
    public void Laid()
    {
        Assert.IsFalse(TrailsToViews.On, "off unless asked for");
        without = new NearIsleLaid();
        _ = without.Plan;
        TrailsToViews.On = true;
        with = new NearIsleLaid();
        NearVillageMade.Hand(() => with.Plan, null, null, null);
        palms = with.Palms(1).ToList();
        var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1));
        var sites = WorldSites.Make(1, placed);
        ordinary = placed.Where(p => sites.GrantOf(p) != SiteGrant.City).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Take(40).AsParallel().AsOrdered().Select(p =>
        {
            var (shape, on) = IslandsKeptInTheCore.Settled(1, p, sites);
            var growth = IslandGrowth.For(shape, on, 1, WorldSites.WeatherFrom(1));
            var trail = ViewTrails.Of(1, p, sites, placed, shape, growth, _ => false, null);
            return (p, shape, growth, trail);
        }).ToList();
    }

    [OneTimeTearDown]
    public void GiveBack()
    {
        TrailsToViews.On = false;
        NearIsleGround.Fill();
        NearVillageMade.Hand(() => NearIsleGround.Made.Plan, NearIsleGround.Made, null, null);
    }

    static float Ground(Vector2 site) => with.Plan.Ground(with.Plan.site.At(site.x, site.y));

    static Vector2 Near(Vector2 site) => with.Plan.site.At(site.x, site.y);

    static bool Hides(PalmGroves.Palm palm, Vector2 p, float line)
    {
        float up = line - with.Plan.Ground(palm.Foot), off = (p - palm.Crown).magnitude;
        return off < CrownReach && up < palm.height + 0.5f - 0.35f * off && up > palm.height - 1.2f - 0.55f * off || (p - Vector2.Lerp(palm.Foot, palm.Crown, up / palm.height)).magnitude < 0.25f && up < palm.height;
    }

    const float CrownReach = 3.2f;

    static bool Sees(Vector2 from, float eye, Vector2 to, float top, bool trees)
    {
        Vector2 a = Near(from), b = Near(to);
        float run = (b - a).magnitude;
        for (float t = 1f; t < run - 8f; t += 1f)
        {
            var p = Vector2.Lerp(a, b, t / run);
            float line = Mathf.Lerp(eye, top, t / run);
            if (with.Plan.Ground(p) > line) return false;
            if (trees && palms.Exists(o => Hides(o, p, line))) return false;
        }
        return true;
    }

    const float Flag = TrailPieces.MastHigh;

    [Test]
    public void OffNothingOfItIsThere()
    {
        Assert.IsFalse(without.Plan.ways.Exists(w => w.name == NearIsleTrail.Way));
        Assert.IsTrue(with.Plan.ways.Exists(w => w.name == NearIsleTrail.Way));
        Assert.AreEqual(without.Plan.ways.Count + 1, with.Plan.ways.Count);
        TrailsToViews.On = false;
        try
        {
            Assert.IsFalse(NearVillageMade.Settlement(without.Plan).pieces.Exists(p => p.recipe.type == TrailPieces.Wreck));
        }
        finally
        {
            TrailsToViews.On = true;
        }
        Assert.AreEqual(1, NearVillageMade.Settlement(with.Plan).pieces.Count(p => p.recipe.type == TrailPieces.Wreck));
    }

    [Test]
    public void ItsPathIsWalkedAndNoPalmStandsInIt()
    {
        var line = with.Plan.ways.Single(w => w.name == NearIsleTrail.Way).line;
        for (int k = 1; k < line.Length; k++) Assert.LessOrEqual(Mathf.Abs(with.Plan.Ground(line[k]) - with.Plan.Ground(line[k - 1])), HillPath.Walkable * (line[k] - line[k - 1]).magnitude + 0.02f, $"at {with.Plan.site.Local(line[k])}");
        foreach (var p in palms) Assert.Greater(line.Min(q => (q - p.Foot).magnitude), 0.8f, $"a palm in the path at {with.Plan.site.Local(p.Foot)}");
        Assert.Less((with.Plan.site.Local(line[^1]) - NearIsleTrail.Seat).magnitude, 5f);
    }

    [Test]
    public void NothingSolidStandsInItsPathAndItCostsLittle()
    {
        var made = NearVillageMade.Settlement(with.Plan);
        var line = with.Plan.ways.Single(w => w.name == NearIsleTrail.Way).line;
        var solids = NearSolids.Of(with.Plan, made);
        foreach (var q in line.Take(line.Length - 2))
            foreach (var s in solids) Assert.IsFalse(s.Holds(new Vector3(q.x, with.Plan.Ground(q) + 0.9f, q.y), 0.25f), $"{s.what} at {with.Plan.site.Local(q)}");
        Assert.IsTrue(solids.Exists(s => s.what == TrailPieces.Wreck), "she is stood on");
        TownLight Light(SettlementPlan p, NearIsleLaid on) => new(p, (x, z) => on.Plan.Ground(new Vector2(x, z)), NearVillageMade.SightMost);
        TrailsToViews.On = false;
        var plain = NearVillageMade.Settlement(without.Plan);
        TrailsToViews.On = true;
        int[] Counts(TownLight t, NearIsleLaid on, Vector2 at)
        {
            var p = on.Plan.site.At(at.x, at.y);
            var eye = new Vector3(p.x, on.Plan.Ground(p) + 1.6f, p.y);
            return new[] { t.groups.Sum(g => g.Triangles(g.LevelFrom(eye))) };
        }
        TownLight a = Light(plain, without), b = Light(made, with);
        foreach (var (name, at) in new[] { ("the village's fire", Vector2.zero), ("the second bend", new Vector2(-6f, -165f)), ("the seat", NearIsleTrail.Seat) })
            TestContext.Out?.WriteLine($"{name}: {Counts(a, without, at)[0]} triangles all round without, {Counts(b, with, at)[0]} with; palms {without.Palms(1).Count} and {palms.Count}");
        Assert.Less(Counts(b, with, Vector2.zero)[0], Counts(a, without, Vector2.zero)[0] * 1.1f);
    }

    [Test]
    public void TheRaftIsSeenFromTheSeatAndFromNowhereACrewHasBeen()
    {
        float reef = Ground(NearIsleTrail.RaftAt);
        Assert.That(reef, Is.InRange(-1f, -0.1f), "it lies on the reef");
        Assert.IsTrue(Sees(NearIsleTrail.Seat, Ground(NearIsleTrail.Seat) + 1.2f, NearIsleTrail.RaftAt, 2f, true), "sitting, the whole of her");
        foreach (var from in new[] { new Vector2(0f, 60f), new Vector2(0f, 120f), new Vector2(60f, 300f), new Vector2(-200f, 1200f), new Vector2(0f, 3000f), new Vector2(150f, 5000f) })
            Assert.IsFalse(Sees(from, Outlook.BoatEye, NearIsleTrail.RaftAt, Flag, false), $"from the water at {from}");
        Assert.IsFalse(Sees(new Vector2(0f, 40f), Ground(new Vector2(0f, 40f)) + 1.6f, NearIsleTrail.RaftAt, Flag, false), "from the landing");
        int seen = 0, all = 0;
        for (int k = 1; k < NearIsleTrail.Path.Length - 2; k++)
            for (int s = 0; s < 4; s++, all++)
            {
                var p = Vector2.Lerp(NearIsleTrail.Path[k], NearIsleTrail.Path[k + 1], s / 4f);
                if (!Sees(p, Ground(p) + 1.6f, NearIsleTrail.RaftAt, 6f, true)) continue;
                seen++;
                TestContext.Out?.WriteLine($"seen from {p}");
            }
        TestContext.Out?.WriteLine($"her deck and half her mast are seen from {seen} of {all} places on the path before its end");
        Assert.LessOrEqual(seen / (float)all, 0.3f);
    }

    [Test]
    public void AboutOneIslandInThreeHasOneAndEachGivesSomethingAway()
    {
        var had = ordinary.Where(o => o.trail != null).ToList();
        foreach (var o in had) TestContext.Out?.WriteLine($"{o.isle.key} {o.shape.recipe.biome.id}: {o.trail.Line()}");
        Assert.That(had.Count / (float)ordinary.Count, Is.InRange(0.2f, 0.45f));
        Assert.GreaterOrEqual(had.Select(o => o.trail.goal).Distinct().Count(), 2);
        foreach (var (_, _, growth, t) in had)
        {
            Assert.GreaterOrEqual(t.tall, ViewTrails.IsleTall);
            Assert.GreaterOrEqual(t.wide, ViewTrails.IsleWide);
            Assert.LessOrEqual(t.seenFrom, ViewTrails.HiddenShare);
            Assert.GreaterOrEqual(t.climbs, ViewTrails.LeastClimb);
            Assert.IsTrue(ViewTrails.Kept(t).Any(k => (k.at - t.seat).sqrMagnitude < 0.01f));
            float h = growth.Height(t.at);
            if (t.goal == TrailGoal.Raft) Assert.That(h, Is.InRange(ViewTrails.RaftDeep, ViewTrails.RaftShallow));
            if (t.goal == TrailGoal.Canoe) Assert.That(h, Is.InRange(ViewTrails.CanoeLow, ViewTrails.CanoeHigh));
        }
    }

    [Test]
    public void ATrailIsLaidLightAndItsSeatIsSatOn()
    {
        foreach (var o in ordinary.Where(o => o.trail is { goal: TrailGoal.Raft or TrailGoal.Canoe }).Take(3))
        {
            var place = TrailLaid.Place(o.trail, o.growth.Height, 24000);
            var seat = place.plan.pieces.Single(p => p.recipe.type == TrailPieces.View).recipe;
            Assert.AreEqual(1, seat.rests.Count);
            Assert.AreEqual(o.trail.faces, Mathf.Repeat(seat.rests[0].facing, 360f), 0.5f);
            Assert.AreEqual(TrailPieces.SeatHigh, seat.rests[0].at.y - o.growth.Height(o.trail.seat), 0.01f);
            Assert.IsTrue(place.solids.Any(s => s.what == TrailPieces.View));
            int most = Enumerable.Range(0, 5).Max(l => place.town.groups.Sum(g => g.Triangles(l)));
            TestContext.Out?.WriteLine($"{o.trail.goal}: {place.solids.Count} solids, {most} triangles at the most, {place.triangles.Count / 3} far off");
            Assert.Less(most, 60000);
        }
    }
}
