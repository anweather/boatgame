// The views the PC times, counted without it (brief 683): `ashorelaid.dll eight home|valley|castle [switches]` says for each of the place's views every thing the game hands the graphics card, in the picture and in the sun's four squares; `eight far` the far shapes of the islands in sight from the same eyes, by island, with how many of their triangles are under two dots and how many dots they put on the screen.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using UnityEngine;

public sealed partial class Where
{
    static readonly (string name, Vector3 eye, Vector3 at, float hour)[] AtHome =
    {
        ("home, to the dock", new(861.9f, 2.9f, 129.5f), new(813f, 5f, 118f), 10.5f),
        ("home, back", new(861.9f, 2.9f, 129.5f), new(911f, 3f, 141f), 10.5f),
        ("home, evening", new(861.9f, 2.9f, 129.5f), new(813f, 5f, 118f), 21f),
    };

    static readonly (string name, Vector2 at, Vector2 toward, float hour)[] InTheValley =
    {
        ("valley, the mouth", ValleyRiver.Mouth, ValleyRiver.Lake, 10f),
        ("valley, the lake", ValleyRiver.Lake, ValleyRiver.End, 10f),
        ("valley, the falls", new Vector2(106f, 168f), ValleyRiver.End, 10f),
    };

    static readonly (string name, Vector3 eye, Vector3 at, float hour)[] InTheTown =
    {
        ("castle, the market", new(192f, 35.2f, 6f), new(93.6f, 40.4f, 23.3f), 12f),
        ("castle, the hall", new(-352.7f, 89.1f, 19.5f), new(-267.7f, 75.2f, -31.3f), 12f),
        ("castle, the bay", new(700f, 3f, 118f), new(602f, 11f, 99.8f), 12f),
    };

    public static int Eight(string[] args)
    {
        switch (args[1])
        {
            case "home": Home(); break;
            case "valley": Valley(); break;
            case "castle": Castle(); break;
            default: Afar(args.Contains("--sizes")); break;
        }
        return 0;
    }

    static void One((string name, Vector3 eye, Vector3 at, float hour) v, Where where, IEnumerable<Batch> besides)
    {
        float latitude = Warmth.Latitude(where.plan.centre.y);
        where.night = v.hour > 18.5f;
        where.toSun = where.night ? Sky.SunDirection(v.hour - 12f, latitude + 9f) : Sky.SunDirection(v.hour, latitude);
        var view = new Counted(v.eye, v.at, 60f, where.toSun);
        var all = where.At(v.eye, view);
        all.AddRange(besides);
        Console.WriteLine($"\n## {v.name}: eye {v.eye}, hour {v.hour}");
        Table(view.Of(all));
    }

    static void Home()
    {
        var where = new Where(1);
        foreach (var v in AtHome) One(v, where, Array.Empty<Batch>());
    }

