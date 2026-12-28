// An island of pools (brief 419) for the sea bench, the game's own: its ground as its plan holds it, its stone as PoolCliffs cuts it, its water, a wood of trees 8 to 15 m high, gulls no larger than life, a raft of nine metres with two people and two more on the steps for a measure. `pools <seed>` prints its numbers; `pools-land <folder> <seed> <eye> <x> <z>` writes what is drawn for one eye (8, 3, 1, landing, half, spot, back, up, or east,up,north,yaw,pitch,fov); `pools-map <file.ppm> <seed>` its stone from above in a few seconds.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

public sealed class PoolsDrawn
{
    const int Cells = 1024, Bed = 512;
    const float StoneKind = 13f, WaterKind = 14f, VeilKind = 15f;

    readonly PoolIsle isle;
    readonly MadeGround ground;
    readonly PoolCliffs rock;
    readonly float step, side;
    readonly int n;
    readonly float[] heights;
    readonly Vector2 centre;
    readonly List<float> vertices = new();
    readonly List<uint> triangles = new();

    PoolsDrawn(int seed, Vector2 centre)
    {
        this.centre = centre;
        isle = new PoolIsle(seed);
        step = PoolLand.Step(isle);
        ground = new MadeGround(PoolLand.Shape(isle), isle.half, step);
        n = IslandPlan.MakeSpireIsle(new SpireStood { ground = ground, half = isle.half, reach = isle.reach, step = step, peak = isle.peak }, 1).GridPoints(out step);
        side = isle.half * 2f;
        heights = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = ground.Shape(new Vector2(i * step - isle.half, j * step - isle.half), out _, out _, out _);
        });
        rock = new PoolCliffs(isle, heights, n, step, isle.half);
    }

    public static int Numbers(int seed)
    {
        var isle = new PoolIsle(seed);
        var made = new PoolsDrawn(seed, Vector2.zero);
        float highest = made.heights.Max();
        Console.WriteLine($"pools {seed}: land to {isle.reach:0} m, highest {highest:0} m, source {isle.head:0} m high, facing {isle.facing:0}, spread {isle.spread:0}, dry {isle.dry:0.00}, rust {isle.rust:0.00}; {isle.basins.Count} basins ({isle.basins.Count(b => b.Wet)} with water), 2r {isle.basins.Min(b => 2f * b.round):0.0} to {isle.basins.Max(b => 2f * b.round):0.0} m");
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            var keys = made.rock.Chunks.At(level);
            var some = level == CliffKey.Finest ? keys.Where((_, k) => k % 10 == 0).ToArray() : keys.ToArray();
            var pieces = new CliffPiece[some.Length];
            LowWork.For(0, some.Length, k => pieces[k] = made.rock.Piece(some[k], out _));
            float share = some.Length / (float)keys.Count;
            Console.WriteLine($"  fineness {level}: {keys.Count} pieces, {pieces.Sum(p => (long)p.Triangles) / share:0} triangles, {pieces.Sum(p => (long)p.Bytes) / share / 1048576f:0.0} MB, most corners {pieces.Max(p => p.rock.corners.Length)}");
        }
        return 0;
    }

    void Vertex(Vector3 at, Vector3 way, float more, float kind) => vertices.AddRange(new[] { at.x + centre.x, at.y, at.z + centre.y, way.x, way.y, way.z, more, kind });

    float Top(Vector2 p) => rock.TopAt(p.x, p.y);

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

    void Stone(Vector3 eye, float finer)
    {
        var shown = new List<CliffKey>();
        void Take(CliffKey key)
        {
            var under = rock.Chunks.Under(key);
            if (under.Length > 0 && key.Away(eye) < rock.Chunks.Within(under[0]) * finer)
                foreach (var u in under) Take(u);
            else shown.Add(key);
        }
        foreach (var key in rock.Chunks.At(CliffKey.Coarsest)) Take(key);
        var pieces = new CliffPiece[shown.Count];
        LowWork.For(0, shown.Count, k => pieces[k] = rock.Piece(shown[k], out _));
        foreach (var piece in pieces)
        {
            uint first = (uint)(vertices.Count / 8);
            float Mark(int k) => Mathf.Round(piece.rock.corners[k].look.g / 17f) + 16f * Mathf.Round(piece.rock.corners[k].look.r / 17f) + 256f * (piece.rock.corners[k].look.b / 64);
            void Corner(int k, float mark) => Vertex(piece.rock.corners[k].at, piece.rock.Way(k), mark + 0.9f * piece.rock.corners[k].look.a / 255f, StoneKind);
            for (int k = 0; k < piece.rock.corners.Length; k++) Corner(k, Mark(k));
            for (int t = 0; t < piece.rock.tris.Length; t += 3)
            {
                int a = piece.rock.tris[t], b = piece.rock.tris[t + 1], c = piece.rock.tris[t + 2];
                if (Mark(a) == Mark(b) && Mark(a) == Mark(c)) triangles.AddRange(new[] { first + (uint)a, first + (uint)b, first + (uint)c });
                else
                    foreach (int k in new[] { a, b, c })
                    {
                        triangles.Add((uint)(vertices.Count / 8));
                        Corner(k, Mark(a));
                    }
            }
        }
        var water = new PoolStone[isle.basins.Count];
        LowWork.For(0, water.Length, k =>
        {
            var b = isle.basins[k];
            water[k] = new PoolStone();
            water[k].Water(isle, b, (new Vector3(b.at.x, b.level, b.at.y) - eye).magnitude < 260f * finer ? 2 : 0);
        });
        foreach (var w in water)
        {
            uint first = (uint)(vertices.Count / 8);
            foreach (var c in w.corners) Vertex(c.at, Vector3.up, 8f * Mathf.Round(15f * c.old) + Mathf.Clamp(c.wet, 0f, 7f), WaterKind);
            foreach (int t in w.tris) triangles.Add(first + (uint)t);
        }
        var veils = new PoolStone[isle.basins.Count];
        LowWork.For(0, veils.Length, k =>
        {
            var b = isle.basins[k];
            veils[k] = new PoolStone();
            veils[k].Veils(isle, b);
        });
        foreach (var w in veils)
        {
            uint first = (uint)(vertices.Count / 8);
            foreach (var c in w.corners) Vertex(c.at, new Vector3(0f, c.fallen, 0f), c.across, VeilKind);
            foreach (int t in w.tris) triangles.Add(first + (uint)t);
        }
    }

    void FromFar()
    {
        var far = PoolFar.Of(isle);
        uint first = (uint)(vertices.Count / 8);
        for (int k = 0; k < far.at.Length; k++) Vertex(far.at[k], far.ways[k], Packed(far.colours[k]), 2f);
        foreach (int t in far.tris) triangles.Add(first + (uint)t);
    }

    static float Packed(Color c)
    {
        static int B(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        return B(c.r) * 65536 + B(c.g) * 256 + B(c.b);
    }

    float Slope(Vector2 p)
    {
        const float e = 3f;
        float x = rock.Drawn(p.x + e, p.y) - rock.Drawn(p.x - e, p.y), z = rock.Drawn(p.x, p.y + e) - rock.Drawn(p.x, p.y - e);
        return Mathf.Sqrt(x * x + z * z) / (2f * e);
    }

    float Wood(Vector2 p, float h, float slope)
    {
        float open = 0.5f + 0.5f * isle.Noise(p.x / 70f, 0f, p.y / 70f, 31);
        return Mathf.Clamp01((h - 2.5f) / 5f) * (1f - Mathf.Clamp01((slope - 1.9f) / 0.8f)) * Mathf.Clamp01(1.25f - 0.7f * Mathf.Clamp01((h / isle.peak + 0.5f * open - 0.95f) / 0.25f));
    }

    void Trees(Vector3 eye)
    {
        const float apart = 5.6f;
        int m = Mathf.CeilToInt(isle.reach / apart), wide = 2 * m + 1;
        var tops = new float[wide * wide];
        LowWork.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var p = At(i - m, j - m, apart);
                float h = rock.Drawn(p.x, p.y);
                tops[j * wide + i] = h > 2f && isle.Fan(p) < -5f && Shaping.Unit(i - m, j - m, 1002) < Wood(p, h, Slope(p)) && !rock.Changed(p.x, p.y) ? h : float.NaN;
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
                if (off < 9f) continue;
                var plant = U(3) < 0.55f ? Plant.Broadleaf : U(3) < 0.8f ? Plant.Dome : U(3) < 0.92f ? Plant.Tiers : Plant.Spreading;
                float high = plant == Plant.Broadleaf ? Mathf.Lerp(10f, 15f, U(4)) : Mathf.Lerp(8f, 11.5f, U(4));
                Put(Shapes.Of(plant, plant is Plant.Tiers or Plant.Spreading ? (U(6) < 0.6f ? 0 : 1) : 0, off < 45f ? 0 : off < 330f ? 1 : 2), new Vector3(p.x, top - 0.5f, p.y), high, U(7) * 6.283f, (plant == Plant.Broadleaf ? new Color(2.9f, 3.1f, 2.2f) : new Color(1.45f, 1.6f, 1.15f)) * (0.72f + 0.5f * U(5)));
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

    void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 way, float more, float kind)
    {
        uint first = (uint)(vertices.Count / 8);
        foreach (var p in new[] { a, b, c, d }) Vertex(p, way, more, kind);
        foreach (uint t in new uint[] { 0, 1, 2, 0, 2, 3 }) triangles.Add(first + t);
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

    static readonly Color Skin = new(0.3f, 0.15f, 0.08f), Red = new(0.55f, 0.08f, 0.04f), Blue = new(0.05f, 0.16f, 0.38f);

    void Person(Vector3 foot, float turn, Color cloth)
    {
        Box(foot, turn, new Vector3(-0.11f, 0.42f, 0f), new Vector3(0.15f, 0.84f, 0.17f), Skin);
        Box(foot, turn, new Vector3(0.11f, 0.42f, 0f), new Vector3(0.15f, 0.84f, 0.17f), Skin);
        Box(foot, turn, new Vector3(0f, 1.08f, 0f), new Vector3(0.42f, 0.62f, 0.24f), cloth);
        Box(foot, turn, new Vector3(-0.28f, 1.05f, 0f), new Vector3(0.1f, 0.62f, 0.12f), Skin);
        Box(foot, turn, new Vector3(0.28f, 1.05f, 0f), new Vector3(0.1f, 0.62f, 0.12f), Skin);
        Box(foot, turn, new Vector3(0f, 1.55f, 0f), new Vector3(0.2f, 0.26f, 0.22f), Skin);
    }

    void Raft(Vector2 on, float turn)
    {
        var at = new Vector3(on.x, 0.35f, on.y);
        Color wood = new(0.3f, 0.19f, 0.09f), cloth = new(0.82f, 0.74f, 0.55f);
        for (int k = 0; k < 7; k++) Box(at, turn, new Vector3(-1.95f + 0.65f * k, 0f, 0.25f * (k % 2)), new Vector3(0.58f, 0.6f, 8.6f), wood * (0.8f + 0.07f * k));
        Box(at, turn, new Vector3(0f, 4.4f, 0.8f), new Vector3(0.2f, 8.4f, 0.2f), wood);
        Box(at, turn, new Vector3(0.4f, 7.8f, 0.9f), new Vector3(5.6f, 0.14f, 0.14f), wood);
        for (int k = 0; k < 6; k++) Box(at, turn, new Vector3(0.4f, 3.1f + 0.84f * k, 0.95f - 0.09f * (k - 2.5f) * (k - 2.5f)), new Vector3(5.2f, 0.86f, 0.05f), cloth);
        var c = new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));
        Person(at + new Vector3(1.2f * c.x - 3f * c.y, 0.3f, -1.2f * c.y - 3f * c.x), turn, Red);
        Person(at + new Vector3(-1.1f * c.x - 1.2f * c.y, 0.3f, 1.1f * c.y - 1.2f * c.x), turn, Blue);
    }

    void Gulls(Vector3 eye)
    {
        for (int flock = 0; flock < 3; flock++)
        {
            float V(int k) => Seeded.Plan(isle.seed, 43000 + 97 * flock + k);
            var over = isle.source + isle.way * Mathf.Lerp(60f, 0.8f * isle.reach, V(1)) + isle.across * (240f * (V(2) - 0.5f));
            for (int k = 0; k < 13; k++)
            {
                float W(int c) => Seeded.Plan(isle.seed, 44000 + 97 * flock + 7 * k + c);
                var p = over + new Vector2(W(1) - 0.5f, W(2) - 0.5f) * 90f;
                var at = new Vector3(p.x, Mathf.Max(Top(p), 0f) + 9f + 30f * W(3), p.y);
                if ((at - eye).magnitude < 12f) continue;
                float turn = 360f * W(4), lift = Mathf.Lerp(-0.1f, 0.42f, W(5));
                var ahead = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
                var right = Quaternion.Euler(0f, turn, 0f) * Vector3.right;
                float white = Packed(new Color(0.75f, 0.76f, 0.78f)), dark = Packed(new Color(0.32f, 0.34f, 0.37f));
                foreach (float s in new[] { -1f, 1f })
                {
                    Vector3 mid = at + right * (0.32f * s) + Vector3.up * (0.32f * lift), tip = at + right * (0.68f * s) + Vector3.up * (0.2f * lift) - ahead * 0.14f;
                    Quad(at + ahead * 0.09f, mid + ahead * 0.1f, mid - ahead * 0.07f, at - ahead * 0.09f, Vector3.up, white, 2f);
                    Quad(mid + ahead * 0.1f, tip + ahead * 0.02f, tip - ahead * 0.02f, mid - ahead * 0.07f, Vector3.up, dark, 2f);
                }
                Quad(at + ahead * 0.26f, at + right * 0.06f, at - ahead * 0.24f, at - right * 0.06f, Vector3.up, white, 2f);
            }
        }
    }

    (Vector3 at, float yaw, float pitch, float fov) Eye(string which)
    {
        float Toward(Vector2 from, Vector2 to) => IslandShape.Bearing(to - from);
        var seaward = isle.facing + 9f;
        if (which.Contains(','))
        {
            var v = Array.ConvertAll(which.Split(','), s => float.Parse(s, CultureInfo.InvariantCulture));
            var p = new Vector2(v[0], v[2]);
            return (new Vector3(v[0], Top(p) + v[1], v[2]), v[3], v[4], v[5]);
        }
        if (which is "8" or "3" or "1")
        {
            float km = float.Parse(which) * 1000f;
            var at = IslandShape.Compass(which == "1" ? isle.facing + 14f : seaward) * (isle.reach + km);
            var to = isle.source * 0.4f;
            float fov = which == "8" ? 13f : which == "3" ? 26f : 48f;
            return (new Vector3(at.x, 3.2f, at.y), Toward(at, to), which == "8" ? 1.4f : which == "3" ? 3f : 6f, fov);
        }
        if (which == "landing")
        {
            var at = isle.landing + (isle.landing.normalized * 26f);
            return (new Vector3(at.x, 2.1f, at.y), Toward(at, Vector2.Lerp(isle.source, isle.source + isle.way * isle.reach * 0.72f, 0.86f)), 9f, 72f);
        }
        if (which == "half")
        {
            var b = isle.basins.Where(b => b.Wet && b.round > 8f).OrderBy(b => Mathf.Abs(b.level - 0.45f * isle.head) + 0.1f * Mathf.Abs(Vector2.Dot(b.at - isle.source, isle.across))).First();
            var at = b.at + b.Way(-0.9f) * (b.Edge(-0.9f) - 0.1f);
            return (new Vector3(at.x, b.level + 1.7f, at.y), b.facing * Mathf.Rad2Deg + 62f, -13f, 76f);
        }
        if (which == "row")
        {
            var at = isle.drip.at + isle.drip.faces * 1.75f + isle.drip.along * 0.5f;
            return (new Vector3(at.x, isle.drip.ground + 1.5f, at.y), Toward(at, isle.drip.at), 1f, 66f);
        }
        if (which == "beach")
        {
            var b = isle.basins.First(b => b.salt == 12);
            var at = isle.landing;
            return (new Vector3(at.x, Top(at) + 1.65f, at.y), Toward(at, b.at), -6f, 78f);
        }
        if (which == "wall")
        {
            var b = isle.basins.Where(b => b.Wet && b.round > 9f && !b.hangs && b.level < 0.75f * isle.head && b.level > 0.2f * isle.head).OrderBy(b => -isle.Wet(b.at + b.Way(3.1f) * 14f)).First();
            var at = b.at + b.Way(0f) * (b.Edge(0f) - 0.5f);
            return (new Vector3(at.x, b.level + 1.5f, at.y), b.facing * Mathf.Rad2Deg + 180f, 9f, 74f);
        }
        if (which == "spot")
        {
            var at = isle.last.at + isle.way * 1f;
            return (new Vector3(at.x, isle.head + 1.35f, at.y), isle.facing, -5.5f, 66f);
        }
        if (which == "back")
        {
            var from = isle.source + isle.way * 26f - isle.across * 25f;
            return (new Vector3(from.x, Mathf.Max(Top(from) + 1.65f, isle.head + 13f), from.y), isle.facing + 6f, -19f, 74f);
        }
        var back = isle.last.at + isle.way * 9f + isle.across * 3f;
        return (new Vector3(back.x, isle.head + 1.3f, back.y), Toward(back, isle.source - isle.way * 20f), 15f, 74f);
    }

    public static int Write(string folder, int seed, string which, float x, float z)
    {
        var made = new PoolsDrawn(seed, new Vector2(x, z));
        var isle = made.isle;
        var (eye, yaw, pitch, fov) = made.Eye(which);
        made.Ground();
        if (which is "8" or "3") made.FromFar();
        else made.Stone(eye, 2.2f);
        made.Trees(eye);
        made.Gulls(eye);
        var by = isle.landing.normalized;
        made.Raft(isle.landing + by * 45f, isle.landingBearing + 200f);
        if (which is "8" or "3" or "1") made.Raft(new Vector2(eye.x, eye.z) + IslandShape.Compass(yaw + 0.22f * fov) * (which == "1" ? 70f : which == "3" ? 170f : 330f), yaw + 25f);
        var wet = isle.basins.Where(b => b.Wet && b.round > 5f && b != isle.last).ToList();
        for (int k = 0; k < 4; k++)
        {
            var b = wet.Where(b => Mathf.Abs(b.level - isle.head * (0.12f + 0.24f * k)) < 0.12f * isle.head).OrderBy(b => (b.at - isle.source - isle.across * (30f - 25f * k)).sqrMagnitude).FirstOrDefault();
            if (b == null) continue;
            var p = b.at + b.Way(0.4f * k - 0.5f) * (b.Edge(0.4f * k - 0.5f) - 0.25f);
            made.Person(new Vector3(p.x, b.Rim - 0.03f, p.y), 100f * k, k % 2 == 0 ? Red : Blue);
        }
        if (which == "spot")
        {
            float turned = Mathf.DeltaAngle(isle.last.facing * Mathf.Rad2Deg, isle.facing) * Mathf.Deg2Rad + 0.42f;
            var p = isle.last.at + isle.last.Way(turned) * (isle.last.Edge(turned) - 0.2f);
            made.Person(new Vector3(p.x, isle.last.Rim - 0.03f, p.y), isle.facing + 30f, Red);
        }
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
                var p = new Vector2((i + 0.5f) * cell - isle.half, (j + 0.5f) * cell - isle.half);
                beds[j * Bed + i] = Mathf.Max(made.rock.Drawn(p.x, p.y), isle.Fan(p) > 0f && isle.Inland(p) > -3f ? made.Top(p) : -99f);
            }
        });
        var (cells, ways) = ShoreField.Make(beds, Bed, cell, true);
        PeakDrawn.Raw(Path.Combine(folder, "bed.f32"), PeakDrawn.Laid(cells));
        PeakDrawn.Raw(Path.Combine(folder, "ways.f32"), PeakDrawn.Laid(ways));
        string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        string look = "\"_LandRockOld\": [0.36, 0.34, 0.3, 1], \"_LandRockDark\": [0.1, 0.097, 0.09, 1], \"_LandRockFresh\": [0.55, 0.52, 0.46, 1], \"_LandRockSoft\": [0.42, 0.33, 0.2, 1], \"_LandRockTurf\": [0.075, 0.1, 0.03, 1]";
        File.WriteAllText(Path.Combine(folder, "land.json"), $"{{ \"triangles\": {made.triangles.Count}, \"cells\": {Cells}, \"mips\": 5, \"bed\": {Bed}, \"top\": {N(isle.peak + 60f)}, \"corner\": [{N(x - isle.half)}, {N(z - isle.half)}], \"side\": {N(made.side)}, \"x\": {N(x + eye.x)}, \"z\": {N(z + eye.z)}, \"eye\": {N(eye.y)}, \"yaw\": {N(Mathf.Repeat(yaw, 360f))}, \"pitch\": {N(pitch)}, \"fov\": {N(fov)}, \"stone\": [0.36, 0.34, 0.3, 0.3], \"stoneDark\": [0.14, 0.135, 0.12, 1], \"fire\": [0, 0, 0, 0], \"rock\": {{ {look} }} }}\n");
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
                float h = rock.Drawn(p.x, p.y), slope = Slope(p), wood = Wood(p, h, slope), edge = isle.Fan(p);
                var c = Color.Lerp(new Color(0.15f, 0.145f, 0.055f), new Color(0.045f, 0.075f, 0.022f), wood) * (1f + 0.3f * isle.Noise(p.x / 60f, 0f, p.y / 60f, 33));
                c = Color.Lerp(c, new Color(0.62f, 0.57f, 0.46f), Mathf.Clamp01((2.6f - h) / 0.8f));
                c = Color.Lerp(c, new Color(0.3f, 0.28f, 0.22f), Mathf.Clamp01((edge + 9f) / 9f));
                int k = (j * Cells + i) * 4;
                (soft[k], soft[k + 1], soft[k + 2], soft[k + 3]) = (c.r, c.g, c.b, Mathf.Lerp(0.95f, 0.5f, wood));
                (cover[k], cover[k + 1], cover[k + 2], cover[k + 3]) = (Mathf.Clamp01((slope - 1.6f) / 0.6f), h < 2.4f ? 1f : 0f, 1f - wood, 0f);
            }
        });
        PeakDrawn.Halved(Path.Combine(folder, "soft.f32"), soft);
        PeakDrawn.Halved(Path.Combine(folder, "cover.f32"), cover);
    }

    public static int Map(string file, int seed)
    {
        var isle = new PoolIsle(seed);
        const int wide = 1100;
        float cell = isle.half * 1.9f / wide;
        var lit = new byte[wide * wide * 3];
        Parallel.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var p = new Vector2((i - wide / 2) * cell, (wide / 2 - j) * cell);
                float h = isle.Top(p), e = Mathf.Max(cell, 0.8f), dx = isle.Top(p + Vector2.right * e) - isle.Top(p - Vector2.right * e), dz = isle.Top(p + Vector2.up * e) - isle.Top(p - Vector2.up * e);
                var way = new Vector3(-dx, 2f * e, -dz).normalized;
                float light = 0.25f + 0.9f * Mathf.Clamp01(way.x * -0.5f + way.y * 0.65f + way.z * 0.55f);
                bool water = isle.Water(p, out float level);
                var c = h < 0f ? new Color(0.1f, 0.3f, 0.45f) : water ? new Color(0.35f, 0.8f, 0.82f) : isle.Fan(p) > -8f ? Color.Lerp(new Color(0.55f, 0.5f, 0.45f), new Color(0.98f, 0.93f, 0.82f), isle.Wet(p) * 1.4f) * light : new Color(0.3f, 0.45f, 0.2f) * light;
                if (isle.AnyCrag(p) && isle.Crag(new Vector3(p.x, h + 4f, p.y)) > 0f) c = new Color(0.45f, 0.42f, 0.4f);
                if ((p - isle.landing).magnitude < 6f) c = new Color(1f, 0f, 0f);
                int k = (j * wide + i) * 3;
                (lit[k], lit[k + 1], lit[k + 2]) = ((byte)(255f * Mathf.Clamp01(c.r)), (byte)(255f * Mathf.Clamp01(c.g)), (byte)(255f * Mathf.Clamp01(c.b)));
            }
        });
        using var f = File.Create(file);
        f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {wide} {wide} 255\n"));
        f.Write(lit);
        return 0;
    }
}
