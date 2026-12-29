// A city of lashed hulks for the ashore bench (#1794): `draw <seed> hulks <folder> --recipe <file>` lays the island of that seed, finds the city its water and sets every ship, raft and thing of it on the calm or, with BENCH_SWELL=<phase from 0 to 1>, on that moment of the swell; ships near an eye whole and with their rooms, farther ones plain. Its people and lamps are its own (HulkFolk, the ships' own lanterns). Today's city of hulks is drawn at its own island (Magoth, world 1: `draw 1 537853872`).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class HulkScene
{
    public const float WholeTo = 60f, RoomsTo = 14f, ThingsTo = 90f, LampBright = 0.95f, LampReach = 9f, LampsWithin = 60f;
    public static readonly Vector2 Centre = FreshScene.Centre;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static HulkRecipe RecipeOf(string file) => HulkRecipe.Of(File.ReadAllText(file), Path.GetFileName(file));

    public static (IslandShape shape, HulkCity city) Laid(int seed, HulkRecipe recipe)
    {
        var shape = FreshIsland.Shape(recipe.land, seed);
        return (shape, new HulkCity(shape, GroundLayers.WeatherFrom(seed), seed, recipe));
    }

    public sealed class Thing
    {
        public string kind;
        public KitRecipe recipe;
        public Vector3 corner;
        public Quaternion turn;
        public bool mirrored, ship;

        public Vector3 Middle => corner + turn * (ship ? new Vector3(recipe.frontage * 0.5f, 3f, recipe.depth * 0.5f) : Vector3.zero);

        public KitMesh Meshed(bool whole, bool rooms)
        {
            var m = whole ? new KitMesh { leavesWithin = !rooms } : new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true };
            m.Add(recipe, corner, turn, mirrored);
            return m;
        }
    }

    public static List<Thing> Things(HulkCity city, HulkSwell swell, out List<(KitRecipe recipe, Vector3 corner, float turn)> pieces)
    {
        var p = city.Plan;
        var laid = HulkWorks.Pieces(city.pack, swell);
        pieces = laid;
        var ships = new Thing[p.buildings.Count];
        Parallel.For(0, ships.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            var b = p.buildings[k];
            var stand = HulkLanding.Stand(b, swell);
            var r = HulkLandingKit.Make(b, p);
            ships[k] = new Thing { kind = b.kit, recipe = r, corner = city.World(stand.corner), turn = city.Turn * stand.turn, mirrored = b.mirrored, ship = true };
        });
        var through = city.pack.through.Select(s => (recipe: HulkThrough.Make(s.length, city.recipe.pack.street, 7), stand: HulkThrough.Stand(s, swell))).Concat(city.pack.yards.Where(y => y.kind == HulkYardKind.Green).Select(y => (recipe: HulkLandingTown.GrassShip(), stand: HulkThrough.Stand(y.Lies, swell)))).Select(s => new Thing { kind = s.recipe.type, recipe = s.recipe, corner = city.World(s.stand.at), turn = city.Turn * s.stand.turn });
        return ships.Concat(through).Concat(laid.Select(q => new Thing { kind = q.recipe.type, recipe = q.recipe, corner = city.World(q.corner), turn = city.Turn * Quaternion.Euler(0f, q.turn, 0f) })).ToList();
    }

    public static (Vector3 eye, Vector3 at) Eye(HulkCity city, string name)
    {
        var p = city.Plan;
        var pack = city.pack;
        Vector3 On(HulkWay w, float share, float up = 1.65f, float aside = 0f)
        {
            float length = HulkLanding.LengthOf(w.line), s = share * length;
            var at = HulkLanding.Along(w.line, s, out var way) + new Vector2(0f, 0f);
            at += new Vector2(way.y, -way.x) * aside;
            return new Vector3(at.x, HulkLandingWorks.Level(w, s) + up, at.y);
        }
        var streets = p.ways.Where(w => w.kind == HulkWayKind.Street).ToList();
        var lane = p.ways.Where(w => w.kind == HulkWayKind.Squeeze).OrderByDescending(w => -Mathf.Abs(w.line[0].x - 262f) + (w.line.Length > 2 ? -90f : 0f)).First();
        float side = -pack.smoke;
        (Vector3 eye, Vector3 at) = name switch
        {
            "f1" => (new Vector3(pack.berth.x + 70f, 2.4f, pack.berth.y + 285f), new Vector3(300f, 15f, 330f)),
            "f2" => (new Vector3(pack.landing.x + 1.1f, 2.75f, pack.landing.y + 3f), new Vector3(pack.landing.x - 0.5f, 6f, pack.landing.y - 34f)),
            "f3" => (new Vector3(301.9f, 7.7f, 303.4f), new Vector3(299.2f, 7.9f, 330f)),
            "f4" => (On(lane, 0.04f), On(lane, 1f, 2.3f)),
            "f5" => Sterns(city, pack.tiers[2].of.row, 0.36f),
            "f6" => (On(streets.First(w => w.line.Any(q => Mathf.Abs(q.y - 356.3f) < 0.3f)), 1f, 1.65f), new Vector3(300f, 8.6f, 343f)),
            "f7" => (new Vector3(300f + 1.5f * side, 20.6f, 317.4f), new Vector3(300f + 26f * side, 2f, 380f)),
            "f8" => (new Vector3(pack.basin.x - side * (pack.basinWide * 0.5f + 1.4f), 2.85f, pack.basin.y - 13f), new Vector3(pack.basin.x + side * 5f, 1.6f, pack.basin.y + 3f)),
            "low" => (On(p.ways.First(w => w.kind == HulkWayKind.Low), 0.12f), On(p.ways.First(w => w.kind == HulkWayKind.Low), 0.6f, 2f)),
            "through" => (On(p.Way(HulkPack.Hawser), 0.97f), On(p.Way(HulkPack.Hawser), 0.1f, 1.8f)),
            "green" => (On(pack.yards.First(y => y.kind == HulkYardKind.Green).way, 1.12f, 1.75f), On(pack.yards.First(y => y.kind == HulkYardKind.Green).way, 0.2f, 1.2f)),
            "play" => (On(pack.yards.First(y => y.kind == HulkYardKind.Play).way, 1.2f, 1.85f, 1.5f), On(pack.yards.First(y => y.kind == HulkYardKind.Play).way, 0.2f, 0.4f)),
            "gardens" => (On(pack.yards.First(y => y.kind == HulkYardKind.Gardens).way, 0.98f, 1.75f, 0.3f), On(pack.yards.First(y => y.kind == HulkYardKind.Gardens).way, 0.2f, 0.7f)),
            "shore" => (On(p.Way(HulkShoreWalk.Name), 0.98f), On(p.Way(HulkShoreWalk.Name), 0.1f, 4f)),
            "gate" => (new Vector3(pack.landing.x, 2.9f, pack.quayAt + 9f), new Vector3(pack.landing.x, 4.2f, pack.quayAt - 12f)),
            "row" => (On(p.Way(pack.tiers[2].of.row), 0.2f), On(p.Way(pack.tiers[2].of.row), 0.7f, 2.6f)),
            "fire" => (On(p.Way("the fire plank"), 0.02f), On(p.Way("the fire plank"), 1f, 3f)),
            "above" => (new Vector3(300f + 20f * side, 95f, 520f), new Vector3(300f, 0f, 330f)),
            "weather" => (new Vector3(330f, 3f, 60f), new Vector3(300f, 10f, 250f)),
            _ => Given(name),
        };
        return (city.World(eye), city.World(at));
    }

    static (Vector3, Vector3) Sterns(HulkCity city, string row, float share)
    {
        var w = city.Plan.Way(row);
        float s = share * HulkLanding.LengthOf(w.line);
        Vector2 at = HulkLanding.Along(w.line, s, out var way), to = HulkLanding.Along(w.line, s + 17f, out _);
        var lee = new Vector2(-way.y, way.x);
        at += lee * (w.half - 0.5f);
        to -= lee * 3.2f;
        return (new Vector3(at.x, HulkLandingWorks.Level(w, s) + 1.65f, at.y), new Vector3(to.x, 4.1f, to.y));
    }

    static (Vector3, Vector3) Given(string name)
    {
        var v = name.Split('>').Select(s => s.Split(':').Select(x => float.Parse(x, Inv)).ToArray()).ToArray();
        return (new Vector3(v[0][0], v[0][2], v[0][1]), new Vector3(v[1][0], v[1][2], v[1][1]));
    }

    public static HulkSwell Moment(HulkCity city) => Environment.GetEnvironmentVariable("BENCH_SWELL") is { } said ? city.Swell(float.Parse(said, Inv)) : HulkSwell.Calm;

    public static void Write(string folder, int seed, string[] asked, View view, bool plants)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        IslandPlantsSwitch.On = plants;
        MadeIslands.Use();
        var recipe = RecipeOf(view.recipe);
        var (shape, city) = Laid(seed, recipe);
        var swell = Moment(city);
        var things = Things(city, swell, out var pieces);
        Console.WriteLine($"hulks: laid in {clock.Elapsed.TotalSeconds:0.0} s; {city.pack.Homes} homes in {city.Plan.buildings.Count} ships, {things.Count - city.Plan.buildings.Count} things between them");
        var eyes = asked.Select(a => Eye(city, a)).ToList();
        for (int k = 0; k < asked.Length; k++) Console.WriteLine(string.Format(Inv, "eye {0}: {1:0.0}:{2:0.0}:{3:0.0} to {4:0.0}:{5:0.0}:{6:0.0}", asked[k], eyes[k].eye.x, eyes[k].eye.z, eyes[k].eye.y, eyes[k].at.x, eyes[k].at.z, eyes[k].at.y));
        var folk = HulkFolk.Out(city.pack, view.hour, 3);
        var amiss = HulkFolk.Amiss(city.pack, folk, pieces);
        Console.WriteLine($"people free: {folk.Count - amiss.Count} of {folk.Count}{string.Concat(amiss.Select(a => "; " + a))}");
        var weighed = new HulkWeighed(city, things, folk, view.sunWay);
        Console.WriteLine(weighed.Said(asked.Select((a, k) => (a, eyes[k].eye, eyes[k].at))));
        var (plan, island) = Raised(shape, seed);
        double made = clock.Elapsed.TotalSeconds;
        var growth = IslandGrowth.For(shape, new IslandSites(), seed, GroundLayers.WeatherFrom(seed), (MadeGround)plan.made);
        var stands = Stands.Today(island);
        var own = new Eyes(plan, growth, island, stands, view.sunWay);
        var of = new Scene.Subject { plan = plan, island = island, stands = stands, own = own, kind = recipe.kind, shape = shape, sites = new IslandSites() };
        of.eyes = a => eyes[Array.IndexOf(asked, a)];
        var stuffs = new StuffsLaid();
        var points = eyes.Select(e => e.eye).ToList();
        var meshes = new KitMesh[things.Count];
        Parallel.For(0, things.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            var t = things[k];
            float away = points.Min(e => (t.Middle - e).magnitude) - (t.ship ? 9f : 0f);
            meshes[k] = !t.ship && away > ThingsTo ? t.Meshed(false, false) : t.Meshed(away < (t.ship ? WholeTo : ThingsTo), t.ship && away < RoomsTo);
        });
        var ships = new KitMesh();
        foreach (var m in meshes)
            foreach (var k in stuffs.Taken(m).skins) ships.skins.Add(k);
        of.stands.Add(PlaceScene.Kit("Ships", ships, points, false));
        if (HulkFolkStood.Stood(city, folk, swell, points) is { } people) of.stands.Add(people);
        of.stuffs = stuffs.Write(folder, "tools/ashore-bench/build/stuffs");
        of.lamps = Lit(folder, things, view.hour, points);
        Scene.Written(folder, seed, of, asked, view, clock, made);
    }

    public static (IslandPlan plan, RaisedIsland island) Raised(IslandShape shape, int seed)
    {
        var r = shape.recipe;
        var plan = new IslandPlan { kind = IslandKind.High, seed = r.seed, centre = Centre, half = Mathf.Ceil(r.Reach / 8f) * 8f, radius = r.radius, stretch = r.stretch, turn = r.turn, rough = r.rough, peak = r.peak, birdsWheel = r.biome.birdsWheel, palms = 0f, rocks = 0 };
        plan.GridPoints(out float step);
        var ground = new MadeGround(shape, plan.half, step);
        plan.made = ground;
        IslandPlantsHanded.Fill(plan, shape, new IslandSites(), seed, ground);
        var island = new RaisedIsland(plan, seed);
        foreach (var make in RaisingStep.ByMake) make.Make(island);
        MadeWhole.Fill(island);
        return (plan, island);
    }

    static string Lit(string folder, List<Thing> things, float hour, List<Vector3> eyes)
    {
        if (hour is > 6.3f and < 17.8f) return null;
        var corners = new List<float>();
        var tris = new List<int>();
        var lamps = new List<Vector3>();
        var warm = new Color(1f, 0.62f, 0.28f).linear * LampBright;
        foreach (var t in things)
        {
            foreach (var g in t.recipe.glows)
                if (g.look == RigShapes.Lamp) lamps.Add(t.corner + t.turn * (t.mirrored ? new Vector3(t.recipe.frontage - g.at.x, g.at.y, g.at.z) : g.at));
            var m = t.Meshed(!t.ship || eyes.Min(e => (t.Middle - e).magnitude) - 9f < WholeTo, false);
            foreach (var k in m.skins.Where(k => KitMesh.Outdoors(k.look) == RigShapes.Lamp))
            {
                int from = corners.Count / 10;
                for (int i = 0; i < k.vertices.Count; i++)
                {
                    var v = k.vertices[i] + k.normals[i] * 0.012f;
                    corners.AddRange(new[] { v.x, v.y, v.z, k.normals[i].x, k.normals[i].y, k.normals[i].z, warm.r, warm.g, warm.b, 0f });
                }
                foreach (int i in k.triangles) tris.Add(from + i);
            }
        }
        Bytes.Write(Path.Combine(folder, "glows.bin"), corners);
        Bytes.Write(Path.Combine(folder, "glows-tris.bin"), tris);
        Console.WriteLine($"lamps: {lamps.Count} lit, {tris.Count / 3} triangles of panes and flames");
        return string.Format(Inv, "{{\"at\":[{0}],\"light\":[{1},{2},{3},{4}],\"reach\":{5},\"within\":{6},\"glows\":{7}}}", string.Join(",", lamps.Select(v => string.Format(Inv, "[{0},{1},{2}]", v.x, v.y, v.z))), 1f, 0.52f, 0.2f, PostFlame.LightBright, LampReach, LampsWithin, tris.Count);
    }
}
