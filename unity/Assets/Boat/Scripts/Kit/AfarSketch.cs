using System;
using System.Collections.Generic;
using UnityEngine;

// A city's building painted onto its shape from far off (#477). What the whole one throws back is gathered dot by dot, as KitAfar gathers it; then each side of the shape has its facings bent as one and its colours turned up or down (AfarSides) until every side of the building, seen as a whole and under every sun, throws back what the whole building does from there, what the shape leaves out counted in; and the picture is painted for those facings.
public sealed class AfarSketch
{
    const float DotsAMetre = 6f;
    const float Squarely = 2f, Sharp = 0.4f;
    const int LeastDots = 72, MostDots = 130, WallsDots = 24, Turns = 8, Columns = 3;

    static readonly (float up, int around, float turned, float share)[] seenFrom = { (1f, 4, 0f, 1.2f), (10f, 4, 0f, 0.4f), (1f, 4, 0.5f, 0.2f), (32f, 4, 0.5f, 0.4f) }, wallsFrom = { (3f, 4, 0f, 1f), (3f, 4, 0.5f, 0.2f) };

    readonly AfarWhole whole;
    readonly AfarShape shape;
    readonly List<AfarPicture> pictures;
    readonly AfarSides sides;
    readonly int[] sideOf;
    readonly Vector3[][] facings;
    readonly List<KitAfar.Compared> looks = new();
    readonly (Vector3 middle, float reach)[] rooms;

