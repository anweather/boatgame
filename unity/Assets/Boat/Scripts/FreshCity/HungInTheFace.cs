using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How much of a cliff city hangs in its face (#1794), as a boat before it sees it: the share of its homes high over the foot, how many galleries lie one over another before the landing, and how much of the face between the lowest and the highest of them is left as bare rock.
public sealed class HungInTheFace
{
    public const float Foot = 15f, RoofHigh = 6.9f, Column = 2f, Row = 1f, Within = 90f, LevelsApart = 5f, GalleryHigh = 0.6f;
    public const int HomesOfAGallery = 3;

    public readonly float high, bare, lowest, highest;
    public readonly int galleries;

    public HungInTheFace(FreshCity city)
    {
        var homes = city.plots.all.Where(p => p.Home).ToList();
        if (homes.Count == 0) return;
        high = homes.Count(h => h.y > Foot) / (float)homes.Count;
        var heights = homes.Select(h => h.y).OrderBy(y => y).ToList();
        (lowest, highest) = (heights[heights.Count / 20], heights[heights.Count * 19 / 20]);
        var along = new Vector2(city.districts.seaward.y, -city.districts.seaward.x);
        float Along(Vector2 p) => Vector2.Dot(p - city.districts.quay, along);
        var before = homes.Where(h => Mathf.Abs(Along(h.at)) < Within).ToList();
        galleries = Levels(before);
        bare = Bare(city, before, Along);
    }

    static int Levels(List<FreshPlot> homes)
    {
        var streets = new Dictionary<FreshWay, (float sum, int many)>();
        foreach (var h in homes)
        {
            if (h.on == null) continue;
            streets.TryGetValue(h.on, out var known);
            streets[h.on] = (known.sum + h.y, known.many + 1);
        }
        var heights = new List<float>();
        foreach (var s in streets.Values)
            if (s.many >= HomesOfAGallery) heights.Add(s.sum / s.many);
        heights.Sort();
        int all = 0;
        float last = float.MinValue;
        foreach (float y in heights)
        {
            if (y - last < LevelsApart) continue;
            all++;
            last = y;
        }
        return all;
    }

    static float Bare(FreshCity city, List<FreshPlot> homes, System.Func<Vector2, float> along)
    {
        if (homes.Count == 0) return 1f;
        float from = homes.Min(h => h.y), to = homes.Max(h => h.y) + RoofHigh;
        int wide = Mathf.CeilToInt(Within * 2f / Column), tall = Mathf.CeilToInt((to - from) / Row);
        var taken = new bool[wide * tall];
        void Take(float at, float half, float low, float up)
        {
            for (int i = Mathf.Max(0, Mathf.FloorToInt((at - half + Within) / Column)); i <= Mathf.Min(wide - 1, Mathf.FloorToInt((at + half + Within) / Column)); i++)
                for (int j = Mathf.Max(0, Mathf.FloorToInt((low - from) / Row)); j < Mathf.Min(tall, Mathf.CeilToInt((up - from) / Row)); j++) taken[j * wide + i] = true;
        }
        foreach (var p in city.plots.all) Take(along(p.at), p.wide * 0.5f - Column * 0.5f, p.y, p.y + RoofHigh);
        foreach (var w in city.level.ways)
            foreach (var q in w.line.Points) Take(along(new Vector2(q.x, q.z)), Column, q.y, q.y + GalleryHigh);
        return taken.Count(t => !t) / (float)taken.Length;
    }
}
