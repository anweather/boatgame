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

    static FolkWeather Weather(string how) => how switch { "rain" or "rainwork" => new FolkWeather { rain = 0.8f }, "wind" => new FolkWeather { wind = 0.8f, cold = 0.6f }, _ => default };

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

    public static int Write(string city, string how, string to)
    {
        var w = new CityWardrobe(File.ReadAllBytes(CityFolkPosed.Kept(city)));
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
            foreach (var f in now) posed.Lay(f, how switch { "less" => FolkLevel.Less, "far" => FolkLevel.Far, "middle" => FolkLevel.Middle, _ => FolkLevel.Near }, (a, n, c) => corners.Add((a, n, c)));
            counted = posed.triangles;
            foreach (var f in now) Console.WriteLine($"  {w.builds[f.build].outfit} look {f.look}: {f.now.act.name}");
        }
        Kept(to, corners);
        Console.WriteLine($"{city} {how}: {counted} triangles, {counted / asked.Count} each");
        return 0;
    }
}
