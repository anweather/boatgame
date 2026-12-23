// The stilt quarter held to what a town needs (docs/design/studies/city-from-ground/quarters/stilt/town/, .claude/skills/make-a-place/town.md) by StiltTown's walks over its boardwalks: fresh water within 100 m of every home, a children's green within 150 m, the market and the landing in reach; every place walked to from the quay; at most five in a household; its works placed and fewer than a third working at home; no lane without a use; its main street and its crossings lit; something tall in sight from nine ways in ten; the works' goods never carried by a green; and nothing of the greens, the water or the marks in a way.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StiltTownTests
{
    static readonly StiltTown town = new(TestGroundVillages.Stilt);

    [Test]
    public void EveryPlaceIsWalkedToFromTheQuay()
    {
        int quay = town.NodeOf(StiltQuarter.Quay);
        foreach (var p in town.plan.places.Where(p => p.kind != StiltPlaceKind.Edge)) Assert.Less(town.Walk(quay, town.At(p.way, p.at)), 250f, p.name);
        foreach (var h in town.homes) Assert.Less(town.Walk(quay, h.node), 250f, h.name);
    }

    [Test]
    public void WaterAGreenTheMarketAndTheLandingAreNearEveryHome()
    {
        foreach (var (home, water, green, market, work, landing) in town.Table())
        {
            Assert.LessOrEqual(water, StiltTown.WaterWithin, $"{home}: water");
            Assert.LessOrEqual(green, 150f, $"{home}: a green");
            Assert.LessOrEqual(market, 200f, $"{home}: the market");
            Assert.LessOrEqual(work, 250f, $"{home}: work");
            Assert.LessOrEqual(landing, 250f, $"{home}: the landing");
        }
    }

    [Test]
    public void AHouseholdIsFiveAtMostAndFewerThanAThirdWorkAtHome()
    {
        foreach (var h in town.homes) Assert.LessOrEqual(h.people, h.building.kit == StiltTownKit.LongHouse ? 15 : 5, h.name);
        Assert.Less(town.WorkingAtHome, 1f / 3f);
        foreach (var h in town.homes) Assert.IsTrue(h.work is StiltTown.AtHome or StiltTown.OutByCanoe || town.Has(h.work), $"{h.name} works at {h.work}");
    }

    [Test]
    public void EveryWayIsUsedAndTheMainStreetLeads()
    {
        var used = new[] { StiltHour.Dawn, StiltHour.Noon, StiltHour.Dusk }.Select(town.Used).ToArray();
        float Most(StiltWay w) => used.Max(u => town.nodes.Select((n, i) => n.way == w ? u[i] : 0f).Max());
        foreach (var w in town.plan.ways.Where(w => w.name != StiltQuarter.Stage)) Assert.Greater(Most(w), 5f, $"nobody walks {w.name}");
        var narrow = town.plan.ways.Where(w => w.half < 1f).ToList();
        float main = town.plan.ways.Where(StiltTown.Main).Max(Most);
        foreach (var w in narrow) Assert.Less(Most(w), main * 0.5f, w.name);
    }

    [Test]
    public void TheWaysAreLitAfterDarkAndSomethingTallIsInSight()
    {
        var lamps = town.Lamps(TestGroundVillages.Plan(StiltQuarter.Key));
        foreach (var w in town.plan.ways)
        {
            var (lit, gap) = town.Lit(w, lamps);
            Assert.LessOrEqual(gap, 8f, $"{w.name} is dark for {gap:0} m");
            Assert.GreaterOrEqual(lit, 0.65f, w.name);
        }
        foreach (var (at, a, b) in town.Crossings()) Assert.IsTrue(lamps.Any(l => Vector2.Distance(new Vector2(l.x, l.z), at) < 9f), $"no lamp where {a} meets {b}");
        Assert.GreaterOrEqual(town.Seen().any, 0.9f);
    }

    [Test]
    public void TheWorksGoodsPassNoGreen()
    {
        foreach (var works in new[] { "the canoe yard", "the smokehouse", "the bark tannery" })
        {
            var way = town.Path(town.NodeOf(works), town.NodeOf("the east store"));
            Assert.Greater(way.Count, 10, works);
            foreach (int n in way)
            {
                Assert.IsTrue(town.nodes[n].way.half >= 1.6f, $"{works}: carried down {town.nodes[n].way.name}");
                foreach (var g in town.plan.places.Where(p => p.kind == StiltPlaceKind.Green)) Assert.Greater(Vector2.Distance(g.at, new Vector2(town.nodes[n].at.x, town.nodes[n].at.z)), 20f, $"{works}: past {g.name}");
            }
        }
    }

    [Test]
    public void NothingOfTheTownStandsInAWay([Values(StiltQuarter.Key, StiltQuarter.LowKey)] string key)
    {
        foreach (var (recipe, corner, _) in TestGroundVillages.Plan(key).pieces.Where(p => p.recipe.type is "crocodile fence" or "mark" or "sea mark" or "rolling log" or "play raft" or "floating garden" or "lime kiln" or "garden bed" or "children's hut" or "rope swing"))
            foreach (var s in recipe.near)
            {
                s.Bounds(out var lo, out var hi);
                var at = (lo + hi) * 0.5f + corner;
                foreach (var w in town.plan.ways)
                    if (w.Nearest(new Vector2(at.x, at.z), out float t) < w.half - 0.05f && lo.y + corner.y < w.At(t).level + 2.1f && hi.y + corner.y > w.At(t).level + 0.05f) Assert.Fail($"{recipe.type} at {at.x:0.0}, {at.z:0.0} on {w.name}");
            }
    }
}
