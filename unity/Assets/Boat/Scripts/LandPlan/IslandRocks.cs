using System.Collections.Generic;
using UnityEngine;

// The rocks on an island's land (B82): outcrops on the high ground, boulders on the steep slopes and a few
// lone ones on the grass, scree at the foot of steep ground and stones on the beaches; none on a cay. Where
// each lies, its size and its shape are the island's seed's (D2). Each is a shape of its own made from
// numbers (RockLump, RockForm: round, split, in slabs or crumbled, as the island's stone wears), set on the island's own ground as drawn, every point of its
// foot just under it. All of an island's rocks are one mesh, worked out with its ground on another thread;
// far off only the big ones are drawn.
public static class IslandRocks
{
    public enum Kind { Outcrop, Boulder, Scree, Stone, Column, Block }

    public const float Cell = 5f, FarFrom = 2f, BesideEvery = 9f;
    public const int Most = 700, MostTall = 2600, MostHeadland = 40, MostInStream = 260;
    public const float MouthClear = 8f, PoolClear = 16f, StreamEvery = 1.5f, StreamBed = 0.6f, HeadlandTop = 6f, HeadlandShare = 0.7f;

    public struct Rock
    {
        public Kind kind;
        public Vector3 at, size;
        public Quaternion turn;
        public RockShape shape;
        public float own;
        public int first, count, round;
        internal int seed;
        internal CragTold told;
    }

    public sealed class Made
    {
        public readonly List<Rock> rocks = new();
        public Vector3[] verts, normals, farVerts, farNormals, worn;
        public Color[] colors, farColors;
        public Vector4[] looks, farLooks, lichens, farLichens, edges;
        public float[] lichen, bright, moss, inner;
        public Vector2[] turns;
        public int[] tris, farTris; public StoneFeet feet;
        internal readonly Dictionary<long, List<int>> near = new();
        internal int indexed;
        internal float widest;
    }

    public static float GroundAt(float[] heights, int n, float step, float half, Vector2 local)
    {
        float fx = (local.x + half) / step, fz = (local.y + half) / step;
        int i = Mathf.Clamp(Mathf.FloorToInt(fx), 0, n - 2), j = Mathf.Clamp(Mathf.FloorToInt(fz), 0, n - 2);
        float u = Mathf.Clamp01(fx - i), v = Mathf.Clamp01(fz - j);
        float a = heights[j * n + i], b = heights[j * n + i + 1], c = heights[(j + 1) * n + i], d = heights[(j + 1) * n + i + 1];
        return IslandPlan.Between(a, b, c, d, u, v);
    }

    struct Candidate
    {
        public Vector2 local;
        public Vector3 normal;
        public Kind kind;
        public Vector3 size;
    }

    public static Made Build(IslandPlan plan, float[] heights, int n, float step, List<Vector2> clearOf) => Build(IslandWorld.Current.Options, plan, heights, n, step, clearOf);

    public static Made Build(IslandOptions options, IslandPlan plan, float[] heights, int n, float step, List<Vector2> clearOf) => Build(options, plan, heights, n, step, clearOf, Vector2.zero);

    public static Made Build(IslandOptions options, IslandPlan plan, float[] heights, int n, float step, List<Vector2> clearOf, Vector2 weatherFrom, System.Func<Vector2, bool> broken = null)
    {
        var made = new Made();
        bool any = plan.kind != IslandKind.Cay && !plan.living && !options.rocksHidden;
        var verts = new List<Vector3>(any ? 32768 : 0);
        var tris = new List<int>(any ? 32768 : 0);
        if (any)
        {
            var laid = new Laying(plan, heights, n, step);
            float peak = 0f;
            foreach (float h in heights) peak = Mathf.Max(peak, h);
            float Ground(Vector2 l) => laid.Ground(l);
            var stems = WithinReach.Of(laid.FromPlan(clearOf), RockGround.ClearOfStem);
            OnTheGround(plan, made, laid.half, stems, Ground, peak, verts, tris);
            if (plan.path != null) BesideThePath(plan, made, stems, Ground, verts, tris);
            if (plan.kind == IslandKind.Tall && plan.tall != null) InTheStream(plan, made, Ground, verts, tris);
            if (plan.villageRound > 0f) OnTheHeadlands(plan, made, stems, Ground, verts, tris);
            if (plan.made is ILeftByWater { Left: true } left) LeftByWater(plan, made, left.StonesLeft, stems, Ground, verts, tris);
            GreatRocks.Lay(made, r => broken == null && plan.Places == null || GreatRocks.Stays(plan, laid.moved ? laid.ToPlan(r.at) : r.at, r.size, broken), Ground, verts, tris);
            RockWeathering.Weathered(plan, made, Ground, peak, weatherFrom.normalized);
            if (laid.moved)
            {
                for (int k = 0; k < verts.Count; k++) verts[k] = laid.ToPlan(verts[k]);
                for (int k = 0; k < made.rocks.Count; k++)
                {
                    var r = made.rocks[k];
                    r.at = laid.ToPlan(r.at);
                    made.rocks[k] = r;
                }
            }
            if (plan.Places != null || broken != null) (verts, tris) = OffThePlaces(plan, made, verts, broken);
        }
        made.verts = verts.ToArray();
        made.tris = tris.ToArray();
        var faces = RockWeathering.FlatNormals(made.verts);
        made.normals = faces;
        made.looks = RockWeathering.Looks(plan, made.rocks, made.verts.Length);
        MeetsTheGround(made, weatherFrom.normalized, l => GroundAt(heights, n, step, plan.half, l));
        made.normals = RockWeathering.WornNormals(made, faces);
        made.colors = RockWeathering.Colours(plan, made, faces);
        (made.edges, made.turns, made.inner, made.worn) = RockEdges.Of(made, faces);
        Far(made);
        return made;
    }

