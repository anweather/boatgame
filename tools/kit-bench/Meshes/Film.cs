// One take of a film made once (tools/kit-bench/walk-film.mjs): the place within reach of the take's line, every building and piece whole and, past a distance, plain, each frame picking by its distance; the ground, water, stones, trees and grass of the bench's own scene, fine along the line; its lamps, caps, smokes and rooms; written as one mesh cut into runs (a look's triangles in one place, with their box and the distances they are drawn at). What hangs loose (cloth, a blade of grass) says how loose by the length of its normal over one, and the shader lets the wind have it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public sealed class FilmPlace
{
    public float[] at { get; set; }
    public string home { get; set; }
    public float up { get; set; }
    public bool level { get; set; }
}

public sealed class FilmTake
{
    public FilmPlace[] places { get; set; }
    public FilmPlace[] looks { get; set; }
    public bool free { get; set; }
}

public sealed class FilmAsk
{
    public string key { get; set; }
    public float reach { get; set; } = 400f;
    public float whole { get; set; } = 90f;
    public string[] without { get; set; } = Array.Empty<string>();
    public FilmPlace[] line { get; set; }
    public FilmTake[] takes { get; set; }
}

public static class Film
{
    const float WithinTo = 9f, RopesTo = 65f, CellWide = 12f, Swatches = 64f;

    static readonly string[] Hung = { CityLooks.Cloth, CityLooks.Linen, CityLooks.Madder, CityLooks.Woad, CityLooks.Bleached, CityLooks.OldSail, CityLooks.TanSail, CityLooks.Dulse, CityLooks.DulseWeave, CityLooks.Stockfish, CityLooks.MarkRed, CityLooks.MarkBlack };

    static readonly string[] Ropes = { CityLooks.Rope, CityLooks.OldRope, CityLooks.Net };

    public sealed class Skin
    {
        public string look, painting, paint;
        public float[] colour;
        public uint layers;
        public float smoothness = -1f;
        public bool twoSided;
        public readonly List<uint> triangles = new();
        public readonly List<float[]> runs = new();
    }

    static bool Sound(Vector3 p) => float.IsFinite(p.x) && float.IsFinite(p.y) && float.IsFinite(p.z);

    public static Vector3 World(MadePlace place, ITestGround ground, FilmPlace p)
    {
        var plan = place.Plan;
        if (p.home == null) return new Vector3(p.at[0], p.level ? p.up : Mathf.Max(plan.DeckAt(new Vector2(p.at[0], p.at[^1])), Mathf.Max(ground.Water, ground.Height(p.at[0], p.at[^1]))) + p.up, p.at[^1]);
        if (!plan.buildings.Exists(h => h.household.name == p.home)) throw new ArgumentException($"no building {p.home}: {string.Join(", ", plan.buildings.Select(h => h.household.name))}");
        var b = plan.buildings.Find(h => h.household.name == p.home);
        var (corner, turn) = place.stands(b, 0f);
        return corner + turn * new Vector3(b.mirrored ? b.wide - p.at[0] : p.at[0], p.up, p.at[^1]);
    }

    static float[] Looseness(IReadOnlyList<Vector3> v, IReadOnlyList<int> triangles)
    {
        var over = Enumerable.Range(0, v.Count).ToArray();
        int Root(int i)
        {
            while (over[i] != i) i = over[i] = over[over[i]];
            return i;
        }
        var first = new Dictionary<(int, int, int), int>();
        for (int i = 0; i < v.Count; i++)
        {
            if (!Sound(v[i])) continue;
            var at = (Mathf.RoundToInt(v[i].x * 50f), Mathf.RoundToInt(v[i].y * 50f), Mathf.RoundToInt(v[i].z * 50f));
            if (first.TryGetValue(at, out int same)) over[Root(i)] = Root(same);
            else first[at] = i;
        }
        for (int i = 0; i < triangles.Count; i += 3)
        {
            over[Root(triangles[i + 1])] = Root(triangles[i]);
            over[Root(triangles[i + 2])] = Root(triangles[i]);
        }
        var box = new Dictionary<int, (Vector3 lo, Vector3 hi)>();
        var top = new Dictionary<int, Vector3>();
        for (int i = 0; i < v.Count; i++)
        {
            int r = Root(i);
            if (!top.TryGetValue(r, out var highest) || v[i].y > highest.y) top[r] = v[i];
            box[r] = box.TryGetValue(r, out var b) ? (Vector3.Min(b.lo, v[i]), Vector3.Max(b.hi, v[i])) : (v[i], v[i]);
        }
        return Enumerable.Range(0, v.Count).Select(i =>
        {
            var (lo, hi) = box[Root(i)];
            float tall = hi.y - lo.y, across = new Vector2(hi.x - lo.x, hi.z - lo.z).magnitude;
            if (tall is > 0.1f and < 0.7f && across > tall * 2.2f && across < 6f) return Mathf.Clamp(new Vector2(v[i].x - top[Root(i)].x, v[i].z - top[Root(i)].z).magnitude * 0.4f, 0f, 1f);
            return tall < 0.12f || tall > 3f || across > 4f || across > tall * 6f ? 0f : Mathf.Clamp(hi.y - v[i].y, 0f, 1f);
        }).ToArray();
    }

