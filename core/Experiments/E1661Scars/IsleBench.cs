// A made island's or home's broken cliffs laid for the sea bench (#1661, tools/sea-bench --land): the chunks an eye would be shown, by CliffPiece as the game has them, to be painted by the game's own BrokenRock.hlsl in the island's colours; the grid round them, and trees, bushes and a person for size as plain shapes.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public sealed class IsleBench
{
    const float Ground = 0f, Leaf = 1f, Plain = 2f, IsleRock = 10f;
    public const float Middle = 30000f;
    const int Cells = 512, Beds = 512;

    readonly BrokenCliffsIsle isle;
    readonly BrokenCliffs broken;
    readonly IslandCliffs cliffs;
    readonly CliffLook look;
    readonly List<float> vertices = new();
    readonly List<uint> triangles = new();
    public int rockFaces;

    public IsleBench(BrokenCliffsIsle isle, BrokenCliffs broken)
    {
        this.isle = isle;
        this.broken = broken;
        cliffs = new IslandCliffs(broken);
        look = CliffLook.Of(broken.layers?.page, isle.biome.Look(IslandGround.Cliff).colour, isle.biome.Look(IslandGround.High).colour);
    }

    int Vertex(Vector3 p, Vector3 n, float a, float kind)
    {
        int at = vertices.Count / 8;
        vertices.AddRange(new[] { p.x + Middle, p.y, p.z + Middle, n.x, n.y, n.z, a, kind });
        return at;
    }

    void Face(int a, int b, int c)
    {
        triangles.Add((uint)a);
        triangles.Add((uint)b);
        triangles.Add((uint)c);
    }

    static float Packed(Color c)
    {
        int B(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        return B(c.r) * 65536 + B(c.g) * 256 + B(c.b);
    }

    void Asked(CliffKey key, Vector3 eye, List<CliffKey> into)
    {
        var under = cliffs.Chunks.Under(key);
        if (under.Length > 0 && cliffs.Chunks.Away(key, eye) < cliffs.Chunks.Within(under[0]))
        {
            foreach (var u in under) Asked(u, eye, into);
            return;
        }
        into.Add(key);
    }

    public void Lay(Vector3 eye)
    {
        vertices.Clear();
        triangles.Clear();
        rockFaces = 0;
        var keys = new List<CliffKey>();
        foreach (var key in cliffs.Chunks.At(CliffKey.Coarsest)) Asked(key, eye, keys);
        var pieces = new CliffPiece[keys.Count];
        Parallel.For(0, keys.Count, k => pieces[k] = cliffs.Piece(keys[k], out _));
        foreach (var piece in pieces)
        {
            Rock(piece.rock);
            Turf(piece.ground);
        }
        Grid();
        var seen = new BrokenCliffs.Seen();
        foreach (var t in isle.trees) Tree(t.foot, t.height, seen, eye);
#if !BEFORE
        foreach (var p in LedgePlants.On(broken))
            if ((p.at - eye).magnitude < 500f) Ball(p.at + Vector3.up * (0.45f * p.size.y), new Vector3(0.5f * p.size.x, 0.5f * p.size.y, 0.5f * p.size.z), Light(isle.biome.Look(IslandGround.Low).colour) * (0.35f + 0.3f * Seeded.Unit(6, Mathf.RoundToInt(p.at.x * 8f), Mathf.RoundToInt(p.at.z * 8f))), Leaf);
#endif
        foreach (var t in isle.palms) Tree(t.foot, t.height, seen, eye);
    }

    void Rock(CliffPiece.Part part)
    {
        int first = vertices.Count / 8;
        for (int k = 0; k < part.corners.Length; k++)
        {
            var c = part.corners[k];
            int kind = c.look.b > 191 ? 3 : c.look.b > 96 ? 2 : c.look.b > 32 ? 1 : 0;
            Vertex(c.at, part.Way(k), Mathf.RoundToInt(c.look.r * 15f / 255f) + 16 * (c.look.g >> 5) + 128 * kind + 0.9f * c.look.a / 255f, IsleRock);
        }
        foreach (int t in part.tris) triangles.Add((uint)(first + t));
        rockFaces += part.tris.Length / 3;
    }

    void Turf(CliffPiece.Part part)
    {
        int first = vertices.Count / 8;
        for (int k = 0; k < part.corners.Length; k++) Vertex(part.corners[k].at, part.Way(k), 0f, Ground);
        foreach (int t in part.tris) triangles.Add((uint)(first + t));
    }

    void Grid()
    {
        int n = isle.n;
        var index = new int[n * n];
        Array.Fill(index, -1);
        int At(int k)
        {
            if (index[k] >= 0) return index[k];
            float x = k % n * isle.step - isle.half, z = k / n * isle.step - isle.half;
            return index[k] = Vertex(new Vector3(x, isle.heights[k], z), broken.DrawnSlope(x, z), 0f, Ground);
        }
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int k = j * n + i;
                if (broken.hole[j * (n - 1) + i] || Mathf.Max(isle.heights[k], isle.heights[k + n + 1]) < -20f) continue;
                int a = At(k), b = At(k + 1), c = At(k + n), d = At(k + n + 1);
                Face(a, c, b);
                Face(b, c, d);
            }
    }

    static Color Light(Color c) => new(Mathf.Pow(c.r, 2.2f), Mathf.Pow(c.g, 2.2f), Mathf.Pow(c.b, 2.2f));

    void Tree(Vector3 foot, float tall, BrokenCliffs.Seen seen, Vector3 eye)
    {
        if ((foot - eye).magnitude < 12f) return;
        var now = CliffTrees.Now(broken, foot, seen, out var at, out var up);
        if (now == TreeNow.Gone || now == TreeNow.Fell) return;
        foot = now == TreeNow.Stands ? foot : at;
        float own = Seeded.Unit(5, Mathf.RoundToInt(foot.x * 8f), Mathf.RoundToInt(foot.z * 8f));
        var green = Light(isle.biome.Look(IslandGround.Low).colour) * (0.5f + 0.35f * own);
        Ball(foot + Vector3.up * (0.72f * tall), new Vector3(0.24f, 0.26f, 0.24f) * tall, green, Leaf);
        Ball(foot + Vector3.up * (0.3f * tall), new Vector3(0.022f, 0.34f, 0.022f) * tall, new Color(0.1f, 0.075f, 0.05f), Plain);
    }

    public void Person(Vector3 foot)
    {
        Ball(foot + Vector3.up * 0.85f, new Vector3(0.22f, 0.85f, 0.16f), new Color(0.35f, 0.08f, 0.04f), Plain);
        Ball(foot + Vector3.up * 1.62f, new Vector3(0.11f, 0.13f, 0.12f), new Color(0.2f, 0.09f, 0.05f), Plain);
    }

    void Ball(Vector3 at, Vector3 size, Color colour, float kind)
    {
        const int Round = 9, High = 6;
        int first = vertices.Count / 8;
        for (int j = 0; j <= High; j++)
            for (int i = 0; i <= Round; i++)
            {
                float a = i * 6.2832f / Round, b = j * 3.1416f / High;
                var n = new Vector3(Mathf.Sin(b) * Mathf.Cos(a), Mathf.Cos(b), Mathf.Sin(b) * Mathf.Sin(a));
                Vertex(at + new Vector3(n.x * size.x, n.y * size.y, n.z * size.z), n, Packed(colour), kind);
            }
        for (int j = 0; j < High; j++)
            for (int i = 0; i < Round; i++)
            {
                int k = first + j * (Round + 1) + i;
                Face(k, k + 1, k + Round + 1);
                Face(k + 1, k + Round + 2, k + Round + 1);
            }
    }

    public void Write(string folder, Vector3 eye, Vector3 at)
    {
        Directory.CreateDirectory(folder);
        Raw(Path.Combine(folder, "land-vertices.bin"), vertices.ToArray());
        var bytes = new byte[triangles.Count * 4];
        Buffer.BlockCopy(triangles.ToArray(), 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, "land-triangles.bin"), bytes);
        float side = 2f * isle.half, cell = side / Cells;
        float[] soft = new float[Cells * Cells * 4], cover = new float[Cells * Cells * 4], bed = new float[Beds * Beds];
        Parallel.For(0, Cells, j =>
        {
            for (int i = 0; i < Cells; i++)
            {
                var p = new Vector2((i + 0.5f) * cell - isle.half, (j + 0.5f) * cell - isle.half);
                float up = broken.Drawn(p.x, p.y);
                var n = broken.DrawnSlope(p.x, p.y);
                var g = isle.GroundAt(p, up, n.y, out float sand);
                if (g == IslandGround.Cliff) g = IslandGround.Mid;
                bool beach = sand > 0f && n.y > 0.8f || up < 0f;
                var c = Light(isle.biome.Look(beach ? IslandGround.Beach : g).colour);
                int k = (j * Cells + i) * 4;
                (soft[k], soft[k + 1], soft[k + 2], soft[k + 3]) = (c.r, c.g, c.b, 0.95f);
                (cover[k], cover[k + 1], cover[k + 2], cover[k + 3]) = (0f, beach ? 1f : 0f, beach ? 0f : 1f, 0f);
                bed[j * Beds + i] = up;
            }
        });
        const int Mips = 5;
        Halved(Path.Combine(folder, "soft.f32"), soft, Cells, Mips);
        Halved(Path.Combine(folder, "cover.f32"), cover, Cells, Mips);
        var (shore, ways) = ShoreField.Make(bed, Beds, cell, true);
        Raw(Path.Combine(folder, "bed.f32"), Laid(shore));
        Raw(Path.Combine(folder, "ways.f32"), Laid(ways));
        var to = at - eye;
        string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        string W(Vector4 c) => $"[{N(c.x)}, {N(c.y)}, {N(c.z)}, {N(c.w)}]";
        string C(Vector4 c) => $"[{N(c.x)}, {N(c.y)}, {N(c.z)}, 1]";
        File.WriteAllText(Path.Combine(folder, "land.json"), $"{{ \"triangles\": {triangles.Count}, \"cells\": {Cells}, \"mips\": {Mips}, \"bed\": {Beds}, \"corner\": [{N(Middle - isle.half)}, {N(Middle - isle.half)}], \"side\": {N(side)}, \"x\": {N(Middle + eye.x)}, \"z\": {N(Middle + eye.z)}, \"eye\": {N(eye.y)}, \"yaw\": {N(Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg)}, \"pitch\": {N(Mathf.Atan2(to.y, Mathf.Sqrt(to.x * to.x + to.z * to.z)) * Mathf.Rad2Deg)}, \"stone\": {C(look.old)}, \"stoneDark\": {C(look.dark)}, \"rock\": {{ \"_LandRockOld\": {C(look.old)}, \"_LandRockDark\": {C(look.dark)}, \"_LandRockFresh\": {C(look.fresh)}, \"_LandRockSoft\": {C(look.soft)}, \"_LandRockTurf\": {C(look.turf)}{(broken.layers is { } laid ? $", \"_LandRockLaid\": {W(laid.Laid)}, \"_LandRockBedded\": {W(laid.Bedded)}, \"_LandRockParted\": {W(laid.Parted)}, \"_LandRockLined\": {W(laid.Lined)}, \"_LandRockWatered\": {W(laid.Watered)}" : "")} }} }}\n");
    }

    static void Halved(string file, float[] top, int n, int mips)
    {
        using var f = File.Create(file);
        for (int m = 0; m < mips; m++)
        {
            var bytes = new byte[top.Length * 4];
            Buffer.BlockCopy(top, 0, bytes, 0, bytes.Length);
            f.Write(bytes);
            int half = n / 2;
            var next = new float[half * half * 4];
            for (int j = 0; j < half; j++)
                for (int i = 0; i < half; i++)
                    for (int c = 0; c < 4; c++) next[(j * half + i) * 4 + c] = 0.25f * (top[(2 * j * n + 2 * i) * 4 + c] + top[(2 * j * n + 2 * i + 1) * 4 + c] + top[((2 * j + 1) * n + 2 * i) * 4 + c] + top[((2 * j + 1) * n + 2 * i + 1) * 4 + c]);
            top = next;
            n = half;
        }
    }

    static float[] Laid(Unity.Mathematics.float4[] v)
    {
        var f = new float[v.Length * 4];
        for (int k = 0; k < v.Length; k++) (f[k * 4], f[k * 4 + 1], f[k * 4 + 2], f[k * 4 + 3]) = (v[k].x, v[k].y, v[k].z, v[k].w);
        return f;
    }

    static void Raw(string file, float[] data)
    {
        var bytes = new byte[data.Length * 4L];
        Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(file, bytes);
    }
}
