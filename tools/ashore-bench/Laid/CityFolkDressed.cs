// A great city's people for the ashore bench as the game draws them (#562): today's plain figures (PegsPosed), or with -city-clothes everybody in their city's own clothes (CityFolkPosed), each as the figure that the nearest eye has them in; and what each eye's view costs in people, today and dressed: how many, triangles and draws.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class CityFolkDressed
{
    public const string Flag = "-city-clothes", RainFlag = "-city-rains";
    public static bool Rains => CommandLine.Has(RainFlag);
    static float? Asked(string name) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } v ? float.Parse(v, System.Globalization.CultureInfo.InvariantCulture) : null;
    public static readonly float? Shower = Asked("BENCH_SHOWER"), ShowerEnds = Asked("BENCH_SHOWER_ENDS");
    const float Comes = 14f, Heavy = 0.7f;

    public static float RainAt(float since) => since < 0f || since > ShowerEnds ? 0f : Mathf.Lerp(0.07f, Heavy, since / Comes);

    static FolkWeather Weather => Shower is { } since ? new FolkWeather { rain = RainAt(since) } : Rains ? new FolkWeather { rain = 0.8f } : default;

    public static Dictionary<int, FolkCut> Cut(string kit, IEnumerable<List<FolkAsked>> moments) => Of(kit) is { } posed ? FolkCut.Handed(posed.wardrobe, moments) : null;

    static Vector3 Face(in FolkNow f, double world)
    {
        var face = new FolkFace(f.who);
        var last = Vector3.zero;
        for (int i = 60; i >= 0; i--) last = face.Step(world - i / 30.0, f.now.act.speaks, f.now.act.look == FaceShape.Blink);
        return last;
    }

    static readonly Dictionary<string, CityFolkPosed> made = new();

    static CityFolkPosed Of(string kit)
    {
        if (CityWardrobe.Of(kit) is not { } city) return null;
        if (!made.TryGetValue(city, out var posed)) made[city] = posed = new CityFolkPosed(new CityWardrobe(File.ReadAllBytes(CityFolkPosed.Kept(city))));
        return posed;
    }

    public static Stand Stood(string name, List<FolkAsked> all, string kit, KitPeople looks, double world, List<Vector3> eyes, List<Vector3> lamps, Func<double, List<FolkAsked>> moments = null, IEnumerable<(StallCloth cloth, float share)> cloths = null)
    {
        var s = new ForestShapes.Shape();
        void Corner(Vector3 at, Vector3 way, Color32 colour)
        {
            Color c = ((Color)colour).linear;
            c.a = 0f;
            s.tris.Add(s.verts.Count);
            s.verts.Add(at);
            s.normals.Add(way);
            s.colors.Add(c);
            s.sway.Add(Vector4.zero);
        }
        Said(name, all, kit, looks, eyes);
        Console.WriteLine($"{name}, where most stand: {Crowds(all, 4)}");
        if (CommandLine.Has(Flag) && Of(kit) is { } posed)
        {
            var levels = new Dictionary<int, FolkLevel>();
            foreach (var eye in eyes)
                foreach (var (who, level) in Levels(all, eye))
                    levels[who] = levels.TryGetValue(who, out var was) && was < level ? was : level;
            var now = new List<FolkNow>();
            var folk = new CityFolk(posed.wardrobe);
            if (moments != null && Shower is { } since)
            {
                const double step = 0.1;
                for (double back = Mathf.Min(150f, since + 3f); back > step * 0.5; back -= step)
                {
                    folk.weather = new FolkWeather { rain = RainAt((float)(since - back)) };
                    folk.Now(moments(world - back), world - back, eyes[0], now);
                }
            }
            folk.weather = Weather;
            folk.Now(all, world, eyes.OrderBy(e => all.Count == 0 ? 0f : all.Min(p => (p.at - e).magnitude)).First(), now);
            (posed.wind, posed.clock) = (new Vector3(0.22f, 0f, 0.12f), world);
            foreach (var f in now) posed.Lay(f, levels[f.who], Corner, levels[f.who] == FolkLevel.Near ? Face(f, world) : default);
        }
        else
            foreach (var p in all) PegsPosed.Lay(p, looks, Corner);
        foreach (var p in all.Where(p => p.thing == CityActs.Lamp)) lamps.Add(p.at + new Vector3(0f, p.tall * 0.36f, 0f) + Quaternion.LookRotation(new Vector3(p.heading.x, 0f, p.heading.y)) * new Vector3(p.tall * 0.14f, 0f, 0.05f));
        foreach (var (cloth, share) in cloths ?? Enumerable.Empty<(StallCloth, float)>()) Sheet(cloth, share, Corner);
        if (s.verts.Count == 0) return null;
        var stand = new Stand(name, (s, 1e9f)) { foot = 1f, tint = new Vector4(0f, 0f, 1f, 1f), by = StandBy.Own, shadow = true };
        stand.places.Add(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one));
        return stand;
    }

    static void Sheet(StallCloth cloth, float share, Action<Vector3, Vector3, Color32> corner)
    {
        if (share <= 0f) return;
        var at = new Vector3[StallCloth.Points];
        cloth.Lay(share, at);
        var ways = new Vector3[StallCloth.Points * 2];
        var tris = StallCloth.Both();
        for (int t = 0; t < tris.Length; t += 3)
        {
            Vector3 a = at[tris[t] % at.Length], n = Vector3.Cross(at[tris[t + 1] % at.Length] - a, at[tris[t + 2] % at.Length] - a);
            for (int k = 0; k < 3; k++) ways[tris[t + k]] += n;
        }
        Color wet = KitMesh.ColourOf(CityLooks.Cloth);
        foreach (int i in tris) corner(at[i % at.Length], ways[i].normalized, wet);
    }

    static string Crowds(List<FolkAsked> all, int most)
    {
        var said = new List<string>();
        var taken = new List<Vector3>();
        foreach (var p in all.OrderByDescending(p => all.Count(o => (o.at - p.at).magnitude < 5f)))
        {
            if (taken.Any(t => (t - p.at).magnitude < 14f)) continue;
            taken.Add(p.at);
            var some = all.Where(o => (o.at - p.at).magnitude < 5f).ToList();
            float x = some.Average(o => o.at.x), z = some.Average(o => o.at.z);
            var way = Enumerable.Range(0, 16).Select(k => new Vector3(Mathf.Sin(k * Mathf.PI / 8f), 0f, Mathf.Cos(k * Mathf.PI / 8f))).OrderByDescending(w => some.Sum(o => Vector3.Dot(w, new Vector3(o.heading.x, 0f, o.heading.y).normalized)) + 0.8f * Mathf.Min(3f, all.Min(o => (o.at - new Vector3(x, p.at.y, z) - w * 7f).magnitude))).First();
            said.Add(FormattableString.Invariant($"{x + way.x * 7f:0.0}:{z + way.z * 7f:0.0}:1.6>{x:0.0}:{z:0.0}:1.1 ({some.Count})"));
            if (said.Count == most) break;
        }
        return string.Join(", ", said);
    }

    static List<(int who, FolkLevel level)> Levels(List<FolkAsked> all, Vector3 eye)
    {
        int near = 0;
        var levels = new List<(int, FolkLevel)>();
        foreach (var p in all.OrderBy(p => (p.at - eye).magnitude))
        {
            var level = CityFolk.LevelOf((p.at - eye).magnitude, near, null);
            if (level == FolkLevel.Near) near++;
            levels.Add((p.who, level));
        }
        return levels;
    }

    static void Said(string name, List<FolkAsked> all, string kit, KitPeople looks, List<Vector3> eyes)
    {
        if (Of(kit) is not { } posed) return;
        void Nothing(Vector3 a, Vector3 b, Color32 c) { }
        var now = new List<FolkNow>();
        foreach (var eye in eyes)
        {
            var some = all.OrderBy(p => (p.at - eye).magnitude).Take(120).Where(p => (p.at - eye).magnitude < SmallLevels.PeopleShownTo).ToList();
            var levels = Levels(some, eye).ToDictionary(l => l.who, l => l.level);
            new CityFolk(posed.wardrobe) { weather = Weather }.Now(some, 400.0, eye, now);
            int today = some.Sum(p => PegsPosed.Lay(p, looks, Nothing, (p.at - eye).magnitude > PeopleShapes.FarFrom)), todayDraws = some.Select(p => PegsPosed.Draws(p, looks, (p.at - eye).magnitude > PeopleShapes.FarFrom)).SelectMany(d => d).Distinct().Count();
            posed.triangles = 0;
            foreach (var f in now) posed.Lay(f, levels[f.who], Nothing);
            var held = now.Where(f => levels[f.who] != FolkLevel.Far).SelectMany(f => new[] { (f.now.act.thing, levels[f.who] == FolkLevel.Less), (f.now.act.other, levels[f.who] == FolkLevel.Less) }).Where(t => t.Item1 is not (PersonThing.None or PersonThing.Net)).Distinct().Count();
            int draws = now.Select(f => (f.build, levels[f.who])).Distinct().Count() + held + now.Where(f => f.cloaked && levels[f.who] is FolkLevel.Near or FolkLevel.Middle).Select(f => f.build).Distinct().Count() + now.Where(f => levels[f.who] != FolkLevel.Far && f.stand != WorkStand.None).Select(f => f.stand).Distinct().Count();
            Console.WriteLine($"{name} from {eye.x:0},{eye.z:0}: {some.Count} drawn ({string.Join(", ", levels.Values.GroupBy(l => l).OrderBy(g => g.Key).Select(g => $"{g.Count()} {g.Key}"))}); today {today} triangles in {todayDraws} draws, dressed {posed.triangles} in {draws}");
        }
    }
}
