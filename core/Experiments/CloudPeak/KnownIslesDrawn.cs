// The eight islands of brief 416 for the sea bench: the sand and the sea's bed by the game's island maker (IslandShape, MadeGround, IslandPlan), the rock skinned by the game's GorgeSkin, 8 m cells far off and half a metre by the eye, stand-in trees, falling water and a raft of nine metres for a measure. `known <folder> <name> <seed> <8, 1 or spot> <x> <z>` writes what is drawn for one eye, `known-numbers <seed>` prints each one's size and what its rock weighs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

public sealed class KnownIslesDrawn
{
    const int Cells = 1024, Bed = 512, Skin = GorgeSkin.Cells;

    readonly KnownIsle isle;
    readonly Vector2 centre;
    readonly float half, side, step;
    readonly int n;
    readonly float[] heights;
    readonly List<float> vertices = new();
    readonly List<uint> triangles = new();

    KnownIslesDrawn(string name, int seed, Vector2 centre)
    {
        this.centre = centre;
        isle = KnownIsle.Of(name, seed);
        half = Mathf.Ceil((isle.Reach + 330f) / 8f) * 8f;
        side = half * 2f;
        float asked = side / 640f;
        var recipe = IslandRecipe.Of(SpireLand.Biome, seed, IslandScale.Large);
        (recipe.form, recipe.radius, recipe.stretch, recipe.rough, recipe.peak) = (Landform.Dome, isle.Reach * 0.9f, 1f, 0f, isle.Peak);
        (recipe.beaches, recipe.beachArc, recipe.cliffs, recipe.reef, recipe.deep) = (1, 20f, 0f, ReefKind.None, KnownIsle.Deep);
        var most = Vector2.one * (half - 12f);
        var shape = new IslandShape(recipe) { site = new SiteGround((x, z) => isle.Land(new Vector2(x, z)), -most, most, 0f, 12f, Vector2.zero, 0f) { inland = (x, z) => -isle.Away(new Vector2(x, z)) } };
        var ground = new MadeGround(shape, half, asked);
        n = IslandPlan.MakeSpireIsle(new SpireStood { ground = ground, half = half, reach = isle.Reach, step = asked, peak = isle.Peak }, 1).GridPoints(out step);
        heights = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = ground.Shape(new Vector2(i * step - half, j * step - half), out _, out _, out _);
        });
    }

    void Vertex(Vector3 at, Vector3 way, float more, float kind) => vertices.AddRange(new[] { at.x + centre.x, at.y, at.z + centre.y, way.x, way.y, way.z, more, kind });

    float Ground(float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        return IslandPlan.Between(heights[k], heights[k + 1], heights[k + n], heights[k + n + 1], u - i, v - j);
    }

    void Sand()
    {
        uint first = (uint)(vertices.Count / 8);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
                Vertex(new Vector3(i * step - half, heights[j * n + i], j * step - half), new Vector3(-(heights[j * n + r] - heights[j * n + l]) / ((r - l) * step), 1f, -(heights[u * n + i] - heights[d * n + i]) / ((u - d) * step)).normalized, 0f, 0f);
            }
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int k = j * n + i;
                if (Mathf.Max(Mathf.Max(heights[k], heights[k + 1]), Mathf.Max(heights[k + n], heights[k + n + 1])) < -14f) continue;
                foreach (int t in new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 }) triangles.Add(first + (uint)t);
            }
    }

    Vector3 Out(Vector3 p, float e)
    {
        var way = -new Vector3(isle.Rock(p + Vector3.right * e) - isle.Rock(p - Vector3.right * e), isle.Rock(p + Vector3.up * e) - isle.Rock(p - Vector3.up * e), isle.Rock(p + Vector3.forward * e) - isle.Rock(p - Vector3.forward * e));
        return way.sqrMagnitude > 1e-12f ? way.normalized : Vector3.up;
    }

    float Look(Vector3 p, Vector3 way)
    {
        float runs = Mathf.Clamp01(PeakRock.Noise(p.x / 5f, p.y / 60f, p.z / 5f, 121) * 1.9f - 0.6f), tone = 0.5f + 0.5f * PeakRock.Noise(p.x / 9f, p.y / 2.6f, p.z / 9f, 122);
        float shut = Mathf.Clamp01((isle.Rock(p + way * 5f) + 5f) / 9f) * 0.4f + Mathf.Clamp01((isle.Rock(p + way * 15f) + 14f) / 18f) * 0.4f;
        bool grows = p.y > 5f && way.y > 0.62f && isle.Grassy(p);
        return RealPeak.LookKept(0.55f * runs, grows ? 0.7f + 0.3f * PeakRock.Noise(p.x / 6f, p.z / 6f, 0f, 124) : tone, grows ? PeakRock.Soil / 255f : 0f, 1f - shut);
    }

    static float CellOf(int level) => 8f / (1 << level);

    void Rock(Vector3 eye, bool spot)
    {
        float big = CellOf(0) * Skin;
        var shown = new List<(Vector3 lo, int level)>();
        var open = new List<(Vector3 lo, int level)>();
        for (float x = Mathf.Floor(-half / big) * big; x < half; x += big)
            for (float z = Mathf.Floor(-half / big) * big; z < half; z += big)
                for (float y = -big; y < isle.Peak + 30f; y += big) open.Add((new Vector3(x, y, z), 0));
        while (open.Count > 0)
        {
            var met = new bool[open.Count];
            LowWork.For(0, open.Count, k => met[k] = GorgeSkin.Meets(isle.Rock, open[k].lo, CellOf(open[k].level) * Skin));
            var next = new List<(Vector3 lo, int level)>();
            for (int k = 0; k < open.Count; k++)
            {
                if (!met[k]) continue;
                var (lo, level) = open[k];
                float size = CellOf(level) * Skin, away = (Vector3.Max(lo, Vector3.Min(lo + Vector3.one * size, eye)) - eye).magnitude;
                float within = level switch { 0 => 2600f, 1 => spot ? 420f : 0f, 2 => spot ? 90f : 0f, 3 => spot ? 18f : 0f, _ => 0f };
                if (away >= within) shown.Add(open[k]);
                else
                    for (int c = 0; c < 8; c++) next.Add((lo + new Vector3(c & 1, c >> 1 & 1, c >> 2) * (size * 0.5f), level + 1));
            }
            open = next;
        }
        var parts = new (RockPart part, float[] looks)[shown.Count];
        LowWork.For(0, shown.Count, k => parts[k] = Piece(shown[k].lo, CellOf(shown[k].level)));
        foreach (var (part, looks) in parts)
        {
            uint first = (uint)(vertices.Count / 8);
            for (int k = 0; k < part.corners.Count; k++)
            {
                var w = part.corners[k].way;
                Vertex(part.corners[k].at, new Vector3(w.r - 127.5f, w.g - 127.5f, w.b - 127.5f).normalized, looks[k], RealPeak.Rock);
            }
            foreach (int t in part.tris) triangles.Add(first + (uint)t);
        }
    }

    (RockPart, float[]) Piece(Vector3 lo, float cell)
    {
        var skin = GorgeSkin.Made(isle.Rock, lo, cell);
        var part = new RockPart();
        foreach (var p in skin.at) part.corners.Add(new CliffPiece.Corner { at = p, way = CliffPiece.Packed(Out(p, Mathf.Min(1f, cell * 0.4f))) });
        part.tris.AddRange(skin.tris);
        part.Hang(cell);
        var looks = new float[part.corners.Count];
        for (int k = 0; k < looks.Length; k++)
        {
            var w = part.corners[k].way;
            looks[k] = Look(part.corners[k].at, new Vector3(w.r - 127.5f, w.g - 127.5f, w.b - 127.5f).normalized);
        }
        return (part, looks);
    }

    static float Packed(Color c)
    {
        static int B(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        return B(c.r) * 65536 + B(c.g) * 256 + B(c.b);
    }

    void Trees(Vector3 eye)
    {
        float apart = isle.Reach > 700f ? 10f : 7.5f;
        int m = Mathf.CeilToInt(half / apart), wide = 2 * m + 1;
        var tops = new float[wide * wide];
        LowWork.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var p = At(i - m, j - m, apart);
                float top = isle.Top(p.x, p.y), sand = Ground(p.x, p.y);
                bool onRock = top > sand && top > 5f && Out(new Vector3(p.x, top, p.y), 2f).y > 0.66f;
                float wood = onRock ? isle.Wooded(new Vector3(p.x, top, p.y)) : sand > 2.6f && top < sand ? 0.5f : 0f;
                tops[j * wide + i] = Shaping.Unit(i - m, j - m, 1002) < wood ? Mathf.Max(top, sand) : float.NaN;
            }
        });
        for (int j = 0; j < wide; j++)
            for (int i = 0; i < wide; i++)
            {
                float top = tops[j * wide + i];
                if (float.IsNaN(top)) continue;
                var p = At(i - m, j - m, apart);
                float U(int k) => Shaping.Unit(i - m, j - m, 1000 + k);
                float off = (new Vector3(p.x, top, p.y) - eye).magnitude;
                if (off < 11f) continue;
                var plant = U(3) < 0.5f ? Plant.Broadleaf : U(3) < 0.72f ? Plant.Dome : U(3) < 0.88f ? Plant.Tiers : Plant.Spreading;
                float high = plant == Plant.Broadleaf ? Mathf.Lerp(12f, 21f, U(4)) : Mathf.Lerp(7f, 13f, U(4));
                Put(Shapes.Of(plant, plant is Plant.Tiers or Plant.Spreading ? (U(6) < 0.6f ? 0 : 1) : 0, off < 45f ? 0 : off < 150f ? 1 : 2), new Vector3(p.x, top - 0.6f, p.y), high, U(7) * 6.283f, (plant == Plant.Broadleaf ? new Color(3.4f, 3.5f, 2.6f) : new Color(1.7f, 1.8f, 1.4f)) * (0.75f + 0.5f * U(5)));
            }
    }

    static Vector2 At(int i, int j, float apart) => new Vector2(i + 0.8f * Shaping.Unit(i, j, 1000), j + 0.8f * Shaping.Unit(i, j, 1001)) * apart;

    void Put(Solid s, Vector3 foot, float high, float turn, Color tint)
    {
        float c = Mathf.Cos(turn), z = Mathf.Sin(turn);
        uint first = (uint)(vertices.Count / 8);
        for (int k = 0; k < s.at.Length; k++)
        {
            Vector3 v = s.at[k], w = s.normal[k];
            var col = s.colour[k];
            Vertex(foot + new Vector3(v.x * c + v.z * z, v.y, v.z * c - v.x * z) * high, new Vector3(w.x * c + w.z * z, w.y, w.z * c - w.x * z), Packed(new Color(col.r * tint.r, col.g * tint.g, col.b * tint.b)), s.leaf[k] ? 1f : 2f);
        }
        foreach (int t in s.tris) triangles.Add(first + (uint)t);
    }

    void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 way, float more, float kind, float other = float.NaN)
    {
        uint first = (uint)(vertices.Count / 8);
        float end = float.IsNaN(other) ? more : other;
        Vertex(a, way, more, kind);
        Vertex(b, way, end, kind);
        Vertex(c, way, end, kind);
        Vertex(d, way, more, kind);
        foreach (uint t in new uint[] { 0, 1, 2, 0, 2, 3 }) triangles.Add(first + t);
    }

    void Water()
    {
        foreach (var f in isle.falls)
        {
            var way = Vector3.Cross(f.across, f.lip - f.foot).normalized;
            if (Vector3.Dot(way, f.foot - f.lip) < 0f) way = -way;
            int own = Mathf.RoundToInt(f.lip.x * 3f + f.lip.z * 7f), strands = Mathf.Clamp(Mathf.RoundToInt(f.across.magnitude * 1.1f), 3, 12);
            for (int k = 0; k < strands; k++)
            {
                float at = (k + 0.5f + 0.7f * (Shaping.Unit(own, k, 1) - 0.5f)) / strands * 2f - 1f, thin = (0.35f + 0.75f * Shaping.Unit(own, k, 2)) / strands, from = 0.02f * Shaping.Unit(own, k, 4), ends = 1f;
                const int parts = 6;
                for (int part = 0; part < parts; part++)
                {
                    float a = Mathf.Lerp(from, ends, part / (float)parts), b = Mathf.Lerp(from, ends, (part + 1f) / parts);
                    Vector3 Mid(float t) => Vector3.Lerp(f.lip, f.foot, t) + f.across * (at * (1f + 0.25f * t) + 0.35f / strands * Mathf.Sin(t * 7f + k * 2f));
                    Vector3 upper = f.across * (thin * (0.5f + 0.6f * a)), lower = f.across * (thin * (0.5f + 0.6f * b));
                    Quad(Mid(a), Mid(a) + upper, Mid(b) + lower, Mid(b), way, 0f, 3f, 0.95f);
                    Quad(Mid(a), Mid(a) - upper, Mid(b) - lower, Mid(b), way, 0f, 3f, 0.95f);
                }
            }
        }
        const float wide = 2f;
        int m = Mathf.CeilToInt(isle.Reach / wide);
        for (int j = -m; j < m; j++)
            for (int i = -m; i < m; i++)
            {
                if (!isle.Pool(new Vector2(i + 0.5f, j + 0.5f) * wide, out float level)) continue;
                Quad(new Vector3(i * wide, level, j * wide), new Vector3(i * wide, level, (j + 1) * wide), new Vector3((i + 1) * wide, level, (j + 1) * wide), new Vector3((i + 1) * wide, level, j * wide), Vector3.up, 0.05f, 4f);
            }
    }

    void Box(Vector3 foot, float turn, Vector3 middle, Vector3 size, Color colour)
    {
        float s = Mathf.Sin(turn * Mathf.Deg2Rad), c = Mathf.Cos(turn * Mathf.Deg2Rad), own = Packed(colour);
        Vector3 Turned(Vector3 v) => new(v.x * c + v.z * s, v.y, v.z * c - v.x * s);
        for (int f = 0; f < 6; f++)
        {
            var way = f < 2 ? Vector3.right : f < 4 ? Vector3.up : Vector3.forward;
            if (f % 2 == 1) way = -way;
            Vector3 u = f < 2 ? Vector3.up : f < 4 ? Vector3.forward : Vector3.right, v = f < 2 ? Vector3.forward : f < 4 ? Vector3.right : Vector3.up;
            Vector3 Corner(float a, float b) => foot + Turned(middle + Vector3.Scale(way + u * a + v * b, size * 0.5f));
            Quad(Corner(-1f, -1f), Corner(1f, -1f), Corner(1f, 1f), Corner(-1f, 1f), Turned(way), own, 2f);
        }
    }

    void Raft(Vector3 at, float turn)
    {
        Color wood = new(0.3f, 0.19f, 0.09f), cloth = new(0.82f, 0.74f, 0.55f), skin = new(0.3f, 0.15f, 0.08f), red = new(0.55f, 0.08f, 0.04f), blue = new(0.05f, 0.16f, 0.38f);
        at.y = 0.35f;
        Box(at, turn, new Vector3(0f, 0f, 0f), new Vector3(4.6f, 0.7f, 9f), wood);
        Box(at, turn, new Vector3(0f, 4.4f, 0.8f), new Vector3(0.2f, 8.4f, 0.2f), wood);
        Box(at, turn, new Vector3(0.4f, 7.8f, 0.9f), new Vector3(5.6f, 0.14f, 0.14f), wood);
        Box(at, turn, new Vector3(0.4f, 5.2f, 1.0f), new Vector3(5.2f, 5f, 0.06f), cloth);
        Box(at, turn, new Vector3(1.2f, 1.1f, -3f), new Vector3(0.45f, 1.3f, 0.35f), red);
        Box(at, turn, new Vector3(1.2f, 1.95f, -3f), new Vector3(0.26f, 0.3f, 0.26f), skin);
        Box(at, turn, new Vector3(-1.1f, 1.1f, -1.2f), new Vector3(0.45f, 1.3f, 0.35f), blue);
        Box(at, turn, new Vector3(-1.1f, 1.95f, -1.2f), new Vector3(0.26f, 0.3f, 0.26f), skin);
    }

    static Vector2 Compass(float bearing) => new(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));

    KnownEye Eye(string which)
    {
        if (which == "spot") return isle.Spot;
        bool far = which == "8";
        var way = Compass(far ? isle.FarBearing : isle.NearBearing) * (isle.Reach + (far ? 8000f : isle.NearAway));
        float tall = isle.Peak / way.magnitude * Mathf.Rad2Deg, broad = 2f * Mathf.Atan(isle.Reach / way.magnitude) * Mathf.Rad2Deg;
        float fov = Mathf.Clamp(Mathf.Max(broad * 9f / 16f * 1.35f, tall * 2.4f), 7f, 62f);
        return new KnownEye { at = new Vector3(way.x, 3.2f, way.y), to = new Vector3(0f, 3.2f + way.magnitude * Mathf.Tan(fov * 0.22f * Mathf.Deg2Rad), 0f), fov = fov };
    }

    public static int Write(string folder, string name, int seed, string which, float x, float z)
    {
        var made = new KnownIslesDrawn(name, seed, new Vector2(x, z));
        var eye = made.Eye(which);
        made.Sand();
        made.Rock(eye.at, which == "spot");
        made.Trees(eye.at);
        made.Water();
        if (which != "8")
            foreach (var (at, turn) in made.isle.rafts) made.Raft(at, turn);
        Directory.CreateDirectory(folder);
        PeakDrawn.Raw(Path.Combine(folder, "land-vertices.bin"), made.vertices.ToArray());
        File.WriteAllBytes(Path.Combine(folder, "land-triangles.bin"), MemoryMarshal.AsBytes<uint>(made.triangles.ToArray()).ToArray());
        made.Pictures(folder);
        var beds = new float[Bed * Bed];
        float cell = made.side / Bed;
        Parallel.For(0, Bed, j =>
        {
            for (int i = 0; i < Bed; i++)
            {
                float px = (i + 0.5f) * cell - made.half, pz = (j + 0.5f) * cell - made.half, bed = made.Ground(px, pz);
                beds[j * Bed + i] = made.isle.Rock(new Vector3(px, 0.5f, pz)) > 0f ? Mathf.Max(bed, 3f) : bed;
            }
        });
        var (cells, ways) = ShoreField.Make(beds, Bed, cell, true);
        PeakDrawn.Raw(Path.Combine(folder, "bed.f32"), PeakDrawn.Laid(cells));
        PeakDrawn.Raw(Path.Combine(folder, "ways.f32"), PeakDrawn.Laid(ways));
        string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        string C(Color c) => $"[{N(c.r)}, {N(c.g)}, {N(c.b)}, 1]";
        var way = eye.to - eye.at;
        float yaw = Mathf.Repeat(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 360f), pitch = Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg;
        var isle = made.isle;
        File.WriteAllText(Path.Combine(folder, "land.json"), $"{{ \"triangles\": {made.triangles.Count}, \"cells\": {Cells}, \"mips\": 5, \"bed\": {Bed}, \"top\": {N(isle.Peak + 50f)}, \"corner\": [{N(x - made.half)}, {N(z - made.half)}], \"side\": {N(made.side)}, \"x\": {N(x + eye.at.x)}, \"z\": {N(z + eye.at.z)}, \"eye\": {N(eye.at.y)}, \"yaw\": {N(yaw)}, \"pitch\": {N(pitch)}, \"fov\": {N(eye.fov)}, \"stone\": {C(isle.Old)}, \"stoneDark\": {C(isle.Dark)}, \"fire\": [0, 0, 0, 0], \"rock\": {{ \"_LandRockOld\": {C(isle.Old)}, \"_LandRockDark\": {C(isle.Dark)}, \"_LandRockFresh\": {C(isle.Fresh)}, \"_LandRockSoft\": {C(isle.Fresh)}, \"_LandRockTurf\": {C(isle.Turf)} }} }}\n");
        return 0;
    }

    void Pictures(string folder)
    {
        var soft = new float[Cells * Cells * 4];
        var cover = new float[Cells * Cells * 4];
        float cell = side / Cells;
        Parallel.For(0, Cells, j =>
        {
            for (int i = 0; i < Cells; i++)
            {
                float h = Ground((i + 0.5f) * cell - half, (j + 0.5f) * cell - half);
                var c = Color.Lerp(new Color(0.52f, 0.44f, 0.3f), new Color(0.12f, 0.15f, 0.045f), Mathf.Clamp01((h - 2.2f) / 1.2f));
                if (isle.Pool(new Vector2((i + 0.5f) * cell - half, (j + 0.5f) * cell - half), out _)) c = new Color(0.1f, 1.5f, 1.7f);
                int k = (j * Cells + i) * 4;
                (soft[k], soft[k + 1], soft[k + 2], soft[k + 3]) = (c.r, c.g, c.b, 0.95f);
                (cover[k], cover[k + 1], cover[k + 2], cover[k + 3]) = (0f, h < 2.6f ? 1f : 0f, 1f, 0f);
            }
        });
        PeakDrawn.Halved(Path.Combine(folder, "soft.f32"), soft);
        PeakDrawn.Halved(Path.Combine(folder, "cover.f32"), cover);
    }

    public static int Numbers(int seed)
    {
        foreach (string name in KnownIsle.Names)
        {
            var isle = KnownIsle.Of(name, seed);
            float half = isle.Reach + 330f, size = 4f * Skin;
            var asked = new List<Vector3>();
            for (float x = Mathf.Floor(-half / size) * size; x < half; x += size)
                for (float z = Mathf.Floor(-half / size) * size; z < half; z += size)
                    for (float y = -size; y < isle.Peak + 30f; y += size) asked.Add(new Vector3(x, y, z));
            var tris = new int[asked.Count];
            var tops = new float[asked.Count];
            LowWork.For(0, asked.Count, k =>
            {
                if (!GorgeSkin.Meets(isle.Rock, asked[k], size)) return;
                var skin = GorgeSkin.Made(isle.Rock, asked[k], 4f);
                tris[k] = skin.tris.Count / 3;
                foreach (var p in skin.at) tops[k] = Mathf.Max(tops[k], p.y);
            });
            int pieces = 0, all = 0;
            float top = 0f;
            for (int k = 0; k < tris.Length; k++) (pieces, all, top) = (pieces + (tris[k] > 0 ? 1 : 0), all + tris[k], Mathf.Max(top, tops[k]));
            Console.WriteLine($"{name}: land to {isle.Reach:0} m, highest {top:0} m, rock at 4 m {pieces} pieces, {all} triangles");
        }
        return 0;
    }
}
