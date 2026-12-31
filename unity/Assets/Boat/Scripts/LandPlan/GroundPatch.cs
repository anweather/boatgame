using System;
using System.Collections.Generic;
using UnityEngine;

// A few whole squares of an island's grid laid finer than the grid is, with an opening left in them (brief 407: a cave's mouth, a hole in a hill): the grid leaves those squares out, and the patch's edge lies on the grid's own straight edges, so nothing gapes between the two. How far within the cave's air a place lies is asked of whoever knows the cave (air, metres, over nought is open): a triangle the opening's edge runs through is halved until its parts are small, so a mouth in a sheer cliff, where a triangle is as tall as the cliff, is cut as round as one in a meadow.
public interface ICutGround
{
    IReadOnlyList<GroundOpening> Openings { get; }
}

public sealed class GroundOpening
{
    public string name;
    public Vector2 at;
    public float reach, fine = 0.75f;
    public Func<Vector2, float> height;
    public Func<Vector3, float> air;
}

public sealed class GroundPatch
{
    public const float Blend = 3f;

    public readonly string name;
    public readonly int i0, j0, i1, j1;
    public Vector3[] verts, normals;
    public Color[] colors;
    public int[] tris;
    public int left;
    public float opened;

    GroundPatch(string name, int i0, int j0, int i1, int j1) => (this.name, this.i0, this.j0, this.i1, this.j1) = (name, i0, j0, i1, j1);

    public bool Holds(int i, int j) => i >= i0 && i < i1 && j >= j0 && j < j1;

    public static GroundPatch Of(GroundOpening opening, float[] heights, int n, float step, float half)
    {
        int Down(float v) => Mathf.Clamp(Mathf.FloorToInt((v + half) / step), 0, n - 2);
        int i0 = Down(opening.at.x - opening.reach), j0 = Down(opening.at.y - opening.reach), i1 = Down(opening.at.x + opening.reach) + 1, j1 = Down(opening.at.y + opening.reach) + 1;
        var p = new GroundPatch(opening.name, i0, j0, i1, j1);
        int k = Mathf.Max(1, Mathf.CeilToInt(step / opening.fine)), wide = (i1 - i0) * k + 1, tall = (j1 - j0) * k + 1;
        float s = step / k;
        p.verts = new Vector3[wide * tall];
        p.normals = new Vector3[wide * tall];
        p.colors = new Color[wide * tall];
        GridRows.Each(tall, b =>
        {
            for (int a = 0; a < wide; a++)
            {
                int i = Mathf.Min(i0 + a / k, i1 - 1), j = Mathf.Min(j0 + b / k, j1 - 1), c = j * n + i;
                float u = (a - (i - i0) * k) / (float)k, v = (b - (j - j0) * k) / (float)k;
                var at = new Vector2(-half + i0 * step + a * s, -half + j0 * step + b * s);
                float drawn = IslandPlan.Between(heights[c], heights[c + 1], heights[c + n], heights[c + n + 1], u, v), edge = Mathf.Min(Mathf.Min(a, wide - 1 - a), Mathf.Min(b, tall - 1 - b)) * s;
                if (a % k == 0 && b % k == 0) (at, drawn) = (new Vector2(-half + (i0 + a / k) * step, -half + (j0 + b / k) * step), heights[(j0 + b / k) * n + i0 + a / k]);
                float h = edge <= 0f ? drawn : Mathf.Lerp(drawn, opening.height(at), Mathf.SmoothStep(0f, 1f, edge / Blend));
                p.verts[b * wide + a] = new Vector3(at.x, h, at.y);
                p.colors[b * wide + a] = new Color(0f, 0f, 0f, 1f);
            }
        });
        GridRows.Each(tall, b =>
        {
            for (int a = 0; a < wide; a++) p.normals[b * wide + a] = Normal(p.verts, wide, tall, a, b, s);
        });
        var cut = new Cutting(opening, p);
        int Met(int c)
        {
            int a = c % wide, b = c / wide;
            if (b == 0 || b == tall - 1) a = SharedSide.Kept(a, k);
            if (a == 0 || a == wide - 1) b = SharedSide.Kept(b, k);
            return b * wide + a;
        }
        void Take(int a, int b, int c)
        {
            (a, b, c) = (Met(a), Met(b), Met(c));
            if (a != b && b != c && c != a) cut.Take(a, b, c, 0);
        }
        for (int b = 0; b < tall - 1; b++)
            for (int a = 0; a < wide - 1; a++)
            {
                int c = b * wide + a;
                bool acrossTheCorner = Met(c) == c && Met(c + 1) != c + 1 && Met(c + wide) != c + wide;
                Take(c, c + wide, acrossTheCorner ? c + wide + 1 : c + 1);
                Take(acrossTheCorner ? c : c + 1, acrossTheCorner ? c + wide + 1 : c + wide, acrossTheCorner ? c + 1 : c + wide + 1);
            }
        cut.Done();
        return p;
    }

