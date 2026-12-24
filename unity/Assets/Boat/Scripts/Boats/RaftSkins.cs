using System;
using System.Collections.Generic;
using UnityEngine;

// The raft's dressing as drawn skins (#1656, behind -raft-made): a piece of mesh for each kit look by its id (the thin ones to be drawn from both sides, SeenFromBothSides), and the few shapes the building kit's parts have not got, each given its own number of sides so she stays light: a rope or a rod along a line, part of a rope's turn, a sheet, a leaf, a turned shape; and a skin cut in two at a height, for the wet of her logs.
public sealed class RaftSkins
{
    public static readonly HashSet<string> SeenFromBothSides = new() { CityLooks.SailLook, CityLooks.MarkRed, CityLooks.MarkBlack, CityLooks.PalmLeaf, CityLooks.DryLeaf, CityLooks.OldThatch, CityLooks.Stockfish, CityLooks.TanSail, CityLooks.SeaWeed, CityLooks.WornMat, CityLooks.DeckMat, CityLooks.Plait, CityLooks.OldPlait, CityLooks.Cloth, CityLooks.Woad, CityLooks.WhiteBoard, CityLooks.OldBone, CityLooks.OldRed, CityLooks.OldLog, CityLooks.CapRim, CityLooks.Bronze, CityLooks.RoofLeaf, CityLooks.RoofHem, CityLooks.RoofThatch, CityLooks.SplitFish, CityLooks.RaftMat, CityLooks.RaftMatWorn, CityLooks.RaftLog, CityLooks.RaftPole, CityLooks.SackCloth, CityLooks.WrapBlue, CityLooks.DeadCoral };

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

    public static string Drawn(string look) => look switch
    {
        CityLooks.Rope or CityLooks.OldRope => CityLooks.LaidLine,
        CityLooks.Log or CityLooks.OldLog or CityLooks.OldPlank => CityLooks.RaftLog,
        CityLooks.WetLog => CityLooks.RaftLogWet,
        CityLooks.Pole or CityLooks.WornPlank or CityLooks.FreshPlank => CityLooks.RaftPole,
        CityLooks.Clay => CityLooks.ThrownClay,
        CityLooks.Plait or CityLooks.DeckMat => CityLooks.RaftMat,
        CityLooks.OldPlait or CityLooks.WornMat => CityLooks.RaftMatWorn,
        CityLooks.OldBone => CityLooks.DeadCoral,
        CityLooks.OldSail or CityLooks.TanSail => CityLooks.SackCloth,
        _ => look,
    };

    static bool Wood(string look) => look is CityLooks.RaftLog or CityLooks.RaftLogWet or CityLooks.RaftPole;

    static int KeyAt(Vector3 at) => Mathf.RoundToInt(at.x * 41f) * 7 + Mathf.RoundToInt(at.y * 41f) * 131 + Mathf.RoundToInt(at.z * 41f) * 1009 & 0xffff;

