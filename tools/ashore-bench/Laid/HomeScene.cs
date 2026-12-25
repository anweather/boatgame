// The home island for the ashore bench (#202): the grown home raised by the game's own raising steps with its village, as today or planted (-home-planted), its eyes named by the hill path's own places, the village's buildings as the kit makes them in one colour a look, the streams as flat water, and from far off its far shape in place of the near one.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class HomeScene
{
    public static bool FromFar(IslandPlan plan, Vector3 eye, string name) => plan.Grown == null ? Mid(name) && !Asked(name, "midnear") : !Asked(name, "near") && !Asked(name, "midnear") && (Asked(name, "far") || Asked(name, "midfar") || Asked(name, "midnone") || new Vector2(eye.x, eye.z).magnitude > plan.half * 2f);

    public static bool Mid(string name) => Asked(name, "midnear") || Asked(name, "midfar") || Asked(name, "midnone");

    public static (Vector3, Vector3) MidEye(string name, Vector2 from)
    {
        var v = name.TrimStart("midnearfo".ToCharArray()).Split('@').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        float turn = (v.Length > 1 ? v[1] : 0f) * Mathf.Deg2Rad;
        var way = new Vector2(from.x * Mathf.Cos(turn) + from.y * Mathf.Sin(turn), from.y * Mathf.Cos(turn) - from.x * Mathf.Sin(turn));
        return (new Vector3(way.x * v[0], v.Length > 2 ? v[2] : 2.2f, way.y * v[0]), new Vector3(0f, 90f, 0f));
    }

    static bool Asked(string name, string word) => name.StartsWith(word, StringComparison.Ordinal) && name.Length > word.Length && char.IsDigit(name[word.Length]);

    public static GroundPalette Palette(IslandPlan plan) => IslandPlantsStep.Home(plan) ? GroundPalette.HomePlanted : GroundPalette.For(plan.kind);

    static void Began(int seed, bool plants, bool made, out IslandPlan plan)
    {
        HomePlanted.RoostsOf = Colony.RoostsOf;
        IslandWorld.Current.PlantHome(plants);
        HomeVillageLaid.Made = made;
        HomeVillageLaid.Fill();
        plan = IslandPlan.Home(seed);
    }

    public static List<Stand> Raised(int seed, bool plants, out IslandPlan plan, out RaisedIsland island) => Raised(seed, plants, true, out plan, out island);

    public static List<Stand> Raised(int seed, bool plants, bool village, out IslandPlan plan, out RaisedIsland island)
    {
        Began(seed, plants, village, out plan);
        island = new RaisedIsland(plan, seed);
        List<ForestTrees.Tree> trees = null;
        foreach (var step in RaisingStep.ByMake)
        {
            if (step.MakeOrder >= 40 && trees == null && !plants)
            {
                trees = GrownForest.Place(plan, island.heights, island.n, island.step);
                foreach (var t in trees) if (!ForestTrees.Low(t.kind)) island.standing.Add(new Vector2(t.foot.x, t.foot.z));
            }
            step.Make(island);
        }
        var stands = Stands.Today(island);
        foreach (var kind in (trees ?? new List<ForestTrees.Tree>()).GroupBy(t => t.kind))
        {
            bool low = ForestTrees.Low(kind.Key);
            var stand = new Stand("Forest " + kind.Key, (ForestShapes.Of(kind.Key, true), low ? TreeLevels.ShrubWholeTo : TreeLevels.ForestWholeTo), (ForestShapes.Of(kind.Key, false), low ? TreeLevels.LowGrowthTo : 1e9f)) { shadow = !low, foot = 0.75f, by = StandBy.Forest };
            foreach (var t in kind)
            {
                ForestShapes.Stand(t, Vector2.zero, out var at, out var turn, out var size);
                stand.places.Add(Matrix4x4.TRS(at, turn, size));
            }
            stands.Add(stand);
        }
        return stands;
    }

    public static void Write(string folder, int seed, string[] asked, View view, bool plants)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var stands = Raised(seed, plants, out var plan, out var island);
        double made = clock.Elapsed.TotalSeconds;
        Village(stands, plan);
        Water(stands, plan, island);
        int far = asked.Any(a => FromFar(plan, Eye(a, plan, island).Item1, a)) ? Far(folder, plan, seed) : 0;
        Scene.Written(folder, seed, new Scene.Subject { plan = plan, island = island, stands = stands, eyes = name => Eye(name, plan, island), kind = "home", far = far }, asked, view, clock, made);
        Lights(folder, plan);
    }

    static KitMesh shade;

    static void Shade(string folder, Vector3 c, Vector3 fire, float reach)
    {
        var cells = new ShadeCells(shade.skins.Where(k => k.triangles.Count > 0).Select(k => new ShadeCells.Skin(k.vertices.Select(v => v - c).ToArray(), k.triangles.ToArray(), k.look.EndsWith(KitMesh.Indoors))).ToList()).cells.Where(q => q.Away(fire) < reach).ToList();
        for (int l = 0; l <= ShadeCells.From.Length; l++)
        {
            var at = new List<float>();
            var tris = new List<int>();
            foreach (var shape in cells.Select(q => q.shapes[l]))
            {
                int first = at.Count / 3;
                foreach (var v in shape.at) at.AddRange(new[] { v.x, v.y, v.z });
                foreach (int t in shape.tris.Concat(shape.sheets)) tris.Add(first + t);
            }
            Bytes.Write(System.IO.Path.Combine(folder, $"fireshade{l}.bin"), at);
            Bytes.Write(System.IO.Path.Combine(folder, $"fireshade{l}-tris.bin"), tris);
        }
    }

    static void Lights(string folder, IslandPlan plan)
    {
        var laid = HomeVillageLaid.PlanOf(plan);
        var c = new Vector3(plan.centre.x, 0f, plan.centre.y);
        string N(params float[] v) => "[" + string.Join(",", v.Select(x => x.ToString("R", CultureInfo.InvariantCulture))) + "]";
        string Light(string kind, Vector3 at, float reach, Color colour, float bright) => $"{{\"kind\":\"{kind}\",\"at\":{N(at.x, at.y, at.z)},\"reach\":{N(reach).Trim('[', ']')},\"colour\":{N(colour.r * bright, colour.g * bright, colour.b * bright)}}}";
        var lights = new List<string>();
        var shapes = new HomeVillageShapes(laid, false, false);
        foreach (var (at, _) in shapes.lamps) lights.Add(Light("lamp", at - c + Vector3.down * 0.25f, 7f, new Color(1f, 0.68f, 0.36f), 1.6f));
        var fire = BonfireLight.WholeGathering;
        var middle = new Vector3(plan.village.x, laid.Ground(plan.village), plan.village.y) - c;
        lights.Add(Light("fire", middle + Vector3.up * (0.35f + fire.up), fire.reach, fire.colour, fire.bright));
        Shade(folder, c, middle + Vector3.up * (0.35f + fire.up), fire.reach);
        var rooms = new List<string>();
        foreach (var h in laid.huts)
        {
            if (h.form == HomeForm.Shed) continue;
            float a = h.Round ? 0f : h.doorTo * Mathf.Deg2Rad;
            var floor = new Vector3(h.at.x, h.floor, h.at.y) - c;
            var door = new Vector3(h.Door.x, h.floor + 1f, h.Door.y) - c;
            rooms.Add($"{{\"at\":{N(floor.x, floor.y, floor.z, Mathf.Cos(a))},\"size\":{(h.Round ? N(h.wide * 0.5f, h.peak + 0.5f, -1f, 0f) : N(h.wide * 0.5f, h.peak + 0.5f, h.deep * 0.5f, -Mathf.Sin(a)))},\"door\":{N(door.x, door.y, door.z, h.wall)},\"fire\":{N(floor.x, floor.y + 0.25f, floor.z, 0.12f)}}}");
            lights.Add(Light("hearth", floor + Vector3.up * 0.25f, Mathf.Sqrt(h.wide * h.wide + h.deep * h.deep) * 0.5f + 0.2f, new Color(1f, 0.56f, 0.22f), 3.2f));
        }
        var (heights, wide, high, from) = shapes.stain;
        var map = new List<float>(wide * high * 4);
        for (int i = 0; i < wide * high; i++) map.AddRange(new[] { heights[i * 2], heights[i * 2 + 1], 0f, 0f });
        Bytes.Write(System.IO.Path.Combine(folder, "_KitGroundHeight.map"), map);
        float t = HomeVillageGround.StainTexel;
        System.IO.File.WriteAllText(System.IO.Path.Combine(folder, "village.json"), $"{{\"lights\":[{string.Join(",", lights)}],\"rooms\":[{string.Join(",", rooms)}],\"stain\":{{\"width\":{wide},\"height\":{high},\"rect\":{N(from.x - c.x, from.y - c.z, 1f / (wide * t), 1f / (high * t))}}}}}");
    }

    static ForestShapes.Shape Plain(IEnumerable<(IList<Vector3> v, IList<Vector3> n, IList<int> t, Color c)> parts)
    {
        var s = new ForestShapes.Shape();
        foreach (var (v, n, t, colour) in parts)
        {
            int from = s.verts.Count;
            var c = colour.linear;
            c.a = 0f;
            s.verts.AddRange(v);
            s.normals.AddRange(n);
            for (int i = 0; i < v.Count; i++)
            {
                s.colors.Add(c);
                s.sway.Add(Vector4.zero);
            }
            foreach (int k in t) s.tris.Add(from + k);
        }
        return s;
    }

    static void Village(List<Stand> stands, IslandPlan plan)
    {
        var laid = HomeVillageLaid.PlanOf(plan);
        HomeVillageMade.Hand(() => laid, null);
        var made = HomeVillageMade.Settlement(laid);
        var mesh = KitMesh.Made();
        foreach (var b in made.buildings)
        {
            var at = CottageDress.Corner(b);
            mesh.Add(SettlementKinds.Make(b, CottageDress.Below(b, (x, z) => laid.Ground(new Vector2(x, z)))), new Vector3(at.x, b.floor, at.y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored);
        }
        foreach (var (recipe, corner, turn) in made.pieces) mesh.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f));
        var c = new Vector3(plan.centre.x, 0f, plan.centre.y);
        shade = mesh;
        var shape = Plain(mesh.skins.Where(k => k.triangles.Count > 0).Select(k => ((IList<Vector3>)k.vertices.Select(v => v - c).ToList(), (IList<Vector3>)k.normals, (IList<int>)k.triangles, KitMesh.ColourOf(KitMesh.Outdoors(k.look)))));
        var stand = new Stand("Village", (shape, 1e9f)) { shadow = true, foot = 1f, tint = new Vector4(0f, 0f, 1f, 1f) };
        stand.places.Add(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one));
        stands.Add(stand);
    }

    static void Water(List<Stand> stands, IslandPlan plan, RaisedIsland island)
    {
        var falls = island.Of<WaterfallStep.Made>().shape;
        if (falls == null) return;
        var parts = new List<(IList<Vector3>, IList<Vector3>, IList<int>, Color)>();
        foreach (var (piece, colour) in new[] { (falls.stream, new Color(0.24f, 0.36f, 0.34f)), (falls.pool, new Color(0.16f, 0.3f, 0.3f)), (falls.sheet, new Color(0.86f, 0.92f, 0.95f)) })
            if (piece.tris.Count > 0) parts.Add((piece.at, Enumerable.Repeat(Vector3.up, piece.at.Count).ToList(), piece.tris, colour));
        if (parts.Count == 0) return;
        var stand = new Stand("Water", (Plain(parts), 1e9f)) { foot = 1f, tint = new Vector4(0f, 0f, 1f, 1f), alike = true };
        stand.places.Add(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one));
        stands.Add(stand);
    }

    public static int Far(string folder, IslandPlan plan, int seed)
    {
        IslandFar.Own = HomeFar.Of;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var far = IslandFar.For(new IslandSeen(plan), seed);
        Console.WriteLine($"far shape {far.Packed().verts.Length} points, {far.tris.Length / 3} triangles, {clock.ElapsedMilliseconds} ms");
        var corners = new List<float>();
        for (int k = 0; k < far.verts.Length; k++)
        {
            Vector3 p = far.verts[k], n = far.normals[k];
            var c = far.colors[k];
            Vector3 leaf = far.leaves?[k] ?? Vector3.zero, shares = far.shares?[k] ?? Vector3.zero;
            corners.AddRange(new[] { p.x, p.y, p.z, n.x, n.y, n.z, c.r, c.g, c.b, c.a, 0f, 0f, 0f, 0f, 0f, 1f, 0f, leaf.x, leaf.y, leaf.z, shares.x, shares.y, shares.z });
        }
        Bytes.Write(Path.Combine(folder, "far.bin"), corners);
        Bytes.Write(Path.Combine(folder, "far-tris.bin"), new List<int>(far.tris));
        return far.tris.Length;
    }

    static (Vector3, Vector3) Eye(string name, IslandPlan plan, RaisedIsland island)
    {
        float H(Vector2 p) => BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, p);
        Vector3 On(Vector2 p, float up = Eyes.Up) => new(p.x, Mathf.Max(H(p), 0f) + up, p.y);
        if (name.Contains('>'))
        {
            var v = name.Split('>').Select(s => s.Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray()).ToArray();
            return (On(new Vector2(v[0][0], v[0][1]), v[0][2]), On(new Vector2(v[1][0], v[1][1]), v[1][2]));
        }
        var village = plan.village - plan.centre;
        var out2 = plan.villageWay;
        var dock = plan.DockHead - plan.centre;
        var top = plan.path.Top - plan.centre;
        var points = plan.path.points.Select(p => new Vector2(p.x, p.z) - plan.centre).ToList();
        (Vector3, Vector3) Walked(float metres, float ahead = 9f)
        {
            Vector2 At(float d)
            {
                for (int i = 1; i < points.Count; i++)
                {
                    float l = (points[i] - points[i - 1]).magnitude;
                    if (d <= l) return Vector2.Lerp(points[i - 1], points[i], d / l);
                    d -= l;
                }
                return points[^1] + (points[^1] - points[^2]).normalized * d;
            }
            return (On(At(metres)), On(At(metres + ahead), 1.5f));
        }
        if (name.StartsWith("path", StringComparison.Ordinal)) return Walked(float.Parse(name.Substring(4), CultureInfo.InvariantCulture));
        if (Asked(name, "sea") || Asked(name, "near") || Asked(name, "far"))
        {
            float away = float.Parse(name.TrimStart("seanrf".ToCharArray()), CultureInfo.InvariantCulture);
            var p = dock + out2 * away;
            return (new Vector3(p.x, 2.2f, p.y), new Vector3(village.x - (away > 300f ? 250f : 40f), away > 2000f ? 120f : away > 300f ? 60f : 11f, village.y));
        }
        if (Mid(name)) return MidEye(name, out2);
        var walk = new HomeWalk(plan, p => plan.Height(plan.centre + p));
        var home = plan.planted?.home;
        if (home == null)
        {
            home = IslandPlan.MakeHome(plan.seed, false, true).planted.home;
        }
        home.Ready();
        (Vector3, Vector3) Bend(int k, Vector2 to, float up)
        {
            var b = walk.bends[Mathf.Clamp(k, 0, walk.bends.Count - 1)];
            return (On(b.at), new Vector3(to.x, H(to) + up, to.y));
        }
        var onward = home.walk.onward;
        var oldTree = home.oldTree ?? top;
        Vector2 Out(Vector2 way)
        {
            float d = plan.half;
            while (d > 10f && H(way * d) < 0.8f) d -= 1f;
            return way * d;
        }
        return name switch
        {
            "village-night" => (On(village - out2 * 9f, 1.6f), On(village - out2 * 9f, 1.6f) + Quaternion.Euler(-4f, Mathf.Atan2(out2.x, out2.y) * Mathf.Rad2Deg, 0f) * Vector3.forward * 100f),
            "dock-night" => (new Vector3((dock + out2 * 10f).x, 2.5f, (dock + out2 * 10f).y), new Vector3((dock + out2 * 10f).x, 2.5f, (dock + out2 * 10f).y) + Quaternion.Euler(-2f, Mathf.Atan2(-out2.x, -out2.y) * Mathf.Rad2Deg, 0f) * Vector3.forward * 100f),
            "dock" => (On(dock - out2 * 2f, 2.9f), On(top, 1f)),
            "behind" => (On(village - out2 * 42f), On(top, 2f)),
            "bend1" => Bend(0, home.gardens.tree.Value, 7f),
            "bend2" => Bend(1, village, 5f),
            "bend3" => Bend(2, plan.Grown.gap - plan.centre, 2f),
            "bend4" => Walked(walk.bends[Mathf.Min(3, walk.bends.Count - 1)].along - 3f, 14f),
            "bend5" => Bend(walk.bends.Count - 1, plan.Grown.FallsAt - plan.centre, -10f),
            "last" => Walked(walk.length - 13f, 11f),
            "top" => (On(top - walk.toVillage * 1.2f), On(village, 5f)),
            "topgap" => (On(top - walk.toVillage * 1.2f), On(Vector2.Lerp(plan.Grown.gap, plan.Grown.wreckCentre, 0.25f) - plan.centre, 1f)),
            "rest" => (On(home.walk.seat - walk.toVillage * 3.4f + new Vector2(walk.toVillage.y, -walk.toVillage.x) * 1.2f), On(home.walk.seat + walk.toVillage * 2f, 0.9f)),
            "gardens" => (On(home.gardens.beds[0].middle - home.gardens.beds[0].along * (home.gardens.beds[0].length * 0.5f + 2.5f), 1.65f), On(home.gardens.beds[0].middle, 0.4f)),
            "gardens2" => (On(home.gardens.beds[^1].middle - home.gardens.beds[^1].Across * (home.gardens.beds[^1].Deep * 0.5f + 3f), 1.65f), On(home.gardens.beds[^1].middle + home.gardens.beds[^1].Across * 6f, 1f)),
            "grove" => (On(home.groveAt + new Vector2(-9f, 6f)), On(home.groveAt + new Vector2(8f, -4f), 2.2f)),
            "wood" => (On(onward[^3]), On(oldTree, 3.4f)),
            "woodway" => (On(onward[onward.Count * 3 / 4]), On(onward[onward.Count * 3 / 4 + 3], 1.6f)),
            "onward" => (On(onward[2]), On(onward[5], 1.4f)),
            "stream" => (On(onward[^1]), On(onward[^1] + (oldTree - onward[^1]).normalized * -14f, 0.8f)),
            "lee" => Walked(walk.length * 0.82f, 9f),
            "weather" => (On(village + new Vector2(-95f, -58f)), On(village + new Vector2(-120f, -20f), 1.5f)),
            "shore" => (On(Out((village + new Vector2(-40f, -120f)).normalized) * 0.985f), On(Out((village + new Vector2(-110f, -190f)).normalized) * 0.985f, 1.5f)),
            "farside" => (On(Out(new Vector2(-0.94f, 0.34f)) * 0.98f), On(new Vector2(-300f, 0f), 6f)),
            "farsea" => (new Vector3(-1150f, 2.2f, 380f), new Vector3(-200f, 90f, 20f)),
            _ => throw new ArgumentException("no eye named " + name),
        };
    }
}
