// The island tool's `home-cost <settlement key> [kind ...]`: what one building of each kind costs laid light by itself on flat ground (TownLight), whole inside at its door, from 9 m, 20 m, 45 m and 100 m, and which of its grown skins are the heaviest; how a kind is chosen for a small place that may have few triangles.
using System;
using System.Linq;
using UnityEngine;

[PlaceTool("home-cost")]
public static class HomeCostTool
{
    public static int Run(string[] args)
    {
        HomeIslandGround.Fill();
        var place = PlaceList.Find(args[1]);
        Console.WriteLine("| kind | form | size | at the door | 9 m | 20 m | 45 m | 100 m |\n|---|---|---|---|---|---|---|---|");
        foreach (var b in place.Plan.buildings.Where(b => b.kit != null && (args.Length < 3 || args.Skip(2).Contains(b.kit))).GroupBy(b => (b.kit, b.household.use)).Select(g => g.First()))
        {
            var plan = new SettlementPlan(args[1]);
            plan.buildings.Add(new SettlementBuilding(Vector2.zero, Vector2.up, b.wide, b.deep, 0f, b.eaves, b.rise, b.wall, b.roof, b.lean, b.chimney, b.seed, b.household, b.walling, b.kit, b.mirrored, b.sideOn, b.doorOff, b.porch));
            var town = new TownLight(plan, (_, _) => 0f);
            string At(float off) => $"{town.InSight(new Vector3(0f, 1.7f, b.deep * 0.5f + off), Vector3.back, 1f).triangles:n0}";
            Console.WriteLine($"| {b.kit} | {b.household.use} | {b.wide:0.0} x {b.deep:0.0} x {b.eaves:0.0} | {At(1f)} | {At(9f)} | {At(20f)} | {At(45f)} | {At(100f)} |");
            if (IslandHomePlaces.Laid(args[1]) is not { } laid) continue;
            var skins = laid.hand.Kit.make(b, _ => -0.06f).grown.GroupBy(s => $"{s.look} {s.shown}{(s.within ? " within" : "")}").Select(s => (what: s.Key, many: s.Sum(k => k.triangles.Count / 3))).OrderByDescending(s => s.many).Take(9);
            Console.WriteLine($"  heaviest: {string.Join(", ", skins.Select(s => $"{s.what} {s.many:n0}"))}");
        }
        if (args.Length > 2 || IslandHomePlaces.Laid(args[1]) is not { } whole) return 0;
        var ground = TestGrounds.Of(args[1]);
        int bar = IslandHomePlaces.SightMost(whole.home.kind);
        foreach (var (type, skins, many) in whole.Plan().pieces.Select(p => (p.recipe.type, skins: p.recipe.grown.GroupBy(k => $"{k.look} {k.shown}").OrderByDescending(k => k.Sum(q => q.triangles.Count)).Take(4).Select(k => $"{k.Key} {k.Sum(q => q.triangles.Count / 3)}"), many: p.recipe.grown.Sum(k => k.triangles.Count / 3) + 12 * p.recipe.near.Count)).OrderByDescending(p => p.many).Take(12)) Console.WriteLine($"{type}: about {many:n0} whole ({string.Join(", ", skins)})");
        var light = new TownLight(whole.Plan(), ground.Height, bar);
        var views = whole.houses.Select(h => (h.lot.called, at: h.Door(whole.hand) + h.front * 2f)).Append(("the middle", whole.middle)).Append(("the landing", whole.landing));
        foreach (var (called, at) in views)
        {
            var eye = new Vector3(at.x, Mathf.Max(0f, ground.Height(at.x, at.y)) + TownLight.EyeHigh, at.y);
            var (sight, turn) = Enumerable.Range(0, 12).Select(k => (light.InSight(eye, Quaternion.Euler(0f, 30f * k, 0f) * Vector3.forward), 30 * k)).OrderByDescending(v => v.Item1.triangles).First();
            Console.WriteLine($"from {called} towards {turn}: {sight.triangles:n0} of {bar:n0}, drawn in {light.DrawnIn(eye):0.00}");
        }
        return 0;
    }
}
