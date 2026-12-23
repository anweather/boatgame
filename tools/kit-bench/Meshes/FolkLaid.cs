// The home village's people laid in the kit bench's scenes as the game would draw them (HomeVillageAlive, LiveBody): at a clock's hour, or frame by frame for a film (as each is asked for, so that a long one can be streamed), each with what they hold, painted in their own colours by one small picture. Near the eye the study's near figures if BENCH_PEOPLE names a folder of them (docs/design/studies/149-figures/people/making/crowd_shapes.py near <folder>), else and farther off the small far figures the game ships.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class FolkLaid
{
    public const int Side = 256;
    public const float NearTo = 16f, WarmUp = 2.5f, Step = 1f / 30f;

    public readonly List<Scene.Plain> frames = new();
    public IEnumerable<Scene.Plain> coming;
    public readonly Color[] colours = new Color[Side * Side];
    readonly ConcurrentDictionary<Color32, int> at = new();
    bool known;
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
        int i = at.TryGetValue(c, out int found) ? found : Added(c);
        return new Vector2((i % Side + 0.5f) / Side, (i / Side + 0.5f) / Side);
    }

    int Added(Color32 c)
    {
        if (known && coming != null) throw new InvalidOperationException($"a colour of the people's was not named before the film began: {c}");
        lock (colours)
        {
            if (at.TryGetValue(c, out int i)) return i;
            i = at.Count;
            colours[i] = new Color(c.r / 255f, c.g / 255f, c.b / 255f);
            at[c] = i;
            return i;
        }
    }

    public static FolkLaid Of(string key, float hour, float[] seconds, Vector3 eye, bool streamed = false) => key == HomeVillageMade.Key ? Home(HomeVillageMade.Plan, hour, seconds, eye, streamed) : null;

    static FolkLaid Home(HomeVillagePlan plan, float hour, float[] seconds, Vector3 eye, bool streamed)
    {
        var crowd = HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan);
        var alive = HomeVillageAlive.Of(plan, crowd, Rows, Frames, 3);
        var laid = new FolkLaid();
        var coming = laid.Lay(alive.life, hour * alive.secondsAnHour, seconds, eye, i => HomeCast.All[i].hat && hour < 17f);
        if (streamed) laid.coming = coming;
        else laid.frames.AddRange(coming);
        return laid;
    }

    public static Scene.Plain Frame(int f, Scene.Picture painted) => new() { look = "people", paint = "", painted = painted, frame = f, colour = Color.white, smoothness = 0.16f, twoSided = true };

    public Scene.Picture Painted() => new() { name = "people", size = Side, pixels = colours };

    public IEnumerable<Scene.Plain> Lay(VillageLife life, float start, float[] seconds, Vector3 eye, Func<int, bool> hat)
    {
        var acting = new PersonActing(Moves());
        var painted = Painted();
        var bodies = life.people.Select(p => new LiveBody(p, acting, life.seed)).ToArray();
        Coloured(life, bodies);
        return Laid(life, bodies, painted, start, seconds, eye, hat);
    }

    IEnumerable<Scene.Plain> Laid(VillageLife life, LiveBody[] bodies, Scene.Picture painted, float start, float[] seconds, Vector3 eye, Func<int, bool> hat)
    {
        float t = start + seconds[0] - WarmUp;
        for (int n = 0; n < seconds.Length; n++)
        {
            int f = n;
            var frame = Frame(f, painted);
            float to = start + seconds[f], from = t;
            var seenOf = new bool[bodies.Length];
            var each = new Scene.Plain[bodies.Length];
            for (int i = 0; i < bodies.Length; i++)
            {
                for (t = from; t < to - 1e-4f;)
                {
                    float dt = Mathf.Min(Step, to - t);
                    t += dt;
                    seenOf[i] = bodies[i].Step(life, t, dt);
                }
            }
            Parallel.For(0, bodies.Length, i =>
            {
                each[i] = Frame(f, painted);
                if (seenOf[i]) Drawn(each[i], bodies[i], (bodies[i].Now.at - eye).magnitude < NearTo, hat(life.people[i].index));
            });
            foreach (var one in each) frame.Joined(one);
            yield return frame;
        }
    }

    void Coloured(VillageLife life, LiveBody[] bodies)
    {
        foreach (var p in life.people)
            foreach (bool whole in near == null ? new[] { false } : new[] { false, true })
            {
                var shape = Shape(p.row.model, whole);
                for (int f = 0; f < shape.Triangles; f++) Uv(Rows.Recoloured(p.row, shape.parts[f], shape.colours[f]));
            }
        foreach (PersonThing t in Enum.GetValues(typeof(PersonThing)))
            if (t != PersonThing.None && t != PersonThing.Net)
                foreach (var c in PersonThings.Of(t).colours) Uv(c);
        foreach (var c in PersonThings.StoolOf(0.4f).colours) Uv(c);
        if (bodies.Length > 0)
            foreach (var c in PersonThings.NetOver(bodies[0].pose).colours) Uv(c);
        known = true;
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
