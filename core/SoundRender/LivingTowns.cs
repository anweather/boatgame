using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The great cities by ear (-ears; LivingScenes): each on the first seed that has it, its people and their day made as in play, heard for a while from its market, a lane of homes, its works or its quay.
public static partial class LivingScenes
{
    static readonly Dictionary<string, (LivingCity city, CityCrowd crowd, IslandShape shape)> towns = new();

    public static (LivingCity city, CityCrowd crowd, IslandShape shape) City(string theme)
    {
        if (towns.TryGetValue(theme, out var had)) return had;
        string voice = theme;
        theme = CityVoice.Of(voice)?.plan ?? voice;
        for (int seed = 1; seed < 40; seed++)
        {
            var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
            var ws = WorldSites.Make(seed, placed);
            if (!ws.cityKeys.Any(k => ws.ThemeOf(k).id == theme)) continue;
            int key = ws.cityKeys.First(k => ws.ThemeOf(k).id == theme);
            var p = placed.First(x => x.key == key);
            var (shape, sites) = IslandsKeptInTheCore.Settled(seed, p, SiteGrant.City, ws.OrderOf(p));
            var town = TalkTowns.From(seed, key, sites.city);
            TalkTowns.Land(town, shape);
            var crowd = new CityCrowd(new Folk(town));
            return towns[voice] = (new LivingCity(crowd, at => Mathf.Max(0f, shape.Height(at, out _, out _))) { day = 3 }, crowd, shape);
        }
        throw new InvalidOperationException("no seed has " + theme + ", only " + string.Join(" ", Enumerable.Range(1, 40).SelectMany(seed =>
        {
            var sites = WorldSites.Make(seed, IslandLayout.All(seed, Horizon.Avoid(seed)));
            return sites.cityKeys.Select(k => sites.ThemeOf(k).id);
        }).Distinct()));
    }

    static void Hours(string theme)
    {
        var (city, crowd, shape) = City(theme);
        var market = crowd.town.Spot(TalkSpotKind.Market).at;
        var souls = new List<LivingSoul>();
        var ear = new Vector3(market.x, shape.Height(market, out _, out _) + 1.6f, market.y);
        for (float h = 5f; h < 23f; h += 1f)
        {
            city.Hour = h;
            city.Near(ear, 60f, souls);
            Console.WriteLine($"{theme} {h:00} by the market {souls.Count}: talk {souls.Count(s => s.talks)}, walk {souls.Count(s => s.walks)}, " + string.Join(", ", souls.Where(s => !s.talks && !s.walks).GroupBy(s => s.does + (s.indoors ? " (in)" : "")).OrderByDescending(g => g.Count()).Take(9).Select(g => $"{g.Key} {g.Count()}")));
        }
        Console.WriteLine(theme + " things: " + string.Join(", ", city.Things.GroupBy(t => t.what).Select(g => $"{g.Key} {g.Count()}")) + "; built: " + string.Join(", ", crowd.town.spots.Where(s => s.building != null).Select(s => s.building).Distinct()));
        Console.WriteLine(theme + " trades: " + string.Join(", ", crowd.folk.people.GroupBy(p => p.trade).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}")));
    }

    public static Vector2 Stand(TalkTown town, string where, LivingCity city)
    {
        var market = town.Spot(TalkSpotKind.Market).at;
        if (where == "market") return market + new Vector2(4f, 3f);
        if (where == "quay") return town.Spot(TalkSpotKind.Quay).at;
        if (where == "works") return Worked(town, city);
        var home = town.homes.OrderBy(h => Mathf.Abs((h.at - market).magnitude - 110f)).First();
        return home.door + home.front * 2f;
    }

    static Vector2 Worked(TalkTown town, LivingCity city)
    {
        var trades = LivingDeeds.Things.Where(r => r.town == city.Town && !r.thing).Select(r => r.on).ToList();
        var spots = town.spots.Where(s => s.kind is TalkSpotKind.Works or TalkSpotKind.Yard).ToList();
        if (spots.Count == 0) return town.Spot(TalkSpotKind.Quay).at;
        var best = spots.OrderByDescending(s => city.Workers.Count(w => trades.Contains(w.trade) && (w.work.at - s.at).magnitude < 30f)).First();
        return (best.door == default ? best.at : best.door) + new Vector2(2f, 2f);
    }

    static void Town(string mode, string theme, float hour, float seconds, string where)
    {
        Mode(mode);
        var (city, crowd, shape) = City(theme);
        var town = crowd.town;
        var at = Stand(town, where, city);
        var ear = new Vector3(at.x, Mathf.Max(0f, shape.Height(at, out _, out _)) + 1.6f, at.y);
        var quay = town.Spot(TalkSpotKind.Quay).at;
        var stage = new LivingStage(seconds) { ear = ear, faces = (quay - at).sqrMagnitude > 1f ? (quay - at).normalized : Vector2.up };
        float secondsAnHour = (float)(crowd.folk.settings.daySeconds / 24.0), from = WalkedTime.Clock(hour) * secondsAnHour;
        float land = Mathf.Max(0f, (quay - at).magnitude - 10f);
        Weather(stage, 2.6f, new Vector3(quay.x, 0f, quay.y), 0.6f * Mathf.Pow(0.5f, Mathf.Max(0f, land - 15f) / 10f));
        if (NewSounds.Ears) Lived(stage, city, seconds, 40000.0, t => city.Hour = WalkedTime.Sky((from + (float)t) / secondsAnHour), speakers => city.Speakers(40000.0 + stageAt(stage), speakers));
        Done(stage, $"{theme}-{where}-{hour:0.#}-{mode}", from, s => WalkedTime.Sky(s / secondsAnHour));
        report.Add($"  {theme}: {crowd.folk.people.Count} people, {city.Seen.Count} seen from here at the end");

        double stageAt(LivingStage _) => (WalkedTime.Clock(city.Hour) * secondsAnHour) - from;
    }
}
