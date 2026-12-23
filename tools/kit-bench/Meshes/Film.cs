// A whole settlement made once for a film (tools/kit-bench/film.mjs): every building and piece whole and plain, so each frame picks by its distance, the ground, water, stones, trees and grass fine along the walk and coarser away from it, its people, lamps, caps and rooms, written as one mesh cut into runs (a look's triangles in one place, with their box and the distances they are drawn at).
using System;
using System.Collections.Generic;
using System.Globalization;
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
    public int hour { get; set; }
    public float[][][] about { get; set; }
    public FilmTake[] takes { get; set; }
    public JsonElement[][] folk { get; set; }
    public bool canoe { get; set; }
}

public static class Film
{
    const float WholeTo = 70f, WithinTo = 26f, CellWide = 12f;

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

    static float Floor(SettlementPlan plan, ITestGround ground, Vector2 p) => Mathf.Max(plan.DeckAt(p), Mathf.Max(ground.Water, ground.Height(p.x, p.y)));

    static CapPose Pose(string said) => said switch { "sit" => CapPose.Sit, "mend" or "give" => CapPose.Work, "carry" => CapPose.Carry, "run" => CapPose.Play, _ => CapPose.Stand };

    public static Vector3 World(SettlementPlan plan, ITestGround ground, FilmPlace p)
    {
        if (p.home == null) return new Vector3(p.at[0], p.level ? p.up : Floor(plan, ground, new Vector2(p.at[0], p.at[^1])) + p.up, p.at[^1]);
        if (!plan.buildings.Exists(h => h.household.name == p.home)) throw new ArgumentException($"no building {p.home}: {string.Join(", ", plan.buildings.Select(h => h.household.name))}");
        var b = plan.buildings.Find(h => h.household.name == p.home);
        var corner = CottageDress.Corner(b);
        return new Vector3(corner.x, b.floor, corner.y) + Quaternion.Euler(0f, b.Turn, 0f) * new Vector3(b.mirrored ? b.wide - p.at[0] : p.at[0], p.up, p.at[^1]);
    }

