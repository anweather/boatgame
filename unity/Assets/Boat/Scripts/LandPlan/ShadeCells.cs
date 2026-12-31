// What throws a village's shade (#1647): everything in it that casts a shadow laid in one mesh a square, whatever it is painted with, for a shadow has no colour; whole for the squares about the eye, and farther off without what is indoors (a roof shades it already) and what is smaller than the shadow's own dots, the rest as few triangles as keep it within a finger of its shape. The light shapes are drawn in by as much as they were let stray (a thin board by a quarter of its thickness at most), so none stands out of the thing it stands for and shades it, but a leaf, which has no inside, stays where it is and has no way it faces, and a wide sheet or thin board (an awning, a mat) is kept apart (sheets) with each of its sides facing its own way, for only the side toward the sun may be drawn or it would lie in its own shade; a face that lies on another's back is laid once, for the shadow is drawn from both sides. Plain, made on a worker.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class ShadeCells
{
    public const float Square = 10f, JoinedSquare = 24f;
    public const int OwnShapes = 1;
    public const int FewFaces = 24;
    public const float MostDrawnIn = 0.25f, SheetFrom = 0.6f, ThinBoard = 0.05f;
    public static readonly float[] From = { 9f, 21f }, Slack = { 0.008f, 0.018f }, Least = { 0.07f, 0.13f };

    public sealed class Shape
    {
        public Vector3[] at, ways;
        public int[] tris, sheets;

        public int Triangles => (tris.Length + sheets.Length) / 3;
    }

    public sealed class Cell
    {
        public Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        public readonly Shape[] shapes = new Shape[From.Length + 1];

        public float Away(Vector3 eye) => (Vector3.Max(lo, Vector3.Min(hi, eye)) - eye).magnitude;
    }

    public readonly struct Skin
    {
        public readonly IReadOnlyList<Vector3> at;
        public readonly IReadOnlyList<int> tris;
        public readonly bool indoors, twoSided;

        public Skin(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris, bool indoors, bool twoSided = false) => (this.at, this.tris, this.indoors, this.twoSided) = (at, tris, indoors, twoSided);
    }

    public readonly List<Cell> cells = new();

    sealed class Laying
    {
        public readonly List<Vector3> at = new();
        public readonly List<int> tris = new();
        readonly Dictionary<int, int> known = new();

        readonly List<float> thick = new();
        float mine;

        public void Begin(float thickness)
        {
            known.Clear();
            mine = thickness;
        }

        public void Corner(int v, Vector3 p)
        {
            if (!known.TryGetValue(v, out int k))
            {
                known[v] = k = at.Count;
                thick.Add(mine);
                at.Add(p);
            }
            tris.Add(k);
        }

        readonly List<Vector3> sheetAt = new(), sheetWays = new();
        readonly Dictionary<int, Vector3> turns;

        public Laying(Dictionary<int, Vector3> turns) => this.turns = turns;

        public void Sheet(IReadOnlyList<Vector3> from, int[] own, float drawnIn, bool bothSides)
        {
            var ways = turns;
            ways.Clear();
            var faces = new Vector3[own.Length / 3];
            for (int t = 0; t < own.Length; t += 3)
            {
                var way = Vector3.Cross(from[own[t + 1]] - from[own[t]], from[own[t + 2]] - from[own[t]]);
                faces[t / 3] = way.normalized;
                for (int c = 0; c < 3; c++) ways[own[t + c]] = (ways.TryGetValue(own[t + c], out var was) ? was : Vector3.zero) + way;
            }
            for (int side = 0; side < (bothSides ? 2 : 1); side++)
                for (int k = 0; k < own.Length; k++)
                {
                    int v = own[side == 0 ? k : k - k % 3 + 2 - k % 3];
                    float turned = side == 0 ? 1f : -1f;
                    sheetAt.Add(from[v] - ways[v].normalized * (drawnIn * turned));
                    sheetWays.Add(faces[k / 3] * turned);
                }
        }

        public Shape Done(float drawnIn)
        {
            var ways = new Vector3[at.Count];
            for (int t = 0; t < tris.Count; t += 3)
            {
                var n = Vector3.Cross(at[tris[t + 1]] - at[tris[t]], at[tris[t + 2]] - at[tris[t]]);
                for (int c = 0; c < 3; c++) ways[tris[t + c]] += n;
            }
            var stood = at.ToArray();
            for (int k = 0; k < ways.Length; k++)
            {
                if (thick[k] <= 0f)
                {
                    ways[k] = Vector3.zero;
                    continue;
                }
                ways[k] = ways[k].sqrMagnitude > 0f ? ways[k].normalized : Vector3.up;
                stood[k] -= ways[k] * Mathf.Min(drawnIn, thick[k] * MostDrawnIn);
            }
            var all = new Vector3[stood.Length + sheetAt.Count];
            var facing = new Vector3[all.Length];
            stood.CopyTo(all, 0);
            ways.CopyTo(facing, 0);
            sheetAt.CopyTo(all, stood.Length);
            sheetWays.CopyTo(facing, stood.Length);
            var sheets = new int[sheetAt.Count];
            for (int k = 0; k < sheets.Length; k++) sheets[k] = stood.Length + k;
            return new Shape { at = all, ways = facing, tris = tris.ToArray(), sheets = sheets };
        }
    }

    public ShadeCells(IReadOnlyList<Skin> skins)
    {
        var laid = new Dictionary<(int, int), Laying[]>();
        var order = new List<(int, int)>();
        var turns = new Dictionary<int, Vector3>();
        Laying[] In(Vector3 middle)
        {
            var key = (Mathf.FloorToInt(middle.x / Square), Mathf.FloorToInt(middle.z / Square));
            if (laid.TryGetValue(key, out var all)) return all;
            order.Add(key);
            all = laid[key] = new Laying[From.Length + 1];
            for (int l = 0; l < all.Length; l++) all[l] = new Laying(turns);
            return all;
        }
        var made = new (int[] whole, List<Vector3> points, (Vector3[] at, int[] tris)[] light)[skins.Count][];
        var backed = new HashSet<(int, int, int)>[skins.Count];
        LowWork.For(0, skins.Count, s =>
        {
            var skin = skins[s];
            var of = LooseParts.Joined(skin.at, out var points);
            var parts = LooseParts.Of(points, OneSided(of, skin.tris, backed[s] = new()));
            made[s] = new (int[], List<Vector3>, (Vector3[], int[])[])[parts.Count];
            int[] place = null;
            for (int p = 0; p < parts.Count; p++)
            {
                var part = parts[p];
                var whole = part.tris;
                var light = new (Vector3[], int[])[From.Length];
                LightSkin thin = null;
                for (int l = 0; l < From.Length; l++)
                {
                    if (skin.indoors || part.Size < Least[l]) continue;
                    if (whole.Length / 3 < FewFaces)
                    {
                        light[l] = (null, whole);
                        continue;
                    }
                    if (thin == null)
                    {
                        var own = LandLevels.Own(whole, place ??= LandLevels.NoPlaces(points.Count));
                        thin = new LightSkin(CornerPiece.Taken(points, own.corners), own.tris);
                    }
                    thin.Down(Slack[l]);
                    light[l] = thin.Now();
                }
                made[s][p] = (whole, points, light);
            }
        });
        for (int s = 0; s < skins.Count; s++)
            foreach (var (whole, points, light) in made[s])
            {
                Vector3 lo = points[whole[0]], hi = lo;
                foreach (int v in whole)
                {
                    lo = Vector3.Min(lo, points[v]);
                    hi = Vector3.Max(hi, points[v]);
                }
                var one = In((lo + hi) * 0.5f);
                float thickness = Open(whole) ? 0f : Thickness(points, whole);
                void Lay(Laying into, IReadOnlyList<Vector3> at, int[] tris)
                {
                    into.Begin(thickness);
                    foreach (int v in tris) into.Corner(v, at[v]);
                }
                if (thickness < ThinBoard && (hi - lo).magnitude >= SheetFrom)
                {
                    bool bothSides = thickness <= 0f && (skins[s].twoSided || Array.Exists(Faces(whole), backed[s].Contains));
                    one[0].Sheet(points, whole, 0f, bothSides);
                    for (int l = 0; l < light.Length; l++)
                        if (light[l].tris != null) one[l + 1].Sheet(light[l].at ?? (IReadOnlyList<Vector3>)points, light[l].tris, light[l].at == null ? 0f : thickness <= 0f ? Slack[l] : Mathf.Min(Slack[l], thickness * MostDrawnIn), bothSides);
                    continue;
                }
                Lay(one[0], points, whole);
                for (int l = 0; l < light.Length; l++)
                    if (light[l].tris != null) Lay(one[l + 1], light[l].at ?? (IReadOnlyList<Vector3>)points, light[l].tris);
            }
        foreach (var key in order)
        {
            var cell = new Cell();
            for (int l = 0; l < cell.shapes.Length; l++) cell.shapes[l] = laid[key][l].Done(l == 0 ? 0f : Slack[l - 1]);
            foreach (var p in cell.shapes[0].at)
            {
                cell.lo = Vector3.Min(cell.lo, p);
                cell.hi = Vector3.Max(cell.hi, p);
            }
            cells.Add(cell);
        }
    }

    public static List<SunMeets.Part> Whole(IReadOnlyList<Cell> cells)
    {
        var parts = new List<SunMeets.Part>(cells.Count * 2);
        for (int c = 0; c < cells.Count; c++)
        {
            var shape = cells[c].shapes[0];
            parts.Add(new SunMeets.Part(shape.at, shape.ways, shape.tris, c));
            parts.Add(new SunMeets.Part(shape.at, shape.ways, shape.sheets, c));
        }
        return parts;
    }

    static float Thickness(List<Vector3> at, int[] tris)
    {
        float volume = 0f, area = 0f;
        var o = at[tris[0]];
        for (int t = 0; t < tris.Length; t += 3)
        {
            Vector3 a = at[tris[t]] - o, b = at[tris[t + 1]] - o, c = at[tris[t + 2]] - o;
            volume += Vector3.Dot(a, Vector3.Cross(b, c)) / 6f;
            area += Vector3.Cross(b - a, c - a).magnitude * 0.5f;
        }
        return area > 0f ? 2f * Mathf.Abs(volume) / area : 0f;
    }

    static bool Open(int[] tris)
    {
        var once = new HashSet<(int, int)>();
        for (int k = 0; k < tris.Length; k++)
        {
            int a = tris[k], b = tris[k - k % 3 + (k + 1) % 3];
            var edge = a < b ? (a, b) : (b, a);
            if (!once.Remove(edge)) once.Add(edge);
        }
        return once.Count > 0;
    }

    static (int, int, int)[] Faces(int[] tris)
    {
        var faces = new (int, int, int)[tris.Length / 3];
        for (int t = 0; t < faces.Length; t++) faces[t] = Face(tris[3 * t], tris[3 * t + 1], tris[3 * t + 2]);
        return faces;
    }

    static (int, int, int) Face(int a, int b, int c)
    {
        int least = Math.Min(a, Math.Min(b, c)), most = Math.Max(a, Math.Max(b, c));
        return (least, a + b + c - least - most, most);
    }

    static int[] OneSided(int[] of, IReadOnlyList<int> tris, HashSet<(int, int, int)> backed)
    {
        var known = new HashSet<(int, int, int)>();
        var own = new List<int>(tris.Count);
        for (int t = 0; t + 2 < tris.Count; t += 3)
        {
            int a = of[tris[t]], b = of[tris[t + 1]], c = of[tris[t + 2]];
            if (a == b || b == c || c == a) continue;
            if (!known.Add(Face(a, b, c)))
            {
                backed.Add(Face(a, b, c));
                continue;
            }
            own.Add(a);
            own.Add(b);
            own.Add(c);
        }
        return own.ToArray();
    }

    public static int LevelAt(float away, int now)
    {
        int level = 0;
        for (int k = 0; k < From.Length; k++)
            if (away > From[k] * (now > k ? LandLevels.LetGoShare : 1f)) level = k + 1;
        return level;
    }
}
