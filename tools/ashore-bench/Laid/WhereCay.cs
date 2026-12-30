// What the made starting cay hands the graphics card where the Mac's bench stands on it (`cay-where <seed>`, #1647): the ground, the palms and beach plants at the levels their distances show, and the wreck, the camp, the shores and what the sea strewed by the looks KitDrawn joins, followed to the screen and to the sun's shadow squares as Counted does.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class Where
{
    Where(IslandPlan plan, RaisedIsland island)
    {
        this.plan = plan;
        this.island = island;
        stands = Stands.Today(island).ToList();
        Ground();
    }

    public static (string name, Vector3 eye, Vector3 way)[] OnTheCay(IslandPlan cay)
    {
        Vector3 Way(Vector2 toward, float up) => Quaternion.Euler(-up, Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg, 0f) * Vector3.forward;
        var side = new Vector2(cay.villageWay.y, -cay.villageWay.x);
        var surf = cay.dockFrom - side * 6f;
        return new[]
        {
            ("wreck-beach", new Vector3(cay.village.x, Mathf.Max(0f, cay.Height(cay.village)) + 1.6f, cay.village.y), Way(cay.villageWay, 2f)),
            ("surf", new Vector3(surf.x, 1.2f, surf.y), Way(side, -4f)),
        };
    }

    public static void Cay(int seed)
    {
        PlanFacesFilled.Fill();
        var plan = new IslandWorld(new IslandOptions(cayMade: true)).Wreck(seed);
        var island = new RaisedIsland(plan, seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        MadeWhole.Fill(island);
        var where = new Where(plan, island);
        var g = island.Of<CayStep.Made>();
        foreach (var (name, eye, way) in OnTheCay(plan))
        {
            var local = eye - new Vector3(plan.centre.x, 0f, plan.centre.y);
            var view = new Counted(local, local + way * 100f, 60f, Sky.SunDirection(10f, Warmth.Latitude(plan.centre.y)));
            var all = where.At(local, view);
            foreach (var (part, mesh) in new[] { ("the wreck", g.wreck), ("her rag", g.rag), ("the camp", g.camp), ("the shores", g.shore), ("the strewn things", g.strewn) })
                foreach (var joined in KitTogether.Of(mesh.skins, true))
                {
                    var corners = new List<Vector3>();
                    var tris = new List<int>();
                    foreach (var k in joined.skins)
                    {
                        int first = corners.Count;
                        corners.AddRange(k.vertices);
                        tris.AddRange(k.triangles.Select(t => first + t));
                    }
                    if (tris.Count > 0) all.Add(Batch.Of(part, corners.ToArray(), tris.ToArray(), true));
                }
            var tern = g.tern.skins.Where(k => k.triangles.Count > 0).ToList();
            foreach (var b in g.terns)
                foreach (var k in tern) all.Add(Batch.Of("the terns", k.vertices.Select(v => b.at + Quaternion.Euler(0f, b.turn, 0f) * v).ToArray(), k.triangles.ToArray(), true));
            Console.WriteLine($"\n## {name}: the cay, eye {local.x:0.0}, {local.y:0.0}, {local.z:0.0}");
            Table(view.Of(all));
            where.Sunk(local, way);
        }
    }

    void Sunk(Vector3 eye, Vector3 toward)
    {
        const int across = 320, down = 180;
        const float reach = 2600f;
        if (eye.y <= 0f) return;
        Vector3 ahead = toward.normalized, right = Vector3.Cross(Vector3.up, ahead).normalized, up = Vector3.Cross(ahead, right);
        float tall = Mathf.Tan(30f * Mathf.Deg2Rad);
        int land = 0;
        var paths = new List<float>();
        for (int j = 0; j < down; j++)
            for (int i = 0; i < across; i++)
            {
                var ray = (ahead + right * ((i + 0.5f) / across * 2f - 1f) * tall * across / down + up * (1f - (j + 0.5f) / down * 2f) * tall).normalized;
                for (float t = 0.5f; t < reach; t += Mathf.Max(0.1f, t * 0.004f))
                {
                    var p = eye + ray * t;
                    if (Mathf.Abs(p.x) >= plan.half || Mathf.Abs(p.z) >= plan.half) continue;
                    if (p.y > 0f && ray.y >= 0f && p.y > 300f) break;
                    if (BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, new Vector2(p.x, p.z)) < p.y) continue;
                    land++;
                    if (p.y < 0f) paths.Add(p.y / ray.y);
                    break;
                }
            }
        float all = across * down;
        Console.WriteLine($"the ground {100f * land / all:0.0}% of the picture, {100f * paths.Count / all:0.0}% under water; through more than 40, 75, 100, 150, 250 m of water: {string.Join(", ", new[] { 40f, 75f, 100f, 150f, 250f }.Select(m => $"{100f * paths.Count(x => x > m) / all:0.0}%"))}");
    }
}