    public static int Made(string folder, string askFile)
    {
        var ask = JsonSerializer.Deserialize<FilmAsk>(File.ReadAllText(askFile));
        var place = PlaceList.Find(ask.key);
        var plan = place.Plan;
        var ground = TestGrounds.Use(ask.key);
        var line = ask.line.Select(p => World(place, ground, p)).ToList();
        var walk = new WalkLine(new List<Vector3[]> { line.ToArray() });
        var scene = new Scene(new Scene.Ask { key = ask.key, eye = new Vector3(line[0].x, 1f, line[0].z), at = new Vector3(line[^1].x, 1f, line[^1].z), reach = ask.reach, whole = ask.whole, along = walk });
        Directory.CreateDirectory(folder);
        using var vertices = new BinaryWriter(new BufferedStream(File.Create(Path.Combine(folder, "vertices.bin")), 1 << 20));
        var skins = new Dictionary<string, Skin>();
        uint laid = 0;

        void Lay(Skin s, IReadOnlyList<Vector3> v, IReadOnlyList<Vector3> n, IEnumerable<int> triangles, Func<int, Vector2> uv, float from, float to, Vector2? middle = null, float[] loose = null)
        {
            var all = triangles as IReadOnlyList<int> ?? triangles.ToList();
            var moved = new Dictionary<int, uint>();
            int first = s.triangles.Count;
            Vector3 lo = Vector3.one * 1e9f, hi = -lo;
            for (int t = 0; t < all.Count; t += 3)
            {
                if (!Sound(v[all[t]]) || !Sound(v[all[t + 1]]) || !Sound(v[all[t + 2]])) continue;
                for (int k = 0; k < 3; k++)
                {
                    int i = all[t + k];
                    if (!moved.TryGetValue(i, out uint at))
                    {
                        moved[i] = at = laid++;
                        lo = Vector3.Min(lo, v[i]);
                        hi = Vector3.Max(hi, v[i]);
                        var u = uv(i);
                        var facing = loose != null ? n[i].normalized * (1f + loose[i]) : n[i];
                        foreach (float f in new[] { v[i].x, v[i].y, v[i].z, facing.x, facing.y, facing.z, u.x, u.y }) vertices.Write(f);
                    }
                    s.triangles.Add(at);
                }
            }
            if (s.triangles.Count == first) return;
            var m = middle ?? new Vector2((lo.x + hi.x) * 0.5f, (lo.z + hi.z) * 0.5f);
            s.runs.Add(new[] { first, s.triangles.Count - first, lo.x, lo.y, lo.z, hi.x, hi.y, hi.z, m.x, m.y, from, to });
        }

        Skin Kept(string key, Func<Skin> make)
        {
            if (!skins.TryGetValue(key, out var s)) skins[key] = s = make();
            return s;
        }

        void Kit(KitMesh mesh, float from, float to, Vector2 middle, float half)
        {
            foreach (var k in mesh.skins)
            {
                string look = k.look, outdoors = KitMesh.Outdoors(look);
                bool plait = outdoors is CityLooks.Plait or CityLooks.OldPlait, missing = look == CityLooks.Missing, within = look.EndsWith(KitMesh.Indoors);
                if (within && from > 0f || k.triangles.Count == 0) continue;
                var s = Kept(look, () =>
                {
                    var c = KitMesh.ColourOf(outdoors);
                    return new Skin { look = look, painting = plait ? "plait" : missing ? "checker" : "", paint = KitMesh.PaintOf(look), colour = new[] { c.r, c.g, c.b }, layers = Program.LayersOf(look) };
                });
                Lay(s, k.vertices, k.normals, k.triangles, i => plait ? Program.Metred(k.vertices[i], k.normals[i]) : missing ? Program.Checked(k.vertices[i], k.normals[i]) : k.UvOf(i), from, within ? Mathf.Min(to, WithinTo + half) : Ropes.Contains(look) && half > 0f ? Mathf.Min(to, RopesTo + half) : to, middle, !within && Hung.Contains(look) ? Looseness(k.vertices, k.triangles) : null);
            }
            var straw = mesh.thatch;
            if (straw.triangles.Count > 0) Lay(Kept("the thatch", () => new Skin { look = "the thatch", painting = "straw", paint = "Thatch", colour = new[] { 1f, 1f, 1f }, layers = 1 }), straw.vertices, straw.normals, straw.triangles, i => straw.uvs[i], from, to, middle);
        }

        var light = new KitLevel(0f, 0f, QuarterPieces.Furniture, QuarterPieces.Yards, false);
        void Both(KitMesh whole, Func<KitMesh> plain)
        {
            var all = whole.skins.SelectMany(k => k.vertices).Concat(whole.thatch.vertices).Where(Sound).ToList();
            if (all.Count == 0) return;
            Vector3 lo = all[0], hi = lo;
            foreach (var v in all) { lo = Vector3.Min(lo, v); hi = Vector3.Max(hi, v); }
            var middle = new Vector2((lo.x + hi.x) * 0.5f, (lo.z + hi.z) * 0.5f);
            float half = 0.5f * new Vector2(hi.x - lo.x, hi.z - lo.z).magnitude, near = walk.Off(middle) - half;
            bool far = near < ask.whole && ask.whole < ask.reach;
            if (near < ask.whole) Kit(whole, 0f, far ? ask.whole + half : 1e9f, middle, half);
            if (ask.whole < ask.reach) Kit(KitMesh.LaidAs(light, plain), near < ask.whole ? ask.whole + half : 0f, 1e9f, middle, half);
        }

        foreach (var (r, h, corner, turn) in scene.made)
        {
            var alone = new SettlementPlan(ask.key);
            alone.buildings.Add(h);
            var whole = new KitMesh();
            whole.Add(r, corner, turn, h.mirrored);
            whole.AddInside(r, corner, turn, h.mirrored);
            Both(whole, () => QuarterPieces.Village(alone, ground.Height));
        }
        var parts = new Dictionary<(int, int), SettlementPlan>();
        void In(Vector2 p, Action<SettlementPlan> add)
        {
            if (walk.Off(p) > ask.reach) return;
            var c = (Mathf.FloorToInt(p.x / CellWide), Mathf.FloorToInt(p.y / CellWide));
            if (!parts.TryGetValue(c, out var s)) parts[c] = s = new SettlementPlan(ask.key);
            add(s);
        }
        foreach (var b in plan.buildings.Where(b => b.kit == null)) In(b.at, s => s.buildings.Add(b));
        foreach (var b in plan.bounds) In(b.line[0], s => s.bounds.Add(b));
        foreach (var g in plan.gates) In(g.at, s => s.gates.Add(g));
        foreach (var r in plan.racks) In(r.from, s => s.racks.Add(r));
        foreach (var b in plan.boats) In(b.at, s => s.boats.Add(b));
        foreach (var t in plan.things) In(t.at, s => s.things.Add(t));
        foreach (var t in plan.pieces.Where(t => !ask.without.Contains(t.recipe.type))) In(new Vector2(t.corner.x, t.corner.z), s => s.pieces.Add(t));
        foreach (var part in parts.Values) Both(QuarterPieces.Village(part, ground.Height), () => QuarterPieces.Village(part, ground.Height));
        foreach (var m in scene.built) Kit(m, 0f, 1e9f, walk.Middle, 0f);

        var palette = new List<Color>();
        foreach (var p in scene.Plains)
        {
            bool shade = p.painted == null && p.own.Count == 0 && char.IsDigit(p.look[^1]);
            string group = shade ? $"{p.look.Split(' ')[0]} shades {p.twoSided} {p.smoothness}" : p.look;
            var s = Kept(group, () => new Skin { look = group, painting = shade ? "palette" : p.painted != null ? p.painted.name : p.paint == "" ? "none" : "", paint = p.paint, colour = shade || p.painted != null ? new[] { 1f, 1f, 1f } : new[] { p.colour.r, p.colour.g, p.colour.b }, layers = 1, smoothness = p.smoothness, twoSided = p.twoSided });
            int swatch = palette.Count;
            if (shade) palette.Add(p.colour);
            var uv = new Vector2((swatch % (int)Swatches + 0.5f) / Swatches, (swatch / (int)Swatches + 0.5f) / Swatches);
            bool blades = p.look.StartsWith("blade");
            foreach (var tile in Enumerable.Range(0, p.triangles.Count / 3).GroupBy(t =>
            {
                var v = p.vertices[p.triangles[3 * t]];
                float wide = walk.Off(new Vector2(v.x, v.z)) > 80f ? 80f : 16f;
                return (Mathf.FloorToInt(v.x / wide), Mathf.FloorToInt(v.z / wide), wide);
            })) Lay(s, p.vertices, p.normals, tile.SelectMany(t => new[] { p.triangles[3 * t], p.triangles[3 * t + 1], p.triangles[3 * t + 2] }).ToList(), i => shade ? uv : p.At(i), 0f, blades ? 45f : 1e9f);
        }
        if (palette.Count > Swatches * Swatches) throw new InvalidOperationException($"{palette.Count} shades of ground and leaf: the palette holds {Swatches * Swatches}");

        using var file = new BinaryWriter(new BufferedStream(File.Create(Path.Combine(folder, "triangles.bin")), 1 << 20));
        using var runs = new BinaryWriter(File.Create(Path.Combine(folder, "runs.bin")));
        uint begins = 0;
        var said = new List<object>();
        int run = 0;
        foreach (var s in skins.Values)
        {
            foreach (uint i in s.triangles) file.Write(i);
            foreach (var r in s.runs)
            {
                runs.Write(begins + (uint)r[0]);
                runs.Write((uint)r[1]);
                for (int i = 2; i < 12; i++) runs.Write(r[i]);
            }
            said.Add(new { s.look, s.painting, s.paint, s.colour, s.layers, s.smoothness, s.twoSided, first = run, count = s.runs.Count });
            run += s.runs.Count;
            begins += (uint)s.triangles.Count;
        }
        var paintings = Program.Paintings(folder, scene.Plains);
        Program.Palette(folder, paintings, "palette", palette);
        File.WriteAllText(Path.Combine(folder, "film.json"), JsonSerializer.Serialize(new
        {
            water = ground.Water, triangles = begins / 3, runs = run, skins = said, paintings, stills = Program.Stills(), glows = Program.Glows(scene.Shines),
            indoorShades = new[] { KitMesh.NearShade, KitMesh.FarShade, KitMesh.FarthestShade },
            canopies = scene.canopies.Select(c => new[] { c.at.x, c.at.y, c.at.z, c.reach }).ToArray(), lamps = Program.LampsOf(scene.lamps),
            smokes = scene.smokes.Select(k => new[] { k.at.x, k.at.y, k.at.z, k.size }).ToArray(),
            rooms = scene.storeys.Select(r => Program.RoomSaid(r.room, r.world, r.turn)).ToArray(),
        }));
        return 0;
    }
}

