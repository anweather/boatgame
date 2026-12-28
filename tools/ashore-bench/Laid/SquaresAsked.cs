// A great city's squares written down as plain numbers for the plan drawings (#1790): `ashorelaid.dll squares <seed> <key> <file.json>` lays the city's buildings and says each square's round, the streets that come into it, the houses and doors near it and how the ground lies.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class SquaresAsked
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static string V(Vector2 v) => string.Format(Inv, "[{0:0.00},{1:0.00}]", v.x, v.y);

    static string S(string s) => s == null ? "null" : "\"" + s.Replace("\"", "'") + "\"";

    public static void Pieces(string city)
    {
        var make = KitBuildings.City(city).squares.make;
        foreach (string kind in SquareKind.All)
            for (int seed = 1; seed <= 6; seed++)
            {
                var size = kind == SquareKind.Row ? new Vector2(5.3f, seed % 3 == 0 ? 4.6f : 7.4f) : kind == SquareKind.Arch ? new Vector2(5f, 1.1f) : kind == SquareKind.Pipe ? new Vector2(0.42f, 1.6f) : kind == SquareKind.GardenWall ? new Vector2(2.6f, 0.42f) : kind == SquareKind.BackYard ? new Vector2(5.3f, 4.4f) : SquareSizes.Of(kind);
                string word = kind == SquareKind.Kiosk ? SquareLaying.KioskTrades[seed % 3] : kind == SquareKind.Row ? "walk" : SquareLaying.Trades[seed % 8];
                var piece = make(new SquareThing(kind, new SquareOblong(Vector2.zero, Vector2.up, size.x, size.y), seed * 71, word, seed == 6));
                if (piece == null) continue;
                KitMesh whole = KitMesh.Made(), plain = new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true };
                whole.Add(piece.recipe, Vector3.zero, Quaternion.identity);
                plain.Add(piece.recipe, Vector3.zero, Quaternion.identity);
                var odd = whole.skins.Where(k => k.vertices.Any(v => float.IsNaN(v.x + v.y + v.z)) || k.normals.Any(v => float.IsNaN(v.x + v.y + v.z))).Select(k => k.look).ToList();
                if (seed == 1 || odd.Count > 0) Console.WriteLine($"{kind} {seed} {word}: {whole.Triangles} triangles whole, {plain.Triangles} plain, {whole.skins.Count} looks{(odd.Count > 0 ? "; NOT A NUMBER in " + string.Join(" ", odd) : "")}");
            }
    }

    public static void Said(int seed, int key, string file)
    {
        var source = MadeIslands.Use();
        source.Only = key;
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == key);
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        var shape = (MadeGround)into[0].made;
        var plan = source.SitesOf(seed, key).city;
        Func<Vector2, float> ground = p => Mathf.Max(shape.Shape(p, out _, out _, out _), shape.shape.banks.Masonry(p));
        var blocks = new CityBlocks();
        foreach (var p in plan.plots) blocks.Add(p, ground, 0f, plan.slip);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var lived = SquaresLaid.Lay(plan, blocks, ground);
        Console.WriteLine($"{lived.Said()}; laid in {clock.Elapsed.TotalSeconds:0.00} s");
        var feet = lived.squares.Select(q => (q, feet: new SquareFeet(q.laid, q.placed.SelectMany(p => SquareFeet.Boxes(p.thing, p.piece))))).ToList();
        Console.WriteLine($"feet: {feet.Sum(x => x.feet.asked)} ways asked, {feet.Sum(x => x.feet.blocked.Count)} blocked, {feet.Sum(x => x.feet.already.Count)} shut already by a building of the plan");
        var great = lived.squares.FirstOrDefault(q => q.laid.site.use == SquareUse.Market);
        if (great != null)
        {
            var before = new CityFurniture();
            before.Lay(plan, ground, blocks.kept, blocks.stallsHeld, blocks.Doors());
            var own = before.placed.Where(p => p.piece != null && (p.at - great.laid.site.at).magnitude < great.laid.site.radius + SquaresKnown.Beyond).ToList();
            var all = KitMesh.Made();
            foreach (var p in own) all.Add(KitBuildings.Furniture(KitBuildings.City(CityThemes.KitOf(plan.theme).id).id, p.piece, 1), new Vector3(p.at.x, 0f, p.at.y), Quaternion.identity);
            var tiles = before.tiles.Where(t => (new Vector2(CityFurniture.MiddleOf(t.Key.tile).x, CityFurniture.MiddleOf(t.Key.tile).z) - great.laid.site.at).magnitude < great.laid.site.radius + CityFurniture.Tile * 0.5f).ToList();
            Console.WriteLine($"the market before: {own.Count} things of its plan, {all.Triangles} triangles; its {tiles.Count} tiles of furniture, {tiles.Sum(t => 1 + t.Value.skins.Count(k => k.Painted))} draws");
        }
        if (great != null) Console.WriteLine($"the market: whole {great.things.Triangles} triangles of things in {1 + great.things.skins.Count(k => !KitEven.Is(k))} draws and {great.houses.Triangles} of houses in {1 + great.houses.skins.Count(k => !KitEven.Is(k))}; plain {great.thingsPlain.Triangles} and {great.housesPlain.Triangles}, a draw each; water {(great.water.still.tris.Count + great.water.falling.tris.Count) / 3} in 2");
        foreach (var (q, walked) in feet.Where(x => x.feet.blocked.Count > 0)) Console.WriteLine($"  blocked in {q.laid.site.name}: {string.Join("; ", walked.blocked)}");
        clock.Restart();
        var crowd = CityFolkStood.Crowd(seed, key, plan, shape.shape, lived, blocks);
        foreach (float hour in new[] { 10f, 12.2f, 13f, 18.8f }) Console.WriteLine(CityFolkStood.Counted(crowd, lived, 3, hour));
        var days = crowd.folk.people.Select(x => crowd.folk.Day(x, 3)).ToList();
        Console.WriteLine($"{crowd.folk.people.Count} people, {crowd.town.ground.calls.Count} calls, {crowd.folk.Answered} answered, thrift {string.Join(" ", days.GroupBy(x => x.thrift).OrderBy(g => g.Key).Select(g => g.Key + ":" + g.Count()))}; ages {string.Join(" ", days.GroupBy(x => x.who.age).Select(g => g.Key + ":" + g.Count()))}; to market {days.Count(x => x.parts.Any(q => q.doing == Doing.Market))}, to the well {days.Count(x => x.parts.Any(q => q.doing == Doing.Errand))}, works at the market {crowd.folk.people.Count(x => x.work?.kind == TalkSpotKind.Market)}, shoppers {crowd.folk.people.Count(x => DayPlanner.IsShopper(crowd.folk, x))}; from the market {string.Join(" ", crowd.folk.people.Where(x => x.home != null).GroupBy(x => Mathf.RoundToInt((x.home.at - plan.market).magnitude / 100f)).OrderBy(g => g.Key).Select(g => g.Key + "00:" + g.Count()))}");
        Console.WriteLine($"people made in {clock.Elapsed.TotalSeconds:0.0} s");
        var squares = new List<(string name, string kind, string use, Vector2 at, float r, CityArea a)>();
        foreach (var a in plan.areas)
            if (a.kind == "market" || CityPlaces.IsPlace(a)) squares.Add((a.name ?? "the market", a.kind, a.use, a.at, a.radius > 0f ? a.radius : plan.marketRadius, a));
        var said = new List<string>();
        foreach (var q in squares)
        {
            float far = q.r + 40f;
            var streets = plan.streets.Where(s => s.way.Nearest(q.at, out _) < far).Select(s => $"{{\"name\":{S(s.name)},\"rank\":\"{s.rank}\",\"main\":{(s.main ? 1 : 0)},\"half\":{s.way.halfWidth.ToString(Inv)},\"pts\":[{string.Join(",", s.way.points.Select(p => string.Format(Inv, "[{0:0.0},{1:0.0},{2:0.0}]", p.x, p.y, p.z)))}]}}");
            var plots = plan.plots.Where(p => (p.at - q.at).magnitude < far + 10f).Select(p => $"{{\"type\":{S(p.type.name)},\"role\":\"{p.type.role}\",\"at\":{V(p.Building)},\"front\":{V(p.front.normalized)},\"w\":{p.BuildingWidth.ToString(Inv)},\"d\":{p.BuildingDepth.ToString(Inv)}}}");
            var doors = blocks.Doors().Where(d => (d.door - q.at).magnitude < far).Select(d => $"[{V(d.door)},{V(d.front)}]");
            var things = plan.furniture.Where(f => (f.at - q.at).magnitude < far).Select(f => $"[{S(f.kind)},{V(f.at)}]");
            var rise = new List<string>();
            for (float z = -far; z <= far; z += 4f)
                for (float x = -far; x <= far; x += 4f) rise.Add(string.Format(Inv, "{0:0.0}", ground(q.at + new Vector2(x, z))));
            var laid = lived.squares.Find(l => l.laid.site.at == q.at)?.laid;
            var put = laid == null ? "" : string.Join(",", laid.things.Select(t => $"{{\"kind\":{S(t.kind)},\"word\":{S(t.word)},\"at\":{V(t.on.mid)},\"front\":{V(t.on.front)},\"w\":{t.on.wide.ToString(Inv)},\"d\":{t.on.deep.ToString(Inv)}}}"));
            var paths = laid == null ? "" : string.Join(",", laid.streams.Select(x => $"[{V(x.from)},{V(x.to)},{x.half.ToString(Inv)}]"));
            if (laid != null) Console.WriteLine($"  {laid.site.use} of {laid.site.trade}, {laid.site.mouths.Count} ways in: {string.Join(", ", laid.things.GroupBy(t => t.kind).Select(g => g.Count() + " " + g.Key))}");
            Console.WriteLine("  from its middle, in metres: " + string.Join(", ", laid.things.Where(t => t.kind is SquareKind.ClothStall or SquareKind.HandCart or SquareKind.Kiosk or SquareKind.WallBench or SquareKind.Table).GroupBy(t => t.kind).Select(g => g.Key + " " + string.Join(" ", g.Select(t => t.on.Off(laid.site.at)).OrderBy(d => d).Take(3).Select(d => d.ToString("0.0", CultureInfo.InvariantCulture))))));
            string reach = q.a.shelf == null ? "null" : $"[{string.Join(",", q.a.shelf.reach.Select(r => r.ToString("0.0", Inv)))}]";
            said.Add($"{{\"name\":{S(q.name)},\"kind\":{S(q.kind)},\"use\":{S(q.use)},\"at\":{V(q.at)},\"r\":{q.r.ToString(Inv)},\"lived\":{S(laid?.site.use)},\"put\":[{put}],\"paths\":[{paths}],\"top\":{ground(q.at).ToString("0.0", Inv)},\"reach\":{reach},\"streets\":[{string.Join(",", streets)}],\"plots\":[{string.Join(",", plots)}],\"doors\":[{string.Join(",", doors)}],\"things\":[{string.Join(",", things)}],\"rise\":[{string.Join(",", rise)}]}}");
            Console.WriteLine(string.Format(Inv, "{0} ({1} {2}) at {3:0},{4:0}, {5:0.0} m, {6:0.0} up, {7} streets, {8} plots", q.name, q.kind, q.use, q.at.x, q.at.y, q.r, ground(q.at), plan.streets.Count(s => s.way.Nearest(q.at, out _) < q.r + 2f), plan.plots.Count(p => (p.at - q.at).magnitude < q.r + 14f)));
        }
        Console.WriteLine($"great {plan.great?.type.name} {plan.great?.at}, quay {plan.quay}, market {plan.market} {plan.marketRadius}, wind {plan.wind}, wall gates {plan.wall?.gates.Count}, people {plan.people}, houses {plan.Houses}");
        File.WriteAllText(file, $"{{\"name\":{S(plan.name)},\"quay\":{V(plan.quay)},\"seaward\":{V(plan.seaward)},\"great\":{(plan.great != null ? V(plan.great.at) : "null")},\"squares\":[{string.Join(",\n", said)}]}}");
    }
}
