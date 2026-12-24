using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// An ordinary island's trail to a view as a place of the bench (D36): trail-<world>-<island>, the whole island at positive places, its woods the bench's own stand-ins kept off the path and out of the gap as the planting keeps them. It prints where the start, the stop, the seat and the goal stand, to set the eyes by.
public static class TrailScene
{
    public const string Prefix = "trail-";

    public static MadePlace Of(string key)
    {
        var said = key.Substring(Prefix.Length).Split('-').Select(int.Parse).ToArray();
        IslandHomesHanded.Fill();
        var (placed, sites) = IslandHomes.World(said[0]);
        var p = placed.Find(o => o.key == said[1]);
        var (shape, on) = IslandHomes.Settled(said[0], p, sites);
        var growth = IslandGrowth.For(shape, on, said[0], WorldSites.WeatherFrom(said[0]));
        var t = ViewTrails.Of(said[0], p, sites, placed, shape, growth, o => LitHomes.Of(said[0], o, sites, IslandHomes.Settled(said[0], o, sites).shape, IslandHomes.Settled(said[0], o, sites).sites), null) ?? throw new InvalidOperationException($"{key} has no trail to a view");
        var home = new IslandHome { worldSeed = said[0], island = p, shape = shape, sites = on, site = new IslandSite { at = t.seat }, people = "chalk", name = "trail" };
        var ground = new IslandHomeGround(home, key, growth.Height);
        var by = -ground.Corner;
        var walked = IslandPlantsHanded.Walked(t.line.Select(q => new Vector3(q.x, 0f, q.y)).ToList(), t.seed).Concat(t.on.Skip(1)).Select(q => q + by).ToArray();
        var kept = ViewTrails.Kept(t).ToList();
        ground.kept = at => kept.Any(k => (at - by - k.at).sqrMagnitude < k.reach * k.reach) || walked.Any(q => (q - at).sqrMagnitude < 4.4f) ? 1f : 0f;
        SettlementPlan Plan()
        {
            var plan = TrailLaid.Of(t, growth.Height, by);
            plan.ways.Add((walked, PlantedIsland.TroddenHalf));
            return plan;
        }
        string At(Vector2 q) => $"{q.x + by.x:0.0},{q.y + by.y:0.0}";
        Console.WriteLine($"trail: {t.Line()}; start {At(t.start)} facing {t.startWay:0}, stop {At(t.stop)}, seat {At(t.seat)} facing {t.faces:0}, goal {At(t.at)}");
        var place = new MadePlace(key, Plan, () => VillageGround.Make(ground, Plan, key, false), null);
        PlaceList.Hand(place);
        return place;
    }
}
