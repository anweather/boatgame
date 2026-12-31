// What one sees of a great city while it comes to stand, drawn by the core's small rasteriser: its island, its far-off shape and its pieces as they are laid at each of At seconds after the island is raised, before and now, one strip of pictures a place. No Unity: colours without light from lamps, no trees, no sea but a plane.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class Pictures
{
    public static readonly float[] At = { 0f, 5f, 10f, 20f, 45f };
    const int Wide = 480, High = 270, Between = 6;
    readonly CitySums sums;
    readonly CitySkyline skyline;
    readonly Func<Vector2, float> ground;
    readonly Color[] tones = Array.ConvertAll(Tones.Pixels(), c => (Color)c);
    readonly Color[] sheet;
    readonly Vector3 eye, forward;
    readonly float fov;

    public Pictures(CitySums sums, CityPlan plan, Func<Vector2, float> ground, Vector3 eye, Vector3 forward, float fov)
    {
        (this.sums, this.ground, this.eye, this.forward, this.fov) = (sums, ground, eye, forward, fov);
        skyline = CitySkyline.Of(plan, ground, 0f);
        var pixels = sums.houses.afar.sheet.Pixels;
        sheet = pixels == null ? null : Array.ConvertAll(pixels.ToArray(), c => (Color)c);
    }

    readonly List<(LayingPiece piece, KitMesh mesh)> shapes = new();

    public void Keep(LayingPiece p)
    {
        if (p.packed == null || !p.Level && p.kind != LayingKind.Ground && p.kind != LayingKind.Small) return;
        float away = LayingOrder.Away(p, eye);
        if (away > p.to || away < p.from && p.kind != LayingKind.Whole) return;
        var mesh = new KitMesh();
        foreach (var m in p.packed)
            foreach (var part in m.parts) Coloured(m, part, mesh);
        if (sums.pieces.ships.Find(s => s.plain == p || s.whole == p)?.body.body is { } ship)
            foreach (var k in mesh.skins)
                for (int i = 0; i < k.vertices.Count; i++) (k.vertices[i], k.normals[i]) = (ship.at + ship.turn * k.vertices[i], ship.turn * k.normals[i]);
        shapes.Add((p, mesh));
    }

    void Coloured(PackedMesh m, PackedMesh.Part part, KitMesh into)
    {
        var by = new Dictionary<string, KitMesh.Skin>();
        var tints = part.paint.looks?.GroupBy(l => part.paint.by == PaintedBy.Palette ? KitTints.PaletteU(l) : float.NaN).ToDictionary(g => g.Key, g => KitMesh.ColourOf(KitMesh.Outdoors(g.First())));
        for (int i = part.from; i < part.from + part.count; i += 3)
        {
            int A(int k) => m.few != null ? m.few[i + k] : m.many[i + k];
            var uv = m.placed != null ? m.placed[A(0)].uv : Vector2.zero;
            Color c = part.paint.by switch
            {
                PaintedBy.Palette when tints.TryGetValue(uv.x, out var t) && uv.y == KitTints.PaletteV => t,
                PaintedBy.Palette => tones[Math.Clamp((int)(uv.y * Tones.High), 0, Tones.High - 1) * Tones.Wide + Math.Clamp((int)(uv.x * Tones.Wide), 0, Tones.Wide - 1)],
                PaintedBy.Given when part.paint.look == LayingPieces.AfarLook => Sheet(uv),
                PaintedBy.Given => Surface(part.paint.look),
                PaintedBy.Shared or PaintedBy.Together => part.paint.looks.Select(l => (l, u: (Places(part.paint).Of(KitMesh.Outdoors(l)) + 0.5f) / 256f)).Where(l => Mathf.Abs(l.u - uv.x) < 1e-4f).Select(l => KitMesh.ColourOf(KitMesh.Outdoors(l.l))).First(),
                _ => KitPaintings.Seen(KitMesh.Outdoors(part.paint.look)),
            };
            string name = $"{(int)(c.r * 63f)} {(int)(c.g * 63f)} {(int)(c.b * 63f)}";
            if (!by.TryGetValue(name, out var skin))
            {
                by[name] = skin = new KitMesh.Skin(name);
                into.skins.Add(skin);
            }
            for (int k = 0; k < 3; k++)
            {
                int v = A(k);
                skin.triangles.Add(skin.vertices.Count);
                skin.vertices.Add(m.placed != null ? m.placed[v].at : m.plain[v].at);
                skin.normals.Add(m.placed != null ? m.placed[v].normal : m.plain[v].normal);
            }
        }
    }

    static TintPlaces Places(KitPaintAsk a) => a.by == PaintedBy.Shared ? KitTints.Of(a.look) : KitTints.Of(a.key);

    static Color Surface(string s) => s switch
    {
        "Trodden" or "Bare" or "Earth" => new Color(0.46f, 0.38f, 0.27f),
        "Planked" => new Color(0.45f, 0.36f, 0.26f),
        _ => new Color(0.62f, 0.6f, 0.55f),
    };

    Color Sheet(Vector2 uv)
    {
        var s = sums.houses.afar.sheet;
        return sheet == null ? Color.white * 0.6f : sheet[Math.Clamp((int)(uv.y * s.High), 0, s.High - 1) * s.Wide + Math.Clamp((int)(uv.x * s.Wide), 0, s.Wide - 1)];
    }

    static Color Said(string name)
    {
        var p = name.Split(' ');
        return new Color(int.Parse(p[0]) / 63f, int.Parse(p[1]) / 63f, int.Parse(p[2]) / 63f, 1f);
    }

    void Island(KitRaster r)
    {
        const float cell = 12f, reach = 1500f;
        var mid = eye + forward * (reach * 0.8f);
        var skins = new Dictionary<string, KitMesh.Skin>();
        for (float x = Mathf.Floor((mid.x - reach) / cell) * cell; x < mid.x + reach; x += cell)
            for (float z = Mathf.Floor((mid.z - reach) / cell) * cell; z < mid.z + reach; z += cell)
            {
                Vector3 P(float a, float b) => new(a, ground(new Vector2(a, b)), b);
                Vector3 p = P(x, z), q = P(x + cell, z), s = P(x + cell, z + cell), t = P(x, z + cell);
                float most = Mathf.Max(Mathf.Max(p.y, q.y), Mathf.Max(s.y, t.y));
                if (most < 0f) continue;
                var n = Vector3.Cross(t - p, q - p).normalized;
                string c = most < 2.5f ? "46 42 32" : n.y < 0.75f ? "42 41 38" : "27 34 17";
                if (!skins.TryGetValue(c, out var k)) skins[c] = k = new KitMesh.Skin(c);
                int at = k.vertices.Count;
                k.vertices.AddRange(new[] { p, q, s, t });
                k.normals.AddRange(new[] { n, n, n, n });
                k.triangles.AddRange(new[] { at, at + 2, at + 1, at, at + 3, at + 2 });
            }
        var mesh = new KitMesh();
        mesh.skins.AddRange(skins.Values);
        r.Draw(mesh, Said, 1);
        float far = 6000f;
        r.Quad(new Vector3(eye.x - far, 0f, eye.z - far), new Vector3(eye.x + far, 0f, eye.z - far), new Vector3(eye.x + far, 0f, eye.z + far), new Vector3(eye.x - far, 0f, eye.z + far), new Color(0.16f, 0.32f, 0.38f), 2);
    }

    Picture One(Func<LayingPiece, bool> stands, Func<int, bool> without)
    {
        var r = new KitRaster(Wide, High, 2);
        r.Look(eye, eye + forward, fov);
        Island(r);
        foreach (var (piece, mesh) in shapes)
            if (stands(piece)) r.Draw(mesh, Said, 3);
        if (without != null)
        {
            var left = skyline.Without(without);
            var skins = new Dictionary<string, KitMesh.Skin>();
            for (int i = 0; i < left.Count; i += 3)
            {
                var c = Color.Lerp(skyline.colours[left[i]], skyline.colours[left[i + 2]], 0.5f);
                string name = $"{(int)(Mathf.Clamp01(c.r) * 63f)} {(int)(Mathf.Clamp01(c.g) * 63f)} {(int)(Mathf.Clamp01(c.b) * 63f)}";
                if (!skins.TryGetValue(name, out var k)) skins[name] = k = new KitMesh.Skin(name);
                foreach (bool back in new[] { false, true })
                    for (int j = 0; j < 3; j++)
                    {
                        int v = left[i + (back ? 2 - j : j)];
                        k.triangles.Add(k.vertices.Count);
                        k.vertices.Add(skyline.vertices[v]);
                        k.normals.Add(skyline.normals[v]);
                    }
            }
            var mesh = new KitMesh();
            mesh.skins.AddRange(skins.Values);
            r.Draw(mesh, Said, 4);
        }
        return r.Picture(false);
    }

    public void Strip(string file, IReadOnlyDictionary<LayingPiece, double> laidAt, double seenWhole, double rootsAt, double before, bool among)
    {
        var strip = new Picture(At.Length * (Wide + Between) - Between, High * 2 + Between);
        Array.Fill(strip.rgb, (byte)255);
        var held = new SkylineHeld(skyline.mids, sums.pieces);
        var first = new Dictionary<int, double>();
        foreach (var (p, t) in laidAt)
            if (p.Level) first[p.tile] = first.TryGetValue(p.tile, out double was) ? Math.Min(was, t) : t;
        for (int i = 0; i < At.Length; i++)
        {
            double at = At[i];
            Put(strip, One(_ => at >= before, null), i, 0);
            bool whole = at >= seenWhole;
            held.Again(t => first.TryGetValue(t, out double when) && when <= at, at >= rootsAt);
            Put(strip, One(p => (among || whole) && laidAt.TryGetValue(p, out double t) && t <= at, whole ? null : among ? held.Stands : _ => false), i, 1);
        }
        strip.Save(file);
    }

    static void Put(Picture into, Picture one, int column, int row)
    {
        for (int y = 0; y < High; y++) Array.Copy(one.rgb, y * Wide * 3, into.rgb, ((y + row * (High + Between)) * into.width + column * (Wide + Between)) * 3, Wide * 3);
    }
}