    public PartsMesh.Piece Of(string look)
    {
        look = Drawn(look);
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

    public void Add(BuiltParts.Part p, string look = null)
    {
        look = Drawn(look ?? LookOf(p.look));
        var piece = Of(look);
        int from = piece.vertices.Count;
        PartsMesh.Add(piece, p, KeyOf);
        if (Wood(look)) LayWood(piece, from, p);
        else if (look == CityLooks.LaidLine) for (int i = from; i < piece.uvs.Count; i++) piece.uvs[i] = AboardPaint.OnLine(piece.uvs[i].x * 60f, piece.uvs[i].y, Cord);
    }

    const float Cord = BuiltParts.Rope;

    public void Add(string look, BuiltParts.Shape shape, Vector3 at, Vector3 size, Quaternion turn, BuiltParts.Kind kind = BuiltParts.Kind.Post) => Add(new BuiltParts.Part(kind, PaintOf(look), shape, at, size, turn, "the raft"), look);

    static void LayWood(PartsMesh.Piece piece, int from, BuiltParts.Part p)
    {
        var axes = new[] { p.Right, p.Up, p.Forward };
        var sizes = new[] { p.size.x, p.size.y, p.size.z };
        int along = 2, key = KeyAt(p.at);
        bool flat = p.shape is BuiltParts.Shape.Box or BuiltParts.Shape.Cloth;
        if (flat) for (int k = 0; k < 3; k++) if (sizes[k] > sizes[along]) along = k;
        int one = (along + 1) % 3, two = (along + 2) % 3;
        for (int i = from; i < piece.vertices.Count; i++)
        {
            Vector3 v = piece.vertices[i] - p.at, n = piece.normals[i];
            float x = Vector3.Dot(v, axes[one]), y = Vector3.Dot(v, axes[two]), run = Vector3.Dot(v, axes[along]) + sizes[along] * 0.5f;
            if (Mathf.Abs(Vector3.Dot(n, axes[along])) > 0.8f) piece.uvs[i] = AboardPaint.OnEnd(Mathf.Clamp(x / Mathf.Max(sizes[one], 1e-3f), -0.5f, 0.5f) * 1.9f, Mathf.Clamp(y / Mathf.Max(sizes[two], 1e-3f), -0.5f, 0.5f) * 1.9f, key);
            else if (flat)
            {
                bool upright = Mathf.Abs(Vector3.Dot(n, axes[one])) > 0.7f;
                piece.uvs[i] = AboardPaint.OnWood(0f, 0f, run, sizes[along], key) + new Vector2(upright ? y : x + sizes[one], 0f);
            }
            else piece.uvs[i] = AboardPaint.OnWood(Mathf.Atan2(y, x), Mathf.Max(sizes[one], sizes[two]) * 0.5f, run, sizes[along], key);
        }
    }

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
        bool wood = Wood(Drawn(look));
        Vector2 Uv(Vector3 v) => wood ? AboardPaint.OnWood(0f, 0f, v.y - a.y + 1f, 2f, KeyAt(a)) + new Vector2(v.x + v.z, 0f) : new(v.x + v.z, v.y);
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
        look = Drawn(look);
        bool wood = Wood(look), rope = look == CityLooks.LaidLine;
        int n = line.Count, first = p.vertices.Count, key = KeyAt(line[0]);
        float gone = 0f, length = 0f, thick = 2f * round(n / 2);
        for (int i = 1; i < n; i++) length += (line[i] - line[i - 1]).magnitude;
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
                Vertex(p, line[i] + way * r, way, wood ? AboardPaint.OnWood(a, r, gone, length, key) : rope ? AboardPaint.OnLine(a, gone, thick) : look is CityLooks.RaftMat or CityLooks.RaftMatWorn ? AboardPaint.OnMat(a * r, gone) : new Vector2(a * r, gone));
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
            for (int k = 0; k < sides; k++) Vertex(p, p.vertices[first + i * (sides + 1) + k], way, wood ? AboardPaint.OnEnd(0.95f * Mathf.Cos(2f * Mathf.PI * k / sides), 0.95f * Mathf.Sin(2f * Mathf.PI * k / sides), key) : new Vector2(k * 0.01f, 0f));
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

    public void Bound(string look, Vector3 at, Vector3 right, Vector3 up, float wide, float high, float thick, int around, int faces = 2, float from = 0f, float to = 360f)
    {
        var p = Of(look);
        int parts = Mathf.Max(1, Mathf.RoundToInt(around * (to - from) / 360f)), first = p.vertices.Count;
        var axis = Vector3.Cross(right, up).normalized;
        float gone = 0f, start = KeyAt(at) * 0.001f;
        var before = Vector3.zero;
        for (int i = 0; i <= parts; i++)
        {
            float a = Mathf.Lerp(from, to, i / (float)parts) * Mathf.Deg2Rad;
            Vector3 on = right * (Mathf.Cos(a) * wide * 0.5f) + up * (Mathf.Sin(a) * high * 0.5f), way = (right * (Mathf.Cos(a) / Mathf.Max(wide, 1e-3f)) + up * (Mathf.Sin(a) / Mathf.Max(high, 1e-3f))).normalized;
            if (i > 0) gone += (on - before).magnitude;
            before = on;
            for (int k = 0; k <= faces; k++)
            {
                float b = Mathf.PI * (k / (float)faces);
                var out_ = axis * Mathf.Cos(b) + way * Mathf.Sin(b);
                Vertex(p, at + on + axis * (Mathf.Cos(b) * thick * 0.52f) + way * (thick * (0.9f * Mathf.Sin(b) - 0.04f)), (out_ + way * 0.25f).normalized, AboardPaint.OnLine(b, start + gone, thick));
            }
        }
        for (int i = 0; i < parts; i++)
            for (int k = 0; k < faces; k++)
            {
                int a = first + i * (faces + 1) + k, b = a + faces + 1;
                Face(p, a, a + 1, b);
                Face(p, a + 1, b + 1, b);
            }
    }

    public void Lashed(string look, Vector3 at, Vector3 along, float wide, int turns = 2, float thick = 0.018f)
    {
        var right = Across(along.normalized);
        var up = Vector3.Cross(along.normalized, right);
        for (int k = 0; k < turns; k++) Bound(look, at + along.normalized * ((k - (turns - 1) * 0.5f) * thick * 1.05f), right, up, wide, wide, thick, 7);
    }

    public void Sheet(string look, Func<float, float, Vector3> at, int across, int up, float wide, float high)
    {
        var p = Of(look);
        look = Drawn(look);
        bool woven = look is CityLooks.RaftMat or CityLooks.RaftMatWorn;
        int first = p.vertices.Count;
        var points = new Vector3[across + 1, up + 1];
        for (int i = 0; i <= across; i++)
            for (int j = 0; j <= up; j++) points[i, j] = at(i / (float)across, j / (float)up);
        for (int i = 0; i <= across; i++)
            for (int j = 0; j <= up; j++)
            {
                var u = points[Mathf.Min(i + 1, across), j] - points[Mathf.Max(i - 1, 0), j];
                var v = points[i, Mathf.Min(j + 1, up)] - points[i, Mathf.Max(j - 1, 0)];
                Vertex(p, points[i, j], Vector3.Cross(v, u).normalized, woven ? AboardPaint.OnMat(i / (float)across * wide, j / (float)up * high) : new Vector2(i / (float)across * wide, j / (float)up * high));
            }
        for (int i = 0; i < across; i++)
            for (int j = 0; j < up; j++)
            {
                int a = first + i * (up + 1) + j, b = a + up + 1;
                Face(p, a, b, b + 1);
                Face(p, a, b + 1, a + 1);
            }
    }

    public void Skin(string look, Func<int, int, Vector3> at, int across, int up, Func<int, int, Vector2> uv, Vector3 toward, bool closed = false)
    {
        var p = Of(look);
        int first = p.vertices.Count;
        for (int i = 0; i <= across; i++)
            for (int j = 0; j <= up; j++)
            {
                int before = closed && i == 0 ? across - 1 : Mathf.Max(0, i - 1), after = closed && i == across ? 1 : Mathf.Min(across, i + 1);
                var n = Vector3.Cross(at(i, Mathf.Min(up, j + 1)) - at(i, Mathf.Max(0, j - 1)), at(after, j) - at(before, j)).normalized;
                if (!closed && Vector3.Dot(n, toward) < 0f) n = -n;
                Vertex(p, at(i, j), n, uv(i, j));
            }
        for (int i = 0; i < across; i++)
            for (int j = 0; j < up; j++)
            {
                int a = first + i * (up + 1) + j, b = a + up + 1;
                Face(p, a, b, b + 1);
                Face(p, a, b + 1, a + 1);
            }
    }

    public void Sprig(string look, Vector3 root, Vector3 tip, Vector3 side, float wide, Vector3 normal, int key, float from = 0f)
    {
        var p = Of(look);
        int a = Vertex(p, root - side * (wide * 0.5f), (normal - side * 0.4f).normalized, AboardPaint.OnLeaf(key, -1f, from)), b = Vertex(p, root + side * (wide * 0.5f), (normal + side * 0.4f).normalized, AboardPaint.OnLeaf(key, 1f, from)), c = Vertex(p, tip, normal, AboardPaint.OnLeaf(key, 0f, 1f));
        Face(p, a, b, c);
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

    public void Frond(string look, Vector3 root, Vector3 bend, Vector3 tip, Vector3 side, float wide, Vector3 normal, int key)
    {
        var p = Of(look);
        int first = p.vertices.Count;
        foreach (var (at, half, along) in new[] { (root, 0.36f, 0f), (bend, 0.5f, 0.5f), (tip, 0.1f, 1f) })
            foreach (int k in new[] { -1, 1 }) Vertex(p, at + side * (k * half * wide), (normal + side * (0.45f * k)).normalized, AboardPaint.OnLeaf(key, k, along));
        for (int i = 0; i < 4; i += 2)
        {
            Face(p, first + i, first + i + 1, first + i + 3);
            Face(p, first + i, first + i + 3, first + i + 2);
        }
    }

    public void Laid(string look, Vector3 a, Vector3 b, Vector3 c, Vector2 ua, Vector2 ub, Vector2 uc, Vector3 na, Vector3 nb, Vector3 nc)
    {
        var p = Of(look);
        Face(p, Vertex(p, a, na, ua), Vertex(p, b, nb, ub), Vertex(p, c, nc, uc));
    }

    public void Round(string look, Vector3 at, Quaternion turn, (float up, float round)[] profile, int sides, bool ends = true)
    {
        var p = Of(look);
        look = Drawn(look);
        bool wood = Wood(look), wrapped = look is CityLooks.ThrownClay or CityLooks.SackCloth or CityLooks.WaterCask, woven = look is CityLooks.RaftMat or CityLooks.RaftMatWorn;
        int first = p.vertices.Count, n = profile.Length, key = KeyAt(at);
        float low = profile[0].up, tall = Mathf.Max(1e-3f, profile[n - 1].up - low), upTo = look == CityLooks.WaterCask ? StreetPaint.SideTo * 0.995f : 1f;
        Vector2 Laid(float a, float r, float up) => wood ? AboardPaint.OnWood(a, r, up - low, tall, key) : wrapped ? new Vector2(a / (2f * Mathf.PI), (up - low) / tall * upTo) : woven ? AboardPaint.OnMat(a * r, up) : new Vector2(a * r, up);
        for (int i = 0; i < n; i++)
        {
            var (y0, r0) = profile[Mathf.Max(i - 1, 0)];
            var (y1, r1) = profile[Mathf.Min(i + 1, n - 1)];
            for (int k = 0; k <= sides; k++)
            {
                float a = 2f * Mathf.PI * k / sides;
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                var normal = (way * Mathf.Max(y1 - y0, 1e-4f) + Vector3.up * (r0 - r1)).normalized;
                Vertex(p, at + turn * (way * profile[i].round + Vector3.up * profile[i].up), turn * normal, Laid(a, profile[i].round, profile[i].up));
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
            for (int k = 0; k < sides; k++)
            {
                float a = 2f * Mathf.PI * k / sides;
                Vertex(p, p.vertices[first + i * (sides + 1) + k], way, wood ? AboardPaint.OnEnd(0.95f * Mathf.Cos(a), 0.95f * Mathf.Sin(a), key) : look == CityLooks.WaterCask ? new Vector2(0.5f + 0.2f * Mathf.Cos(a), 0.9f + 0.06f * Mathf.Sin(a)) : new Vector2(k * 0.01f, 0f));
            }
            for (int k = 1; k + 1 < sides; k++) Face(p, at0, at0 + k, at0 + k + 1);
        }
    }

    public void CutBelow(string look, string under, Func<Vector3, float> line)
    {
        (look, under) = (Drawn(look), Drawn(under));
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
