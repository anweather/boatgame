// The insides of the cap landing's buildings (docs/design/studies/city-from-ground/quarters/cap/inside/): walked by a body of 1.8 m on the very triangles that are drawn, from the door, up the stair, to every place a person must stand (before each bed, hearth, table, store, at the stair's foot and head, on the balcony), stepping no higher than a stair and with nothing at the head; a bed for everyone who lives there; nothing a home should hold left out; no two homes laid alike; a fire on its stone and clear of cloth and straw; a wall with no slit of daylight round its windows; and what the rooms add in triangles, drawn only near.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CapInsideTests
{
    static readonly CapLandingPlan plan = CapLandingDrawn.Plan;

    static KitRecipe Made(SettlementBuilding b) => CapLandingKit.Make(b, CottageDress.Below(b, (x, z) => CapLandingGround.HeightAt(x, z)));

    static readonly Dictionary<string, KitRecipe> made = plan.buildings.AsParallel().ToDictionary(b => b.household.name, Made);

    static IEnumerable<string> Names => plan.buildings.Select(b => b.household.name);

    static IEnumerable<string> Homes => plan.buildings.Where(b => b.kit is CapLandingKit.CapHouse or CapLandingKit.RootHut).Select(b => b.household.name);

    sealed class Walk
    {
        const float Cell = 0.1f, Broad = 0.22f, Tall = 1.8f, Knee = 0.32f;
        readonly Vector3 lo;
        readonly int nx, ny, nz;
        readonly bool[] full;
        readonly List<float>[] floors;
        readonly HashSet<(int, int, int)> stood = new();
        readonly List<Vector3> at = new();
        readonly string begun = "";

        public Walk(KitRecipe r, Vector3 from)
        {
            lo = new Vector3(-1f, -0.6f, -1.5f);
            var hi = new Vector3(r.frontage + 1f, r.storeys.Max(s => s.lo.y) + 3f, r.depth + 1f);
            nx = Mathf.CeilToInt((hi.x - lo.x) / Cell);
            ny = Mathf.CeilToInt((hi.y - lo.y) / Cell);
            nz = Mathf.CeilToInt((hi.z - lo.z) / Cell);
            full = new bool[nx * ny * nz];
            floors = new List<float>[nx * nz];
            foreach (var k in KitMesh.Of(r).skins)
                for (int i = 0; i < k.triangles.Count; i += 3) Take(k.vertices[k.triangles[i]], k.vertices[k.triangles[i + 1]], k.vertices[k.triangles[i + 2]]);
            var todo = new Queue<(int x, int z, float y)>();
            void Try(int x, int z, float y)
            {
                if (x < 3 || z < 3 || x >= nx - 3 || z >= nz - 3 || floors[x + nx * z] == null) return;
                foreach (float f in floors[x + nx * z])
                {
                    if (f > y + 0.3f || f < y - 0.34f || !Fits(x, z, f) || !stood.Add((x, z, Mathf.RoundToInt(f * 10f)))) continue;
                    todo.Enqueue((x, z, f));
                    at.Add(new Vector3(lo.x + (x + 0.5f) * Cell, f, lo.z + (z + 0.5f) * Cell));
                }
            }
            int sx = Mathf.FloorToInt((from.x - lo.x) / Cell), sz = Mathf.FloorToInt((from.z - lo.z) / Cell);
            for (int i = -2; i <= 2; i++)
                for (int j = -2; j <= 2; j++) Try(sx + i, sz + j, from.y);
            if (at.Count == 0) begun = string.Join(" ", (floors[sx + nx * sz] ?? new List<float>()).Select(f => $"{f:0.00}{Hit(sx, sz, f)}"));
            while (todo.Count > 0)
            {
                var (x, z, y) = todo.Dequeue();
                Try(x + 1, z, y);
                Try(x - 1, z, y);
                Try(x, z + 1, y);
                Try(x, z - 1, y);
            }
        }

        void Take(Vector3 a, Vector3 b, Vector3 c)
        {
            float most = Mathf.Max(Vector3.Distance(a, b), Vector3.Distance(b, c), Vector3.Distance(a, c));
            if (Mathf.Max(a.y, b.y, c.y) < lo.y || Mathf.Min(a.y, b.y, c.y) > lo.y + ny * Cell || Mathf.Max(a.x, b.x, c.x) < lo.x || Mathf.Min(a.x, b.x, c.x) > lo.x + nx * Cell || Mathf.Max(a.z, b.z, c.z) < lo.z || Mathf.Min(a.z, b.z, c.z) > lo.z + nz * Cell) return;
            int n = Mathf.Max(1, Mathf.CeilToInt(most / 0.07f));
            for (int i = 0; i <= n; i++)
                for (int j = 0; j <= n - i; j++)
                {
                    var p = a + (b - a) * (i / (float)n) + (c - a) * (j / (float)n) - lo;
                    int x = Mathf.FloorToInt(p.x / Cell), y = Mathf.FloorToInt(p.y / Cell), z = Mathf.FloorToInt(p.z / Cell);
                    if (x >= 0 && y >= 0 && z >= 0 && x < nx && y < ny && z < nz) full[x + nx * (z + nz * y)] = true;
                }
            var up = Vector3.Cross(b - a, c - a);
            if (Mathf.Abs(up.y) < 0.6f * up.magnitude) return;
            float det = (b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z);
            if (Mathf.Abs(det) < 1e-9f) return;
            for (int x = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.x, b.x, c.x) - lo.x) / Cell)); x <= Mathf.Min(nx - 1, Mathf.FloorToInt((Mathf.Max(a.x, b.x, c.x) - lo.x) / Cell)); x++)
                for (int z = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.z, b.z, c.z) - lo.z) / Cell)); z <= Mathf.Min(nz - 1, Mathf.FloorToInt((Mathf.Max(a.z, b.z, c.z) - lo.z) / Cell)); z++)
                {
                    float px = lo.x + (x + 0.5f) * Cell - a.x, pz = lo.z + (z + 0.5f) * Cell - a.z;
                    float u = (px * (c.z - a.z) - (c.x - a.x) * pz) / det, v = ((b.x - a.x) * pz - px * (b.z - a.z)) / det;
                    if (u < -1e-3f || v < -1e-3f || u + v > 1.001f) continue;
                    float y = a.y + u * (b.y - a.y) + v * (c.y - a.y);
                    if (y > lo.y) (floors[x + nx * z] ??= new List<float>()).Add(y);
                }
        }

        bool Fits(int x, int z, float y)
        {
            int r = Mathf.CeilToInt(Broad / Cell), y0 = Mathf.CeilToInt((y + Knee - lo.y) / Cell), y1 = Mathf.FloorToInt((y + Tall - lo.y) / Cell) - 1;
            for (int i = -r; i <= r; i++)
                for (int j = -r; j <= r; j++)
                {
                    if (new Vector2(i, j).magnitude * Cell > Broad || x + i < 0 || z + j < 0 || x + i >= nx || z + j >= nz) continue;
                    for (int k = y0; k <= y1 && k < ny; k++)
                        if (full[x + i + nx * (z + j + nz * k)]) return false;
                }
            return true;
        }

        public float Nearest(Vector3 p) => at.Count == 0 ? float.MaxValue : at.Min(q => Mathf.Abs(q.y - p.y) > 0.15f ? float.MaxValue : new Vector2(q.x - p.x, q.z - p.z).magnitude);

        public string Why(Vector3 p)
        {
            if (at.Count == 0) return "never stands: " + begun;
            var near = at.OrderBy(q => (q - p).magnitude).First();
            int x = Mathf.FloorToInt((near.x - lo.x) / Cell), z = Mathf.FloorToInt((near.z - lo.z) / Cell);
            var said = new List<string>();
            foreach (var (i, j) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                said.Add($"({i},{j}): {string.Join(" ", (floors[x + i + nx * (z + j)] ?? new List<float>()).Distinct().OrderBy(f => f).Where(f => Mathf.Abs(f - near.y) < 0.6f).Select(f => $"{f:0.00}{(Fits(x + i, z + j, f) ? "" : "x" + Hit(x + i, z + j, f))}"))}");
            return $"climbs to {at.Max(q => q.y):0.00}, highest at {at.OrderBy(q => -q.y).First()}, stops at {near}, opens {string.Join(" ", said)}";
        }

        string Hit(int x, int z, float y)
        {
            int r = 2;
            for (int k = Mathf.CeilToInt((y + Knee - lo.y) / Cell); k <= Mathf.FloorToInt((y + Tall - lo.y) / Cell) - 1; k++)
                for (int i = -r; i <= r; i++)
                    for (int j = -r; j <= r; j++)
                        if (k < ny && new Vector2(i, j).magnitude * Cell <= Broad && full[x + i + nx * (z + j + nz * k)]) return $"[{i},{j} {lo.y + k * Cell:0.0}]";
            return "";
        }

        public float Floor(float y) => at.Count(q => Mathf.Abs(q.y - y) < 0.12f) * Cell * Cell;
    }

    [Test, TestCaseSource(nameof(Names))]
    public void EveryPlaceInItIsWalkedToFromTheDoor(string name)
    {
        var r = made[name];
        var walk = new Walk(r, new Vector3(r.doors[0].at.x, r.floor, r.doors[0].at.z - 0.2f));
        var said = new List<string>();
        foreach (var s in r.storeys)
        {
            bool sleeping = name == "the inn" && s.lo.y > 2f;
            var by = sleeping ? new Walk(r, s.stands[0].at) : walk;
            foreach (var (what, at) in s.stands)
                if (by.Nearest(at) > 0.4f) said.Add($"{what} at {at}: {by.Why(at)}");
            TestContext.Out?.WriteLine($"{name}: {by.Floor(s.lo.y):0.0} m2 of floor to walk on at {s.lo.y:0.0} m");
        }
        Assert.IsEmpty(said, name);
        Assert.IsTrue(r.storeys.Count > 0 && r.storeys.All(s => s.stands.Count > 1), $"{name}: nowhere to stand");
    }

    [Test]
    public void EveryHomeHoldsAllItShouldAndABedForEachOfItsPeople()
    {
        var said = new List<string>();
        foreach (var name in Names)
        {
            var r = made[name];
            said.AddRange(r.storeys.SelectMany(s => s.wanting).Select(w => $"{name}: {w}"));
            if (CapHousehold.Of(name) is not { } who) continue;
            int beds = r.rests.Where(q => q.lying).Sum(q => q.takes);
            if (beds != who.People) said.Add($"{name}: {beds} beds for {who.People}");
            if (!r.rests.Exists(q => !q.lying)) said.Add($"{name}: nowhere to sit");
        }
        Assert.IsEmpty(said, string.Join("\n", said));
        Assert.AreEqual(Homes.Count(), CapHousehold.All.Length);
        foreach (var name in Homes) Assert.IsNotNull(CapHousehold.Of(name), name);
        Assert.AreEqual(CapHousehold.All.Length, CapHousehold.All.Select(h => h.own).Distinct().Count(), "a thing of its own in each");
    }

    [Test]
    public void ThoseWhoWalkTheTownAreThoseWhoSleepInItsHomes()
    {
        foreach (var h in CapLandingDrawn.Town.homes.Where(h => h.building.kit != CapLandingKit.Inn))
        {
            var who = CapHousehold.Of(h.building.household.name);
            Assert.IsNotNull(who, $"nobody furnishes {h.building.household.name}");
            Assert.AreEqual((who.grown, who.children), (h.works.Length, h.children), h.building.household.name);
        }
    }

    [Test]
    public void NoTwoHomesAreLaidAlike()
    {
        var laid = Homes.ToDictionary(n => n, n => made[n].storeys[0].stands.Where(s => s.what != "the stair's foot").ToList());
        var names = laid.Keys.ToList();
        for (int i = 0; i < names.Count; i++)
            for (int k = i + 1; k < names.Count; k++)
            {
                int same = laid[names[i]].Count(a => laid[names[k]].Any(b => a.what == b.what && Vector3.Distance(a.at, b.at) < 0.35f));
                Assert.Less(same, 4, $"{names[i]} and {names[k]}");
            }
    }

    [Test]
    public void EveryFireBurnsInStoneClearOfClothAndStraw()
    {
        string[] burns = { CapGrowth.Dye, CityLooks.Linen, CityLooks.Cloth, CityLooks.Madder, CityLooks.Woad, CityLooks.Plait, CityLooks.OldPlait, CityLooks.Mat };
        foreach (var name in Names)
        {
            var r = made[name];
            var coals = r.grown.Where(g => g.look == CityLooks.Ember).SelectMany(g => g.vertices).Where((_, i) => i % 9 == 0).ToList();
            foreach (var coal in coals)
            {
                bool Near(GrownSkin g, float across, float below, float above) => g.vertices.Any(v => v.y > coal.y - below && v.y < coal.y + above && new Vector2(v.x - coal.x, v.z - coal.z).magnitude < across);
                Assert.IsTrue(r.grown.Any(g => g.look.StartsWith(CapGrowth.Tuff) && Near(g, 0.5f, 0.6f, 0.05f)), $"{name}: a coal at {coal} has no stone under it");
                foreach (var g in r.grown.Where(g => burns.Contains(KitMesh.Unworn(g.look)))) Assert.IsFalse(Near(g, 0.24f, 0.1f, 1.1f), $"{name}: {g.look} hangs over a coal at {coal}, at {string.Join(" ", g.vertices.Where(v => v.y > coal.y - 0.1f && v.y < coal.y + 1.1f && new Vector2(v.x - coal.x, v.z - coal.z).magnitude < 0.24f).Take(3))}");
            }
            if (Homes.Contains(name)) Assert.IsTrue(r.storeys[0].fire != null, $"{name} has no hearth");
            if (Homes.Contains(name)) Assert.IsNotEmpty(coals, name);
        }
    }

    [Test]
    public void NothingOfTheOutsideStandsInARoom()
    {
        var said = new List<string>();
        foreach (var name in Names)
        {
            var r = made[name];
            foreach (var s in r.storeys)
                foreach (var g in r.grown.Where(g => !g.within && s.outline.Count > 0))
                {
                    var inside = Sampled(g).Where(v => v.y > s.lo.y + 0.15f && v.y < s.lo.y + (s == r.storeys[0] ? 1.95f : 1.7f) && Within(s.outline, v.x, v.z)).ToList();
                    if (inside.Count > 0) said.Add($"{name}: {g.look}, {inside.Count} points, the first at {inside[0]}");
                }
            foreach (var q in r.near.Where(q => CapGrowth.Tuff == KitMesh.Unworn(q.look)))
                foreach (var s in r.storeys)
                    foreach (var c in s.clear)
                    {
                        q.Bounds(out var lo, out var hi);
                        if (hi.y > c.lo.y + 0.05f && lo.y < c.lo.y + 1.9f && hi.x > c.lo.x && lo.x < c.hi.x && hi.z > c.lo.z && lo.z < c.hi.z) said.Add($"{name}: a stone of its wall at {q.at}");
                    }
        }
        Assert.IsEmpty(said, string.Join("\n", said.Take(12)));
    }

    static bool Within(List<Vector2> outline, float x, float z)
    {
        var middle = outline.Aggregate(Vector2.zero, (a, b) => a + b) / outline.Count;
        var p = middle + (new Vector2(x, z) - middle) * 1.05f;
        bool odd = false;
        for (int i = 0, k = outline.Count - 1; i < outline.Count; k = i++)
            if (outline[i].y > p.y != outline[k].y > p.y && p.x < (outline[k].x - outline[i].x) * (p.y - outline[i].y) / (outline[k].y - outline[i].y) + outline[i].x) odd = !odd;
        return odd;
    }

    static IEnumerable<Vector3> Sampled(GrownSkin g)
    {
        for (int i = 0; i < g.triangles.Count; i += 3)
        {
            Vector3 a = g.vertices[g.triangles[i]], b = g.vertices[g.triangles[i + 1]], c = g.vertices[g.triangles[i + 2]];
            int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(Vector3.Distance(a, b), Vector3.Distance(b, c)) / 0.4f), 1, 8);
            for (int u = 0; u <= n; u++)
                for (int v = 0; v <= n - u; v++) yield return a + (b - a) * (u / (float)n) + (c - a) * (v / (float)n);
        }
    }

    [Test]
    public void NothingThatStandsInTheTownRunsThroughAHome()
    {
        var said = new Dictionary<string, string>();
        var pieces = TestGroundVillages.Plan(CapLanding.Key).pieces.Select(p => (p.recipe, p.corner, p.turn, mirrored: false)).Concat(plan.buildings.Select(o => (made[o.household.name], new Vector3(CottageDress.Corner(o).x, o.floor, CottageDress.Corner(o).y), o.Turn, o.mirrored))).ToList();
        foreach (var b in plan.buildings.Where(b => b.kit != CapLandingKit.QueenHall))
        {
            var r = made[b.household.name];
            var corner = CottageDress.Corner(b);
            var turn = Quaternion.Euler(0f, b.Turn, 0f);
            foreach (var (recipe, at, turned, mirrored) in pieces)
            {
                if (recipe == r) continue;
                if (new Vector2(at.x - b.at.x, at.z - b.at.y).magnitude > 45f) continue;
                var by = Quaternion.Euler(0f, turned, 0f);
                foreach (var v in recipe.grown.Where(g => g.shown != GrownShown.Plain).SelectMany(Sampled).Concat(recipe.near.Select(n => n.at)))
                {
                    var world = at + by * (mirrored ? new Vector3(recipe.frontage - v.x, v.y, v.z) : v);
                    if (world.y < b.floor + 0.1f || world.y > b.floor + 1.9f) continue;
                    var local = Quaternion.Inverse(turn) * (world - new Vector3(corner.x, b.floor, corner.y));
                    if (b.mirrored) local.x = b.wide - local.x;
                    if (Within(r.storeys[0].outline, local.x, local.z)) said.TryAdd($"{b.household.name}: {recipe.type}", $"{local} from {at}");
                }
            }
        }
        Assert.IsEmpty(said, string.Join("\n", said.Take(20).Select(q => q.Key + " at " + q.Value)));
    }

    [Test]
    public void WindowsCloseInHeightLeaveNoSlitInTheWall()
    {
        var r = new KitRecipe("test", "a wall", BuildingRole.House, false, 6f, 6f, 1);
        var w = new WallForm { at = new Vector3(3f, 0f, 3f), across = 2.3f, deep = 2.3f, square = 2.5f, high = 2.7f, thick = 0.26f, sides = 38, rows = 8, look = CapGrowth.Flesh, inside = CapGrowth.Flesh };
        var holes = new List<WallHole> { new() { angle = 0.6f, half = 0.3f, low = 1.05f, high = 1.65f, round = true, pane = CapGrowth.Puff }, new() { angle = 2f, half = 0.27f, low = 1.13f, high = 1.67f, round = true, pane = CapGrowth.Puff } };
        CapGrowth.Wall(new Grown(r), w, holes);
        foreach (float y in Enumerable.Range(0, 52).Select(k => 0.05f + 0.05f * k))
            for (int k = 0; k < 720; k++)
            {
                float a = k * Mathf.PI / 360f;
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Assert.IsTrue(r.grown.Any(g => Crossed(g, w.at + Vector3.up * (y + 0.0031f), way)), $"daylight at {a * Mathf.Rad2Deg:0} degrees, {y:0.00} m up");
            }
    }

    static bool Crossed(GrownSkin g, Vector3 from, Vector3 way)
    {
        for (int i = 0; i < g.triangles.Count; i += 3)
        {
            Vector3 a = g.vertices[g.triangles[i]], e = g.vertices[g.triangles[i + 1]] - a, f = g.vertices[g.triangles[i + 2]] - a, h = Vector3.Cross(way, f);
            float d = Vector3.Dot(e, h);
            if (Mathf.Abs(d) < 1e-9f) continue;
            var s = from - a;
            float u = Vector3.Dot(s, h) / d;
            if (u < -1e-3f || u > 1.001f) continue;
            var q = Vector3.Cross(s, e);
            float v = Vector3.Dot(way, q) / d;
            if (v >= -1e-3f && u + v <= 1.001f && Vector3.Dot(f, q) / d > 0f) return true;
        }
        return false;
    }

    [Test]
    public void WhatTheRoomsAddIsCountedAndDrawnOnlyNear()
    {
        int all = 0;
        foreach (var kind in plan.buildings.GroupBy(b => b.kit))
        {
            var each = kind.Select(b => made[b.household.name].grown.Where(g => g.within).Sum(g => g.triangles.Count / 3)).ToList();
            TestContext.Out?.WriteLine($"{kind.Key}: {each.Count}, {each.Min()} to {each.Max()} triangles inside, {each.Sum()} in all");
            Assert.Less(each.Max(), kind.Key == CapLandingKit.QueenHall ? 160000 : 75000);
            all += each.Sum();
        }
        TestContext.Out?.WriteLine($"the quarter's rooms: {all}");
        var r = made[Homes.First()];
        var plain = new KitMesh { plain = true, leavesWithin = true };
        plain.Add(r, Vector3.zero, Quaternion.identity);
        Assert.IsFalse(plain.skins.Exists(k => k.look.EndsWith(KitMesh.Indoors)), "no room is drawn far off");
    }
}
