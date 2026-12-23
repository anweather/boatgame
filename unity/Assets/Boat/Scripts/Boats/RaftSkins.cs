using System;
using System.Collections.Generic;
using UnityEngine;

// The raft's dressing as drawn skins (#1656, behind -raft-made): a piece of mesh for each kit look by its id (the thin ones to be drawn from both sides, SeenFromBothSides), and the few shapes the building kit's parts have not got, each given its own number of sides so she stays light: a rope or a rod along a line, part of a rope's turn, a sheet, a leaf, a turned shape; and a skin cut in two at a height, for the wet of her logs.
public sealed class RaftSkins
{
    public static readonly HashSet<string> SeenFromBothSides = new() { CityLooks.SailLook, CityLooks.MarkRed, CityLooks.MarkBlack, CityLooks.PalmLeaf, CityLooks.DryLeaf, CityLooks.OldThatch, CityLooks.Stockfish, CityLooks.TanSail, CityLooks.SeaWeed, CityLooks.WornMat, CityLooks.DeckMat, CityLooks.Plait, CityLooks.OldPlait, CityLooks.Cloth, CityLooks.Woad, CityLooks.WhiteBoard, CityLooks.OldBone, CityLooks.OldRed, CityLooks.OldLog, CityLooks.CapRim, CityLooks.Bronze };

    public readonly SortedDictionary<string, PartsMesh.Piece> skins = new(StringComparer.Ordinal);

    public int Triangles
    {
        get
        {
            int n = 0;
            foreach (var p in skins.Values) n += p.Triangles;
            return n;
        }
    }

    public PartsMesh.Piece Of(string look)
    {
        if (!skins.TryGetValue(look, out var p)) skins[look] = p = new PartsMesh.Piece();
        return p;
    }

    public void Take(RaftSkins other)
    {
        foreach (var (look, from) in other.skins)
        {
            var to = Of(look);
            int at = to.vertices.Count;
            to.vertices.AddRange(from.vertices);
            to.normals.AddRange(from.normals);
            to.uvs.AddRange(from.uvs);
            foreach (int i in from.triangles) to.triangles.Add(at + i);
        }
    }

    public RaftSkins Turned(Quaternion turn, Vector3 to)
    {
        var made = new RaftSkins();
        foreach (var (look, from) in skins)
        {
            var p = made.Of(look);
            foreach (var v in from.vertices) p.vertices.Add(turn * v + to);
            foreach (var n in from.normals) p.normals.Add(turn * n);
            p.uvs.AddRange(from.uvs);
            p.triangles.AddRange(from.triangles);
        }
        return made;
    }

    public static KitLook PaintOf(string look) => (KitLook)Enum.Parse(typeof(KitLook), KitMesh.PaintOf(look));

    static string LookOf(KitLook look) => look switch
    {
        KitLook.WornPlank => CityLooks.WornPlank,
        KitLook.FreshPlank or KitLook.Sealed => CityLooks.FreshPlank,
        KitLook.Log => CityLooks.Log,
        KitLook.Rope => CityLooks.Rope,
        KitLook.Stone => CityLooks.Stone,
        KitLook.Cloth => CityLooks.Cloth,
        KitLook.Tarred => CityLooks.Tarred,
        _ => CityLooks.Pole,
    };

    static int KeyOf(BuiltParts.Part p) => PartsMesh.KeyOf(p);

    public void Add(BuiltParts.Part p, string look = null) => PartsMesh.Add(Of(look ?? LookOf(p.look)), p, KeyOf);

    public void Add(string look, BuiltParts.Shape shape, Vector3 at, Vector3 size, Quaternion turn, BuiltParts.Kind kind = BuiltParts.Kind.Post) =>
        PartsMesh.Add(Of(look), new BuiltParts.Part(kind, PaintOf(look), shape, at, size, turn, "the raft"), KeyOf);

    public void Box(string look, Vector3 at, Vector3 size, float yaw = 0f, float pitch = 0f, float roll = 0f) => Add(look, BuiltParts.Shape.Box, at, size, Quaternion.Euler(pitch, yaw, roll));

    static void Face(PartsMesh.Piece p, int a, int b, int c)
    {
        var way = p.normals[a] + p.normals[b] + p.normals[c];
        bool turned = Vector3.Dot(Vector3.Cross(p.vertices[b] - p.vertices[a], p.vertices[c] - p.vertices[a]), way) < 0f;
        p.triangles.Add(a);
        p.triangles.Add(turned ? c : b);
        p.triangles.Add(turned ? b : c);
    }

    public static int Vertex(PartsMesh.Piece p, Vector3 at, Vector3 normal, Vector2 uv)
    {
        p.vertices.Add(at);
        p.normals.Add(normal);
        p.uvs.Add(uv);
        return p.vertices.Count - 1;
    }

    public void Triangle(string look, Vector3 a, Vector3 b, Vector3 c, Vector3 normal)
    {
        var p = Of(look);
        Vector2 Uv(Vector3 v) => new(v.x + v.z, v.y);
        int i = Vertex(p, a, normal, Uv(a)), j = Vertex(p, b, normal, Uv(b)), k = Vertex(p, c, normal, Uv(c));
        Face(p, i, j, k);
    }

