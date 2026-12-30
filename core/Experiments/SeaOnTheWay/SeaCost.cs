// What the new order costs: how long the laying takes for a whole world, how many things it lays and of which, how many lie within drawing range of a boat on home's ways and at worst anywhere, and how long each thing's shape takes to make.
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
            double from = GameClock.WorkerSeconds;
            var laid = SeaLaid.Of(isles, sites.lanes, WindBelts.For(world, PaceSettings.Default), _ => float.PositiveInfinity);
            double takes = (GameClock.WorkerSeconds - from) * 1000.0;
            var home = IslandPlan.Home(world).DockHead;
            var near = new List<SeaOnTheWay.Laid>();
            var counts = laid.all.Select(l =>
            {
                laid.Near(l.at, Drawn, near);
                return (many: near.Count, l.at);
            }).ToList();
            var about = counts.Where(c => World.Distance(c.at, home) < 9000f).ToList();
            Console.WriteLine($"world {world}: {isles.isles.Count} islands, {laid.all.Count} things ({string.Join(", ", laid.all.GroupBy(l => l.what).Select(g => $"{g.Count()} {g.Key}"))}) in {takes:0} ms; within 9 km of home {about.Count}; about one of them within {Drawn:0} m: middle {about.OrderBy(c => c.many).ElementAt(about.Count / 2).many}, most {about.Max(c => c.many)}, anywhere {counts.Max(c => c.many)}");
        }
        for (int round = 0; round < 2; round++)
            foreach (var (name, make) in new (string, Func<KitRecipe>)[] { ("a rock", () => HalfWayShapes.Rock(7)), ("a seal", () => HalfWayShapes.Seal(7, 0.1f)), ("a wreck", () => HalfWayShapes.Wreck(7)) })
            {
                double from = GameClock.WorkerSeconds;
                KitMesh mesh = null;
                for (int k = 0; k < 20; k++) mesh = KitMesh.Of(make());
                if (round == 1) Console.WriteLine($"{name}: {(GameClock.WorkerSeconds - from) * 1000.0 / 20.0:0.0} ms, {mesh.skins.Count} looks, {mesh.skins.Sum(s => s.Triangles)} triangles");
            }
    }

    const float Drawn = 1500f;
}
