using System;
using System.Collections.Generic;
using UnityEngine;

// The forest island's old shrine on the ledge beside the waterfall (B154; GLOSSARY: shrine): five carved stone panels on a low plinth, read left to right as the song's first verse in pictures (a village, a great storm's tower over it, canoes leaving, a star they follow, an island beyond), facing out over the crossing toward the home island; half fallen (a panel leaning, the capstone and a pillar down), mossed and gripped by roots; its stones, carving and roots in the island's own frame (from its middle), fixed by the plan alone (D2).
public sealed class OldShrine
{
    public sealed class Piece
    {
        public readonly List<Vector3> at = new(), normal = new();
        public readonly List<Vector2> uv = new();
        public readonly List<int> tris = new();

        public void Face(Vector3 a, Vector3 b, Vector3 c, float uvScale = 0.6f)
        {
            var n = Vector3.Cross(b - a, c - a).normalized;
            var u = Mathf.Abs(n.y) > 0.7f ? Vector3.right : Vector3.Cross(Vector3.up, n).normalized;
            var v = Vector3.Cross(n, u);
            foreach (var p in new[] { a, b, c })
            {
                tris.Add(at.Count);
                at.Add(p);
                normal.Add(n);
                uv.Add(new Vector2(Vector3.Dot(p, u), Vector3.Dot(p, v)) * uvScale);
            }
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Face(a, b, c);
            Face(a, c, d);
        }