    sealed class Cutting
    {
        const int Deepest = 14;

        readonly GroundOpening opening;
        readonly GroundPatch patch;
        readonly List<Vector3> verts, normals;
        readonly List<Color> colors;
        readonly List<float> air;
        readonly List<int> tris = new();
        readonly Dictionary<(int, int), int> halves = new(), edges = new();

        public Cutting(GroundOpening opening, GroundPatch patch)
        {
            (this.opening, this.patch) = (opening, patch);
            (verts, normals, colors) = (new List<Vector3>(patch.verts), new List<Vector3>(patch.normals), new List<Color>(patch.colors));
            var known = new float[verts.Count];
            GridRows.Each(known.Length, k => known[k] = opening.air(patch.verts[k]));
            air = new List<float>(known);
        }

        int Half(int a, int b)
        {
            var key = a < b ? (a, b) : (b, a);
            if (halves.TryGetValue(key, out int known)) return known;
            var at = (verts[a] + verts[b]) * 0.5f;
            verts.Add(at);
            normals.Add((normals[a] + normals[b]).normalized);
            colors.Add(colors[a]);
            air.Add(opening.air(at));
            return halves[key] = verts.Count - 1;
        }

        public void Take(int a, int b, int c, int deep)
        {
            float ab = (verts[a] - verts[b]).magnitude, bc = (verts[b] - verts[c]).magnitude, ca = (verts[c] - verts[a]).magnitude, longest = Mathf.Max(ab, Mathf.Max(bc, ca));
            float most = Mathf.Max(air[a], Mathf.Max(air[b], air[c])), least = Mathf.Min(air[a], Mathf.Min(air[b], air[c]));
            bool small = longest <= opening.fine * 1.5f || deep >= Deepest;
            if (!small && most > -2f)
            {
                if (ab >= bc && ab >= ca) (a, b, c) = (c, a, b);
                else if (ca >= bc) (a, b, c) = (b, c, a);
                int m = Half(b, c);
                Take(a, b, m, deep + 1);
                Take(a, m, c, deep + 1);
                return;
            }
            if (least > 0f)
            {
                patch.left++;
                patch.opened += Area(a, b, c);
                return;
            }
            if (small && most > 0f)
            {
                patch.opened += Area(a, b, c);
                int from = tris.Count;
                Clip(a, b, c);
                for (int k = from; k < tris.Count; k += 3) patch.opened -= Area(tris[k], tris[k + 1], tris[k + 2]);
            }
            else Keep(a, b, c);
        }

        float Area(int a, int b, int c) => Vector3.Cross(verts[b] - verts[a], verts[c] - verts[a]).magnitude * 0.5f;

        void Keep(int a, int b, int c)
        {
            tris.Add(a);
            tris.Add(b);
            tris.Add(c);
        }

        void Clip(int a, int b, int c)
        {
            while (air[a] > 0f || air[c] <= 0f && air[b] <= 0f) (a, b, c) = (b, c, a);
            if (air[b] > 0f && air[c] > 0f) Keep(a, Edge(a, b), Edge(a, c));
            else if (air[b] > 0f)
            {
                Keep(a, Edge(a, b), c);
                Keep(Edge(a, b), Edge(c, b), c);
            }
            else
            {
                Keep(a, b, Edge(b, c));
                Keep(a, Edge(b, c), Edge(a, c));
            }
        }

        int Edge(int solid, int open)
        {
            if (edges.TryGetValue((solid, open), out int known)) return known;
            float t = Mathf.Clamp01(-air[solid] / Mathf.Max(air[open] - air[solid], 1e-5f));
            verts.Add(Vector3.Lerp(verts[solid], verts[open], t));
            normals.Add(Vector3.Lerp(normals[solid], normals[open], t).normalized);
            colors.Add(colors[solid]);
            air.Add(0f);
            return edges[(solid, open)] = verts.Count - 1;
        }

        public void Done() => (patch.verts, patch.normals, patch.colors, patch.tris) = (verts.ToArray(), normals.ToArray(), colors.ToArray(), tris.ToArray());
    }

    static Vector3 Normal(Vector3[] at, int wide, int tall, int a, int b, float s)
    {
        int l = Mathf.Max(a - 1, 0), r = Mathf.Min(a + 1, wide - 1), d = Mathf.Max(b - 1, 0), u = Mathf.Min(b + 1, tall - 1);
        float x = (at[b * wide + r].y - at[b * wide + l].y) / ((r - l) * s), z = (at[u * wide + a].y - at[d * wide + a].y) / ((u - d) * s);
        return new Vector3(-x, 1f, -z).normalized;
    }
}
