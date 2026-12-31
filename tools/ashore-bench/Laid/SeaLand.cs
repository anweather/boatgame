// The raised island written as a land for the sea bench (#1819, tools/sea-bench --land), so the game's own sea is seen where it stands in a stream's mouth: BENCH_SEA_LAND=<folder> with any `draw <seed> fresh`, a folder an eye (<folder>/0, /1 ...). The ground is the island's own points in their drawn colours, nothing stands on it, and no stream is drawn.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class SeaLand
{
    public const float Middle = 30000f;
    const int Mips = 5;

    public static void Write(string folder, RaisedIsland island, IMadeGround made, List<(Vector3 eye, Vector3 at)> eyes)
    {
        int n = island.n;
        float step = island.step, half = island.plan.half, side = 2f * half;
        const int cells = 512;
        var vertices = new float[n * n * 8];
        for (int k = 0; k < n * n; k++)
        {
            Vector3 p = island.verts[k], up = island.normals[k];
            new[] { p.x + Middle, p.y, p.z + Middle, up.x, up.y, up.z, 0f, 0f }.CopyTo(vertices, k * 8);
        }
        var triangles = new List<int>();
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int k = j * n + i;
                triangles.AddRange(new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 });
            }
        float[] soft = new float[cells * cells * 4], cover = new float[cells * cells * 4], bed = new float[cells * cells];
        for (int k = 0; k < cells * cells; k++)
        {
            var p = new Vector2((k % cells + 0.5f) * side / cells - half, (k / cells + 0.5f) * side / cells - half);
            var c = MadeLooks.Drawn(made, p, out _, out var over);
            bool beach = made.UnderAt(p, out _) is MadeLook.Beach or MadeLook.Sea;
            new[] { c.r, c.g, c.b, 0.95f }.CopyTo(soft, k * 4);
            new[] { 0f, beach ? 1f : 0f, beach ? 0f : 1f, 0f }.CopyTo(cover, k * 4);
            bed[k] = IslandRocks.GroundAt(island.heights, n, step, half, p);
        }
        var (shore, ways) = ShoreField.Make(bed, cells, side / cells, true);
        foreach (var (k, high) in GravelFine.OverTheSea(made, bed, cells, side / cells, half - 0.5f * side / cells)) ShoreField.EndsAt(shore, k, high);
        for (int e = 0; e < eyes.Count; e++)
        {
            var (eye, at) = eyes[e];
            var to = at - eye;
            string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
            Files(Path.Combine(folder, e.ToString()), vertices, triangles, soft, cover, shore, ways, cells, $"\"corner\": [{N(Middle - half)}, {N(Middle - half)}], \"side\": {N(side)}, \"x\": {N(Middle + eye.x)}, \"z\": {N(Middle + eye.z)}, \"eye\": {N(eye.y)}, \"yaw\": {N(Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg)}, \"pitch\": {N(Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg)}");
        }
    }

    public static void Files(string own, float[] vertices, List<int> triangles, float[] soft, float[] cover, Unity.Mathematics.float4[] shore, Unity.Mathematics.float4[] ways, int cells, string where)
    {
        const string flat = "[0.3, 0.28, 0.25, 1]";
        Directory.CreateDirectory(own);
        Raw(Path.Combine(own, "land-vertices.bin"), vertices);
        Raw(Path.Combine(own, "land-triangles.bin"), triangles.ToArray());
        Halved(Path.Combine(own, "soft.f32"), soft, cells);
        Halved(Path.Combine(own, "cover.f32"), cover, cells);
        Raw(Path.Combine(own, "bed.f32"), Laid(shore));
        Raw(Path.Combine(own, "ways.f32"), Laid(ways));
        File.WriteAllText(Path.Combine(own, "land.json"), $"{{ \"triangles\": {triangles.Count}, \"cells\": {cells}, \"mips\": {Mips}, \"bed\": {cells}, {where}, \"stone\": {flat}, \"stoneDark\": {flat}, \"top\": 200 }}");
    }

    public static float[] Told(RaisedIsland island, IMadeGround made)
    {
        var told = (float[])island.heights.Clone();
        foreach (var (at, high) in GravelFine.OverTheSea(made, told, island.n, island.step, island.plan.half)) told[at] = high;
        return told;
    }

    static void Halved(string file, float[] top, int n)
    {
        using var f = File.Create(file);
        for (int m = 0; m < Mips; m++, n /= 2)
        {
            f.Write(Bytes(top));
            int small = n / 2;
            var next = new float[small * small * 4];
            for (int k = 0; k < next.Length; k++)
            {
                int c = k % 4, i = k / 4 % small * 2, j = k / 4 / small * 2;
                next[k] = 0.25f * (top[(j * n + i) * 4 + c] + top[(j * n + i + 1) * 4 + c] + top[((j + 1) * n + i) * 4 + c] + top[((j + 1) * n + i + 1) * 4 + c]);
            }
            top = next;
        }
    }

    static float[] Laid(Unity.Mathematics.float4[] v)
    {
        var f = new float[v.Length * 4];
        for (int k = 0; k < v.Length; k++) (f[k * 4], f[k * 4 + 1], f[k * 4 + 2], f[k * 4 + 3]) = (v[k].x, v[k].y, v[k].z, v[k].w);
        return f;
    }

    static byte[] Bytes(Array data)
    {
        var bytes = new byte[data.Length * 4L];
        Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);
        return bytes;
    }

    static void Raw(string file, Array data) => File.WriteAllBytes(file, Bytes(data));
}
