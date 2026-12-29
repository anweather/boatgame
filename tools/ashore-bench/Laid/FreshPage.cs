// A fresh city packed for its page (#1792): `ashorelaid.dll fresh-page <seed> <folder> -paved-streets -chalk-houses -city-houses-whole` writes city.json (what each step found, with its reasons) and city.bin (the land before and after each step, the maps, and the city's own houses, walls, squares and people as coloured triangles), deflated.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class FreshPage
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    const float Metre = 1f, Half = 300f;

    sealed class Solid
    {
        public readonly MemoryStream to = new();
        public int corners;
    }

    static readonly MemoryStream all = new();
    static readonly StringBuilder parts = new();

    static void Part(string name, byte[] bytes, string more)
    {
        while (all.Length % 4 != 0) all.WriteByte(0);
        parts.Append(parts.Length > 0 ? "," : "").Append($"\"{name}\":{{\"from\":{all.Length},\"bytes\":{bytes.Length},{more}}}");
        all.Write(bytes);
    }

    static string N(float v) => v.ToString("0.##", Inv);

    static string P(Vector2 p) => $"[{N(p.x)},{N(p.y)}]";

    static void Heights(string name, int wide, float cell, Vector2 from, Func<Vector2, float> h)
    {
        var b = new byte[wide * wide * 2];
        for (int c = 0; c < wide * wide; c++)
        {
            short v = (short)Mathf.Clamp(Mathf.RoundToInt(h(from + new Vector2(c % wide, c / wide) * cell) * 100f), -32000, 32000);
            b[c * 2] = (byte)(v & 255);
            b[c * 2 + 1] = (byte)((v >> 8) & 255);
        }
        Part(name, b, $"\"wide\":{wide},\"cell\":{N(cell)},\"at\":{P(from)}");
    }

    static int Stuff(string look)
    {
        string l = look.ToLowerInvariant();
        if (l.Contains("flint") || l.Contains("knapped")) return 1;
        if (l.Contains("straw") || l.Contains("thatch") || l.Contains("comb")) return 2;
        if (l.Contains("chalk") || l.Contains("sarsen") || l.Contains("stone")) return 3;
        if (l.Contains("oak") || l.Contains("ash") || l.Contains("board") || l.Contains("plank") || l.Contains("wood") || l.Contains("timber")) return 4;
        if (l.Contains("pane") || l.Contains("glass") || l.Contains("window")) return 5;
        return 0;
    }

    static void Corner(Solid s, Vector3 p, Vector3 n, Color c, int stuff, Vector2 mid)
    {
        void Short(float v)
        {
            short k = (short)Mathf.Clamp(Mathf.RoundToInt(v * 100f), -32767, 32767);
            s.to.WriteByte((byte)(k & 255));
            s.to.WriteByte((byte)((k >> 8) & 255));
        }
        Short(p.x - mid.x);
        Short(p.y);
        Short(p.z - mid.y);
        Short(0f);
        foreach (float v in new[] { n.x, n.y, n.z }) s.to.WriteByte((byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 127f));
        s.to.WriteByte((byte)stuff);
        foreach (float v in new[] { c.r, c.g, c.b, 1f }) s.to.WriteByte((byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f));
        s.corners++;
    }

    static void Add(Solid s, KitMesh mesh, Vector2 mid)
    {
        foreach (var k in mesh.skins)
        {
            var colour = KitMesh.ColourOf(KitMesh.Outdoors(k.look));
            int stuff = Stuff(k.look);
            foreach (int t in k.triangles) Corner(s, k.vertices[t], k.normals[t], colour, stuff, mid);
        }
    }

    static void Written(string name, Solid s)
    {
        Part(name, s.to.ToArray(), $"\"corners\":{s.corners}");
        Console.WriteLine($"{name}: {s.corners / 3} triangles");
    }

    static KitMesh Plain() => new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true };

    static Solid Walls(List<EarthRun> runs, Func<Vector2, float> ground, Vector2 mid)
    {
        var s = new Solid();
        var chalk = new Color(0.8f, 0.79f, 0.72f);
        foreach (var r in runs)
            for (int k = 1; k < r.line.Count; k++)
            {
                Vector3 a = r.line[k - 1], b = r.line[k];
                Vector2 oa = r.outward[k - 1] * 0.5f, ob = r.outward[k] * 0.5f;
                Vector3 a1 = a + new Vector3(oa.x, 0.15f, oa.y), b1 = b + new Vector3(ob.x, 0.15f, ob.y), a0 = a1, b0 = b1, back = (r.face ? -1f : 1f) * new Vector3(oa.x, 0f, oa.y).normalized;
                a0.y = Mathf.Min(a.y, ground(new Vector2(a.x, a.z) + oa * 3f)) - 0.4f;
                b0.y = Mathf.Min(b.y, ground(new Vector2(b.x, b.z) + ob * 3f)) - 0.4f;
                foreach (var (p, n) in new[] { (a1, back), (b1, back), (a0, back), (a0, back), (b1, back), (b0, back), (a1, Vector3.up), (a - new Vector3(oa.x, -0.15f, oa.y), Vector3.up), (b1, Vector3.up), (b1, Vector3.up), (a - new Vector3(oa.x, -0.15f, oa.y), Vector3.up), (b - new Vector3(ob.x, -0.15f, ob.y), Vector3.up) }) Corner(s, p, n, chalk, 3, mid);
            }
        return s;
    }

    static string Ways(IEnumerable<FreshWay> ways, int step) => string.Join(",", ways.Select(w => $"{{\"name\":\"{w.name}\",\"why\":\"{w.why}\",\"step\":{step},\"main\":{(w.main ? 1 : 0)},\"half\":{N(w.half)},\"line\":[{string.Join(",", w.line.Points.Select(p => $"[{N(p.x)},{N(p.z)},{N(p.y)}]"))}]}}"));

    public static void Write(int seed, string folder)
    {
        Directory.CreateDirectory(folder);
        IslandPlantsSwitch.On = true;
        var recipe = FreshScene.RecipeOf(null);
        var shape = FreshIsland.Shape(recipe.land, seed);
        var land = new FreshLand(shape, GroundLayers.WeatherFrom(seed), recipe);
        var read = new LandRead(land);
        var d = new Districts(read);
        var main = new MainWays(d);
        var middle = Vector2.Lerp(d.quay, d.market, 0.8f) - d.seaward * 90f;
        middle = new Vector2(Mathf.Round(middle.x), Mathf.Round(middle.y));
        var from = middle - new Vector2(Half, Half);
        int near = (int)(Half * 2f / Metre) + 1;
        Heights("hills", land.hills.wide, FreshLand.Cell, land.hills.from, p => land.hills[p]);
        Heights("worn", land.hills.wide, FreshLand.Cell, land.hills.from, p => land.worn[p]);
        string firstWays = Ways(main.all, 4), bridges = string.Join(",", main.bridges.Select(b => $"[{P(b.from)},{P(b.to)},{N(b.y)}]"));
        var level = new Levelled(main);
        level.Again();
        var had = new HashSet<FreshWay>(level.ways);
        string rows = Ways(level.ways.Where(w => !main.all.Contains(w)), 5);
        Heights("levelled", near, Metre, from, p => level.ground.Holds(p) ? level.ground[p] : land.worn[p]);
        Written("walls5", Walls(level.runs, p => level.ground[p], middle));
        var side = new SideStreets(level);
        string lanes = Ways(level.ways.Where(w => !had.Contains(w)), 6);
        Heights("ground6", near, Metre, from, p => level.ground.Holds(p) ? level.ground[p] : land.worn[p]);
        Written("walls6", Walls(level.runs, p => level.ground[p], middle));
        var plots = new FreshPlots(side);
        var life = new FreshLife(plots, "Wether", seed);
        life.Give(shape);
        Heights("ground", near, Metre, from, life.Ground);
        var plan = life.plan;
        Func<Vector2, float> ground = p => shape.Height(p);
        var blocks = new CityBlocks();
        foreach (var p in plan.plots) blocks.Add(p, ground, 0f, plan.slip);
        var houses = new Solid();
        foreach (var k in blocks.kits)
        {
            var m = Plain();
            m.Add(k.recipe, k.corner, k.turn, k.mirrored);
            Add(houses, m, middle);
        }
        Written("houses", houses);
        int built = blocks.kits.Count;
        blocks.Market(plan, ground);
        EarthworksLaid.Lay(plan, blocks, shape.beds.runs, ground);
        StreetSteps.Lay(plan, blocks, ground);
        var walls = new Solid();
        foreach (var k in blocks.kits.Skip(built))
        {
            var m = Plain();
            m.Add(k.recipe, k.corner, k.turn, k.mirrored);
            Add(walls, m, middle);
        }
        Written("walls", walls);
        var squares = SquaresLaid.Lay(plan, blocks, ground);
        var squared = new Solid();
        foreach (var q in squares.squares)
        {
            Add(squared, q.housesPlain, middle);
            Add(squared, q.thingsPlain, middle);
        }
        Written("squares", squared);
        var furniture = new CityFurniture { squares = squares };
        furniture.Lay(plan, ground, blocks.kept, blocks.stallsHeld, blocks.Doors(), 0f);
        var stood = new Solid();
        foreach (var kv in furniture.tiles) Add(stood, kv.Value, middle);
        Written("things", stood);
        var crowd = CityFolkStood.Crowd(seed, FreshScene.Key, plan, shape, squares, blocks);
        var over = new List<Vector3> { new(plan.market.x, 0f, plan.market.y), new(plan.quay.x, 0f, plan.quay.y), new(d.great.x, 0f, d.great.y), new(d.works.x, 0f, d.works.y), new(d.inland.x, 0f, d.inland.y) };
        foreach (var (name, hour) in new[] { ("people10", 10f), ("people18", 18.3f) })
        {
            var people = new Solid();
            var stand = CityFolkStood.Stood(crowd, 3, hour, over, ground, KitBuildings.People(plan.theme.kit), new List<Vector3>());
            var s = stand.levels[0].shape;
            foreach (int t in s.tris) Corner(people, s.verts[t], s.normals[t], s.colors[t].gamma, 0, middle);
            Written(name, people);
        }
        var maps = new byte[land.hills.v.Length * 4];
        for (int c = 0; c < land.hills.v.Length; c++)
        {
            maps[c * 4] = (byte)Mathf.Clamp(Mathf.RoundToInt(read.slope.v[c] * 400f), 0, 255);
            maps[c * 4 + 1] = (byte)((read.flood.v[c] > 0.5f ? 1 : 0) + (read.ridge.v[c] > 2.2f ? 2 : 0) + (read.shelter.v[c] > 0.4f ? 4 : 0) + (read.toStream.v[c] < 0.8f ? 8 : 0));
            maps[c * 4 + 2] = (byte)(d.of[c] + 1);
            maps[c * 4 + 3] = 255;
        }
        Part("maps", maps, $"\"wide\":{land.hills.wide}");
        var o = new StringBuilder("{");
        o.Append($"\"seed\":{seed},\"middle\":{P(middle)},\"half\":{N(Half)},\"wind\":{P(land.weatherFrom)},\"quay\":{P(d.quay)},\"seaward\":{P(d.seaward)},\"quayEnd\":{P(plan.quayEnd)},\"shore\":{P(plan.quay)},\"market\":{P(d.market)},\"great\":{P(level.hallAt)},\"parts\":{{{parts}}}");
        o.Append($",\"ways\":[{firstWays},{rows},{lanes}],\"bridges\":[{bridges}]");
        o.Append(",\"streams\":[" + string.Join(",", land.streams.all.Select(s => $"[{string.Join(",", Enumerable.Range(0, s.many).Where(k => k % 2 == 0 || k == s.many - 1).Select(k => $"[{N(land.Station(s, k).x)},{N(land.Station(s, k).y)},{N(FreshLand.Bed(s, k) + s.bank[k] / (float)WaterCuts.One * 0.45f)},{N(FreshLand.Half(s, k))}]"))}]")) + "]");
        o.Append(",\"springs\":[" + string.Join(",", read.springs.Select(P)) + "]");
        o.Append(",\"districts\":[" + string.Join(",", d.all.Select(x => $"{{\"kind\":\"{x.kind}\",\"why\":\"{x.why}\",\"at\":{P(x.at)},\"paint\":[{N(x.paint.r)},{N(x.paint.g)},{N(x.paint.b)}]}}")) + "]");
        o.Append(",\"courts\":[" + string.Join(",", level.courts.Select(c => $"{{\"name\":\"{c.name}\",\"at\":{P(c.at)},\"radius\":{N(c.radius)},\"y\":{N(c.y)}}}")) + "]");
        o.Append(",\"corners\":[" + string.Join(",", side.corners.Select(c => $"{{\"at\":{P(c.at)},\"why\":\"{c.reason}\"}}").Concat(side.ends.Select(e => $"{{\"at\":{P(e.at)},\"why\":\"{e.reason}\"}}"))) + "]");
        o.Append(",\"boxes\":[" + string.Join(",", plan.plots.Select(p => $"[{N(p.Building.x)},{N(p.Building.y)},{N(p.front.x)},{N(p.front.y)},{N(p.BuildingWidth)},{N(p.BuildingDepth)}]").Concat(squares.squares.SelectMany(q => q.laid.things).Where(t => SquaresLaid.House(t.kind) && t.kind != SquareKind.Hall || t.kind is SquareKind.Fountain or SquareKind.Kiosk or SquareKind.ClothStall).Select(t => $"[{N(t.on.mid.x)},{N(t.on.mid.y)},{N(t.on.front.x)},{N(t.on.front.y)},{N(t.on.wide)},{N(t.on.deep)}]"))) + "]");
        o.Append($",\"said\":[\"\",\"The hills as they were made, then 25,000 years of water. No city in mind.\",\"What the land offers: {read.springs.Count} springs, {land.streams.all.Count} streams, ships' water {read.harbour.deepOff:0} m off the shore.\",\"Where each part belongs, and why.\",\"The easiest ways between them for feet and carts.\",\"People level the ground where it is worth it: {level.cut:#,0} cubic metres dug, {level.filled:#,0} raised.\",\"Side streets and lanes, a reason at every corner.\",\"{plots.Houses} homes and {plots.all.Count - plots.Houses} other buildings, each at its street's height.\",\"Work and life: {plan.people} people.\"]}}");
        File.WriteAllText(Path.Combine(folder, "city.json"), o.ToString());
        using var file = File.Create(Path.Combine(folder, "city.bin"));
        using var packed = new System.IO.Compression.DeflateStream(file, System.IO.Compression.CompressionLevel.SmallestSize);
        packed.Write(all.ToArray());
        Console.WriteLine($"{all.Length / 1048576f:0.0} MB");
    }
}
