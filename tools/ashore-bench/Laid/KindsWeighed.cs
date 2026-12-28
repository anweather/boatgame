// What a house of each great city's kinds weighs (#1794, brief 509): `ashorelaid.dll kinds-weighed <city> [type]` lays twelve houses of each kind that people live in and says its triangles, and of one type which looks and shapes they are in.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class KindsWeighed
{
    public const int Many = 12;

    public static KitRecipe[] Of(string city, string type) => Enumerable.Range(0, Many).Select(k => KitBuildings.Make(KitBuildings.City(city), Array.Find(KitBuildings.City(city).types, t => t.name == type), 13 + k * 7, k)).ToArray();

    public static int Said(string city, string type)
    {
        foreach (var t in KitBuildings.City(city).types.Where(t => type == null ? t.role is BuildingRole.House or BuildingRole.PoorHouse : t.name == type))
        {
            var made = Of(city, t.name);
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0} {1}: {2:0} triangles on average, {3} to {4}", city, t.name, made.Average(r => CityWeighed.Whole(r)), made.Min(r => CityWeighed.Whole(r)), made.Max(r => CityWeighed.Whole(r))));
            if (type == null) continue;
            var by = new Dictionary<string, (int many, long tris)>();
            foreach (var r in made)
                foreach (var g in r.near.Concat(r.glows))
                {
                    var one = new KitMesh();
                    one.Add(g, Vector3.zero, Quaternion.identity);
                    string key = $"{g.look} {g.shape} {g.part}";
                    var was = by.GetValueOrDefault(key);
                    by[key] = (was.many + 1, was.tris + one.Triangles);
                }
            foreach (var (key, (many, tris)) in by.OrderByDescending(p => p.Value.tris)) Console.WriteLine($"  {key}: {many / (float)Many:0.0} of them, {tris / Many} triangles");
            foreach (var g in made.SelectMany(r => r.grown).GroupBy(g => g.look)) Console.WriteLine($"  grown {g.Key}: {g.Sum(x => x.triangles.Count / 3) / Many} triangles");
        }
        return 0;
    }
}