    public static int Made(string folder, string askFile)
    {
        var ask = JsonSerializer.Deserialize<FilmAsk>(File.ReadAllText(askFile));
        var plan = TestGroundVillages.Plan(ask.key);
        var ground = TestGrounds.Use(ask.key);
        foreach (var b in plan.buildings) _ = TestGrounds.LookAt(ground, b.at.x, b.at.y);
        var lines = ask.about.Select(l => l.Select(p => new Vector3(p[0], 0f, p[^1])).ToArray()).ToList();
        var walk = new WalkLine(lines);
        Directory.CreateDirectory(folder);
        using var vertices = new BinaryWriter(new BufferedStream(File.Create(Path.Combine(folder, "vertices.bin")), 1 << 20));
        var skins = new Dictionary<string, Skin>();
        uint laid = 0;

        void Lay(Skin s, List<Vector3> v, List<Vector3> n, List<int> tri, Func<int, Vector2> uv, float from, float to, Vector2? middle = null)
        {
            tri = Enumerable.Range(0, tri.Count / 3).Where(t => Sound(v[tri[3 * t]]) && Sound(v[tri[3 * t + 1]]) && Sound(v[tri[3 * t + 2]])).SelectMany(t => new[] { tri[3 * t], tri[3 * t + 1], tri[3 * t + 2] }).ToList();
            if (tri.Count == 0) return;
            Vector3 lo = v[tri[0]], hi = lo;
            var moved = new Dictionary<int, uint>();
            int first = s.triangles.Count;
            foreach (int i in tri)
            {
                if (!moved.TryGetValue(i, out uint at))
                {
                    moved[i] = at = laid++;
                    lo = Vector3.Min(lo, v[i]);
                    hi = Vector3.Max(hi, v[i]);
                    var u = uv(i);
                    vertices.Write(v[i].x); vertices.Write(v[i].y); vertices.Write(v[i].z);
                    vertices.Write(n[i].x); vertices.Write(n[i].y); vertices.Write(n[i].z);
                    vertices.Write(u.x); vertices.Write(u.y);
                }
                s.triangles.Add(at);
            }
            var m = middle ?? new Vector2((lo.x + hi.x) * 0.5f, (lo.z + hi.z) * 0.5f);
            s.runs.Add(new[] { first, tri.Count, lo.x, lo.y, lo.z, hi.x, hi.y, hi.z, m.x, m.y, from, to });
        }

        Skin Kept(string key, Func<Skin> make)
        {
            if (!skins.TryGetValue(key, out var s)) skins[key] = s = make();
            return s;
        }

        void Kit(KitMesh mesh, float from, float to, Vector2 middle)
        {
            foreach (var k in mesh.skins)
            {
                bool plait = KitMesh.Outdoors(k.look) is CityLooks.Plait or CityLooks.OldPlait, missing = k.look == CityLooks.Missing, within = k.look.EndsWith(KitMesh.Indoors);
                if (within && from > 0f) continue;
                var s = Kept(k.look, () =>
                {
                    var c = KitMesh.ColourOf(KitMesh.Outdoors(k.look));
                    return new Skin { look = k.look, painting = plait ? "plait" : missing ? "checker" : "", paint = KitMesh.PaintOf(k.look), colour = new[] { c.r, c.g, c.b }, layers = Program.LayersOf(k.look) };
                });
                Lay(s, k.vertices, k.normals, k.triangles, i => plait ? Program.Metred(k.vertices[i], k.normals[i]) : missing ? Program.Checked(k.vertices[i], k.normals[i]) : Vector2.zero, from, within ? Mathf.Min(to, WithinTo) : to, middle);
            }
            var straw = mesh.thatch;
            if (straw.triangles.Count > 0) Lay(Kept("the thatch", () => new Skin { look = "the thatch", painting = "straw", paint = "Thatch", colour = new[] { 1f, 1f, 1f }, layers = 1 }), straw.vertices, straw.normals, straw.triangles, i => straw.uvs[i], from, to, middle);
        }

        void Both(SettlementPlan part)
        {
            var whole = QuarterPieces.Village(part, ground.Height);
            var all = whole.skins.SelectMany(k => k.vertices).Where(Sound).ToList();
            if (all.Count == 0 && whole.thatch.vertices.Count == 0) return;
            Vector3 lo = all.Count > 0 ? all[0] : whole.thatch.vertices[0], hi = lo;
            foreach (var v in all) { lo = Vector3.Min(lo, v); hi = Vector3.Max(hi, v); }
            var middle = new Vector2((lo.x + hi.x) * 0.5f, (lo.z + hi.z) * 0.5f);
            float to = WholeTo + 0.5f * new Vector2(hi.x - lo.x, hi.z - lo.z).magnitude;
            Kit(whole, 0f, to, middle);
            Kit(KitMesh.LaidAs(new KitLevel(0f, 0f, QuarterPieces.Furniture, QuarterPieces.Yards, false), () => QuarterPieces.Village(part, ground.Height)), to, 1e9f, middle);
        }

        var parts = new Dictionary<(int, int), SettlementPlan>();
        SettlementPlan Cell(Vector2 p)
        {
            var c = (Mathf.FloorToInt(p.x / CellWide), Mathf.FloorToInt(p.y / CellWide));
            if (!parts.TryGetValue(c, out var s)) parts[c] = s = new SettlementPlan(ask.key);
            return s;
        }
        foreach (var b in plan.buildings)
        {
            var alone = new SettlementPlan(ask.key);
            alone.buildings.Add(b);
            Both(alone);
        }
        foreach (var b in plan.bounds) Cell(b.line[0]).bounds.Add(b);
        foreach (var g in plan.gates) Cell(g.at).gates.Add(g);
        foreach (var r in plan.racks) Cell(r.from).racks.Add(r);
        foreach (var b in plan.boats) Cell(b.at).boats.Add(b);
        foreach (var t in plan.things) Cell(t.at).things.Add(t);
        foreach (var t in plan.pieces)
        {
            var one = Cell(new Vector2(t.corner.x, t.corner.z));
            one.pieces.Add(t);
        }
        foreach (var part in parts.Values) Both(part);

        var scene = new Scene(ask.key, walk, ask.hour);
        int number = 40;
        foreach (var f in ask.folk ?? Array.Empty<JsonElement[]>())
        {
            var at = new Vector2(f[0].GetSingle(), f[1].GetSingle());
            string pose = f[4].GetString();
            float up = f[2].GetSingle();
            scene.Folk(new CapFolk(new Vector3(at.x, (up == 0f ? Floor(plan, ground, at) : ground.Water + up) + (pose == "sit" ? 0.38f : 0f), at.y), f[3].GetSingle(), Pose(pose), pose is "child" or "run", number++));
        }
        if (ask.canoe)
        {
            var hull = new KitRecipe("bench", "a canoe", BuildingRole.Street, true, 1f, 1f, 7);
            StiltParts.Canoe(hull, new Vector3(0f, -0.1f, 1.2f), 0f, 6.2f, 7, true, StiltParts.Black, true, 0f, 1.35f);
            var mesh = new KitMesh();
            mesh.Add(hull, Vector3.zero, Quaternion.identity);
            foreach (var k in mesh.skins)
            {
                var c = KitMesh.ColourOf(k.look);
                Lay(Kept("carried " + k.look, () => new Skin { look = "carried " + k.look, painting = "", paint = KitMesh.PaintOf(k.look), colour = new[] { c.r, c.g, c.b }, layers = 1 }), k.vertices, k.normals, k.triangles, _ => Vector2.zero, -1f, 2e9f);
            }
        }
        foreach (var m in scene.built) Kit(m, 0f, 1e9f, walk.Middle);
        var palette = new List<Color>();
        const float texel = 0.1f, beyond = 26f;
        var corner = walk.Lo - Vector2.one * beyond;
        int columns = Mathf.Min(2048, Mathf.CeilToInt((walk.Hi.x + beyond - corner.x) / texel)), rows = Mathf.Min(2048, Mathf.CeilToInt((walk.Hi.y + beyond - corner.y) / texel));
        (int i, int j) origin = (Mathf.FloorToInt(corner.x / texel), Mathf.FloorToInt(corner.y / texel));
        var earth = new Color[columns * rows];
        System.Threading.Tasks.Parallel.For(0, rows, j =>
        {
            for (int i = 0; i < columns; i++) earth[j * columns + i] = scene.Worked(origin.i + i, origin.j + j, texel);
        });
        Vector2 On(Vector3 v) => new((v.x / texel - origin.i) / columns, (v.z / texel - origin.j) / rows);
        bool OnEarth(Vector3 v)
        {
            var u = On(v);
            return u.x > 0.02f && u.y > 0.02f && u.x < 0.98f && u.y < 0.98f;
        }
        foreach (var p in scene.Plains)
        {
            bool shade = p.shade;
            var s = Kept(shade ? $"shades {p.twoSided}" : p.look, () => new Skin { look = shade ? "shades" : p.look, painting = shade ? "palette" : "none", paint = p.paint, colour = shade ? new[] { 1f, 1f, 1f } : new[] { p.colour.r, p.colour.g, p.colour.b }, layers = 1, smoothness = shade ? 0.06f : p.smoothness, twoSided = p.twoSided });
            int swatch = palette.Count;
            if (shade) palette.Add(p.colour);
            var uv = new Vector2((swatch % 64 + 0.5f) / 64f, (swatch / 64 + 0.5f) / 64f);
            bool soil = p.look.StartsWith("ground ");
            var painted = Kept("earth", () => new Skin { look = "earth", painting = "earth", paint = p.paint, colour = new[] { 1f, 1f, 1f }, layers = 1, smoothness = 0.05f });
            foreach (var tile in Enumerable.Range(0, p.triangles.Count / 3).GroupBy(t =>
            {
                var v = p.vertices[p.triangles[3 * t]];
                float wide = walk.Off(new Vector2(v.x, v.z)) > 80f ? 80f : 16f;
                return (Mathf.FloorToInt(v.x / wide), Mathf.FloorToInt(v.z / wide), wide, soil && OnEarth(v));
            })) Lay(tile.Key.Item4 ? painted : s, p.vertices, p.normals, tile.SelectMany(t => new[] { p.triangles[3 * t], p.triangles[3 * t + 1], p.triangles[3 * t + 2] }).ToList(), i => p.look == "water" ? new Vector2(scene.WaterDeep(p.vertices[i]), 0f) : tile.Key.Item4 ? On(p.vertices[i]) : shade ? uv : Vector2.zero, 0f, 1e9f);
        }
        if (palette.Count > 64 * 64) throw new InvalidOperationException($"{palette.Count} shades of ground and leaf: the palette holds {64 * 64}");

        using (var file = new BinaryWriter(new BufferedStream(File.Create(Path.Combine(folder, "triangles.bin")), 1 << 20)))
        using (var runs = new BinaryWriter(File.Create(Path.Combine(folder, "runs.bin"))))
        {
            uint at = 0;
            var said = new List<object>();
            int run = 0;
            foreach (var s in skins.Values)
            {
                foreach (uint i in s.triangles) file.Write(i);
                foreach (var r in s.runs)
                {
                    runs.Write(at + (uint)r[0]);
                    runs.Write((uint)r[1]);
                    for (int i = 2; i < 12; i++) runs.Write(r[i]);
                }
                said.Add(new { s.look, s.painting, s.paint, s.colour, s.layers, s.smoothness, s.twoSided, first = run, count = s.runs.Count });
                run += s.runs.Count;
                at += (uint)s.triangles.Count;
            }
            Program.Paintings(folder, palette, (earth, columns, rows), out var paintings, out var shades);
            File.WriteAllText(Path.Combine(folder, "film.json"), JsonSerializer.Serialize(new
            {
                water = ground.Water, triangles = at / 3, runs = run, skins = said, paintings, shades,
                canopies = scene.canopies.Select(c => new[] { c.at.x, c.at.y, c.at.z, c.reach }).ToArray(), lamps = Program.LampsOf(scene.lamps),
                rooms = scene.rooms.Select(r => Program.RoomSaid(r.room, r.corner, r.turn, r.mirrored)).ToArray(),
            }));
        }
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
