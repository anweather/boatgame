// Twelve people of a great city laid in a row for a sheet (#562, making/city_sheet.py draws it): today's pegs or the city's own, whoever the city's own trades and ages give, each at something of their day; and the cities' files packed for the game (Keep).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class CitySheet
{
    static readonly (CityStance stance, PersonAge age, string thing, bool bench)[] twelve =
    {
        (CityStance.Walking, PersonAge.Grown, null, false), (CityStance.Carrying, PersonAge.Grown, "work", false), (CityStance.Standing, PersonAge.Grown, null, false), (CityStance.Standing, PersonAge.Child, null, false), (CityStance.AtWork, PersonAge.Grown, null, false), (CityStance.Standing, PersonAge.Old, null, false),
        (CityStance.Buying, PersonAge.Grown, null, false), (CityStance.Keeping, PersonAge.Grown, null, false), (CityStance.Carrying, PersonAge.Grown, "work", false), (CityStance.Playing, PersonAge.Child, null, false), (CityStance.Crafting, PersonAge.Grown, null, false), (CityStance.Standing, PersonAge.Grown, null, false),
    };

    public static int Keep(string near, string[] cities)
    {
        string people = Path.Combine(CityFolkPosed.Root, "unity", "Assets", "Boat", "People");
        foreach (string city in cities)
        {
            byte[] kept = CityPacking.From(people, near, city);
            string to = CityFolkPosed.Kept(city);
            Directory.CreateDirectory(Path.GetDirectoryName(to));
            File.WriteAllBytes(to, kept);
            var w = new CityWardrobe(kept);
            Console.WriteLine($"{city}: {kept.Length / 1024} KB, {w.builds.Count} outfits; triangles " + string.Join("; ", w.builds.Select(b => $"{b.outfit} {string.Join("/", b.shapes.Select(s => s.Triangles))}")));
        }
        return 0;
    }

    public static List<FolkAsked> Twelve(CityWardrobe w)
    {
        var all = new List<FolkAsked>();
        var worn = new HashSet<int>();
        int who = 40;
        for (int i = 0; i < twelve.Length; i++)
        {
            var (stance, age, thing, bench) = twelve[i];
            int tries = 0;
            do who++;
            while (age == PersonAge.Grown && worn.Contains(CityActs.Outfit(w, who, age, null).build) && tries++ < 200);
            if (worn.Count >= w.builds.Count(b => b.age == PersonAge.Grown)) worn.Clear();
            if (age == PersonAge.Grown) worn.Add(CityActs.Outfit(w, who, age, null).build);
            float u = Seeded.Unit(who, 5), tall = age == PersonAge.Child ? Mathf.Lerp(0.95f, 1.35f, u) : age == PersonAge.Old ? Mathf.Lerp(1.5f, 1.72f, u) : Mathf.Lerp(1.55f, 1.84f, u);
            all.Add(new FolkAsked { who = who, at = new Vector3((i % 6 - 2.5f) * 0.95f + (i / 6) * 0.45f - 0.22f, i / 6 * 0.42f, i / 6 * 1.15f), heading = new Vector2(0.35f * Mathf.Sin(i * 2.4f), -1f), pace = 0.9f, tall = tall, age = age, stance = stance, thing = thing, bench = bench });
        }
        return all;
    }

    static FolkWeather Weather(string how) => how switch { "rain" or "rainwork" or "rainless" => new FolkWeather { rain = 0.8f }, "wind" => new FolkWeather { wind = 0.8f, cold = 0.6f }, _ => default };

    static List<FolkAsked> Working(List<FolkAsked> all) => all.Select(p =>
    {
        if (p.age != PersonAge.Grown) return p;
        p.stance = CityStance.AtWork;
        return p;
    }).ToList();

    public static void Kept(string to, List<(Vector3 at, Vector3 way, Color32 colour)> corners)
    {
        using var b = new BinaryWriter(File.Create(to));
        b.Write(corners.Count);
        foreach (var (a, n, c) in corners)
        {
            foreach (float v in new[] { a.x, a.y, a.z, n.x, n.y, n.z }) b.Write(v);
            b.Write(c.r);
            b.Write(c.g);
            b.Write(c.b);
            b.Write((byte)255);
        }
    }

    const string Faces = "face";
    const float FaceEvery = 0.12f;

    static int Talking(CityWardrobe w, int moment, string to)
    {
        const double began = 39.0;
        var listens = new FolkFace(61);
        int shut = Enumerable.Range(0, 1200).First(i => listens.Step(began + i / 60.0, false).x > 0.9f && i > 60);
        double world = began + shut / 60.0 + (moment - 3) * FaceEvery;
        var two = new[] { (w.builds.FindIndex(b => b.age == PersonAge.Grown), 1), (w.builds.FindLastIndex(b => b.age == PersonAge.Grown), 3) }.Select((c, i) => new FolkAsked { who = 60 + i, at = new Vector3(i * 0.62f - 0.31f, 0f, 0f), heading = new Vector2(i == 0 ? 0.3f : -0.3f, -1f), tall = 1.7f, age = PersonAge.Grown, stance = CityStance.Standing, keeps = true, act = PersonActs.Of(i == 0 ? "talking, standing" : "listening, standing"), cut = new FolkCut(c.Item1, c.Item2) }).ToList();
        var now = new List<FolkNow>();
        new CityFolk(w).Now(two, world, new Vector3(0f, 1.6f, 9f), now);
        var posed = new CityFolkPosed(w);
        var corners = new List<(Vector3 at, Vector3 way, Color32 colour)>();
        foreach (var f in now)
        {
            var face = new FolkFace(f.who);
            var last = Vector3.zero;
            for (int i = 0; began + i / 60.0 <= world + 1e-6; i++) last = face.Step(began + i / 60.0, f.now.act.speaks);
            posed.Lay(f, FolkLevel.Near, (a, n, c) => corners.Add((a, n, c)), last + new Vector3(1e-6f, 0f, 0f));
            Console.WriteLine($"  {w.builds[f.build].outfit}: lids {last.x:0.00}, open {last.y:0.00}, round {last.z:0.00}");
        }
        Kept(to, corners);
        Console.WriteLine($"{w.city} face: {corners.Count / 3} triangles, {corners.Count / 6} each");
        return 0;
    }

    static int Moments(CityWardrobe w, string how, string to)
    {
        var part = how.Split('=');
        var act = PersonActs.Of(part[1]);
        int many = 8, build = part.Length > 3 ? int.Parse(part[3]) : w.builds.FindIndex(b => b.age == PersonAge.Grown && !b.broad);
        var b = w.builds[build];
        float seconds = new PersonActing(w.moves).SecondsOf(act), wind = part.Length > 2 ? float.Parse(part[2], System.Globalization.CultureInfo.InvariantCulture) : 0f;
        var posed = new CityFolkPosed(w) { wind = new Vector3(-0.8f, 0f, 0.6f) * wind };
        var corners = new List<(Vector3 at, Vector3 way, Color32 colour)>();
        for (int i = 0; i < many; i++)
        {
            float t = seconds * i / (act.once || act.hands == HandJob.Dons ? many - 1 : many);
            posed.clock = 3.0 + i * 0.35;
            posed.Lay(new FolkNow { who = 7, build = build, look = 1, size = 1.7f / b.frame.height, cloaked = true, hooded = act.hands != HandJob.Dons || t > 0.8f * HandsInRain.DonSeconds(act), donned = act.hands == HandJob.Dons ? 0f : 1f, wet = 0.6f, now = new LiveNow { seen = true, at = new Vector3((i % 4 - 1.5f) * 1.1f, i / 4 * 0.42f, i / 4 * 1.3f) + Vector3.up * (b.sole * 1.7f / b.frame.height), turn = 180f + (i / 4 == 0 ? 25f : -35f), act = act, actTime = t, share = 1f, seat = PersonActing.SeatHigh } }, FolkLevel.Near, (a, n, c) => corners.Add((a, n, c)));
        }
        Kept(to, corners);
        Console.WriteLine($"{w.city} {act.name}: {posed.triangles} triangles, {posed.triangles / many} each");
        return 0;
    }

    public static int Write(string city, string how, string to)
    {
        var w = new CityWardrobe(File.ReadAllBytes(CityFolkPosed.Kept(city)));
        if (how.StartsWith("act=")) return Moments(w, how, to);
        if (how.StartsWith(Faces)) return Talking(w, int.Parse(how.Substring(Faces.Length)), to);
        var asked = Twelve(w);
        var corners = new List<(Vector3 at, Vector3 way, Color32 colour)>();
        int counted;
        if (how == "today")
        {
            var looks = KitBuildings.People(city == "rookery" ? "cliff" : city == "cap" ? "caps" : city);
            counted = asked.Sum(p => PegsPosed.Lay(p, looks, (a, n, c) => corners.Add((a, n, c))));
        }
        else
        {
            if (how is "work" or "rainwork") asked = Working(asked);
            var posed = new CityFolkPosed(w);
            var now = new List<FolkNow>();
            new CityFolk(w) { weather = Weather(how) }.Now(asked, 3.0, new Vector3(0f, 1.6f, -3f), now);
            foreach (var f in now) posed.Lay(f, how switch { "less" or "rainless" => FolkLevel.Less, "far" => FolkLevel.Far, "middle" => FolkLevel.Middle, _ => FolkLevel.Near }, (a, n, c) => corners.Add((a, n, c)));
            counted = posed.triangles;
            foreach (var f in now) Console.WriteLine($"  {w.builds[f.build].outfit} look {f.look}: {f.now.act.name}");
        }
        Kept(to, corners);
        Console.WriteLine($"{city} {how}: {counted} triangles, {counted / asked.Count} each");
        return 0;
    }
}
