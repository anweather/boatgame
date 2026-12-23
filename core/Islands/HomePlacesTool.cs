// The five places on the grown home island pictured (#1555): home-places <folder> [seed] draws places.png (a row a place: from 3 m off it, from 30 m, its plain level and its block, the ground, its trodden earth and the forest round it as the plan lays them), hillshade.png (the five and the quickest way on foot to each from the dock), ridge-dock.png, ridge-stream-mouth.png and ridge-west.png (the ridge from the dock's head and from the sea with the forest on it, each place where it shows ringed under), and prints each place's ground, its walk, its triangles and how many pixels of it show in each view.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class HomePlacesTool
{
    public const int Wide = 600, High = 420, Gap = 8, RidgeWide = 1600, RidgeHigh = 520;
    const float Eye = HomePlaces.EyeHigh, LandSpeed = 3.2f, SeaOff = 350f;

    static readonly (float r, float g, float b)[] Marks = { (1f, 0.15f, 0.1f), (1f, 0.6f, 0.1f), (0.2f, 0.9f, 1f), (1f, 0.2f, 0.9f), (1f, 1f, 0.3f) };

    sealed class Island
    {
        public IslandPlan plan;
        public float[] heights;
        public int n;
        public float step;
        public List<ForestTrees.Tree> trees;
        public List<HomePlaceBuilt> built;

        public float Drawn(Vector2 xz) => BeachPlants.GroundAt(heights, n, step, plan.half, xz - plan.centre);

        public Vector3 On(Vector2 xz, float up = 0f) => new(xz.x, Drawn(xz) + up, xz.y);
    }

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "home-places";
        int seed = args.Length > 2 ? int.Parse(args[2]) : 1;
        Directory.CreateDirectory(folder);
        var timer = System.Diagnostics.Stopwatch.StartNew();
        var island = new Island { plan = IslandPlan.MakeGrownHome(seed) };
        double without = timer.Elapsed.TotalSeconds;
        timer.Restart();
        island.plan = IslandPlan.MakeGrownHome(seed, true);
        Console.WriteLine($"the plan {without:0.00} s without the places, {timer.Elapsed.TotalSeconds:0.00} s with them found");
        var plan = island.plan;
        island.heights = BeachPlants.Heights(plan, out island.n, out island.step);
        island.trees = GrownForest.Place(plan, island.heights, island.n, island.step);
        island.built = HomePlaces.Kinds.Select(k => HomePlaceRecipes.Of(plan, k, island.Drawn)).ToList();
        WalkerReach walk = null;
        Parallel.Invoke(
            () => walk = WalkerReach.Quickest(l => plan.Height(plan.centre + l), plan.half, plan.dockFrom - plan.centre, LandSpeed),
            () => Sheet(island).Save(Path.Combine(folder, "places.png")),
            () => Ridge(island, folder, "ridge-dock", plan.DockHead, 1.1f + Eye, plan.Grown.HighestAt),
            () => Ridge(island, folder, "ridge-stream-mouth", plan.Grown.falls.mouth + plan.Grown.falls.outward * SeaOff, 2.7f, plan.Places[HomePlaceKind.GreatOldTree].World(plan)),
            () => Ridge(island, folder, "ridge-west", plan.Places[HomePlaceKind.OldCamp].World(plan) + plan.Grown.along * SeaOff * 2f, 2.7f, plan.Places[HomePlaceKind.OldCamp].World(plan)));
        Hillshade(island, walk).Save(Path.Combine(folder, "hillshade.png"));
        var old = plan.Places[HomePlaceKind.GreatOldTree];
        Console.WriteLine($"its crown stands {HomePlaces.CrownOverTheForest(plan.Grown, old.World(plan), plan.Grown.falls.mouth + plan.Grown.falls.outward * SeaOff):0.0} m over the forest's line from {SeaOff} m off the stream's mouth");
        float crown = island.built[(int)HomePlaceKind.GreatOldTree].level + GreatTreeShape.High;
        foreach (float reach in new[] { 30f, 60f, 100f })
        {
            var tops = island.trees.Where(t => !ForestTrees.Low(t.kind) && (t.Local - old.local).magnitude < reach).Select(t => t.foot.y + t.height).OrderBy(y => y).ToList();
            Console.WriteLine($"the great old tree's top {crown:0.0} m; {tops.Count} trees within {reach:0} m, the highest top {tops[^1]:0.0}, half under {tops[tops.Count / 2]:0.0}, {tops.Count(y => y > crown)} over it");
        }
        foreach (var b in island.built)
        {
            var p = b.place;
            var at = p.World(plan);
            var way = walk.WayTo(p.local).ConvertAll(q => q + plan.centre);
            string cost = b.IsTree ? $"{b.treeWhole.Tris} / {b.treePlain.Tris} / {b.treeBlock.Tris}" : $"{KitMesh.Of(b.whole).Triangles} / {Plain(b).Triangles} / {Block(b).Triangles}";
            Console.WriteLine($"{p.kind}: at {at}, {plan.Height(at):0.0} m up, {plan.Grown.Zone(at)}, steepest {HomePlaces.SteepestWithin(plan.Height, at, p.reach):0.00}, {plan.Grown.StreamDistance(at):0} m off a stream, {(at - plan.village).magnitude:0} m from the village, walk {Footing.Seconds(plan, way, LandSpeed) / 60f:0.0} min; triangles whole, plain, block {cost}");
        }
        return 0;
    }

    static KitMesh Plain(HomePlaceBuilt b)
    {
        var m = new KitMesh { plain = true };
        m.Add(b.plain, Vector3.zero, Quaternion.identity);
        return m;
    }

    static KitMesh Block(HomePlaceBuilt b)
    {
        var m = new KitMesh();
        m.AddBlock(b.whole, Vector3.zero, Quaternion.identity);
        return m;
    }

    static Color GroundColour(Island island, Vector2 xz)
    {
        var z = island.plan.Grown.Zone(xz);
        var t = HomeIslandTool.Tints[z];
        var c = new Color(t.r, t.g, t.b);
        float h = island.plan.Height(xz);
        if (h < 0f) return new Color(0.2f, 0.42f, 0.55f);
        return Color.Lerp(new Color(0.42f, 0.34f, 0.25f), c * 0.85f, island.plan.Places.Grown(xz - island.plan.centre, GrassPlan.PathFade));
    }

    static void Lay(KitRaster k, Island island, HomePlaceBuilt b, int level, int id)
    {
        var plan = island.plan;
        if (b.IsTree)
        {
            var shape = level == 0 ? b.treeWhole : level == 1 ? b.treePlain : b.treeBlock;
            var at = b.place.World(plan);
            k.Draw(shape, new Vector3(at.x, b.level, at.y), b.Turn, Vector3.one, id);
            return;
        }
        var mesh = new KitMesh { plain = level == 1 };
        if (level == 2) mesh.AddBlock(b.whole, b.Corner(plan), b.Turn);
        else mesh.Add(level == 0 ? b.whole : b.plain, b.Corner(plan), b.Turn);
        k.Draw(mesh, KitMesh.ColourOf, id);
        if (b.waterRound > 0f && level == 0)
            for (int i = 0; i < 12; i++)
            {
                Vector3 Rim(int j) => b.InTheWorld(plan, b.waterAt + Quaternion.Euler(0f, j * 30f, 0f) * Vector3.forward * b.waterRound);
                k.Quad(b.InTheWorld(plan, b.waterAt), Rim(i), Rim(i + 1), Rim(i + 1), new Color(0.3f, 0.55f, 0.62f), id);
            }
    }

    static void Terrain(KitRaster k, Island island, Vector2 middle, float reach, float step)
    {
        int cells = Mathf.CeilToInt(reach * 2f / step);
        for (int j = 0; j < cells; j++)
            for (int i = 0; i < cells; i++)
            {
                var a = middle + new Vector2(-reach + i * step, -reach + j * step);
                var c = GroundColour(island, a + Vector2.one * (step * 0.5f));
                k.Quad(island.On(a), island.On(a + new Vector2(0f, step)), island.On(a + new Vector2(step, step)), island.On(a + new Vector2(step, 0f)), c, 1);
            }
    }

    static void Trees(KitRaster k, Island island, Vector2 middle, float reach, bool whole)
    {
        var shapes = new Dictionary<ForestTrees.Kind, ForestShapes.Shape>();
        foreach (var t in island.trees)
        {
            var xz = island.plan.centre + t.Local;
            if ((xz - middle).magnitude > reach || !whole && ForestTrees.Low(t.kind)) continue;
            if (!shapes.TryGetValue(t.kind, out var shape)) shapes[t.kind] = shape = ForestShapes.Of(t.kind, whole);
            ForestShapes.Stand(t, island.plan.centre, out var at, out var turn, out var size);
            k.Draw(shape, at, turn, size, 2);
        }
    }

    static Vector3 From(Island island, HomePlaceBuilt b, float away)
    {
        float aside = b.place.kind switch { HomePlaceKind.NotchedStone => 180f, HomePlaceKind.LookoutCairn => 150f, HomePlaceKind.OldCamp => 25f, HomePlaceKind.GreatOldTree => 12f, _ => 32f };
        var at = b.place.World(island.plan);
        var best = island.On(at, Eye);
        float clearest = float.MinValue;
        for (int k = 0; k < 12; k++)
        {
            var way = Quaternion.Euler(0f, b.place.turn + aside + (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 30f, 0f) * Vector3.forward;
            var eye = island.On(at + new Vector2(way.x, way.z) * away, Eye);
            var top = island.On(at, 1f);
            float clear = 0f;
            for (float t = 0.05f; t < 0.95f; t += 0.05f)
            {
                var p = Vector3.Lerp(eye, top, t);
                clear = Mathf.Min(clear, p.y - 0.3f - island.Drawn(new Vector2(p.x, p.z)));
            }
            if (clear <= clearest) continue;
            clearest = clear;
            best = eye;
        }
        return best;
    }

    static Picture Sheet(Island island)
    {
        var sheet = new Picture(Wide * 4 + Gap * 5, (High + Gap) * island.built.Count + Gap);
        Parallel.For(0, island.built.Count * 4, q =>
        {
            var b = island.built[q / 4];
            int column = q % 4;
            var at = b.place.World(island.plan);
            float middle = b.IsTree ? column == 0 ? 3.2f : 9f : 0.7f;
            float away = column == 0 ? b.IsTree ? b.place.reach + 3f : 4.2f : column == 1 ? 30f : b.IsTree ? 42f : 7f;
            var k = new KitRaster(Wide, High) { lined = column != 1 && !b.IsTree };
            var eye = From(island, b, away);
            k.Look(eye, island.On(at, middle), column == 0 ? 62f : 50f);
            Terrain(k, island, at, 24f, 0.5f);
            Terrain(k, island, at, 90f, 3f);
            if (column <= 1) Trees(k, island, at, 110f, true);
            Lay(k, island, b, column <= 1 ? 0 : column - 1, 3);
            k.Into(sheet, Gap + column * (Wide + Gap), Gap + q / 4 * (High + Gap), 1);
        });
        return sheet;
    }

    static void Ridge(Island island, string folder, string name, Vector2 from, float eye, Vector2 toward)
    {
        var plan = island.plan;
        var k = new KitRaster(RidgeWide, RidgeHigh, 2) { lined = false };
        var at = new Vector3(from.x, eye, from.y);
        var look = new Vector3(toward.x, eye + (toward - from).magnitude * 0.12f, toward.y);
        k.Look(at, look, 32f);
        Terrain(k, island, plan.centre, plan.half - 6f, 6f);
        Trees(k, island, plan.centre, plan.half, false);
        for (int i = 0; i < island.built.Count; i++) Lay(k, island, island.built[i], 0, 10 + i);
        var picture = k.Picture();
        for (int i = 0; i < island.built.Count; i++)
        {
            int shows = k.Covered(10 + i);
            var foot = island.On(island.built[i].place.World(plan));
            Console.WriteLine($"{name}: {island.built[i].place.kind} {(foot - at).magnitude:0} m off, {shows} pixels show");
            if (shows == 0 || !k.On(foot, out int x, out int y)) continue;
            for (int d = 8; d < 26; d++) picture.Dot(x, Mathf.Min(RidgeHigh - 2, y + d), 1, Marks[i].r, Marks[i].g, Marks[i].b);
        }
        picture.Save(Path.Combine(folder, name + ".png"));
    }

    static Picture Hillshade(Island island, WalkerReach walk)
    {
        var plan = island.plan;
        int size = (int)(plan.half * 2f / HomeIslandTool.Pixel);
        var heights = new float[size * size];
        var zones = new GrownZone[size * size];
        Parallel.For(0, size, j =>
        {
            for (int i = 0; i < size; i++)
            {
                var at = HomeIslandTool.Corner(plan) + new Vector2(i, j) * HomeIslandTool.Pixel;
                heights[j * size + i] = plan.Height(at);
                zones[j * size + i] = plan.Grown.Zone(at);
            }
        });
        var picture = new Picture(size, size);
        HomeIslandTool.Shade(picture, heights, size, (k, h) => HomeIslandTool.Tints[zones[k]], 0);
        HomeIslandTool.Contours(picture, heights, size, 50f, 0);
        foreach (var stream in plan.Grown.streams)
            foreach (var p in stream.at)
                if (plan.Height(p) > -0.3f) HomeIslandTool.Mark(picture, plan, p, 1, 0.1f, 0.3f, 0.9f, 0);
        for (int i = 0; i < island.built.Count; i++)
        {
            var m = Marks[i];
            var p = island.built[i].place;
            foreach (var q in walk.WayTo(p.local)) HomeIslandTool.Mark(picture, plan, plan.centre + q, 0, m.r, m.g, m.b, 0);
            HomeIslandTool.Mark(picture, plan, p.World(plan), 7, 0f, 0f, 0f, 0);
            HomeIslandTool.Mark(picture, plan, p.World(plan), 5, m.r, m.g, m.b, 0);
        }
        HomeIslandTool.Mark(picture, plan, plan.dockFrom, 4, 1f, 1f, 1f, 0);
        return picture;
    }
}
