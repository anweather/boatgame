// What the game hands the graphics card of a great city (#1794, brief 509), counted without drawing it: its buildings in the game's own tiles of 64 m, whole to 150 m of a tile's middle, plain to 600 and some sixty triangles past it (StandIns, CityAfar), only the tiles in the picture; furniture, squares and people by their own lines. Asked at the bench's eyes and at a place every 8 m of every street, twelve ways round.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class CityWeighed
{
    public const float EveryMetres = 8f, EyesUp = 1.7f, Fov = 60f, Aspect = 16f / 9f;
    public const int Ways = 12;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    sealed class Part
    {
        public string name;
        public Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        public long[] triangles;
        public float[] to;

        public Vector3 Middle => (lo + hi) * 0.5f;

        public Part Round(IEnumerable<KitMesh> meshes)
        {
            foreach (var m in meshes)
                foreach (var k in m.skins)
                    foreach (var v in k.vertices)
                    {
                        lo = Vector3.Min(lo, v);
                        hi = Vector3.Max(hi, v);
                    }
            return this;
        }

        public long At(Vector3 eye)
        {
            float away = (Middle - eye).magnitude;
            for (int k = 0; k < to.Length; k++) if (away <= to[k]) return triangles[k];
            return 0;
        }
    }

    readonly List<Part> parts = new();
    readonly Vector3 light;

    public CityWeighed(CityBlocks blocks, CityFurniture furniture, SquaresLaid squares, IEnumerable<Vector3> people, Vector3 light)
    {
        this.light = light;
        Buildings(blocks);
        foreach (var kv in furniture.tiles)
            Add("furniture", new[] { kv.Value }, SmallLevels.Fades(kv.Key.size) ? SmallLevels.ClassLine(kv.Key.size) : StandIns.CityPlain);
        if (squares != null)
            foreach (var q in squares.squares)
            {
                Levels("squares", new[] { q.houses, q.housesPlain, q.housesBlock }, q.Whole, StandIns.CityPlain, StandIns.CityBlockTo);
                Levels("squares", new[] { q.things, q.thingsPlain }, q.Whole, SquaresLaid.ThingsTo);
            }
        long near = PeopleShapes.Figure(PeopleShapes.Frame.Stand, 0f, false, "counted").triangles.Sum(p => p.Value.Count) / 3, far = PeopleShapes.Far("counted far").triangles.Sum(p => p.Value.Count) / 3;
        foreach (var at in people)
            parts.Add(new Part { name = "people", lo = at - new Vector3(0.3f, 0f, 0.3f), hi = at + new Vector3(0.3f, 1.8f, 0.3f), triangles = new[] { near, far }, to = new[] { SmallLevels.PeopleWholeTo, SmallLevels.PeopleShownTo } });
    }

    public static int Whole(KitRecipe r)
    {
        var m = new KitMesh { leavesApart = true };
        m.Add(r, Vector3.zero, Quaternion.identity);
        return m.Triangles;
    }

    public static string Kinds(CityBlocks blocks, int most = 12) => string.Join("\n", blocks.kits.Where(k => !EarthworksLaid.Is(k.recipe)).GroupBy(k => k.recipe.type)
        .Select(g => (g.Key, many: g.Count(), each: (long)g.Average(k => Whole(k.recipe)))).OrderByDescending(g => g.many * g.each).Take(most)
        .Select(g => string.Format(Inv, "kind weighed: {0}: {1} of {2} triangles, {3:0.0} thousand", g.Key, g.many, g.each, g.many * g.each / 1000f)));

    public static string Made(CityBlocks blocks, string type)
    {
        var of = blocks.kits.Where(k => k.recipe.type == type).Select(k => k.recipe).ToList();
        if (of.Count == 0) return "";
        var by = new Dictionary<string, (int many, long triangles)>();
        void Count(string name, IEnumerable<KitSolid> solids)
        {
            foreach (var g in solids)
            {
                var one = new KitMesh();
                one.Add(g, Vector3.zero, Quaternion.identity);
                var was = by.GetValueOrDefault($"{name} {g.look} {g.shape}");
                by[$"{name} {g.look} {g.shape}"] = (was.many + 1, was.triangles + one.Triangles);
            }
        }
        foreach (var r in of)
        {
            Count("near", r.near);
            Count("within", r.within);
            foreach (var g in r.grown) by[$"grown {g.look}"] = (by.GetValueOrDefault($"grown {g.look}").many + 1, by.GetValueOrDefault($"grown {g.look}").triangles + g.triangles.Count / 3);
        }
        foreach (var k in blocks.kits.Where(k => k.recipe.type == type).Take(20))
        {
            Vector3 mid = k.corner + k.turn * new Vector3(k.recipe.frontage * 0.5f, 0f, k.recipe.depth * 0.5f), front = k.turn * Vector3.back;
            by[string.Format(Inv, "one at {0:0.0}:{1:0.0} facing {2:0.00}:{3:0.00}", mid.x, mid.z, front.x, front.z)] = (0, 0);
        }
        return string.Join("\n", by.OrderByDescending(p => p.Value.triangles).Take(40).Select(p => string.Format(Inv, "made of, {0}: {1}: {2:0.0} of them, {3} triangles", type, p.Key, p.Value.many / (float)of.Count, p.Value.triangles / of.Count)));
    }

    void Add(string name, KitMesh[] meshes, params float[] to) => Levels(name, meshes, to);

    void Levels(string name, KitMesh[] meshes, params float[] to)
    {
        if (meshes[0].Triangles > 0) parts.Add(new Part { name = name, triangles = meshes.Select(m => (long)m.Triangles).ToArray(), to = to }.Round(meshes.Take(1)));
    }

    void Buildings(CityBlocks blocks)
    {
        static bool Near(KitRecipe r) => r.role == BuildingRole.Furniture && BoneWall.Part(r.type) == null && r.type != BoneFieldWall.Name;
        static bool Own(KitRecipe r) => r.type == BoneFieldWall.Name && r.block.Count > 0;
        var afar = new CityAfar(blocks.kits.Where(k => !EarthworksLaid.Is(k.recipe) && !Own(k.recipe) && !Near(k.recipe)).Select(k => new CityAfar.Asked(k.recipe, k.plot != null || k.recipe.type == BoneFieldWall.Name)).ToList()).Worked();
        var tiles = new Dictionary<(bool, int, int), (KitMesh whole, KitMesh plain, KitMesh block)>();
        int asked = 0;
        foreach (var k in blocks.kits)
        {
            bool works = EarthworksLaid.Is(k.recipe);
            float wide = works ? EarthworksLaid.Tile : 64f;
            var key = (works, Mathf.FloorToInt(k.corner.x / wide), Mathf.FloorToInt(k.corner.z / wide));
            if (!tiles.TryGetValue(key, out var t)) tiles[key] = t = (new KitMesh { leavesApart = true }, new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true }, new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true });
            t.whole.Add(k.recipe, k.corner, k.turn, k.mirrored);
            if (works || Own(k.recipe))
            {
                t.plain.Add(k.recipe, k.corner, k.turn, k.mirrored);
                t.block.AddBlock(k.recipe, k.corner, k.turn, k.mirrored);
            }
            else if (!Near(k.recipe))
            {
                afar.Plain(asked, t.plain, k.corner, k.turn, k.mirrored);
                afar.Lay(asked++, t.block, k.corner, k.turn, k.mirrored);
            }
        }
        foreach (var (key, t) in tiles)
            Levels(key.Item1 ? "walls" : "buildings", new[] { t.whole, t.plain, t.block }, key.Item1 ? new[] { EarthworksLaid.WholeTo, EarthworksLaid.PaintedTo, StandIns.CityBlockTo } : new[] { StandIns.CityWhole, StandIns.CityPlain, StandIns.CityBlockTo });
    }

    public Dictionary<string, long> From(Vector3 eye, Vector3 ahead)
    {
        var frame = new SeenFrame(eye, ahead, Vector3.up, Fov, Aspect, light);
        var sum = new Dictionary<string, long>();
        foreach (var p in parts)
        {
            long n = p.At(eye);
            if (n > 0 && frame.Pictures(p.lo, p.hi)) sum[p.name] = sum.GetValueOrDefault(p.name) + n;
        }
        return sum;
    }

    static string Told(Dictionary<string, long> of) => string.Join(", ", of.OrderByDescending(p => p.Value).Select(p => string.Format(Inv, "{0} {1:0.0}", p.Key, p.Value / 1000f)));

    public string Said(IEnumerable<(string name, Vector3 eye, Vector3 at)> eyes, CityPlan plan, Func<Vector2, float> ground)
    {
        var lines = new List<string>();
        foreach (var (name, eye, at) in eyes)
        {
            var of = From(eye, at - eye);
            lines.Add(string.Format(Inv, "weighed as the game draws it, {0}: {1:0.0} thousand: {2}", name, of.Values.Sum() / 1000f, Told(of)));
        }
        (long most, string where, Dictionary<string, long> of) worst = (-1, "", null);
        int places = 0;
        void Weighed(Vector3 eye)
        {
            places++;
            for (int k = 0; k < Ways; k++)
            {
                var of = From(eye, Quaternion.Euler(0f, k * 360f / Ways, 0f) * Vector3.forward);
                long n = of.Values.Sum();
                if (n > worst.most) worst = (n, string.Format(Inv, "{0:0}:{1:0} looking {2:0} degrees, {3:0} m over the ground", eye.x, eye.z, k * 360f / Ways, eye.y - ground(new Vector2(eye.x, eye.z))), of);
            }
        }
        foreach (var s in plan.streets)
            for (float along = 0f; along <= s.way.Length; along += EveryMetres)
            {
                var p = CityLines.Along(s.way, along, out _);
                Weighed(new Vector3(p.x, ground(p) + EyesUp, p.y));
            }
        if (plan.above is { } c)
        {
            foreach (int k in c.Decks()) Weighed(c.Deck(k).at + Vector3.forward * (c.Deck(k).round + 1f) + Vector3.up * EyesUp);
            foreach (var s in c.spans) Weighed(s.At(0.5f) + Vector3.up * EyesUp);
        }
        lines.Add(string.Format(Inv, "weighed as the game draws it, worst of {0} street places: {1:0.0} thousand: {2} (at {3})", places, worst.most / 1000f, Told(worst.of), worst.where));
        return string.Join("\n", lines);
    }
}
