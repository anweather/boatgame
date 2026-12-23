// The views of experiment #1151 drawn with no Unity (Look), today's stream on the left and the stepped on the right: from its bank, from above as a plan, and as a short film's frames; a figure 1.8 m tall stands on the bank for scale.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class Views
{
    public const float Clock = 100f, FilmRate = 30f;

    public struct Stand
    {
        public string name, which;
        public int line;
        public float along, aside, high, pitch, fov, figure, figureAside;
        public bool up;
    }

    public static readonly Stand[] All =
    {
        new Stand { name = "forest-up", which = "forest", line = 1, along = 22f, aside = 3f, high = 1.7f, pitch = -4f, fov = 60f, up = true, figure = 13f, figureAside = -3.6f },
        new Stand { name = "forest-down", which = "forest", line = 1, along = 18f, aside = -3f, high = 1.7f, pitch = -18f, fov = 60f, figure = 31f, figureAside = -4.5f },
        new Stand { name = "forest-from-the-beach", which = "forest", line = 1, along = 45f, aside = -3f, high = 1.7f, pitch = 0f, fov = 60f, up = true, figure = 33f, figureAside = 4.5f },
        new Stand { name = "home-first-up", which = "home", line = 1, along = 345f, aside = 3f, high = 1.7f, pitch = -6f, fov = 60f, up = true, figure = 333f, figureAside = -4f },
        new Stand { name = "home-third-up", which = "home", line = 3, along = 500f, aside = -3f, high = 1.7f, pitch = -4f, fov = 60f, up = true, figure = 487f, figureAside = 4f },
        new Stand { name = "home-third-down", which = "home", line = 3, along = 470f, aside = 3f, high = 1.7f, pitch = -16f, fov = 60f, figure = 487f, figureAside = 4.5f },
    };

    static Vector2 On(Water w, Stand v, float along, float aside, out int i)
    {
        var l = w.lines[v.line];
        i = Mathf.Clamp(Mathf.RoundToInt(along / Water.Every), 0, l.Length - 1);
        return l[i].at + l[i].side * aside;
    }

    public static (Vector3 eye, Vector3 at) Place(Water w, Stand v)
    {
        var l = w.lines[v.line];
        var xz = On(w, v, v.along, v.aside, out int i);
        int j = Mathf.Clamp(i + (v.up ? -80 : 80), 0, l.Length - 1);
        var eye = new Vector3(xz.x, w.island.plan.Height(xz) + v.high, xz.y);
        var to = new Vector2(l[j].at.x - xz.x, l[j].at.y - xz.y).normalized;
        return (eye, eye + new Vector3(to.x, Mathf.Tan(v.pitch * Mathf.Deg2Rad), to.y) * 10f);
    }

    public static Picture Beside(IReadOnlyList<Picture> pics, int gap = 6)
    {
        int wide = -gap, high = 0;
        foreach (var p in pics)
        {
            wide += p.width + gap;
            high = Mathf.Max(high, p.height);
        }
        var all = new Picture(wide, high);
        int x0 = 0;
        foreach (var p in pics)
        {
            for (int y = 0; y < p.height; y++) Array.Copy(p.rgb, y * p.width * 3, all.rgb, (y * wide + x0) * 3, p.width * 3);
            x0 += p.width + gap;
        }
        return all;
    }

    sealed class Pair
    {
        public RaisedIsland was, now;
        public Water water;
    }

    static readonly Dictionary<string, Pair> made = new();

    static Pair Of(string which, int seed)
    {
        if (made.TryGetValue(which, out var pair)) return pair;
        var plan = Program.Island(which, seed);
        pair = new Pair { was = Standing.Laid(which, plan, seed, false), now = Standing.Laid(which, plan, seed, true) };
        pair.water = new Water(pair.was);
        return made[which] = pair;
    }

    static (Look was, Look now, Vector3 eye, Vector3 at) Set(Stand v, int seed)
    {
        var pair = Of(v.which, seed);
        var (eye, at) = Place(pair.water, v);
        var looks = new[] { new Look(pair.was, eye, 90f), new Look(pair.now, eye, 90f) };
        if (v.figure > 0f)
        {
            var xz = On(pair.water, v, v.figure, v.figureAside, out _);
            foreach (var look in looks) look.Figure(new Vector3(xz.x, look.GroundAt(xz), xz.y));
        }
        return (looks[0], looks[1], eye, at);
    }

    public static void Take(string folder, int seed, int wide = 800, int high = 450)
    {
        Directory.CreateDirectory(folder);
        foreach (var v in All)
        {
            var (was, now, eye, at) = Set(v, seed);
            Beside(new[] { was.Draw(eye, at, v.fov, wide, high, Clock), now.Draw(eye, at, v.fov, wide, high, Clock) }).Save(Path.Combine(folder, v.name + ".png"));
            float yaw = Mathf.Repeat(Mathf.Atan2(at.x - eye.x, at.z - eye.z) * Mathf.Rad2Deg, 360f);
            Console.WriteLine($"{v.name}: ground:{eye.x:0.0},{eye.z:0.0},{v.high:0.0} yaw {yaw:0} pitch {v.pitch:0}; {Hidden(v, seed, eye, at)}");
        }
    }

    static string Hidden(Stand v, int seed, Vector3 eye, Vector3 at)
    {
        var island = Of(v.which, seed).was;
        var plan = island.plan;
        var from = new Vector2(eye.x, eye.z);
        var way = (new Vector2(at.x, at.z) - from).normalized;
        var stems = new List<(string what, Vector2 at)>();
        foreach (var t in plan.tall != null ? ForestTrees.Place(plan) : GrownForest.Place(plan, island.heights, island.n, island.step)) stems.Add((t.kind.ToString(), plan.centre + t.Local));
        if (island.Of<PalmsStep.Made>().palms is { } palms) foreach (var p in palms) stems.Add(("palm", plan.centre + p.Foot));
        var near = new List<string>();
        foreach (var (what, stem) in stems)
        {
            float ahead = Vector2.Dot(stem - from, way), aside = Vector2.Dot(stem - from, new Vector2(-way.y, way.x));
            if (ahead > -0.5f && ahead < 16f && Mathf.Abs(aside) < 1f + ahead * 0.35f) near.Add($"{what} {ahead:0.0} m ahead {aside:+0.0;-0.0} aside");
        }
        return near.Count == 0 ? "nothing stands in the way" : string.Join(", ", near);
    }

    public static void Plan(string folder, int seed, int wide = 1000, int high = 420)
    {
        Directory.CreateDirectory(folder);
        foreach (var (which, line, along, up) in new[] { ("forest", 1, 27f, 42f), ("home", 3, 480f, 48f) })
        {
            var pair = Of(which, seed);
            var l = pair.water.lines[line];
            int i = Mathf.RoundToInt(along / Water.Every);
            var way = (l[i + 150].at - l[i - 150].at).normalized;
            var across = new Vector2(-way.y, way.x);
            var middle = new Vector3(l[i].at.x, l[i].y, l[i].at.y);
            var eye = middle + new Vector3(across.x, 0f, across.y) * 0.4f + Vector3.up * up;
            var pics = new List<Picture>();
            foreach (var island in new[] { pair.was, pair.now }) pics.Add(new Look(island, eye, 70f).Draw(eye, middle, 30f, wide, high, Clock));
            pics[0].Save(Path.Combine(folder, $"plan-{which}-today.png"));
            pics[1].Save(Path.Combine(folder, $"plan-{which}-stepped.png"));
        }
    }

    public static void Film(string folder, string name, int seed, float seconds, int wide = 640, int high = 360)
    {
        var v = Array.Find(All, x => x.name == name);
        var (was, now, eye, at) = Set(v, seed);
        string frames = Path.Combine(folder, name + "-frames");
        Directory.CreateDirectory(frames);
        int count = Mathf.RoundToInt(seconds * FilmRate);
        for (int f = 0; f < count; f++)
        {
            float clock = Clock + f / FilmRate;
            Beside(new[] { was.Draw(eye, at, v.fov, wide, high, clock), now.Draw(eye, at, v.fov, wide, high, clock) }, 4).Save(Path.Combine(frames, $"f{f:0000}.png"));
        }
        Console.WriteLine($"{name}: {count} frames");
    }
}
