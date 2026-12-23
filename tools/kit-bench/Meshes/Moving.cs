// What moves by itself in a film's take (tools/kit-bench/walk-film.mjs), made anew for each frame as one mesh of small colours: people who walk a way found for them on the drawn triangles, foot by foot, step aside for the one who films and look at them, people who stand, sit and work and are never quite still, birds that wheel or come home, and the water a living place throws (PlaceMoment.spray).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public sealed class MovingWalker
{
    public float[][] way { get; set; }
    public float pace { get; set; }
    public float start { get; set; }
    public int number { get; set; }
    public string pose { get; set; }
    public float tall { get; set; }
}

public sealed class MovingStander
{
    public float[] at { get; set; }
    public float turn { get; set; }
    public string pose { get; set; }
    public int number { get; set; }
    public float tall { get; set; }
    public bool old { get; set; }
}

public sealed class MovingBirds
{
    public int count { get; set; }
    public float[] home { get; set; }
    public float[] from { get; set; }
    public float round { get; set; }
    public float high { get; set; }
    public float size { get; set; }
}

public sealed class MovingFrame
{
    public int n { get; set; }
    public float t { get; set; }
    public float[] eye { get; set; }
    public float[] at { get; set; }
}

public sealed class MovingAsk
{
    public string key { get; set; }
    public string hour { get; set; }
    public float clock { get; set; }
    public MovingWalker[] walkers { get; set; }
    public MovingStander[] folk { get; set; }
    public MovingBirds[] birds { get; set; }
    public MovingFrame[] frames { get; set; }
}

public static class Moving
{
    const float SeenTo = 85f, Cycle = 1.24f, Stance = 0.58f, Aside = 1.15f, LooksFrom = 6f;

    static float U(int n, int salt) => 0.5f + 0.5f * TestGround.Hash(n * 31 + 7, salt, 9801);

    static Vector3 V(float[] p) => new(p[0], p[1], p[2]);

    static float Smooth(float v)
    {
        v = Mathf.Clamp01(v);
        return v * v * (3f - 2f * v);
    }

    sealed class Way
    {
        readonly Vector3[] points;
        readonly float[] far;
        public readonly float length;

        public Way(float[][] way)
        {
            points = way.Select(V).ToArray();
            for (int round = 0; round < 24; round++)
                for (int i = 1; i + 1 < points.Length; i++)
                {
                    var mid = (points[i - 1] + points[i + 1]) * 0.5f;
                    points[i] = new Vector3(Mathf.Lerp(points[i].x, mid.x, 0.5f), points[i].y, Mathf.Lerp(points[i].z, mid.z, 0.5f));
                }
            far = new float[points.Length];
            for (int i = 1; i < points.Length; i++) far[i] = far[i - 1] + new Vector2(points[i].x - points[i - 1].x, points[i].z - points[i - 1].z).magnitude;
            length = far[^1];
        }

        public Vector3 At(float d)
        {
            int k = Array.BinarySearch(far, Mathf.Clamp(d, 0f, length));
            if (k < 0) k = ~k;
            if (k <= 0) return points[0];
            if (k >= far.Length) return points[^1];
            return Vector3.Lerp(points[k - 1], points[k], (d - far[k - 1]) / Mathf.Max(1e-4f, far[k] - far[k - 1]));
        }

        public float Level(float d) => Enumerable.Range(-3, 7).Average(k => At(d + 0.08f * k).y);

        public Vector3 Along(float d)
        {
            var a = At(d - 0.35f);
            var b = At(d + 0.35f);
            var way = new Vector3(b.x - a.x, 0f, b.z - a.z);
            return way.sqrMagnitude < 1e-6f ? Vector3.forward : way.normalized;
        }
    }

    static float Turned(float from, Vector3 at, Vector3 to, float most) => Mathf.Clamp(Mathf.DeltaAngle(from, Mathf.Atan2(to.x - at.x, to.z - at.z) * Mathf.Rad2Deg), -most, most);

