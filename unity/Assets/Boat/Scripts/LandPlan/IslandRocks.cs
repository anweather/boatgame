using System.Collections.Generic;
using UnityEngine;

// The rocks on an island's land (B82): outcrops on the high ground, boulders on the steep slopes and a few
// lone ones on the grass, scree at the foot of steep ground and stones on the beaches; none on a cay. Where
// each lies, its size and its shape are the island's seed's (D2). Each is a jagged faceted lump made from
// numbers (the 5e game's RockSpire, reworked), set on the island's own ground as drawn, every point of its
// foot just under it. All of an island's rocks are one mesh, worked out with its ground on another thread;
// far off only the big ones are drawn.
public static class IslandRocks
{
    public enum Kind { Outcrop, Boulder, Scree, Stone, Column, Block }

    public const float Cell = 5f, Sunk = 0.12f, FarFrom = 2f, BeachTop = 1.6f, WashedUpClear = 0.25f, FootAbove = 1.2f, Lowest = 0.28f, PathClear = 0.6f, ClearOfStem = 4.5f, TopClear = 1.6f, BareRoom = 2.5f, BesideEvery = 9f;
    public const int Most = 700, MostTall = 2600, MostHeadland = 40, MostInStream = 260;
    public const float CoveOut = 25f, LandingClear = 14f, MouthClear = 8f, PoolClear = 16f, StreamEvery = 1.5f, StreamBed = 0.6f, HeadlandSea = 30f, HeadlandTop = 6f, OutcropSteep = 1.2f, HeadlandShare = 0.7f;
    public const float WaterlineFrom = -4f, WaterlineTo = 4f, AboveTheSea = 0.6f;
    public const float LichenEverywhere = 0.2f, LichenHighFrom = 0.45f, LichenHighFull = 0.75f, SplashTop = 1.2f, ShoreAbove = 2.5f, ShoreLooks = 40f, LeeRise = 4f, LeeTakes = 0.65f;

    public struct Rock
    {
        public Kind kind;
        public Vector3 at, size;
        public Quaternion turn;
        public int first, count;
    }

    public sealed class Made
    {
        public readonly List<Rock> rocks = new();
        public Vector3[] verts, normals, farVerts, farNormals;
        public Color[] colors, farColors;
        public Vector4[] looks, farLooks, lichens, farLichens;
        public float[] lichen, bright;
        public int[] tris, farTris;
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
        bool any = plan.kind != IslandKind.Cay && !options.rocksHidden;
        var verts = new List<Vector3>(any ? 32768 : 0);
        var tris = new List<int>(any ? 32768 : 0);
        if (any)
        {
            var laid = new Laying(plan, heights, n, step);
            float half = laid.half, peak = 0f;
            foreach (float h in heights) peak = Mathf.Max(peak, h);
            float Ground(Vector2 l) => laid.Ground(l);
            var stems = WithinReach.Of(laid.FromPlan(clearOf), ClearOfStem);
            int cells = Mathf.FloorToInt(half * 2f / Cell), most = Laying.Most(plan, MostOf(plan));
            var all = new List<Laying.Cell>(Laying.Cells(plan, half, cells, Cell));
            var found = new Candidate?[all.Count];
            GridRows.Each(all.Count, k =>
            {
                int cx = all[k].x, cz = all[k].z, index = all[k].index;
                var local = new Vector2(-half + (cx + 0.5f + (U(plan, index, 1) - 0.5f) * 0.9f) * Cell, -half + (cz + 0.5f + (U(plan, index, 2) - 0.5f) * 0.9f) * Cell);
                float h = Ground(local);
                if (h < (plan.kind == IslandKind.Tall ? WaterlineFrom : 0.35f)) return;
                var normal = NormalAt(Ground, local);
                float slope = Mathf.Sqrt(1f / (normal.y * normal.y) - 1f);
                if (!Choose(plan, local, h, slope, peak, Ground, U(plan, index, 3), out var kind)) return;
                if (!Clear(plan, local, stems)) return;
                var size = SizeOf(kind, U(plan, index, 4), U(plan, index, 5), U(plan, index, 6));
                if (!OffThePath(plan, local, size.x)) return;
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
                var up = Vector3.Lerp(Vector3.up, normal, TiltOf(kind)).normalized;
                var turn = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, U(plan, index, 7) * 360f, 0f);
                if (!Lay(plan.seed * 7919 + index, kind, local, size, turn, Ground, verts, tris, out var rock)) continue;
                made.rocks.Add(rock);
                if (kind == Kind.Column) Beside(plan, index, rock, made, stems, Ground, verts, tris);
            }
            if (plan.path != null) BesideThePath(plan, made, stems, Ground, verts, tris);
            if (plan.kind == IslandKind.Tall && plan.tall != null) InTheStream(plan, made, stems, Ground, verts, tris);
            if (plan.villageRound > 0f) OnTheHeadlands(plan, made, stems, Ground, verts, tris);
            Weathered(plan, made, Ground, peak, weatherFrom.normalized);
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
        made.normals = FlatNormals(made.verts);
        var faces = made.normals;
        made.colors = Colours(made.rocks, made.verts.Length);
        made.looks = plan.made != null ? Looks(plan.made, made.rocks, made.verts.Length) : null;
        made.lichens = Lichens(made, weatherFrom.normalized, l => GroundAt(heights, n, step, plan.half, l));
        made.normals = WornNormals(made, faces);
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
        return made;
    }

