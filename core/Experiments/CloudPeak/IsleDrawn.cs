// One island laid in layers for the sea bench, whatever its kind (ILayeredIsle, briefs 421 and 441): its ground as its plan holds it, its walls as CutCliffs cuts them, coarse far off and fine by the eye, and the stand-ins to measure by: birds of 1.3 m across their wings, people, a raft of nine metres. CutDrawn and TiltDrawn lay their own trees, eyes and ground colours on it.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

public abstract class IsleDrawn
{
    protected const int Cells = 1024, Bed = 768;

    public readonly CutCliffs rock;
    protected readonly float step, side;
    protected readonly int n;
    protected readonly float[] heights;
    protected readonly Vector2 centre;
    protected readonly List<float> vertices = new();
    protected readonly List<uint> triangles = new();
    readonly ILayeredIsle isle;
    readonly Color tint;

    protected IsleDrawn(ILayeredIsle isle, IslandShape shape, float grid, float reach, Color tint, Vector2 centre)
    {
        (this.isle, this.tint, this.centre) = (isle, tint, centre);
        var ground = new MadeGround(shape, isle.Half, grid);
        n = IslandPlan.MakeSpireIsle(new SpireStood { ground = ground, half = isle.Half, reach = reach, step = grid, peak = isle.Highest }, 1).GridPoints(out step);
        side = isle.Half * 2f;
        heights = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = ground.Shape(new Vector2(i * step - isle.Half, j * step - isle.Half), out _, out _, out _);
        });
        rock = new CutCliffs(isle, heights, n, step, isle.Half);
    }

    protected static string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
    protected static string V(Vector4 v) => $"[{N(v.x)}, {N(v.y)}, {N(v.z)}, {N(v.w)}]";

    protected abstract void Pictures(string folder);

    protected virtual float BareRound => 0.18f;

    protected float High(float x, float z) => rock.Drawn(x, z);

    protected void Vertex(Vector3 at, Vector3 way, float more, float kind) => vertices.AddRange(new[] { at.x + centre.x, at.y, at.z + centre.y, way.x, way.y, way.z, more, kind });

    protected void Ground()
    {
        uint first = (uint)(vertices.Count / 8);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
                Vertex(new Vector3(i * step - isle.Half, heights[j * n + i], j * step - isle.Half), new Vector3(-(heights[j * n + r] - heights[j * n + l]) / ((r - l) * step), 1f, -(heights[u * n + i] - heights[d * n + i]) / ((u - d) * step)).normalized, 0f, 0f);
            }
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int k = j * n + i;
                if (Mathf.Max(Mathf.Max(heights[k], heights[k + 1]), Mathf.Max(heights[k + n], heights[k + n + 1])) < -14f) continue;
                foreach (int t in new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 }) triangles.Add(first + (uint)t);
            }
    }

    protected void Rock(Vector3 eye)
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

    protected float Slope(Vector2 p)
    {
        float e = Mathf.Max(step, 3f), x = High(p.x + e, p.y) - High(p.x - e, p.y), z = High(p.x, p.y + e) - High(p.x, p.y - e);
        return Mathf.Sqrt(x * x + z * z) / (2f * e);
    }

    protected static float Packed(Color c)
    {
        static int B(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        return B(c.r) * 65536 + B(c.g) * 256 + B(c.b);
    }

    protected void Put(Solid s, Vector3 foot, float high, float turn, Color tint)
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

    protected void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 way, float more, float kind)
    {
        uint first = (uint)(vertices.Count / 8);
        foreach (var p in new[] { a, b, c, d }) Vertex(p, way, more, kind);
        foreach (uint t in new uint[] { 0, 1, 2, 0, 2, 3 }) triangles.Add(first + t);
    }

    protected void Bird(Vector3 at, float turn, float beat, float colour)
    {
        Vector3 fore = new(Mathf.Sin(turn), 0f, Mathf.Cos(turn)), wing = new(fore.z, 0f, -fore.x);
        foreach (float s in new[] { -1f, 1f }) Quad(at + fore * 0.14f, at + wing * (0.65f * s) + Vector3.up * beat, at + wing * (0.6f * s) + Vector3.up * beat - fore * 0.12f, at - fore * 0.16f, Vector3.up, colour, 2f);
        Quad(at + fore * 0.3f, at + Vector3.up * 0.08f, at - fore * 0.32f, at - Vector3.up * 0.08f, wing, colour, 2f);
    }

    protected void Box(Vector3 foot, float turn, Vector3 middle, Vector3 size, Color colour)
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

    protected void Person(Vector3 foot, float turn, Color shirt)
    {
        Box(foot, turn, new Vector3(0f, 0.42f, 0f), new Vector3(0.3f, 0.84f, 0.22f), new Color(0.12f, 0.1f, 0.07f));
        Box(foot, turn, new Vector3(0f, 1.12f, 0f), new Vector3(0.44f, 0.6f, 0.26f), shirt);
        Box(foot, turn, new Vector3(0f, 1.6f, 0f), new Vector3(0.22f, 0.26f, 0.22f), new Color(0.3f, 0.15f, 0.08f));
    }

    protected static readonly Color Red = new(0.55f, 0.08f, 0.04f), Blue = new(0.05f, 0.16f, 0.38f);

    protected void Raft(Vector2 on, float turn)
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

    protected struct Eye
    {
        public Vector3 at, to;
        public float fov;
        public Vector2 raft;
        public float raftTurn;
    }

    protected static Vector3 On(Vector2 p, float y) => new(p.x, y, p.y);

    protected void Kept(string folder, Eye eye, string more = "")
    {
        Directory.CreateDirectory(folder);
        PeakDrawn.Raw(Path.Combine(folder, "land-vertices.bin"), vertices.ToArray());
        File.WriteAllBytes(Path.Combine(folder, "land-triangles.bin"), MemoryMarshal.AsBytes<uint>(triangles.ToArray()).ToArray());
        Pictures(folder);
        var beds = new float[Bed * Bed];
        float cell = side / Bed;
        Parallel.For(0, Bed, j =>
        {
            for (int i = 0; i < Bed; i++) beds[j * Bed + i] = High((i + 0.5f) * cell - isle.Half, (j + 0.5f) * cell - isle.Half);
        });
        var (cells, ways) = ShoreField.Make(beds, Bed, cell, true);
        PeakDrawn.Raw(Path.Combine(folder, "bed.f32"), PeakDrawn.Laid(cells));
        PeakDrawn.Raw(Path.Combine(folder, "ways.f32"), PeakDrawn.Laid(ways));
        var look = isle.Look;
        var way = eye.to - eye.at;
        float yaw = Mathf.Repeat(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 360f), pitch = Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg;
        File.WriteAllText(Path.Combine(folder, "land.json"), $"{{ \"triangles\": {triangles.Count}, \"cells\": {Cells}, \"mips\": 5, \"bed\": {Bed}, \"top\": {N(isle.Highest + 50f)}, \"corner\": [{N(centre.x - isle.Half)}, {N(centre.y - isle.Half)}], \"side\": {N(side)}, \"bareRound\": {N(BareRound)}, \"x\": {N(centre.x + eye.at.x)}, \"z\": {N(centre.y + eye.at.z)}, \"eye\": {N(eye.at.y)}, \"yaw\": {N(yaw)}, \"pitch\": {N(pitch)}, \"fov\": {N(eye.fov)}, \"stone\": [{N(tint.r * 0.75f)}, {N(tint.g * 0.9f)}, {N(tint.b * 1.1f)}, 0.1], \"stoneDark\": {V(look.dark)}, \"fire\": [0, 0, 0, 0], \"rock\": {{ \"_LandRockOld\": {V(look.old)}, \"_LandRockDark\": {V(look.dark)}, \"_LandRockFresh\": {V(look.fresh)}, \"_LandRockSoft\": {V(look.soft)}, \"_LandRockTurf\": {V(look.turf)} }}{more} }}\n");
    }

    public static void Lit(string file, float half, float peak, Func<Vector2, float> ground, int wide = 900)
    {
        var lit = new byte[wide * wide];
        Parallel.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                Vector2 P(int a, int b) => new((a + 0.5f) / wide * 2f * half - half, half - (b + 0.5f) / wide * 2f * half);
                float h = ground(P(i, j)), e = ground(P(i + 1, j)), s = ground(P(i, j + 1));
                float c = 2f * half / wide, slope = (e - h + s - h) / c;
                lit[j * wide + i] = (byte)Mathf.Clamp(h < 0f ? 25f + (h + 34f) : 90f + 110f * h / peak + 35f * Mathf.Clamp(slope, -1f, 1f), 0f, 255f);
            }
        });
        using var f = File.Create(file);
        f.Write(System.Text.Encoding.ASCII.GetBytes($"P5 {wide} {wide} 255\n"));
        f.Write(lit);
    }
}
