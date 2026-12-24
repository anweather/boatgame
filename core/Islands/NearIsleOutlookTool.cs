// The island tool's near-isle-outlook [seeds]: from the near isle's top in worlds 1 to the count, every far island's back, smoke and lamps that stand big enough to be noticed, whether a boat off the isle's shore sees them, and whether the isle hides them from a crew coming in from home.
using System;
using System.Linq;
using UnityEngine;

[PlaceTool("near-isle-outlook")]
public static class NearIsleOutlookTool
{
    public static int Run(string[] args)
    {
        int seeds = args.Length > 1 ? int.Parse(args[1]) : 20;
        var laid = new NearIsleLaid();
        var top = laid.Plan.site.At(NearVillageMade.Summit.x, NearVillageMade.Summit.y);
        float high = laid.ground.Shape(top, out _, out _, out _);
        var centre = IslandPlan.NearIsleCentre;
        Console.WriteLine($"top {top} at {high:0.0} m, centre {centre}");
        var lines = Enumerable.Range(1, seeds).AsParallel().AsOrdered().Select(s =>
        {
            var placed = IslandLayout.All(s, IslandWorld.Current.HandMade(s));
            var sites = WorldSites.Make(s, placed);
            var near = placed.Where(p => World.Distance(p.centre, centre) < 30000f).ToList();
            var said = near.Select(p =>
            {
                var isle = FarIsle.Of(p, sites);
                var off = World.Offset(centre, p.centre);
                float away = off.magnitude, bearing = Mathf.Repeat(Mathf.Atan2(off.x, off.y) * Mathf.Rad2Deg, 360f);
                float tall = Outlook.TallInTheEye(high + 1.6f, isle.top, away), deck = Outlook.TallInTheEye(2.5f, isle.top, away - 400f), wide = 2f * Mathf.Atan2(isle.reach, away) * Mathf.Rad2Deg;
                bool homes = away < 16000f && sites.GrantOf(p) != SiteGrant.City && IslandsKeptInTheCore.Settled(s, p, sites).sites.sites.Exists(x => IslandHomes.KindOf(x) != null);
                return (away, text: $"{away / 1000f:0.0}km@{bearing:0} top {isle.top:0} tall {tall:0.00} deck {deck:0.00} wide {wide:0.0}{(homes ? " HOMES" : "")}{(isle.city ? " CITY" : "")}", tall);
            }).Where(x => x.tall > 0.1f || x.text.Contains("HOMES") || x.text.Contains("CITY")).OrderBy(x => x.away).Take(9);
            return $"world {s}: " + string.Join(" | ", said.Select(x => x.text));
        }).ToList();
        foreach (var l in lines) Console.WriteLine(l);
        return 0;
    }
}
