// What lives on an island and what a frame pays for it (#246): its companies, the kinds a crew at the landing meets by day and at dusk, the most bodies and triangles any of the walk's eyes sees by any hour, and the milliseconds a step and a drawing take here.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public static class AnimalsCounted
{
    public const float Met = 95f;

    public static void Said(int seed, int key)
    {
        IslandPlantsSwitch.On = true;
        var source = MadeIslands.Use();
        source.Only = key;
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == key);
        var into = new List<IslandPlan>();
        source.In(seed, placed.StandsIn.x, placed.StandsIn.y, into);
        if (into[0].planted == null)
        {
            Console.WriteLine($"{seed}:{key}: a city's island, or a kind with no plants of its own: no animals");
            return;
        }
        var island = new RaisedIsland(into[0], seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        var clock = Stopwatch.StartNew();
        var life = Animals.Life(into[0], island, seed);
        double made = clock.Elapsed.TotalMilliseconds;
        var g = life.ground;
        Console.WriteLine($"{g.biome} {seed}:{key} radius {g.radius:0}: " + string.Join(", ", life.herds.Select(h => $"{h.count} {h.kind}")) + $"; made in {made:0} ms");
        var met = new List<string>();
        foreach (float hour in new[] { 10f, 14f, 19f, 22f })
        {
            var now = new AshoreNow { clock = 5000 + hour * 50, hour = hour, hourSeconds = 50f, wind = Vector2.right * 5f };
            met.Add($"{hour:0} h " + string.Join(" ", life.herds.Where(h => Enumerable.Range(0, h.count).Any(k => h.Pose(k, now) is var p && !p.gone && (new Vector2(p.at.x, p.at.z) - g.landing).magnitude < Met)).Select(h => h.kind).Distinct()));
        }
        Console.WriteLine($"  within {Met:0} m of the landing: " + string.Join("; ", met));
        var body = new AshoreBody();
        var crew = new AshoreTrack();
        int bodies = 0, triangles = 0, corners = 0, frames = 0;
        double drawing = 0, stepping = 0, worst = 0;
        var walk = g.planted.trodden.SelectMany(t => t).Append(g.landing).Append(g.view).ToList();
        for (int i = 0; i < walk.Count; i += Mathf.Max(1, walk.Count / 14))
            for (int hour = 5; hour < 24; hour += 3)
            {
                var now = new AshoreNow { clock = 5000 + hour * 50 + i, hour = hour, hourSeconds = 50f, wind = Vector2.right * 5f };
                var eye = new Vector3(walk[i].x, g.Height(walk[i]) + 1.65f, walk[i].y);
                long tick = AshoreTrack.TickOf(now.clock);
                crew.Begin(tick);
                crew.Put(tick, 0, walk[i]);
                clock.Restart();
                life.Step(now, crew);
                stepping += clock.Elapsed.TotalMilliseconds;
                for (int turn = 0; turn < 6; turn++)
                {
                    body.Clear();
                    clock.Restart();
                    var seen = life.Draw(body, eye, new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)), 0.5f, now, crew);
                    double took = clock.Elapsed.TotalMilliseconds;
                    frames++;
                    drawing += took;
                    if (frames > 60) worst = Math.Max(worst, took);
                    bodies = Mathf.Max(bodies, seen.bodies);
                    triangles = Mathf.Max(triangles, seen.triangles);
                    corners = Mathf.Max(corners, body.corners);
                }
            }
        Console.WriteLine($"  in sight at most {bodies} animals, {triangles} triangles, {corners} corners; a drawing {drawing / frames:0.00} ms, worst {worst:0.0}; stepping {stepping * 6 / frames:0.00} ms");
    }
}
