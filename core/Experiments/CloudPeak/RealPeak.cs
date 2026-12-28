// The mountain the city above the clouds truly stands on, for the sea bench (brief 379): the game's own slopes (PeakMountain), its own rock (PeakCliffs' chunks) and its town, both as the kit bench's scene of the place wrote them, in one land. The rock keeps its corner's look in four small numbers (land.hlsl's kind 11), the town its looks' plain colours.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using UnityEngine;

public sealed class RealPeak
{
    public const float Side = 6000f, Step = 8f, Rock = 11f, Plain = 2f, Lamps = 12f;
    const int Cells = 1024, Bed = 512;

    readonly PeakMountain mountain = new();
    readonly List<float> vertices = new();
    readonly List<uint> triangles = new();
    readonly Vector2 centre;

    RealPeak(Vector2 centre) => this.centre = centre;

    public static MountainCloud InClouds(Vector2 centre) => MountainCloud.Of(centre + PeakMountain.Axis, PeakMountain.SeenFor, PeakMountain.OverTheSea);

    float High(float x, float z) => mountain.Height(x + mountain.Size * 0.5f, z + mountain.Size * 0.5f) - PeakMountain.Sea;

    void Vertex(Vector3 at, Vector3 way, float more, float kind) => vertices.AddRange(new[] { at.x + centre.x, at.y, at.z + centre.y, way.x, way.y, way.z, more, kind });

