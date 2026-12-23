// A person's body over a film's drawn triangles (Film.cs): the way it can walk between the places of a take, keeping clear of what stands there and with each step under its feet (or, where that finds none, the way TownWalked's body has proved), and the check that a body 0.3 m wide and 1.7 m tall touches nothing drawn at any frame of the walk.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using UnityEngine;

public sealed class BodyAsk
{
    public float[][] feet { get; set; }
    public float radius { get; set; }
    public float[] tall { get; set; }
}

public sealed class WalkBody
{
    const float Cell = 0.06f, Rise = 0.04f, Knee = 0.32f, Step = 0.34f, Tall = 1.62f, Slim = 0.15f, Clear = 0.6f, Round = 7f;

    static readonly string[] Soft = { "blade", "leaf", "frond", "water" };

    readonly Dictionary<(int, int), SortedSet<int>> columns = new();
    readonly Dictionary<(int, int, int), string> names = new();
    readonly Dictionary<(int, int, int), float> stands = new();

    static (float[] vertices, uint[] triangles, List<(string look, int first, int count, Vector3 lo, Vector3 hi)> runs) Read(string folder)
    {
        T[] All<T>(string file) where T : struct => MemoryMarshal.Cast<byte, T>(File.ReadAllBytes(Path.Combine(folder, file))).ToArray();
        var numbers = All<float>("runs.bin");
        var whole = All<uint>("runs.bin");
        var runs = new List<(string, int, int, Vector3, Vector3)>();
        using var said = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "film.json")));
        foreach (var s in said.RootElement.GetProperty("skins").EnumerateArray())
        {
            string look = s.GetProperty("look").GetString();
            if (Soft.Any(look.StartsWith) || look.EndsWith(" glow") || look.StartsWith("carried ")) continue;
            int first = s.GetProperty("first").GetInt32();
            for (int r = first; r < first + s.GetProperty("count").GetInt32(); r++)
            {
                int k = r * 12;
                if (numbers[k + 10] > 0f) continue;
                runs.Add((look, (int)whole[k], (int)whole[k + 1], new Vector3(numbers[k + 2], numbers[k + 3], numbers[k + 4]), new Vector3(numbers[k + 5], numbers[k + 6], numbers[k + 7])));
            }
        }
        return (All<float>("vertices.bin"), All<uint>("triangles.bin"), runs);
    }

    WalkBody((float[] vertices, uint[] triangles, List<(string look, int first, int count, Vector3 lo, Vector3 hi)> runs) drawn, IReadOnlyList<Vector3> along, float round)
    {
        var near = new HashSet<(int, int)>();
        Vector3 lo = along.Aggregate(Vector3.Min) - new Vector3(round, 1.4f, round), hi = along.Aggregate(Vector3.Max) + new Vector3(round, 3.4f, round);
        int wide = Mathf.CeilToInt(round / Cell);
        var levels = new Dictionary<(int, int), (float lo, float hi)>();
        const int Big = 16;
        foreach (var p in along)
        {
            int r = Mathf.CeilToInt(round / (Cell * Big));
            int cx = Mathf.FloorToInt(p.x / (Cell * Big)), cz = Mathf.FloorToInt(p.z / (Cell * Big));
            for (int x = cx - r; x <= cx + r; x++)
                for (int z = cz - r; z <= cz + r; z++)
                    levels[(x, z)] = levels.TryGetValue((x, z), out var l) ? (Mathf.Min(l.lo, p.y - 1.4f), Mathf.Max(l.hi, p.y + 3.4f)) : (p.y - 1.4f, p.y + 3.4f);
        }
        var (v, t, runs) = drawn;
        foreach (var run in runs)
        {
            if (run.hi.x < lo.x || run.lo.x > hi.x || run.hi.z < lo.z || run.lo.z > hi.z || run.hi.y < lo.y || run.lo.y > hi.y) continue;
            for (int i = run.first; i < run.first + run.count; i += 3)
            {
                Vector3 P(int k) => new(v[t[i + k] * 8], v[t[i + k] * 8 + 1], v[t[i + k] * 8 + 2]);
                Vector3 a = P(0), b = P(1), c = P(2);
                Vector3 l = Vector3.Min(a, Vector3.Min(b, c)), h = Vector3.Max(a, Vector3.Max(b, c));
                if (h.x < lo.x || l.x > hi.x || h.z < lo.z || l.z > hi.z || h.y < lo.y || l.y > hi.y) continue;
                int n = Math.Max(1, (int)Math.Ceiling(Math.Max((b - a).magnitude, Math.Max((c - a).magnitude, (c - b).magnitude)) / (Rise * 0.95f)));
                for (int p = 0; p <= n; p++)
                    for (int q = 0; q <= n - p; q++)
                    {
                        var at = a + (b - a) * ((float)p / n) + (c - a) * ((float)q / n);
                        int x = Mathf.FloorToInt(at.x / Cell), z = Mathf.FloorToInt(at.z / Cell);
                        if (!levels.TryGetValue((Mathf.FloorToInt(at.x / (Cell * Big)), Mathf.FloorToInt(at.z / (Cell * Big))), out var level) || at.y < level.lo || at.y > level.hi) continue;
                        int y = Mathf.FloorToInt(at.y / Rise);
                        if (!columns.TryGetValue((x, z), out var s)) columns[(x, z)] = s = new SortedSet<int>();
                        if (s.Add(y)) names[(x, y, z)] = run.look;
                    }
            }
        }
    }

    bool Hit(int x, int z, float from, float to, out string look)
    {
        look = null;
        if (!columns.TryGetValue((x, z), out var s)) return false;
        int a = Mathf.CeilToInt(from / Rise), b = Mathf.FloorToInt(to / Rise) - 1;
        if (b < a) return false;
        var seen = s.GetViewBetween(a, b);
        if (seen.Count == 0) return false;
        look = names[(x, seen.Min, z)];
        return true;
    }

    string Touches(Vector3 feet, float radius, float tall)
    {
        int r = Mathf.CeilToInt(radius / Cell);
        int cx = Mathf.FloorToInt(feet.x / Cell), cz = Mathf.FloorToInt(feet.z / Cell);
        for (int x = cx - r; x <= cx + r; x++)
            for (int z = cz - r; z <= cz + r; z++)
            {
                float dx = Mathf.Max(0f, Mathf.Abs((x + 0.5f) * Cell - feet.x) - Cell * 0.5f), dz = Mathf.Max(0f, Mathf.Abs((z + 0.5f) * Cell - feet.z) - Cell * 0.5f);
                if (dx * dx + dz * dz > radius * radius) continue;
                if (Hit(x, z, feet.y + Knee, feet.y + tall, out var look)) return look;
            }
        return null;
    }

    IEnumerable<float> Floors(int x, int z, float low, float high, int foot = 1)
    {
        var tops = new SortedSet<int>();
        for (int dx = -foot; dx <= foot; dx++)
            for (int dz = -foot; dz <= foot; dz++)
                if (columns.TryGetValue((x + dx, z + dz), out var s))
                    foreach (int y in s.GetViewBetween(Mathf.FloorToInt(low / Rise), Mathf.FloorToInt(high / Rise)))
                        if (!s.Contains(y + 1)) tops.Add(y);
        int last = int.MinValue;
        foreach (int y in tops.Reverse())
        {
            if (last != int.MinValue && last - y < 4) continue;
            last = y;
            yield return (y + 1) * Rise;
        }
    }

    float ClearOf(int x, int y, int z)
    {
        if (stands.TryGetValue((x, y, z), out float known)) return known;
        var feet = new Vector3((x + 0.5f) * Cell, y * Rise, (z + 0.5f) * Cell);
        float clear = 0f;
        foreach (float r in new[] { Slim, 0.25f, 0.33f, 0.42f, 0.52f, Clear })
        {
            if (Touches(feet, r, Tall) != null) break;
            clear = r;
        }
        return stands[(x, y, z)] = clear;
    }

    (int x, int y, int z)? Stand(Vector3 at, float within)
    {
        (int, int, int)? best = null;
        float least = float.MaxValue;
        int r = Mathf.CeilToInt(within / Cell), cx = Mathf.FloorToInt(at.x / Cell), cz = Mathf.FloorToInt(at.z / Cell);
        for (int x = cx - r; x <= cx + r; x++)
            for (int z = cz - r; z <= cz + r; z++)
                foreach (float f in Floors(x, z, at.y - 0.9f, at.y + 0.7f))
                {
                    int y = Mathf.RoundToInt(f / Rise);
                    float d = new Vector2((x + 0.5f) * Cell - at.x, (z + 0.5f) * Cell - at.z).magnitude + Mathf.Abs(f - at.y) * 0.6f;
                    if (d >= least || ClearOf(x, y, z) <= 0f) continue;
                    least = d;
                    best = (x, y, z);
                }
        return best;
    }

    List<Vector3> Way((int x, int y, int z) from, (int x, int y, int z) to, out string stopped)
    {
        stopped = null;
        var open = new PriorityQueue<(int x, int y, int z), float>();
        var cost = new Dictionary<(int, int, int), float> { [from] = 0f };
        var came = new Dictionary<(int, int, int), (int x, int y, int z)>();
        float Left((int x, int y, int z) c) => Cell * Mathf.Sqrt((c.x - to.x) * (c.x - to.x) + (c.z - to.z) * (c.z - to.z));
        open.Enqueue(from, Left(from));
        var nearest = from;
        int asked = 0;
        while (open.TryDequeue(out var c, out _))
        {
            if (Left(c) + 0.5f * Mathf.Abs(c.y - to.y) * Rise < Left(nearest) + 0.5f * Mathf.Abs(nearest.y - to.y) * Rise) nearest = c;
            if (c.x == to.x && c.z == to.z && Math.Abs(c.y - to.y) < 6) { to = c; break; }
            if (++asked > 900000) break;
            for (int dx = -1; dx <= 1; dx++)
                for (int dz = -1; dz <= 1; dz++)
                {
                    if (dx == 0 && dz == 0) continue;
                    foreach (float f in Floors(c.x + dx, c.z + dz, c.y * Rise - Step - Rise, c.y * Rise + Step - Rise))
                    {
                        var n = (x: c.x + dx, y: Mathf.RoundToInt(f / Rise), z: c.z + dz);
                        float clear = ClearOf(n.x, n.y, n.z);
                        if (clear <= 0f) continue;
                        float k = cost[c] + Cell * Mathf.Sqrt(dx * dx + dz * dz) * (1f + 5f * (Clear - clear)) + 2.5f * Mathf.Abs(n.y - c.y) * Rise;
                        if (cost.TryGetValue(n, out float had) && had <= k) continue;
                        cost[n] = k;
                        came[n] = c;
                        open.Enqueue(n, k + Left(n));
                    }
                }
        }
        if (!to.Equals(from) && !came.ContainsKey(to))
        {
            var p = Place(nearest);
            stopped = string.Format(CultureInfo.InvariantCulture, "stopped at {0:0.00},{1:0.00},{2:0.00}, {3:0.0} m short; over it {4}", p.x, p.y, p.z, Left(nearest), string.Join(" ", new[] { 0.3f, 0.6f, 0.9f }.Select(d => { var w = Place(to) - p; w.y = 0f; return Touches(p + w.normalized * d, Slim, Tall) ?? "clear"; })));
            to = nearest;
        }
        var way = new List<Vector3>();
        for (var c = to; ; c = came[c])
        {
            way.Add(Place(c));
            if (c.Equals(from)) break;
        }
        way.Reverse();
        return way;
    }

    static Vector3 Place((int x, int y, int z) c) => new((c.x + 0.5f) * Cell, c.y * Rise, (c.z + 0.5f) * Cell);

    float FloorBy(Vector3 p, float near)
    {
        float best = near, least = 0.45f;
        foreach (float f in Floors(Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.z / Cell), near - 0.5f, near + 0.42f))
            if (Mathf.Abs(f - near) < least) { least = Mathf.Abs(f - near); best = f; }
        return best;
    }

    void Smooth(List<Vector3> way, HashSet<int> held)
    {
        for (int round = 0; round < 260; round++)
            for (int i = 1; i + 1 < way.Count; i++)
            {
                int far = Math.Min(round < 200 ? 1 + round % 4 : 1, Math.Min(i, way.Count - 1 - i));
                var to = (way[i - far] + way[i + far]) * 0.5f;
                var p = way[i] + (to - way[i]) * (held.Contains(i) ? 0.12f : 0.5f);
                p.y = FloorBy(p, way[i].y);
                if (Touches(p, 0.24f, Tall) == null || Touches(way[i], 0.24f, Tall) != null && Touches(p, Slim, Tall) == null) way[i] = p;
            }
    }

    static List<Vector3> Fine(IReadOnlyList<Vector3> way)
    {
        var fine = new List<Vector3> { way[0] };
        for (int i = 1; i < way.Count; i++)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(way[i - 1], way[i]) / Cell));
            for (int k = 1; k <= n; k++) fine.Add(Vector3.Lerp(way[i - 1], way[i], k / (float)n));
        }
        return fine;
    }

    static float[] Said(Vector3 p) => new[] { p.x, p.y, p.z };

    public static int Routed(string folder, string askFile)
    {
        var ask = JsonSerializer.Deserialize<FilmAsk>(File.ReadAllText(askFile));
        var place = PlaceList.Find(ask.key);
        var ground = TestGrounds.Use(ask.key);
        _ = ground.Height(1f, 1f);
        var stood = ask.takes.Select(t => t.places.Select(p => Film.World(place, ground, p)).ToList()).ToList();
        var looked = ask.takes.Select(t => (t.looks ?? Array.Empty<FilmPlace>()).Select(p => p == null ? null : Said(Film.World(place, ground, p))).ToArray()).ToList();
        var drawn = Read(folder);
        var said = new object[ask.takes.Length];
        var town = new Lazy<TownWalked>(() => new TownWalked(ask.key));
        var ladders = new Lazy<List<(Vector3, Vector3)>>(() => town.Value.Climbs.Where(c => c.ByHand).Select(c => (c.Foot, c.Head)).ToList());
        System.Threading.Tasks.Parallel.For(0, ask.takes.Length, k =>
        {
            var places = stood[k];
            if (k > 0 && k == ask.takes.Length - 1)
            {
                said[k] = new { stood = places.Select(Said).ToArray() };
                return;
            }
            var way = new List<Vector3>();
            var marks = new List<int>();
            var faults = new List<string>();
            if (ask.takes[k].free)
            {
                foreach (var p in places)
                {
                    if (way.Count > 0)
                    {
                        var a = way[^1];
                        int n = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(a, p) / Cell));
                        for (int i = 1; i <= n; i++) way.Add(Vector3.Lerp(a, p, i / (float)n));
                    }
                    else way.Add(p);
                    marks.Add(way.Count - 1);
                }
                for (int round = 0; round < 900; round++)
                    for (int i = 1; i + 1 < way.Count; i++)
                    {
                        int far = Math.Min(8, Math.Min(i, way.Count - 1 - i));
                        way[i] = Vector3.Lerp(way[i], (way[i - far] + way[i + far]) * 0.5f, 0.5f);
                    }
            }
            else
            {
                var along = new List<Vector3> { places[0] };
                for (int i = 1; i < places.Count; i++)
                {
                    int n = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(places[i - 1], places[i]) / 0.8f));
                    for (int j = 1; j <= n; j++) along.Add(Vector3.Lerp(places[i - 1], places[i], j / (float)n));
                }
                var body = new WalkBody(drawn, along, Round);
                (int x, int y, int z)? from = null;
                for (int i = 0; i < places.Count; i++)
                {
                    var at = body.Stand(places[i], 1.2f);
                    if (at == null) { faults.Add($"place {i}: nowhere to stand within 1.2 m of {places[i]}"); marks.Add(Math.Max(0, way.Count - 1)); continue; }
                    float off = Vector3.Distance(Place(at.Value), places[i]);
                    if (off > 0.35f) faults.Add($"place {i}: moved {off:0.00} m to {Place(at.Value)}");
                    if (from == null) way.Add(Place(at.Value));
                    else
                    {
                        var leg = body.Way(from.Value, at.Value, out string stopped);
                        if (stopped != null)
                        {
                            var proved = town.Value.walk.Way(Place(from.Value), Place(at.Value), ladders.Value);
                            if (proved == null) faults.Add($"leg to place {i}: {stopped}");
                            else leg = Fine(proved);
                        }
                        way.AddRange(leg.Skip(1));
                    }
                    marks.Add(way.Count - 1);
                    from = at;
                }
                body.Smooth(way, new HashSet<int>(marks));
            }
            said[k] = new { stood = stood[k].Select(Said).ToArray(), metres = way.Zip(way.Skip(1), (a, b) => (b - a).magnitude).Sum(), way = way.Select(p => new[] { p.x, p.y, p.z }).ToArray(), marks, faults, looks = looked[k] };
        });
        File.WriteAllText(Path.Combine(folder, "route.json"), JsonSerializer.Serialize(said));
        return 0;
    }

    public static int Checked(string folder, string askFile)
    {
        var ask = JsonSerializer.Deserialize<BodyAsk>(File.ReadAllText(askFile));
        var drawn = Read(folder);
        var feet = ask.feet.Select(f => new Vector3(f[0], f[1], f[2])).ToList();
        var said = new List<object>[4];
        System.Threading.Tasks.Parallel.For(0, 4, k =>
        {
            int from = feet.Count * k / 4, to = feet.Count * (k + 1) / 4;
            said[k] = new List<object>();
            if (from == to) return;
            var body = new WalkBody(drawn, feet.Skip(from).Take(to - from).Where((_, i) => i % 4 == 0).ToList(), 1.6f);
            for (int i = from; i < to; i++)
            {
                var touch = body.Touches(feet[i], ask.radius, ask.tall[i]);
                float floor = float.NaN;
                foreach (float f in body.Floors(Mathf.FloorToInt(feet[i].x / Cell), Mathf.FloorToInt(feet[i].z / Cell), feet[i].y - 1f, feet[i].y + 0.4f, 2)) if (float.IsNaN(floor) || Mathf.Abs(f - feet[i].y) < Mathf.Abs(floor - feet[i].y)) floor = f;
                var eye = feet[i] + Vector3.up * (ask.tall[i] - 0.2f);
                string by = body.Touches(eye - Vector3.up * Knee, 0.28f, 0.6f);
                said[k].Add(new { frame = i, touch, under = float.IsNaN(floor) ? (float?)null : feet[i].y - floor, close = by });
            }
        });
        File.WriteAllText(Path.Combine(folder, "body.json"), JsonSerializer.Serialize(said.SelectMany(s => s)));
        return 0;
    }
}
