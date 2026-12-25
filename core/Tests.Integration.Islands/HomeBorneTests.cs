// What bears each thing at home: every part of the home village as it is made, its houses and what is in them, what stands between them and the goods laid out at the stall, touches something that touches something that stands on the ground (points along every face, in cells of Cell); and what leans on a wall has its head at the wall's face and nothing of it through. On the evening of 24 December the canoes ashore had lost their hulls and their thwarts and paddles hung in the air, bushes hung over the sand by the beach and a broom stood through a wall.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HomeBorneTests
{
    const float Cell = 0.1f, Small = 3f, GroundWithin = 0.06f;
    static readonly string[] OfItself = { "boats at the dock", HomeVillageWorks.NetFloats, "flame tree" };

    static readonly (int x, int y, int z)[] Beside = (from x in new[] { 0, -1, 1 } from y in new[] { 0, -1, 1 } from z in new[] { 0, -1, 1 } where x * x + y * y + z * z < 3 select (x, y, z)).ToArray();

    sealed class Item
    {
        public string of, look;
        public Vector3 at;
        public int root;
        public bool borne;
        public float size;
    }

    sealed class Borne
    {
        public readonly List<Item> items = new();
        readonly Dictionary<(int, int, int), int> cells = new();
        readonly Dictionary<(int, int), float> grounds = new();
        readonly HomeVillagePlan plan;
        (int, int, int) lastCell;
        int lastItem = -1;

        public Borne(HomeVillagePlan plan) => this.plan = plan;

        float Ground(Vector3 p)
        {
            var c = (Mathf.RoundToInt(p.x * 4f), Mathf.RoundToInt(p.z * 4f));
            return grounds.TryGetValue(c, out float g) ? g : grounds[c] = plan.Ground(new Vector2(c.Item1 * 0.25f, c.Item2 * 0.25f));
        }

        public int Root(int i)
        {
            while (items[i].root != i) i = items[i].root = items[items[i].root].root;
            return i;
        }

        void Join(int a, int b)
        {
            a = Root(a);
            b = Root(b);
            if (a == b) return;
            items[b].root = a;
            items[a].borne |= items[b].borne;
        }

        void Point(int item, Vector3 p)
        {
            var c = (Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell), Mathf.FloorToInt(p.z / Cell));
            if (lastItem == item && lastCell == c) return;
            (lastItem, lastCell) = (item, c);
            if (!items[Root(item)].borne && p.y <= Ground(p) + GroundWithin) items[Root(item)].borne = true;
            if (cells.TryGetValue(c, out int here) && here == item) return;
            foreach (var (x, y, z) in Beside)
                if (cells.TryGetValue((c.Item1 + x, c.Item2 + y, c.Item3 + z), out int o) && o != item) Join(o, item);
            cells[c] = item;
        }

        void Face(int item, Vector3 a, Vector3 b, Vector3 c)
        {
            int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max((b - a).magnitude, Mathf.Max((c - a).magnitude, (c - b).magnitude)) / Cell), 1, 200);
            for (int i = 0; i <= n; i++)
                for (int j = 0; j <= n - i; j++) Point(item, a + (b - a) * ((float)i / n) + (c - a) * ((float)j / n));
        }

        int New(string of, string look, Vector3 at, float size)
        {
            items.Add(new Item { of = of, look = look, at = at, size = size, root = items.Count });
            return items.Count - 1;
        }

        public void Lay(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored, string of)
        {
            foreach (var s in r.near.Concat(r.within))
            {
                var one = new KitRecipe("plain", "one", BuildingRole.Street, true, r.frontage, r.depth, 1);
                one.near.Add(s);
                var m = new KitMesh();
                m.Add(one, corner, turn, mirrored);
                int id = New(of, s.look + " " + s.shape, corner + turn * s.at, s.size.magnitude);
                foreach (var k in m.skins)
                    for (int i = 0; i < k.triangles.Count; i += 3) Face(id, k.vertices[k.triangles[i]], k.vertices[k.triangles[i + 1]], k.vertices[k.triangles[i + 2]]);
            }
            foreach (var g in r.grown.Where(g => g.shown != GrownShown.Plain))
                for (int i = 0; i < g.triangles.Count; i += 3)
                {
                    Vector3 P(int k)
                    {
                        var v = g.vertices[g.triangles[i + k]];
                        return corner + turn * (mirrored ? new Vector3(r.frontage - v.x, v.y, v.z) : v);
                    }
                    Vector3 a = P(0), b = P(1), c = P(2);
                    Face(New(of, g.look, a, (b - a).magnitude + (c - a).magnitude), a, b, c);
                }
        }

        public List<string> Hanging() => Enumerable.Range(0, items.Count).GroupBy(Root).Where(g => !items[g.Key].borne && !OfItself.Contains(items[g.Key].of) && g.Sum(i => items[i].size) >= Small).Select(g =>
        {
            var low = g.OrderBy(i => items[i].at.y).First();
            var l = plan.site.Local(new Vector2(items[low].at.x, items[low].at.z));
            return $"{items[g.Key].of}: {g.Count()} parts at {l.x:0.0} {l.y:0.0}, {items[low].at.y - Ground(items[low].at):0.00} m up: {string.Join(", ", g.Select(i => items[i].look).Distinct().Take(5))}";
        }).ToList();
    }

    static HomeVillagePlan plan;
    static bool madeWas, tradedWas;

    [OneTimeSetUp]
    public void Made()
    {
        (madeWas, tradedWas) = (HomeVillageLaid.Made, HomeVillageWorks.Traded);
        HomeVillageLaid.Made = HomeVillageWorks.Traded = true;
        plan = HomeVillageLaid.PlanOf(IslandPlan.MakeHome(1));
        HomeVillageMade.Hand(() => plan, null);
    }

    [OneTimeTearDown]
    public void AsItWas() => (HomeVillageLaid.Made, HomeVillageWorks.Traded) = (madeWas, tradedWas);

    static Borne Village(params string[] without)
    {
        var all = new Borne(plan);
        var made = HomeVillageMade.Settlement(plan);
        foreach (var b in made.buildings)
        {
            var r = SettlementKinds.Make(b, CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z))));
            var at = CottageDress.Corner(b);
            all.Lay(r, new Vector3(at.x, b.floor, at.y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored, b.seed < 0 ? "the sail house" : plan.huts[b.seed].name);
        }
        foreach (var (r, corner, turn) in made.pieces)
            if (r.type != "petals" && !without.Contains(r.type)) all.Lay(r, corner, Quaternion.Euler(0f, turn, 0f), false, r.type);
        var stall = VillageTrade.Stall(plan);
        var sale = TradeThings.New("the stall's goods");
        TradeThings.ForSale(sale, new[] { HomeStall.Sail, AskPlaces.CoconutGood, AskPlaces.FishGood, RaftEarned.RackGood, RaftEarned.ShelterGood }.Select(g => new StallOffer(g, 1, 3, 0)).ToList(), 0, VillageTrade.Laid(plan, stall, TradePlaces.Trading));
        all.Lay(sale, stall.at, stall.Way, false, "the stall's goods");
        return all;
    }

    [Test]
    public void EveryCanoeOnTheShoreHasItsHull()
    {
        var made = HomeVillageMade.Settlement(plan);
        foreach (var s in plan.shore.Where(s => s.kind == HomeShoreKind.Canoe))
        {
            var r = made.pieces.First(p => p.recipe.type == s.name).recipe;
            var hull = r.grown.SelectMany(g => g.vertices).ToList();
            Assert.IsNotEmpty(hull, s.name);
            Assert.Greater(new Vector2(hull.Max(v => v.x) - hull.Min(v => v.x), hull.Max(v => v.z) - hull.Min(v => v.z)).magnitude, s.lng * 0.9f, s.name);
        }
    }

    [Test]
    public void EveryThingAtHomeIsBorneByWhatStandsOnTheGround() => Assert.IsEmpty(Village().Hanging());

    [Test]
    public void TheStallsGoodsAreMissedWithoutTheStallThatBearsThem() => Assert.IsNotEmpty(Village("the stall").Hanging().Where(h => h.StartsWith("the stall's goods")));

    [Test]
    public void WhatLeansOnAWallTouchesItAndDoesNotGoThroughIt()
    {
        var bad = new List<string>();
        int leant = 0;
        foreach (var t in plan.things.Where(t => t.lean > 0f && t.onWall))
        {
            var h = plan.huts[t.hut];
            var r = new KitRecipe("plain", "leant", BuildingRole.Street, true, 0f, 0f, 0);
            ThingPieces.Put(r, ThingKit.Make(t.kind, t.variation, true), new Vector3(t.at.x, t.y, t.at.y), Quaternion.Euler(0f, t.turn, 0f) * Quaternion.Euler(0f, 0f, t.lean));
            var m = new KitMesh();
            m.Add(r, Vector3.zero, Quaternion.identity);
            var points = m.skins.SelectMany(k => k.vertices).Select(v => new Vector2(v.x, v.z)).ToList();
            float least = points.Min(p => t.inside ? -h.Outside(p) : h.Outside(p));
            leant++;
            if (h.form == HomeForm.Shed) least = points.Min(p => h.posts.Min(q => (q - p).magnitude)) - 0.05f;
            if (least < 0f || least > 0.2f) bad.Add($"{t.kind} of {h.name}, {t.why}: {least:0.00} m from the wall");
        }
        Assert.Greater(leant, 2);
        Assert.IsEmpty(bad);
    }
}
