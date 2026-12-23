// The dinosaurs before the bench's eyes (K44): --beasts parade lines up a body's poses on the ground before the eye; a body's triangles are written once, and each picture gets the bones of every animal in it, as the game hands them to Beast.shader.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class Beasts
{
    public const int Rows = LongNeckBody.Count + 1;
    readonly View view;
    readonly Eyes eyes;
    readonly string folder;
    readonly Dictionary<string, (BeastMesh mesh, List<Matrix4x4> rows)> drawn = new();
    readonly HashSet<string> written = new();

    public Beasts(View view, Eyes eyes, string folder)
    {
        this.view = view;
        this.eyes = eyes;
        this.folder = folder;
    }

    static readonly Dictionary<string, BeastMesh> made = new();

    static BeastMesh Mesh(string name)
    {
        if (made.TryGetValue(name, out var m)) return m;
        var level = name.EndsWith("Near") ? LongNeckBody.Level.Near : name.EndsWith("Middle") ? LongNeckBody.Level.Middle : LongNeckBody.Level.Far;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        m = name.StartsWith("Raptor") ? RaptorBody.Make(level) : LongNeckBody.Make(level, name.StartsWith("Calf"));
        Console.WriteLine($"beast {name}: {m.verts.Count} corners, {m.Tris} triangles, {clock.Elapsed.TotalMilliseconds:0} ms");
        return made[name] = m;
    }

    void Put(string name, Matrix4x4[] rows)
    {
        if (!drawn.TryGetValue(name, out var d)) drawn[name] = d = (Mesh(name), new List<Matrix4x4>());
        d.rows.AddRange(rows);
    }

    static readonly Trail Straight = new(Enumerable.Range(0, 200).Select(k => new Vector2(0f, k * 2f)).ToList());

    public void Pose(string what, Vector3 eye, Vector3 at, int frame)
    {
        drawn.Clear();
        var words = what.Split(':');
        float off = float.Parse(words[1], CultureInfo.InvariantCulture), turned = words.Length > 2 ? float.Parse(words[2], CultureInfo.InvariantCulture) * Mathf.Deg2Rad : Mathf.PI * 0.5f;
        string kind = words[0], level = words.Length > 3 ? words[3] : "Near";
        var ahead = new Vector2(at.x - eye.x, at.z - eye.z).normalized;
        var side = new Vector2(ahead.y, -ahead.x);
        var way = ahead * Mathf.Cos(turned) + side * Mathf.Sin(turned);
        var middle = new Vector2(eye.x, eye.z) + ahead * off;
        double world = view.clock + frame / 10.0;
        if (kind.Contains("raptor"))
        {
            Raptor(kind, level, middle, way, world, frame, eye);
            return;
        }
        bool calf = kind.Contains("calf");
        var acts = new LongNeckActs(calf);
        var a = new LongNeckAt { at = middle, heading = way, neck = LongNecks.NeckBrowsing, doing = LongNeckDoing.Browsing, since = 1000f, until = 1000f };
        float size = calf ? LongNeckBody.CalfSize : 1f, pace = calf ? 1.5f : 2f;
        var gait = calf ? LongNeckGaits.Calf : Gait.LongNeck;
        if (kind.Contains("walk"))
        {
            float gone = 60f + (float)(frame / 10.0) * pace;
            var points = Enumerable.Range(0, 120).Select(k => middle + way * (k * 2f - 60f - (float)view.film * 0.05f * pace)).ToList();
            a.trail = new Trail(points);
            a.gone = gone;
            a.at = a.trail.At(gone);
            a.doing = LongNeckDoing.Walking;
            a.neck = LongNecks.NeckWalking;
        }
        if (kind.Contains("drink")) (a.neck, a.doing) = (LongNecks.NeckDrinking, LongNeckDoing.Drinking);
        if (kind.Contains("lie")) (a.neck, a.doing, a.lying) = (LongNecks.NeckLying, LongNeckDoing.Lying, 1f);
        acts.Act(a, world, pace, gait, LongNecks.TurnOver, 0.37f, size, p => eyes.Ground(p), _ => way);
        var rows = new Matrix4x4[Rows];
        rows[0] = new Matrix4x4 { m00 = 1f, m01 = 1f, m02 = 1f, m03 = calf ? 16f : 9f };
        acts.pose.Write(rows, 1);
        Put((calf ? "Calf" : "LongNeck") + level, rows);
    }

    void Raptor(string kind, string level, Vector2 middle, Vector2 way, double world, int frame, Vector3 eye)
    {
        var acts = new RaptorActs();
        var a = new RaptorActs.Now { at = middle, heading = way, sinceClick = kind.Contains("click") ? 0.08f : 9f, lying = kind.Contains("lie") ? 1f : 0f, low = kind.Contains("low") ? 1f : 0f, rush = kind.Contains("rush") ? 1f : 0f, wings = kind.Contains("wings") ? 1f : 0f };
        if (kind.Contains("look")) a.looksAt = eye;
        var gait = kind.Contains("rush") ? Gait.RaptorRush : Gait.RaptorTrot;
        if (kind.Contains("walk") || kind.Contains("rush"))
        {
            float pace = kind.Contains("rush") ? 11f : 3f;
            a.trail = new Trail(Enumerable.Range(0, 200).Select(k => middle + way * (k * 0.5f - 50f - (float)view.film * 0.05f * pace)).ToList());
            a.walking = true;
            a.gone = 50.4f + frame / 10f * pace;
            a.at = a.trail.At(a.gone);
        }
        acts.Act(a, world, 3, gait, RaptorPack.TurnOver, 1f, p => eyes.Ground(p));
        var rows = new Matrix4x4[Rows];
        rows[0] = new Matrix4x4 { m00 = 1f, m01 = 1f, m02 = 1f, m03 = 75f };
        acts.pose.Write(rows, 1);
        Put("Raptor" + level, rows);
    }

    public (Vector3, Vector3) Eye(Vector3 eye, Vector3 at, string look)
    {
        if (look == null) return (eye, at);
        var v = look.Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        var ahead = new Vector3(at.x - eye.x, 0f, at.z - eye.z).normalized;
        var side = new Vector3(ahead.z, 0f, -ahead.x);
        var stood = eye;
        if (v.Length > 3) eye += ahead * v[3] + side * v[4] + Vector3.up * v[5];
        return (eye, new Vector3(stood.x, eyes.Ground(new Vector2(stood.x, stood.z)) + v[2], stood.z) + ahead * v[0] + side * v[1]);
    }

    public string Write(string id)
    {
        var said = new List<string>();
        foreach (var (name, d) in drawn)
        {
            if (written.Add(name)) Shape(name, d.mesh);
            Bytes.Write(Path.Combine(folder, $"{id}-{name}.places"), d.rows);
            said.Add($"{{\"shape\":\"{name}\",\"count\":{d.rows.Count / Rows},\"tris\":{d.mesh.tris.Count}}}");
        }
        return "[" + string.Join(",", said) + "]";
    }

    public string Shapes => "[" + string.Join(",", written.Select(n => $"\"{n}\"")) + "]";

    void Shape(string name, BeastMesh m)
    {
        var v = new List<float>(m.verts.Count * 22);
        for (int i = 0; i < m.verts.Count; i++)
        {
            Vector3 p = m.verts[i], n = m.normals[i];
            Color c = m.colours[i];
            Vector4 k = m.marks[i], b = m.bones[i], w = m.weights[i];
            v.AddRange(new[] { p.x, p.y, p.z, n.x, n.y, n.z, c.r, c.g, c.b, c.a, k.x, k.y, k.z, k.w, b.x, b.y, b.z, b.w, w.x, w.y, w.z, w.w });
        }
        Bytes.Write(Path.Combine(folder, $"beast-{name}.bin"), v);
        Bytes.Write(Path.Combine(folder, $"beast-{name}-tris.bin"), m.tris);
    }
}
