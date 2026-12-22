using System.Collections.Generic;
using UnityEngine;

// The boat workbench's plan (C179, Scenes/Modules/BoatWorkbench.unity): every vessel on its own mooring in a row along the calm sea, the start raft, a raft of one's own, the village canoe with its float, the motor canoe, the ship and the wreck; how a mooring holds a boat (a soft spring to its place and its heading, no anchor line drawn); where the eye stands for a turntable, a close orbit, aboard, alongside as she sails or rows and above looking into her; where a run (sailing on a reach, rowing) sets out and its heading; the dock across the small boats' bows; which of the four groups (hull, rigging, gear, inside) a drawn part belongs to by its role (a group or a known part on its path, the part's name only when neither is); and the faults a sweep counts: parts that float clear of every other part, bare shapes (a part drawn as a plain cube, sphere, cylinder or capsule), faces laid on each other that fight (z-fighting), saw-toothed open edges and the sea showing inside a hull. And the cloth sweep's triangles (C181): a grid of a boat's drawn triangles and whether two cross (TriangleGrid, TrianglesCross); and an eye on her quarter near the deck.
public static class BoatWorkbenchPlan
{
    public enum Vessel { StartRaft, OwnRaft, VillageCanoe, MotorCanoe, Ship, Wreck }

    public enum PartGroup { Hull, Rigging, Gear, Inside }

    public const float Gap = 16f, Pull = 0.35f, Damp = 1.1f, TurnPull = 0.25f, TurnDamp = 1.2f, Slack = 0.05f;

    public static readonly Vessel[] All = { Vessel.StartRaft, Vessel.OwnRaft, Vessel.VillageCanoe, Vessel.MotorCanoe, Vessel.Ship, Vessel.Wreck };

    public static string NameOf(Vessel v) => v switch
    {
        Vessel.StartRaft => "Start raft",
        Vessel.OwnRaft => "Own raft",
        Vessel.VillageCanoe => "Village canoe",
        Vessel.MotorCanoe => "Motor canoe",
        Vessel.Ship => "Ship",
        _ => "Wreck",
    };

    public static bool TryNamed(string name, out Vessel vessel)
    {
        string wanted = Plain(name);
        foreach (var v in All)
            if (Plain(NameOf(v)) == wanted || Plain(v.ToString()) == wanted) { vessel = v; return true; }
        vessel = default;
        return false;
    }

    static string Plain(string s) => s.Replace(" ", "").Replace("-", "").ToLowerInvariant();

    public static float LengthOf(Vessel v) => v switch
    {
        Vessel.StartRaft or Vessel.OwnRaft => BoatDesign.Raft.length,
        Vessel.VillageCanoe => BoatDesign.Canoe.length,
        Vessel.MotorCanoe => BoatDesign.MotorCanoe.length,
        Vessel.Ship => BoatDesign.Ship.length,
        _ => 6f,
    };

    public static Vector3 Berth(Vessel v)
    {
        float x = 0f;
        foreach (var each in All)
        {
            float half = 0.5f * Mathf.Max(LengthOf(each), 6f);
            if (each == v) return new Vector3(x + half, 0f, 0f);
            x += 2f * half + Gap;
        }
        return Vector3.zero;
    }

    public static Vector3 Middle => 0.5f * (Berth(All[0]) + Berth(All[^1]));

    public static Vector3 Held(Vector3 off, Vector3 velocity) => new(-Pull * off.x - Damp * velocity.x, 0f, -Pull * off.z - Damp * velocity.z);

    public static float TurnHeld(float headingOff, float turning) => -TurnPull * headingOff - TurnDamp * turning;

    public enum Eye { Turntable, Orbit, Aboard, Alongside, Above, Quarter }

    public static Vector3 EyeAt(Eye eye, Vector3 middle, float length, float turn)
    {
        float a = turn * Mathf.PI * 2f;
        var way = new Vector3(Mathf.Sin(a), 0f, -Mathf.Cos(a));
        return eye switch
        {
            Eye.Turntable => middle + way * (1.15f * length + 4f) + Vector3.up * (0.25f * length + 2f),
            Eye.Orbit => middle + way * (0.6f * length + 2f) + Vector3.up * (0.1f * length + 1.4f),
            Eye.Alongside => middle + AlongsideWay(turn) * (0.9f * length + 6f) + Vector3.up * (0.12f * length + 2f),
            Eye.Above => middle + new Vector3(0f, AboveHigh(length), -0.05f * length),
            Eye.Quarter => middle + new Vector3(0.07f * length + 0.3f, 1.4f + 0.08f * length, -0.33f * length - 1.2f),
            _ => middle + new Vector3(0f, 2.2f + 0.08f * length, -0.3f * length),
        };
    }

