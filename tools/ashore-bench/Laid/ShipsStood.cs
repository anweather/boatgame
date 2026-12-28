// The city of ships at her place in the game's world for the ashore bench (#1794, brief 511): `draw 1 <key> <folder> --land-first --city lived --eyes ...`. Every body as the game lays it (ShipsLaid), at the level its distance shows, with the game's own crowd on what the game says feet stand on, the farms ashore, and at night the lanterns; and what of it the game would draw from each eye and from every eighth metre of every way.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class ShipsStood
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    sealed class Part
    {
        public string name;
        public Vector3 lo, hi, middle;
        public (float to, int triangles)[] levels;

        public int At(float away)
        {
            foreach (var (to, triangles) in levels)
                if (away < to) return triangles;
            return 0;
        }
    }

    readonly CityPlan plan;
    readonly HulkCity city;
    readonly ShipsLaid ships;
    readonly CityBlocks blocks = new();
    readonly CityUnderfoot underfoot;
    readonly List<Part> parts = new();
    readonly Vector3 light;

    public string Lamps { get; }
    public string Stuffs { get; }

    public ShipsStood(string folder, Scene.Subject of, View view, string[] asked)
    {
        var shape = of.shape;
        plan = of.sites.city;
        light = view.sunWay;
        float Ground(Vector2 p) => of.plan.made.Shape(p, out _, out _, out _);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        ships = new ShipsLaid(LandFirst.By.Ships(plan), true);
        double laid = clock.Elapsed.TotalSeconds;
        city = new HulkCity(HulkRecipe.Kept(plan.ships.kind), plan.ships);
        underfoot = new CityUnderfoot(Ground);
        ships.As(blocks, underfoot);
        int farms = blocks.kits.Count;
        if (CityFarmsteads.Lays(plan))
        {
            var land = shape.hinterland ?? Hinterland.Plan(shape, new IslandSites { city = plan });
            CityFarmsteads.Lay(plan, land.places, blocks, Ground, 0f, shape.ways);
            CityHamlets.Lay(plan, land.places, blocks, Ground, 0f, shape.ways);
            CityVillages.Lay(plan, land, blocks, Ground, 0f, shape.ways);
        }
        Console.WriteLine(string.Format(Inv, "ships: {0}, {1} plots, {2} people, middle {3:0}:{4:0}; bodies worked in {5:0.0} s; {6} kits ashore; {7} signs", plan.name, plan.plots.Count, plan.people, plan.centre.x, plan.centre.y, laid, blocks.kits.Count - farms, ShipSigns.Spots(plan, ships.made).Count));
        var looks = asked.Select(a => (name: a, of: Eye(a))).ToList();
        of.eyes = a => Eye(a);
        foreach (var l in looks) Console.WriteLine(string.Format(Inv, "eye {0}: {1:0.0}:{2:0.0}:{3:0.0}", l.name, l.of.eye.x, l.of.eye.z, l.of.eye.y));
        var eyes = looks.Select(l => l.of.eye).ToList();
        var stuffs = new StuffsLaid();
        var all = new KitMesh();
        void Take(KitMesh mesh, Vector3 at, Quaternion turn)
        {
            foreach (var s in mesh.skins)
            {
                var moved = new KitMesh.Skin(s.look, s.part) { grain = s.grain };
                moved.vertices.AddRange(s.vertices.Select(v => at + turn * v));
                moved.normals.AddRange(s.normals.Select(v => turn * v));
                moved.uvs.AddRange(s.uvs);
                moved.triangles.AddRange(s.triangles);
                all.skins.Add(moved);
            }
        }
        foreach (var l in ships.bodies)
        {
            float away = eyes.Min(e => (e - l.Middle).magnitude);
            if (away < ShipsLaid.RoomsTo) Take(l.rooms, l.body.at, l.body.turn);
            if (away < l.WholeTo) Take(l.whole, l.body.at, l.body.turn);
            else if (away < l.PlainTo) Take(l.plain, l.body.at, l.body.turn);
        }
        of.stands.Add(PlaceScene.Kit("Ships", stuffs.Taken(all), eyes, false));
        var ashore = new KitMesh { plain = true, plainBones = true, leavesWithin = true };
        foreach (var k in blocks.kits.Skip(farms)) ashore.Add(k.recipe, k.corner, k.turn, k.mirrored);
        if (ashore.Triangles > 0) of.stands.Add(PlaceScene.Kit("Farms", ashore, eyes, false));
        var town = TalkTowns.From(view.seed, view.key, plan, Vector2.zero);
        TalkTowns.Land(town, shape);
        CityPeopleRooms(town);
        var crowd = new CityCrowd(new Folk(town));
        crowd.Day(3);
        var out_ = crowd.Everyone(3, view.hour).Where(f => f.Shown).ToList();
        var wet = out_.Where(f => underfoot.OnBoards(f.at) == null && shape.Height(f.at) < -0.3f).ToList();
        Console.WriteLine(string.Format(Inv, "people out at {0:0.0}: {1} of {2}, {3} of them over water with no deck under them{4}; {5}", view.hour, out_.Count, crowd.folk.people.Count, wet.Count, string.Concat(wet.Take(6).Select(f => string.Format(Inv, " ({0:0.0}, {1:0.0} {2})", f.at.x, f.at.y, f.pose))), string.Join(", ", out_.GroupBy(f => f.pose).Select(g => $"{g.Count()} {g.Key}"))));
        Console.WriteLine(CityFolkFree.Said(crowd, plan, new List<EarthRun>(), 3, view.hour));
        var carried = new List<Vector3>();
        if (CityFolkStood.Stood(crowd, 3, view.hour, eyes, underfoot.At, KitBuildings.People(plan.theme.kit), carried) is { } people) of.stands.Add(people);
        Weigh(out_.Select(f => new Vector3(f.at.x, underfoot.At(f.at), f.at.y)).ToList(), blocks.kits.Skip(farms).ToList());
        Said(looks);
        Stuffs = stuffs.Write(folder, "tools/ashore-bench/build/stuffs");
        Lamps = Lit(folder, carried, Ground, view.hour, eyes);
    }

    void CityPeopleRooms(TalkTown town)
    {
        foreach (var (building, at, front, width, depth) in blocks.floors)
        {
            var box = new TalkBox { at = at, front = front, width = width, depth = depth, what = "a room" };
            town.ground.indoors.Add(box);
            foreach (var b in town.ground.buildings)
                if ((b.at - building).sqrMagnitude < 0.25f) b.inside.Add(box);
        }
    }

    void Weigh(List<Vector3> folk, List<CityBlocks.Laid> ashore)
    {
        foreach (var l in ships.bodies)
        {
            var (lo, hi) = (Vector3.one * float.MaxValue, Vector3.one * float.MinValue);
            for (int k = 0; k < 8; k++)
            {
                var c = l.body.at + l.body.turn * new Vector3((k & 1) == 0 ? l.lo.x : l.hi.x, (k & 2) == 0 ? l.lo.y : l.hi.y, (k & 4) == 0 ? l.lo.z : l.hi.z);
                (lo, hi) = (Vector3.Min(lo, c), Vector3.Max(hi, c));
            }
            int whole = l.whole.Triangles, lit = l.lit.Triangles;
            parts.Add(new Part { name = l.Ship ? "ships" : l.body.kind.ToString().ToLowerInvariant(), lo = lo, hi = hi, middle = l.Middle, levels = new[] { (ShipsLaid.RoomsTo, whole + lit + l.rooms.Triangles), (l.WholeTo, whole + lit), (l.PlainTo, l.plain.Triangles) } });
        }
        int near = PeopleShapes.Figure(PeopleShapes.Frame.Stand, 0f, false, "counted").triangles.Sum(p => p.Value.Count) / 3, far = PeopleShapes.Far("counted far").triangles.Sum(p => p.Value.Count) / 3;
        foreach (var at in folk) parts.Add(new Part { name = "people", lo = at - new Vector3(0.3f, 0f, 0.3f), hi = at + new Vector3(0.3f, 1.8f, 0.3f), middle = at, levels = new[] { (SmallLevels.PeopleWholeTo, near), (SmallLevels.PeopleShownTo, far) } });
        foreach (var k in ashore)
        {
            var m = new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true };
            m.Add(k.recipe, k.corner, k.turn, k.mirrored);
            var w = new KitMesh { leavesApart = true };
            w.Add(k.recipe, k.corner, k.turn, k.mirrored);
            parts.Add(new Part { name = "ashore", lo = k.corner - Vector3.one * 8f, hi = k.corner + Vector3.one * 8f, middle = k.corner, levels = new[] { (StandIns.CityWhole, w.Triangles), (StandIns.CityPlain, m.Triangles) } });
        }
    }

    Dictionary<string, long> From(Vector3 eye, Vector3 ahead)
    {
        var frame = new SeenFrame(eye, ahead, Vector3.up, CityWeighed.Fov, CityWeighed.Aspect, light);
        var sum = new Dictionary<string, long> { ["objects"] = 0 };
        foreach (var p in parts)
        {
            int n = p.At((p.middle - eye).magnitude);
            if (n == 0 || !frame.Pictures(p.lo, p.hi)) continue;
            sum[p.name] = sum.GetValueOrDefault(p.name) + n;
            sum["objects"]++;
        }
        return sum;
    }

    static string Told(Dictionary<string, long> of) => string.Format(Inv, "{0:0.0} thousand in {1} objects: {2}", of.Where(p => p.Key != "objects").Sum(p => p.Value) / 1000f, of["objects"], string.Join(", ", of.Where(p => p.Key != "objects").OrderByDescending(p => p.Value).Select(p => string.Format(Inv, "{0} {1:0.0}", p.Key, p.Value / 1000f))));

    void Said(List<(string name, (Vector3 eye, Vector3 at) of)> looks)
    {
        foreach (var l in looks) Console.WriteLine($"weighed as the game draws it, {l.name}: {Told(From(l.of.eye, l.of.at - l.of.eye))}");
        var asked = city.Plan.ways.Where(w => w.kind is not (HulkWayKind.Door or HulkWayKind.Bridge)).SelectMany(w => Enumerable.Range(0, 1 + (int)(HulkLanding.LengthOf(w.line) / CityWeighed.EveryMetres)).Select(k => (w, s: k * CityWeighed.EveryMetres))).ToArray();
        var worst = new (long most, string where, Dictionary<string, long> of)[asked.Length];
        Parallel.For(0, asked.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i =>
        {
            var (w, s) = asked[i];
            var p = HulkLanding.Along(w.line, s, out _);
            var eye = city.World(new Vector3(p.x, HulkLandingWorks.Level(w, s) + CityWeighed.EyesUp, p.y));
            for (int k = 0; k < CityWeighed.Ways; k++)
            {
                var of = From(eye, Quaternion.Euler(0f, k * 360f / CityWeighed.Ways, 0f) * Vector3.forward);
                long sum = of.Where(q => q.Key != "objects").Sum(q => q.Value);
                if (sum > worst[i].most) worst[i] = (sum, $"{w.name} at {s:0} m", of);
            }
        });
        var most = worst.OrderByDescending(w => w.most).First();
        Console.WriteLine($"weighed as the game draws it, worst of {asked.Length} places: {Told(most.of)} (at {most.where})");
    }

    (Vector3 eye, Vector3 at) Eye(string name)
    {
        if (!name.StartsWith("ships")) return HulkScene.Eye(city, name);
        float away = float.Parse(name.Substring(5), Inv);
        var at = plan.quayEnd + plan.seaward * away;
        return (new Vector3(at.x, 2.6f, at.y), new Vector3(plan.centre.x, away > 800f ? 14f : 9f, plan.centre.y));
    }

    string Lit(string folder, List<Vector3> carried, Func<Vector2, float> ground, float hour, List<Vector3> eyes)
    {
        var night = CityKinds.NightOf(CityKinds.Find(plan.theme.id));
        float lit = night.LitBy(hour, PostFlame.ComesOnOver);
        if (lit <= 0f) return null;
        var corners = new List<float>();
        var tris = new List<int>();
        void Shine(IReadOnlyList<Vector3> at, IReadOnlyList<Vector3> normals, IReadOnlyList<int> triangles, Func<int, Color> colour)
        {
            int from = corners.Count / 10;
            for (int k = 0; k < at.Count; k++)
            {
                var c = colour(k) * (PostFlame.Bright * lit);
                corners.AddRange(new[] { at[k].x, at[k].y, at[k].z, normals[k].x, normals[k].y, normals[k].z, c.r, c.g, c.b, -1f });
            }
            foreach (int t in triangles) tris.Add(from + t);
        }
        foreach (var l in ships.bodies.Where(l => l.lit.triangles.Count > 0 && eyes.Min(e => (e - l.Middle).magnitude) < l.WholeTo))
            Shine(l.lit.vertices.Select(v => l.body.at + l.body.turn * v).ToList(), l.lit.normals.Select(v => l.body.turn * v).ToList(), l.lit.triangles, _ => night.look.window * (PostFlame.PaneBright / PostFlame.Bright));
        var lamps = ships.made.lamps.Select(l => l.at).Concat(carried).ToList();
        foreach (var head in lamps)
        {
            var m = new KitMesh { plainBones = true };
            m.Add(PostFlame.Shape(head), Vector3.zero, Quaternion.identity);
            foreach (var s in m.skins) Shine(s.vertices, s.normals, s.triangles, k => PostFlame.At(night.look.flame, PostFlame.Up(head, s.vertices[k])));
        }
        foreach (var head in lamps.Where(h => eyes.Min(e => (e - h).magnitude) > CityFar))
        {
            float r = eyes.Min(e => (e - head).magnitude) * FarRound;
            foreach (var e in eyes.Take(1))
            {
                Vector3 to = (e - head).normalized, side = Vector3.Cross(Vector3.up, to).normalized, up = Vector3.Cross(to, side);
                Shine(new[] { head - side * r - up * r, head + side * r - up * r, head + side * r + up * r, head - side * r + up * r }, new[] { to, to, to, to }, new[] { 0, 2, 1, 0, 3, 2 }, _ => night.look.farLamp);
            }
        }
        Bytes.Write(Path.Combine(folder, "glows.bin"), corners);
        Bytes.Write(Path.Combine(folder, "glows-tris.bin"), tris);
        Console.WriteLine($"lamps: {lamps.Count} lit, {tris.Count / 3} triangles of panes and flames");
        var c = night.look.light;
        return string.Format(Inv, "{{\"at\":[{0}],\"light\":[{1},{2},{3},{4}],\"reach\":{5},\"within\":{6},\"glows\":{7}}}", string.Join(",", lamps.Select(v => string.Format(Inv, "[{0},{1},{2}]", v.x, v.y, v.z))), c.r, c.g, c.b, PostFlame.LightBright, PostFlame.LightReach, PostFlame.LightWithin, tris.Count);
    }

    const float CityFar = 300f, FarRound = 0.0011f;
}
