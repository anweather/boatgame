// One of the two islands where the dirt stays (#1819) as the sea bench draws a land (tools/sea-bench --land): the ground as one mesh in the colours the game gives it, the sea's bed and shore way by the game's own ShoreField, and what lies on the sea's floor by SeaFloorLies: dirt-sea <folder> <jungle|chalk> <name>=<eye> ..., an eye as tools/ashore-bench/Laid/DirtPlaces.cs reads it
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class DirtSea
{
    const int Cells = 512, Mips = 5;
    const float Cell = 4f, Half = Cells * Cell * 0.5f;
    static readonly Vector2 Centre = new(30000f, 9000f);
    static readonly Color SeaSand = new(0.42f, 0.38f, 0.25f, 0f);

    static string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);

    static StreamBeds streams;

    static IslandShape Jungle()
    {
        var a = Asked.OfDome(4f, 60f);
        a.dirtStays = true;
        var beds = new StreamBeds(new LongAges(a), 12000.0);
        var dirt = new DirtLaid(streams = beds);
        var from = Asked.At(a, 0);
        var ground = new LandField(a.wide, a.cell / 256f, from);
        for (int c = 0; c < dirt.ground.Length; c++) ground.v[c] = dirt.ground[c] / (float)WaterCuts.One;
        var shape = Asked.DomeShape();
        shape.given = p => ground[p];
        shape.left = WaterLeft.Of(dirt, beds, from);
        return shape;
    }

    static IslandShape Chalk()
    {
        var recipe = CityRecipes.Kept("chalk");
        recipe.land.DirtStays = true;
        var land = new FreshLand(FreshIsland.Shape(recipe.land, recipe.seed), WorldSites.WeatherFrom(WorldSites.GameSeed), recipe);
        land.shape.given = p => land.worn[p];
        land.shape.left = land.left;
        streams = land.streams;
        return land.shape;
    }

    static void Halved(string file, float[] top)
    {
        using var to = new BinaryWriter(File.Create(file));
        int side = Cells;
        for (int mip = 0; mip < Mips; mip++)
        {
            foreach (float v in top) to.Write(v);
            int half = side / 2;
            var next = new float[half * half * 4];
            for (int k = 0; k < next.Length; k++)
            {
                int x = k / 4 % half * 2, y = k / 4 / half * 2, c = k % 4;
                next[k] = (top[(y * side + x) * 4 + c] + top[(y * side + x + 1) * 4 + c] + top[((y + 1) * side + x) * 4 + c] + top[((y + 1) * side + x + 1) * 4 + c]) * 0.25f;
            }
            (top, side) = (next, half);
        }
    }

    static void Raw(string file, IEnumerable<float> v)
    {
        using var to = new BinaryWriter(File.Create(file));
        foreach (float f in v) to.Write(f);
    }

    public static void Run(string folder, string[] args)
    {
        MadeIslands.Use();
        var shape = args[0] == "jungle" ? Jungle() : Chalk();
        var made = new MadeGround(shape, Half, Cell);
        ILeftByWater left = made;
        Vector2 At(int k) => new(k % Cells * Cell + Cell * 0.5f - Half, k / Cells * Cell + Cell * 0.5f - Half);
        var heights = new float[Cells * Cells];
        float[] soft = new float[Cells * Cells * 4], cover = new float[Cells * Cells * 4];
        Parallel.For(0, heights.Length, k => heights[k] = made.Shape(At(k), out _, out _, out _));
        Parallel.For(0, heights.Length, k =>
        {
            var p = At(k);
            var c = MadeLooks.Drawn(made, p, out _, out _);
            if (heights[k] <= 0f)
            {
                float none = 0f;
                var under = left.LeftOver(p, MadeLook.Sea, SeaSand, ref none, out _);
                c = Color.Lerp(SeaSand, under, under.a);
            }
            float slope = Slope(heights, k).magnitude;
            (soft[k * 4], soft[k * 4 + 1], soft[k * 4 + 2], soft[k * 4 + 3]) = (c.r, c.g, c.b, 1f);
            (cover[k * 4], cover[k * 4 + 1], cover[k * 4 + 2]) = (heights[k] > 1f ? Mathf.Clamp01((slope - 0.85f) / 0.6f) : 0f, heights[k] < 1.6f ? 1f : 0f, 1f);
        });
        var (cells, ways) = ShoreField.Make(heights, Cells, Cell, args[0] == "jungle");
        var lies = SeaFloorLies.Of(left, heights, Cells, Cell, Half - Cell * 0.5f);
        for (int k = 0; k < ways.Length; k++) ways[k].w = SeaFloorLies.Near(lies, Cells, k) ? 1f : 0f;
        Console.WriteLine($"gravel on {Enumerable.Range(0, heights.Length).Count(k => heights[k] < 0f && lies[k * 2] > 60) * Cell * Cell / 1e4:0.0} ha of the sea's floor, mud on {Enumerable.Range(0, heights.Length).Count(k => heights[k] < 0f && lies[k * 2 + 1] > 60) * Cell * Cell / 1e4:0.0} ha");
        foreach (string asked in args.Skip(1))
        {
            string name = asked.Split('=')[0];
            string to = Directory.CreateDirectory(Path.Combine(folder, name)).FullName;
            var (stood, seen) = new DirtPlaces(shape, streams).Eye(asked.Split('=')[1]);
            var eye = new[] { stood, seen };
            Console.WriteLine($"{name}: from {stood} to {seen}");
            Raw(to + "/land-vertices.bin", Enumerable.Range(0, heights.Length).SelectMany(k =>
            {
                var p = At(k);
                var rise = Slope(heights, k);
                var n = new Vector3(-rise.x, 1f, -rise.y).normalized;
                return new[] { p.x + Centre.x, heights[k], p.y + Centre.y, n.x, n.y, n.z, 0f, 0f };
            }));
            using (var tris = new BinaryWriter(File.Create(to + "/land-triangles.bin")))
                for (int k = 0; k < Cells * (Cells - 1); k++)
                    if (k % Cells < Cells - 1)
                        foreach (int t in new[] { k, k + Cells, k + 1, k + 1, k + Cells, k + Cells + 1 }) tris.Write((uint)t);
            Halved(to + "/soft.f32", (float[])soft.Clone());
            Halved(to + "/cover.f32", (float[])cover.Clone());
            Raw(to + "/bed.f32", cells.SelectMany(c => new[] { c.x, c.y, c.z, c.w }));
            Raw(to + "/ways.f32", ways.SelectMany(c => new[] { c.x, c.y, c.z, c.w }));
            Raw(to + "/lies.f32", Enumerable.Range(0, heights.Length).SelectMany(k => new[] { lies[k * 2] / 255f, lies[k * 2 + 1] / 255f, 0f, 1f }));
            var way = eye[1] - eye[0];
            float yaw = Mathf.Repeat(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 360f), pitch = Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg;
            var stone = made.Look(MadeLook.Cliff).linear;
            File.WriteAllText(to + "/land.json", $"{{ \"triangles\": {(Cells - 1) * (Cells - 1) * 6}, \"cells\": {Cells}, \"mips\": {Mips}, \"bed\": {Cells}, \"lies\": 1, \"top\": {N(shape.recipe.peak + 60f)}, \"corner\": [{N(Centre.x - Half)}, {N(Centre.y - Half)}], \"side\": {N(2f * Half)}, \"x\": {N(Centre.x + eye[0].x)}, \"z\": {N(Centre.y + eye[0].z)}, \"eye\": {N(eye[0].y)}, \"yaw\": {N(yaw)}, \"pitch\": {N(pitch)}, \"stone\": [{N(stone.r)}, {N(stone.g)}, {N(stone.b)}, 0.1], \"stoneDark\": [{N(stone.r * 0.5f)}, {N(stone.g * 0.5f)}, {N(stone.b * 0.5f)}, 1], \"fire\": [0, 0, 0, 0] }}\n");
        }
    }

    static Vector2 Slope(float[] h, int k)
    {
        int x = k % Cells, y = k / Cells, l = Math.Max(0, x - 1), r = Math.Min(Cells - 1, x + 1), d = Math.Max(0, y - 1), u = Math.Min(Cells - 1, y + 1);
        return new Vector2((h[y * Cells + r] - h[y * Cells + l]) / ((r - l) * Cell), (h[u * Cells + x] - h[d * Cells + x]) / ((u - d) * Cell));
    }
}
