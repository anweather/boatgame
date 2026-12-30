// What the pictures of the sea on the way are drawn from: the map round home (its islands, what is laid) as lines, and the views the sea bench draws (tools/sea-bench/crossing.mjs), each a place of the order as a crew going home sees it from a few hundred metres before it.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Shown
{
    const float Before = 260f, Yaw = 75f;

    static string N(double x) => x.ToString("0.#", CultureInfo.InvariantCulture);

    public static void Print(string roads, string into)
    {
        Directory.CreateDirectory(into);
        var views = new List<string>();
        for (int world = 1; world <= 3; world++)
        {
            var isles = new KnownIsles(world, PaceSettings.Default);
            var whales = WhalesMet.Read(roads, world);
            var laid = SeaLaid.Of(isles, isles.Lanes(), WindBelts.For(world, PaceSettings.Default), whales.OffARoad);
            var dock = IslandPlan.Home(world).DockHead;
            var lines = new List<string>();
            foreach (var i in isles.isles.Where(i => World.Distance(i.centre, dock) < 11000f)) lines.Add($"isle {N(World.Offset(dock, i.centre).x)} {N(World.Offset(dock, i.centre).y)} {N(i.half)} {i.biome}");
            var near = laid.all.Where(l => World.Distance(l.at, dock) < 9500f && laid.Stands(l)).ToList();
            foreach (var l in near) lines.Add($"laid {N(World.Offset(dock, l.at).x)} {N(World.Offset(dock, l.at).y)} {l.what} {l.order}");
            File.WriteAllLines(Path.Combine(into, $"map-{world}.txt"), lines);
            foreach (var order in Enum.GetValues<LaidOrder>())
                if (near.FirstOrDefault(l => l.order == order && l.birds) is { number: > 0 } lead) views.Add(View($"{order}-{world}".ToLowerInvariant(), lead, near, dock));
        }
        File.WriteAllText(Path.Combine(into, "views.json"), "[" + string.Join(",\n", views) + "]\n");
    }

    static string View(string name, SeaOnTheWay.Laid lead, List<SeaOnTheWay.Laid> near, Vector2 dock)
    {
        var group = near.Where(l => l.order == lead.order && World.Distance(l.at, lead.at) < 260f).ToList();
        var middle = group.Aggregate(Vector2.zero, (sum, l) => sum + World.Offset(lead.at, l.at)) / group.Count;
        var home = World.Offset(lead.at, dock).normalized;
        var eye = middle - home * Before;
        float bearing = Mathf.Atan2(home.x, home.y) * Mathf.Rad2Deg;
        var all = near.Where(l => World.Distance(l.at, lead.at) < 1500f).Select(l =>
        {
            var off = Quaternion.Euler(0f, -bearing, 0f) * new Vector3(World.Offset(lead.at, l.at).x - eye.x, 0f, World.Offset(lead.at, l.at).y - eye.y);
            return $"{l.what.ToString().ToLowerInvariant()}:{N(off.x)}:{N(off.z)}:{N(l.turn - bearing)}:{LaidLook.OwnOf(l.number)}:{(l.birds ? 1 : 0)}:{N(l.large)}";
        });
        bool evening = lead.what is LaidThing.Seals or LaidThing.Mast;
        return $"{{\"name\":\"{name}\",\"hour\":{(evening ? "17.4" : "11")},\"weather\":\"wind=3\",\"yaw\":{(evening ? 262 : Yaw)},\"pitch\":0,\"fov\":50,\"size\":\"1280x720\",\"world\":2400,\"crossing\":{{\"crossing\":\"\",\"laid\":\"{string.Join("+", all)}\"}}}}";
    }
}
