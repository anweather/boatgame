// An island cut in two (brief 421) for the sea bench, the game's own: its ground as its plan holds it, its walls as CutCliffs cuts them, coarse far off and fine by the eye; a stand-in wood of trees 8 to 15 m high, birds of 1.3 m across their wings and a raft of nine metres with two people for a measure. `cut <seed> <cut>` prints its numbers, `cut-land <folder> <seed> <cut> <eye> <x> <z>` writes what is drawn for one eye (Eyes), `cut-plan <file.pgm> <seed> <cut>` its ground from above.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

public sealed class CutDrawn
{
    const int Cells = 1024, Bed = 768;

    public readonly CutIsle isle;
    public readonly CutCliffs rock;
    readonly float step, side;
    readonly int n;
    readonly float[] heights;
    readonly Vector2 centre;
    readonly List<float> vertices = new();
    readonly List<uint> triangles = new();

    public CutDrawn(int seed, float cut, Vector2 centre)
    {
        this.centre = centre;
        isle = new CutIsle(seed, cut);
        step = CutLand.Step(isle);
        var ground = new MadeGround(CutLand.Shape(isle), isle.half, step);
        n = IslandPlan.MakeSpireIsle(new SpireStood { ground = ground, half = isle.half, reach = isle.reach, step = step, peak = isle.peak }, 1).GridPoints(out step);
        side = isle.half * 2f;
        heights = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = ground.Shape(new Vector2(i * step - isle.half, j * step - isle.half), out _, out _, out _);
        });
        rock = new CutCliffs(isle, heights, n, step, isle.half);
    }

    public static int Numbers(int seed, float cut)
    {
        var made = new CutDrawn(seed, cut, Vector2.zero);
        var isle = made.isle;
        Console.WriteLine($"{seed}: highest {isle.peak:0} m, table {isle.high:0}, half {isle.longHalf:0} along and {isle.wideHalf:0} across, cut toward {isle.bearing:0}, bend {isle.bendDeep:0}, stone {isle.stoneHigh:0} m up, way {isle.ravine.Length:0} m at {isle.grade:0.00}, {isle.valleys.Length} valleys, landing toward {isle.landingBearing:0}, square {made.side:0} in steps of {made.step:0.0}");
        for (float y = 5f; y < isle.high; y += 50f)
        {
            var open = Enumerable.Range(0, 400).Select(k => isle.bearing - 20f + 0.1f * k).Where(a => isle.SeenThrough(a, y)).ToList();
            Console.WriteLine($"  day through it at {y:0} m: {(open.Count == 0 ? "none" : $"{open.Count * 0.1f:0.0} degrees round {open.Average():0.0}")}");
        }
        foreach (int level in new[] { 0, 1, 2, 3 })
        {
            var keys = made.rock.Chunks.At(level);
            if (level > made.rock.Chunks.KeptTo)
            {
                Console.WriteLine($"  {CliffKey.CellOf(level)} m: {keys.Count} pieces, made when near");
                continue;
            }
            var pieces = new CliffPiece[keys.Count];
            LowWork.For(0, keys.Count, k => pieces[k] = made.rock.Piece(keys[k], out _));
            Console.WriteLine($"  {CliffKey.CellOf(level)} m: {keys.Count} pieces, {pieces.Count(p => p.Triangles > 0)} with rock, {pieces.Sum(p => (long)p.Triangles)} triangles, {pieces.Sum(p => (long)p.Bytes) / 1048576.0:0.0} MB, most corners {pieces.Max(p => p.rock.corners.Length)}");
        }
        Console.WriteLine($"  from afar {CutFar.Of(isle).tris.Length / 3} triangles");
        return 0;
    }

    public static int Plan(string file, int seed, float cut)
    {
        var isle = new CutIsle(seed, cut);
        const int wide = 900;
        var lit = new byte[wide * wide];
        Parallel.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                Vector2 P(int a, int b) => new((a + 0.5f) / wide * 2f * isle.half - isle.half, isle.half - (b + 0.5f) / wide * 2f * isle.half);
                float h = isle.Ground(P(i, j)), e = isle.Ground(P(i + 1, j)), s = isle.Ground(P(i, j + 1));
                float c = 2f * isle.half / wide, slope = (e - h + s - h) / c;
                lit[j * wide + i] = (byte)Mathf.Clamp(h < 0f ? 25f + (h + 34f) : 90f + 110f * h / isle.peak + 35f * Mathf.Clamp(slope, -1f, 1f), 0f, 255f);
            }
        });
        using var f = File.Create(file);
        f.Write(System.Text.Encoding.ASCII.GetBytes($"P5 {wide} {wide} 255\n"));
        f.Write(lit);
        return 0;
    }

    float High(float x, float z) => rock.Drawn(x, z);

    void Vertex(Vector3 at, Vector3 way, float more, float kind) => vertices.AddRange(new[] { at.x + centre.x, at.y, at.z + centre.y, way.x, way.y, way.z, more, kind });

    void Ground()
    {
        uint first = (uint)(vertices.Count / 8);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
                Vertex(new Vector3(i * step - isle.half, heights[j * n + i], j * step - isle.half), new Vector3(-(heights[j * n + r] - heights[j * n + l]) / ((r - l) * step), 1f, -(heights[u * n + i] - heights[d * n + i]) / ((u - d) * step)).normalized, 0f, 0f);
            }
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int k = j * n + i;
                if (Mathf.Max(Mathf.Max(heights[k], heights[k + 1]), Mathf.Max(heights[k + n], heights[k + n + 1])) < -14f) continue;
                foreach (int t in new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 }) triangles.Add(first + (uint)t);
            }
    }

    void Rock(Vector3 eye)
    {
        var shown = new List<CliffKey>();
        void Take(CliffKey key)
        {
            var under = rock.Chunks.Under(key);
            if (under.Length > 0 && key.Away(eye) < rock.Chunks.Within(under[0]))
                foreach (var u in under) Take(u);
            else shown.Add(key);
        }
        foreach (var key in rock.Chunks.At(CliffKey.Coarsest)) Take(key);
        var pieces = new CliffPiece[shown.Count];
        LowWork.For(0, shown.Count, k => pieces[k] = rock.Piece(shown[k], out _));
        foreach (var piece in pieces)
        {
            uint first = (uint)(vertices.Count / 8);
            for (int k = 0; k < piece.rock.corners.Length; k++)
            {
                var c = piece.rock.corners[k];
                Vertex(c.at, piece.rock.Way(k), RealPeak.LookKept(c.look.r / 255f, c.look.g / 255f, c.look.b / 255f, c.look.a / 255f), RealPeak.Rock);
            }
            foreach (int t in piece.rock.tris) triangles.Add(first + (uint)t);
        }
    }

    float Slope(Vector2 p)
    {
        float e = Mathf.Max(step, 3f), x = High(p.x + e, p.y) - High(p.x - e, p.y), z = High(p.x, p.y + e) - High(p.x, p.y - e);
        return Mathf.Sqrt(x * x + z * z) / (2f * e);
    }

    float Wood(Vector2 p, float h)
    {
        float low = Mathf.Clamp01((isle.TopAt(p) - h - 8f) / 14f), clumps = Mathf.Clamp01(0.5f + 1.3f * isle.Lumps(p.x / 95f, 7f, p.y / 95f, 50) + 0.5f * isle.Lumps(p.x / 28f, 7f, p.y / 28f, 51));
        return Mathf.Clamp01((h - 3f) / 4f) * (1f - Mathf.Clamp01((Slope(p) - 0.95f) / 0.5f)) * Mathf.Lerp(0.55f * clumps, 0.55f + 0.45f * clumps, low);
    }

    static float Packed(Color c)
    {
        static int B(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        return B(c.r) * 65536 + B(c.g) * 256 + B(c.b);
    }

    void Trees(Vector3 eye)
    {
        const float apart = 6.5f;
        int m = Mathf.CeilToInt(isle.half / apart), wide = 2 * m + 1;
        Vector2 At(int i, int j) => new Vector2(i - m + 0.8f * Shaping.Unit(i, j, 1000), j - m + 0.8f * Shaping.Unit(i, j, 1001)) * apart;
        var stands = new float[wide * wide];
        LowWork.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var p = At(i, j);
                float h = High(p.x, p.y);
                bool grows = h > 2.8f && Mathf.Abs(p.x) < isle.half - 20f && Mathf.Abs(p.y) < isle.half - 20f && isle.ravine.Near(p).off > 2.6f && Shaping.Unit(i, j, 1002) < Wood(p, h) && !rock.Changed(p.x, p.y);
                stands[j * wide + i] = grows ? h : float.NaN;
            }
        });
        for (int k = 0; k < stands.Length; k++)
        {
            float h = stands[k];
            if (float.IsNaN(h)) continue;
            int i = k % wide, j = k / wide;
            var p = At(i, j);
            float U(int c) => Shaping.Unit(i, j, 1000 + c);
            float off = (new Vector3(p.x, h, p.y) - eye).magnitude;
            if (off < 7f) continue;
            var plant = U(3) < 0.5f ? Plant.Broadleaf : U(3) < 0.72f ? Plant.Dome : Plant.Spreading;
            float high = plant == Plant.Broadleaf ? Mathf.Lerp(8f, 15f, U(4)) : Mathf.Lerp(5f, 10f, U(4));
            Put(Shapes.Of(plant, plant is Plant.Tiers or Plant.Spreading ? (U(6) < 0.6f ? 0 : 1) : 0, off < 45f ? 0 : off < 170f ? 1 : 2), new Vector3(p.x, h - 0.4f, p.y), high, U(7) * 6.283f, (plant == Plant.Broadleaf ? new Color(3.5f, 3.4f, 2.4f) : new Color(1.8f, 1.75f, 1.25f)) * (0.75f + 0.5f * U(5)));
        }
    }

    void Put(Solid s, Vector3 foot, float high, float turn, Color tint)
    {
        float c = Mathf.Cos(turn), z = Mathf.Sin(turn);
        uint first = (uint)(vertices.Count / 8);
        for (int k = 0; k < s.at.Length; k++)
        {
            Vector3 v = s.at[k], m = s.normal[k];
            var col = s.colour[k];
            Vertex(foot + new Vector3(v.x * c + v.z * z, v.y, v.z * c - v.x * z) * high, new Vector3(m.x * c + m.z * z, m.y, m.z * c - m.x * z), Packed(new Color(col.r * tint.r, col.g * tint.g, col.b * tint.b)), s.leaf[k] ? 1f : 2f);
        }
        foreach (int t in s.tris) triangles.Add(first + (uint)t);
    }

    void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 way, float more, float kind)
    {
        uint first = (uint)(vertices.Count / 8);
        foreach (var p in new[] { a, b, c, d }) Vertex(p, way, more, kind);
        foreach (uint t in new uint[] { 0, 1, 2, 0, 2, 3 }) triangles.Add(first + t);
    }

    void Birds(Vector3 eye)
    {
        var white = Packed(new Color(0.75f, 0.74f, 0.7f));
        for (int k = 0; k < 420; k++)
        {
            float U(int c) => Shaping.Unit(k, isle.seed, 2000 + c);
            bool inside = k % 3 != 0;
            float v = (U(0) * 2f - 1f) * isle.longHalf * 0.95f, y = 14f + Mathf.Pow(U(1), 1.5f) * isle.high * 0.8f, w = isle.HalfWide(isle.MidAt(v, y) + (U(2) - 0.5f), v, y);
            var flat = inside ? isle.At(isle.MidAt(v, y) + (U(2) * 2f - 1f) * w * 0.7f, v) : IslandShape.Compass(U(3) * 360f) is var way ? way * (isle.ShoreAt(way) + 10f + 60f * U(4)) : default;
            var at = new Vector3(flat.x, y, flat.y);
            if (isle.Rock(at) > -1.5f || (at - eye).magnitude < 14f) continue;
            float turn = U(5) * 6.283f, beat = (U(6) - 0.3f) * 0.5f;
            Vector3 fore = new(Mathf.Sin(turn), 0f, Mathf.Cos(turn)), wing = new(fore.z, 0f, -fore.x);
            foreach (float s in new[] { -1f, 1f }) Quad(at + fore * 0.14f, at + wing * (0.65f * s) + Vector3.up * beat, at + wing * (0.6f * s) + Vector3.up * beat - fore * 0.12f, at - fore * 0.16f, Vector3.up, white, 2f);
            Quad(at + fore * 0.3f, at + Vector3.up * 0.08f, at - fore * 0.32f, at - Vector3.up * 0.08f, wing, white, 2f);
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

    void Person(Vector3 foot, float turn, Color shirt)
    {
        Box(foot, turn, new Vector3(0f, 0.42f, 0f), new Vector3(0.3f, 0.84f, 0.22f), new Color(0.12f, 0.1f, 0.07f));
        Box(foot, turn, new Vector3(0f, 1.12f, 0f), new Vector3(0.44f, 0.6f, 0.26f), shirt);
        Box(foot, turn, new Vector3(0f, 1.6f, 0f), new Vector3(0.22f, 0.26f, 0.22f), new Color(0.3f, 0.15f, 0.08f));
    }

    void Cairn()
    {
        var on = new Vector2(isle.stone.x, isle.stone.z) + isle.across * (isle.side * 5.4f) - isle.along * (Mathf.Sign(isle.stoneAt - isle.beachAt) * 6.3f);
        float y = isle.StandsOn(on, High(on.x, on.y)) - 0.05f;
        for (int k = 0; k < 7; k++)
        {
            float wide = 0.85f - 0.11f * k, tall = 0.2f - 0.012f * k;
            Box(new Vector3(on.x + 0.05f * Mathf.Sin(k * 2.1f), y, on.y + 0.05f * Mathf.Cos(k * 3.3f)), k * 47f, new Vector3(0f, 0.5f * tall, 0f), new Vector3(wide, tall, wide * 0.8f), new Color(0.31f, 0.2f, 0.14f) * (0.85f + 0.1f * (k % 3)));
            y += tall;
        }
    }

    static readonly Color Red = new(0.55f, 0.08f, 0.04f), Blue = new(0.05f, 0.16f, 0.38f);

    void Raft(Vector2 on, float turn)
    {
        Color wood = new(0.3f, 0.19f, 0.09f), cloth = new(0.82f, 0.74f, 0.55f);
        var at = new Vector3(on.x, 0.35f, on.y);
        for (int k = 0; k < 7; k++) Box(at, turn, new Vector3(-2f + 0.66f * k, 0f, 0.1f * (k % 2)), new Vector3(0.58f, 0.6f, 9f), wood * (0.8f + 0.1f * (k % 3)));
        Box(at, turn, new Vector3(0f, 4.4f, 0.8f), new Vector3(0.2f, 8.4f, 0.2f), wood);
        Box(at, turn, new Vector3(0.4f, 7.8f, 0.9f), new Vector3(5.6f, 0.14f, 0.14f), wood);
        Box(at, turn, new Vector3(0.4f, 5.2f, 1f), new Vector3(5.2f, 5f, 0.06f), cloth);
        float s = Mathf.Sin(turn * Mathf.Deg2Rad), c = Mathf.Cos(turn * Mathf.Deg2Rad);
        Vector3 On(float x, float z) => at + new Vector3(x * c + z * s, 0.3f, z * c - x * s);
        Person(On(1.2f, -3f), turn, Red);
        Person(On(-1.1f, -1.2f), turn, Blue);
    }

    struct Eye
    {
        public Vector3 at, to;
        public float fov;
        public Vector2 raft;
        public float raftTurn;
    }

    static Vector3 On(Vector2 p, float y) => new(p.x, y, p.y);

    Vector2 From(float bearing, float away)
    {
        var way = IslandShape.Compass(bearing);
        return way * (isle.ShoreAt(way) + away);
    }

    Eye Sees(string which)
    {
        float along = isle.bearing, home = new[] { along + CutPlaces.Turned, along - CutPlaces.Turned }.OrderByDescending(b => Mathf.Abs(Mathf.Cos(b * Mathf.Deg2Rad))).First();
        Eye Afar(float bearing, float away, float fov, float raftAway, float aside)
        {
            Vector2 at = From(bearing, away), way = IslandShape.Compass(bearing), r = From(bearing, raftAway) + new Vector2(way.y, -way.x) * aside;
            float d = at.magnitude;
            return new Eye { at = On(at, 2.6f), to = new Vector3(0f, 2.6f + d * Mathf.Tan(fov * 0.2f * Mathf.Deg2Rad), 0f), fov = fov, raft = r, raftTurn = bearing + 115f };
        }
        Vector2 In(float u, float v) => isle.At(isle.Mid(v) + u, v);
        float to = isle.stoneAt > isle.beachAt ? 1f : -1f;
        switch (which)
        {
            case "8": return Afar(home, 8000f, 11f, 7700f, 18f);
            case "3": return Afar(home + 24f, 3000f, 24f, 2850f, -26f);
            case "1": return Afar(home + 12f, 1000f, 48f, 880f, 34f);
            case "through":
                float best = along, y = 0.62f * isle.high;
                var open = Enumerable.Range(0, 400).Select(k => along - 20f + 0.1f * k).Where(a => isle.SeenThrough(a, y)).ToList();
                if (open.Count > 0) best = open[open.Count / 2];
                return Afar(best + (to > 0f ? 180f : 0f), 1500f, 34f, 1330f, 30f);
            case "landing":
                Vector2 inland = (isle.valleys[0].Along(isle.valleys[0].Length * 0.5f) - isle.landing).normalized, stood = isle.landing - inland * 62f;
                return new Eye { at = On(stood, 2.2f), to = On(isle.landing + inland * 200f, 58f), fov = 66f, raft = isle.landing - inland * 24f + new Vector2(inland.y, -inland.x) * 9f, raftTurn = IslandShape.Bearing(inland) };
            case "half":
                return new Eye { at = On(In(isle.side * 1f, isle.beachAt - to * 66f), 2.4f), to = On(In(-isle.side * 1f, isle.beachAt + to * 60f), 34f), fov = 74f, raft = In(isle.side * 7f, isle.beachAt - to * 8f), raftTurn = along + (to > 0f ? 0f : 180f) + isle.side * 40f };
            case "gap":
                return new Eye { at = On(In(0f, isle.stoneAt - to * 80f), 2.4f), to = On(In(0f, isle.stoneAt + to * 30f), 85f), fov = 84f, raft = In(0f, isle.stoneAt - to * 22f), raftTurn = along + (to > 0f ? 0f : 180f) };
            case "spot":
                var foot = new Vector2(isle.stone.x, isle.stone.z) + isle.across * (isle.side * 2.5f) - isle.along * (to * 5.6f);
                return new Eye { at = On(foot, isle.StandsOn(foot, High(foot.x, foot.y)) + 1.65f), to = On(In(0f, isle.stoneAt - to * 200f), 12f), fov = 84f, raft = In(0f, isle.beachAt + to * 45f), raftTurn = along };
            case "back":
                float end = -to * (isle.longHalf + 230f);
                return new Eye { at = On(isle.At(isle.Mid(end) + 30f, end), 2.6f), to = On(In(0f, -to * isle.longHalf * 0.8f), 92f), fov = 70f, raft = In(4f, -to * (isle.longHalf + 70f)), raftTurn = along + (to > 0f ? 180f : 0f) };
        }
        throw new ArgumentException(which);
    }

    public static int Write(string folder, int seed, float cut, string which, float x, float z)
    {
        var made = new CutDrawn(seed, cut, new Vector2(x, z));
        var isle = made.isle;
        var eye = made.Sees(which);
        made.Ground();
        made.Rock(eye.at);
        made.Trees(eye.at);
        made.Birds(eye.at);
        made.Raft(eye.raft, eye.raftTurn);
        made.Cairn();
        if (which == "spot") made.Person(On(new Vector2(isle.stone.x, isle.stone.z) - isle.across * (isle.side * 3.4f) - isle.along * (isle.stoneAt > isle.beachAt ? 5.8f : -5.8f), isle.stoneHigh), 30f, Red);
        Directory.CreateDirectory(folder);
        PeakDrawn.Raw(Path.Combine(folder, "land-vertices.bin"), made.vertices.ToArray());
        File.WriteAllBytes(Path.Combine(folder, "land-triangles.bin"), MemoryMarshal.AsBytes<uint>(made.triangles.ToArray()).ToArray());
        made.Pictures(folder);
        var beds = new float[Bed * Bed];
        float cell = made.side / Bed;
        Parallel.For(0, Bed, j =>
        {
            for (int i = 0; i < Bed; i++) beds[j * Bed + i] = made.High((i + 0.5f) * cell - isle.half, (j + 0.5f) * cell - isle.half);
        });
        var (cells, ways) = ShoreField.Make(beds, Bed, cell, true);
        PeakDrawn.Raw(Path.Combine(folder, "bed.f32"), PeakDrawn.Laid(cells));
        PeakDrawn.Raw(Path.Combine(folder, "ways.f32"), PeakDrawn.Laid(ways));
        var look = CutIslesHanded.LookOf(isle);
        var walls = new CutWallsPacked(isle);
        string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        string V(Vector4 v) => $"[{N(v.x)}, {N(v.y)}, {N(v.z)}, {N(v.w)}]";
        var way = eye.to - eye.at;
        float yaw = Mathf.Repeat(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 360f), pitch = Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg;
        File.WriteAllText(Path.Combine(folder, "land.json"), $"{{ \"triangles\": {made.triangles.Count}, \"cells\": {Cells}, \"mips\": 5, \"bed\": {Bed}, \"top\": {N(isle.peak + 50f)}, \"corner\": [{N(x - isle.half)}, {N(z - isle.half)}], \"side\": {N(made.side)}, \"x\": {N(x + eye.at.x)}, \"z\": {N(z + eye.at.z)}, \"eye\": {N(eye.at.y)}, \"yaw\": {N(yaw)}, \"pitch\": {N(pitch)}, \"fov\": {N(eye.fov)}, \"stone\": [{N(isle.tint.r * 0.75f)}, {N(isle.tint.g * 0.9f)}, {N(isle.tint.b * 1.1f)}, 0.1], \"stoneDark\": {V(look.dark)}, \"fire\": [0, 0, 0, 0], \"rock\": {{ \"_LandRockOld\": {V(look.old)}, \"_LandRockDark\": {V(look.dark)}, \"_LandRockFresh\": {V(look.fresh)}, \"_LandRockSoft\": {V(look.soft)}, \"_LandRockTurf\": {V(look.turf)} }}, \"sea\": {{ \"_SeaWallsAt\": {V(walls.At(new Vector2(x, z)))}, \"_SeaWallsBy\": {V(walls.by)}, \"_SeaWallsHigh\": {V(walls.high)}, \"_SeaWallsRock\": {V(walls.rock)}, \"_SeaWallsLine\": [{string.Join(", ", walls.line.SelectMany(o => new[] { N(o.x), N(o.y), N(o.z), N(o.w) }))}] }} }}\n");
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
                var p = new Vector2((i + 0.5f) * cell - isle.half, (j + 0.5f) * cell - isle.half);
                float h = High(p.x, p.y), wood = Wood(p, h), slope = Slope(p), dry = 0.5f + 0.5f * isle.Lumps(p.x / 60f, 0f, p.y / 60f, 33);
                var c = Color.Lerp(Color.Lerp(new Color(0.12f, 0.13f, 0.04f), new Color(0.23f, 0.2f, 0.085f), dry), new Color(0.07f, 0.095f, 0.03f), wood);
                if (h < 2.6f) c = new Color(0.36f, 0.23f, 0.14f);
                var (off, s) = isle.ravine.Near(p);
                bool trodden = off < 1.3f && h > 2.6f && h < isle.RavineFloor(s) + 2f;
                if (trodden) c = new Color(0.27f, 0.17f, 0.1f);
                int k = (j * Cells + i) * 4;
                (soft[k], soft[k + 1], soft[k + 2], soft[k + 3]) = (c.r, c.g, c.b, Mathf.Lerp(0.95f, 0.6f, wood));
                (cover[k], cover[k + 1], cover[k + 2], cover[k + 3]) = (Mathf.Clamp01((slope - 0.85f) / 0.6f) * (1f - 0.6f * wood), h < 2.6f ? 1f : 0f, 1f - wood, 0f);
            }
        });
        PeakDrawn.Halved(Path.Combine(folder, "soft.f32"), soft);
        PeakDrawn.Halved(Path.Combine(folder, "cover.f32"), cover);
    }
}
