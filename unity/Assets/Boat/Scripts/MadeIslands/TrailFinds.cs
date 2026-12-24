using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// What somebody left on each ordinary island for whoever comes (Finds, D36, -trails-to-views), fixed by the world's seed: from home outward each island is dealt one find for a raft, one for a canoe, one for its own shore and one for its homes' landing, never what the nearest already dealt were given in the same place, as many of them as leave one over, so that the next raft is not the last one again. The raft's or the canoe's goes with the island's own trail; the shore's stands by the landing of every island high enough to be what another's view gave away (Holds), whoever comes there and from where; with homes on it, it stands by theirs instead.
public static class TrailFinds
{
    public const int Salt = 9240, ByTrail = 0, ByShore = 1, Nearest = 5;
    public const float NearLanding = 5.6f, FarthestFromLanding = 13f, Dry = 0.75f, Highest = 4f, Steepest = 0.32f, Clear = 1.1f;

    public sealed class Dealt
    {
        public Find raft, canoe, isle, homes;

        public Find Of(FindPlace place) => place switch { FindPlace.Raft => raft, FindPlace.Canoe => canoe, FindPlace.Isle => isle, _ => homes };
    }

    static readonly FindPlace[] places = { FindPlace.Raft, FindPlace.Canoe, FindPlace.Isle, FindPlace.Homes };
    static readonly Dictionary<(int seed, int count), Dictionary<int, Dealt>> dealt = new();
    static readonly ConditionalWeakTable<PlantedIsland, LeftOnShore> given = new();

    public static bool Holds(PlacedIsland p, WorldSites sites) => sites.GrantOf(p) != SiteGrant.City && !WorldSites.Quiet(p) && p.recipe.peak >= ViewTrails.LeastClimb && PlantRules.Of(p.recipe.biome.id) != null;

    public static Dictionary<int, Dealt> Deal(int worldSeed, List<PlacedIsland> placed, WorldSites sites)
    {
        lock (dealt)
        {
            if (dealt.TryGetValue((worldSeed, placed.Count), out var known)) return known;
            return dealt[(worldSeed, placed.Count)] = DealtOut(worldSeed, placed, sites);
        }
    }

    public static Dictionary<int, Dealt> DealtOut(int worldSeed, List<PlacedIsland> placed, WorldSites sites)
    {
        var got = new Dictionary<int, Dealt>();
        var done = new List<PlacedIsland>();
        var asks = ViewTrails.Asks(worldSeed, placed, sites);
        FindPlace? Trails(PlacedIsland o) => !asks.TryGetValue(o.key, out var a) ? null : ViewTrails.Near(worldSeed, o.key, a) == TrailGoal.Raft ? FindPlace.Raft : FindPlace.Canoe;
        foreach (var p in placed.Where(p => sites.GrantOf(p) != SiteGrant.City).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).ThenBy(p => p.key))
        {
            var near = done.OrderBy(o => World.Distance(o.centre, p.centre)).ToList();
            Find One(int k)
            {
                var open = Finds.At(places[k]);
                foreach (var n in near.Where(o => places[k] switch { FindPlace.Isle => Holds(o, sites), FindPlace.Homes => true, _ => Trails(o) == places[k] }).Take(Nearest))
                    if (open.Count > 1) open.Remove(got[n.key].Of(places[k]));
                return open[Mathf.Min(open.Count - 1, (int)(Seeded.Unit(worldSeed, p.key, Salt + k) * open.Count))];
            }
            got[p.key] = new Dealt { raft = One(0), canoe = One(1), isle = One(2), homes = One(3) };
            done.Add(p);
        }
        return got;
    }

    public static Find For(TrailGoal goal, Dealt had) => goal switch { TrailGoal.Raft => had.raft, TrailGoal.Canoe => had.canoe, _ => Find.None };

    public static LeftOnShore On(IslandPlan plan) => plan?.planted != null && given.TryGetValue(plan.planted, out var left) ? left : null;

    public static LeftOnShore Place(int worldSeed, int key, Find find, bool byHomes, Vector2 landing, Func<Vector2, float> height, Func<Vector2, bool> taken)
    {
        float first = Seeded.Unit(worldSeed, key, Salt + 8) * 360f;
        for (float away = NearLanding; away <= FarthestFromLanding; away += 0.8f)
            for (int k = 0; k < 24; k++)
            {
                var at = landing + IslandShape.Compass(first + 15f * k) * away;
                if (!Stands(at, height, taken)) continue;
                var toward = landing - at;
                return new LeftOnShore { find = find, at = at, byHomes = byHomes, turn = Mathf.Repeat(Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg + 90f, 360f), seed = unchecked(key * 31 + worldSeed * 7919) & 0x7fffff };
            }
        return null;
    }

    static bool Stands(Vector2 at, Func<Vector2, float> height, Func<Vector2, bool> taken)
    {
        float h = height(at);
        if (h < Dry || h > Highest || taken != null && taken(at)) return false;
        for (int k = 0; k < 8; k++)
        {
            var p = at + IslandShape.Compass(45f * k) * Clear;
            if (Mathf.Abs(height(p) - h) > Steepest * Clear || taken != null && taken(p)) return false;
        }
        return true;
    }

    public static LeftOnShore Give(int worldSeed, PlacedIsland p, WorldSites sites, List<PlacedIsland> placed, IslandGrowth growth, IslandPlan plan)
    {
        if (!Deal(worldSeed, placed, sites).TryGetValue(p.key, out var had)) return null;
        var homes = (plan.laid as HomesLand)?.places;
        bool byHomes = homes is { Count: > 0 };
        if (!byHomes && (!Holds(p, sites) || growth.trail.points.Count < 2)) return null;
        var landing = byHomes ? homes[0].landing + ((HomesLand)plan.laid).corner : growth.trail.landing;
        float Height(Vector2 at) => plan.made.Shape(at, out _, out _, out _);
        bool Taken(Vector2 at) => plan.bare != null && plan.bare(at) || plan.planted.trodden.Exists(run => OnRun(run, at));
        var left = Place(worldSeed, p.key, byHomes ? had.homes : had.isle, byHomes, landing, Height, Taken);
        if (left == null) return null;
        plan.planted.rounds.Add(new PlantedIsland.Round { at = left.at, reach = 1.6f });
        given.Add(plan.planted, left);
        return left;
    }

    static bool OnRun(List<Vector2> run, Vector2 at)
    {
        for (int k = 1; k < run.Count; k++)
            if (WornNet.Segment(at, run[k - 1], run[k]) < PlantedIsland.TroddenHalf + 0.3f) return true;
        return false;
    }
}
