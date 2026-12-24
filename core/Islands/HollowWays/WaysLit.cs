using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The light laid into the two ways once, when they are kept (WaysKept, `hollow-ways-keep`): the day as far as it gets in at the sea cave, down the slit and into the cove, its glimmer in the water one dives through, and where the ways come out the glow of the city's lamps, each with two bounces off the rock (World/LaidLight); nothing else in there gives light. On every corner near and far, on what lies about, and in the box for what moves. And what can be seen from where (WaysSeen), by the same rays.
public static class WaysLit
{
    public const int Rays = 24, BoxMost = 260000, Looks = 12000, Walls = 2;
    public const float BoxCell = 3f, Every = 2.6f;

    static LaidLamp Lamp(float x, float y, float z, Vector3 colour, float clear, int group) => new() { at = HollowWays.ToHall(new Vector3(x, y, z)), colour = colour, clear = clear, group = group };

    static LaidLamp[] Lamps()
    {
        Vector3 city = new(1f, 0.6f, 0.3f), day = new(0.45f, 0.75f, 0.85f);
        var all = new List<LaidLamp>();
        foreach (var (x, y, z) in new[] { (316f, 33f, 45f), (316f, 33f, 55f), (322f, 26f, 50f) }) all.Add(Lamp(x, y, z, city * 5f, 1f, WaysBurn.City));
        foreach (var (x, y, z) in new[] { (338f, 7f, -30f), (344f, 4f, -18f), (340f, 12f, -22f) }) all.Add(Lamp(x, y, z, city * 6f, 1.2f, WaysBurn.City));
        foreach (var (x, y, z, strong) in new[] { (28.6f, -3.2f, 1.3f, 0.16f), (31.8f, -2.4f, 2.1f, 0.26f), (36f, -3.4f, 1.6f, 0.16f), (41.8f, -2.2f, 0.6f, 0.32f) }) all.Add(Lamp(x, y, z, day * strong, 0.4f, WaysBurn.Day));
        return all.ToArray();
    }

    sealed class Lot
    {
        public Vector3 foot;
        public IReadOnlyList<Vector3> at, way;
        public IReadOnlyList<int> tris;
        public Func<int, Vector3> white;
        public Action<LaidCorner[]> give;
    }

    static IEnumerable<Lot> Rock(WaysKept kept, Func<WaysPiece, WaysPart> of) => kept.rock.Where(p => !of(p).Empty).Select(p => new Lot { foot = p.foot, at = of(p).at, way = of(p).way, tris = of(p).tris, white = i => Vector3.one * Mathf.Lerp(0.13f, 0.4f, of(p).look[i].r / 255f), give = l => of(p).light = l });

    static IEnumerable<Lot> Things(WaysKept kept)
    {
        foreach (var c in kept.cells)
        {
            c.near = new LaidCorner[c.town.near.Length][];
            c.rooms = new LaidCorner[c.town.rooms.Length][];
            for (int i = 0; i < c.near.Length + c.rooms.Length; i++)
            {
                int own = i;
                var lot = i < c.near.Length ? c.town.near[i] : c.town.rooms[i - c.near.Length];
                yield return new Lot { foot = c.town.foot, at = lot.shape.vertices, way = lot.shape.normals, tris = lot.shape.triangles, give = l => { if (own < c.near.Length) c.near[own] = l; else c.rooms[own - c.near.Length] = l; } };
            }
        }
    }

    public static void Lay(HollowWays ways, WaysKept kept, Action<string> told, int rays = Rays)
    {
        var solid = Rock(kept, p => p.near).ToList();
        List<Vector3> at = new(), way = new(), white = new();
        List<int> tris = new(), piece = new();
        foreach (var l in solid)
        {
            int first = at.Count;
            for (int i = 0; i < l.at.Count; i++)
            {
                at.Add(l.at[i] + l.foot);
                way.Add(l.way[i]);
                white.Add(l.white(i));
            }
            foreach (int t in l.tris) tris.Add(first + t);
        }
        for (int p = 0; p < kept.rock.Count; p++) for (int t = 0; t < kept.rock[p].near.tris.Length; t += 3) piece.Add(p);
        int own = at.Count, ownTris = tris.Count;
        Beds(kept, at, way, white, tris);
        int outside = tris.Count / 3;
        Shut(at, way, white, tris);
        kept.seen = Seen(ways, kept, at.ToArray(), tris.ToArray(), piece, outside);
        told($"what is seen from {kept.seen.at.Length} places: {kept.seen.pieces.Average(p => p.Length):0} cubes of {kept.rock.Count}, at most {kept.seen.pieces.Max(p => p.Length)}");
        var place = new LaidPlace { at = at.ToArray(), way = way.ToArray(), white = white.ToArray(), tris = tris.ToArray(), rays = rays, evened = 2, softened = 5, reach = 160f, ground = 0.3f, lamps = Lamps() };
        var laid = new LaidLight(place);
        told($"{own / 1000} thousand corners, {ownTris / 3000} thousand triangles: straight, and one bounce");
        Give(solid, LaidCorner.Of(laid.OfSolid().Take(own).ToArray()));
        foreach (var p in kept.rock) Deep(p);
        told("the second bounce");
        LowWork.For(0, kept.rock.Count, i => Far(kept.rock[i]));
        var rest = Things(kept).ToList();
        Give(rest, LaidCorner.Of(laid.Of(rest.SelectMany(l => l.at.Select((p, i) => p + l.foot + l.way[i] * 0.06f)).ToArray(), rest.SelectMany(l => l.way).ToArray())));
        foreach (var c in kept.cells)
            foreach (var (lot, light) in c.Near.Concat(c.Rooms))
                for (int i = 0; i < light.Length; i++) if (NoDay(HollowWays.ToWays(lot.shape.vertices[i] + c.town.foot))) light[i].first.a = 0;
        told("from far, and what lies about");
        Vector3 low = Vector3.one * float.MaxValue, high = -low;
        foreach (var p in kept.rock) (low, high) = (Vector3.Min(low, p.foot - Vector3.one * p.size * 0.5f), Vector3.Max(high, p.foot + Vector3.one * p.size * 0.5f));
        kept.box = new DarkBox(low, high, BoxCell, BoxMost, laid, p => InRock(ways, p));
        var cells = kept.box.Cells();
        for (int i = 0; i < cells.Length; i++) if (NoDay(HollowWays.ToWays(kept.box.Middle(i)))) cells[i].first.a = 0;
        kept.box = new DarkBox(kept.box.low, kept.box.size, kept.box.across, kept.box.up, kept.box.deep, cells);
        told($"the box of {kept.box.across} x {kept.box.up} x {kept.box.deep} cells");
    }