public sealed class WalkLine
{
    readonly List<Vector2[]> lines;
    readonly List<Vector2> every = new();

    public WalkLine(List<Vector3[]> takes)
    {
        lines = takes.Select(t => t.Select(p => new Vector2(p.x, p.z)).ToArray()).ToList();
        foreach (var l in lines)
            for (int i = 1; i < l.Length; i++)
            {
                int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(l[i - 1], l[i]) / 2f));
                for (int k = 0; k <= n; k++) every.Add(Vector2.Lerp(l[i - 1], l[i], k / (float)n));
            }
    }

    public WalkLine(Vector2 eye) => (lines, every) = (new List<Vector2[]> { new[] { eye, eye } }, new List<Vector2> { eye });

    public IReadOnlyList<Vector2> Every => every;

    public Vector2 Middle => every.Aggregate(Vector2.zero, (a, b) => a + b) / every.Count;

    public Vector2 Lo => every.Aggregate(every[0], Vector2.Min);

    public Vector2 Hi => every.Aggregate(every[0], Vector2.Max);

    public Vector2 Nearest(Vector2 p)
    {
        var best = every[0];
        float least = float.MaxValue;
        foreach (var e in every)
        {
            float d = (e - p).sqrMagnitude;
            if (d >= least) continue;
            least = d;
            best = e;
        }
        return best;
    }

    public float Off(Vector2 p)
    {
        float least = float.MaxValue;
        foreach (var l in lines)
            for (int i = 1; i < l.Length; i++)
            {
                var d = l[i] - l[i - 1];
                float t = Mathf.Clamp01(Vector2.Dot(p - l[i - 1], d) / Mathf.Max(1e-6f, d.sqrMagnitude));
                least = Mathf.Min(least, (p - l[i - 1] - d * t).sqrMagnitude);
            }
        return Mathf.Sqrt(least);
    }
}