    public static float AboveHigh(float length) => 1.1f * length + 3f;

    static Vector3 AlongsideWay(float turn)
    {
        float a = Mathf.Lerp(40f, 140f, Mathf.Clamp01(turn)) * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
    }

    public static bool TurnsWithTheBoat(Eye eye) => eye is Eye.Aboard or Eye.Alongside or Eye.Above or Eye.Quarter;

    public static Vector3 LookAt(Eye eye, Vector3 middle, float length) => eye switch
    {
        Eye.Aboard => middle + new Vector3(0f, 1.2f, 0.5f * length),
        Eye.Above => middle,
        Eye.Quarter => middle + new Vector3(-0.03f * length, 0.22f * length + 1.2f, 0.25f * length),
        Eye.Alongside => middle + new Vector3(0f, 0.1f * length + 0.6f, 0.1f * length),
        _ => middle + Vector3.up * (0.08f * length + 0.4f),
    };

    public enum Run { Moored, Sailing, Rowing }

    public const float OffTheRow = 30f;

    public static Vector3 RunFrom(Vessel v) => Berth(v) + new Vector3(0f, 0f, -OffTheRow);

    public static float ReachHeading(Vector2 windToward)
    {
        var across = new Vector2(windToward.y, -windToward.x);
        if (across.y > 0f) across = -across;
        return Mathf.Atan2(across.x, across.y) * Mathf.Rad2Deg;
    }

    public const float RowHeading = 180f;

    public const float DockHigh = 0.9f, DockWide = 2.4f, PileEvery = 3f, DockReach = 2.5f;

    public static readonly Vessel[] AtTheDock = { Vessel.StartRaft, Vessel.OwnRaft, Vessel.VillageCanoe, Vessel.MotorCanoe };

    public static float DockOff
    {
        get
        {
            float most = 0f;
            foreach (var v in AtTheDock) most = Mathf.Max(most, 0.5f * LengthOf(v));
            return most + DockReach + 0.5f * DockWide;
        }
    }

    public static (Vector3 from, Vector3 to) Dock
    {
        get
        {
            var first = AtTheDock[0];
            var last = AtTheDock[^1];
            return (new Vector3(Berth(first).x - 4f, DockHigh, DockOff), new Vector3(Berth(last).x + 4f, DockHigh, DockOff));
        }
    }

    public static int Piles(float length) => Mathf.Max(2, Mathf.CeilToInt(length / PileEvery) + 1);

    static readonly string[] RiggingWords = { "sail", "mast", "spar", "yard", "rope", "line", "stay", "shroud", "boom", "rig", "lashing", "pennant" };
    static readonly string[] InsideWords = { "below", "cabin", "inside", "hold", "bunk", "lantern", "table", "chest", "cask", "bench", "ceiling", "frame", "room", "stair", "hatch" };
    static readonly string[] GearWords = { "oar", "paddle", "anchor", "bucket", "rudder", "tiller", "wheel", "motor", "gear", "pole", "stores", "bailer", "net", "barrel", "flax", "resin", "timber" };

    public static readonly string[] GroupNames = { "Hull", "Rigging", "Gear", "Inside" };

    static readonly Dictionary<string, PartGroup> Roles = new()
    {
        ["Hull"] = PartGroup.Hull, ["Lid (keeps the sea out of the look)"] = PartGroup.Hull, ["Deck"] = PartGroup.Hull, ["Logs"] = PartGroup.Hull,
        ["Rails"] = PartGroup.Hull, ["Thwarts"] = PartGroup.Hull, ["Beam"] = PartGroup.Hull, ["Bilge water"] = PartGroup.Hull, ["Rowing seat"] = PartGroup.Hull,
        ["Rig"] = PartGroup.Rigging, ["Sheet"] = PartGroup.Rigging, ["Halyard"] = PartGroup.Rigging, ["Mast's partner"] = PartGroup.Rigging, ["Furled sail"] = PartGroup.Rigging,
        ["Tiller"] = PartGroup.Gear, ["Port oar"] = PartGroup.Gear, ["Starboard oar"] = PartGroup.Gear, ["Port oar's rest"] = PartGroup.Gear,
        ["Starboard oar's rest"] = PartGroup.Gear, ["Steering oar's rest"] = PartGroup.Gear, ["Steering oar's pins"] = PartGroup.Gear, ["Bucket"] = PartGroup.Gear,
        ["Anchor"] = PartGroup.Gear, ["Anchor stone"] = PartGroup.Gear, ["Sea anchor"] = PartGroup.Gear, ["Peg"] = PartGroup.Gear, ["Painter"] = PartGroup.Gear,
        ["Horn"] = PartGroup.Gear, ["Spar"] = PartGroup.Gear, ["Wheel"] = PartGroup.Gear, ["Oar"] = PartGroup.Gear, ["Hands at the lines"] = PartGroup.Gear,
    };

