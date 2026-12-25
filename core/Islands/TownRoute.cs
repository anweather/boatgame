// A person's first quarter of an hour in a town (tools/kit-bench/walks/*.json: places by name in the ground's metres, each with what the eye rests on), walked for certain: every place stood on and every leg between two found on the same drawn columns the town is walked on (TownWalk), up its ladders by their rungs; how many metres and minutes it is, and what stops it. `dotnet run --project core/Islands -c Release -- route <walks/file.json> [...]`.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public sealed class RoutePlace
{
    public string name { get; set; }
    public string say { get; set; }
    public string home { get; set; }
    public float[] at { get; set; }
    public float up { get; set; }
    public bool level { get; set; }
    public float stay { get; set; }
}

public sealed class RouteLook
{
    public float from { get; set; }
    public RoutePlace to { get; set; }
}

public sealed class RouteTake
{
    public float pace { get; set; } = TownRoute.Pace;
    public RoutePlace[] places { get; set; }
    public RouteLook[] looks { get; set; }
}

public sealed class RouteFile
{
    public string name { get; set; }
    public string key { get; set; }
    public RouteTake[] takes { get; set; }
}

public sealed class TownRoute
{
    public const float Pace = 1.2f, ClimbPace = 0.4f, TurnsAtLeast = 0.5f;
    static readonly JsonSerializerOptions lenient = new() { NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals };

    public readonly List<string> faults = new();
    public readonly List<(string name, Vector3 at, float metres, float climbed)> legs = new();
    public float Metres => legs.Sum(l => l.metres);
    public float Minutes { get; private set; }

    public static RouteFile Read(string file) => JsonSerializer.Deserialize<RouteFile>(File.ReadAllText(file), lenient);

    static Vector3 World(TownWalked town, RoutePlace p)
    {
        if (p.home != null) return town.sources.First(s => s.building >= 0 && s.name == p.home).World(new Vector3(p.at[0], p.up, p.at[1]));
        return new Vector3(p.at[0], p.level ? p.up : Mathf.Max(town.ground.Height(p.at[0], p.at[1]), town.ground.Water) + p.up, p.at[1]);
    }

    public TownRoute(TownWalked town, RouteFile file)
    {
        var ladders = town.Climbs.Where(c => c.ByHand).Select(c => (c.Foot, c.Head)).ToList();
        foreach (var take in file.takes)
        {
            Vector3? last = null;
            foreach (var p in take.places)
            {
                var at = World(town, p);
                string who = $"{p.name} ({at.x:0.0}, {at.y:0.0}, {at.z:0.0})";
                Minutes += p.stay / 60f;
                if (!town.walk.Been(at, TurnsAtLeast, 0.35f))
                {
                    var by = town.walk.Near(at, 3f, 1.5f, 1.5f).Where(q => q.reached).OrderBy(q => Vector3.Distance(q.at, at)).Take(1).Select(q => $"; the nearest is {q.at.x:0.0}, {q.at.y:0.00}, {q.at.z:0.0}");
                    faults.Add($"{who}: nobody comes to stand there{string.Concat(by)}");
                    last = null;
                    continue;
                }
                if (last is { } from)
                {
                    var way = town.walk.Way(from, at, ladders);
                    if (way == null) faults.Add($"{who}: no way to it from the place before");
                    else
                    {
                        float metres = 0f, climbed = 0f, minutes = 0f;
                        for (int i = 4; i < way.Count + 3; i += 4)
                        {
                            Vector3 a = way[i - 4], b = way[Mathf.Min(i, way.Count - 1)];
                            float flat = new Vector2(b.x - a.x, b.z - a.z).magnitude, rise = b.y - a.y;
                            metres += flat;
                            climbed += Mathf.Max(0f, rise);
                            minutes += (flat / take.pace + (Mathf.Abs(rise) > 1f ? Mathf.Abs(rise) / ClimbPace : 0f)) / 60f;
                        }
                        Minutes += minutes;
                        legs.Add((p.name, at, metres, climbed));
                    }
                }
                last = at;
            }
            foreach (var l in take.looks ?? Array.Empty<RouteLook>())
                if (l.from < 0f || l.from > take.places.Length - 1) faults.Add($"a look from place {l.from} of {take.places.Length}");
        }
    }

    public static int Run(string[] args)
    {
        int wrong = 0;
        foreach (string file in args.Skip(1))
        {
            var walk = Read(file);
            var town = new TownWalked(walk.key);
            var route = new TownRoute(town, walk);
            Console.WriteLine($"{walk.name}: {route.legs.Count + 1} places, {route.Metres:0} m, {route.legs.Sum(l => l.climbed):0} m climbed, {route.Minutes:0.0} minutes with its stops");
            foreach (var (name, at, metres, climbed) in route.legs) Console.WriteLine($"  {metres,5:0} m, up {climbed,3:0}: {name} ({at.x:0.0}, {at.y:0.0}, {at.z:0.0})");
            foreach (string f in route.faults) Console.WriteLine($"  FAULT {f}");
            wrong += route.faults.Count;
        }
        return wrong > 0 ? 1 : 0;
    }
}