    public static void Sees(HollowWays ways, WaysKept kept)
    {
        List<Vector3> at = new(), way = new(), white = new();
        var (_, tris, piece) = Solid(kept);
        foreach (var p in kept.rock) foreach (var c in p.near.at) at.Add(c + p.foot);
        Beds(kept, at, way, white, new List<int>());
        Shut(at, way, white, new List<int>());
        kept.seen = Seen(ways, kept, at.ToArray(), tris.ToArray(), piece, piece.Count + kept.rock.Sum(p => p.bed.tris.Length / 3));
    }

    static bool InRock(HollowWays ways, Vector3 p)
    {
        p = HollowWays.ToWays(p);
        return ways.Air(p) < 0f;
    }

    public static (List<Vector3> at, List<int> tris, List<int> piece) Solid(WaysKept kept)
    {
        List<Vector3> at = new(), way = new(), white = new();
        List<int> tris = new(), piece = new();
        for (int p = 0; p < kept.rock.Count; p++)
        {
            int first = at.Count;
            foreach (var c in kept.rock[p].near.at) at.Add(c + kept.rock[p].foot);
            foreach (int t in kept.rock[p].near.tris) tris.Add(first + t);
            for (int t = 0; t < kept.rock[p].near.tris.Length; t += 3) piece.Add(p);
        }
        Beds(kept, at, way, white, tris);
        Shut(at, way, white, tris);
        return (at, tris, piece);
    }

    static void Beds(WaysKept kept, List<Vector3> at, List<Vector3> way, List<Vector3> white, List<int> tris)
    {
        foreach (var p in kept.rock)
        {
            int first = at.Count;
            foreach (var c in p.bed.at)
            {
                at.Add(c + p.foot);
                way.Add(Vector3.up);
                white.Add(Vector3.one * 0.03f);
            }
            foreach (int t in p.bed.tris) tris.Add(first + t);
        }
    }

    static void Shut(List<Vector3> at, List<Vector3> way, List<Vector3> white, List<int> tris)
    {
        void Wall(Vector3 middle, Vector3 toward, float half)
        {
            Vector3 n = HollowWays.TurnedToHall(toward).normalized, side = Vector3.Cross(Vector3.up, n).normalized * half, up = Vector3.up * half;
            int first = at.Count;
            foreach (var p in new[] { -side - up, side - up, side + up, -side + up })
            {
                at.Add(HollowWays.ToHall(middle) + p);
                way.Add(-n);
                white.Add(Vector3.one * 0.02f);
            }
            tris.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
        Wall(new Vector3(346f, 1f, -14f), new Vector3(0.7f, 0f, 0.7f), 45f);
        Wall(new Vector3(329f, 30f, 50f), Vector3.right, 40f);
        Dark(at, way, white, tris);
    }

    static void Dark(List<Vector3> at, List<Vector3> way, List<Vector3> white, List<int> tris)
    {
        int first = at.Count;
        foreach (var p in WaysPlace.Behind.at)
        {
            at.Add(p);
            way.Add(Vector3.down);
            white.Add(Vector3.zero);
        }
        foreach (int t in WaysPlace.Behind.tris) tris.Add(first + t);
    }

    static bool NoDay(Vector3 p) => p.z > -40f ? p.x > 78f : p.x > 4f;

    static void Deep(WaysPiece p)
    {
        for (int i = 0; i < p.near.at.Length; i++)
            if (NoDay(HollowWays.ToWays(p.near.at[i] + p.foot))) p.near.light[i].first.a = 0;
    }

    static void Far(WaysPiece p)
    {
        var near = new Dictionary<(int, int, int), List<int>>();
        (int, int, int) Key(Vector3 v) => (Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.y), Mathf.FloorToInt(v.z));
        for (int i = 0; i < p.near.at.Length; i++)
        {
            if (!near.TryGetValue(Key(p.near.at[i]), out var list)) near[Key(p.near.at[i])] = list = new List<int>();
            list.Add(i);
        }
        p.far.light = new LaidCorner[p.far.at.Length];
        for (int i = 0; i < p.far.at.Length && p.near.at.Length > 0; i++)
        {
            float least = float.MaxValue;
            var (x, y, z) = Key(p.far.at[i]);
            for (int reach = 1; reach <= 4 && least == float.MaxValue; reach++)
                for (int k = 0; k < (2 * reach + 1) * (2 * reach + 1) * (2 * reach + 1); k++)
                {
                    int w = 2 * reach + 1;
                    if (!near.TryGetValue((x + k % w - reach, y + k / w % w - reach, z + k / w / w - reach), out var list)) continue;
                    foreach (int n in list)
                    {
                        float off = (p.near.at[n] - p.far.at[i]).sqrMagnitude * (1.5f - Vector3.Dot(p.near.way[n], p.far.way[i]));
                        if (off >= least) continue;
                        least = off;
                        p.far.light[i] = p.near.light[n];
                    }
                }
        }
    }