    void Slopes()
    {
        int n = Mathf.RoundToInt(Side / Step) + 1;
        var high = new float[n * n];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) high[j * n + i] = High(i * Step - Side * 0.5f, j * Step - Side * 0.5f);
        });
        uint first = (uint)(vertices.Count / 8);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
                var way = new Vector3(-(high[j * n + r] - high[j * n + l]) / ((r - l) * Step), 1f, -(high[u * n + i] - high[d * n + i]) / ((u - d) * Step)).normalized;
                Vertex(new Vector3(i * Step - Side * 0.5f, high[j * n + i], j * Step - Side * 0.5f), way, 0f, 0f);
            }
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int k = j * n + i;
                if (Mathf.Max(Mathf.Max(high[k], high[k + 1]), Mathf.Max(high[k + n], high[k + n + 1])) < -3f) continue;
                foreach (int t in new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 }) triangles.Add(first + (uint)t);
            }
    }

    static float[] Floats(string file) => MemoryMarshal.Cast<byte, float>(File.ReadAllBytes(file)).ToArray();

    static uint[] Whole(string file) => MemoryMarshal.Cast<byte, uint>(File.ReadAllBytes(file)).ToArray();

    Vector3 Placed(float x, float y, float z) => new(x - mountain.Size * 0.5f, y - PeakMountain.Sea, z - mountain.Size * 0.5f);

    public static float LookKept(float wet, float tone, float kind, float open)
    {
        static int Of(float v, int most) => Mathf.RoundToInt(Mathf.Clamp01(v) * most);
        return Of(wet, 31) + 32 * Of(tone, 31) + 1024 * Of(kind, 4) + 8192 * Of(open, 63);
    }

    void RockOf(string scene)
    {
        var at = Floats(Path.Combine(scene, "rock.bin"));
        uint first = (uint)(vertices.Count / 8);
        for (int k = 0; k < at.Length; k += 11)
        {
            var way = new Vector3(at[k + 7] * 2f - 1f, at[k + 8] * 2f - 1f, at[k + 9] * 2f - 1f).normalized;
            Vertex(Placed(at[k], at[k + 1], at[k + 2]), way, LookKept(at[k + 3], at[k + 4], at[k + 5], at[k + 6]), Rock);
        }
        foreach (uint t in Whole(Path.Combine(scene, "rock-triangles.bin"))) triangles.Add(first + t);
    }

    static float Packed(float r, float g, float b)
    {
        static int B(float v) => Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);
        return B(r) * 65536 + B(g) * 256 + B(b);
    }

    static bool Drawn(string look) => !look.StartsWith("ground ") && look is not ("water" or "the rock's shade") && !look.EndsWith(" glow");

    void TownOf(string scene)
    {
        var at = Floats(Path.Combine(scene, "vertices.bin"));
        var all = Whole(Path.Combine(scene, "triangles.bin"));
        using var said = JsonDocument.Parse(File.ReadAllText(Path.Combine(scene, "kit.json")));
        foreach (var thing in said.RootElement.GetProperty("things").EnumerateArray())
            foreach (var skin in thing.GetProperty("skins").EnumerateArray())
            {
                if (!Drawn(skin.GetProperty("look").GetString())) continue;
                var c = skin.GetProperty("colour");
                float colour = Packed(c[0].GetSingle(), c[1].GetSingle(), c[2].GetSingle());
                int from = skin.GetProperty("first").GetInt32(), count = skin.GetProperty("count").GetInt32();
                var kept = new Dictionary<uint, uint>();
                for (int k = from; k < from + count; k++)
                {
                    uint v = all[k];
                    if (!kept.TryGetValue(v, out uint mine))
                    {
                        mine = kept[v] = (uint)(vertices.Count / 8);
                        int o = (int)v * 8;
                        Vertex(Placed(at[o], at[o + 1], at[o + 2]), new Vector3(at[o + 3], at[o + 4], at[o + 5]), colour, Plain);
                    }
                    triangles.Add(mine);
                }
            }
    }

    void Lit(float wide)
    {
        foreach (var h in PeakHanging.Buildings)
        {
            var (corner, turn) = MadePlace.Upright(h);
            Lamp(corner + turn * new Vector3(h.wide * 0.5f, 2.2f, -2.5f), wide);
        }
    }

    void Lamp(Vector3 place, float wide)
    {
        var at = Placed(place.x, place.y, place.z);
        uint first = (uint)(vertices.Count / 8);
        var aside = Vector3.right * (wide * 0.5f);
        var up = Vector3.up * (wide * 0.5f);
        foreach (var corner in new[] { -aside - up, aside - up, aside + up, -aside + up }) Vertex(at + corner, Vector3.up, 0f, Lamps);
        foreach (uint t in new uint[] { 0, 1, 2, 0, 2, 3 }) triangles.Add(first + t);
    }

    public static void Write(string folder, string scene, float x, float z, float star = 0f)
    {
        var made = new RealPeak(new Vector2(x, z));
        made.Slopes();
        made.RockOf(scene);
        if (star >= 0f) made.TownOf(scene);
        if (star > 0f) made.Lit(star);
        Directory.CreateDirectory(folder);
        PeakDrawn.Raw(Path.Combine(folder, "land-vertices.bin"), made.vertices.ToArray());
        File.WriteAllBytes(Path.Combine(folder, "land-triangles.bin"), MemoryMarshal.AsBytes<uint>(made.triangles.ToArray()).ToArray());
        made.Pictures(folder);
        var beds = new float[Bed * Bed];
        const float cell = Side / Bed;
        Parallel.For(0, Bed, j =>
        {
            for (int i = 0; i < Bed; i++) beds[j * Bed + i] = made.High((i + 0.5f) * cell - Side * 0.5f, (j + 0.5f) * cell - Side * 0.5f);
        });
        var (cells, ways) = ShoreField.Make(beds, Bed, cell, true);
        PeakDrawn.Raw(Path.Combine(folder, "bed.f32"), PeakDrawn.Laid(cells));
        PeakDrawn.Raw(Path.Combine(folder, "ways.f32"), PeakDrawn.Laid(ways));
        var look = CliffLook.Peak;
        string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        string V(Vector4 v) => $"[{N(v.x)}, {N(v.y)}, {N(v.z)}, {N(v.w)}]";
        File.WriteAllText(Path.Combine(folder, "land.json"), $"{{ \"triangles\": {made.triangles.Count}, \"cells\": {Cells}, \"mips\": 5, \"bed\": {Bed}, \"top\": 3100, \"corner\": [{N(x - Side * 0.5f)}, {N(z - Side * 0.5f)}], \"side\": {N(Side)}, \"stone\": [0.2, 0.175, 0.14, 0.1], \"stoneDark\": [0.09, 0.082, 0.07, 1], \"fire\": [0, 0, 0, 0], \"rock\": {{ \"_LandRockOld\": {V(look.old)}, \"_LandRockDark\": {V(look.dark)}, \"_LandRockFresh\": {V(look.fresh)}, \"_LandRockSoft\": {V(look.soft)}, \"_LandRockTurf\": {V(look.turf)} }} }}\n");
    }

    void Pictures(string folder)
    {
        var soft = new float[Cells * Cells * 4];
        var cover = new float[Cells * Cells * 4];
        const float cell = Side / Cells;
        Parallel.For(0, Cells, j =>
        {
            for (int i = 0; i < Cells; i++)
            {
                float x = (i + 0.5f) * cell - Side * 0.5f, z = (j + 0.5f) * cell - Side * 0.5f, h = High(x, z);
                float dx = High(x + 4f, z) - High(x - 4f, z), dz = High(x, z + 4f) - High(x, z - 4f), slope = Mathf.Sqrt(dx * dx + dz * dz) / 8f;
                var look = mountain.Look(x + mountain.Size * 0.5f, z + mountain.Size * 0.5f, h + PeakMountain.Sea, slope, 0f);
                var green = mountain.Palette.Of(new TestLook(look.bed, look.mud, look.shingle, look.earth, look.lush, look.seeding)).linear;
                int k = (j * Cells + i) * 4;
                (soft[k], soft[k + 1], soft[k + 2], soft[k + 3]) = (green.r, green.g, green.b, 0.95f);
                (cover[k], cover[k + 1], cover[k + 2], cover[k + 3]) = (look.rock, look.shingle, 1f, 0f);
            }
        });
        PeakDrawn.Halved(Path.Combine(folder, "soft.f32"), soft);
        PeakDrawn.Halved(Path.Combine(folder, "cover.f32"), cover);
    }
}
