// The smoking cone's landing quarter (docs/design/studies/city-from-ground/quarters/cone/) held to its rules: a person 0.3 m wide and 1.7 m tall, sent out from the mole's head over everything that is drawn (Walker: every triangle of the buildings and the pieces, and the ground), comes into every building, on to every upper floor, up the temple to its court, up the plume tower and to the crater's lip, the fountains, the greens and both roads; every street and door hangs together; no building stands on another or on a stair; every home has a bed for each who lives there and one thing only theirs; water, a green and the market lie a short walk off; the great stair is lit all its way; and what it costs, whole and plain, is counted.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ConeLandingTests
{
    static SettlementPlan plan;
    static ITestGround ground;
    static Dictionary<int, KitRecipe> made;

    [OneTimeSetUp]
    public void Laid()
    {
        plan = TestGroundVillages.Plan(ConeLanding.Key);
        ground = TestGrounds.Of(ConeLanding.Key);
        made = plan.buildings.ToDictionary(b => b.seed, b => SettlementKinds.Make(b));
    }

    sealed class Walker
    {
        const float Cell = 0.1f, Tall = 1.7f, Body = 0.15f, Step = 0.3f;
        readonly float x0, z0;
        readonly int nx, nz;
        readonly List<float>[] hits;
        readonly Dictionary<long, float> stood = new();
        readonly List<(int x, int z)> disc = new();

        public Walker(Vector2 lo, Vector2 hi)
        {
            (x0, z0) = (lo.x, lo.y);
            nx = Mathf.CeilToInt((hi.x - lo.x) / Cell);
            nz = Mathf.CeilToInt((hi.y - lo.y) / Cell);
            hits = new List<float>[nx * nz];
            int r = Mathf.CeilToInt(Body / Cell);
            for (int i = -r; i <= r; i++) for (int j = -r; j <= r; j++) if (Mathf.Sqrt(i * i + j * j) * Cell <= Body) disc.Add((i, j));
        }

        void Hit(float x, float y, float z)
        {
            int i = Mathf.FloorToInt((x - x0) / Cell), j = Mathf.FloorToInt((z - z0) / Cell);
            if (i < 0 || j < 0 || i >= nx || j >= nz) return;
            var l = hits[i * nz + j] ??= new List<float>(8);
            if (l.Count == 0 || Mathf.Abs(l[^1] - y) > 0.01f) l.Add(y);
        }

        public void Take(KitMesh mesh)
        {
            foreach (var s in mesh.skins)
                for (int t = 0; t + 2 < s.triangles.Count; t += 3)
                {
                    Vector3 a = s.vertices[s.triangles[t]], b = s.vertices[s.triangles[t + 1]], c = s.vertices[s.triangles[t + 2]];
                    float wide = Mathf.Max((b - a).magnitude, Mathf.Max((c - a).magnitude, (c - b).magnitude));
                    int n = Mathf.Clamp(Mathf.CeilToInt(wide / (Cell * 0.8f)), 1, 400);
                    for (int i = 0; i <= n; i++)
                        for (int j = 0; j <= n - i; j++)
                        {
                            var p = a + (b - a) * ((float)i / n) + (c - a) * ((float)j / n);
                            Hit(p.x, p.y, p.z);
                        }
                }
        }

        public void Take(Func<float, float, float> height)
        {
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++) Hit(x0 + (i + 0.5f) * Cell, height(x0 + (i + 0.5f) * Cell, z0 + (j + 0.5f) * Cell), z0 + (j + 0.5f) * Cell);
            foreach (var l in hits) l?.Sort();
        }

        bool Clear(int i, int j, float floor)
        {
            foreach (var (dx, dz) in disc)
            {
                int a = i + dx, b = j + dz;
                if (a < 0 || b < 0 || a >= nx || b >= nz) return false;
                var l = hits[a * nz + b];
                if (l == null) continue;
                foreach (float y in l) if (y > floor + Step + 0.04f && y < floor + Tall) return false;
            }
            return true;
        }

        static long Key(int i, int j, float y) => ((long)i << 42) | ((long)j << 20) | (uint)Mathf.RoundToInt((y + 20f) * 25f);

        public int Walk(Vector3 from)
        {
            var open = new Queue<(int i, int j, float y)>();
            void Try(int i, int j, float y)
            {
                if (i < 1 || j < 1 || i >= nx - 1 || j >= nz - 1) return;
                var l = hits[i * nz + j];
                if (l == null) return;
                for (int k = l.Count - 1; k >= 0; k--)
                {
                    if (Mathf.Abs(l[k] - y) > Step) continue;
                    if (stood.ContainsKey(Key(i, j, l[k])) || !Clear(i, j, l[k])) continue;
                    stood[Key(i, j, l[k])] = l[k];
                    open.Enqueue((i, j, l[k]));
                    break;
                }
            }
            Try(Mathf.FloorToInt((from.x - x0) / Cell), Mathf.FloorToInt((from.z - z0) / Cell), from.y);
            while (open.Count > 0)
            {
                var (i, j, y) = open.Dequeue();
                Try(i + 1, j, y);
                Try(i - 1, j, y);
                Try(i, j + 1, y);
                Try(i, j - 1, y);
            }
            return stood.Count;
        }

        public float Reached(Vector3 at, float within, float up = 0.4f)
        {
            int r = Mathf.CeilToInt(within / Cell), ci = Mathf.FloorToInt((at.x - x0) / Cell), cj = Mathf.FloorToInt((at.z - z0) / Cell), n = 0;
            for (int i = -r; i <= r; i++)
                for (int j = -r; j <= r; j++)
                {
                    if (i * i + j * j > r * r || ci + i < 0 || cj + j < 0 || ci + i >= nx || cj + j >= nz) continue;
                    var l = hits[(ci + i) * nz + cj + j];
                    if (l != null && l.Any(y => Mathf.Abs(y - at.y) < up && stood.ContainsKey(Key(ci + i, cj + j, y)))) n++;
                }
            return n * Cell * Cell;
        }

        public string Highest(Vector3 at, float within)
        {
            int r = Mathf.CeilToInt(within / Cell), ci = Mathf.FloorToInt((at.x - x0) / Cell), cj = Mathf.FloorToInt((at.z - z0) / Cell);
            float best = float.NaN;
            var where = "nowhere";
            for (int i = -r; i <= r; i++)
                for (int j = -r; j <= r; j++)
                {
                    if (ci + i < 0 || cj + j < 0 || ci + i >= nx || cj + j >= nz) continue;
                    foreach (float y in hits[(ci + i) * nz + cj + j] ?? new List<float>())
                        if (stood.ContainsKey(Key(ci + i, cj + j, y)) && !(y <= best)) (best, where) = (y, $"{i * Cell:0.0}, {y - at.y:0.00}, {j * Cell:0.0}");
                }
            return where;
        }
    }

    static Walker walker;

    static Walker Sent()
    {
        if (walker != null) return walker;
        var w = new Walker(new Vector2(380f, 248f), new Vector2(520f, 560f));
        w.Take(QuarterPieces.Village(plan, ground.Height));
        w.Take(ground.Height);
        var head = ConeLandingGround.At(ConeLanding.MoleEnd - 1.5f, 0f);
        w.Walk(new Vector3(head.x, ConeLanding.MoleHigh, head.y));
        return walker = w;
    }

    static Vector3 In(SettlementBuilding b, float x, float y, float z)
    {
        var p = ConeLanding.World(b, new Vector3(x, 0f, z));
        return new Vector3(p.x, b.floor + y, p.z);
    }

    [Test]
    public void APersonWalksInAtEveryDoorAndUpEveryStairFromTheMole()
    {
        var w = Sent();
        var found = new List<string>();
        foreach (var b in plan.buildings)
        {
            var h = ConeLanding.Home(b);
            var r = made[b.seed];
            void Floor(string what, float y, float least)
            {
                var at = In(b, h.wide * 0.5f, y, h.deep * 0.5f);
                float got = w.Reached(at, Mathf.Max(h.wide, h.deep) * 0.5f, 0.25f);
                if (got < least) found.Add($"{h.name}: {what}, {got:0.0} m2 of the {least:0} asked; the highest stood on by it {w.Highest(at, h.wide * 0.4f)}");
            }
            var door = ConeLanding.DoorOut(b);
            if (w.Reached(new Vector3(door.x, b.floor, door.y), 0.8f) < 0.2f) found.Add($"{h.name}: nobody comes to its door");
            Vector3 inside = h.kit == ConeLandingData.Bath ? new Vector3(h.wide * 0.5f, 0f, 1.4f) : (r.rooms[0].lo + r.rooms[0].hi) * 0.5f;
            if (w.Reached(In(b, inside.x, 0f, inside.z), 2.2f, 0.12f) < 1.5f) found.Add($"{h.name}: nobody gets in ({w.Reached(In(b, inside.x, 0f, inside.z), 2.2f, 0.12f):0.0} m2)");
            if (h.kit == ConeLandingData.House)
            {
                float up = w.Reached(In(b, h.wide * 0.55f, ConeHouseKit.Storey, h.deep * 0.5f), 2.6f, 0.12f);
                if (up < 3f) found.Add($"{h.name}: its upper floor, {up:0.0} m2; the highest stood on inside {w.Highest(In(b, h.wide * 0.5f, 0f, h.deep * 0.45f), 2.2f)}");
            }
            if (h.kit == ConeLandingData.Store) Floor("its loft", 3.1f, 15f);
            if (h.kit == ConeLandingData.Tower) Floor("its head", ConeTempleKit.TowerHigh, 2.5f);
            if (h.kit == ConeLandingData.Temple) Floor("its court", ConeTempleKit.Court, 150f);
        }
        Assert.IsEmpty(found, string.Join("\n", found));
    }

    static float UpstairsOf(string name, bool shut)
    {
        var b = plan.buildings.First(k => k.household.name == name);
        var h = ConeLanding.Home(b);
        var mesh = new KitMesh();
        var corner = CottageDress.Corner(b);
        mesh.Add(made[b.seed], new Vector3(corner.x, b.floor, corner.y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored);
        if (shut)
        {
            var slab = new KitRecipe("plain", "slab", BuildingRole.Street, true, 1f, 1f, 0);
            var at = In(b, ConeHouseKit.Thick + ConeHouseKit.StairWide * 0.5f, 2.6f, ConeHouseKit.StairFoot + 1.8f);
            slab.near.Add(new KitSolid(SolidShape.Box, CityLooks.Stone, -1, at, new Vector3(1.6f, 0.1f, 1.6f), Quaternion.Euler(0f, b.Turn, 0f), 12));
            mesh.Add(slab, Vector3.zero, Quaternion.identity);
        }
        var w = new Walker(b.at - Vector2.one * 8f, b.at + Vector2.one * 8f);
        w.Take(mesh);
        w.Take(ground.Height);
        var door = ConeLanding.DoorOut(b);
        w.Walk(new Vector3(door.x, b.floor, door.y));
        return w.Reached(In(b, h.wide * 0.55f, ConeHouseKit.Storey, h.deep * 0.5f), 2.6f, 0.12f);
    }

    [Test]
    public void ABeamLaidOverAStairStopsTheWalker()
    {
        Assert.Greater(UpstairsOf("the weaver's house", false), 3f);
        Assert.Less(UpstairsOf("the weaver's house", true), 0.1f);
    }

    [Test]
    public void APersonWalksEveryStreetToTheRoadsTheWatersTheGreensAndTheLip()
    {
        var w = Sent();
        var found = new List<string>();
        foreach (var path in ConeLanding.Paths.Where(p => p.kind != ConeWay.Road))
            for (int i = 1; i < path.line.Length; i++)
                for (float t = 0f; t <= 1f; t += 0.25f)
                {
                    var at = Vector2.Lerp(path.line[i - 1], path.line[i], t);
                    if (w.Reached(new Vector3(at.x, Mathf.Lerp(path.level[i - 1], path.level[i], t), at.y), 1.1f, 0.6f) > 0.15f) continue;
                    var (r, s) = ConeLandingGround.Of(at.x, at.y);
                    found.Add($"{path.name} at radius {r:0.0}, {s:0.0} along");
                }
        Assert.IsEmpty(found.Distinct(), string.Join("\n", found.Distinct().Take(30)));
    }

    [Test]
    public void EveryDoorAndEveryWayHangsTogether()
    {
        var (far, _) = ConeWalks.From(ConeWalks.Nearest(ConeLandingGround.At(ConeLanding.MoleEnd, 0f)));
        foreach (var path in ConeLanding.Paths) Assert.Less(far[ConeWalks.Nearest(path.line[0])], 2000f, path.name);
        Assert.AreEqual(0, far.Count(f => f > 5000f), "nodes no way leads to");
    }

    [Test]
    public void NoBuildingStandsOnAnotherOrOnAStair()
    {
        var found = new List<string>();
        foreach (var g in ConeLandingData.All.GroupBy(h => h.terrace).Where(g => g.Key < 7))
        {
            var row = g.OrderBy(h => h.s).ToList();
            for (int i = 1; i < row.Count; i++)
                if (row[i].s - row[i - 1].s < (row[i].wide + row[i - 1].wide) * 0.5f) found.Add($"{row[i - 1].name} and {row[i].name}");
            foreach (var h in row)
                foreach (var f in ConeLanding.Flights.Where(f => f.from == g.Key))
                    if (Mathf.Abs(h.s - f.s) < h.wide * 0.5f + f.half) found.Add($"{h.name} on the stair at {f.s}");
        }
        Assert.IsEmpty(found);
    }

    [Test]
    public void EveryoneHasABedAndEveryHomeOneThingOfItsOwn()
    {
        foreach (int i in ConeLandingData.Homes)
        {
            var h = ConeLandingData.All[i];
            Assert.GreaterOrEqual(made[i].rests.Count(r => r.lying), h.people, h.name);
        }
        Assert.AreEqual(ConeLandingData.All.Length, ConeLandingData.All.Select(h => h.own).Distinct().Count());
        Assert.AreEqual(ConeLandingData.All.Length, ConeLandingData.All.Select(h => h.name).Distinct().Count());
        Assert.That(ConeLandingData.All.Length, Is.InRange(30, 50));
        Assert.AreEqual(8, ConeLandingData.All.Select(h => h.kit).Distinct().Count());
    }

    [Test]
    public void WaterAGreenAndTheMarketAreAShortWalkFromEveryHome()
    {
        foreach (int i in ConeLandingData.Homes)
        {
            var b = plan.buildings[i];
            var (far, _) = ConeWalks.From(ConeWalks.Nearest(ConeLanding.DoorOut(b)));
            float To(IEnumerable<Vector2> at) => at.Min(p => far[ConeWalks.Nearest(p)]);
            Assert.Less(To(ConeLanding.Waters.Select(w => ConeLandingGround.At(w.r, w.s))), 100f, $"{b.household.name}: fresh water");
            Assert.Less(To(ConeLanding.Greens.Select(g => ConeLandingGround.At(g.r, g.s))), 160f, $"{b.household.name}: a green");
            Assert.Less(To(new[] { ConeLandingGround.At(ConeLanding.StreetMiddle(2), 0f) }), 220f, $"{b.household.name}: the market");
        }
    }

    [Test]
    public void TheStairIsLitFromTheMoleToTheTemple()
    {
        var lamps = new List<Vector2>();
        foreach (var (recipe, corner, turn) in plan.pieces)
            foreach (var g in recipe.glows)
            {
                var p = corner + Quaternion.Euler(0f, turn, 0f) * g.at;
                lamps.Add(new Vector2(p.x, p.z));
            }
        for (float r = ConeLanding.MoleEnd; r > 95f; r -= 1f)
            Assert.Less(lamps.Min(l => (l - ConeLandingGround.At(r, 0f)).magnitude), 8f, $"the stair at radius {r:0}");
    }

    [Test]
    public void ItsTrianglesWholeAndPlainAreCounted()
    {
        var whole = new Dictionary<string, int>();
        var plain = new Dictionary<string, int>();
        void Count(string what, KitRecipe r)
        {
            var near = KitMesh.Of(r);
            var far = new KitMesh { plain = true, leavesWithin = true };
            far.Add(r, Vector3.zero, Quaternion.identity);
            whole[what] = whole.GetValueOrDefault(what) + near.Triangles;
            plain[what] = plain.GetValueOrDefault(what) + far.Triangles;
        }
        foreach (var b in plan.buildings) Count(b.kit, made[b.seed]);
        foreach (var (recipe, _, _) in plan.pieces) Count(recipe.type, recipe);
        foreach (var k in whole.Keys.OrderByDescending(k => whole[k])) TestContext.Out?.WriteLine($"| {k} | {whole[k]:N0} | {plain[k]:N0} |");
        TestContext.Out?.WriteLine($"| the quarter | {whole.Values.Sum():N0} | {plain.Values.Sum():N0} |");
        Assert.Less(plain.Values.Sum(), 300000);
    }
}