    static void Give(List<Lot> lots, LaidCorner[] light)
    {
        int at = 0;
        foreach (var l in lots)
        {
            var own = new LaidCorner[l.at.Count];
            Array.Copy(light, at, own, 0, own.Length);
            at += own.Length;
            l.give(own);
        }
    }

    static List<Vector3> Places(HollowWays ways)
    {
        var all = new List<Vector3>();
        var rock = ways.rock;
        void Add(Vector3 p)
        {
            if (rock.Air(p.x, p.y, p.z) < 0.12f || p.x < WaysMade.CoveEnd + 6f || p.y > 32f && p.x < 0f) return;
            foreach (var q in all) if ((q - p).sqrMagnitude < 1.8f * 1.8f) return;
            all.Add(p);
        }
        foreach (var p in rock.net.passages)
        {
            float on = Every;
            for (int i = 0; i < p.points.Length; i++)
            {
                if (i > 0) on += Vector3.Distance(p.points[i - 1].at, p.points[i].at);
                if (on < Every) continue;
                on = 0f;
                float up = p.flow > 0f ? p.points[i].deep + 1.3f : Mathf.Min(1.5f, p.points[i].high * 0.6f);
                Add(p.points[i].at + Vector3.up * up);
                if (p.flow > 0f) Add(p.points[i].at + Vector3.up * (p.points[i].deep + 0.4f));
            }
        }
        foreach (var h in rock.net.halls)
        {
            float apart = h.acrossX > 25f ? 6f : 3.5f;
            for (float x = -h.acrossX; x <= h.acrossX; x += apart)
                for (float z = -h.acrossZ; z <= h.acrossZ; z += apart)
                {
                    float floor = h.Floor(h.at.x + x, h.at.z + z), level = Mathf.Max(floor, rock.WaterAt(h.at.x + x, floor + 0.3f, h.at.z + z));
                    Add(new Vector3(h.at.x + x, level + 1.5f, h.at.z + z));
                }
        }
        return all;
    }

    static WaysSeen Seen(HollowWays ways, WaysKept kept, Vector3[] at, int[] tris, List<int> piece, int outside)
    {
        var tree = new RayTree(at, tris);
        var places = Places(ways);
        var pieces = new int[places.Count][];
        var city = new bool[places.Count];
        LowWork.For(0, places.Count, i =>
        {
            var stack = new int[RayTree.Deepest];
            var seen = new HashSet<int>();
            var from = HollowWays.ToHall(places[i]);
            for (int p = 0; p < kept.rock.Count; p++)
            {
                var off = kept.rock[p].foot - from;
                float half = kept.rock[p].size * 0.5f + 1f;
                if (Mathf.Abs(off.x) < half && Mathf.Abs(off.y) < half && Mathf.Abs(off.z) < half) seen.Add(p);
            }
            for (int r = 0; r < Looks; r++)
            {
                float y = 1f - 2f * (r + 0.5f) / Looks, flat = Mathf.Sqrt(1f - y * y), a = r * 2.39996f + i;
                int met = tree.Met(from, new Vector3(Mathf.Cos(a) * flat, y, Mathf.Sin(a) * flat), 300f, false, stack, out _, out _, out _);
                if (met < 0) continue;
                if (met < piece.Count) seen.Add(piece[met]);
                else if (met >= outside && met < outside + Walls * 2) city[i] = true;
            }
            pieces[i] = seen.OrderBy(p => p).ToArray();
        });
        return new WaysSeen(places.ConvertAll(HollowWays.ToHall).ToArray(), pieces, city);
    }
}
