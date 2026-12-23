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
    readonly DinosaurShow show;
    readonly PackWatch watch = new();
    PackRush rush;
    double stepped;
    public string said = "";

    public Beasts(View view, Eyes eyes, string folder, RaisedIsland island)
    {
        if (island.Of<IslandPlantsStep.Made>().wild is DinosaurIsle isle)
        {
            show = new DinosaurShow(isle);
            Console.WriteLine($"dinosaurs: herds {string.Join(" + ", Enumerable.Range(0, isle.herds.Herds).Select(h => $"{isle.herds.Count(h)} on {isle.herds.Ways(h).places.Count - 1} stands{(isle.herds.AtAStream(h) ? " at a stream" : "")}"))}; lair {isle.pack.lair}; camp {show.signs.camp}");
        }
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

    public void Pose(string what, Vector3 eye, Vector3 at, int frame)
    {
        drawn.Clear();
        if (what.StartsWith("life")) return;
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

    static double Clock(View view, DinosaurIsle isle, int frame) => isle.range.WorldAt(view.day + view.hour / 24.0) + frame / view.rate;

    public (Vector3, Vector3) Lives(string what, string look, int frame, (Vector3, Vector3) given)
    {
        var isle = show.Isle;
        double world = Clock(view, isle, frame);
        var words = look.Split(':');
        float N(int k, float or = 0f) => words.Length > k ? float.Parse(words[k], CultureInfo.InvariantCulture) : or;
        Vector3 eye, at;
        Vector3 On(Vector2 p, float up) => new(p.x, Mathf.Max(isle.height(p), 0f) + up, p.y);
        if (words[0] == "beast")
        {
            int h = (int)N(1), m = (int)N(2);
            float off = N(3), turn = N(4) * Mathf.Deg2Rad, up = N(5), eyeUp = N(6, Eyes.Up), follows = N(7);
            var a = isle.herds.At(h, Mathf.Max(m, 0), Clock(view, isle, follows > 0f ? frame : (int)(view.film * N(8, 0.5f))));
            if (m < 0) a = isle.herds.Calf(h, Clock(view, isle, follows > 0f ? frame : view.film / 2));
            var way = new Vector2(a.heading.x * Mathf.Cos(turn) + a.heading.y * Mathf.Sin(turn), a.heading.y * Mathf.Cos(turn) - a.heading.x * Mathf.Sin(turn));
            var now = m < 0 ? isle.herds.Calf(h, world) : isle.herds.At(h, m, world);
            eye = On(eyes.Freed(a.at + way * off), eyeUp);
            at = On(now.at + now.heading * (m < 0 ? 0f : N(9)), up);
        }
        else if (words[0] == "dawn")
        {
            var a = isle.herds.At((int)N(1), (int)N(2), world);
            var best = isle.FromTheSea(isle.herds.Ways((int)N(1)).places.OrderBy(q => (q.at - a.at).magnitude).First().at);
            float t = view.film > 1 ? frame / (view.film - 1f) : 0f, off = Mathf.Lerp(N(3), N(4), t);
            var p = a.at + best * off + new Vector2(best.y, -best.x) * N(6);
            eye = new Vector3(p.x, N(5, 3.4f) + 0.25f * Mathf.Sin(frame / view.rate * 1.1f), p.y);
            at = new Vector3(a.at.x, isle.height(a.at) + N(7, 14f), a.at.y);
        }
        else if (words[0] == "pack")
        {
            var a = show.Lone((int)N(1), Clock(view, isle, view.film / 2));
            float turn = N(3) * Mathf.Deg2Rad;
            eye = On(a.at + new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)) * N(2), N(5, Eyes.Up));
            at = On(show.Lone((int)N(1), world).at, N(4));
        }
        else if (words[0] is "nest" or "camp" or "print" or "dung")
        {
            var spot = words[0] == "nest" ? show.signs.nest : words[0] == "camp" ? show.signs.camp.Value : words[0] == "dung" ? Flat(show.signs.dung[(int)N(1)].at) : Flat(show.signs.Prints(world)[(int)N(1)].at);
            float turn = N(3) * Mathf.Deg2Rad;
            eye = On(spot + new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)) * N(2), N(5, Eyes.Up));
            at = On(spot, N(4));
        }
        else if (words[0] == "rush")
        {
            var leg = isle.pack.RoundsOf(0, view.day).legs[3].trail;
            var stand = isle.range.narrow.At(isle.range.narrow.NearestOpen(leg.At(leg.length) + new Vector2(N(1, 14f), N(2, 8f)), 40f));
            rush ??= new PackRush(isle.pack, isle.range.narrow, LegendSettings.Default);
            if (stepped == 0.0) stepped = isle.range.WorldAt(view.day + 17.05 / 24.0);
            double until = stepped;
            void Step()
            {
                rush.Step(stepped, 0.05f, 0f, new SailorNear { at = stand }, out int clicked);
                if (rush.Doing != PackDoing.Hunting) watch.Told(PackTold.Of(rush, stepped, clicked, 0));
                stepped += 0.05;
            }
            if (frame == 0)
                for (int k = 0; k < 6000 && !(rush.Doing.ToString() == words[3] && rush.Since >= N(4)); k++) Step();
            else for (double to = stepped + 1.0 / view.rate; stepped < to - 1e-6;) Step();
            world = stepped;
            eye = On(stand, Eyes.Up);
            var near = Enumerable.Range(0, 3).Select(k => rush.at[k]).OrderBy(p => (p - stand).magnitude).First();
            aimed = frame == 0 ? near : Vector2.Lerp(aimed, near, 0.25f);
            at = On(aimed, 0.9f);
            watch.prey = eye;
        }
        else (eye, at) = given;
        var forward = (at - eye).normalized;
        float tall = Mathf.Tan(view.fov * 0.5f * Mathf.Deg2Rad), cos = 1f / Mathf.Sqrt(1f + tall * tall * (1f + view.aspect * view.aspect));
        var seen = show.Frame(world, 0f, eye, forward, cos, rush != null ? watch : null, what.Contains("alarm") ? eye + Vector3.up * (1f - eye.y) : null);
        said = $"{seen.bodies} bodies, {seen.triangles} triangles, {seen.draws} draws, shake {seen.shake:0.00}, hour {(isle.range.DaysAt(world) % 1.0) * 24.0:0.00} {rush?.Doing}";
        for (int k = 0; k < show.drawn.Length; k++)
        {
            if (show.drawn[k].count == 0) continue;
            var l = (BeastLook)k;
            drawn[l.ToString()] = (BeastLooks.Shape(l), show.drawn[k].rows.Take(show.drawn[k].count * BeastLooks.Rows(l)).ToList());
            rowsOf[l.ToString()] = BeastLooks.Rows(l);
        }
        drawn["Laid"] = (show.signs.laid, new List<Matrix4x4> { new() { m00 = 1f, m01 = 1f, m02 = 1f, m03 = seen.shake }, Matrix4x4.identity });
        rowsOf["Laid"] = 2;
        return (eye, at);
    }

    Vector2 aimed;
    readonly Dictionary<string, int> rowsOf = new();

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    public string Write(string id)
    {
        var said = new List<string>();
        foreach (var (name, d) in drawn)
        {
            if (written.Add(name)) Shape(name, d.mesh);
            Bytes.Write(Path.Combine(folder, $"{id}-{name}.places"), d.rows);
            said.Add($"{{\"shape\":\"{name}\",\"rows\":{rowsOf.GetValueOrDefault(name, Rows)},\"count\":{d.rows.Count / rowsOf.GetValueOrDefault(name, Rows)},\"tris\":{d.mesh.tris.Count}}}");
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