    static (List<Vector3> verts, List<int> tris) OffThePlaces(IslandPlan plan, Made made, List<Vector3> verts, System.Func<Vector2, bool> broken)
    {
        var rocks = new List<Rock>();
        var lichen = new List<float>();
        var bright = new List<float>();
        var kept = new List<Vector3>(verts.Count);
        var tris = new List<int>(verts.Count);
        for (int k = 0; k < made.rocks.Count; k++)
        {
            var r = made.rocks[k];
            if (broken != null && broken(new Vector2(r.at.x, r.at.z)) || plan.Places != null && plan.Places.Clears(new Vector2(r.at.x, r.at.z), Mathf.Max(r.size.x, r.size.z) * 0.5f)) continue;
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
        }
        made.rocks.Clear();
        made.rocks.AddRange(rocks);
        made.lichen = lichen.ToArray();
        made.bright = bright.ToArray();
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
            if (!Clear(plan, local, clearOf) || !OffThePath(plan, local, size.x)) continue;
            var turn = Quaternion.Euler(0f, U(plan, sub, 14) * 60f, 0f);
            if (Lay(plan.seed * 7919 + 500000 + sub, Kind.Column, local, size, turn, ground, verts, tris, out var rock)) made.rocks.Add(rock);
        }
    }

    static float U(IslandPlan plan, int index, int salt) => Seeded.Unit(plan.seed * 31 + salt * 1013, 700000 + index);

    static Vector3 NormalAt(System.Func<Vector2, float> ground, Vector2 local)
    {
        const float d = 2f;
        float dx = (ground(local + new Vector2(d, 0f)) - ground(local - new Vector2(d, 0f))) / (2f * d);
        float dz = (ground(local + new Vector2(0f, d)) - ground(local - new Vector2(0f, d))) / (2f * d);
        return new Vector3(-dx, 1f, -dz).normalized;
    }

    public const float GrownTopsBoulders = 0.1f;