    static void Stander(PlacePerson p, float t, Vector3 eye, Skins into)
    {
        var b = Body.Posed(p);
        float own = 6.28f * U(p.number, 1), slow = 0.7f + 0.5f * U(p.number, 2), breath = Mathf.Sin(1.5f * slow * t + own), s = b.size;
        b.hips += Vector3.up * (0.006f * breath * s);
        float near = Vector3.Distance(eye, p.at + Vector3.up * 1.5f), glance = Smooth((LooksFrom - near) / 2f) * (U(p.number, 3) < 0.75f ? 1f : 0f), to = Turned(p.turn, p.at, eye, 75f);
        if (Mathf.Abs(Mathf.DeltaAngle(p.turn, Mathf.Atan2(eye.x - p.at.x, eye.z - p.at.z) * Mathf.Rad2Deg)) > 110f) glance = 0f;
        float roam = 26f * Mathf.Sin(0.31f * slow * t + own) * Mathf.Abs(Mathf.Sin(0.17f * t + 2f * own));
        b.headYaw = Mathf.Lerp(b.headYaw * 0.4f + roam, to, glance);
        if (glance > 0.5f) b.headPitch = Mathf.Lerp(b.headPitch, 0f, glance);
        var by = Quaternion.Euler(0f, p.turn, 0f);
        float hands = Mathf.Sin(2.6f * slow * t + own), other = Mathf.Sin(3.1f * slow * t + 1.3f + own);
        switch (p.pose)
        {
            case PersonPose.Work or PersonPose.Mend or PersonPose.Squat or PersonPose.Reach:
                b.handLeft += by * new Vector3(0.03f * other, 0.045f * hands, 0.05f * other) * s;
                b.handRight += by * new Vector3(0.05f * hands, 0.05f * other, 0.07f * hands) * s;
                b.lean += 2.5f * hands;
                break;
            case PersonPose.Wave:
                b.handRight += by * new Vector3(0.13f * Mathf.Sin(5f * t + own), 0f, 0f) * s;
                break;
            default:
                float talks = Smooth(Mathf.Sin(0.43f * slow * t + 2f * own) * 3f - 1f);
                b.handRight = Vector3.Lerp(b.handRight, p.at + by * new Vector3(0.16f + 0.06f * hands, (PlacePerson.Seated(p.pose) ? 0.36f : 1.12f) + 0.06f * other, 0.34f) * s, p.pose is PersonPose.Stand or PersonPose.Sit ? talks : 0f);
                b.hips += by * new Vector3(0.012f * Mathf.Sin(0.5f * slow * t + own), 0f, 0f) * s;
                break;
        }
        b.Build(into);
    }

    static (float d, float moving) Gone(MovingWalker w, Way way, float t)
    {
        float d = w.pace * (t - w.start), left = way.length - d;
        if (d <= 0f) return (0f, 0f);
        return left <= 0f ? (way.length, 0f) : (d, Mathf.Min(Smooth(d / 0.5f), Smooth(left / 0.5f)));
    }

