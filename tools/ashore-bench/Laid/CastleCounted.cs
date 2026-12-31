// What the castle town asks of the card at a place (582): the town cut as the game cuts it (CastlePieces), each square at the fineness its distance shows, its skins handed over for the picture and for each of the sun's four squares of shadow, a look at a time as the game does and with all of a square's looks thrown in one; and how often a dot of it is painted (Painted). `castle-counted [market,hall,bay or x:up:z:yaw:pitch ...]`.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class CastleCounted
{
    public static (string name, Vector3 eye, float yaw, float pitch) Place(string asked, CastlePlan plan)
    {
        float High(Vector2 p) => plan.ground.High(p) + 1.7f;
        switch (asked)
        {
            case "market": return (asked, new Vector3(192f, High(new Vector2(192f, 6f)), 6f), -80f, 3f);
            case "bay": return (asked, new Vector3(700f, 3f, 118f), -100.5f, 4.6f);
            case "hall":
                Vector2 at = plan.middle + new Vector2(19.3f, 19.5f), way = new Vector2(31f, 12.5f) - new Vector2(19.3f, 19.5f);
                return (asked, new Vector3(at.x, plan.recipe.castle.ground + CastleHouse.Base + 1.7f, at.y), Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, -8f);
        }
        var v = asked.Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        return (asked, new Vector3(v[0], v[1], v[2]), v[3], v[4]);
    }

    static bool Joins(CastlePieces.Skin skin, int level) => level == CastlePieces.Near && skin.look != CityLooks.LeadedPane;

    public static int Said(string asked)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var plan = new CastlePlan(CastleRecipe.Kept("castle"));
        var town = new CastleTown(plan);
        new CastlePaving(plan, town.mason).Lay();
        var pieces = new CastlePieces(town.Faces, plan, true);
        Console.WriteLine($"laid in {clock.Elapsed.TotalSeconds:0} s: {pieces.squares.Count} squares, {town.Faces.Count} faces, {plan.rooms.Count} rooms");
        foreach (var place in asked.Split(',')) At(Place(place, plan), pieces, plan);
        return 0;
    }

    static void At((string name, Vector3 eye, float yaw, float pitch) from, CastlePieces pieces, CastlePlan plan)
    {
        var way = Quaternion.Euler(-from.pitch, from.yaw, 0f) * Vector3.forward;
        var toSun = Sky.SunDirection(12f, 15f);
        var frame = new SeenFrame(from.eye, way, Vector3.up, 60f, 16f / 9f, toSun);
        var shown = new List<(float away, Batch mesh, int square, bool casts, bool joins)>();
        int nth = 0;
        foreach (var s in pieces.squares)
        {
            nth++;
            float away = s.Away(from.eye);
            foreach (int level in CastlePieces.Shown(away))
                foreach (var skin in pieces.Cut(s, level))
                    if (skin.tris.Count > 0) shown.Add((away, Batch.Of("town", skin.at, skin.tris, true), nth, level is not (CastlePieces.Hand or CastlePieces.Sky), Joins(skin, level)));
        }
        foreach (var w in pieces.within)
            if (plan.rooms[w.room - 1].Seen(from.eye))
                foreach (var part in new[] { w.always, w.day })
                    foreach (var skin in part.skins[CastlePieces.Near])
                        if (skin.tris.Count > 0) shown.Add((0f, Batch.Of("room", skin.at, skin.tris, false), 0, false, false));
        var seen = shown.Where(x => frame.Pictures(x.mesh.lo, x.mesh.hi)).OrderBy(x => x.away).ToList();
        Console.WriteLine($"\n## {from.name}: eye {from.eye.x:0.0}, {from.eye.y:0.0}, {from.eye.z:0.0}");
        Console.WriteLine($"in the picture {seen.Count} draws, {seen.Sum(x => x.mesh.Triangles) / 1000} thousand triangles, twice over");
        int draws = 0, joined = 0;
        long tris = 0;
        for (int k = 0; k < SeenFrame.Squares; k++)
        {
            var thrown = shown.Where(x => x.casts && frame.Shades(k, x.mesh.lo, x.mesh.hi)).ToList();
            draws += thrown.Count;
            tris += thrown.Sum(x => x.mesh.Triangles);
            joined += thrown.Where(x => x.joins).Select(x => x.square).Distinct().Count() + thrown.Count(x => !x.joins);
        }
        Console.WriteLine($"into the sun's four squares {draws} draws, {tris / 1000} thousand triangles; {joined} draws with each near square of the town one shape");
        Painted.Said(seen.Select(x => x.mesh).ToList(), from.eye, from.eye + way, 60f);
        var rooms = plan.rooms.Select(r => (r.name, away: (Vector3.Max(r.low, Vector3.Min(r.high, from.eye)) - from.eye).magnitude)).OrderBy(r => r.away).Take(3);
        Console.WriteLine("the nearest dark rooms: " + string.Join(", ", rooms.Select(r => $"{r.name} {r.away:0} m")));
    }
}
