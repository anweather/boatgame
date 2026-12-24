// Four real archipelagos for the seas of the game to stand beside (brief 339), read from docs/design/studies/islands-not-in-rows/real-places.txt; and islands, real or laid, handed to the game's own chart to draw with nothing made whole (PlansSource).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class RealSea
{
    public string name;
    public float across;
    public readonly List<(Vector2 at, float land, Vector2[] shore)> islands = new();

    public static List<RealSea> Read(string file)
    {
        var all = new List<RealSea>();
        float F(string s) => float.Parse(s, CultureInfo.InvariantCulture) * 1000f;
        foreach (string line in File.ReadLines(file))
        {
            var w = line.Split(' ');
            if (w[0] == "sea") all.Add(new RealSea { across = F(w[1]), name = string.Join(' ', w.Skip(2)) });
            if (w[0] == "island") all[^1].islands.Add((new Vector2(F(w[1]), F(w[2])), F(w[3]) * 1000f, null));
            if (w[0] != "shore") continue;
            var last = all[^1].islands[^1];
            all[^1].islands[^1] = (last.at, last.land, w.Skip(1).Select(c => c.Split(',')).Select(c => new Vector2(F(c[0]), F(c[1]))).ToArray());
        }
        return all;
    }

    public List<Vector2> Places(float least) => islands.Where(i => i.land >= least && Mathf.Abs(i.at.x) <= across * 0.5f && Mathf.Abs(i.at.y) <= across * 0.5f).Select(i => i.at).ToList();
}

public sealed class PlansSource : IIslandSource
{
    readonly List<IslandPlan> plans;

    public PlansSource(IEnumerable<IslandPlan> plans) => this.plans = plans.ToList();

    public static PlansSource Of(RealSea sea, Vector2 middle, float within)
    {
        IslandPlan Plan(Vector2 at, float land, Vector2[] shore)
        {
            float half = shore.Max(c => Mathf.Max(Mathf.Abs(c.x - at.x), Mathf.Abs(c.y - at.y))) + 300f;
            return new IslandPlan { kind = IslandKind.High, seed = 1, centre = middle + at, half = half, radius = Mathf.Sqrt(land / Mathf.PI), stretch = 1f, peak = Mathf.Min(40f, half * 0.06f), made = new ShoreGround(shore.Select(c => c - at).ToArray()) };
        }
        return new PlansSource(sea.islands.Where(i => i.shore != null && Mathf.Abs(i.at.x) < within && Mathf.Abs(i.at.y) < within).Select(i => Plan(i.at, i.land, i.shore)));
    }

    public static PlansSource Of(IEnumerable<PlacedIsland> placed) => new(placed.AsParallel().AsOrdered().Select(MadeIslands.Outline));

    public void In(int worldSeed, int i, int j, List<IslandPlan> into)
    {
        foreach (var p in plans)
            if (Mathf.RoundToInt(p.centre.x / World.Square) == i && Mathf.RoundToInt(p.centre.y / World.Square) == j) into.Add(p);
    }
}