    static void MeetsTheGround(Made made, Vector2 weatherFrom, System.Func<Vector2, float> ground)
    {
        made.lichens = RockWeathering.Lichens(made, weatherFrom, ground);
        made.feet = StoneFeet.Of(made);
        RockWeathering.Banked(made, ground);
    }

    public static List<Rock> OnOpenGround(IslandPlan plan, float[] heights, int n, float step, List<Vector2> clearOf)
    {
        var made = new Made();
        if (plan.kind == IslandKind.Cay || plan.living || IslandWorld.Current.Options.rocksHidden) return made.rocks;
        var laid = new Laying(plan, heights, n, step);
        float peak = 0f;
        foreach (float h in heights) peak = Mathf.Max(peak, h);
        OnTheGround(plan, made, laid.half, WithinReach.Of(laid.FromPlan(clearOf), RockGround.ClearOfStem), laid.Ground, peak, new List<Vector3>(), new List<int>());
        if (laid.moved)
            for (int k = 0; k < made.rocks.Count; k++)
            {
                var r = made.rocks[k];
                r.at = laid.ToPlan(r.at);
                made.rocks[k] = r;
            }
        return made.rocks;
    }

    static void OnTheGround(IslandPlan plan, Made made, float half, WithinReach<Vector2> stems, System.Func<Vector2, float> ground, float peak, List<Vector3> verts, List<int> tris)
    {
        int cells = Mathf.FloorToInt(half * 2f / Cell), most = Laying.Most(plan, MostOf(plan));
        var all = new List<Laying.Cell>(Laying.Cells(plan, half, cells, Cell));
        var found = new Candidate?[all.Count];
        GridRows.Each(all.Count, k =>
        {
            int cx = all[k].x, cz = all[k].z, index = all[k].index;
            var local = new Vector2(-half + (cx + 0.5f + (U(plan, index, 1) - 0.5f) * 0.9f) * Cell, -half + (cz + 0.5f + (U(plan, index, 2) - 0.5f) * 0.9f) * Cell);
            float h = ground(local);
            if (h < (plan.kind == IslandKind.Tall ? RockGround.WaterlineFrom : 0.35f)) return;
            var normal = NormalAt(ground, local);
            float slope = Mathf.Sqrt(1f / (normal.y * normal.y) - 1f);
            if (!RockGround.Choose(plan, local, h, slope, peak, ground, U(plan, index, 3), out var kind)) return;
            if (Ploughed(plan, local) || !RockGround.Clear(plan, local, stems)) return;
            var size = RockLump.SizeOf(kind, U(plan, index, 4), U(plan, index, 5), U(plan, index, 6));
            if (!RockGround.OffThePath(plan, local, size.x)) return;
            found[k] = new Candidate { local = local, normal = normal, kind = kind, size = size };
        });
        for (int k = 0; k < all.Count; k++)
        {
            if (made.rocks.Count >= most) break;
            if (!found[k].HasValue) continue;
            int index = all[k].index;
            var c = found[k].Value;
            var local = c.local;
            var normal = c.normal;
            var kind = c.kind;
            var size = c.size;
            if (!Apart(made, local, size.x)) continue;
            var up = Vector3.Lerp(Vector3.up, normal, RockLump.TiltOf(kind)).normalized;
            var turn = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, U(plan, index, 7) * 360f, 0f);
            if (!RockLump.Lay(plan.seed * 7919 + index, kind, local, size, turn, ground, verts, tris, out var rock, 0f, ShapeOf(plan, kind, index))) continue;
            made.rocks.Add(rock);
            if (kind == Kind.Column) Beside(plan, index, rock, made, stems, ground, verts, tris);
        }
    }

    public const float SunkLeast = 0.12f, SunkMost = 0.38f, InTheStreamLeast = 1.1f, StreamDeep = 0.3f;

    static void LeftByWater(IslandPlan plan, Made made, IReadOnlyList<Vector3> stones, WithinReach<Vector2> stems, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris)
    {
        for (int k = 0; k < stones.Count; k++)
        {
            int index = 980000 + k;
            var local = new Vector2(stones[k].x, stones[k].y);
            float wide = stones[k].z;
            bool wet = ((ILeftByWater)plan.made).InWater(local);
            if (wet && wide < InTheStreamLeast || !RockGround.Clear(plan, local, stems, wet) || !RockGround.OffThePath(plan, local, wide) || !Apart(made, local, wide)) continue;
            var size = new Vector3(wide, wide * Mathf.Lerp(0.55f, 0.85f, U(plan, index, 5)), wide * Mathf.Lerp(0.7f, 1f, U(plan, index, 6)));
            var turn = Quaternion.FromToRotation(Vector3.up, Vector3.Lerp(Vector3.up, NormalAt(ground, local), 0.6f).normalized) * Quaternion.Euler(0f, U(plan, index, 7) * 360f, 0f);
            if (RockLump.Lay(plan.seed * 7919 + index, Kind.Boulder, local, size, turn, ground, verts, tris, out var rock, Mathf.Lerp(SunkLeast, SunkMost, U(plan, index, 8)) + (wet ? StreamDeep / size.y : 0f), ShapeOf(plan, Kind.Boulder, index, true))) made.rocks.Add(rock);
        }
    }

    static RockShape ShapeOf(IslandPlan plan, Kind kind, int index, bool rolled = false) => RockForm.Chosen(RockForm.WearOf(plan.made, kind), kind, rolled || kind == Kind.Stone, U(plan, index, 667));

    static bool Ploughed(IslandPlan plan, Vector2 local) => plan.planted?.living != null && plan.made != null && plan.made.UnderAt(local, out _) == MadeLook.Field;

    static void Far(Made made)
    {
        int far = 0;
        foreach (var r in made.rocks)
            if (r.size.x >= FarFrom) far += r.count;
        made.farVerts = new Vector3[far];
        made.farNormals = new Vector3[far];
        made.farColors = new Color[far];
        made.farLooks = made.looks != null ? new Vector4[far] : null;
        made.farLichens = new Vector4[far];
        made.farTris = new int[far];
        int at = 0;
        foreach (var r in made.rocks)
        {
            if (r.size.x < FarFrom) continue;
            System.Array.Copy(made.verts, r.first, made.farVerts, at, r.count);
            System.Array.Copy(made.normals, r.first, made.farNormals, at, r.count);
            System.Array.Copy(made.colors, r.first, made.farColors, at, r.count);
            if (made.looks != null) System.Array.Copy(made.looks, r.first, made.farLooks, at, r.count);
            System.Array.Copy(made.lichens, r.first, made.farLichens, at, r.count);
            at += r.count;
        }
        for (int k = 0; k < far; k++) made.farTris[k] = k;
    }

    static (List<Vector3> verts, List<int> tris) OffThePlaces(IslandPlan plan, Made made, List<Vector3> verts, System.Func<Vector2, bool> broken)
    {
        var rocks = new List<Rock>();
        var lichen = new List<float>();
        var bright = new List<float>();
        var moss = new List<float>();
        var kept = new List<Vector3>(verts.Count);
        var tris = new List<int>(verts.Count);
        for (int k = 0; k < made.rocks.Count; k++)
        {
            var r = made.rocks[k];
            if (!GreatRocks.Stays(plan, r.at, r.size, broken)) continue;
            int first = kept.Count;
            for (int v = 0; v < r.count; v++)
            {
                tris.Add(kept.Count);
                kept.Add(verts[r.first + v]);
            }
            r.first = first;
            rocks.Add(r);
            lichen.Add(made.lichen[k]);
            bright.Add(made.bright[k]);
            moss.Add(made.moss[k]);
        }
        made.rocks.Clear();
        made.rocks.AddRange(rocks);
        made.lichen = lichen.ToArray();
        made.bright = bright.ToArray();
        made.moss = moss.ToArray();
        return (kept, tris);
    }

    static int MostOf(IslandPlan plan) => plan.kind == IslandKind.Tall ? MostTall : Most;

    static void Beside(IslandPlan plan, int index, Rock first, Made made, WithinReach<Vector2> clearOf, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris)
    {
        int more = 1 + Mathf.FloorToInt(U(plan, index, 9) * 3f);
        float start = U(plan, index, 10) * 360f;
        for (int k = 0; k < more && made.rocks.Count < Laying.Most(plan, MostOf(plan)); k++)
        {
            int sub = index * 8 + k + 1;
            float a = (start + k * 60f + (U(plan, sub, 11) - 0.5f) * 20f) * Mathf.Deg2Rad;
            var size = new Vector3(first.size.x * Mathf.Lerp(0.8f, 1.15f, U(plan, sub, 12)), 0f, 0f);
            size.y = first.size.y * Mathf.Lerp(0.45f, 1.1f, U(plan, sub, 13));
            size.z = size.x;
            var local = new Vector2(first.at.x, first.at.z) + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (first.size.x + size.x) * 0.47f;
            if (!RockGround.Clear(plan, local, clearOf) || !RockGround.OffThePath(plan, local, size.x)) continue;
            var turn = Quaternion.Euler(0f, U(plan, sub, 14) * 60f, 0f);
            if (RockLump.Lay(plan.seed * 7919 + 500000 + sub, Kind.Column, local, size, turn, ground, verts, tris, out var rock, 0f, ShapeOf(plan, Kind.Column, sub))) made.rocks.Add(rock);
        }
    }

    internal static float U(IslandPlan plan, int index, int salt) => Seeded.Unit(plan.seed * 31 + salt * 1013, 700000 + index);

    static Vector3 NormalAt(System.Func<Vector2, float> ground, Vector2 local)
    {
        const float d = 2f;
        float dx = (ground(local + new Vector2(d, 0f)) - ground(local - new Vector2(d, 0f))) / (2f * d);
        float dz = (ground(local + new Vector2(0f, d)) - ground(local - new Vector2(0f, d))) / (2f * d);
        return new Vector3(-dx, 1f, -dz).normalized;
    }

    static void InTheStream(IslandPlan plan, Made made, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris)
    {
        var t = plan.tall;
        float next = 0f, along = 0f;
        int placed = 0;
        for (int i = 1; i < t.stream.Count && placed < MostInStream; i++)
        {
            var a = t.stream[i - 1];
            var b = t.stream[i];
            float length = (b - a).magnitude;
            while (next <= along + length && placed < MostInStream)
            {
                int index = 950000 + placed * 4 + i;
                var world = Vector2.Lerp(a, b, length > 1e-4f ? (next - along) / length : 0f);
                next += Mathf.Lerp(StreamEvery * 0.5f, StreamEvery * 1.5f, U(plan, index, 1));
                if ((world - t.waterfallFoot).magnitude < PoolClear || (world - t.streamMouth).magnitude < MouthClear) continue;
                var across = new Vector2(b.y - a.y, a.x - b.x).normalized;
                var local = world - plan.centre + across * ((U(plan, index, 2) - 0.5f) * 2f * StreamBed);
                var size = RockLump.SizeOf(Kind.Stone, U(plan, index, 3), U(plan, index, 4), U(plan, index, 5));
                if (!Apart(made, local, size.x)) continue;
                var turn = Quaternion.Euler(0f, U(plan, index, 6) * 360f, 0f);
                if (RockLump.Lay(plan.seed * 7919 + index, Kind.Stone, local, size, turn, ground, verts, tris, out var rock, 0f, ShapeOf(plan, Kind.Stone, index, true)))
                {
                    made.rocks.Add(rock);
                    placed++;
                }
            }
            along += length;
        }
    }

    static void OnTheHeadlands(IslandPlan plan, Made made, WithinReach<Vector2> clearOf, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris)
    {
        float half = plan.AnchorHalf;
        int placed = 0, cells = Mathf.FloorToInt(half * 2f / Cell), most = Laying.Most(plan, MostHeadland);
        foreach (var cell in Laying.Cells(plan, half, cells, Cell))
        {
            if (placed >= most) break;
            int cx = cell.x, cz = cell.z, index = 980000 + cell.index;
            var local = new Vector2(-half + (cx + U(plan, index, 1)) * Cell, -half + (cz + U(plan, index, 2)) * Cell);
            float h = ground(local);
            if (h < 0.5f || h > HeadlandTop || !RockGround.Headland(ground, local)) continue;
            if (U(plan, index, 3) > HeadlandShare || !RockGround.Clear(plan, local, clearOf)) continue;
            var size = RockLump.SizeOf(Kind.Boulder, U(plan, index, 4), U(plan, index, 5), U(plan, index, 6));
            if (!RockGround.OffThePath(plan, local, size.x) || !Apart(made, local, size.x)) continue;
            var turn = Quaternion.Euler(0f, U(plan, index, 7) * 360f, 0f);
            if (RockLump.Lay(plan.seed * 7919 + index, Kind.Boulder, local, size, turn, ground, verts, tris, out var rock, 0f, ShapeOf(plan, Kind.Boulder, index)))
            {
                made.rocks.Add(rock);
                placed++;
            }
        }
    }

    static void BesideThePath(IslandPlan plan, Made made, WithinReach<Vector2> clearOf, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris)
    {
        var path = plan.path;
        float next = 14f, along = 0f;
        for (int i = 1; i + 1 < path.points.Count && made.rocks.Count < Laying.Most(plan, Most); i++)
        {
            along += (path.points[i] - path.points[i - 1]).magnitude;
            if (along < next) continue;
            int index = 900000 + i;
            next = along + Mathf.Lerp(BesideEvery * 0.5f, BesideEvery * 1.5f, U(plan, index, 1));
            float pick = U(plan, index, 2);
            var kind = pick < 0.5f ? Kind.Boulder : pick < 0.8f ? Kind.Scree : Kind.Stone;
            var size = RockLump.SizeOf(kind, U(plan, index, 4), U(plan, index, 5), U(plan, index, 6));
            float side = U(plan, index, 3) < 0.5f ? -1f : 1f;
            var p = path.points[i];
            var world = new Vector2(p.x, p.z) + path.Side(i) * (side * (HillPath.Worn + RockGround.PathClear + size.x * 0.55f + 0.3f + U(plan, index, 8) * 1.2f));
            var local = world - plan.Anchor;
            if (!RockGround.Clear(plan, local, clearOf) || !RockGround.OffThePath(plan, local, size.x) || !Apart(made, local, size.x)) continue;
            var normal = NormalAt(ground, local);
            var up = Vector3.Lerp(Vector3.up, normal, RockLump.TiltOf(kind)).normalized;
            var turn = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, U(plan, index, 7) * 360f, 0f);
            if (RockLump.Lay(plan.seed * 7919 + index, kind, local, size, turn, ground, verts, tris, out var rock, 0f, ShapeOf(plan, kind, index))) made.rocks.Add(rock);
        }
    }

    public const float ApartCell = 4f;

    static long CellKey(int i, int j) => ((long)i << 32) ^ (uint)j;

    static bool Apart(Made made, Vector2 local, float wide)
    {
        var rocks = made.rocks;
        for (; made.indexed < rocks.Count; made.indexed++)
        {
            var r = rocks[made.indexed];
            made.widest = Mathf.Max(made.widest, r.size.x);
            long key = CellKey(Mathf.FloorToInt(r.at.x / ApartCell), Mathf.FloorToInt(r.at.z / ApartCell));
            if (!made.near.TryGetValue(key, out var list)) made.near[key] = list = new List<int>();
            list.Add(made.indexed);
        }
        int span = Mathf.CeilToInt((made.widest + wide) * 0.42f / ApartCell);
        int ci = Mathf.FloorToInt(local.x / ApartCell), cj = Mathf.FloorToInt(local.y / ApartCell);
        for (int dj = -span; dj <= span; dj++)
            for (int di = -span; di <= span; di++)
            {
                if (!made.near.TryGetValue(CellKey(ci + di, cj + dj), out var list)) continue;
                foreach (int k in list)
                {
                    var r = rocks[k];
                    float d = (new Vector2(r.at.x, r.at.z) - local).magnitude;
                    if (d < (r.size.x + wide) * 0.42f) return false;
                }
            }
        return true;
    }

    public const float BeachTop = RockGround.BeachTop;

    public const float CoveOut = RockGround.CoveOut;

    public const float LandingClear = RockGround.LandingClear;

    public const float HeadlandSea = RockGround.HeadlandSea;

    public const float WaterlineTo = RockGround.WaterlineTo;
}
