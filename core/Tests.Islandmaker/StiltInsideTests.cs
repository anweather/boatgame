// The rooms of the stilt city's landing quarter (docs/design/studies/city-from-ground/quarters/stilt/inside/) held to their rules: walked from the door by a body 1.8 m tall and 0.36 m across over everything drawn, stepping no more than a stair's rise (bent to 1.5 m under a raft hut's roof), every bed is come to, every loft and the store's upper floor and the temple's lookout are climbed to with no knock on the head; every person has a bed; every home has its fire on its stone, clear of the thatch or under its board, a table, water, its trade's work and one thing that is only theirs; no door's leaf swings into anything; no two homes are laid alike; and what the rooms add is counted and drawn only near.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StiltInsideTests
{
    const float Cell = 0.1f, Rise = 0.04f, Step = 0.25f, Tall = 1.8f, Bent = 1.5f, Around = 0.18f;

    static KitRecipe Made(SettlementBuilding b) => SettlementKinds.Make(b, CottageDress.Below(b, StiltGround.HeightAt));

    static IEnumerable<SettlementBuilding> Of(params string[] kinds) => StiltGround.Plan.buildings.Select(b => b.building).Where(b => kinds.Contains(b.kit));

    static IEnumerable<SettlementBuilding> Homes => StiltGround.Plan.buildings.Where(b => b.people > 0).Select(b => b.building);

    sealed class Walk
    {
        readonly Vector3 lo;
        readonly int nx, ny, nz;
        readonly float tall;
        readonly bool[] full;
        readonly HashSet<int> stood = new();
        readonly List<Vector3> reached = new();

        int At(int i, int j, int k) => (j * nx + i) * ny + k;

        public Walk(KitRecipe r, Vector3 from, float top, float tall = Tall)
        {
            this.tall = tall;
            var drawn = r.Restyled(l => l);
            foreach (var l in r.Leaves) drawn.near.AddRange(l.Open);
            var room = r.storeys.Aggregate((lo: r.storeys[0].lo, hi: r.storeys[0].hi), (a, l) => (Vector3.Min(a.lo, l.lo), Vector3.Max(a.hi, l.hi)));
            lo = new Vector3(room.lo.x - 0.5f, -0.4f, Mathf.Min(room.lo.z, from.z) - 0.5f);
            nx = Mathf.CeilToInt((room.hi.x + 0.5f - lo.x) / Cell);
            nz = Mathf.CeilToInt((room.hi.z + 0.5f - lo.z) / Cell);
            ny = Mathf.CeilToInt((top + Tall + 0.4f - lo.y) / Rise);
            full = new bool[nx * ny * nz];
            foreach (var s in drawn.All)
            {
                s.Bounds(out var a, out var b);
                int i0 = Mathf.Max(0, Mathf.FloorToInt((a.x - lo.x) / Cell)), i1 = Mathf.Min(nx - 1, Mathf.FloorToInt((b.x - lo.x) / Cell)), j0 = Mathf.Max(0, Mathf.FloorToInt((a.z - lo.z) / Cell)), j1 = Mathf.Min(nz - 1, Mathf.FloorToInt((b.z - lo.z) / Cell)), k0 = Mathf.Max(0, Mathf.FloorToInt((a.y - lo.y) / Rise)), k1 = Mathf.Min(ny - 1, Mathf.FloorToInt((b.y - lo.y) / Rise));
                for (int j = j0; j <= j1; j++)
                    for (int i = i0; i <= i1; i++)
                        for (int k = k0; k <= k1; k++)
                        {
                            var p = new Vector3(lo.x + (i + 0.5f) * Cell, Mathf.Clamp(lo.y + (k + 0.5f) * Rise, a.y + 1e-3f, b.y - 1e-3f), lo.z + (j + 0.5f) * Cell);
                            if (!full[At(i, j, k)] && KitLeaf.Holds(s, p)) full[At(i, j, k)] = true;
                        }
            }
            var todo = new Queue<(int i, int j, int k)>();
            bool Try(int i, int j, float y)
            {
                if (i < 2 || j < 2 || i >= nx - 2 || j >= nz - 2) return true;
                int from_ = Mathf.FloorToInt((y + Step - lo.y) / Rise), to = Mathf.FloorToInt((y - Step - lo.y) / Rise);
                for (int k = Mathf.Min(ny - 1, from_); k >= Mathf.Max(0, to); k--)
                {
                    if (!full[At(i, j, k)]) continue;
                    if (Clear(i, j, k) && stood.Add(At(i, j, k))) todo.Enqueue((i, j, k));
                    return true;
                }
                return false;
            }
            Try(Mathf.FloorToInt((from.x - lo.x) / Cell), Mathf.FloorToInt((from.z - lo.z) / Cell), from.y);
            while (todo.Count > 0)
            {
                var (i, j, k) = todo.Dequeue();
                float y = lo.y + (k + 1) * Rise;
                reached.Add(new Vector3(lo.x + (i + 0.5f) * Cell, y, lo.z + (j + 0.5f) * Cell));
                foreach (var (a, b) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                    if (!Try(i + a, j + b, y)) Try(i + a * 2, j + b * 2, y);
            }
        }

        bool Clear(int i, int j, int k)
        {
            int from = k + Mathf.CeilToInt((Step + 0.05f) / Rise), to = Mathf.Min(ny - 1, k + Mathf.FloorToInt(tall / Rise)), wide = Mathf.CeilToInt(Around / Cell);
            for (int a = -wide; a <= wide; a++)
                for (int b = -wide; b <= wide; b++)
                {
                    if (Mathf.Sqrt(a * a + b * b) * Cell > Around + 0.01f || i + a < 0 || j + b < 0 || i + a >= nx || j + b >= nz) continue;
                    for (int n = from; n <= to; n++) if (full[At(i + a, j + b, n)]) return false;
                }
            return true;
        }

        public string Stuck(Vector3 at)
        {
            var p = reached.OrderBy(q => (q - at).sqrMagnitude).First();
            return $"stopped at {p.x:0.00}, {p.y:0.00}, {p.z:0.00}";
        }

        public bool Near(Vector3 at, float within, float up = 0.45f) => reached.Any(p => Mathf.Abs(p.y - at.y) < up && new Vector2(p.x - at.x, p.z - at.z).magnitude < within);

        public float Floor(float from, float to) => reached.Count(p => p.y > from && p.y < to) * Cell * Cell;
    }

    static Vector3 Inside(KitRecipe r) => new((r.thresholds[0].lo.x + r.thresholds[0].hi.x) * 0.5f, 0f, r.thresholds[0].hi.z);

    [Test]
    public void EveryBedAndEveryFloorIsWalkedToFromTheDoor([Values(StiltQuarterKit.House, StiltQuarterKit.Shop, StiltQuarterKit.Raft, StiltTownKit.LongHouse)] string kind)
    {
        var found = new List<string>();
        System.Threading.Tasks.Parallel.ForEach(Of(kind), b =>
        {
            var r = Made(b);
            bool loft = r.storeys.Count > 1, raft = kind == StiltQuarterKit.Raft;
            var w = new Walk(r, Inside(r), loft ? r.storeys[0].lo.y : 0f, raft ? Bent : Tall);
            void Say(string what) { lock (found) found.Add($"{b.household.name}: {what}"); }
            if (w.Floor(-0.1f, 0.2f) < (raft ? 0.6f : 2.5f)) Say($"only {w.Floor(-0.1f, 0.2f):0.0} m2 of its floor is walked");
            if (loft && w.Floor(r.storeys[0].lo.y - 0.6f, r.storeys[0].lo.y) < 0.6f) Say($"its loft is not climbed to ({w.Floor(0.3f, 9f):0.00} m2 of its stair; {w.Stuck(new Vector3((r.storeys[0].lo.x + r.storeys[0].hi.x) * 0.5f, r.storeys[0].lo.y, (r.storeys[0].lo.z + r.storeys[0].hi.z) * 0.5f))})");
            foreach (var q in r.rests.Where(q => q.lying))
            {
                float floor = q.at.y > 2f ? r.storeys[0].lo.y - 0.38f : 0f;
                if (!w.Near(new Vector3(q.at.x, floor, q.at.z), 1.35f)) Say($"no way to its {q.piece} at {q.at.x:0.0}, {q.at.y:0.0}, {q.at.z:0.0}");
            }
            if (kind == StiltQuarterKit.House && !w.Near(new Vector3(r.storeys[^1].doors[1].x, 0f, r.storeys[^1].hi.z), 0.55f)) Say("no way to its water door");
        });
        Assert.IsEmpty(found, string.Join("\n", found.OrderBy(f => f)));
    }

    [Test]
    public void TheStoresUpperFloorAndTheTemplesLookoutAreClimbedTo()
    {
        foreach (var b in Of(StiltQuarterKit.Store))
        {
            var r = Made(b);
            var w = new Walk(r, Inside(r), 2.81f);
            Assert.Greater(w.Floor(2.6f, 3f), 25f, $"{b.household.name}: its upper floor");
        }
        var t = Of(StiltQuarterKit.Temple).Single();
        var temple = Made(t);
        var walk = new Walk(temple, Inside(temple), StiltQuarterKit.LookoutUp);
        Assert.Greater(walk.Floor(-0.2f, 0.2f), 100f, $"the temple's deck; {walk.Stuck(new Vector3(t.wide * 0.5f, 0f, t.deep * 0.5f))}");
        Assert.Greater(walk.Floor(StiltQuarterKit.LookoutUp - 0.2f, StiltQuarterKit.LookoutUp + 0.2f), 8f, "its lookout");
        foreach (float a in new[] { 0f, 90f, 180f, 270f }) Assert.IsTrue(walk.Near(new Vector3(t.wide * 0.5f + 2.15f * Mathf.Sin(a * Mathf.Deg2Rad), 0f, t.deep * 0.5f - 2.15f * Mathf.Cos(a * Mathf.Deg2Rad)), a == 90f ? 1.6f : 0.6f), $"the well's kerb at {a:0} degrees");
    }

    [Test]
    public void EveryPersonHasABedAndEveryHomeItsFireTableWaterWorkAndOwnThing()
    {
        foreach (var b in Homes)
        {
            var r = Made(b);
            Assert.IsEmpty(StiltInside.LeftOut(b), b.household.name);
            Assert.GreaterOrEqual(r.rests.Where(q => q.lying).Sum(q => q.takes), b.household.people, $"{b.household.name}: beds for {b.household.people}");
            Assert.Contains(StiltThings.Fire, r.placed, b.household.name);
            Assert.Contains("only theirs", r.placed, b.household.name);
            Assert.IsNotNull(StiltOwnThings.Said(b.household.name), b.household.name);
            if (b.kit == StiltQuarterKit.Raft) continue;
            Assert.Contains(StiltThings.Board, r.placed, b.household.name);
            Assert.Contains("water jar", r.placed, b.household.name);
        }
        Assert.AreEqual(Homes.Count(), Homes.Select(b => StiltOwnThings.Said(b.household.name)).Distinct().Count(), "no two homes keep the same thing");
    }

    [Test]
    public void EveryFireLiesOnItsStoneAndClearOfTheThatch()
    {
        foreach (var b in Homes)
        {
            var r = Made(b);
            var fire = r.storeys[^1].fire.Value;
            var over = r.near.Concat(r.within).Concat(r.inside).Where(s => { s.Bounds(out var lo, out var hi); return fire.x > lo.x - 0.05f && fire.x < hi.x + 0.05f && fire.z > lo.z - 0.05f && fire.z < hi.z + 0.05f; }).ToList();
            Assert.IsTrue(over.Any(s => s.look == CityLooks.Dulled && s.at.y < fire.y && s.at.y > fire.y - 0.45f), $"{b.household.name}: its fire has no hearthstone");
            float Lowest(Func<KitSolid, bool> which) => over.Where(s => s.at.y > fire.y + 0.3f && which(s)).Select(s => { s.Bounds(out var lo, out _); return lo.y; }).DefaultIfEmpty(99f).Min();
            float thatch = Lowest(s => s.look is StiltParts.Nipa or StiltParts.OldNipa or StiltParts.GreyNipa), board = Lowest(s => s.look == StiltParts.Mud);
            Assert.IsTrue(board < thatch, $"{b.household.name}: thatch {thatch - fire.y:0.0} m over its fire and no board between");
        }
    }

    [Test]
    public void NoDoorSwingsIntoWhatStandsInside()
    {
        foreach (var b in Of(StiltQuarterKit.House, StiltQuarterKit.Shop, StiltQuarterKit.Store, StiltTownKit.LongHouse))
        {
            var r = Made(b);
            var full = r.Restyled(l => l);
            full.near.AddRange(full.inside);
            foreach (var l in r.Leaves) Assert.GreaterOrEqual(l.ClearTo(full), l.opens - 0.1f, $"{b.household.name}: its door meets {l.FirstHit(l.Near(full), 0f)} or {l.FirstHit(l.Near(full), l.opens)}");
        }
    }

    [Test]
    public void NoPostStandsThroughAPieceOfFurniture()
    {
        var found = new List<string>();
        foreach (var b in Homes)
        {
            var r = Made(b);
            var posts = r.near.Concat(r.inside).Where(s => s.shape == SolidShape.Round && s.size.y > 2f && s.size.x < 0.25f && Mathf.Abs((s.turn * Vector3.up).y) > 0.99f).ToList();
            foreach (var q in r.inside.Where(s => s.shape == SolidShape.Box && s.size.x > 0.25f && s.size.z > 0.2f && s.size.y < 0.3f && s.at.y is > 0.15f and < 1.2f))
                if (posts.Any(p => KitLeaf.Holds(q, new Vector3(p.at.x, q.at.y, p.at.z)))) found.Add($"{b.household.name}: a post through {q.look} at {q.at.x:0.00}, {q.at.y:0.00}, {q.at.z:0.00}");
        }
        Assert.IsEmpty(found, string.Join("\n", found));
    }

    [Test]
    public void NoTwoHomesAreLaidAlike()
    {
        string Laid(SettlementBuilding b) => string.Join(";", Made(b).placedAt.Where(p => p.type is StiltThings.Fire or StiltThings.Board or StiltThings.Sleeping or StiltThings.Bunks or "water jar" or "chest").Select(p => $"{p.type}{Mathf.RoundToInt(p.front.x * 3f / b.wide * 2f)},{Mathf.RoundToInt(p.front.z * 3f / b.deep * 2f)}"));
        var all = Homes.GroupBy(Laid).Where(g => g.Count() > 1).Select(g => string.Join(" and ", g.Select(b => b.household.name))).ToList();
        Assert.IsEmpty(all);
    }

    [Test]
    public void WhatTheRoomsAddIsCountedAndDrawnOnlyNear()
    {
        int all = 0, most = 0;
        foreach (var g in StiltGround.Plan.buildings.Select(b => b.building).GroupBy(b => b.kit))
        {
            var each = g.Select(b =>
            {
                var r = Made(b);
                var near = new KitMesh();
                near.AddInside(r, Vector3.zero, Quaternion.identity);
                var far = new KitMesh { plain = true, leavesWithin = true };
                far.AddInside(r, Vector3.zero, Quaternion.identity);
                Assert.AreEqual(0, far.Triangles, $"{b.household.name}: its furniture is drawn far off");
                Assert.IsTrue(near.skins.All(k => k.look.EndsWith(KitMesh.Indoors)), $"{b.household.name}: furniture lit as out of doors");
                return near.Triangles;
            }).ToList();
            all += each.Sum();
            most = Mathf.Max(most, each.Max());
            TestContext.Out?.WriteLine($"{g.Key}: {g.Count()}, {each.Sum()} triangles of furniture, {each.Max()} the most in one");
        }
        TestContext.Out?.WriteLine($"all the quarter's furniture: {all}");
        Assert.Less(most, 45000);
        Assert.Less(all, 800000);
        var v = TestGroundVillages.Plan(StiltQuarter.Key);
        var laid = KitMesh.LaidAs(QuarterPieces.Near, () => QuarterPieces.Village(v, StiltGround.HeightAt));
        Assert.AreEqual(all, laid.skins.Where(k => k.part == QuarterPieces.Furniture).Sum(k => k.Triangles), "the settlement lays it in the part it draws within InsideTo");
    }
}