    static bool Choose(IslandPlan plan, Vector2 local, float h, float slope, float peak, System.Func<Vector2, float> ground, float roll, out Kind kind)
    {
        kind = Kind.Stone;
        var world = plan.Anchor + local;
        float clump = Mathf.Clamp01(IslandPlan.Noise(world * 0.035f + new Vector2(311f, 97f)) * 1.6f + 0.5f);
        clump *= clump;
        if (plan.kind == IslandKind.Tall && TallKind(plan, ground, local, h, slope, peak, roll, clump, out kind, out bool any)) return any;
        if (h < BeachTop)
        {
            if (slope > 0.25f) return false;
            kind = Kind.Stone;
            float beach = plan.kind == IslandKind.Atoll ? 0.12f : plan.kind == IslandKind.Islet ? 0.5f : 0.45f;
            return roll < beach * clump;
        }
        if (h < 1.6f || plan.kind == IslandKind.Atoll) return false;
        float rise = peak > 0f ? h / peak : 0f;
        bool crag = plan.kind == IslandKind.Islet;
        float chance;
        if (rise > 0.55f && slope < (crag ? 1.3f : 0.75f) && plan.Grown != null)
        {
            kind = Kind.Boulder;
            chance = GrownTopsBoulders * (0.3f + clump);
        }
        else if (rise > 0.55f && slope < (crag ? 1.3f : 0.75f))
        {
            kind = Kind.Outcrop;
            chance = (crag ? 0.4f : 0.25f) * (0.4f + clump);
        }
        else if (slope > 0.45f)
        {
            kind = Kind.Boulder;
            chance = (crag ? 0.6f : 0.4f) * (0.3f + clump);
        }
        else if (Foot(ground, local, h))
        {
            kind = Kind.Scree;
            chance = 0.5f * (0.3f + clump);
        }
        else
        {
            kind = Kind.Boulder;
            chance = 0.04f * clump;
        }
        return roll < chance;
    }

    static bool TallKind(IslandPlan plan, System.Func<Vector2, float> ground, Vector2 local, float h, float slope, float peak, float roll, float clump, out Kind kind, out bool any)
    {
        kind = Kind.Block;
        any = false;
        if (OnTheCove(plan, local, h))
        {
            kind = Kind.Boulder;
            any = roll < 0.5f * (0.3f + clump);
            return true;
        }
        bool waterline = h >= WaterlineFrom && h <= WaterlineTo;
        if (waterline && Foot(ground, local, Mathf.Max(h, 0f)))
        {
            kind = roll < 0.5f * clump + 0.1f ? Kind.Column : Kind.Block;
            any = roll < 0.95f;
            return true;
        }
        if (h < BeachTop) return h < 0.35f;
        float rise = peak > 0f ? h / peak : 0f;
        if (Foot(ground, local, h))
        {
            float chance = 0.75f * (0.3f + clump), share = roll / Mathf.Max(chance, 1e-4f);
            kind = share < 0.2f ? Kind.Column : share < 0.45f ? Kind.Boulder : share < 0.75f ? Kind.Scree : Kind.Block;
            any = roll < chance;
            return true;
        }
        if (slope > OutcropSteep || rise > 0.55f && slope < 0.75f)
        {
            kind = Kind.Outcrop;
            any = roll < 0.35f * (0.3f + clump);
            return true;
        }
        if (slope > 0.45f || rise > 0.55f)
        {
            kind = Kind.Block;
            any = roll < 0.3f * (0.3f + clump);
            return true;
        }
        any = roll < 0.04f * clump;
        return true;
    }

    static bool OnTheCove(IslandPlan plan, Vector2 local, float h)
    {
        var t = plan.tall;
        if (t == null || h < 0.35f || h > BeachTop + 1.5f) return false;
        var world = plan.centre + local;
        return (world - t.cove).magnitude < TallLand.CoveRound + CoveOut && (world - t.landing).magnitude > LandingClear
            && (world - t.landingWater).magnitude > LandingClear && (world - t.streamMouth).magnitude > MouthClear;
    }

