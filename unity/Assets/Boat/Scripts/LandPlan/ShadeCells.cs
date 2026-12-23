// What throws a village's shade (#1647): everything in it that casts a shadow laid in one mesh a square, whatever it is painted with, for a shadow has no colour; whole for the squares about the eye, and farther off without what is indoors (a roof shades it already) and what is smaller than the shadow's own dots, the rest as few triangles as keep it within a finger of its shape. The light shapes are drawn in by as much as they were let stray (a thin board by a quarter of its thickness at most), so none stands out of the thing it stands for and shades it, but a sheet with an open edge, which has no inside, stays where it is and has no way it faces; a face that lies on another's back is laid once, for the shadow is drawn from both sides. Plain, made on a worker.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class ShadeCells
{
    public const float Square = 10f;
    public const int FewFaces = 24;
    public const float MostDrawnIn = 0.25f;
    public static readonly float[] From = { 9f, 21f }, Slack = { 0.008f, 0.018f }, Least = { 0.07f, 0.13f };

    public sealed class Shape
    {
        public Vector3[] at, ways;
        public int[] tris;

        public int Triangles => tris.Length / 3;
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
        public readonly bool indoors;

        public Skin(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris, bool indoors) => (this.at, this.tris, this.indoors) = (at, tris, indoors);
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
            return new Shape { at = stood, ways = ways, tris = tris.ToArray() };
        }
    }

    public ShadeCells(IReadOnlyList<Skin> skins)
    {
        var laid = new Dictionary<(int, int), Laying[]>();
        var order = new List<(int, int)>();
        Laying[] In(Vector3 middle)
        {
            var key = (Mathf.FloorToInt(middle.x / Square), Mathf.FloorToInt(middle.z / Square));
            if (laid.TryGetValue(key, out var all)) return all;
            order.Add(key);
            all = laid[key] = new Laying[From.Length + 1];
            for (int l = 0; l < all.Length; l++) all[l] = new Laying();
            return all;
        }
        var made = new (int[] whole, List<Vector3> points, (Vector3[] at, int[] tris)[] light)[skins.Count][];
        LowWork.For(0, skins.Count, s =>
        {
            var skin = skins[s];
            var of = LooseParts.Joined(skin.at, out var points);
            var parts = LooseParts.Of(points, OneSided(of, skin.tris));
            made[s] = new (int[], List<Vector3>, (Vector3[], int[])[])[parts.Count];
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
                        var own = LandLevels.Own(whole, points.Count);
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

    static int[] OneSided(int[] of, IReadOnlyList<int> tris)
    {
        var known = new HashSet<(int, int, int)>();
        var own = new List<int>(tris.Count);
        for (int t = 0; t + 2 < tris.Count; t += 3)
        {
            int a = of[tris[t]], b = of[tris[t + 1]], c = of[tris[t + 2]];
            if (a == b || b == c || c == a) continue;
            int least = Math.Min(a, Math.Min(b, c)), most = Math.Max(a, Math.Max(b, c));
            if (!known.Add((least, a + b + c - least - most, most))) continue;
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
