// The kit bench's meshes: a building kind's recipes made by the game's own plain code (KitBuildings, KitBlueprints, SettlementGrounds, KitMesh) and written as raw vertices and triangles with each skin's look, colour, paint and rendering layers, as KitDrawn (Unity's half) hands them to the kit's shader; the paintings made at run time (the plait, the checker, the straw's palette) beside them. Usage: kitmeshes <folder> home:<key>:<building[+building ...]> [cut metres], a building as seen from within, in its own frame, or several side by side cut open; kitmeshes <folder> scene:<key> <eye x,up,z> <at x,up,z> <reach> [<a figure x,z[,up]> ...], a whole settlement from an eye in it (Scene.cs), or kitmeshes <folder> <city | village:<key>> <type> <type|furniture> <seed> <count> <variants a,b,c | ->.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public static class Program
{
    const string VillagePrefix = "village:", ScenePrefix = "scene:", HomePrefix = "home:";
    const float PlaitMetres = 0.6f;
    const uint OnDefault = 1u, UnlitByLamps = 1u << 1, IndoorNear = 1u << 8, IndoorFar = 1u << 9, IndoorFarthest = 1u << 10, Washed = 1u << 11, Sheltered = 1u << 12;

    sealed class Thing
    {
        public string what;
        public KitMesh mesh;
        public float frontage, depth;
        public string door;
    }

    public static int Main(string[] args)
    {
        if (args.Length > 1 && args[1].StartsWith(ScenePrefix)) return Scened(args[0], args[1].Substring(ScenePrefix.Length), args.Skip(2).Select(v => v.Split(',').Select(n => float.Parse(n, CultureInfo.InvariantCulture)).ToArray()).ToArray());
        if (args.Length > 1 && args[1].StartsWith(HomePrefix)) return Homed(args[0], args[1].Split(':')[1], args[1].Split(':')[2], args.Length > 2 ? float.Parse(args[2], CultureInfo.InvariantCulture) : 0f);
        if (args.Length == 3 && args[1] == "film") return Film.Made(args[0], args[2]);
        if (args.Length == 3 && args[1] == "route") return Body.Routed(args[0], args[2]);
        if (args.Length == 3 && args[1] == "body") return Body.Checked(args[0], args[2]);
        if (args.Length != 7)
        {
            Console.Error.WriteLine("kitmeshes <folder> <city | village:<key>> <type> <type|furniture> <seed> <count> <variants a,b,c | ->");
            return 2;
        }
        string folder = args[0], place = args[1], kind = args[2];
        bool furniture = args[3] == "furniture";
        int seed = int.Parse(args[4], CultureInfo.InvariantCulture), count = int.Parse(args[5], CultureInfo.InvariantCulture);
        var variants = args[6] == "-" ? null : args[6].Split(',').Select(v => int.Parse(v, CultureInfo.InvariantCulture)).ToArray();
        List<Thing> things;
        try { things = place.StartsWith(VillagePrefix) ? Houses(place.Substring(VillagePrefix.Length), kind, variants, count) : Recipes(place, kind, furniture, seed, count, variants); }
        catch (ArgumentException e)
        {
            Console.Error.WriteLine(e.Message);
            return 1;
        }
        Directory.CreateDirectory(folder);
        Write(folder, things);
        return 0;
    }

    static int Scened(string folder, string key, float[][] given)
    {
        if (!TestGroundVillages.Keys.Contains(key))
        {
            Console.Error.WriteLine($"no settlement {key}: one of {string.Join(", ", TestGroundVillages.Keys)}");
            return 1;
        }
        float[] eye = given[0], at = given[1];
        var scene = new Scene(key, new Vector2(eye[0], eye[2]), new Vector2(at[0], at[2]), given[2][0], given[2].Length > 1 ? given[2][1] : Scene.WholeAtLeast, given[2].Length > 2 ? (int)given[2][2] : 0);
        Directory.CreateDirectory(folder);
        float[] Stood(float[] p) => new[] { p[0], scene.FloorAt(p[0], p[2]) + p[1], p[2] };
        Write(folder, scene.built.Select((m, i) => new Thing { what = i == 0 ? "near" : i == 1 ? "farther" : "stones", mesh = m, door = "" }).ToList(), scene, new
        {
            eye = Stood(eye), at = Stood(at), lo = new[] { scene.lo.x, scene.lo.y, scene.lo.z }, hi = new[] { scene.hi.x, scene.hi.y, scene.hi.z },
            canopies = scene.canopies.Select(c => new[] { c.at.x, c.at.y, c.at.z, c.reach }).ToArray(),
            lamps = scene.lamps.Select(l => new { at = new[] { l.at.x, l.at.y, l.at.z }, l.size, l.look, colour = Burning(l.look) }).ToArray(),
            figures = given.Skip(3).Select(f => new[] { f[0], scene.FloorAt(f[0], f[1]) + (f.Length > 2 ? f[2] : 0f), f[1] }).ToArray(),
        });
        return 0;
    }

    static float[] Burning(string look)
    {
        var c = look == CityLooks.Glow ? new Color(1f, 0.7f, 0.36f) : KitMesh.ColourOf(look);
        return new[] { c.r, c.g, c.b };
    }

    public static object[] LampsOf(IEnumerable<(Vector3 at, float size, string look)> lamps) => lamps.Select(l => (object)new { at = new[] { l.at.x, l.at.y, l.at.z }, l.size, l.look, colour = Burning(l.look) }).ToArray();

    public static object RoomSaid(KitStorey l, Vector3 corner, Quaternion turn, float mirrored)
    {
        Vector3 W(Vector3 p) => corner + turn * (float.IsNaN(mirrored) ? p : new Vector3(mirrored - p.x, p.y, p.z));
        float[] A(Vector3 p) => new[] { p.x, p.y, p.z };
        var middle = W(new Vector3((l.lo.x + l.hi.x) * 0.5f, l.lo.y, (l.lo.z + l.hi.z) * 0.5f));
        var across = turn * Vector3.right;
        return new
        {
            at = new[] { middle.x, middle.y, middle.z, across.x }, size = new[] { (l.hi.x - l.lo.x) * 0.5f, l.hi.y - l.lo.y, (l.hi.z - l.lo.z) * 0.5f, across.z },
            doors = l.doors.Select(d => A(W(d))).ToArray(), fire = l.fire is { } f ? A(W(f)) : null, lamp = l.lamp is { } p ? A(W(p)) : null,
            windows = LampsOf(l.windows.Select(w => (W(w.at), w.size, w.look))), small = LampsOf(l.small.Select(w => (W(w.at), w.size, w.look))),
        };
    }

    static KitMesh CutAt(KitMesh m, float high)
    {
        foreach (var k in m.skins)
        {
            var kept = new List<int>();
            for (int i = 0; i < k.triangles.Count; i += 3)
            {
                var ring = new List<int>();
                for (int c = 0; c < 3; c++)
                {
                    int p = k.triangles[i + c], q = k.triangles[i + (c + 1) % 3];
                    float a = k.vertices[p].y - high, b = k.vertices[q].y - high;
                    if (a <= 0f) ring.Add(p);
                    if (a * b >= 0f) continue;
                    ring.Add(k.vertices.Count);
                    k.vertices.Add(Vector3.Lerp(k.vertices[p], k.vertices[q], a / (a - b)));
                    k.normals.Add(Vector3.Lerp(k.normals[p], k.normals[q], a / (a - b)).normalized);
                }
                for (int c = 2; c < ring.Count; c++) kept.AddRange(new[] { ring[0], ring[c - 1], ring[c] });
            }
            k.triangles.Clear();
            k.triangles.AddRange(kept);
        }
        return m;
    }

    static int Homed(string folder, string key, string names, float cut)
    {
        var plan = TestGroundVillages.Plan(key);
        var homes = names.Split('+').Select(n => plan.buildings.Exists(b => b.household.name == n) ? plan.buildings.Find(b => b.household.name == n) : throw new ArgumentException($"no building {n} in {key}: {string.Join(", ", plan.buildings.Select(b => b.household.name))}")).ToList();
        Directory.CreateDirectory(folder);
        float[] A(Vector3 p) => new[] { p.x, p.y, p.z };
        if (cut > 0f)
        {
            var mesh = new KitMesh();
            var rooms = new List<object>();
            float x = 0f;
            foreach (var h in homes)
            {
                var r = QuarterPieces.Kinds(h);
                var corner = new Vector3(x, 0f, 0f);
                mesh.Add(r, corner, Quaternion.identity, h.mirrored);
                foreach (var l in r.storeys) rooms.Add(RoomSaid(l, corner, Quaternion.identity, h.mirrored ? r.frontage : float.NaN));
                x += h.wide + 0.5f;
            }
            Write(folder, new List<Thing> { new() { what = "homes", mesh = CutAt(mesh, cut), door = "" } }, null, new
            {
                eye = new[] { 0f, 0f, 0f }, at = new[] { 0f, 0f, 1f }, lo = new[] { -1f, -1f, -2f }, hi = new[] { x + 1f, 7f, 11f }, canopies = Array.Empty<float[]>(), lamps = Array.Empty<object>(), figures = Array.Empty<float[]>(),
                rooms, corner = new float[3], across = new[] { 1f, 0f, 0f }, back = new[] { 0f, 0f, 1f }, frontage = 0f, floor = true,
            });
            return 0;
        }
        var b = homes[0];
        var scene = new Scene(key, b.at, b.at + b.front, 48f, 16f, home: true);
        var at = new Vector3(CottageDress.Corner(b).x, b.floor, CottageDress.Corner(b).y);
        var turn = Quaternion.Euler(0f, b.Turn, 0f);
        Write(folder, scene.built.Select((m, i) => new Thing { what = i == 0 ? "near" : i == 1 ? "farther" : "stones", mesh = m, door = "" }).ToList(), scene, new
        {
            eye = A(at), at = A(at + turn * Vector3.forward), lo = A(at - Vector3.one * (b.wide > 15f ? 46f : 30f)), hi = A(at + Vector3.one * (b.wide > 15f ? 60f : 36f)),
            canopies = scene.canopies.Select(c => new[] { c.at.x, c.at.y, c.at.z, c.reach }).ToArray(), lamps = LampsOf(scene.lamps), figures = Array.Empty<float[]>(),
            rooms = scene.rooms.OrderBy(r => Vector3.Distance(r.corner, at)).ThenBy(r => r.room.lo.y).Take(8).Select(r => RoomSaid(r.room, r.corner, r.turn, r.mirrored)).ToArray(),
            corner = A(at), across = A(turn * Vector3.right * (b.mirrored ? -1f : 1f)), back = A(turn * Vector3.forward), frontage = b.mirrored ? b.wide : 0f, floor = false,
        });
        return 0;
    }

    static List<Thing> Recipes(string cityName, string kind, bool furniture, int seed, int count, int[] variants)
    {
        var city = KitBuildings.City(cityName) ?? throw new ArgumentException($"no city {cityName}: one of {string.Join(", ", KitBuildings.All.Select(c => c.id))}, or village:<key>");
        if (furniture)
        {
            var pieces = city.id == "bone" && BoneWall.Part(kind) != null ? Enumerable.Range(seed, count).Select(n => BoneWall.Make(kind, 0f, n)).ToList() : KindPicture.One(city, kind);
            if (pieces.Count == 0) throw new ArgumentException($"no piece {kind} in {city.id}: one of {string.Join(", ", city.furniture.Select(f => f.name))}");
            return pieces.Select(Of).ToList();
        }
        var t = Array.Find(city.types, k => k.name == kind) ?? KitBuildings.HinterlandKind(city.id, kind);
        if (t == null) throw new ArgumentException($"no type {kind} in {city.id}: one of {string.Join(", ", city.types.Select(k => k.name))}");
        if (KitBlueprints.Has(kind) && variants == null)
            return Enumerable.Range(0, count).Select(v =>
            {
                int b = v % KitBlueprints.Count;
                var plot = KitBlueprints.PlotFor(kind, b, t.frontage, t.depth);
                return Of(KitBlueprints.Make(city.id, kind, plot.x, plot.y, seed + v, b));
            }).ToList();
        var laid = variants ?? KitBuildings.Variants(seed, count);
        return laid.Select((v, i) => Of(KitBuildings.Make(city, t, seed + i, v))).ToList();
    }

    static Thing Of(KitRecipe r)
    {
        var f = KindPicture.FactsOf(r, 1);
        string door = string.Join("; ", f.doors.Select(d => string.Format(CultureInfo.InvariantCulture, "{0:0.00} by {1:0.00} m", d.wide, d.high)));
        return new Thing { what = f.what, mesh = KitMesh.Of(r), frontage = r.frontage, depth = r.depth, door = door };
    }

    static int[] Shown(SettlementPlan plan, string kind, int count)
    {
        if (!CapLandingKit.Has(kind)) return FjordTownKit.Shown(plan, kind, count).ToArray();
        var all = Enumerable.Range(0, plan.buildings.Count).Where(i => plan.buildings[i].kit == kind).ToList();
        var said = all.ToDictionary(i => i, i => CapLandingKit.Features(plan.buildings[i]));
        var shown = new List<int>();
        while (shown.Count < Math.Min(count, all.Count))
            shown.Add(all.Where(i => !shown.Contains(i)).OrderByDescending(i => shown.Count == 0 ? said[i].Count(f => f.StartsWith("+")) : shown.Min(o => said[i].Where((f, k) => f != said[o][k]).Count())).First());
        return shown.ToArray();
    }

    static List<Thing> Houses(string key, string kind, int[] chosen, int count)
    {
        SettlementPlan plan;
        try { plan = TestGroundVillages.Plan(key); }
        catch (KeyNotFoundException) { throw new ArgumentException($"no village {key}: one of {string.Join(", ", TestGroundVillages.Keys)}"); }
        if (plan.buildings.Any(b => b.kit == kind)) chosen ??= Shown(plan, kind, count);
        chosen ??= Enumerable.Range(0, Math.Min(count, plan.buildings.Count)).ToArray();
        return chosen.Select(i =>
        {
            if (i < 0 || i >= plan.buildings.Count) throw new ArgumentException($"{key} has houses 0 to {plan.buildings.Count - 1}");
            var h = plan.buildings[i];
            var alone = new SettlementPlan(key);
            alone.buildings.Add(new SettlementBuilding(new Vector2(h.wide * 0.5f, h.deep * 0.5f), new Vector2(0f, -1f), h.wide, h.deep, 0f, h.eaves, h.rise, h.wall, h.roof, h.lean, h.chimney, h.seed, h.household, h.walling, h.kit, h.mirrored));
            if (h.kit != null)
            {
                var facts = Of(QuarterPieces.Kinds(alone.buildings[0]));
                return new Thing { what = $"{h.kit} {i}, {(CapLandingKit.Has(h.kit) ? CapLandingKit.Said(h) : FjordTownKit.Said(h))}", mesh = QuarterPieces.Village(alone, (x, z) => 0f), frontage = h.wide, depth = h.deep, door = facts.door };
            }
            return new Thing { what = $"house {i}: {h.walling} walls, {h.roof.Replace("kit.", "")} roof", mesh = QuarterPieces.Village(alone, (x, z) => 0f), frontage = h.wide, depth = h.deep, door = "" };
        }).ToList();
    }

    public static uint LayersOf(string look)
    {
        if (look.EndsWith(KitMesh.Indoors))
        {
            float shade = KitMesh.ShadeOf(look);
            return UnlitByLamps | (shade >= KitMesh.NearShade ? IndoorNear : shade >= KitMesh.FarShade ? IndoorFar : IndoorFarthest);
        }
        if (look is CityLooks.Limewash or CityLooks.OldLimewash or CityLooks.Cob) return OnDefault | Washed;
        return look == CityLooks.Lining || KitMesh.IsSheltered(look) ? OnDefault | Sheltered : OnDefault;
    }

    public static Vector2 Metred(Vector3 p, Vector3 n)
    {
        var along = new Vector3(-n.z, 0f, n.x);
        return Mathf.Abs(n.y) > 0.7f || along.sqrMagnitude < 1e-6f ? new Vector2(p.x, p.z) / PlaitMetres : new Vector2(Vector3.Dot(p, along.normalized), p.y) / PlaitMetres;
    }

    public static Vector2 Checked(Vector3 p, Vector3 n)
    {
        float x = Mathf.Abs(n.x), y = Mathf.Abs(n.y), z = Mathf.Abs(n.z), period = Swatches.MissingCheck * 2f;
        return (y >= x && y >= z ? new Vector2(p.x, p.z) : x >= z ? new Vector2(p.z, p.y) : new Vector2(p.x, p.y)) / period;
    }

    public sealed class Shades
    {
        public float[] indoorShades { get; } = { KitMesh.NearShade, KitMesh.FarShade, KitMesh.FarthestShade };
        public float indoorDeepest { get; } = KitDrawnSaid.DeepestSky;
        public float[] indoorReach { get; } = { KitDrawnSaid.DoorReach, KitDrawnSaid.FireReach, KitDrawnSaid.LampReach, KitDrawnSaid.DoorLight };
        public float[] hearthGlow { get; } = { KitDrawnSaid.GlowReach, KitDrawnSaid.GlowShare, KitDrawnSaid.GlowMost, 0f };
        public float missingGlow { get; } = Swatches.MissingGlow;
        public float missingGloss { get; } = Swatches.Missing.gloss;
    }

    public static void Paintings(string folder, List<Color> palette, (Color[] colours, int columns, int rows) earth, out Dictionary<string, object> said, out Shades shades)
    {
        var paintings = new Dictionary<string, object>();
        void Painted(string name, Texture2D p) => Pixels(name, p.width, p.height, p.pixels);
        void Pixels(string name, int width, int height, Color[] pixels)
        {
            using var file = new BinaryWriter(File.Create(Path.Combine(folder, name + ".rgb")));
            foreach (var c in pixels)
                foreach (float f in new[] { c.r, c.g, c.b }) file.Write((byte)Mathf.RoundToInt(Mathf.Clamp01(f) * 255f));
            paintings[name] = new { file = name + ".rgb", width, height };
        }
        Painted("plait", Paint.Plait());
        Painted("checker", Paint.Checker());
        Pixels("straw", GabledThatch.StrawColumns, GabledThatch.StrawRows, Enumerable.Range(0, GabledThatch.StrawColumns * GabledThatch.StrawRows).Select(i => Straw.Colour(i % GabledThatch.StrawColumns, i / GabledThatch.StrawColumns)).ToArray());
        if (palette != null) Pixels("palette", 64, 64, Enumerable.Range(0, 64 * 64).Select(i => i < palette.Count ? palette[i] : Color.white).ToArray());
        if (earth.colours != null) Pixels("earth", earth.columns, earth.rows, earth.colours);
        said = paintings;
        shades = new Shades();
    }

    static void Write(string folder, List<Thing> things, Scene scene = null, object seen = null)
    {
        using var vertices = new BinaryWriter(File.Create(Path.Combine(folder, "vertices.bin")));
        using var triangles = new BinaryWriter(File.Create(Path.Combine(folder, "triangles.bin")));
        int vertexAt = 0, indexAt = 0;
        var said = new List<object>();
        foreach (var t in things)
        {
            var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            var hi = -lo;
            var skins = new List<object>();
            void Skin(string look, string painting, string paint, Color colour, uint layers, List<Vector3> v, List<Vector3> n, List<int> tri, Func<int, Vector2> uv)
            {
                if (v.Count == 0) return;
                for (int i = 0; i < v.Count; i++)
                {
                    lo = Vector3.Min(lo, v[i]);
                    hi = Vector3.Max(hi, v[i]);
                    var at = uv(i);
                    foreach (float f in new[] { v[i].x, v[i].y, v[i].z, n[i].x, n[i].y, n[i].z, at.x, at.y }) vertices.Write(f);
                }
                foreach (int i in tri) triangles.Write(i + vertexAt);
                skins.Add(new { look, painting, paint, colour = new[] { colour.r, colour.g, colour.b }, layers, first = indexAt, count = tri.Count });
                vertexAt += v.Count;
                indexAt += tri.Count;
            }
            foreach (var k in t.mesh.skins)
            {
                bool plait = KitMesh.Outdoors(k.look) is CityLooks.Plait or CityLooks.OldPlait, missing = k.look == CityLooks.Missing;
                Skin(k.look, plait ? "plait" : missing ? "checker" : "", KitMesh.PaintOf(k.look), KitMesh.ColourOf(KitMesh.Outdoors(k.look)), LayersOf(k.look), k.vertices, k.normals, k.triangles,
                    i => plait ? Metred(k.vertices[i], k.normals[i]) : missing ? Checked(k.vertices[i], k.normals[i]) : Vector2.zero);
            }
            var straw = t.mesh.thatch;
            Skin("the thatch", "straw", "Thatch", Color.white, OnDefault, straw.vertices, straw.normals, straw.triangles, i => straw.uvs[i]);
            said.Add(new { t.what, t.frontage, t.depth, t.door, lo = new[] { lo.x, lo.y, lo.z }, hi = new[] { hi.x, hi.y, hi.z }, triangles = t.mesh.Triangles + straw.triangles.Count / 3, skins });
        }
        if (scene != null)
        {
            var skins = new List<object>();
            foreach (var p in scene.Plains)
            {
                for (int i = 0; i < p.vertices.Count; i++)
                    foreach (float f in new[] { p.vertices[i].x, p.vertices[i].y, p.vertices[i].z, p.normals[i].x, p.normals[i].y, p.normals[i].z, 0f, 0f }) vertices.Write(f);
                foreach (int i in p.triangles) triangles.Write(i + vertexAt);
                skins.Add(new { p.look, painting = p.paint == "" ? "none" : "", p.paint, colour = new[] { p.colour.r, p.colour.g, p.colour.b }, layers = OnDefault, first = indexAt, count = p.triangles.Count, smoothness = p.smoothness, twoSided = p.twoSided });
                vertexAt += p.vertices.Count;
                indexAt += p.triangles.Count;
            }
            said.Add(new { what = "ground", frontage = 0f, depth = 0f, door = "", lo = new float[3], hi = new float[3], triangles = scene.Plains.Sum(p => p.triangles.Count / 3), skins });
        }
        Paintings(folder, null, default, out var paintings, out var shades);
        var facts = new
        {
            vertices = vertexAt,
            indices = indexAt,
            shades.indoorShades,
            shades.indoorDeepest,
            shades.indoorReach,
            shades.hearthGlow,
            missingGlow = shades.missingGlow,
            missingGloss = shades.missingGloss,
            paintings,
            things = said,
            scene = seen,
        };
        File.WriteAllText(Path.Combine(folder, "kit.json"), JsonSerializer.Serialize(facts));
    }
}

static class KitDrawnSaid
{
    public const float DeepestSky = 0.025f, DoorReach = 1.4f, FireReach = 0.85f, LampReach = 0.75f, DoorLight = 1.8f, GlowReach = 4.5f, GlowShare = 0.6f, GlowMost = 1f;
}
