// A person-sized body sent through every home of a settlement on its drawn triangles: in at the door, about the floor, up every stair, and what it could not reach.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Program
{
    const float Cell = 0.08f, Rise = 0.04f, Knee = 0.3f, Step = 0.28f;

    sealed class Body
    {
        readonly bool[] full;
        readonly byte[] clear;
        public readonly int nx, ny, nz;
        public readonly Vector3 lo;
        readonly int knee, high;
        readonly List<(int x, int z)> disc = new();
        public readonly List<int>[] floors;
        public readonly Dictionary<long, float> reached = new();

        public Body(KitMesh mesh, Vector3 low, Vector3 top, float radius, float tall)
        {
            lo = low;
            var hi = top;
            nx = (int)((hi.x - lo.x) / Cell) + 1;
            ny = (int)((hi.y - lo.y) / Rise) + 1;
            nz = (int)((hi.z - lo.z) / Cell) + 1;
            full = new bool[nx * ny * nz];
            clear = new byte[full.Length];
            foreach (var s in mesh.skins)
                for (int t = 0; t + 2 < s.triangles.Count; t += 3)
                {
                    Vector3 a = s.vertices[s.triangles[t]], b = s.vertices[s.triangles[t + 1]], c = s.vertices[s.triangles[t + 2]];
                    if (Math.Max(a.x, Math.Max(b.x, c.x)) < lo.x || Math.Min(a.x, Math.Min(b.x, c.x)) > hi.x || Math.Max(a.y, Math.Max(b.y, c.y)) < lo.y || Math.Min(a.y, Math.Min(b.y, c.y)) > hi.y || Math.Max(a.z, Math.Max(b.z, c.z)) < lo.z || Math.Min(a.z, Math.Min(b.z, c.z)) > hi.z) continue;
                    int n = Math.Max(1, (int)Math.Ceiling(Math.Max((b - a).magnitude, Math.Max((c - a).magnitude, (c - b).magnitude)) / (Rise * 0.9f)));
                    for (int i = 0; i <= n; i++)
                        for (int j = 0; j <= n - i; j++)
                        {
                            var p = a + (b - a) * ((float)i / n) + (c - a) * ((float)j / n);
                            int x = (int)Math.Floor((p.x - lo.x) / Cell), y = (int)Math.Floor((p.y - lo.y) / Rise), z = (int)Math.Floor((p.z - lo.z) / Cell);
                            if (x < 0 || y < 0 || z < 0 || x >= nx || y >= ny || z >= nz) continue;
                            full[At(x, y, z)] = true;
                        }
                }
            for (int x = 0; x < nx; x++)
                for (int z = 0; z < nz; z++)
                    for (int y = ny - 1; y >= 0; y--)
                        clear[At(x, y, z)] = (byte)(full[At(x, y, z)] ? 0 : y == ny - 1 ? 120 : Math.Min(120, clear[At(x, y + 1, z)] + 1));
            knee = (int)Math.Round(Knee / Rise);
            high = (int)Math.Round(tall / Rise);
            int r = (int)Math.Ceiling(radius / Cell);
            for (int x = -r; x <= r; x++) for (int z = -r; z <= r; z++) if (new Vector2(x, z).magnitude * Cell <= radius) disc.Add((x, z));
            floors = new List<int>[nx * nz];
            for (int x = 0; x < nx; x++)
                for (int z = 0; z < nz; z++)
                {
                    var f = floors[x * nz + z] = new List<int>();
                    for (int y = 0; y < ny - 1; y++) if (full[At(x, y, z)] && !full[At(x, y + 1, z)] && Stands(x, y, z)) f.Add(y);
                }
        }

        int At(int x, int y, int z) => (x * ny + y) * nz + z;

        bool Stands(int x, int y, int z)
        {
            if (clear[At(x, y + 1, z)] < high) return false;
            foreach (var (dx, dz) in disc)
            {
                int u = x + dx, w = z + dz;
                if (u < 0 || w < 0 || u >= nx || w >= nz) continue;
                if (y + knee >= ny || clear[At(u, y + knee, w)] < high - knee) return false;
            }
            return true;
        }

        static long Key(int x, int y, int z) => ((long)x << 40) | ((long)y << 20) | (long)z;

        public Vector3 Place(int x, int y, int z) => lo + new Vector3((x + 0.5f) * Cell, (y + 1) * Rise, (z + 0.5f) * Cell);

        public (int x, int y, int z)? Nearest(Vector3 p, float within, float level)
        {
            (int, int, int)? best = null;
            float least = within;
            for (int x = 0; x < nx; x++)
                for (int z = 0; z < nz; z++)
                    foreach (int y in floors[x * nz + z])
                    {
                        var q = Place(x, y, z);
                        if (Math.Abs(q.y - p.y) > level) continue;
                        float d = new Vector2(q.x - p.x, q.z - p.z).magnitude;
                        if (d < least) { least = d; best = (x, y, z); }
                    }
            return best;
        }

        public void Walk((int x, int y, int z) from)
        {
            var open = new Queue<(int x, int y, int z)>();
            open.Enqueue(from);
            reached[Key(from.x, from.y, from.z)] = 0f;
            int step = (int)Math.Round(Step / Rise);
            while (open.Count > 0)
            {
                var c = open.Dequeue();
                for (int dx = -1; dx <= 1; dx++)
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        int x = c.x + dx, z = c.z + dz;
                        if (x < 0 || z < 0 || x >= nx || z >= nz) continue;
                        foreach (int y in floors[x * nz + z])
                            if (Math.Abs(y - c.y) <= step && reached.TryAdd(Key(x, y, z), 0f)) open.Enqueue((x, y, z));
                    }
            }
        }

        public (float reached, float all) In(Vector3 a, Vector3 b, float level)
        {
            int yes = 0, all = 0;
            for (int x = 0; x < nx; x++)
                for (int z = 0; z < nz; z++)
                    foreach (int y in floors[x * nz + z])
                    {
                        var q = Place(x, y, z);
                        if (q.x < a.x || q.x > b.x || q.z < a.z || q.z > b.z || q.y > level + 0.2f || q.y < level - 0.62f) continue;
                        all++;
                        if (reached.ContainsKey(Key(x, y, z))) yes++;
                    }
            return (yes * Cell * Cell, all * Cell * Cell);
        }

        public string Heights(float from, float to)
        {
            var at = new SortedDictionary<int, (int n, Vector3 p)>();
            for (int x = 0; x < nx; x++) for (int z = 0; z < nz; z++) foreach (int y in floors[x * nz + z]) { var q = Place(x, y, z); if (q.y < from || q.y > to) continue; at[y] = at.TryGetValue(y, out var o) ? (o.n + 1, o.p) : (1, q); }
            return string.Join(" ", at.Select(k => $"{k.Value.p.y:0.00}m x{k.Value.n}@({k.Value.p.x:0.0},{k.Value.p.z:0.0})"));
        }

        public string Column(Vector3 at)
        {
            int x = (int)((at.x - lo.x) / Cell), z = (int)((at.z - lo.z) / Cell);
            var said = new List<string>();
            for (int y = 0; y < ny; y++) if (full[At(x, y, z)]) said.Add($"{lo.y + (y + 0.5f) * Rise:0.00}");
            return string.Join(" ", said);
        }

        public bool Reached((int x, int y, int z) c) => reached.ContainsKey(Key(c.x, c.y, c.z));

        public float Highest() => reached.Keys.Count == 0 ? float.NaN : reached.Keys.Max(k => lo.y + (((k >> 20) & 0xFFFFF) + 1) * Rise);
    }

    public static void Main(string[] args)
    {
        var plan = Maker.Plan(args[0]);
        float radius = args.Length > 1 ? float.Parse(args[1], System.Globalization.CultureInfo.InvariantCulture) : 0.18f, tall = args.Length > 2 ? float.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture) : 1.62f;
        int bad = 0;
        foreach (var h in plan.buildings.OrderBy(b => b.kit).ThenBy(b => b.household.name))
        {
            var r = Maker.Make(h);
            var storeys = Maker.Floors(r);
            if (storeys.Count == 0) { Console.WriteLine($"{h.kit} | {h.household.name} | no storeys told"); continue; }
            float round = args.Length > 4 ? float.Parse(args[4], System.Globalization.CultureInfo.InvariantCulture) : 0.4f;
            var from = storeys.Select(q => q.lo).Aggregate(Vector3.Min) - new Vector3(round, 0.9f, round + 0.2f);
            var to = storeys.Select(q => q.hi).Aggregate(Vector3.Max) + new Vector3(round, 1.9f, round);
            var drawn = KitMesh.Of(r);
            if (Maker.Solids) foreach (var o in r.All) drawn.Add(o, Vector3.zero, Quaternion.identity);
            if (round > 1f)
            {
                float under = args.Length > 5 ? float.Parse(args[5], System.Globalization.CultureInfo.InvariantCulture) : -0.2f;
                drawn.Add(new KitSolid(SolidShape.Box, "ground", 0, new Vector3((from.x + to.x) * 0.5f, under - 0.05f, (from.z + to.z) * 0.5f), new Vector3(to.x - from.x, 0.1f, to.z - from.z), Quaternion.identity, 12), Vector3.zero, Quaternion.identity);
            }
            var body = new Body(drawn, from, to, radius, tall);
            string climbs = string.Join(", ", r.placed.Where(p => p.Contains("ladder") || p.Contains("stair") || p.Contains("steps")).Distinct());
            if (r.doors.Count == 0) { Console.WriteLine($"{h.kit} | {h.household.name} | NO DOOR"); bad++; continue; }
            var d = r.doors[0];
            var inside = body.Nearest(d.at + new Vector3(0f, 0f, 0.55f), 0.6f, 0.45f);
            var sill = body.Nearest(d.at + new Vector3(0f, 0f, 0.1f), 0.3f, 0.45f);
            if (inside == null) { Console.WriteLine($"{h.kit} | {h.household.name} | CANNOT STAND INSIDE ITS DOOR ({d.at.x:0.0},{d.at.y:0.0},{d.at.z:0.0} {d.wide:0.0}x{d.high:0.0})"); bad++; continue; }
            body.Walk(inside.Value);
            var outside = body.Nearest(d.at + new Vector3(0f, 0f, -1.3f), 0.5f, 0.7f);
            string street = round <= 1f ? "" : outside == null ? "nobody can stand before the door; " : body.Reached(outside.Value) ? "" : "NOT IN FROM THE STREET; ";
            if (round > 1f && outside != null) body.Walk(outside.Value);
            if (args.Length > 3 && h.household.name == args[3])
            {
                foreach (var p in r.parts.Select((q, i) => (q, i)).Where(q => q.q == KitPart.Stair)) Console.WriteLine($"stair part {p.i} {r.partLooks[p.i]}: " + string.Join("; ", r.near.Concat(r.inside).Concat(r.within).Where(o => o.part == p.i).Take(16).Select(o => { o.Bounds(out var a, out var b); return $"({a.x:0.00},{a.y:0.00},{a.z:0.00})..({b.x:0.00},{b.y:0.00},{b.z:0.00})"; })));
            }
            var said = storeys.Select((s, i) => { var (yes, all) = body.In(s.lo, s.hi, i == 0 ? d.at.y : s.lo.y); return (i, yes, all, s.lo.y); }).ToList();
            var upper = said.Where(s => s.i > 0).ToList();
            bool fault = sill == null || upper.Any(u => u.yes < 0.4f) || said.Count > 0 && said[0].yes < 1.5f;
            if (fault) bad++;
            Console.WriteLine($"{(fault ? "FAULT " : "")}{h.kit} | {h.household.name} | {street}{(sill == null ? "doorway blocked; " : "")}{string.Join("; ", said.Select(s => $"floor {s.i} at {s.y:0.0}: {s.yes:0.0} of {s.all:0.0} m2"))} | up to {body.Highest():0.0} m{(climbs.Length > 0 ? " | " + climbs : "")}");
        }
        Console.WriteLine($"{bad} of {plan.buildings.Count} with a fault, a body {radius * 2f:0.00} m wide and {tall:0.00} m tall");
    }
}