    static void Valley()
    {
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Folder;
        PlaceScene.River = PlaceScene.Worn = true;
        PlaceScene.Rock = ValleyRockSwitch.In(Environment.GetCommandLineArgs());
        IslandPlantsSwitch.On = true;
        var plan = PlaceScene.Valley(1);
        var island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        MadeWhole.Fill(island);
        Stands.Sheet = CutLeaves.On ? IslandLeaves.Of("downs") : null;
        var where = new Where(plan, island, Stands.Today(island).Where(s => s.name != "Weed").ToList());
        Vector3 On(Vector2 p) => new(p.x, Mathf.Max(BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, p), 0f) + 1.7f, p.y);
        Console.WriteLine($"the valley isle lies at {plan.centre.x:0.0} {plan.centre.y:0.0}");
        foreach (var v in InTheValley) One((v.name, On(v.at), On(v.toward), v.hour), where, Array.Empty<Batch>());
    }

    static void Castle()
    {
        var island = CastleAround.Raised(1, out var castle);
        Stands.Sheet = IslandLeaves.Of(CastleIsleLand.BiomeId);
        var where = new Where(island.plan, island, Stands.Today(island));
        var town = new CastleTown(castle);
        new CastlePaving(castle, town.mason).Lay();
        var pieces = new CastlePieces(town.Faces, castle, true);
        foreach (var v in InTheTown) One(v, where, Town(pieces, castle, v.eye));
    }

    static IEnumerable<Batch> Town(CastlePieces pieces, CastlePlan plan, Vector3 eye)
    {
        foreach (var s in pieces.squares)
            foreach (int level in CastlePieces.Shown(s.Away(eye)))
            {
                var shade = new List<CastlePieces.Skin>();
                foreach (var skin in pieces.Cut(s, level))
                {
                    if (skin.tris.Count == 0) continue;
                    yield return Batch.Of("the castle town", skin.at, skin.tris, false);
                    if (level is not (CastlePieces.Hand or CastlePieces.Sky)) shade.Add(skin);
                }
                if (shade.Count == 0) continue;
                var one = CastlePieces.Together(shade);
                var thrown = Batch.Of("the castle town's shade", one.at, one.tris, true);
                thrown.shadowOnly = true;
                yield return thrown;
            }
        foreach (var w in pieces.within)
            if (plan.rooms[w.room - 1].Seen(eye))
                foreach (var part in pieces.CutRoom(w).Take(CastlePieces.ByCandle))
                    foreach (var skin in part)
                        if (skin.tris.Count > 0) yield return Batch.Of("the castle's rooms", skin.at, skin.tris, false);
    }

    static void Afar(bool sizes)
    {
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Folder;
        PlanFacesFilled.Fill();
        IslandPlan.SeenFromAfar = Reach.LooksTo;
        IslandWorld.Use(new IslandWorld());
        var world = IslandWorld.Current;
        PlaceScene.River = PlaceScene.Worn = true;
        PlaceScene.Rock = ValleyRockSwitch.In(Environment.GetCommandLineArgs());
        ValleyIsleDress.HandIn(world, "unity/Assets/StreamingAssets/ValleyIsle", true, true, PlaceScene.Rock);
        MadeIslands.Use(true);
        Vector2 home = world.Home(1).centre, valley = world.Valley(1).centre, castle = CastleCentre;
        var eyes = AtHome.Take(2).Select(v => (v.name, v.eye, v.at, over: home)).Concat(InTheValley.Select(v => (v.name, new Vector3(v.at.x, 6f, v.at.y), new Vector3(v.toward.x, 6f, v.toward.y), valley))).Concat(InTheTown.Select(v => (v.name, v.eye, v.at, castle))).ToList();
        var weighed = new HashSet<long>();
        foreach (var (name, eye, at, over) in eyes)
        {
            var here = over + new Vector2(eye.x, eye.z);
            (world.FocusSeed, world.Focus) = (1, here);
            List<IslandSeen> near = new(), wanted = new();
            int changes = -1, still = 0;
            for (int k = 0; k < 40 && still < 4; k++)
            {
                Reach.Wanted(1, here, eye.y, near, wanted);
                Thread.Sleep(250);
                still = IslandsSeen.Changes == changes ? still + 1 : 0;
                changes = IslandsSeen.Changes;
            }
            var shape = WorldShapes.Now;
            var all = new List<Batch>();
            foreach (var p in wanted)
            {
                if (Reach.ShownNear(p, Reach.Away(p.centre, here, eye.y))) continue;
                var s = FarCoarse.With(IslandFar.For(p, 1)).Packed();
                var part = s.parts?[FarCoarse.At(s.parts, (p.centre - here).magnitude - p.half, Mathf.Tan(30f * Mathf.Deg2Rad) / 720f, 0)] ?? new FarCoarse.Part { count = s.tris.Length };
                if ((p.centre - here).magnitude - p.half > Reach.SeenTo(p, new Air(), eye.y, s.highest)) continue;
                var off = p.centre - over;
                var corners = Array.ConvertAll(s.verts, v =>
                {
                    float x = v.x + off.x, z = v.z + off.y;
                    return new Vector3(x, v.y - shape.Drop(new Vector2(x - eye.x, z - eye.z).magnitude, eye.y), z);
                });
                var (lo, hi) = (corners.Aggregate(Vector3.Min), corners.Aggregate(Vector3.Max));
                all.Add(new Batch { part = $"{(p.Tall ? "the forest island" : p.Grown ? "home" : "an island")} {(p.centre - here).magnitude / 1000f:0.0} km off, detail {p.FarDetail}", corners = corners, tris = s.tris.AsSpan(part.first, part.count).ToArray(), lo = lo, hi = hi });
            }
            var view = new Counted(eye, at, 60f, Vector3.up);
            Console.WriteLine($"\n## {name}: {all.Count} far shapes in sight all round, {all.Sum(b => b.Triangles) / 1000f:0.0} thousand triangles");
            if (sizes)
                foreach (var p in wanted.Where(p => weighed.Add(FarKeys.Of(p.centre))))
                {
                    var s = IslandFar.For(p, 1);
                    var clock = System.Diagnostics.Stopwatch.StartNew();
                    var c = FarCoarse.With(s);
                    if (c.parts == null) continue;
                    string away = $"{(p.centre - here).magnitude / 1000f:0.0}";
                    Console.WriteLine($"  an island {away} km off, half {p.half:0} m: {string.Join(", ", c.parts.Select(x => $"{x.count / 3} at {x.cell} m"))}; {Kept(s) / 1e6:0.0} MB whole, {Kept(c) / 1e6:0.0} with the coarser; {clock.Elapsed.TotalMilliseconds:0} ms");
                    if (Environment.GetEnvironmentVariable("FAR_SHAPES_TO") is not { } folder || s.tris.Length < 90000) continue;
                    foreach (var part in c.parts)
                    {
                        string into = System.IO.Path.Combine(folder, away, part.cell.ToString(CultureInfo.InvariantCulture));
                        System.IO.Directory.CreateDirectory(into);
                        FarScene.Put(into, new ForestFar.Shape { verts = c.verts, normals = c.normals, colors = c.colors, lets = c.lets, highest = c.highest, tris = c.tris.AsSpan(part.first, part.count).ToArray() }.Packed(), 0.0);
                    }
                }
            foreach (var b in all.OrderByDescending(b => b.Triangles).Take(8)) Console.WriteLine($"  {b.part}: {b.Triangles}, {b.corners.Count} corners");
            Table(view.Of(all));
        }
    }

    static double Kept(ForestFar.Shape shape)
    {
        var s = shape.Packed();
        return s.verts.Length * (s.lets == null ? 40.0 : 48.0) + s.tris.Length * 4.0;
    }

    static Vector2 CastleCentre
    {
        get
        {
            var town = new CastleHanded(IslandWorld.Current, () => new CastlePlan(CastleRecipe.Kept("castle")));
            town.HandIn();
            return town.Of(1).centre;
        }
    }
}
