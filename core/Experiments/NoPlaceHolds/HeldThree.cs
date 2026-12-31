// The three great cities that are kept in files of their own (start files 5, 6 and 7), made as their files are and asked whether they hold a player (brief 601): the city above the clouds (peak-hanging, peak-crown) and the city in the cave (hollow), each by the shapes the game collides with, its ladders and its ground.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class HeldThree
{
    public static readonly string[] All = { "peak-hanging", "peak-crown", "hollow" };

    public static HeldPlaces.Asked Laid(string key, float cell) => key == "hollow" ? Hollow(cell) : Peak(key, cell);

    const float LostUnder = -15f;

    static void Cells(HeldPlaces.Asked a, IEnumerable<TownCell> cells)
    {
        foreach (var c in cells.Where(c => c.solidTriangles.Length > 0)) a.solids.Add(HeldIsland.Of("town", c.solid.Select(v => v + c.foot).ToList(), c.solidTriangles));
    }

    static void Bounded(HeldPlaces.Asked a)
    {
        (a.lo, a.hi) = (Vector2.one * float.MaxValue, Vector2.one * float.MinValue);
        foreach (var v in a.solids.Where(s => s.name == "town").SelectMany(s => s.triangles)) (a.lo, a.hi) = (Vector2.Min(a.lo, new Vector2(v.x, v.z)), Vector2.Max(a.hi, new Vector2(v.x, v.z)));
        (a.lo, a.hi) = (a.lo - Vector2.one * 10f, a.hi + Vector2.one * 10f);
    }

    static HeldPlaces.Asked Peak(string key, float cell)
    {
        var town = TownKeepTool.Make(PlaceList.Find(key).InPlay, () => 0.0, out _);
        var a = new HeldPlaces.Asked { name = key, cell = cell, ground = (x, z) => town.land.Height(x, z), water = (_, _) => town.land.sea, town = (_, _) => true, edgeIsFree = false, free = p => p.y < LostUnder };
        Cells(a, town.cells);
        Bounded(a);
        foreach (var l in town.hands.ladders) a.climbs.Add((l.before, l.past));
        a.from.Add(town.start.stand);
        return a;
    }

    static HeldPlaces.Asked Hollow(float cell)
    {
        var kept = new HollowMade(() => 0.0).Kept();
        var a = new HeldPlaces.Asked { name = "the city in the cave", cell = cell, ground = (_, _) => float.NaN, water = (_, _) => HollowPlan.Lake, town = (_, _) => true, edgeIsFree = false, free = p => p.y < LostUnder };
        foreach (var p in kept.rock)
        {
            var (at, tris) = p.Stood();
            a.solids.Add(HeldIsland.Of("rock", at.Select(v => v + p.foot).ToList(), tris));
        }
        Cells(a, kept.cells.Select(c => c.town));
        Bounded(a);
        foreach (var l in kept.ladders) a.climbs.Add((l.before, l.past));
        a.from.Add(HollowLaying.OnTheLedge);
        a.from.Add(HollowLaying.Begins);
        return a;
    }
}
