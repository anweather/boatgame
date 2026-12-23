// The kit bench's meshes: a building kind's recipes made by the game's own plain code (KitBuildings, KitBlueprints, SettlementGrounds, KitMesh) and written as raw vertices and triangles with each skin's look, colour, paint and rendering layers, as KitDrawn (Unity's half) hands them to the kit's shader; the paintings made at run time (the plait, the checker, the straw's palette) beside them. Usage: kitmeshes <folder> scene:<key> <eye x,up,z> <at x,up,z> <reach> [<a figure x,z[,up]> ...], a whole settlement from an eye in it (Scene.cs), or kitmeshes <folder> <city | village:<key>> <type> <type|furniture> <seed> <count> <variants a,b,c | ->.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public static class Program
{
    const string VillagePrefix = "village:", ScenePrefix = "scene:";
    const float PlaitMetres = 0.6f;
    const uint OnDefault = 1u, UnlitByLamps = 1u << 1, IndoorNear = 1u << 8, IndoorFar = 1u << 9, IndoorFarthest = 1u << 10, Washed = 1u << 11, Sheltered = 1u << 12;

    sealed class Thing
    {
        public string what;
        public KitMesh mesh;
        public float frontage, depth;
        public string door;
        public int frame = -1;
        public float glow;
    }

    public static int Main(string[] args)
    {
        if (args.Length > 1 && args[1].StartsWith(ScenePrefix)) return Scened(args[0], args[1].Substring(ScenePrefix.Length), args.Skip(2).ToArray());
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

    static int Scened(string folder, string key, string[] said)
    {
        string Told(string name, string usual) => said.FirstOrDefault(s => s.StartsWith(name + "="))?.Substring(name.Length + 1) ?? usual;
        float Number(string v) => float.Parse(v, CultureInfo.InvariantCulture);
        var given = said.Where(s => !s.Contains('=')).Select(v => v.Split(',').Select(Number).ToArray()).ToArray();
        var storm = Told("storm", "").Split(',');
        var wind = Told("wind", "0,0").Split(',').Select(Number).ToArray();
        if (key == HomeVillageMade.Key) HomeIslandGround.Fill();
        if (!TestGroundVillages.Keys.Contains(key))
        {
            Console.Error.WriteLine($"no settlement {key}: one of {string.Join(", ", TestGroundVillages.Keys)}");
            return 1;
        }
        float[] eye = given[0], at = given[1];
        var scene = new Scene(key, new Vector2(eye[0], eye[2]), new Vector2(at[0], at[2]), given[2][0], given[2].Length > 1 ? given[2][1] : Scene.WholeAtLeast, given[2].Length > 2 ? given[2][2] : 13f, given[2].Length > 4 ? Enumerable.Range(0, (int)given[2][3]).Select(i => given[2][5] + i / given[2][4]).ToArray() : null, eye[1], storm[0] == "" ? null : new HomeStorm(Number(storm[0]), storm.Length > 1 ? Number(storm[1]) : 600f), Told("sign", "sail"), new Vector2(wind[0], wind[1]));
        Directory.CreateDirectory(folder);
        float[] Stood(float[] p) => new[] { p[0], scene.FloorAt(p[0], p[2]) + p[1], p[2] };
        Write(folder, scene.built.Select((m, i) => new Thing { what = i == 0 ? "near" : i == 1 ? "farther" : "stones", mesh = m, door = "" }).Concat(scene.moving.Select(m => new Thing { what = "moving", mesh = m.mesh, door = "", frame = m.frame, glow = m.glow })).ToList(), scene, new
        {
            eye = Stood(eye), at = Stood(at), water = scene.WaterLevel, lo = new[] { scene.lo.x, scene.lo.y, scene.lo.z }, hi = new[] { scene.hi.x, scene.hi.y, scene.hi.z },
            seconds = given[2].Length > 4 ? Enumerable.Range(0, (int)given[2][3]).Select(i => given[2][5] + i / given[2][4]).ToArray() : new[] { 0f },
            ramp = FireHeat.LightRamp().SelectMany(c => new[] { c.r, c.g, c.b, 1f }).ToArray(),
            canopies = scene.canopies.Select(c => new[] { c.at.x, c.at.y, c.at.z, c.reach }).ToArray(),
            lamps = scene.lamps.Select(l => new { at = new[] { l.at.x, l.at.y, l.at.z }, l.size, l.look, colour = l.look is CityLooks.Glow or CityLooks.HomeFlameHigh ? new[] { 1f, 0.6f, 0.25f } : new[] { KitMesh.ColourOf(l.look).r, KitMesh.ColourOf(l.look).g, KitMesh.ColourOf(l.look).b } }).ToArray(),
            figures = given.Skip(3).Select(f => new[] { f[0], scene.FloorAt(f[0], f[1]) + (f.Length > 2 ? f[2] : 0f), f[1] }).ToArray(),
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

    static List<Thing> Houses(string key, string kind, int[] chosen, int count)
    {
        if (key == HomeVillageMade.Key) HomeIslandGround.Fill();
        SettlementPlan plan;
        try { plan = TestGroundVillages.Plan(key); }
        catch (KeyNotFoundException) { throw new ArgumentException($"no village {key}: one of {string.Join(", ", TestGroundVillages.Keys)}"); }
        if (plan.buildings.Any(b => b.kit == kind)) chosen ??= SettlementKinds.Shown(plan, kind, count).ToArray();
        chosen ??= Enumerable.Range(0, Math.Min(count, plan.buildings.Count)).ToArray();
        return chosen.Select(i =>
        {
            if (i < 0 || i >= plan.buildings.Count) throw new ArgumentException($"{key} has houses 0 to {plan.buildings.Count - 1}");
            var h = plan.buildings[i];
            var alone = new SettlementPlan(key);
            bool stilted = SettlementKinds.OverMud(h.kit);
            float under = stilted ? SettlementKinds.MudUnder : 0f, floor = !stilted ? 0f : h.kit == StiltQuarterKit.Raft ? under + 0.42f : h.floor;
            alone.buildings.Add(new SettlementBuilding(new Vector2(h.wide * 0.5f, h.deep * 0.5f), new Vector2(0f, -1f), h.wide, h.deep, floor, h.eaves, h.rise, h.wall, h.roof, h.lean, h.chimney, h.seed, h.household, h.walling, h.kit, h.mirrored, h.sideOn));
            if (h.kit != null)
            {
                var facts = Of(SettlementKinds.Make(alone.buildings[0]));
                return new Thing { what = $"{h.kit} {i}, {SettlementKinds.Said(h)}", mesh = QuarterPieces.Village(alone, (x, z) => under), frontage = h.wide, depth = h.deep, door = facts.door };
            }
            return new Thing { what = $"house {i}: {h.walling} walls, {h.roof.Replace("kit.", "")} roof", mesh = QuarterPieces.Village(alone, (x, z) => under), frontage = h.wide, depth = h.deep, door = "" };
        }).ToList();
    }

    static uint LayersOf(string look)
    {
        if (look.EndsWith(KitMesh.Indoors))
        {
            float shade = KitMesh.ShadeOf(look);
            return UnlitByLamps | (shade >= KitMesh.NearShade ? IndoorNear : shade >= KitMesh.FarShade ? IndoorFar : IndoorFarthest);
        }
        if (look is CityLooks.Limewash or CityLooks.OldLimewash or CityLooks.Cob) return OnDefault | Washed;
        return look == CityLooks.Lining || KitMesh.IsSheltered(look) ? OnDefault | Sheltered : OnDefault;
    }

    static Vector2 Metred(Vector3 p, Vector3 n)
    {
        var along = new Vector3(-n.z, 0f, n.x);
        return Mathf.Abs(n.y) > 0.7f || along.sqrMagnitude < 1e-6f ? new Vector2(p.x, p.z) / PlaitMetres : new Vector2(Vector3.Dot(p, along.normalized), p.y) / PlaitMetres;
    }

    static Vector2 Checked(Vector3 p, Vector3 n)
    {
        float x = Mathf.Abs(n.x), y = Mathf.Abs(n.y), z = Mathf.Abs(n.z), period = Swatches.MissingCheck * 2f;
        return (y >= x && y >= z ? new Vector2(p.x, p.z) : x >= z ? new Vector2(p.z, p.y) : new Vector2(p.x, p.y)) / period;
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
                skins.Add(new { look, painting, paint, t.frame, t.glow, colour = new[] { colour.r, colour.g, colour.b }, layers, first = indexAt, count = tri.Count });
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
            foreach (var p in scene.Plains.Concat(scene.people?.frames ?? new List<Scene.Plain>()).Concat(scene.airs))
            {
                for (int i = 0; i < p.vertices.Count; i++)
                    foreach (float f in new[] { p.vertices[i].x, p.vertices[i].y, p.vertices[i].z, p.normals[i].x, p.normals[i].y, p.normals[i].z, p.uvs.Count > 0 ? p.uvs[i].x : p.deeps.Count > 0 ? p.deeps[i] : 0f, p.uvs.Count > 0 ? p.uvs[i].y : 0f }) vertices.Write(f);
                foreach (int i in p.triangles) triangles.Write(i + vertexAt);
                skins.Add(new { p.look, painting = p.painting ?? (p.paint == "" ? "none" : ""), p.frame, p.air, p.paint, colour = new[] { p.colour.r, p.colour.g, p.colour.b }, layers = OnDefault, first = indexAt, count = p.triangles.Count, smoothness = p.smoothness, twoSided = p.twoSided });
                vertexAt += p.vertices.Count;
                indexAt += p.triangles.Count;
            }
            said.Add(new { what = "ground", frontage = 0f, depth = 0f, door = "", lo = new float[3], hi = new float[3], triangles = scene.Plains.Sum(p => p.triangles.Count / 3), skins });
        }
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
        if (scene?.people != null) Pixels("people", FolkLaid.Side, FolkLaid.Side, scene.people.colours);
        var missingLook = Swatches.Missing;
        var facts = new
        {
            vertices = vertexAt,
            indices = indexAt,
            indoorShades = new[] { KitMesh.NearShade, KitMesh.FarShade, KitMesh.FarthestShade },
            missingGlow = Swatches.MissingGlow,
            missingGloss = missingLook.gloss,
            paintings,
            things = said,
            scene = seen,
        };
        File.WriteAllText(Path.Combine(folder, "kit.json"), JsonSerializer.Serialize(facts));
    }
}
