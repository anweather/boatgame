using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// An ordinary island's trail to a view as a place of the bench (D36): trail-<world>-<island>, the whole island at positive places, its woods the bench's own stand-ins kept off the path and out of the gap as the planting keeps them, and what somebody left there (TrailFinds) lying where a hand would take it: on the raft, in the canoe and by the landing (trail-<world>-<island>-taken: nothing left). It prints (and writes to the file BENCH_LIES names) where the start, the stop, the seat, the goal and the things stand, to set the eyes by; an island with no seat has its landing's alone.
public static class TrailScene
{
    public const string Prefix = "trail-", Taken = "-taken";

    static void Say(string line)
    {
        Console.WriteLine(line);
        if (Environment.GetEnvironmentVariable("BENCH_LIES") is { } file) System.IO.File.AppendAllText(file, line + "\n");
    }

    public static void Lay(SettlementPlan plan, Find find, Vector3 at, Quaternion turn)
    {
        var r = new KitRecipe("plain", "what somebody left", BuildingRole.Street, true, 1f, 1f, 5);
        r.Begin(KitPart.Tub, CityLooks.Drift);
        FindPieces.Lay(r, find, Vector3.up * at.y, turn);
        plan.pieces.Add((r, new Vector3(at.x, 0f, at.z), 0f));
        Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "lies: {0} at {1:0.0},{2:0.00},{3:0.0}", find, at.x, at.y, at.z));
    }

    public static void LayTheSail(MadePlace place)
    {
        if (place.key != NearVillageMade.Key) return;
        if (int.TryParse(Environment.GetEnvironmentVariable("BENCH_GIVEN"), out int given)) LayWhatWasGiven(place, given);
        if (Environment.GetEnvironmentVariable("BENCH_TAKEN") == "1") return;
        var (at, turn) = NearIsleTrail.SailLies(NearVillageMade.Plan);
        Lay(place.Plan, Find.MarusSail, at, turn);
    }

    static void LayWhatWasGiven(MadePlace place, int times)
    {
        var solids = NearSolids.Of(NearVillageMade.Plan, place.Plan);
        foreach (var find in NearKept.Given)
        {
            if (NearKept.Beside(NearVillageMade.Plan, solids, find) is not { } board) continue;
            place.Plan.pieces.Add((NearKept.Of(find, times), board.at, board.turn));
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "given back: {0} at {1:0.0},{2:0.00},{3:0.0} turned {4:0}, the front of the home {5:0}", find, board.at.x, board.at.y, board.at.z, board.turn, NearKept.HomeOf(NearVillageMade.Plan, find).doorTo));
        }
    }

    public static MadePlace Of(string key)
    {
        bool taken = key.EndsWith(Taken);
        var said = (taken ? key.Substring(0, key.Length - Taken.Length) : key).Substring(Prefix.Length).Split('-').Select(int.Parse).ToArray();
        IslandHomesHanded.Fill();
        var (placed, sites) = IslandHomes.World(said[0]);
        var p = placed.Find(o => o.key == said[1]);
        var (shape, on) = IslandHomes.Settled(said[0], p, sites);
        var growth = IslandGrowth.For(shape, on, said[0], WorldSites.WeatherFrom(said[0]));
        LitHomes Homes(PlacedIsland o) => IslandHomes.Settled(said[0], o, sites) is var (its, there) ? LitHomes.Of(said[0], o, sites, its, there) : null;
        var t = ViewTrails.Of(said[0], p, sites, placed, shape, growth, Homes, null);
        var walk = growth.trail.points.Select(q => new Vector2(q.x, q.z)).ToList();
        bool OnThePath(Vector2 q) => Enumerable.Range(1, walk.Count - 1).Any(k => WornNet.Segment(q, walk[k - 1], walk[k]) < 1.2f);
        bool lived = Homes(p) != null;
        var had = TrailFinds.Deal(said[0], placed, sites)[p.key];
        var left = TrailFinds.Holds(p, sites) || lived ? TrailFinds.Place(said[0], p.key, lived ? had.homes : had.isle, lived, growth.trail.landing, growth.Height, OnThePath) : null;
        if (t == null && left == null) throw new InvalidOperationException($"{key} has no trail to a view and nothing by its landing");
        var home = new IslandHome { worldSeed = said[0], island = p, shape = shape, sites = on, site = new IslandSite { at = t?.seat ?? left.at }, people = "chalk", name = "trail" };
        var ground = new IslandHomeGround(home, key, growth.Height);
        var by = -ground.Corner;
        var walked = IslandPlantsHanded.Walked(walk.Select(q => new Vector3(q.x, 0f, q.y)).ToList(), t?.seed ?? 1).Concat(t?.on.Skip(1) ?? Enumerable.Empty<Vector2>()).Select(q => q + by).ToArray();
        var kept = t != null ? ViewTrails.Kept(t).ToList() : new List<(Vector2 at, float reach)>();
        if (left != null) kept.Add((left.at, 1.6f));
        ground.kept = at => kept.Any(k => (at - by - k.at).sqrMagnitude < k.reach * k.reach) || walked.Any(q => (q - at).sqrMagnitude < 4.4f) ? 1f : 0f;
        var shifted = new Vector3(by.x, 0f, by.y);
        SettlementPlan Plan()
        {
            var plan = t != null ? TrailLaid.Of(t, growth.Height, by) : new SettlementPlan(key);
            if (left != null) plan.pieces.AddRange(TrailLaid.Of(left, growth.Height, by).pieces);
            plan.ways.Add((walked, PlantedIsland.TroddenHalf));
            if (taken) return plan;
            if (t != null && t.find != Find.None && TrailLaid.Lies(t, growth.Height) is { } lies) Lay(plan, t.find, lies.at + shifted, lies.turn);
            if (left != null) Lay(plan, left.find, TrailLaid.Lies(left, growth.Height).at + shifted, TrailLaid.Lies(left, growth.Height).turn);
            return plan;
        }
        string At(Vector2 q) => $"{q.x + by.x:0.0},{q.y + by.y:0.0}";
        if (t != null) Say($"trail: {t.Line()}; start {At(t.start)} facing {t.startWay:0}, stop {At(t.stop)}, seat {At(t.seat)} facing {t.faces:0}, goal {At(t.at)}");
        if (left != null) Say($"left by the landing: {left.find} at {At(left.at)} turned {left.turn:0}, the landing {At(growth.trail.landing)}");
        var place = new MadePlace(key, Plan, () => VillageGround.Make(ground, Plan, key, false), null);
        PlaceList.Hand(place);
        return place;
    }
}