    static Vector3 Across(Vector3 along)
    {
        var side = Vector3.Cross(Mathf.Abs(along.y) < 0.9f ? Vector3.up : Vector3.forward, along);
        return side.normalized;
    }

    public void Along(string look, IReadOnlyList<Vector3> line, Func<int, float> round, int sides, bool ends = true)
    {
        var p = Of(look);
        int n = line.Count, first = p.vertices.Count;
        float gone = 0f;
        Vector3 right = Vector3.zero;
        for (int i = 0; i < n; i++)
        {
            var along = (line[Mathf.Min(i + 1, n - 1)] - line[Mathf.Max(i - 1, 0)]).normalized;
            right = i == 0 ? Across(along) : (right - along * Vector3.Dot(right, along)).normalized;
            var up = Vector3.Cross(along, right);
            float r = round(i);
            if (i > 0) gone += (line[i] - line[i - 1]).magnitude;
            for (int k = 0; k <= sides; k++)
            {
                float a = 2f * Mathf.PI * k / sides;
                var way = right * Mathf.Cos(a) + up * Mathf.Sin(a);
                Vertex(p, line[i] + way * r, way, new Vector2(a * r, gone));
            }
        }
        for (int i = 0; i + 1 < n; i++)
            for (int k = 0; k < sides; k++)
            {
                int a = first + i * (sides + 1) + k, b = a + sides + 1;
                Face(p, a, a + 1, b);
                Face(p, a + 1, b + 1, b);
            }
        if (!ends) return;
        foreach (int i in new[] { 0, n - 1 })
        {
            var way = (i == 0 ? line[0] - line[1] : line[n - 1] - line[n - 2]).normalized;
            int at = p.vertices.Count;
            for (int k = 0; k < sides; k++) Vertex(p, p.vertices[first + i * (sides + 1) + k], way, new Vector2(k * 0.01f, 0f));
            for (int k = 1; k + 1 < sides; k++) Face(p, at, at + k, at + k + 1);
        }
    }

    public void Rod(string look, Vector3 a, Vector3 b, float thick, int sides = 6, bool ends = true) => Along(look, new[] { a, b }, _ => thick * 0.5f, sides, ends);

    public void Rope(string look, float thick, int sides, params Vector3[] line) => Along(look, line, _ => thick * 0.5f, sides, false);

    public void Hung(string look, Vector3 a, Vector3 b, float sag, float thick, int parts = 6, int sides = 3)
    {
        var line = new Vector3[parts + 1];
        for (int i = 0; i <= parts; i++) line[i] = HungAt(a, b, sag, i / (float)parts);
        Rope(look, thick, sides, line);
    }