    AfarSketch(AfarWhole whole, AfarShape shape, bool wall, AfarRoom room)
    {
        (this.whole, this.shape) = (whole, shape);
        pictures = shape.charts.ConvertAll(c => new AfarPicture(c, AfarLight.Suns, room));
        (sideOf, rooms) = Sided();
        facings = new Vector3[shape.faces.Count][];
        sides = new AfarSides(rooms.Length, shape.faces.Count * Columns);
        for (int patch = 0; patch < shape.faces.Count * Columns; patch++)
        {
            var face = shape.faces[patch / Columns];
            int side = sideOf[patch / Columns];
            float along = (patch % Columns + 0.5f) / Columns;
            sides.Patch(patch, side, face.Way, Out(side, Along(face, along)));
        }
        var size = whole.hi - whole.lo;
        int dots = wall ? WallsDots : Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(size.x, Mathf.Max(size.y, size.z)) * DotsAMetre), LeastDots, MostDots);
        KitAfar.Looked(whole, shape, wall ? wallsFrom : seenFrom, dots, Gather, room);
        sides.Fit();
    }

    public static KitMesh.Skin Of(AfarWhole whole, AfarShape shape, AfarSheet sheet, bool wall = false, AfarRoom room = null)
    {
        var s = new AfarSketch(whole, shape, wall, room);
        s.Paint();
        s.sides.Remeasure();
        for (int k = 0; k < s.looks.Count; k++) s.Measure(k);
        s.sides.Even();
        s.Paint();
        return KitAfar.Pictured(shape, s.facings, s.pictures, sheet, true);
    }

    void Paint()
    {
        foreach (var p in pictures) p.Blank();
        for (int f = 0; f < facings.Length; f++)
        {
            int side = sideOf[f];
            var face = shape.faces[f];
            var own = facings[f] = Array.ConvertAll(face.at, p => shape.charts[face.chart].dark ? Vector3.down : sides.Bent(side, face.Way, Out(side, p)));
            pictures[face.chart].Painted(face.on, i => own[i], sides.Times(side));
        }
        foreach (var p in pictures) p.Sharpened(Sharp);
    }

    void Measure(int k)
    {
        var look = looks[k];
        for (int dot = 0; dot < look.cheap.Count; dot++)
        {
            int u = look.cheap.hit[dot];
            if (u == AfarView.Nothing) continue;
            var shares = look.cheap.Shares(dot, look.far.Corners(u));
            int f = look.far.owner[u / 3], nth = look.far.Nth(u), side = sideOf[f];
            var facing = (facings[f][0] * shares.x + facings[f][nth + 1] * shares.y + facings[f][nth + 2] * shares.z).normalized;
            var times = sides.Times(side);
            var colour = pictures[shape.faces[f].chart].Colour(look.far.On(u, shares));
            sides.Measured(k, side, new Vector3(colour.x / times.x, colour.y / times.y, colour.z / times.z), facing);
        }
    }

    static Vector3 Along(AfarShape.Face face, float along)
    {
        if (face.at.Length != 4)
        {
            var middle = Vector3.zero;
            foreach (var p in face.at) middle += p / face.at.Length;
            return middle;
        }
        return (Vector3.Lerp(face.at[0], face.at[1], along) + Vector3.Lerp(face.at[3], face.at[2], along)) * 0.5f;
    }

    Vector3 Out(int side, Vector3 p) => (p - rooms[side].middle) / rooms[side].reach;

    void Gather(KitAfar.Compared look)
    {
        var gleam = AfarGleam.Toward(look.toward);
        sides.Look(gleam, look.share);
        looks.Add(look);
        for (int dot = 0; dot < look.near.Count; dot++)
        {
            int t = look.near.hit[dot], u = look.cheap.hit[dot];
            if (u != AfarView.Nothing) sides.Shown(Patch(look, u, dot, out _));
            if (t == AfarView.Nothing) continue;
            var seen = whole.At(t, look.near.Shares(dot, whole.solid.Corners(t)));
            sides.Wanted.Add(seen, look.toward, 1f, gleam);
            if (u == AfarView.Nothing) continue;
            var (face, square) = look.Face(u);
            if (shape.charts[face.chart].dark) continue;
            float counts = look.share * Mathf.Pow(square, Squarely);
            int patch = Patch(look, u, dot, out var on);
            pictures[face.chart].Told(on).Add(seen, look.toward, counts, gleam);
            sides.Told(patch).Add(seen, look.toward, counts, gleam);
        }
    }

    int Patch(KitAfar.Compared look, int u, int dot, out Vector2 on)
    {
        int f = look.far.owner[u / 3];
        var face = shape.faces[f];
        on = look.far.On(u, look.cheap.Shares(dot, look.far.Corners(u)));
        if (face.on.Length != 4) return f * Columns + 1;
        float left = Mathf.Min(face.on[0].x, face.on[3].x), right = Mathf.Max(face.on[1].x, face.on[2].x);
        return f * Columns + Mathf.Clamp((int)((on.x - left) / Mathf.Max(1e-3f, right - left) * Columns), 0, Columns - 1);
    }

    static int Turned(AfarShape.Face face)
    {
        var way = face.Way;
        return Mathf.Abs(way.y) > 0.95f ? Turns : Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(way.x, way.z) / (2f * Mathf.PI), 1f) * Turns) % Turns;
    }

    (int[] sideOf, (Vector3 middle, float reach)[] rooms) Sided()
    {
        var known = new Dictionary<(int, int), int>();
        var of = new int[shape.faces.Count];
        var room = new List<(Vector3 lo, Vector3 hi)>();
        for (int f = 0; f < of.Length; f++)
        {
            var key = (shape.faces[f].chart, Turned(shape.faces[f]));
            if (!known.TryGetValue(key, out of[f]))
            {
                known[key] = of[f] = room.Count;
                room.Add((shape.faces[f].at[0], shape.faces[f].at[0]));
            }
            foreach (var p in shape.faces[f].at) room[of[f]] = (Vector3.Min(room[of[f]].lo, p), Vector3.Max(room[of[f]].hi, p));
        }
        var middles = new (Vector3 middle, float reach)[room.Count];
        for (int k = 0; k < middles.Length; k++) middles[k] = ((room[k].lo + room[k].hi) * 0.5f, Mathf.Max(1e-3f, (room[k].hi - room[k].lo).magnitude * 0.5f));
        return (sideOf: of, rooms: middles);
    }
}