    static void Walker(MovingWalker w, Way way, float t, MovingFrame[] frames, int f, Skins into)
    {
        var (d, moving) = Gone(w, way, t);
        var eye = V(frames[f].eye);
        var at = way.At(d);
        at.y = way.Level(d);
        var along = way.Along(d);
        var side = new Vector3(along.z, 0f, -along.x);
        float off = 0f;
        for (int k = -36; k <= 36; k += 3)
        {
            int g = Mathf.Clamp(f + k, 0, frames.Length - 1);
            var then = V(frames[g].eye);
            var there = way.At(Gone(w, way, frames[g].t).d);
            if (Mathf.Abs(then.y - 1.6f - there.y) > 1.2f) continue;
            float lies = Vector3.Dot(then - there, side), ahead = Mathf.Abs(Vector3.Dot(then - there, along));
            if (ahead > 1.6f || Mathf.Abs(lies) >= Aside) continue;
            float push = (lies > 0f ? -1f : 1f) * (Aside - Mathf.Abs(lies)) * Smooth((1.6f - ahead) / 0.8f) * Smooth(1f - Mathf.Abs(k) / 36f);
            if (Mathf.Abs(push) > Mathf.Abs(off)) off = push;
        }
        at += side * off;
        float turn = Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg, tall = w.tall > 0f ? w.tall : 1.62f + 0.12f * U(w.number, 5);
        bool carries = w.pose == "carry";
        var p = new PlacePerson(at, turn, carries ? PersonPose.Carry : PersonPose.Walk, w.number, tall);
        if (moving <= 0f)
        {
            Stander(new PlacePerson(at, turn, carries ? PersonPose.Carry : PersonPose.Stand, w.number, tall), t, eye, into);
            return;
        }
        var b = Body.Posed(p);
        float s = b.size, cycle = Cycle * s, beat = d / cycle, half = Cycle * Stance * 0.5f;
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 Foot(float phase, float x)
        {
            float u = Mathf.Repeat(phase, 1f), z = u < Stance ? half - u * Cycle : Mathf.Lerp(-half, half, Smooth((u - Stance) / (1f - Stance))), lift = u < Stance ? 0f : 0.1f * Mathf.Sin(Mathf.PI * (u - Stance) / (1f - Stance));
            z *= moving;
            var foot = at + by * new Vector3(x, 0f, z) * s;
            foot.y = way.Level(d + z * s) + lift * moving * s;
            return foot;
        }
        float bob = 0.018f * Mathf.Cos(4f * Mathf.PI * beat);
        b.hips = at + by * new Vector3(0.014f * Mathf.Sin(2f * Mathf.PI * beat), 0.87f + bob, 0.02f) * s;
        b.footLeft = Foot(beat, -0.08f);
        b.footRight = Foot(beat + 0.5f, 0.08f);
        float swing = Mathf.Cos(2f * Mathf.PI * beat) * moving;
        b.handLeft = at + by * new Vector3(-0.25f, 0.84f + 0.05f * Mathf.Abs(swing), 0.03f - 0.23f * swing) * s;
        if (!carries) b.handRight = at + by * new Vector3(0.25f, 0.84f + 0.05f * Mathf.Abs(swing), 0.03f + 0.23f * swing) * s;
        else b.handRight += Vector3.up * (bob * s);
        b.lean = 3f;
        float glance = Smooth((LooksFrom - Vector3.Distance(eye, at + Vector3.up * 1.5f)) / 2f);
        if (Vector3.Dot(eye - at, along) < 0.2f) glance = 0f;
        b.headYaw = Mathf.Lerp(8f * Mathf.Sin(0.6f * t + w.number), Turned(turn, at, eye, 65f), glance);
        b.headPitch = 2f;
        b.Build(into);
        if (!carries) return;
        into.Turned("person jar", new Color(0.55f, 0.38f, 0.27f), b.Crown, by, new[] { (0f, 0.09f), (0.05f, 0.18f), (0.17f, 0.21f), (0.28f, 0.13f), (0.34f, 0.1f), (0.36f, 0.12f), (0.355f, 0f) }, Vector3.one * s, 14);
    }

    static readonly Color White = new(0.9f, 0.9f, 0.87f), Black = new(0.09f, 0.09f, 0.1f), Head = new(0.86f, 0.66f, 0.3f), Water = new(0.88f, 0.94f, 0.97f);

    static void Face(Skins.Skin s, Vector3 a, Vector3 b, Vector3 c, Vector3 n)
    {
        int first = s.vertices.Count;
        foreach (var p in new[] { a, b, c })
        {
            s.vertices.Add(p);
            s.normals.Add(n);
        }
        for (int i = 0; i < 3; i++) s.triangles.Add(first + i);
    }

    static (Vector3 at, float beats) Flown(MovingBirds f, int i, float t, int salt)
    {
        var home = V(f.home);
        float pace = 9f + 5f * U(i, salt + 1), flaps = 0.5f + 0.5f * Mathf.Sin(0.5f * t + 6.28f * U(i, salt + 2));
        if (f.from == null)
        {
            float round = f.round * (0.25f + 0.75f * Mathf.Sqrt(U(i, salt + 3))), hand = U(i, salt + 4) < 0.7f ? 1f : -1f, a = 6.283f * U(i, salt + 5) + hand * pace * t / round;
            var middle = home + new Vector3(f.round * 0.35f * (U(i, salt + 6) - 0.5f), f.high * (U(i, salt + 7) - 0.5f), f.round * 0.35f * (U(i, salt + 8) - 0.5f));
            return (middle + new Vector3(Mathf.Cos(a) * round, 0.05f * f.high * Mathf.Sin(0.4f * t + 6f * U(i, salt + 9)), Mathf.Sin(a) * round * 0.75f), flaps);
        }
        var from = V(f.from) + new Vector3(3f * f.round * (U(i, salt + 3) - 0.5f), 0.7f * f.high * (U(i, salt + 4) - 0.5f), 3f * f.round * (U(i, salt + 5) - 0.5f));
        var to = home + new Vector3(f.round * (U(i, salt + 6) - 0.5f), f.high * (U(i, salt + 7) - 0.5f), 0.25f * f.round * (U(i, salt + 8) - 0.5f));
        float far = Vector3.Distance(from, to), u = Mathf.Repeat(U(i, salt + 9) + pace * t / far, 1f);
        var at = Vector3.Lerp(from, to, u);
        float wide = 9f * Mathf.Sin(Mathf.PI * u);
        return (at + new Vector3(wide * Mathf.Sin(5f * u + 6f * U(i, salt + 10)), 5f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(7f * u + i), 0f), flaps);
    }

