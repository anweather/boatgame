// What the new order costs: how many things it lays in a whole world and of which, how many lie within drawing range of a boat on home's ways and at worst anywhere, and how much each thing's shape draws.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class SeaCost
{
    public static void Print()
    {
        for (int world = 1; world <= 3; world++)
        {
            var isles = new KnownIsles(world, PaceSettings.Default);
            var (_, sites) = Passage.WorldOf(world);
            var laid = SeaLaid.Of(isles, sites.lanes, WindBelts.For(world, PaceSettings.Default), _ => float.PositiveInfinity);
            var home = IslandPlan.Home(world).DockHead;
            var near = new List<SeaOnTheWay.Laid>();
            var counts = laid.all.Select(l =>
            {
                laid.Near(l.at, Drawn, near);
                return (many: near.Count, l.at);
            }).ToList();
            var about = counts.Where(c => World.Distance(c.at, home) < 9000f).ToList();
            Console.WriteLine($"world {world}: {isles.isles.Count} islands, {laid.all.Count} things ({string.Join(", ", laid.all.GroupBy(l => l.what).Select(g => $"{g.Count()} {g.Key}"))}); within 9 km of home {about.Count}; about one of them within {Drawn:0} m: middle {about.OrderBy(c => c.many).ElementAt(about.Count / 2).many}, most {about.Max(c => c.many)}, anywhere {counts.Max(c => c.many)}");
        }
        foreach (var (name, made) in new[] { ("before, a rock", HalfWayShapes.Rock(7)), ("before, a seal", HalfWayShapes.Seal(7, 0.1f)), ("before, a wreck", HalfWayShapes.Wreck(7)) })
        {
            var mesh = KitMesh.Of(made);
            Console.WriteLine($"{name}: {mesh.skins.Count} draws, {mesh.skins.Sum(s => s.Triangles)} triangles");
        }
        foreach (SeaRockForm form in Enum.GetValues(typeof(SeaRockForm)))
        {
            var rock = new SeaRockMade(form, SeaStone.RedStone, 8);
            var sheet = SeaRockFoam.Sheet(rock.foot);
            Console.WriteLine($"{form}: {rock.top:0.0} m high, triangles near {rock.levels[0].tris.Length / 3}, from {SeaRockMade.From(1, rock.top):0} m {rock.levels[1].tris.Length / 3}, from {SeaRockMade.From(2, rock.top):0} m {rock.levels[2].tris.Length / 3}, white water {sheet.tris.Length / 3}; {rock.levels.Sum(l => l.corners.Length * 20 + l.tris.Length * 2) / 1024} KB");
        }
        foreach (var (name, part) in new[] { ("a seal", SeaThings.Seal(7, false)), ("a mast", SeaThings.Mast(7)), ("a fisher", SeaThings.Fisher(7)) }) Console.WriteLine($"{name}: 1 draw, {part.tris.Length / 3} triangles");
    }

    public static void Make(int many)
    {
        for (int k = 0; k < many; k++) SeaRockFoam.Sheet(new SeaRockMade((SeaRockForm)(k % SeaRockForms.Count), SeaStone.Granite, k).foot);
    }

    const float Drawn = 1500f;
}