        public void Box(Stone s)
        {
            var c = new Vector3[8];
            for (int i = 0; i < 8; i++)
                c[i] = s.at + s.turn * Vector3.Scale(s.size * 0.5f, new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f, (i & 4) == 0 ? -1f : 1f));
            Quad(c[0], c[2], c[3], c[1]);
            Quad(c[4], c[5], c[7], c[6]);
            Quad(c[0], c[1], c[5], c[4]);
            Quad(c[2], c[6], c[7], c[3]);
            Quad(c[0], c[4], c[6], c[2]);
            Quad(c[1], c[3], c[7], c[5]);
        }
    }

    public struct Stone
    {
        public Vector3 at, size;
        public Quaternion turn;
        public bool fallen;

        public Vector3 Top => at + turn * new Vector3(0f, size.y * 0.5f, 0f);
    }

    public sealed class Panel
    {
        public Stone stone;
        public int picture;
    }

    public const int Pictures = 5, Across = 60, Up = 80;
    public const float PanelWide = 0.9f, PanelHigh = 1.2f, PanelThick = 0.22f, PanelsApart = 1.02f, Carved = 0.03f;
    public const float PlinthHigh = 0.35f, PlinthDeep = 0.8f, Back = 1.6f, Sunk = 0.08f, MostOffHome = 70f, Eye = 1.7f;
    public const float RootThick = 0.055f;

    public readonly List<Stone> stones = new();
    public readonly List<Panel> panels = new();
    public readonly List<List<Vector3>> roots = new();
    public readonly Piece stone = new(), carving = new(), moss = new(), root = new();
    public Vector2 at, outward, readerRight;
    public float level;

    Vector2 centre;

    Vector3 Local(Vector2 xz, float y) => new(xz.x - centre.x, y, xz.y - centre.y);

    public static Vector2 OutwardFrom(IslandPlan plan, Vector2 home)
    {
        var t = plan.tall;
        var down = -t.FallsWay;
        var toHome = (home - t.shrineLedge).normalized;
        var best = down;
        float bestScore = float.MaxValue;
        for (float a = -MostOffHome; a <= MostOffHome + 0.01f; a += 5f)
        {
            var way = Turned(down, a);
            float rises = Rises(plan, way);
            float score = Vector2.Angle(way, toHome) + Mathf.Max(0f, rises + 1f) * 1000f;
            if (score < bestScore)
            {
                bestScore = score;
                best = way;
            }
        }
        return best;
    }

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float a = degrees * Mathf.Deg2Rad;
        return new Vector2(v.x * Mathf.Cos(a) - v.y * Mathf.Sin(a), v.x * Mathf.Sin(a) + v.y * Mathf.Cos(a));
    }

    public static float Rises(IslandPlan plan, Vector2 way)
    {
        float eye = plan.tall.shrineLevel + Eye, most = float.MinValue;
        for (float d = Back + 8f; d < plan.half * 1.5f; d += 4f)
            most = Mathf.Max(most, Mathf.Atan2(plan.Height(plan.tall.shrineLedge + way * d) - eye, d) * Mathf.Rad2Deg);
        return most;
    }

    public static OldShrine Of(IslandPlan plan, Func<Vector2, float> drawn)
    {
        var t = plan.tall;
        var s = new OldShrine { centre = plan.centre, at = t.shrineLedge, level = t.shrineLevel };
        s.outward = t.shrineOutward;
        s.readerRight = new Vector2(-s.outward.y, s.outward.x);
        s.Lay(plan.seed, drawn);
        s.Shape();
        return s;
    }

    float yaw;

    float U(int seed, int i) => Seeded.Shrine(seed * 7919 + 154, i);

    Vector2 Place(float right, float forward) => at + readerRight * right + outward * forward;

    Stone Put(Vector2 xz, float foot, Vector3 size, float turnYaw, float pitch, float roll, bool fallen = false)
    {
        var turn = Quaternion.Euler(0f, yaw + turnYaw, 0f) * Quaternion.Euler(pitch, 0f, roll);
        var up = turn * new Vector3(0f, size.y * 0.5f, 0f);
        return new Stone { at = Local(xz, foot) + new Vector3(0f, Mathf.Abs(up.y), 0f), size = size, turn = turn, fallen = fallen };
    }

    void Lay(int seed, Func<Vector2, float> drawn)
    {
        yaw = Mathf.Atan2(outward.x, outward.y) * Mathf.Rad2Deg;
        float Ground(Vector2 xz) => drawn(xz) - Sunk;
        float row = (Pictures - 1) * PanelsApart;
        int blocks = 6;
        for (int i = 0; i < blocks; i++)
        {
            float x = -row * 0.5f - 0.6f + (i + 0.5f) * (row + 1.2f) / blocks;
            bool off = i == blocks - 1;
            var xz = Place(x + (off ? 0.5f : 0f), -Back + (off ? 1.3f : 0f));
            var size = new Vector3((row + 1.2f) / blocks * Mathf.Lerp(0.9f, 1.04f, U(seed, i)), PlinthHigh * Mathf.Lerp(0.92f, 1.08f, U(seed, 10 + i)), PlinthDeep * Mathf.Lerp(0.9f, 1.05f, U(seed, 20 + i)));
            stones.Add(Put(xz, Ground(xz), size, off ? 24f : (U(seed, 30 + i) - 0.5f) * 5f, off ? 14f : (U(seed, 40 + i) - 0.5f) * 3f, off ? -9f : (U(seed, 50 + i) - 0.5f) * 3f, off));
        }
        for (int p = 0; p < Pictures; p++)
        {
            float x = (p - (Pictures - 1) * 0.5f) * PanelsApart;
            var xz = Place(x, -Back - PlinthDeep * 0.12f);
            float pitch = p == 3 ? -17f : p == 4 ? 5f : (U(seed, 60 + p) - 0.5f) * 3f;
            var size = new Vector3(PanelWide, PanelHigh, PanelThick);
            var panel = Put(xz, Ground(xz) + Sunk + PlinthHigh, size, (U(seed, 70 + p) - 0.5f) * 4f, pitch, (U(seed, 80 + p) - 0.5f) * 3f, p == 3);
            panels.Add(new Panel { stone = panel, picture = p });
        }
        var capOn = Place(-1.5f * PanelsApart, -Back - PlinthDeep * 0.12f);
        stones.Add(Put(capOn, Ground(capOn) + Sunk + PlinthHigh + PanelHigh + 0.02f, new Vector3(PanelsApart * 2f + 0.2f, 0.28f, 0.34f), (U(seed, 90) - 0.5f) * 3f, 0f, 2f));
        var capDown = Place(0.9f, 0.6f);
        stones.Add(Put(capDown, Ground(capDown), new Vector3(PanelsApart * 2.6f, 0.3f, 0.36f), 28f + U(seed, 91) * 10f, 0f, 4f, true));
        var pillarUp = Place(-row * 0.5f - 0.95f, -Back);
        stones.Add(Put(pillarUp, Ground(pillarUp), new Vector3(0.42f, 2.05f, 0.42f), (U(seed, 92) - 0.5f) * 6f, (U(seed, 93) - 0.5f) * 4f, 3f));
        var pillarLow = Place(row * 0.5f + 0.95f, -Back);
        stones.Add(Put(pillarLow, Ground(pillarLow), new Vector3(0.44f, 0.7f, 0.44f), 10f, 4f, -6f));
        var pillarDown = Place(row * 0.5f + 1.3f, 0.3f);
        stones.Add(Put(pillarDown, Ground(pillarDown), new Vector3(0.4f, 1.2f, 0.4f), 75f, 90f, 0f, true));
        for (int i = 0; i < 7; i++)
        {
            var xz = Place(Mathf.Lerp(-3.2f, 3.2f, (i + U(seed, 100 + i)) / 7f), Mathf.Lerp(-0.6f, 2.2f, U(seed, 110 + i)));
            float r = Mathf.Lerp(0.18f, 0.36f, U(seed, 120 + i));
            stones.Add(Put(xz, Ground(xz) + Sunk * 0.5f, new Vector3(r * 1.3f, r * 0.7f, r), U(seed, 130 + i) * 180f, (U(seed, 140 + i) - 0.5f) * 25f, (U(seed, 150 + i) - 0.5f) * 25f, true));
        }
        float face = -Back - PlinthDeep * 0.12f + PanelThick * 0.5f;
        float plinthFront = -Back + PlinthDeep * 0.5f;
        for (int k = 0; k < 7; k++)
        {
            float x = k < 4 ? (k - 1.5f) * PanelsApart : (k - 5f) * PanelsApart * 1.6f + (U(seed, 160 + k) - 0.5f) * 0.3f;
            float top = PlinthHigh + PanelHigh + (k == 0 || k == 1 ? 0.3f : 0.02f);
            float lean = (U(seed, 170 + k) - 0.5f) * 0.12f;
            var line = new List<Vector3>();
            var behind = Place(x + (U(seed, 180 + k) - 0.5f) * 0.8f, -Back - 2.4f - U(seed, 190 + k));
            line.Add(Local(behind, drawn(behind) - 0.25f));
            var back = Place(x + lean, face - PanelThick - 0.1f);
            line.Add(Local(back, level + top + 0.06f));
            var over = Place(x + lean, face + RootThick * 0.6f);
            line.Add(Local(over, level + top - 0.02f));
            var mid = Place(x - lean, face + RootThick * 0.7f);
            line.Add(Local(mid, level + PlinthHigh + PanelHigh * 0.45f));
            var sill = Place(x + lean * 2f, face + 0.12f);
            line.Add(Local(sill, level + PlinthHigh + RootThick * 0.4f));
            var edge = Place(x + lean * 3f + (U(seed, 200 + k) - 0.5f) * 0.3f, plinthFront + 0.02f);
            line.Add(Local(edge, level + PlinthHigh));
            var foot = Place(x + lean * 4f + (U(seed, 210 + k) - 0.5f) * 0.6f, plinthFront + 0.35f + U(seed, 220 + k) * 0.5f);
            line.Add(Local(foot, drawn(foot) - 0.08f));
            roots.Add(line);
        }
    }

    void Shape()
    {
        foreach (var s in stones) stone.Box(s);
        foreach (var p in panels) Slab(p);
        foreach (var s in stones)
            if (!s.fallen || s.size.y < 0.6f) Cap(s);
        foreach (var p in panels) Cap(p.stone);
        foreach (var line in roots) Tube(line);
    }

    void Cap(Stone s)
    {
        var c = new Stone { at = s.Top + s.turn * new Vector3(0f, 0.018f, 0f), size = new Vector3(s.size.x * 0.92f, 0.04f, s.size.z * 0.86f), turn = s.turn };
        moss.Box(c);
    }

    void Slab(Panel p)
    {
        var s = p.stone;
        Vector3 P(float x, float y, float z) => s.at + s.turn * new Vector3(x, y, z);
        float w = s.size.x * 0.5f, h = s.size.y * 0.5f, d = s.size.z * 0.5f;
        stone.Quad(P(-w, -h, -d), P(-w, h, -d), P(w, h, -d), P(w, -h, -d));
        stone.Quad(P(-w, h, -d), P(-w, h, d), P(w, h, d), P(w, h, -d));
        stone.Quad(P(-w, -h, -d), P(w, -h, -d), P(w, -h, d), P(-w, -h, d));
        stone.Quad(P(-w, -h, -d), P(-w, -h, d), P(-w, h, d), P(-w, h, -d));
        stone.Quad(P(w, -h, -d), P(w, h, -d), P(w, h, d), P(w, -h, d));
        int first = carving.at.Count;
        var height = new float[(Across + 1) * (Up + 1)];
        for (int j = 0; j <= Up; j++)
            for (int i = 0; i <= Across; i++)
            {
                bool rim = i == 0 || j == 0 || i == Across || j == Up;
                height[j * (Across + 1) + i] = rim ? 0f : -Carved * ShrinePictures.Relief(p.picture, 1f - (float)i / Across, (float)j / Up);
            }
        float cellX = s.size.x / Across, cellY = s.size.y / Up;
        for (int j = 0; j <= Up; j++)
            for (int i = 0; i <= Across; i++)
            {
                float H(int a, int b) => height[Mathf.Clamp(b, 0, Up) * (Across + 1) + Mathf.Clamp(a, 0, Across)];
                float x = -w + i * cellX, y = -h + j * cellY;
                carving.at.Add(P(x, y, d + H(i, j)));
                var n = new Vector3(-(H(i + 1, j) - H(i - 1, j)) / (2f * cellX), -(H(i, j + 1) - H(i, j - 1)) / (2f * cellY), 1f).normalized;
                carving.normal.Add(s.turn * n);
                carving.uv.Add(new Vector2((p.picture + 1f - (float)i / Across) / Pictures, (float)j / Up));
            }
        for (int j = 0; j < Up; j++)
            for (int i = 0; i < Across; i++)
            {
                int a = first + j * (Across + 1) + i, b = a + 1, c = a + Across + 1, e = c + 1;
                carving.tris.AddRange(new[] { a, b, e, a, e, c });
            }
    }

    void Tube(List<Vector3> line)
    {
        const int sides = 6, per = 5;
        var pts = new List<Vector3>();
        for (int k = 0; k + 1 < line.Count; k++)
            for (int m = 0; m < per; m++)
            {
                float f = (float)m / per;
                var a = line[Mathf.Max(k - 1, 0)];
                var b = line[k];
                var c = line[k + 1];
                var e = line[Mathf.Min(k + 2, line.Count - 1)];
                pts.Add(0.5f * (2f * b + (-a + c) * f + (2f * a - 5f * b + 4f * c - e) * f * f + (-a + 3f * b - 3f * c + e) * f * f * f));
            }
        pts.Add(line[line.Count - 1]);
        int first = root.at.Count;
        for (int k = 0; k < pts.Count; k++)
        {
            var along = (pts[Mathf.Min(k + 1, pts.Count - 1)] - pts[Mathf.Max(k - 1, 0)]).normalized;
            var side = Vector3.Cross(along, Mathf.Abs(along.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            var up = Vector3.Cross(side, along);
            float r = Mathf.Lerp(RootThick, RootThick * 0.3f, (float)k / (pts.Count - 1));
            for (int i = 0; i <= sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides;
                var n = side * Mathf.Cos(a) + up * Mathf.Sin(a);
                root.at.Add(pts[k] + n * r);
                root.normal.Add(n);
                root.uv.Add(new Vector2((float)i / sides, k * 0.25f));
            }
        }
        for (int k = 0; k + 1 < pts.Count; k++)
            for (int i = 0; i < sides; i++)
            {
                int a = first + k * (sides + 1) + i, b = a + 1, c = a + sides + 1, e = c + 1;
                root.tris.AddRange(new[] { a, c, e, a, e, b });
            }
    }

    public static float Relief(int picture, float u, float v) => ShrinePictures.Relief(picture, u, v);
}
