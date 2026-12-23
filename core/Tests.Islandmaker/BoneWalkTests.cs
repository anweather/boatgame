// The bone city's landing quarter walked by a person on what is drawn (the user, 2026-12-22: "Check that things like ladders don't end or start in walls"): a body 0.4 m wide and 1.7 m tall set down on the quay and sent wherever it can step (0.3 m at a time) over the ground, the streets' bones, the floors and the stairs as their triangles lie, never through a wall, a beam or a thing; it must come to both ends of every way, stand inside every home's door, by its hearth and on every upper floor, on the gallery behind the skull's eyes, at the Ear at the hall's far end and at every well and green.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BoneWalkTests
{
    const float Cell = 0.1f, Rise = 0.05f, Lowest = -4f, Knee = 0.36f, Tall = 1.7f, Step = 0.3f, Reach = 0.2f;
    const int Chunk = 64;

    sealed class Town
    {
        readonly Dictionary<(int, int), List<(Vector3 a, Vector3 b, Vector3 c)>> drawn = new();
        readonly Dictionary<(int, int), ushort[][]> filled = new();
        readonly Func<float, float, float> ground;
        readonly Func<Vector2, bool> within;
        readonly HashSet<(int, int, int)> reached = new();
        readonly List<(int x, int z)> disc = new();

        public Town(Func<float, float, float> ground, Func<Vector2, bool> within)
        {
            this.ground = ground;
            this.within = within;
            int r = Mathf.CeilToInt(Reach / Cell);
            for (int x = -r; x <= r; x++) for (int z = -r; z <= r; z++) if (new Vector2(x, z).magnitude * Cell <= Reach + 1e-3f) disc.Add((x, z));
        }

        public void Add(KitRecipe r, Vector3 corner, float turn)
        {
            var mesh = new KitMesh();
            mesh.Add(r, corner, Quaternion.Euler(0f, turn, 0f));
            foreach (var s in mesh.skins)
                for (int i = 0; i + 2 < s.triangles.Count; i += 3)
                {
                    Vector3 a = s.vertices[s.triangles[i]], b = s.vertices[s.triangles[i + 1]], c = s.vertices[s.triangles[i + 2]];
                    int x0 = At(Mathf.Min(a.x, Mathf.Min(b.x, c.x))), x1 = At(Mathf.Max(a.x, Mathf.Max(b.x, c.x))), z0 = At(Mathf.Min(a.z, Mathf.Min(b.z, c.z))), z1 = At(Mathf.Max(a.z, Mathf.Max(b.z, c.z)));
                    for (int x = x0; x <= x1; x++)
                        for (int z = z0; z <= z1; z++)
                        {
                            if (!drawn.TryGetValue((x, z), out var l)) drawn[(x, z)] = l = new List<(Vector3, Vector3, Vector3)>();
                            l.Add((a, b, c));
                        }
                }
        }

        static int At(float v) => Mathf.FloorToInt(v / (Cell * Chunk));

        ushort[] Column(int x, int z)
        {
            int cx = Mathf.FloorToInt(x / (float)Chunk), cz = Mathf.FloorToInt(z / (float)Chunk);
            if (!filled.TryGetValue((cx, cz), out var c)) filled[(cx, cz)] = c = Filled(cx, cz);
            return c[(x - cx * Chunk) * Chunk + z - cz * Chunk];
        }

        ushort[][] Filled(int cx, int cz)
        {
            var sets = new HashSet<ushort>[Chunk * Chunk];
            for (int x = 0; x < Chunk; x++)
                for (int z = 0; z < Chunk; z++)
                    sets[x * Chunk + z] = new HashSet<ushort> { (ushort)Level(ground((cx * Chunk + x + 0.5f) * Cell, (cz * Chunk + z + 0.5f) * Cell)) };
            if (drawn.TryGetValue((cx, cz), out var some))
                foreach (var (a, b, c) in some)
                {
                    float most = Mathf.Max((b - a).magnitude, Mathf.Max((c - a).magnitude, (c - b).magnitude));
                    int n = Mathf.Max(1, Mathf.CeilToInt(most / 0.065f));
                    for (int i = 0; i <= n; i++)
                        for (int j = 0; j <= n - i; j++)
                        {
                            var p = a + (b - a) * (i / (float)n) + (c - a) * (j / (float)n);
                            int x = Mathf.FloorToInt(p.x / Cell) - cx * Chunk, z = Mathf.FloorToInt(p.z / Cell) - cz * Chunk;
                            if (x >= 0 && z >= 0 && x < Chunk && z < Chunk && p.y > Lowest) sets[x * Chunk + z].Add((ushort)Level(p.y));
                        }
                }
            return sets.Select(s => s.OrderBy(v => v).ToArray()).ToArray();
        }

        static int Level(float y) => Mathf.FloorToInt((y - Lowest) / Rise);

        static bool Clear(ushort[] column, int from, int to)
        {
            int i = Array.BinarySearch(column, (ushort)from);
            if (i < 0) i = ~i;
            return i >= column.Length || column[i] >= to;
        }

        bool Stands(int x, int z, int y)
        {
            int high = Mathf.RoundToInt(Tall / Rise), knee = Mathf.RoundToInt(Knee / Rise);
            if (!Clear(Column(x, z), y + 1, y + high)) return false;
            foreach (var (dx, dz) in disc)
                if (!Clear(Column(x + dx, z + dz), y + knee, y + high)) return false;
            return true;
        }

        IEnumerable<int> Floors(int x, int z, int near, int within)
        {
            var c = Column(x, z);
            int i = Array.BinarySearch(c, (ushort)Mathf.Max(0, near - within));
            if (i < 0) i = ~i;
            for (; i < c.Length && c[i] <= near + within; i++)
                if (i + 1 >= c.Length || c[i + 1] > c[i] + 1) yield return c[i];
        }

        public void Walk(Vector3 from)
        {
            int x = Mathf.FloorToInt(from.x / Cell), z = Mathf.FloorToInt(from.z / Cell), step = Mathf.RoundToInt(Step / Rise);
            var open = new Queue<(int x, int z, int y)>();
            foreach (int y in Floors(x, z, Level(from.y), 8))
                if (Stands(x, z, y) && reached.Add((x, z, y))) open.Enqueue((x, z, y));
            while (open.Count > 0)
            {
                var c = open.Dequeue();
                foreach (var (dx, dz) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    int u = c.x + dx, w = c.z + dz;
                    if (!within(new Vector2((u + 0.5f) * Cell, (w + 0.5f) * Cell))) continue;
                    foreach (int y in Floors(u, w, c.y, step))
                        if (!reached.Contains((u, w, y)) && Stands(u, w, y))
                        {
                            reached.Add((u, w, y));
                            open.Enqueue((u, w, y));
                        }
                }
            }
        }

        public int Count => reached.Count;

        public bool Came(Vector3 to, float off, float up = 0.3f)
        {
            int r = Mathf.CeilToInt(off / Cell), x = Mathf.FloorToInt(to.x / Cell), z = Mathf.FloorToInt(to.z / Cell), lo = Level(to.y - up), hi = Level(to.y + up);
            for (int dx = -r; dx <= r; dx++)
                for (int dz = -r; dz <= r; dz++)
                    for (int y = lo; y <= hi; y++)
                        if (reached.Contains((x + dx, z + dz, y))) return true;
            return false;
        }

        public bool High(Vector3 at)
        {
            int x = Mathf.FloorToInt(at.x / Cell), z = Mathf.FloorToInt(at.z / Cell);
            return !Clear(Column(x, z), Level(at.y + Knee), Level(at.y + Tall));
        }

        public string Told(Vector3 at)
        {
            int x = Mathf.FloorToInt(at.x / Cell), z = Mathf.FloorToInt(at.z / Cell);
            var said = Floors(x, z, Level(at.y), 8).Select(y => $"{Lowest + y * Rise - at.y:0.00}{(reached.Contains((x, z, y)) ? " REACHED" : Stands(x, z, y) ? " stands" : " no: " + string.Join("/", disc.Where(d => !Clear(Column(x + d.x, z + d.z), y + 7, y + 34)).Select(d => $"{d.x},{d.z}:" + string.Join(",", Column(x + d.x, z + d.z).Where(v => v >= y + 7 && v < y + 34).Select(v => $"{(v - y) * Rise:0.00}")))))}");
            return string.Join(" | ", said);
        }

        public string Why(Vector3 at)
        {
            int x = Mathf.FloorToInt(at.x / Cell), z = Mathf.FloorToInt(at.z / Cell);
            return string.Join(" ", Column(x, z).Where(v => Mathf.Abs(Lowest + v * Rise - at.y) < 2.6f).Select(v => $"{Lowest + v * Rise - at.y:0.00}"));
        }
    }

    [Test]
    public void APersonWalksEveryStreetEveryDoorEveryStairAndEveryFloorOnWhatIsDrawn()
    {
        var plan = TestGroundVillages.Plan(BoneLanding.Key);
        var worked = TestGrounds.Of(BoneLanding.Key);
        var paths = BoneLanding.Houses.ToDictionary(h => h.name, h => BoneLanding.DoorPath(h).line);
        float FromPath(BoneHouse h, Vector2 p)
        {
            float best = 99f;
            var line = paths[h.name];
            for (int i = 1; i < line.Length; i++)
            {
                var ab = line[i] - line[i - 1];
                best = Mathf.Min(best, Vector2.Distance(p, line[i - 1] + ab * Mathf.Clamp01(Vector2.Dot(p - line[i - 1], ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f))));
            }
            return best;
        }
        bool Within(Vector2 p) => BoneLandingWays.All.Any(w => w.Off(p, out _, out _) < w.half + 1.6f) || BoneLandingWays.Levels.Any(l => l.Outside(p) < 0.5f) || BoneLanding.Houses.Any(h => Mathf.Abs(Vector2.Dot(p - h.at, h.Across)) < h.wide * 0.5f + 0.5f && Mathf.Abs(Vector2.Dot(p - h.at, h.Front)) < h.deep * 0.5f + 1.2f || FromPath(h, p) < 1f);
        var known = new Dictionary<(int, int), bool>();
        bool Near(Vector2 p)
        {
            var key = (Mathf.FloorToInt(p.x / 0.5f), Mathf.FloorToInt(p.y / 0.5f));
            if (!known.TryGetValue(key, out bool k)) known[key] = k = Within(new Vector2((key.Item1 + 0.5f) * 0.5f, (key.Item2 + 0.5f) * 0.5f));
            return k;
        }
        var town = new Town(worked.Height, Near);
        foreach (var (r, corner, turn) in plan.pieces) if (r.type != BoneTownWorks.People) town.Add(r, corner, turn);
        foreach (var b in plan.buildings) town.Add(SettlementKinds.Make(b), new Vector3(CottageDress.Corner(b).x, b.floor, CottageDress.Corner(b).y), b.Turn);
        town.Walk(new Vector3(232f, worked.Height(232f, 279f), 279f));
        TestContext.Out?.WriteLine($"{town.Count} places stood on");
        var not = new List<string>();
        void To(string what, Vector3 at, float off)
        {
            if (!town.Came(at, off)) not.Add($"{what} ({at.x:0.0}, {at.y:0.0}, {at.z:0.0}; what is drawn there: {town.Why(at)})");
        }
        foreach (var w in BoneLandingWays.All)
            for (float s = 0.5f; s < w.Length; s += 3f)
            {
                var p = w.At(s, out _, out _);
                To($"{w.name} at {s:0} m", new Vector3(p.x, worked.Height(p.x, p.y), p.y), w.half * 0.7f);
            }
        foreach (var h in BoneLanding.Houses)
        {
            var b = BoneLanding.Building(h);
            Vector3 In(float x, float y, float z)
            {
                var p = h.at + h.Across * (x - h.wide * 0.5f) + h.Front * (h.deep * 0.5f - z);
                return new Vector3(p.x, b.floor + y, p.y);
            }
            if (h.kit == BoneLandingKit.RibHouse)
            {
                var f = BoneHouses.FrameOf(b);
                To($"{h.name}: inside its door", In(f.door, 0f, f.shell.front + 0.8f), 0.3f);
                var fire = BoneHouses.FireAt(f);
                To($"{h.name}: by its hearth", In(f.tall ? f.mid : f.mid + f.hand, 0f, fire.z), 0.6f);
                To($"{h.name}: at its back", In(f.mid, 0f, f.room1 - 1.6f), 1f);
                if (!f.tall) continue;
                To($"{h.name}: at its stair's foot", In(f.StairX, 0f, f.stairFrom - 0.25f), 0.3f);
                To($"{h.name}: at its stair's head", In(f.StairX, BoneFrame.Level, f.StairTo + 0.3f), 0.3f);
                To($"{h.name}: at its upper window", In(f.mid, BoneFrame.Level, f.shell.Face(BoneFrame.Level) + 1.2f), 0.6f);
            }
            else if (h.kit == BoneLandingKit.KelpHut) To($"{h.name}: by its hearth", In(h.wide * 0.5f + 0.9f, 0f, h.deep - Mathf.Min(h.wide * 0.5f, 2.6f) - 0.1f), 0.4f);
            else if (h.kit == BoneLandingKit.Vault || h.kit == BoneLandingKit.TryWorks) To($"{h.name}: inside", In(h.wide * 0.5f, 0f, 2.6f), 0.5f);
            else if (h.kit == BoneLandingKit.RibHall) To("before the Ear", In(h.wide * 0.5f, 0f, BoneGreat.HallFirst + BoneGreat.HallStep * (BoneGreat.Pairs - 1) - 1.6f), 0.4f);
            else
            {
                float mid = h.wide * 0.5f;
                To("the skull's stair, its first head", In(mid + 6.1f, BoneGreat.Landing, 25.8f - BoneGreat.Beak), 0.4f);
                foreach (float x in new[] { -4.5f, 0f, 4.5f }) To("the gallery behind the skull's eyes", In(mid + x, BoneGreat.Gallery, 17.2f - BoneGreat.Beak), 0.5f);
                To("the back of the skull", In(mid, 0f, 28.6f - BoneGreat.Beak), 0.5f);
            }
        }
        foreach (var g in new[] { BoneLandingWays.NewaGreen, BoneLandingWays.Green, BoneLandingWays.WellYard, BoneLandingWays.MarketPlace, BoneLandingWays.HallYard, BoneLandingWays.Tail }) To(g.name, new Vector3(g.at.x, worked.Height(g.at.x, g.at.y), g.at.y), 2.5f);
        string look = Environment.GetEnvironmentVariable("BONE_LOOK");
        if (look != null)
        {
            var h = BoneLanding.Houses.First(o => o.name == look);
            float level = float.Parse(Environment.GetEnvironmentVariable("BONE_LEVEL") ?? "0", System.Globalization.CultureInfo.InvariantCulture);
            for (float z = -1.4f; z < h.deep; z += 0.2f)
                TestContext.Out?.WriteLine($"{z,5:0.0} " + string.Concat(Enumerable.Range(0, (int)(h.wide / 0.1f)).Select(i =>
                {
                    var p = h.at + h.Across * (i * 0.1f - h.wide * 0.5f) + h.Front * (h.deep * 0.5f - z);
                    var at = new Vector3(p.x, BoneLanding.FloorOf(h) + level, p.y);
                    return town.Came(at, 0f, 0.15f) ? "o" : town.High(at) ? "#" : ".";
                })));
        }
        if (look != null)
        {
            var h = BoneLanding.Houses.First(o => o.name == look);
            foreach (var (r, corner, turn) in plan.pieces)
            {
                r.Footprint(out var lo, out var hi);
                foreach (var g in r.grown) foreach (var v in g.vertices) { lo = Vector3.Min(lo, v); hi = Vector3.Max(hi, v); }
                var by = Quaternion.Euler(0f, turn, 0f);
                var o = h.Door + h.Front * 0.7f;
                var near = Quaternion.Euler(0f, -turn, 0f) * (new Vector3(o.x, corner.y, o.y) - corner);
                if (near.x > lo.x - 0.4f && near.x < hi.x + 0.4f && near.z > lo.z - 0.4f && near.z < hi.z + 0.4f) TestContext.Out?.WriteLine($"NEAR {r.type} at {corner} turned {turn:0}, from its floor {corner.y - BoneLanding.FloorOf(h):0.00}, {lo} to {hi}");
            }
        }
        if (look != null && Environment.GetEnvironmentVariable("BONE_LEVEL") != "0")
        {
            var h = BoneLanding.Houses.First(o => o.name == look);
            var f = BoneHouses.FrameOf(BoneLanding.Building(h));
            for (float z = 4f; z < 6f; z += 0.1f)
            {
                var p = h.at + h.Across * (f.StairX - h.wide * 0.5f) + h.Front * (h.deep * 0.5f - z);
                float y = Mathf.Min(BoneFrame.Level, (z - f.stairFrom) / BoneFrame.StairRun * BoneFrame.Level);
                var at = new Vector3(p.x, BoneLanding.FloorOf(h) + y, p.y);
                TestContext.Out?.WriteLine($"DBG {z:0.0} up {y:0.00}: {town.Told(at)}");
            }
        }
        Assert.IsEmpty(not, $"{not.Count} places not come to:\n" + string.Join("\n", not.Take(60)));
    }

    [Test]
    public void ItWorksAsATown()
    {
        var plan = TestGroundVillages.Plan(BoneLanding.Key);
        foreach (var h in BoneTownSums.Homes)
        {
            Assert.LessOrEqual(h.water, 100f, $"{h.house.name}: its walk to water");
            if (h.home.children > 0) Assert.LessOrEqual(h.green, 150f, $"{h.house.name}: its children's walk to a green");
        }
        Assert.Less(BoneTownSums.Homes.Count(h => h.work < 0.1f), BoneTownSums.Homes.Length / 2);
        Assert.Greater(BoneTownSums.Lit(plan, w => w.kind is BoneWayKind.Spine or BoneWayKind.Stair, 7.5f), 0.95f, "a lamp in reach on the main way");
        Assert.Greater(BoneTownSums.Lit(plan, _ => true, 12.5f), 0.8f, "a lamp in reach on all the ways");
        Assert.Greater(BoneTownSums.Seen(), 0.8f, "something tall to steer by");
        foreach (BoneHour hour in Enum.GetValues(typeof(BoneHour)))
        {
            int main = Mathf.Max(BoneTownSums.Busiest(hour, BoneLandingWays.Spine), BoneTownSums.Busiest(hour, BoneLandingWays.Stair));
            foreach (var w in BoneLandingWays.All.Where(w => w.kind is BoneWayKind.Lane or BoneWayKind.Path)) Assert.LessOrEqual(BoneTownSums.Busiest(hour, w.name), main, $"{w.name} is busier than the main way at {hour}");
        }
        foreach (var (_, name) in BoneTownWorks.WallGates)
        {
            var gate = plan.pieces.Single(p => p.recipe.type == name);
            Assert.IsTrue(BoneLandingWays.All.Any(w => w.Off(new Vector2(gate.corner.x, gate.corner.z), out _, out _) < 1f), $"no way goes out by {name}");
        }
    }

    [Test]
    public void NoTwoHomesAreFurnishedAlike()
    {
        var told = BoneHomes.All.GroupBy(h => h.Told).Where(g => g.Count() > 1).Select(g => string.Join(" and ", g.Select(h => h.name))).ToList();
        Assert.IsEmpty(told, string.Join("; ", told));
        foreach (var h in BoneLanding.Houses.Where(h => h.lived)) Assert.IsNotNull(BoneHomes.Of(h.name));
    }
}
