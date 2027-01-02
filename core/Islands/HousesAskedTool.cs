// Every kind of house of the great cities, or every house of the ordinary islands' places, asked whether its walls stop a body and its doors let one in (HousesAsked), a row a kind: `houses-asked <city or all> [times]` lays each kind of a city that many times, `houses-asked villages [the beginning of a place's key]` asks the places.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

[PlaceTool("houses-asked")]
public static class HousesAskedTool
{
    const int Times = 3;

    public static int Run(string[] args)
    {
        Console.WriteLine("| where | kind | houses | spots stood at | through a wall | stopped by nothing drawn | doors | shut, stop one | open, let one in |");
        Console.WriteLine("|---|---|--:|--:|--:|--:|--:|--:|--:|");
        if (args[1] == "villages") Villages(args.Length > 2 ? args[2] : "");
        else foreach (var city in KitBuildings.All.Where(c => args[1] == "all" || c.id == args[1])) City(city, args.Length > 2 ? int.Parse(args[2]) : Times);
        return 0;
    }

    static void Row(string where, string kind, IReadOnlyCollection<HousesAsked.Answer> all, int letsIn) =>
        Console.WriteLine($"| {where} | {kind} | {all.Count} | {all.Sum(a => a.spots)} | {all.Sum(a => a.through.Count)} | {all.Sum(a => a.nothing.Count)} | {all.Sum(a => a.doors)} | {all.Sum(a => a.doorsStop)} | {letsIn} |");

    static void City(KitCity city, int times)
    {
        var kinds = city.types.Where(t => t.role is not (BuildingRole.Street or BuildingRole.Market)).ToList();
        var asked = new (HousesAsked.Answer a, int letsIn)[kinds.Count * times];
        Parallel.For(0, asked.Length, i =>
        {
            var (t, at) = (kinds[i / times], new Vector2(10f + 40f * (i % times), -4f));
            var blocks = new CityBlocks { waitingLaid = true };
            blocks.Add(new CityPlot { type = new BuildingType(t.name, t.role, t.frontage, t.depth) { kit = t.name, kitCity = city.id }, at = at, front = Vector2.up, width = t.frontage, depth = t.depth }, _ => 2f, 0f);
            var half = new Vector2(t.frontage, t.depth) * 0.5f;
            var house = HousesAsked.Of(blocks, _ => 2f, true, out var levels, out var within);
            var a = house.Asked(at - half, at + half, levels, within);
            HousesAsked.Doors(house, a, blocks);
            var open = new HousesAsked.Answer();
            HousesAsked.Doors(HousesAsked.Of(blocks, _ => 2f, false, out _, out _), open, blocks);
            asked[i] = (a, open.doors - open.doorsStop);
        });
        for (int k = 0; k < kinds.Count; k++)
        {
            var of = asked.Skip(k * times).Take(times).ToList();
            Row(city.id, kinds[k].name, of.Select(x => x.a).ToList(), of.Sum(x => x.letsIn));
        }
    }

    static void Villages(string begins)
    {
        IslandHomesHanded.Fill();
        foreach (var place in IslandHomePlaces.Shown.Where(p => p.key.StartsWith(begins)))
        {
            var laid = IslandHomePlaces.Laid(place.key);
            var plan = laid.Plan();
            HousesAsked.Of(plan, laid.ground.Height, out var houses);
            var kept = new ThreadLocal<HousesAsked>(() => HousesAsked.Of(plan, laid.ground.Height, out _));
            var asked = new (HousesAsked.Answer a, int letsIn)[houses.Count];
            Parallel.For(0, houses.Count, i =>
            {
                var h = houses[i];
                var a = kept.Value.Asked(h.lo, h.hi, h.levels, h.within);
                a.doors = h.doors.Count / HousesAsked.WaysAtADoor;
                asked[i] = (a, Enumerable.Range(0, a.doors).Count(d => kept.Value.LetsInByAnyWay(h.doors, d)));
            });
            foreach (var of in houses.Select((h, i) => (h.kind, asked[i])).GroupBy(x => x.kind)) Row(place.key, of.Key, of.Select(x => x.Item2.a).ToList(), of.Sum(x => x.Item2.letsIn));
        }
    }
}
