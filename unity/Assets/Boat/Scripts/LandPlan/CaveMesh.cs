using System.Collections.Generic;
using UnityEngine;

// A cave's rock from inside as one mesh (#211): surface nets over its field in its door's own frame, so it ends flat across the door in one clean loop; each vertex painted as the cliffs' rock is (how open and daylit, how wet, how green, which part) and told how far in from the door it lies.
public sealed class CaveMesh
{
    public const float DaylightIn = 3.5f, WetIn = 7f, SeepCell = 3f, DrawnTop = 1f;

    public readonly List<Vector3> verts = new();
    public readonly List<Vector3> normals = new();
    public readonly List<Color> paint = new();
    public readonly List<float> inward = new();
    public List<int> tris;
    public int samples;
    public float cell;

    public int Triangles => tris.Count / 3;

    public static CaveMesh Of(CavePlan plan, float cell)
    {
        var field = plan.field;
        var door = plan.door;
        float left = float.MaxValue, right = float.MinValue, far = float.MinValue;
        void Hold(Vector3 at, float round)
        {
            var q = door.Local(new Vector2(at.x, at.z));
            left = Mathf.Min(left, q.x - round);
            right = Mathf.Max(right, q.x + round);
            far = Mathf.Max(far, q.y + round);
        }
        foreach (var room in plan.chambers) Hold(room.middle, Mathf.Max(room.length, room.width) * 0.5f + CaveField.Margin);
        foreach (var way in plan.passages)
            foreach (var p in way.line) Hold(p, Mathf.Max(way.widthFrom, way.widthTo) * 0.5f + CaveField.Margin);
        Hold(plan.shelf.middle, plan.shelf.half.x + CaveField.Margin);
        var min = new Vector3(left, field.low.y, 0f);
        Vector3 World(Vector3 q)
        {
            var xz = door.World(new Vector2(q.x, q.z));
            return new Vector3(xz.x, q.y, xz.y);
        }
        var made = CliffMesh.Build(q => field.Distance(World(q)), min, Mathf.CeilToInt((right - left) / cell), Mathf.CeilToInt((field.high.y - field.low.y + DrawnTop) / cell), Mathf.CeilToInt(far / cell), cell);
        var mesh = new CaveMesh { cell = cell, samples = made.samples, tris = new List<int>(made.tris.Count) };
        var used = new int[made.verts.Count];
        for (int v = 0; v < used.Length; v++) used[v] = -1;
        foreach (int t in made.tris)
        {
            if (used[t] < 0)
            {
                used[t] = mesh.verts.Count;
                var at = World(made.verts[t]);
                var n = made.normals[t];
                var turned = door.Aside * n.x + door.inward * n.z;
                var normal = new Vector3(turned.x, n.y, turned.y);
                float into = field.InFrom(new Vector2(at.x, at.z));
                mesh.verts.Add(at);
                mesh.normals.Add(normal);
                mesh.inward.Add(into);
                mesh.paint.Add(Paint(field, at, normal, into));
            }
            mesh.tris.Add(used[t]);
        }
        mesh.PartSheets();
        return mesh;
    }

    void PartSheets()
    {
        var uses = new Dictionary<(int, int), int>();
        for (int c = 0; c < tris.Count; c++)
        {
            var edge = Edge(c);
            uses[edge] = uses.TryGetValue(edge, out int n) ? n + 1 : 1;
        }
        var crowded = new List<(int, int)>();
        foreach (var (edge, n) in uses)
            if (n > 2) crowded.Add(edge);
        foreach (var edge in crowded) Part(edge.Item1, edge.Item2);
    }

    void Part(int a, int b)
    {
        var axis = (verts[b] - verts[a]).normalized;
        var across = Vector3.Cross(axis, Mathf.Abs(axis.y) < 0.9f ? Vector3.up : new Vector3(1f, 0f, 0f)).normalized;
        var up = Vector3.Cross(axis, across);
        var round = new List<(float angle, int corner)>();
        for (int c = 0; c < tris.Count; c++)
        {
            if (Edge(c) != (a, b)) continue;
            var off = verts[tris[c - c % 3 + (c + 2) % 3]] - verts[a];
            round.Add((Mathf.Atan2(Vector3.Dot(off, up), Vector3.Dot(off, across)), c));
        }
        round.Sort();
        for (int k = 2; k + 1 < round.Count; k += 2)
        {
            int middle = verts.Count;
            verts.Add((verts[a] + verts[b]) * 0.5f);
            normals.Add((normals[a] + normals[b]).sqrMagnitude > 1e-6f ? (normals[a] + normals[b]).normalized : normals[a]);
            paint.Add(Color.Lerp(paint[a], paint[b], 0.5f));
            inward.Add((inward[a] + inward[b]) * 0.5f);
            foreach (int c in new[] { round[k].corner, round[k + 1].corner })
            {
                int next = c - c % 3 + (c + 1) % 3, last = c - c % 3 + (c + 2) % 3;
                tris.Add(middle);
                tris.Add(tris[next]);
                tris.Add(tris[last]);
                tris[next] = middle;
            }
        }
    }

    (int, int) Edge(int corner)
    {
        int a = tris[corner], b = tris[corner - corner % 3 + (corner + 1) % 3];
        return a < b ? (a, b) : (b, a);
    }

    public static float Daylight(float into) => Mathf.Exp(-into / DaylightIn);

    public static Color Paint(CaveField field, Vector3 at, Vector3 normal, float into)
    {
        float open = 0f;
        foreach (float reach in new[] { ForestRock.Open1, ForestRock.Open2 }) open += Mathf.Clamp01(field.Distance(at + normal * reach) * CaveField.Bound / reach);
        float day = Daylight(into);
        open = Mathf.Clamp01(open * 0.5f) * day;
        var part = field.PartAt(at, normal);
        float seep = Mathf.Clamp01(IslandPlan.Noise(new Vector2(at.x, at.z) / SeepCell) * 2.5f);
        float wet = Mathf.Clamp01(Mathf.Exp(-into / WetIn) + 0.6f * seep * (part == CliffPart.Floor ? 0.5f : 1f));
        float green = wet * Mathf.Clamp01((day - 0.2f) / 0.5f) * (part == CliffPart.Floor ? 0.3f : 1f) * Mathf.Clamp01(normal.y * 0.5f + 0.8f);
        return new Color(open, wet, Mathf.Clamp01(green), ((int)part + 0.5f) / 4f);
    }
}