    static void Bird(MovingBirds f, int i, float t, int salt, Vector3 eye, Vector3 look, Skins into)
    {
        var (at, flaps) = Flown(f, i, t, salt);
        var off = at - eye;
        float away = off.magnitude;
        if (away < 3f || Vector3.Dot(off, look) < away * 0.45f) return;
        var way = (Flown(f, i, t + 0.06f, salt).at - at).normalized;
        if (way.sqrMagnitude < 0.5f) return;
        var side = Vector3.Cross(Vector3.up, way).normalized;
        var up = Vector3.Cross(way, side);
        float size = f.size * (0.85f + 0.3f * U(i, salt + 11)) * Mathf.Max(1f, away / 330f), beat = Mathf.Sin(t * (13f + 4f * U(i, salt + 12)) + i) * Mathf.Lerp(0.12f, 0.75f, Smooth(flaps * 2f - 0.6f));
        var white = into.Of("bird", White);
        var black = into.Of("bird tip", Black);
        Vector3 nose = at + way * (0.27f * size), tail = at - way * (0.25f * size), thick = side * (0.05f * size), deep = up * (0.045f * size);
        Face(white, nose, tail, at + thick + deep, up);
        Face(white, nose, tail, at - thick + deep, up);
        if (away < 90f)
        {
            Face(white, nose, tail, at + thick - deep, -up);
            Face(white, nose, tail, at - thick - deep, -up);
            Face(into.Of("bird head", Head), nose + way * (0.08f * size), nose - way * (0.05f * size) + thick * 0.8f, nose - way * (0.05f * size) - thick * 0.8f, up);
        }
        foreach (float e in new[] { -1f, 1f })
        {
            Vector3 root = at + way * (0.06f * size), elbow = root + side * (e * 0.24f * size) + up * (0.17f * beat * size) + way * (0.03f * size), tip = elbow + side * (e * 0.3f * size) + up * (0.3f * beat * size - 0.03f * size) - way * (0.12f * size);
            var back = way * (-0.13f * size);
            Face(white, root, elbow, elbow + back, up);
            Face(white, root, elbow + back, root + back * 1.2f, up);
            Face(away < 160f ? black : white, elbow, tip, elbow + back, up);
        }
    }

    static void Thrown(PlaceMoment m, Skins into)
    {
        var water = into.Of("thrown water", Water);
        int salt = 0;
        foreach (var (at, size, mist) in m.spray)
        {
            salt++;
            int count = mist ? 16 : 5;
            float reach = mist ? 1.7f * size : size, leaf = mist ? 0.03f + 0.045f * size : 0.8f * size;
            for (int k = 0; k < count; k++)
            {
                var way = new Vector3(U(k, salt) - 0.5f, U(k, salt + 1) - 0.5f, U(k, salt + 2) - 0.5f) * 2f;
                var by = Quaternion.Euler(360f * U(k, salt + 3), 360f * U(k, salt + 4), 0f);
                var p = at + way * reach;
                Face(water, p + by * new Vector3(-leaf, 0f, 0f), p + by * new Vector3(leaf, 0f, 0f), p + by * new Vector3(0f, mist ? leaf : 2f * leaf, 0f), Vector3.up);
            }
        }
    }