    public static Vector3 HungAt(Vector3 a, Vector3 b, float sag, float t) => Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t));

    public void Turn(string look, Vector3 at, Vector3 right, Vector3 up, float wide, float high, float thick, int around, int sides, float from = 0f, float to = 360f)
    {
        int parts = Mathf.Max(1, Mathf.RoundToInt(around * (to - from) / 360f));
        var line = new Vector3[parts + 1];
        for (int i = 0; i <= parts; i++)
        {
            float a = Mathf.Lerp(from, to, i / (float)parts) * Mathf.Deg2Rad;
            line[i] = at + right * (Mathf.Cos(a) * (wide * 0.5f + thick * 0.45f)) + up * (Mathf.Sin(a) * (high * 0.5f + thick * 0.45f));
        }
        Rope(look, thick, sides, line);
    }

    public void Lashed(string look, Vector3 at, Vector3 along, float wide, int turns = 2, float thick = 0.018f)
    {
        var right = Across(along.normalized);
        var up = Vector3.Cross(along.normalized, right);
        for (int k = 0; k < turns; k++) Turn(look, at + along.normalized * ((k - (turns - 1) * 0.5f) * thick * 1.05f), right, up, wide, wide, thick, 6, 3);
    }

    public void Sheet(string look, Func<float, float, Vector3> at, int across, int up, float wide, float high)
    {
        var p = Of(look);
        int first = p.vertices.Count;
        var points = new Vector3[across + 1, up + 1];
        for (int i = 0; i <= across; i++)
            for (int j = 0; j <= up; j++) points[i, j] = at(i / (float)across, j / (float)up);
        for (int i = 0; i <= across; i++)
            for (int j = 0; j <= up; j++)
            {
                var u = points[Mathf.Min(i + 1, across), j] - points[Mathf.Max(i - 1, 0), j];
                var v = points[i, Mathf.Min(j + 1, up)] - points[i, Mathf.Max(j - 1, 0)];
                Vertex(p, points[i, j], Vector3.Cross(v, u).normalized, new Vector2(i / (float)across * wide, j / (float)up * high));
            }
        for (int i = 0; i < across; i++)
            for (int j = 0; j < up; j++)
            {
                int a = first + i * (up + 1) + j, b = a + up + 1;
                Face(p, a, b, b + 1);
                Face(p, a, b + 1, a + 1);
            }
    }

    public void Ribbon(string look, IReadOnlyList<Vector3> line, Vector3 side, float wide)
    {
        var p = Of(look);
        int first = p.vertices.Count, n = line.Count;
        for (int i = 0; i < n; i++)
        {
            float t = i / (n - 1f), w = wide * 0.5f * Mathf.Sin(Mathf.PI * (0.12f + 0.84f * t));
            var along = (line[Mathf.Min(i + 1, n - 1)] - line[Mathf.Max(i - 1, 0)]).normalized;
            var normal = Vector3.Cross(along, side).normalized;
            Vertex(p, line[i] - side * w, normal, new Vector2(0f, t));
            Vertex(p, line[i] + side * w, normal, new Vector2(wide, t));
            if (i == 0) continue;
            int a = first + (i - 1) * 2;
            Face(p, a, a + 1, a + 3);
            Face(p, a, a + 3, a + 2);
        }
    }

    public void Leaf(string look, Vector3 root, Vector3 tip, Vector3 side, float wide, Vector3 normal, float widest = 0.35f)
    {
        var middle = Vector3.Lerp(root, tip, widest) + normal * (wide * 0.12f);
        Triangle(look, root, middle - side * (wide * 0.5f), tip, (normal - side * 0.35f).normalized);
        Triangle(look, root, middle + side * (wide * 0.5f), tip, (normal + side * 0.35f).normalized);
    }

    public void Round(string look, Vector3 at, Quaternion turn, (float up, float round)[] profile, int sides, bool ends = true)
    {
        var p = Of(look);
        int first = p.vertices.Count, n = profile.Length;
        for (int i = 0; i < n; i++)
        {
            var (y0, r0) = profile[Mathf.Max(i - 1, 0)];
            var (y1, r1) = profile[Mathf.Min(i + 1, n - 1)];
            for (int k = 0; k <= sides; k++)
            {
                float a = 2f * Mathf.PI * k / sides;
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                var normal = (way * Mathf.Max(y1 - y0, 1e-4f) + Vector3.up * (r0 - r1)).normalized;
                Vertex(p, at + turn * (way * profile[i].round + Vector3.up * profile[i].up), turn * normal, new Vector2(a * profile[i].round, profile[i].up));
            }
        }
        for (int i = 0; i + 1 < n; i++)
            for (int k = 0; k < sides; k++)
            {
                int a = first + i * (sides + 1) + k, b = a + sides + 1;
                if (profile[i].round > 1e-4f) Face(p, a, a + 1, b);
                if (profile[i + 1].round > 1e-4f) Face(p, a + 1, b + 1, b);
            }
        if (!ends) return;
        foreach (int i in new[] { 0, n - 1 })
        {
            if (profile[i].round <= 1e-3f) continue;
            var way = turn * (i == 0 ? Vector3.down : Vector3.up);
            int at0 = p.vertices.Count;
            for (int k = 0; k < sides; k++) Vertex(p, p.vertices[first + i * (sides + 1) + k], way, new Vector2(k * 0.01f, 0f));
            for (int k = 1; k + 1 < sides; k++) Face(p, at0, at0 + k, at0 + k + 1);
        }
    }

    public void CutBelow(string look, string under, Func<Vector3, float> line)
    {
        if (!skins.TryGetValue(look, out var from)) return;
        skins.Remove(look);
        PartsMesh.Piece over = Of(look), low = Of(under);
        for (int t = 0; t < from.triangles.Count; t += 3)
        {
            var above = new List<(Vector3 v, Vector3 n, Vector2 uv)>();
            var below = new List<(Vector3 v, Vector3 n, Vector2 uv)>();
            for (int k = 0; k < 3; k++)
            {
                int i = from.triangles[t + k], j = from.triangles[t + (k + 1) % 3];
                var a = (v: from.vertices[i], n: from.normals[i], uv: from.uvs[i]);
                var b = (v: from.vertices[j], n: from.normals[j], uv: from.uvs[j]);
                float ha = a.v.y - line(a.v), hb = b.v.y - line(b.v);
                (ha >= 0f ? above : below).Add(a);
                if (ha >= 0f == hb >= 0f) continue;
                float s = ha / (ha - hb);
                var c = (v: Vector3.Lerp(a.v, b.v, s), n: Vector3.Lerp(a.n, b.n, s).normalized, uv: Vector2.Lerp(a.uv, b.uv, s));
                above.Add(c);
                below.Add(c);
            }
            foreach (var (piece, ring) in new[] { (over, above), (low, below) })
            {
                if (ring.Count < 3) continue;
                int first = piece.vertices.Count;
                foreach (var (v, n, uv) in ring) Vertex(piece, v, n, uv);
                for (int k = 1; k + 1 < ring.Count; k++)
                {
                    piece.triangles.Add(first);
                    piece.triangles.Add(first + k);
                    piece.triangles.Add(first + k + 1);
                }
            }
        }
    }
}
