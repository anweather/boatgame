// An island on a stem (brief 420) for the sea bench, the game's own: its ground as its plan holds it, its rock as StemCliffs cuts and streams it, its falls and birds (StemAir) by the game's own shaders, a stand-in wood true to size, set on the rock as the game sets it (Seated), hanging roots and ferns at the brim, and a raft of nine metres with two people. `stem-numbers <seed>`, `stem-outline <file> <seed> <turned>`, `stem-land <folder> <seed> <eye> <x> <z>`.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

public sealed class StemDrawn
{
    const int Cells = 1024, Bed = 512;

    readonly StemIsle isle;
    readonly float step, side;
    readonly int n;
    readonly float[] heights;
    readonly StemCliffs rock;
    readonly Vector2 centre;
    readonly List<float> vertices = new();
    readonly List<uint> triangles = new();

    StemDrawn(int seed, Vector2 centre)
    {
        this.centre = centre;
        isle = new StemIsle(seed);
        step = StemLand.Step(isle);
        var ground = new MadeGround(StemLand.Shape(isle), isle.half, step);
        n = IslandPlan.MakeSpireIsle(new SpireStood { ground = ground, half = isle.half, reach = isle.reach, step = step, peak = isle.peak }, 1).GridPoints(out step);
        side = isle.half * 2f;
        heights = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = ground.Shape(new Vector2(i * step - isle.half, j * step - isle.half), out _, out _, out _);
        });
        rock = new StemCliffs(isle, heights, n, step, isle.half);
    }

    public static int Numbers(int seed)
    {
        var made = new StemDrawn(seed, Vector2.zero);
        var isle = made.isle;
        Console.WriteLine($"{seed}: brim {isle.brim:0} m, stretched {isle.stretch:0.00}, land to {isle.reach:0}, ceiling {isle.low:0}, highest {isle.peak:0}, stem {isle.stem:0}, mouth {isle.mouth:0} after {isle.turns} turns, bay {isle.biteWide:0}, hole's edge {isle.Spot.y:0}, falls from {string.Join(" ", isle.lips.Select(l => l.at.y.ToString("0")))}");
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            var keys = made.rock.Chunks.At(level);
            if (level > CliffKey.Feet)
            {
                Console.WriteLine($"  {CliffKey.CellOf(level)} m: {keys.Count} pieces, made when near");
                continue;
            }
            var bytes = new long[keys.Count];
            var tris = new long[keys.Count];
            LowWork.For(0, keys.Count, k =>
            {
                var piece = made.rock.Piece(keys[k], out _);
                (bytes[k], tris[k]) = (piece.Bytes, piece.Triangles);
            });
            Console.WriteLine($"  {CliffKey.CellOf(level)} m: {keys.Count} pieces, {tris.Sum()} triangles, {bytes.Sum() / 1048576.0:0.0} MB");
        }
        Console.WriteLine($"  far off: {StemFar.Of(isle).tris.Length / 3} triangles; falls {StemAir.Water(isle).tris.Count / 3} triangles, {StemAir.Flying(isle).Count} birds");
        return 0;
    }

    void Vertex(Vector3 at, Vector3 way, float more, float kind) => vertices.AddRange(new[] { at.x + centre.x, at.y, at.z + centre.y, way.x, way.y, way.z, more, kind });

    void Sand()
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

    static float Packed(Color c)
    {
        static int B(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        return B(c.r) * 65536 + B(c.g) * 256 + B(c.b);
    }

    void Trees(Vector3 eye)
    {
        const float apart = 5.4f;
        int m = Mathf.CeilToInt(isle.reach / apart), wide = 2 * m + 1;
        var feet = new Vector3[wide * wide];
        LowWork.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var p = At(i - m, j - m, apart);
                var at = new Vector3(p.x, 0f, p.y);
                float glade = 0.5f + 0.5f * PeakRock.Noise(p.x / 46f, 0f, p.y / 46f, 341), rim = Mathf.Clamp01((isle.Inside(p) - 2f) / 26f), off = OnTrail(p);
                bool grows = isle.Inside(p) > 1.5f && off > 2.2f && Shaping.Unit(i, j, 1002) < Mathf.Lerp(0.35f, 0.97f, rim) * Mathf.Clamp01(1.7f - 1.1f * glade * glade) && rock.Seated(ref at);
                feet[j * wide + i] = grows ? at : Vector3.down * 99f;
            }
        });
        for (int j = 0; j < wide; j++)
            for (int i = 0; i < wide; i++)
            {
                var foot = feet[j * wide + i];
                if (foot.y < 0f) continue;
                float U(int k) => Shaping.Unit(i, j, 1000 + k);
                float off = (foot - eye).magnitude, rim = Mathf.Clamp01((isle.Inside(new Vector2(foot.x, foot.z)) - 2f) / 40f);
                if (off < 6f) continue;
                var plant = U(3) < 0.62f ? Plant.Broadleaf : U(3) < 0.8f ? Plant.Dome : U(3) < 0.9f ? Plant.Tiers : Plant.Spreading;
                float high = Mathf.Lerp(8f, 15f, U(4)) * Mathf.Lerp(0.5f, 1f, rim) * (plant == Plant.Broadleaf ? 1f : 0.72f);
                Put(Shapes.Of(plant, plant is Plant.Tiers or Plant.Spreading ? (U(6) < 0.6f ? 0 : 1) : 0, off < 45f ? 0 : off < 330f ? 1 : 2), foot - Vector3.up * 0.4f, high, U(7) * 6.283f, (plant == Plant.Broadleaf ? new Color(3.4f, 3.5f, 2.6f) : new Color(1.7f, 1.8f, 1.4f)) * (0.7f + 0.55f * U(5)));
            }
        Low(eye);
        Hanging(eye);
        for (int k = 0; k < 420; k++)
        {
            float U(int what) => Shaping.Unit(k, 9, 1300 + what);
            var q = isle.Bar + IslandShape.Compass(360f * U(0)) * (24f * Mathf.Sqrt(U(1)));
            float h = rock.Drawn(q.x, q.y), size = Mathf.Lerp(0.12f, 1.5f, Mathf.Pow(U(2), 4f));
            if (h < -0.4f || isle.Rock(new Vector3(q.x, h + 0.5f, q.y)) > 0f) continue;
            Put(Shapes.Of(Plant.Stone, 0, 0), new Vector3(q.x, h - 0.25f * size, q.y), size, 360f * U(3), new Color(1.15f, 0.95f, 0.7f) * (0.6f + 0.6f * U(4)));
        }
    }

    float OnTrail(Vector2 p)
    {
        float least = 99f;
        for (int k = 1; k < isle.trail.Count; k++)
        {
            Vector2 a = isle.trail[k - 1], ab = isle.trail[k] - a;
            least = Mathf.Min(least, (a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-4f)) - p).magnitude);
        }
        return least;
    }

    void Low(Vector3 eye)
    {
        const float apart = 1.5f, within = 75f;
        int m = Mathf.CeilToInt(within / apart), ei = Mathf.RoundToInt(eye.x / apart), ej = Mathf.RoundToInt(eye.z / apart);
        for (int j = ej - m; j <= ej + m; j++)
            for (int i = ei - m; i <= ei + m; i++)
            {
                float U(int k) => Shaping.Unit(i, j, 1100 + k);
                var p = new Vector2(i + 0.8f * U(0), j + 0.8f * U(1)) * apart;
                var at = new Vector3(p.x, 0f, p.y);
                if (isle.Inside(p) < 2f || OnTrail(p) < 0.8f || U(2) > 0.75f) continue;
                if (isle.Open(p, 2f))
                {
                    if (p.magnitude < StemIsle.ShaftIn + StemIsle.LedgeWide + 1f || (p - isle.hole).magnitude < StemIsle.HoleWide + 1f) continue;
                    at.y = isle.FloorAt(p, isle.Top(p) + 4f);
                    if (at.y < isle.mouth * 0.8f || rock.Out(at, 0.7f).y < 0.7f) continue;
                }
                else if (!rock.Seated(ref at)) continue;
                float off = (at - eye).magnitude;
                if (off < 1.5f || off > within) continue;
                var plant = U(3) < 0.5f ? Plant.Fern : U(3) < 0.86f ? Plant.Tuft : Plant.Bush;
                Put(Shapes.Of(plant, 0, off < 14f ? 0 : 1), at - Vector3.up * 0.05f, plant == Plant.Tuft ? Mathf.Lerp(0.25f, 0.6f, U(4)) : Mathf.Lerp(0.5f, 1.3f, U(4)), U(7) * 6.283f, new Color(1.6f, 1.8f, 1.2f) * (0.7f + 0.5f * U(5)));
            }
    }

    void Hanging(Vector3 eye)
    {
        for (int k = 0; k < 2600; k++)
        {
            float U(int what) => Shaping.Unit(k, isle.seed, 1200 + what);
            bool byHole = k % 9 == 0;
            var way = IslandShape.Compass(360f * U(0));
            Vector2 q;
            float top;
            if (byHole)
            {
                q = isle.hole + way * (StemIsle.HoleWide + 5f);
                while ((q - isle.hole).magnitude > 4f && isle.Rock(new Vector3(q.x, isle.low + 8f, q.y)) > 0f) q -= way * 0.3f;
                top = Mathf.Lerp(isle.low * 0.8f, isle.holeTop - 8f, U(1));
                while ((q - isle.hole).magnitude < 22f && isle.Rock(new Vector3(q.x, top, q.y)) <= 0f) q += way * 0.2f;
            }
            else
            {
                float off = isle.reach + 12f;
                top = isle.low + Mathf.Lerp(3f, isle.thick - 2f, U(1));
                while (off > isle.stem && isle.Rock(new Vector3(way.x * off, top, way.y * off)) <= 0f) off -= 0.5f;
                q = way * (off + 0.4f);
                if (off < isle.stem + 30f) continue;
            }
            var at = new Vector3(q.x, top, q.y);
            float away = (at - eye).magnitude, high = Mathf.Lerp(2.5f, 15f, U(3) * U(3));
            if (away > 700f) continue;
            var side_ = new Vector3(-way.y, 0f, way.x);
            var green = new Color(0.075f, 0.12f, 0.035f) * (0.6f + 0.7f * U(4));
            for (int r = 0; r < 4; r++)
            {
                float across = (r - 1.5f) * 0.55f + 0.4f * Shaping.Unit(k, r, 1230), long_ = high * (0.4f + 0.6f * Shaping.Unit(k, r, 1231)), thick = r == 0 ? 0.05f : 0.16f;
                Vector3 a = at + side_ * across, b = a - Vector3.up * long_ + side_ * (0.5f * (Shaping.Unit(k, r, 1232) - 0.5f));
                Quad(a - side_ * thick, a + side_ * thick, b + side_ * (thick * 0.4f), b - side_ * (thick * 0.4f), new Vector3(way.x, 0.3f, way.y).normalized, Packed(r == 0 ? new Color(0.16f, 0.11f, 0.07f) : green), r == 0 ? 2f : 1f);
            }
            if (away < 420f) Put(Shapes.Of(U(5) < 0.6f ? Plant.Fern : Plant.Bush, 0, away < 40f ? 0 : 1), at + new Vector3(way.x, -0.2f, way.y) * 0.2f, Mathf.Lerp(0.7f, 1.8f, U(6)), U(7) * 6.283f, new Color(1.6f, 1.9f, 1.2f) * (0.7f + 0.5f * U(8)));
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

    static readonly Color Red = new(0.55f, 0.08f, 0.04f), Blue = new(0.05f, 0.16f, 0.38f), Skin = new(0.3f, 0.15f, 0.08f);

    void Person(Vector3 feet, float turn, Color coat)
    {
        for (int leg = -1; leg <= 1; leg += 2) Box(feet, turn, new Vector3(0.1f * leg, 0.42f, 0.05f * leg), new Vector3(0.15f, 0.84f, 0.17f), coat * 0.5f);
        Box(feet, turn, new Vector3(0f, 1.12f, 0f), new Vector3(0.42f, 0.6f, 0.25f), coat);
        for (int arm = -1; arm <= 1; arm += 2) Box(feet, turn, new Vector3(0.27f * arm, 1.08f, 0.04f), new Vector3(0.11f, 0.6f, 0.13f), coat * 0.85f);
        Box(feet, turn, new Vector3(0f, 1.57f, 0f), new Vector3(0.19f, 0.24f, 0.21f), Skin);
    }

    void Raft(Vector3 at, float turn, bool sail)
    {
        Color wood = new(0.3f, 0.19f, 0.09f), cloth = new(0.82f, 0.74f, 0.55f);
        at.y = 0.25f;
        for (int k = 0; k < 9; k++) Box(at, turn, new Vector3((k - 4f) * 0.51f, 0f, 0.25f * (k % 3)), new Vector3(0.47f, 0.47f, 8.6f), wood * (0.8f + 0.05f * (k * 5 % 9)));
        for (int k = 0; k < 4; k++) Box(at, turn, new Vector3(0f, 0.32f, -3.3f + 2.2f * k), new Vector3(4.6f, 0.16f, 0.22f), wood * 0.8f);
        Box(at, turn, new Vector3(0f, 4.4f, 0.8f), new Vector3(0.18f, 8.4f, 0.18f), wood);
        Box(at, turn, new Vector3(0.2f, 7.8f, 0.95f), new Vector3(5.4f, 0.13f, 0.13f), wood);
        if (sail) Box(at, turn, new Vector3(0.2f, 5.2f, 1.0f), new Vector3(5f, 5f, 0.05f), cloth);
        else Box(at, turn, new Vector3(0.2f, 7.55f, 0.95f), new Vector3(5f, 0.42f, 0.42f), cloth);
        float s = Mathf.Sin(turn * Mathf.Deg2Rad), c = Mathf.Cos(turn * Mathf.Deg2Rad);
        Vector3 On(float x, float z) => at + new Vector3(x * c + z * s, 0.25f, z * c - x * s);
        Person(On(1.2f, -3f), turn, Red);
        Person(On(-1.1f, -1.2f), turn + 40f, Blue);
    }

    (Vector3 at, Vector3 to, float fov) Eye(string which)
    {
        Vector3 On(Vector2 way, float off, float y) => new(way.x * off, y, way.y * off);
        Vector2 crack = isle.crackWay, bay = IslandShape.Compass(isle.biteBearing), aside = new(-crack.y, crack.x);
        var show = (crack + 0.55f * bay).normalized;
        float turn = isle.crackBearing;
        switch (which)
        {
            case "8": return (On(show, 8000f, 6f), new Vector3(0f, 150f, 0f), 13f);
            case "3": return (On(show, 3000f, 5f), new Vector3(0f, 135f, 0f), 24f);
            case "1":
                Raft(On(show, isle.reach + 330f, 0f) + new Vector3(show.y, 0f, -show.x) * 70f, turn + 180f, true);
                return (On(show, isle.reach + 700f, 4f), new Vector3(0f, 118f, 0f), 50f);
            case "under":
                Raft(isle.Moored + new Vector3(crack.x, 0f, crack.y) * 26f, turn + 200f, true);
                return (On(crack, isle.stem + 150f, 3.2f) + On(aside, -isle.handed * 60f, 0f), On(crack, isle.stem * 0.6f, 30f), 80f);
            case "landing":
                Raft(isle.Moored, turn + 150f, false);
                return (On(crack, isle.stem + 92f, 2.6f) + On(aside, isle.handed * 22f, 0f), On(crack, isle.stem * 0.5f, 22f), 72f);
            case "half":
            {
                float falls = isle.crackBearing + 100f * isle.handed;
                int k = 3 + (isle.way.Count - 3) * 36 / 100;
                for (int c = k; c < k + 40; c++)
                    if (Mathf.Abs(Mathf.DeltaAngle(IslandShape.Bearing(new Vector2(isle.way[c].x, isle.way[c].z)), falls - 75f * isle.handed)) < Mathf.Abs(Mathf.DeltaAngle(IslandShape.Bearing(new Vector2(isle.way[k].x, isle.way[k].z)), falls - 75f * isle.handed))) k = c;
                Vector3 at = isle.way[k], across = isle.way[k + 20];
                Person(isle.way[k + 13] + Vector3.up * 0.1f, 200f, Red);
                Person(isle.way[k + 17] + Vector3.up * 0.1f, 230f, Blue);
                return (new Vector3(at.x * 0.78f, at.y + 1.65f, at.z * 0.78f), across - Vector3.up * 3f, 90f);
            }
            case "up":
                Raft(On(crack, 1f, 0f), turn, false);
                return (On(-crack, 5f, StemIsle.ShoreHigh + 1.65f), new Vector3(crack.x * 1.5f, isle.mouth, crack.y * 1.5f), 92f);
            case "wood":
            {
                Vector2 from = isle.trail[1], to = isle.trail[5];
                Person(new Vector3(isle.trail[4].x, isle.FloorAt(isle.trail[4], isle.mouth + 20f), isle.trail[4].y), 30f, Blue);
                return (new Vector3(from.x, isle.FloorAt(from, isle.mouth + 20f) + 1.65f, from.y), new Vector3(to.x, isle.mouth + 5f, to.y), 74f);
            }
            case "spot":
            {
                Raft(isle.Moored, turn + 30f, false);
                var at = isle.Spot;
                var in_ = new Vector3(isle.hole.x - at.x, 0f, isle.hole.y - at.z).normalized;
                Person(isle.Moored + new Vector3(0f, -9f, 0f), 0f, Red);
                return (at + Vector3.up * 1.5f + in_ * 0.6f, isle.Moored + in_ * 2f, 62f);
            }
            case "back":
            {
                Raft(On(crack, isle.stem + 105f, 0f) + On(aside, -isle.handed * 16f, 0f), turn + 20f, true);
                return (On(crack, isle.stem + 12f, 5.5f) + On(aside, isle.handed * 26f, 0f), On(crack, isle.reach + 60f, 18f) - On(aside, isle.handed * 40f, 0f), 78f);
            }
            case "brim":
            {
                var l = isle.lips[0];
                var q = new Vector2(l.at.x, l.at.z) - l.outward * 9f + new Vector2(-l.outward.y, l.outward.x) * 26f;
                Raft(new Vector3(l.at.x + l.outward.x * 190f, 0f, l.at.z + l.outward.y * 190f), turn, true);
                var by = q + l.outward * 5f - new Vector2(-l.outward.y, l.outward.x) * 7f;
                Person(new Vector3(by.x, isle.FloorAt(by, isle.Top(by) + 6f), by.y), 40f, Red);
                return (new Vector3(q.x, isle.FloorAt(q, isle.Top(q) + 6f) + 1.65f, q.y), new Vector3(l.at.x + l.outward.x * 40f, l.at.y - 22f, l.at.z + l.outward.y * 40f), 74f);
            }
            default: throw new ArgumentException(which);
        }
    }

    void Blown(string folder, string name, float[] all, int[] tris)
    {
        PeakDrawn.Raw(Path.Combine(folder, $"falls-{name}-vertices.bin"), all);
        File.WriteAllBytes(Path.Combine(folder, $"falls-{name}-triangles.bin"), MemoryMarshal.AsBytes<int>(tris).ToArray());
    }

    (int blown, int birds) Air(string folder)
    {
        var water = StemAir.Water(isle);
        var all = new List<float>();
        void Four(Vector4 v) => all.AddRange(new[] { v.x, v.y, v.z, v.w });
        for (int k = 0; k < water.at.Count; k++)
        {
            all.AddRange(new[] { water.at[k].x + centre.x, water.at[k].y, water.at[k].z + centre.y, water.outward[k].x, water.outward[k].y, water.outward[k].z });
            Four(water.corner[k]);
            Four(water.more[k]);
        }
        Blown(folder, "blown", all.ToArray(), water.tris.ToArray());
        var birds = CliffBirds.Laid(StemAir.Flying(isle));
        all.Clear();
        for (int k = 0; k < birds.middle.Length; k++)
        {
            all.AddRange(new[] { birds.middle[k].x + centre.x, birds.middle[k].y, birds.middle[k].z + centre.y, birds.outward[k].x, birds.outward[k].y, birds.outward[k].z, birds.corner[k].x, birds.corner[k].y, 0f, 0f });
            Four(birds.ring[k]);
        }
        Blown(folder, "birds", all.ToArray(), birds.tris);
        return (water.tris.Count, birds.tris.Length);
    }

    public static int Write(string folder, int seed, string which, float x, float z)
    {
        var made = new StemDrawn(seed, new Vector2(x, z));
        var isle = made.isle;
        var eye = made.Eye(which);
        made.Sand();
        made.Rock(eye.at);
        made.Trees(eye.at);
        Directory.CreateDirectory(folder);
        var (blown, birds) = made.Air(folder);
        PeakDrawn.Raw(Path.Combine(folder, "land-vertices.bin"), made.vertices.ToArray());
        File.WriteAllBytes(Path.Combine(folder, "land-triangles.bin"), MemoryMarshal.AsBytes<uint>(made.triangles.ToArray()).ToArray());
        made.Pictures(folder);
        var beds = new float[Bed * Bed];
        float cell = made.side / Bed;
        Parallel.For(0, Bed, j =>
        {
            for (int i = 0; i < Bed; i++)
            {
                float px = (i + 0.5f) * cell - isle.half, pz = (j + 0.5f) * cell - isle.half, bed = made.rock.Drawn(px, pz);
                beds[j * Bed + i] = isle.Rock(new Vector3(px, 0.5f, pz)) > 0f ? Mathf.Max(bed, 3f) : bed;
            }
        });
        var (cells, ways) = ShoreField.Make(beds, Bed, cell, true);
        PeakDrawn.Raw(Path.Combine(folder, "bed.f32"), PeakDrawn.Laid(cells));
        PeakDrawn.Raw(Path.Combine(folder, "ways.f32"), PeakDrawn.Laid(ways));
        string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        string C(Vector4 c) => $"[{N(c.x)}, {N(c.y)}, {N(c.z)}, 1]";
        var look = CliffLook.Stem;
        var way = eye.to - eye.at;
        float yaw = Mathf.Repeat(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 360f), pitch = Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg;
        File.WriteAllText(Path.Combine(folder, "land.json"), $"{{ \"triangles\": {made.triangles.Count}, \"falls\": {{ \"blown\": {blown}, \"birds\": {birds} }}, \"cells\": {Cells}, \"mips\": 5, \"bed\": {Bed}, \"top\": {N(isle.peak + 40f)}, \"corner\": [{N(x - isle.half)}, {N(z - isle.half)}], \"side\": {N(made.side)}, \"x\": {N(x + eye.at.x)}, \"z\": {N(z + eye.at.z)}, \"eye\": {N(eye.at.y)}, \"yaw\": {N(yaw)}, \"pitch\": {N(pitch)}, \"fov\": {N(eye.fov)}, \"stone\": {C(look.old)}, \"stoneDark\": {C(look.dark)}, \"fire\": [0, 0, 0, 0], \"rock\": {{ \"_LandRockOld\": {C(look.old)}, \"_LandRockDark\": {C(look.dark)}, \"_LandRockFresh\": {C(look.fresh)}, \"_LandRockSoft\": {C(look.soft)}, \"_LandRockTurf\": {C(look.turf)} }} }}\n");
        return 0;
    }

    public static int Outline(string file, int seed, float turned)
    {
        var made = new StemDrawn(seed, Vector2.zero);
        made.Sand();
        made.Rock(new Vector3(1e5f, 0f, 1e5f));
        SpiresDrawn.Shown(file, made.vertices, made.triangles, made.side, made.isle.peak, IslandShape.Compass(made.isle.crackBearing + turned));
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
                float h = rock.Drawn((i + 0.5f) * cell - isle.half, (j + 0.5f) * cell - isle.half);
                int k = (j * Cells + i) * 4;
                (soft[k], soft[k + 1], soft[k + 2], soft[k + 3]) = (0.74f, 0.65f, 0.5f, isle.Inside(new Vector2((i + 0.5f) * cell - isle.half, (j + 0.5f) * cell - isle.half)) > 0f ? 0.55f : 0.95f);
                (cover[k], cover[k + 1], cover[k + 2], cover[k + 3]) = (0f, h < 2.6f ? 1f : 0f, 1f, 0f);
            }
        });
        PeakDrawn.Halved(Path.Combine(folder, "soft.f32"), soft);
        PeakDrawn.Halved(Path.Combine(folder, "cover.f32"), cover);
    }
}