    public static PartGroup GroupOf(string partName)
    {
        string n = partName.ToLowerInvariant();
        foreach (var w in RiggingWords) if (n.Contains(w)) return PartGroup.Rigging;
        foreach (var w in InsideWords) if (n.Contains(w)) return PartGroup.Inside;
        foreach (var w in GearWords) if (n.Contains(w)) return PartGroup.Gear;
        return PartGroup.Hull;
    }

    public static PartGroup GroupOf(IReadOnlyList<string> path)
    {
        foreach (var each in path)
        {
            int g = System.Array.IndexOf(GroupNames, each);
            if (g >= 0) return (PartGroup)g;
        }
        foreach (var each in path)
            if (Roles.TryGetValue(Unnumbered(each), out var role)) return role;
        return path.Count > 0 ? GroupOf(path[^1]) : PartGroup.Hull;
    }

    static string Unnumbered(string name)
    {
        int end = name.Length;
        while (end > 0 && char.IsDigit(name[end - 1])) end--;
        return end < name.Length && end > 0 && name[end - 1] == ' ' ? name[..(end - 1)] : name;
    }

    public static bool Bare(string meshName)
    {
        string n = meshName.ToLowerInvariant();
        return n == "cube" || n == "sphere" || n == "cylinder" || n == "capsule" || n == "quad" || n == "plane";
    }

    public static List<int> FloatingClear(IReadOnlyList<Vector3> lows, IReadOnlyList<Vector3> highs, float slack = Slack)
    {
        var clear = new List<int>();
        for (int i = 0; i < lows.Count; i++)
        {
            bool touches = false;
            for (int j = 0; j < lows.Count && !touches; j++)
                touches = j != i && Overlap(lows[i], highs[i], lows[j], highs[j], slack);
            if (!touches) clear.Add(i);
        }
        return lows.Count > 1 ? clear : new List<int>();
    }

    static bool Overlap(Vector3 aLow, Vector3 aHigh, Vector3 bLow, Vector3 bHigh, float slack) =>
        aLow.x <= bHigh.x + slack && bLow.x <= aHigh.x + slack &&
        aLow.y <= bHigh.y + slack && bLow.y <= aHigh.y + slack &&
        aLow.z <= bHigh.z + slack && bLow.z <= aHigh.z + slack;

    public const float CoplanarWithin = 0.003f, Shrink = 0.03f, ToothTurn = -0.2f;
    public const int SeaDiffers = 28;

    public static List<(int a, int b, int at)> Fighting(IReadOnlyList<Vector3> corners, IReadOnlyList<int> owners, float within = CoplanarWithin)
    {
        var buckets = new Dictionary<(int, int, int, int), List<int>>();
        int count = corners.Count / 3;
        var normals = new Vector3[count];
        var distances = new float[count];
        var lows = new Vector3[count];
        var highs = new Vector3[count];
        for (int t = 0; t < count; t++)
        {
            lows[t] = Vector3.Min(corners[3 * t], Vector3.Min(corners[3 * t + 1], corners[3 * t + 2]));
            highs[t] = Vector3.Max(corners[3 * t], Vector3.Max(corners[3 * t + 1], corners[3 * t + 2]));
            var n = Vector3.Cross(corners[3 * t + 1] - corners[3 * t], corners[3 * t + 2] - corners[3 * t]);
            if (n.sqrMagnitude < 1e-10f) { normals[t] = Vector3.zero; continue; }
            n.Normalize();
            normals[t] = n;
            distances[t] = Vector3.Dot(n, corners[3 * t]);
            var key = (Mathf.RoundToInt(n.x * 40f), Mathf.RoundToInt(n.y * 40f), Mathf.RoundToInt(n.z * 40f), Mathf.FloorToInt(distances[t] / (4f * within)));
            if (!buckets.TryGetValue(key, out var list)) buckets[key] = list = new List<int>();
            list.Add(t);
        }
        var pairs = new List<(int, int, int)>();
        var seen = new HashSet<(int, int)>();
        foreach (var kv in buckets)
            for (int near = 0; near <= 1; near++)
            {
                var k = kv.Key;
                if (!buckets.TryGetValue((k.Item1, k.Item2, k.Item3, k.Item4 + near), out var other)) continue;
                foreach (int a in kv.Value)
                    foreach (int b in other)
                    {
                        if (near == 0 && b <= a) continue;
                        if (Vector3.Dot(normals[a], normals[b]) < 0.9995f || Mathf.Abs(distances[a] - distances[b]) > within) continue;
                        var pair = (Mathf.Min(owners[a], owners[b]), Mathf.Max(owners[a], owners[b]));
                        if (seen.Contains(pair) || !Overlap(lows[a], highs[a], lows[b], highs[b], within)) continue;
                        if (!Overlapping(corners, a, b, normals[a])) continue;
                        seen.Add(pair);
                        pairs.Add((pair.Item1, pair.Item2, a));
                    }
            }
        return pairs;
    }