    static void InTheStream(IslandPlan plan, Made made, WithinReach<Vector2> clearOf, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris)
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
                var size = SizeOf(Kind.Stone, U(plan, index, 3), U(plan, index, 4), U(plan, index, 5));
                if (!Apart(made, local, size.x)) continue;
                var turn = Quaternion.Euler(0f, U(plan, index, 6) * 360f, 0f);
                if (Lay(plan.seed * 7919 + index, Kind.Stone, local, size, turn, ground, verts, tris, out var rock))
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
            if (h < 0.5f || h > HeadlandTop || !Headland(ground, local)) continue;
            if (U(plan, index, 3) > HeadlandShare || !Clear(plan, local, clearOf)) continue;
            var size = SizeOf(Kind.Boulder, U(plan, index, 4), U(plan, index, 5), U(plan, index, 6));
            if (!OffThePath(plan, local, size.x) || !Apart(made, local, size.x)) continue;
            var turn = Quaternion.Euler(0f, U(plan, index, 7) * 360f, 0f);
            if (Lay(plan.seed * 7919 + index, Kind.Boulder, local, size, turn, ground, verts, tris, out var rock))
            {
                made.rocks.Add(rock);
                placed++;
            }
        }
    }

    static bool Headland(System.Func<Vector2, float> ground, Vector2 local)
    {
        int sea = 0;
        for (int k = 0; k < 12; k++)
        {
            float a = k * Mathf.PI / 6f;
            if (ground(local + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * HeadlandSea) < -0.5f) sea++;
        }
        return sea >= 7;
    }

    static bool Foot(System.Func<Vector2, float> ground, Vector2 local, float h)
    {
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            if (ground(local + way * 9f) - h > 4.5f && ground(local + way * 4.5f) - h > 1.6f) return true;
        }
        return false;
    }

    public const float LedgeClear = TallLand.LedgeFlat + 3f;

    static bool Clear(IslandPlan plan, Vector2 local, WithinReach<Vector2> clearOf)
    {
        var world = plan.Anchor + local;
        if (plan.bare != null)
            for (int k = 0; k < 5; k++)
                if (plan.bare(local + (k == 0 ? Vector2.zero : new Vector2(Mathf.Cos(k * Mathf.PI * 0.5f), Mathf.Sin(k * Mathf.PI * 0.5f)) * BareRoom))) return false;
        if (plan.built != null)
            for (int k = 0; k < 5; k++)
                if (plan.built.Kept(local + (k == 0 ? Vector2.zero : new Vector2(Mathf.Cos(k * Mathf.PI * 0.5f), Mathf.Sin(k * Mathf.PI * 0.5f)) * BareRoom))) return false;
        if (plan.tall != null && (world - plan.tall.shrineLedge).magnitude < LedgeClear) return false;
        if (plan.villageRound > 0f)
        {
            var v = world - plan.village;
            if (v.magnitude < plan.villageRound * 1.6f) return false;
            float along = Vector2.Dot(v, plan.villageWay);
            float toDock = Vector2.Dot(plan.dockFrom - plan.village, plan.villageWay) + 12f;
            if (along > 0f && along < toDock && (v - plan.villageWay * along).magnitude < 10f) return false;
        }
        if (plan.path != null && (plan.path.From(world) < HillPath.Worn + PathClear || (world - plan.path.Top).magnitude < HillPath.Pad * TopClear)) return false;
        foreach (var c in clearOf.At(local))
            if ((c - local).sqrMagnitude < ClearOfStem * ClearOfStem) return false;
        return true;
    }

    static bool OffThePath(IslandPlan plan, Vector2 local, float wide) => plan.path == null || plan.path.From(plan.Anchor + local) >= HillPath.Worn + PathClear + wide * 0.55f;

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
            var size = SizeOf(kind, U(plan, index, 4), U(plan, index, 5), U(plan, index, 6));
            float side = U(plan, index, 3) < 0.5f ? -1f : 1f;
            var p = path.points[i];
            var world = new Vector2(p.x, p.z) + path.Side(i) * (side * (HillPath.Worn + PathClear + size.x * 0.55f + 0.3f + U(plan, index, 8) * 1.2f));
            var local = world - plan.Anchor;
            if (!Clear(plan, local, clearOf) || !OffThePath(plan, local, size.x) || !Apart(made, local, size.x)) continue;
            var normal = NormalAt(ground, local);
            var up = Vector3.Lerp(Vector3.up, normal, TiltOf(kind)).normalized;
            var turn = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, U(plan, index, 7) * 360f, 0f);
            if (Lay(plan.seed * 7919 + index, kind, local, size, turn, ground, verts, tris, out var rock)) made.rocks.Add(rock);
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

    static Vector3 SizeOf(Kind kind, float a, float b, float c)
    {
        switch (kind)
        {
            case Kind.Outcrop:
            {
                float wide = Mathf.Lerp(3f, 7f, a * a);
                return new Vector3(wide, wide * Mathf.Lerp(0.6f, 1.1f, b), wide * Mathf.Lerp(0.6f, 0.9f, c));
            }
            case Kind.Boulder:
            {
                float wide = Mathf.Lerp(1f, 2.6f, a);
                return new Vector3(wide, wide * Mathf.Lerp(0.5f, 0.8f, b), wide * Mathf.Lerp(0.7f, 1f, c));
            }
            case Kind.Scree:
            {
                float wide = Mathf.Lerp(0.5f, 1.4f, a);
                return new Vector3(wide, wide * Mathf.Lerp(0.45f, 0.7f, b), wide * Mathf.Lerp(0.7f, 1f, c));
            }
            case Kind.Column:
            {
                float wide = Mathf.Lerp(0.9f, 2f, a);
                return new Vector3(wide, wide * Mathf.Lerp(1.8f, 4.5f, b), wide);
            }
            case Kind.Block:
            {
                float wide = Mathf.Lerp(1f, 3.4f, a * a);
                return new Vector3(wide, wide * Mathf.Lerp(0.45f, 0.85f, b), wide * Mathf.Lerp(0.55f, 0.95f, c));
            }
            default:
            {
                float wide = Mathf.Lerp(0.35f, 1.5f, a * a);
                return new Vector3(wide, wide * Mathf.Lerp(0.4f, 0.6f, b), wide * Mathf.Lerp(0.7f, 1f, c));
            }
        }
    }

    static float TiltOf(Kind kind) => kind == Kind.Column ? 0.1f : kind == Kind.Outcrop ? 0.35f : kind == Kind.Boulder ? 0.5f : kind == Kind.Block ? 0.9f : 0.7f;

    readonly struct Form
    {
        public readonly int sides, rings;
        public readonly float rough, lean, swell, narrow, bump;

        public Form(int sides, int rings, float rough, float lean, float swell, float narrow, float bump)
        {
            this.sides = sides;
            this.rings = rings;
            this.rough = rough;
            this.lean = lean;
            this.swell = swell;
            this.narrow = narrow;
            this.bump = bump;
        }

        public float Radius(float up) => 0.5f * (0.88f + swell * Mathf.Sin(Mathf.PI * up)) * (1f - narrow * up * up);
    }

    static Form FormOf(Kind kind) => kind switch
    {
        Kind.Outcrop => new Form(7, 4, 0.42f, 0.16f, 0.1f, 0.55f, 0.5f),
        Kind.Boulder => new Form(8, 3, 0.26f, 0.06f, 0.25f, 0.5f, 0.35f),
        Kind.Column => new Form(6, 2, 0.06f, 0.04f, 0f, 0.04f, 0.12f),
        Kind.Block => new Form(5, 1, 0.32f, 0.1f, 0f, 0.18f, 0.45f),
        _ => new Form(6, 2, 0.3f, 0.04f, 0.2f, 0.5f, 0.3f),
    };

    static bool Lay(int seed, Kind kind, Vector2 local, Vector3 size, Quaternion turn, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris, out Rock rock)
    {
        rock = default;
        var rng = new System.Random(seed);
        float R() => (float)rng.NextDouble();
        var form = FormOf(kind);
        var leanWay = new Vector2(R() - 0.5f, R() - 0.5f).normalized * form.lean;
        float spin = R() * Mathf.PI * 2f, twist = (R() - 0.5f) * 0.6f;
        var rows = new Vector3[form.rings + 1][];
        for (int k = 0; k <= form.rings; k++)
        {
            float up = k / (float)form.rings;
            var middle = new Vector3(leanWay.x * up * up, up, leanWay.y * up * up);
            float bump = k == 0 ? 0f : form.bump / form.rings;
            var ring = new Vector3[form.sides];
            for (int i = 0; i < form.sides; i++)
            {
                float a = spin + twist * up + (i + (R() - 0.5f) * 0.5f) * Mathf.PI * 2f / form.sides;
                float r = form.Radius(up) * (1f - form.rough * 0.5f + form.rough * R());
                ring[i] = middle + new Vector3(Mathf.Cos(a) * r, k == form.rings ? (R() - 0.5f) * bump * 0.5f : (R() - 0.5f) * bump, Mathf.Sin(a) * r);
            }
            rows[k] = ring;
        }
        var top = Mean(rows[form.rings]) + new Vector3(0f, 0.04f + R() * 0.06f, 0f);
        var bottom = Mean(rows[0]);
        Vector3 Placed(Vector3 p) => turn * Vector3.Scale(p, size);

        float lift = float.MinValue;
        foreach (var p in rows[0])
        {
            var q = Placed(p);
            lift = Mathf.Max(lift, q.y - ground(local + new Vector2(q.x, q.z)));
        }
        var centre = Placed(bottom);
        lift = Mathf.Max(lift, centre.y - ground(local + new Vector2(centre.x, centre.z)));
        float y = -lift - Mathf.Min(Sunk, size.y * 0.15f);
        var at = new Vector3(local.x, y, local.y);
        foreach (var p in rows[0])
        {
            var q = Placed(p);
            if (ground(local + new Vector2(q.x, q.z)) < (kind == Kind.Stone ? 0.2f : kind == Kind.Column || kind == Kind.Block ? WaterlineFrom - 0.5f : FootAbove)) return false;
        }
        if (kind == Kind.Stone)
        {
            float highest = float.MinValue, low = float.MaxValue;
            foreach (var p in rows[0])
            {
                var q = Placed(p);
                float g = ground(local + new Vector2(q.x, q.z));
                highest = Mathf.Max(highest, g);
                low = Mathf.Min(low, g);
            }
            if (highest > IslandPlan.WashedUpAbove - 0.05f && low < IslandPlan.WashedUpAbove + WashedUpClear) return false;
        }
        if (at.y + Placed(top).y - ground(local) < size.y * 0.45f) return false;
        if ((kind == Kind.Column || kind == Kind.Block) && at.y + Placed(top).y < AboveTheSea) return false;
        var lowest = Vector3.positiveInfinity;
        foreach (var ring in rows)
            foreach (var p in ring)
            {
                var q = Placed(p);
                if (q.y < lowest.y) lowest = q;
            }
        if (Placed(bottom).y < lowest.y) lowest = Placed(bottom);
        if (Mathf.Abs(at.y + lowest.y - ground(local + new Vector2(lowest.x, lowest.z))) > Lowest) return false;

        int first = verts.Count;
        void Face(Vector3 p0, Vector3 p1, Vector3 p2)
        {
            tris.Add(verts.Count); verts.Add(at + Placed(p0));
            tris.Add(verts.Count); verts.Add(at + Placed(p1));
            tris.Add(verts.Count); verts.Add(at + Placed(p2));
        }
        int sides = form.sides;
        for (int k = 0; k < form.rings; k++)
            for (int i = 0; i < sides; i++)
            {
                int j = (i + 1) % sides;
                Face(rows[k][i], rows[k + 1][i], rows[k][j]);
                Face(rows[k][j], rows[k + 1][i], rows[k + 1][j]);
            }
        var crown = rows[form.rings];
        for (int i = 0; i < sides; i++) Face(crown[i], top, crown[(i + 1) % sides]);
        for (int i = 0; i < sides; i++) Face(rows[0][(i + 1) % sides], bottom, rows[0][i]);
        rock = new Rock { kind = kind, at = at, size = size, turn = turn, first = first, count = verts.Count - first };
        return true;
    }

    static Vector3 Mean(Vector3[] ring)
    {
        var sum = Vector3.zero;
        foreach (var p in ring) sum += p;
        return sum / ring.Length;
    }

    static Vector3[] FlatNormals(Vector3[] verts)
    {
        var normals = new Vector3[verts.Length];
        for (int k = 0; k + 2 < verts.Length; k += 3)
        {
            var nrm = Vector3.Cross(verts[k + 1] - verts[k], verts[k + 2] - verts[k]).normalized;
            normals[k] = normals[k + 1] = normals[k + 2] = nrm;
        }
        return normals;
    }

    static Vector4[] Looks(IMadeGround ground, List<Rock> rocks, int count)
    {
        var looks = new Vector4[count];
        foreach (var r in rocks)
        {
            var c = ground.Stone(r.kind).linear;
            var look = new Vector4(c.r, c.g, c.b, 1f);
            for (int k = 0; k < r.count; k++) looks[r.first + k] = look;
        }
        return looks;
    }

    static void Weathered(IslandPlan plan, Made made, System.Func<Vector2, float> ground, float peak, Vector2 from)
    {
        made.lichen = new float[made.rocks.Count];
        made.bright = new float[made.rocks.Count];
        for (int k = 0; k < made.rocks.Count; k++)
        {
            var r = made.rocks[k];
            var at = new Vector2(r.at.x, r.at.z);
            float h = ground(at);
            bool seaUpwind = from != Vector2.zero && (ground(at + from * (ShoreLooks / 3f)) < 0f || ground(at + from * (ShoreLooks * 2f / 3f)) < 0f || ground(at + from * ShoreLooks) < 0f);
            float shelter = from == Vector2.zero ? 0f : Mathf.Max(ground(at + from * 6f), ground(at + from * 14f)) - h;
            made.lichen[k] = LichenOfPlace(h, peak, seaUpwind, shelter);
            made.bright[k] = BrightOfPlace(h, peak, seaUpwind, U(plan, k, 41));
        }
    }

    public static float LichenOfPlace(float h, float peak, bool seaUpwind, float shelter)
    {
        float high = peak > 0f ? Smooth(LichenHighFrom * peak, LichenHighFull * peak, h) : 0f;
        float shore = seaUpwind ? Smooth(SplashTop, ShoreAbove, h) : 0f;
        return Mathf.Lerp(LichenEverywhere, 1f, Mathf.Max(high, shore)) * (1f - LeeTakes * Smooth(0f, LeeRise, shelter)) * Smooth(SplashTop * 0.5f, SplashTop, h);
    }

    public static float BrightOfPlace(float h, float peak, bool seaUpwind, float u) => Mathf.Clamp01((seaUpwind ? 0.5f : 0.1f) + (peak > 0f ? 0.15f * Smooth(LichenHighFrom * peak, peak, h) : 0f) + (u - 0.5f) * 0.2f);

    public static float LichenOnFace(float place, Vector3 normal, Vector2 from) => place * Mathf.Clamp01(0.8f * normal.y + 0.6f * Vector2.Dot(new Vector2(normal.x, normal.z), from) + 0.1f);

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public const float WornRound = 0.8f;

    static Vector3[] WornNormals(Made made, Vector3[] faces)
    {
        var worn = new Vector3[faces.Length];
        var corners = new Dictionary<Vector3, Vector3>();
        foreach (var r in made.rocks)
        {
            if (r.kind == Kind.Column)
            {
                System.Array.Copy(faces, r.first, worn, r.first, r.count);
                continue;
            }
            corners.Clear();
            for (int k = r.first; k < r.first + r.count; k++)
            {
                corners.TryGetValue(made.verts[k], out var sum);
                corners[made.verts[k]] = sum + faces[k];
            }
            for (int k = r.first; k < r.first + r.count; k++) worn[k] = Vector3.Lerp(faces[k], corners[made.verts[k]].normalized, WornRound).normalized;
        }
        return worn;
    }

    static Vector4[] Lichens(Made made, Vector2 from, System.Func<Vector2, float> ground)
    {
        var lichens = new Vector4[made.normals.Length];
        for (int i = 0; i < made.rocks.Count; i++)
        {
            var r = made.rocks[i];
            for (int k = 0; k < r.count; k++)
                lichens[r.first + k] = new Vector4(LichenOnFace(made.lichen[i], made.normals[r.first + k], from), made.bright[i], r.kind == Kind.Column ? 0f : 1f, made.verts[r.first + k].y - ground(new Vector2(made.verts[r.first + k].x, made.verts[r.first + k].z)));
        }
        return lichens;
    }

    static Color[] Colours(List<Rock> rocks, int count)
    {
        var colors = new Color[count];
        foreach (var r in rocks)
        {
            float bare = r.kind == Kind.Column || r.kind == Kind.Block ? 0.97f : r.kind == Kind.Outcrop ? 0.88f : r.kind == Kind.Boulder ? 0.8f : r.kind == Kind.Scree ? 0.92f : 0.82f;
            for (int k = 0; k < r.count; k++) colors[r.first + k] = new Color(0f, bare, 0f, 1f);
        }
        return colors;
    }
}
