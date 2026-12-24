using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// Where the town in the caps' sounds stand, from its own plan: `cap-spots <file>` writes the stalls, wells, greens, works, bridges, brook, pool, the shore by the quay and the ways, each point with its height, for tools/sound/town.mjs to lay the town's sounds on.
[PlaceTool("cap-spots")]
public static class CapSpotsTool
{
    static float[] P(Vector2 v, float up) => new[] { R(v.x), R(CapLandingGround.HeightAt(v.x, v.y) + up), R(v.y) };

    static float R(float v) => Mathf.Round(v * 100f) / 100f;

    static Vector2? Shore(float x)
    {
        for (float z = 60f; z < 260f; z += 0.5f)
            if (CapLandingGround.HeightAt(x, z) > 0f) return new Vector2(x, z - 0.5f);
        return null;
    }

    public static int Run(string[] args)
    {
        var p = CapLandingDrawn.Plan;
        float[][] All(CapUse use) => p.All(use).Select(o => P(o.at, 1.2f)).ToArray();
        float[] In(string name)
        {
            var b = p.buildings.Find(o => o.household.name == name);
            return new[] { R(b.at.x), R(b.floor + 1.2f), R(b.at.y) };
        }
        var facts = new
        {
            market = P(CapLanding.MarketAt, 2f),
            stalls = p.stalls.Select(s => P(s.at, 1.5f)),
            wells = All(CapUse.Water), greens = All(CapUse.Green), washing = P(p.The("the washing stones").at, 0.8f),
            slip = P(p.The("the boat slip").at, 1.2f), landing = P(p.The("the eel landing").at, 1.2f),
            mill = In("the spore mill"), inn = In("the inn"), lanterns = In("the lantern works"),
            bridges = p.spans.Select(s => new[] { new[] { R(s.a.x), R(s.a.y), R(s.a.z) }, new[] { R(s.b.x), R(s.b.y), R(s.b.z) } }),
            brook = CapLandingGround.Brook.Where((_, i) => i % 3 == 0).Select(v => P(v, 0.1f)),
            pool = new[] { CapLandingGround.Pool.x, CapLandingGround.PoolLevel, CapLandingGround.Pool.y },
            shore = Enumerable.Range(0, 19).Select(i => Shore(210f + 9f * i)).Where(v => v != null).Select(v => new[] { R(v.Value.x), 0.1f, R(v.Value.y) }),
            ways = p.ways.Where(w => w.kind is CapWay.Street or CapWay.Ring or CapWay.Stem or CapWay.Crawl).Select(w => new { w.half, line = w.line.Where((_, i) => i % 3 == 0 || i == w.line.Length - 1).Select(v => new[] { R(v.x), R(v.y) }) }),
        };
        File.WriteAllText(args[1], JsonSerializer.Serialize(facts));
        Console.WriteLine($"{args[1]}: {p.stalls.Count} stalls, {p.spans.Count} bridges");
        return 0;
    }
}