    static bool Overlapping(IReadOnlyList<Vector3> c, int a, int b, Vector3 n)
    {
        var u = Vector3.Cross(n, Mathf.Abs(n.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
        var v = Vector3.Cross(n, u);
        var pa = Flat(c, a, u, v);
        var pb = Flat(c, b, u, v);
        return !Apart(pa, pb) && !Apart(pb, pa);
    }

    static Vector2[] Flat(IReadOnlyList<Vector3> c, int t, Vector3 u, Vector3 v)
    {
        var p = new Vector2[3];
        for (int i = 0; i < 3; i++) p[i] = new Vector2(Vector3.Dot(c[3 * t + i], u), Vector3.Dot(c[3 * t + i], v));
        var mid = (p[0] + p[1] + p[2]) / 3f;
        for (int i = 0; i < 3; i++) p[i] = Vector2.Lerp(p[i], mid, Shrink);
        return p;
    }

    static bool Apart(Vector2[] a, Vector2[] b)
    {
        for (int i = 0; i < 3; i++)
        {
            var edge = a[(i + 1) % 3] - a[i];
            var axis = new Vector2(-edge.y, edge.x);
            float aLow = float.MaxValue, aHigh = float.MinValue, bLow = float.MaxValue, bHigh = float.MinValue;
            for (int j = 0; j < 3; j++)
            {
                float x = Vector2.Dot(a[j], axis), y = Vector2.Dot(b[j], axis);
                aLow = Mathf.Min(aLow, x); aHigh = Mathf.Max(aHigh, x);
                bLow = Mathf.Min(bLow, y); bHigh = Mathf.Max(bHigh, y);
            }
            if (aHigh <= bLow || bHigh <= aLow) return true;
        }
        return false;
    }

    public static int Teeth(IReadOnlyList<Vector3> vertices, IReadOnlyList<int> triangles, float weld = 0.0005f)
    {
        var id = new Dictionary<(int, int, int), int>();
        var welded = new int[vertices.Count];
        var at = new List<Vector3>();
        for (int i = 0; i < vertices.Count; i++)
        {
            var key = (Mathf.RoundToInt(vertices[i].x / weld), Mathf.RoundToInt(vertices[i].y / weld), Mathf.RoundToInt(vertices[i].z / weld));
            if (!id.TryGetValue(key, out int w)) { w = at.Count; id[key] = w; at.Add(vertices[i]); }
            welded[i] = w;
        }
        var edges = new Dictionary<(int, int), int>();
        for (int t = 0; t + 2 < triangles.Count; t += 3)
            for (int e = 0; e < 3; e++)
            {
                int p = welded[triangles[t + e]], q = welded[triangles[t + (e + 1) % 3]];
                if (p == q) continue;
                var k = (Mathf.Min(p, q), Mathf.Max(p, q));
                edges[k] = edges.TryGetValue(k, out int n) ? n + 1 : 1;
            }
        var open = new Dictionary<int, List<int>>();
        foreach (var kv in edges)
        {
            if (kv.Value != 1) continue;
            Link(open, kv.Key.Item1, kv.Key.Item2);
            Link(open, kv.Key.Item2, kv.Key.Item1);
        }
        int teeth = 0;
        foreach (var kv in open)
        {
            if (kv.Value.Count != 2) continue;
            var into = (at[kv.Key] - at[kv.Value[0]]).normalized;
            var outOf = (at[kv.Value[1]] - at[kv.Key]).normalized;
            if (Vector3.Dot(into, outOf) < ToothTurn) teeth++;
        }
        return teeth;
    }

    static void Link(Dictionary<int, List<int>> open, int from, int to)
    {
        if (!open.TryGetValue(from, out var l)) open[from] = l = new List<int>();
        l.Add(to);
    }

    public static bool Inside(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
    {
        float d1 = Side(p, a, b), d2 = Side(p, b, c), d3 = Side(p, c, a);
        bool low = d1 < 0f || d2 < 0f || d3 < 0f, high = d1 > 0f || d2 > 0f || d3 > 0f;
        return !(low && high);
    }

    static float Side(Vector2 p, Vector2 a, Vector2 b) => (p.x - b.x) * (a.y - b.y) - (a.x - b.x) * (p.y - b.y);

    public static (int shows, int inside) SeaShows(byte[] withSea, byte[] withoutSea, bool[] inside, int differs = SeaDiffers)
    {
        int shows = 0, count = 0;
        for (int i = 0; i < inside.Length; i++)
        {
            if (!inside[i]) continue;
            count++;
            int most = 0;
            for (int ch = 0; ch < 3; ch++) most = System.Math.Max(most, System.Math.Abs(withSea[3 * i + ch] - withoutSea[3 * i + ch]));
            if (most > differs) shows++;
        }
        return (shows, count);
    }

    public const float GridCell = 0.5f;

    public sealed class TriangleGrid
    {
        readonly List<Vector3> corners = new();
        readonly List<int> owners = new();
        readonly Dictionary<(int, int, int), List<int>> cells = new();
        readonly float cell;
        int stamp;
        readonly List<int> stamps = new();

        public TriangleGrid(float cell = GridCell) { this.cell = cell; }

        public int Count => owners.Count;

        public void Add(Vector3 a, Vector3 b, Vector3 c, int owner)
        {
            int t = owners.Count;
            corners.Add(a);
            corners.Add(b);
            corners.Add(c);
            owners.Add(owner);
            stamps.Add(0);
            var (lo, hi) = Cells(Vector3.Min(a, Vector3.Min(b, c)), Vector3.Max(a, Vector3.Max(b, c)));
            for (int x = lo.x; x <= hi.x; x++)
                for (int y = lo.y; y <= hi.y; y++)
                    for (int z = lo.z; z <= hi.z; z++)
                    {
                        if (!cells.TryGetValue((x, y, z), out var list)) cells[(x, y, z)] = list = new List<int>();
                        list.Add(t);
                    }
        }

        ((int x, int y, int z), (int x, int y, int z)) Cells(Vector3 low, Vector3 high) =>
            ((Mathf.FloorToInt(low.x / cell), Mathf.FloorToInt(low.y / cell), Mathf.FloorToInt(low.z / cell)), (Mathf.FloorToInt(high.x / cell), Mathf.FloorToInt(high.y / cell), Mathf.FloorToInt(high.z / cell)));

        public int Crossed(Vector3 a, Vector3 b, Vector3 c, System.Func<int, bool> counts = null)
        {
            stamp++;
            var (lo, hi) = Cells(Vector3.Min(a, Vector3.Min(b, c)), Vector3.Max(a, Vector3.Max(b, c)));
            for (int x = lo.x; x <= hi.x; x++)
                for (int y = lo.y; y <= hi.y; y++)
                    for (int z = lo.z; z <= hi.z; z++)
                    {
                        if (!cells.TryGetValue((x, y, z), out var list)) continue;
                        foreach (int t in list)
                        {
                            if (stamps[t] == stamp) continue;
                            stamps[t] = stamp;
                            if (counts != null && !counts(owners[t])) continue;
                            if (TrianglesCross(a, b, c, corners[3 * t], corners[3 * t + 1], corners[3 * t + 2])) return owners[t];
                        }
                    }
            return -1;
        }
    }

    public static bool TrianglesCross(Vector3 a0, Vector3 a1, Vector3 a2, Vector3 b0, Vector3 b1, Vector3 b2) =>
        EdgeThrough(a0, a1, b0, b1, b2) || EdgeThrough(a1, a2, b0, b1, b2) || EdgeThrough(a2, a0, b0, b1, b2) ||
        EdgeThrough(b0, b1, a0, a1, a2) || EdgeThrough(b1, b2, a0, a1, a2) || EdgeThrough(b2, b0, a0, a1, a2);

    static bool EdgeThrough(Vector3 p, Vector3 q, Vector3 a, Vector3 b, Vector3 c)
    {
        var d = q - p;
        var e1 = b - a;
        var e2 = c - a;
        var h = Vector3.Cross(d, e2);
        float det = Vector3.Dot(e1, h);
        if (Mathf.Abs(det) < 1e-9f) return false;
        float f = 1f / det;
        var s = p - a;
        float u = f * Vector3.Dot(s, h);
        if (u < 0f || u > 1f) return false;
        var qv = Vector3.Cross(s, e1);
        float v = f * Vector3.Dot(d, qv);
        if (v < 0f || u + v > 1f) return false;
        float t = f * Vector3.Dot(e2, qv);
        return t >= 0f && t <= 1f;
    }
}
