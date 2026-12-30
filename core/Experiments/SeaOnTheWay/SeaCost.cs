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
        foreach (var (name, made) in new[] { ("a rock", HalfWayShapes.Rock(7)), ("a seal", HalfWayShapes.Seal(7, 0.1f)), ("a wreck", HalfWayShapes.Wreck(7)) })
        {
            var mesh = KitMesh.Of(made);
            Console.WriteLine($"{name}: {mesh.skins.Count} looks, {mesh.skins.Sum(s => s.Triangles)} triangles");
        }
    }

    const float Drawn = 1500f;
}