    public static int Made(string folder, string askFile)
    {
        var ask = JsonSerializer.Deserialize<MovingAsk>(File.ReadAllText(askFile));
        var place = PlaceList.Find(ask.key);
        var path = ask.frames.Where((_, i) => i % 6 == 0).Select(f => V(f.eye)).ToList();
        float Off(Vector3 p) => path.Min(e => Vector3.Distance(e, p + Vector3.up * 1.5f));
        var folk = new List<PlacePerson>();
        if (ask.hour != null && place.folk != null) folk.AddRange(place.folk(Enum.Parse<PlaceHour>(ask.hour, true)).Select((p, i) => p.pose is PersonPose.Walk or PersonPose.Run ? new PlacePerson(p.at, p.turn, PersonPose.Stand, p.number, p.tall, p.cloth, p.old, p.dress) : p));
        folk.AddRange(ask.folk.Select(f => new PlacePerson(V(f.at), f.turn, Enum.Parse<PersonPose>(f.pose, true), f.number, f.tall > 0f ? f.tall : 1.6f + 0.05f * (f.number % 4), null, f.old)));
        folk = folk.Where(p => Off(p.at) is > 0.75f and < SeenTo).ToList();
        var ways = ask.walkers.Select(w => new Way(w.way)).ToArray();
        for (int i = 0; i < ways.Length; i++)
            for (int j = 0; j < folk.Count; j++)
                if (Enumerable.Range(0, (int)(ways[i].length / 0.3f)).Any(k => Vector3.Distance(ways[i].At(0.3f * k), folk[j].at) < 0.5f)) Console.WriteLine($"walker {i} goes through a person at {folk[j].at}");
        Directory.CreateDirectory(Path.Combine(folder, "moving"));
        var made = new Skins[ask.frames.Length];
        var colours = new Dictionary<string, int>();
        var palette = new List<Color>();
        int mostVertices = 1, mostTriangles = 3;
        const int batch = 64;
        for (int from = 0; from < made.Length; from += batch)
        {
            int to = Math.Min(made.Length, from + batch);
            System.Threading.Tasks.Parallel.For(from, to, i =>
            {
                var f = ask.frames[i];
                Vector3 eye = V(f.eye), look = V(f.at) - eye;
                var s = made[i] = new Skins();
                bool Seen(Vector3 p) => Vector3.Distance(p, eye) < 9f || Vector3.Distance(p, eye) < SeenTo && Vector3.Dot(p - eye, look) > 0.3f * Vector3.Distance(p, eye);
                foreach (var p in folk) if (Seen(p.at)) Stander(p, f.t, eye, s);
                for (int k = 0; k < ways.Length; k++) if (Seen(ways[k].At(Gone(ask.walkers[k], ways[k], f.t).d))) Walker(ask.walkers[k], ways[k], f.t, ask.frames, i, s);
                for (int k = 0; k < ask.birds.Length; k++)
                    for (int n = 0; n < ask.birds[k].count; n++) Bird(ask.birds[k], n, f.t, 9900 + 20 * k, eye, look.normalized, s);
                if (place.alive != null) Thrown(place.alive(ask.clock + f.t, Array.Empty<Vector3>()), s);
            });
            for (int i = from; i < to; i++)
            {
                foreach (var (look, skin) in made[i].all)
                    if (!colours.ContainsKey(look))
                    {
                        colours[look] = palette.Count;
                        palette.Add(skin.colour);
                    }
                int vertices = made[i].all.Values.Sum(s => s.vertices.Count), triangles = made[i].all.Values.Sum(s => s.triangles.Count);
                (mostVertices, mostTriangles) = (Math.Max(mostVertices, vertices), Math.Max(mostTriangles, triangles));
            }
            System.Threading.Tasks.Parallel.For(from, to, i =>
            {
                using var file = new BinaryWriter(new BufferedStream(File.Create(Path.Combine(folder, "moving", $"{ask.frames[i].n:000000}.bin")), 1 << 18));
                file.Write(made[i].all.Values.Sum(s => s.vertices.Count));
                file.Write(made[i].all.Values.Sum(s => s.triangles.Count));
                foreach (var (look, s) in made[i].all)
                {
                    int c = colours[look];
                    for (int k = 0; k < s.vertices.Count; k++)
                        foreach (float v in new[] { s.vertices[k].x, s.vertices[k].y, s.vertices[k].z, s.normals[k].x, s.normals[k].y, s.normals[k].z, (c % 64 + 0.5f) / 64f, (c / 64 + 0.5f) / 64f }) file.Write(v);
                }
                int first = 0;
                foreach (var s in made[i].all.Values)
                {
                    foreach (int k in s.triangles) file.Write(first + k);
                    first += s.vertices.Count;
                }
                made[i] = null;
            });
        }
        var said = new Dictionary<string, object>();
        Program.Palette(folder, said, "moved", palette);
        File.WriteAllText(Path.Combine(folder, "moving.json"), JsonSerializer.Serialize(new { vertices = mostVertices, triangles = mostTriangles, painting = said["moved"], folk = folk.Count }));
        Console.WriteLine($"moving: {folk.Count} people in their places, {ways.Length} who walk, {ask.birds.Sum(b => b.count)} birds; at the most {mostTriangles / 3} triangles");
        return 0;
    }
}
