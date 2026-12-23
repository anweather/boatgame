// The home village's people laid in the kit bench's scenes as the game would draw them (HomeVillageAlive, LiveBody): at a clock's hour, or frame by frame for a film, each with what they hold, painted in their own colours by one small picture. Near the eye the study's near figures if BENCH_PEOPLE names a folder of them (docs/design/studies/149-figures/people/making/crowd_shapes.py near <folder>), else and farther off the small far figures the game ships.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class FolkLaid
{
    public const int Side = 256;
    public const float NearTo = 16f, WarmUp = 2.5f, Step = 1f / 30f;

    public readonly List<Scene.Plain> frames = new();
    public readonly Color[] colours = new Color[Side * Side];
    readonly Dictionary<Color32, int> at = new();
    readonly Dictionary<string, PersonShape> shapes = new();
    readonly Dictionary<PersonRow, Color32[]> painted = new();
    static readonly string near = Environment.GetEnvironmentVariable("BENCH_PEOPLE");

    static string Root
    {
        get
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (d != null && !Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
            return Path.Combine((d ?? new DirectoryInfo(Directory.GetCurrentDirectory())).FullName, "unity", "Assets", "Boat", "People");
        }
    }

    public static readonly PeopleRows Rows = new(File.ReadAllText(Path.Combine(Root, "people.txt")), File.ReadAllText(Path.Combine(Root, "parts.txt")));
    public static readonly Dictionary<string, PersonFrame> Frames = PersonFrame.Read(File.ReadAllText(Path.Combine(Root, "bodies.txt")));

    public static PersonMoves Moves()
    {
        var all = new PersonMoves();
        foreach (var f in Directory.GetFiles(Path.Combine(Root, "Moves"), "*.bytes")) all.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        return all;
    }

    PersonShape Shape(string model, bool whole)
    {
        string path = whole && near != null ? Path.Combine(near, model + ".bytes") : Path.Combine(Root, "Crowd", model + ".bytes");
        if (!shapes.TryGetValue(path, out var s)) shapes[path] = s = new PersonShape(model, File.ReadAllBytes(path));
        return s;
    }

    Vector2 Uv(Color32 c)
    {
        if (!at.TryGetValue(c, out int i))
        {
            at[c] = i = at.Count;
            colours[i] = new Color(c.r / 255f, c.g / 255f, c.b / 255f);
        }
        return new Vector2((i % Side + 0.5f) / Side, (i / Side + 0.5f) / Side);
    }

    public static FolkLaid Of(string key, float hour, float[] seconds, Vector3 eye, string beasts = null, Vector3 at = default) => key == HomeVillageMade.Key ? Home(HomeVillageMade.Plan, hour, seconds, eye, beasts, at) : null;

    static FolkLaid Home(HomeVillagePlan plan, float hour, float[] seconds, Vector3 eye, string beasts, Vector3 at)
    {
        var crowd = HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan);
        var words = beasts?.Split('+') ?? Array.Empty<string>();
        var sky = beasts == null ? null : DaySky.Fair();
        foreach (var w in words)
        {
            if (w.StartsWith("rain", StringComparison.Ordinal)) sky.signs[int.Parse(w[4..])] = TalkSign.Rain;
            if (w.StartsWith("wind", StringComparison.Ordinal)) sky.signs[int.Parse(w[4..])] = TalkSign.WindRising;
        }
        var alive = HomeVillageAlive.Of(plan, crowd, Rows, Frames, 3, sky);
        var laid = new FolkLaid();
        var with = beasts == null ? null : new VillageBeasts(alive);
        float start = hour * alive.secondsAnHour;
        if (!words.Contains("alone")) laid.Lay(alive.life, start, seconds, eye, i => HomeCast.All[i].hat && hour < 17f, with);
        else laid.Frames_(seconds.Length);
        if (with != null) laid.Beasts(with, words, plan, start, seconds, eye, at);
        return laid;
    }

    void Frames_(int many)
    {
        var painted = new Scene.Picture { name = "people", size = Side, pixels = colours };
        for (int f = 0; f < many; f++) frames.Add(new Scene.Plain { look = "people", paint = "", painted = painted, frame = f, colour = Color.white, smoothness = 0.16f, twoSided = true });
    }

    void Beasts(VillageBeasts with, string[] words, HomeVillagePlan plan, float start, float[] seconds, Vector3 eye, Vector3 at)
    {
        var body = new AshoreBody();
        var looks = (at - eye).normalized;
        var feet = eye - Vector3.up * 1.65f;
        var crew = new List<BeastCrew> { new() { who = 0, feet = feet, hand = eye + new Vector3(looks.x, 0f, looks.z).normalized * 0.75f + Vector3.down * 0.38f, known = false } };
        float t = start + seconds[0] - 14f, from = start + float.Parse(words.FirstOrDefault(w => w.StartsWith("at", StringComparison.Ordinal))?[2..] ?? "0", System.Globalization.CultureInfo.InvariantCulture);
        bool done = false;
        for (int f = 0; f < seconds.Length; f++)
        {
            for (float to = start + seconds[f]; t < to; t = Mathf.Min(to, t + 0.25f))
            {
                if (t >= from && !done)
                {
                    done = true;
                    with.sail = words.Contains("sail");
                    crew[0] = new BeastCrew { who = 0, feet = crew[0].feet, hand = crew[0].hand, known = words.Contains("known") };
                    foreach (var w in words.Where(w => w.StartsWith("fish:", StringComparison.Ordinal)))
                    {
                        var p = w.Split(':').Skip(1).Select(n => float.Parse(n, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                        Console.WriteLine($"the fish: {with.Fish(plan.site.At(p[0], p[1]), t)?.name ?? "nobody"} comes");
                        fish = with.big.On(plan.site.At(p[0], p[1])) + Vector3.up * 0.03f;
                    }
                    if (words.Contains("hold")) Console.WriteLine($"held: {with.Told(with.all.IndexOf(with.hens.OrderBy(h => (h.day.At(t).at - eye).magnitude).First()), 0, true, default, t)}");
                }
                with.Step(5000.0 + t, t, crew, null);
            }
            with.Step(5000.0 + t, t, crew, null);
            body.Clear();
            var seen = with.Draw(body, Vector3.zero, eye, looks, -1f, t);
            if (f == 0) Console.WriteLine($"beasts: {seen.bodies} bodies, {seen.triangles} triangles all round");
            if (fish is { } lies)
                for (int k = 0; k < 4; k++) body.Bead(lies + new Vector3(0.07f * k - 0.1f, 0f, 0f), 0.05f - 0.008f * k, new Color(0.3f, 0.34f, 0.36f, 0f));
            for (int i = 0; i < body.indices; i += 3)
            {
                int a = body.tris[i], b = body.tris[i + 1], c = body.tris[i + 2];
                Color x = body.colours[a], y = body.colours[b], z = body.colours[c], mean = new((x.r + y.r + z.r) / 3f, (x.g + y.g + z.g) / 3f, (x.b + y.b + z.b) / 3f);
                byte Of(float much) => (byte)(Mathf.RoundToInt(Mathf.Pow(Mathf.Clamp01(much), 1f / 2.2f) * 63f) * 4);
                Face(frames[f], body.verts[a], body.verts[b], body.verts[c], body.normals[a], body.normals[b], body.normals[c], Uv(new Color32(Of(mean.r), Of(mean.g), Of(mean.b), 255)));
            }
        }
    }

    Vector3? fish;

    public void Lay(VillageLife life, float start, float[] seconds, Vector3 eye, Func<int, bool> hat, VillageBeasts with = null)
    {
        var acting = new PersonActing(Moves());
        Frames_(seconds.Length);
        foreach (var p in life.people)
        {
            var body = new LiveBody(p, acting, life.seed);
            float t = start + seconds[0] - WarmUp;
            for (int f = 0; f < seconds.Length; f++)
            {
                bool seen = false;
                float to = start + seconds[f];
                while (t < to - 1e-4f)
                {
                    float dt = Mathf.Min(Step, to - t);
                    t += dt;
                    var n = life.Now(p, t);
                    with?.Seen(p.index, ref n, t);
                    seen = body.Step(n, t, dt);
                }
                if (seen) Drawn(frames[f], body, (body.Now.at - eye).magnitude < NearTo, hat(p.index));
            }
        }
    }

    void Drawn(Scene.Plain to, LiveBody body, bool whole, bool hat)
    {
        var n = body.Now;
        var shape = Shape(body.who.row.model, whole);
        var pose = body.pose;
        var moved = (Vector3[])shape.points.Clone();
        for (int i = 0; i < body.face.Length; i++) shape.Moved(moved, PersonFace.Names[i], body.face[i]);
        for (int i = 0; i < PeopleRows.FaceNumbers.Length; i++) shape.Moved(moved, PeopleRows.FaceNumbers[i], Rows.FaceMoved(body.who.row, i));
        shape.Moved(moved, PersonShape.Seated, PersonShape.SeatedShare(pose));
        if (hat) shape.Moved(moved, PersonShape.UnderHat, 1f);
        var laid = shape.Laid(pose, moved);
        var normals = shape.CornerNormals(laid);
        var turn = Quaternion.Euler(0f, n.turn, 0f);
        for (int f = 0; f < shape.Triangles; f++)
        {
            if (!hat && shape.parts[f] is PersonPiece.Hat or PersonPiece.Band) continue;
            var uv = Uv(Rows.Recoloured(body.who.row, shape.parts[f], shape.colours[f]));
            Vector3 P(int k) => n.at + turn * laid[shape.corners[f * 3 + k]];
            Vector3 N(int k) => turn * normals[f * 3 + k];
            Face(to, P(0), P(1), P(2), N(0), N(1), N(2), uv);
        }
        foreach (bool other in new[] { false, true })
        {
            var t = other ? n.act.other : n.act.thing;
            if (t == PersonThing.None || n.share < 0.5f) continue;
            var (at, by) = PersonThings.At(t, pose, n.act, other);
            var s = t == PersonThing.Net ? PersonThings.NetOver(pose) : PersonThings.Of(t);
            if (t == PersonThing.Net) (at, by) = (Vector3.zero, Quaternion.identity);
            Put(to, s, n.at + turn * at, turn * by, t == PersonThing.Net ? 1f : pose.frame.share);
        }
        if (n.stay.post is { stool: true } post) Put(to, PersonThings.StoolOf(post.seat), post.at, turn, 1f);
    }

    void Put(Scene.Plain to, HeldShape s, Vector3 at, Quaternion turn, float size)
    {
        for (int i = 0; i < s.points.Count; i += 3)
        {
            var n = turn * s.normals[i];
            Face(to, at + turn * s.points[i] * size, at + turn * s.points[i + 1] * size, at + turn * s.points[i + 2] * size, n, n, n, Uv(s.colours[i]));
        }
    }

    static void Face(Scene.Plain s, Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc, Vector2 uv)
    {
        int at = s.vertices.Count;
        s.vertices.Add(a);
        s.vertices.Add(b);
        s.vertices.Add(c);
        s.normals.Add(na);
        s.normals.Add(nb);
        s.normals.Add(nc);
        for (int i = 0; i < 3; i++)
        {
            s.own.Add(uv);
            s.triangles.Add(at + i);
        }
    }
}
