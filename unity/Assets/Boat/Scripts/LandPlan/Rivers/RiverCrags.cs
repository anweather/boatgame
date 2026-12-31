// The rock a fall breaks out of (#1756), carried on into the hillside to both sides: the horseshoe's two ends run out along the slope as ledges that sink and rise and leave a way through for whoever climbs, shorter ledges above and below them, and the blocks fallen from all of it. Asked by RiverRules for every fall and by the isle's crag. Plain sums, the same on every machine.
using System.Collections.Generic;
using UnityEngine;

public sealed class RiverWings
{
    public readonly List<(Vector2 at, Vector2 faces, float top)> places = new();

    int Nearest(Vector2 p)
    {
        int found = -1;
        float least = 0.6f;
        for (int k = 0; k < places.Count; k++)
        {
            float d = (places[k].at - p).sqrMagnitude;
            if (d < least) (least, found) = (d, k);
        }
        return found;
    }

    public bool On(Vector2 p, out float top)
    {
        int k = Nearest(p);
        top = k >= 0 ? places[k].top : 0f;
        return k >= 0;
    }

    public Vector2 Facing(Vector2 p)
    {
        int k = Nearest(p);
        return k >= 0 ? places[k].faces : Vector2.zero;
    }
}

public static class RiverCrags
{
    public const int EndsBack = 7;
    public const float WingLeast = 15f, WingMost = 23f, WayThrough = 8.5f, WayWide = 3.4f, Step = 0.7f, ShelfLeast = 2f, ShelfWithin = 8f, ShelfFrom = 1.1f, ShelfGap = 2f, StandsBare = 1.4f, NoWayUp = 2.6f, BareRise = 1.3f, BareWithin = 9f, RunsOn = 16f, RunsWithin = 3.2f, StandsBefore = 0.95f, LipClear = 6.5f;

    static Vector2 Downhill(RiverLand land, Vector2 p, float over)
    {
        var d = new Vector2(land.Base(p - Vector2.right * over) - land.Base(p + Vector2.right * over), land.Base(p - Vector2.up * over) - land.Base(p + Vector2.up * over));
        return d.magnitude > 0.05f ? d.normalized : Vector2.zero;
    }

    static List<Vector2> Along(RiverLand land, Vector2 from, Vector2 way, Vector2 down, float length)
    {
        var line = new List<Vector2>();
        for (float gone = 0f; gone < length; gone += Step)
        {
            var falls = Downhill(land, from, 3f);
            if (falls == Vector2.zero) falls = down;
            var level = new Vector2(-falls.y, falls.x);
            if (Vector2.Dot(level, way) < 0f) level = -level;
            way = (way * 0.86f + level * 0.14f).normalized;
            from += way * Step;
            line.Add(from);
        }
        return line;
    }

    public static float Shelf(RiverLand land, Vector2 p, Vector2 behind)
    {
        float last = land.At(p + behind).ground, steepTo = 1f, shelf = last;
        for (float off = 1.5f; off <= ShelfWithin && off < steepTo + ShelfGap; off += 0.5f)
        {
            float next = land.At(p + behind * off).ground;
            if (next - last > ShelfFrom * 0.5f || off <= ShelfLeast) shelf = next;
            if (next - last > ShelfFrom * 0.5f) steepTo = off;
            last = next;
        }
        return shelf;
    }

    public static RiverWings Wings(RiverLand land, RiverFall fall, RiverWall wall, int seed)
    {
        var wings = new RiverWings();
        var left = new Vector2(-fall.way.y, fall.way.x);
        for (int side = -1; side <= 1; side += 2)
        {
            var end = side < 0 ? wall.line[0] : wall.line[wall.line.Count - 1];
            float length = Mathf.Lerp(WingLeast, WingMost, RiverNoise.Hash(seed, side + 3, 71)) * Mathf.Clamp(fall.High / 3.6f, 0.4f, 1f), through = side < 0 ? WayThrough : -100f;
            var line = Along(land, end, (left * side - fall.way * 0.15f).normalized, fall.way, length);
            for (int k = 0; k < line.Count; k++)
            {
                float gone = (k + 1) * Step, sinks = RiverNoise.Ease(length, length * 0.55f, gone);
                var faces = Downhill(land, line[k], 2f);
                if (faces == Vector2.zero) faces = fall.way;
                float ground = land.At(line[k]).ground, behind = land.At(line[k] - faces * 2.6f).ground, bites = RiverNoise.Along(seed + 72 + side, gone / 3.4f), steps = 0.7f * RiverNoise.Hash(seed + side, (int)(gone / 2.3f), 73);
                float top = Mathf.Max(behind, ground) + 0.35f + steps + 0.9f * bites - 2.6f * (1f - sinks) - 5f * RiverNoise.Ease(WayWide * 0.7f, WayWide * 0.35f, Mathf.Abs(gone - through));
                top = Mathf.Min(top, land.At(line[k] + faces * 1.2f).ground + 0.5f + (0.62f + 0.2f * bites) * fall.High);
                float shelf = Shelf(land, line[k], -faces) + 0.1f;
                if (sinks > 0.5f && shelf - ground > (Mathf.Abs(gone - through) < WayWide ? NoWayUp : StandsBare)) top = Mathf.Max(top, shelf);
                wings.places.Add((line[k], faces, top));
            }
            if (side < 0) for (int k = 0; k < line.Count; k++) wall.line.Insert(0, line[k]);
            else wall.line.AddRange(line);
        }
        return wings;
    }

    public static void BareBanks(RiverLand land, RiverWall wall, RiverWings wings, int seed)
    {
        var line = new List<Vector2>();
        foreach (var p in wall.line)
        {
            bool bare = wings.On(p, out _) && Bare(land, p, -wings.Facing(p));
            var at = bare ? Steepest(land, p, -wings.Facing(p)) : p;
            if (bare && (line.Count == 0 || (at - line[line.Count - 1]).magnitude < 2.2f))
            {
                if (line.Count == 0 || (at - line[line.Count - 1]).magnitude > 0.35f) line.Add(at);
                continue;
            }
            Faced(land, line, seed + land.walls.Count);
            line = new List<Vector2>();
            if (bare) line.Add(at);
        }
        Faced(land, line, seed + land.walls.Count);
        int many = wall.line.Count;
        if (many < 2 * EndsBack + 2) return;
        RunOn(land, wall.line[EndsBack], (wall.line[0] - wall.line[EndsBack]).normalized, wings.Facing(wall.line[EndsBack]), seed + land.walls.Count);
        RunOn(land, wall.line[many - 1 - EndsBack], (wall.line[many - 1] - wall.line[many - 1 - EndsBack]).normalized, wings.Facing(wall.line[many - 1 - EndsBack]), seed + land.walls.Count);
    }

    static void RunOn(RiverLand land, Vector2 from, Vector2 way, Vector2 faces, int seed)
    {
        var line = new List<Vector2>();
        for (float gone = 0f; gone < RunsOn && faces != Vector2.zero; gone += Step)
        {
            var at = Steepest(land, from + faces, -faces);
            if ((at - from).magnitude > RunsWithin || land.At(at - faces * 0.5f).ground - land.At(at + faces * 0.5f).ground < BareRise || land.WaterNear(at, 0f, 1f)) break;
            bool clear = !ByALip(land, at);
            if (!clear && line.Count > 0) break;
            if (clear) line.Add(at);
            if (line.Count > 2) way = (way * 0.7f + (at - line[line.Count - 3]).normalized * 0.3f).normalized;
            var across = new Vector2(way.y, -way.x);
            faces = Vector2.Dot(across, faces) < 0f ? -across : across;
            from = at + way * Step;
        }
        if (line.Count < 4) return;
        var goes = line[line.Count - 1] - line[0];
        if (Vector2.Dot(new Vector2(goes.y, -goes.x), faces) < 0f) line.Reverse();
        Faced(land, line, seed);
    }

    static bool Bare(RiverLand land, Vector2 p, Vector2 behind)
    {
        var at = Steepest(land, p, behind);
        return land.At(at + behind * 0.5f).ground - land.At(at - behind * 0.5f).ground > BareRise && (at - p).magnitude > 1.5f && !land.WaterNear(at) && !ByALip(land, at);
    }

    static bool ByALip(RiverLand land, Vector2 p)
    {
        foreach (var fall in land.EveryFall)
            if ((fall.at - p).magnitude < fall.half + LipClear) return true;
        return false;
    }

    static Vector2 Steepest(RiverLand land, Vector2 p, Vector2 behind)
    {
        float most = 0f, found = 0f, last = land.At(p).ground;
        for (float off = 0.5f; off <= BareWithin; off += 0.5f)
        {
            float next = land.At(p + behind * off).ground;
            if (next - last > most) (most, found) = (next - last, off - 0.25f);
            last = next;
        }
        return p + behind * found;
    }

    static void Faced(RiverLand land, List<Vector2> line, int seed)
    {
        if (line.Count < 4) return;
        var wall = new RiverWall { blocks = 0.42f, leans = 0.4f, seed = seed };
        var goes = (line[line.Count - 1] - line[0]).normalized;
        var faces = new Vector2(goes.y, -goes.x);
        foreach (var p in line) wall.line.Add(p + faces * StandsBefore);
        wall.top = p => Shelf(land, p, -faces) + 0.15f;
        wall.footAt = p => land.At(p + faces * 1.4f).ground - 0.9f;
        wall.under = p => land.At(p).ground;
        wall.foot = land.At(line[line.Count / 2] + faces * 1.4f).ground - 0.9f;
        land.walls.Add(wall);
    }

    public static void Ledges(RiverLand land, RiverFall fall, int seed)
    {
        if (fall.High < 1.8f) return;
        var left = new Vector2(-fall.way.y, fall.way.x);
        int many = fall.High > 3f ? 6 : 3;
        for (int n = 0; n < many; n++)
        {
            float side = n % 2 == 0 ? 1f : -1f, off = fall.half + 4.2f + 9f * RiverNoise.Hash(seed, n, 74), down = Mathf.Lerp(-7.5f, 6.5f, (n + RiverNoise.Hash(seed, n, 75)) / many), length = 4f + 5f * RiverNoise.Hash(seed, n, 76);
            Ledge(land, fall.at + left * (side * off) + fall.way * down, left * side, fall.way, length, 0.9f + 1.1f * RiverNoise.Hash(seed, n, 77), seed + 200 + n * 7);
        }
    }

    public static void Ledge(RiverLand land, Vector2 from, Vector2 way, Vector2 down, float length, float high, int seed)
    {
        var line = Along(land, from, way, down, length);
        if (line.Count < 4 || line.Exists(p => land.WaterNear(p))) return;
        var middle = line[line.Count / 2];
        var faces = Downhill(land, middle, 2f);
        if (faces == Vector2.zero) return;
        var goes = (line[line.Count - 1] - line[0]).normalized;
        if (Vector2.Dot(new Vector2(goes.y, -goes.x), faces) < 0f) line.Reverse();
        var wall = new RiverWall { blocks = 0.42f, leans = 0.5f, seed = seed, ledge = true };
        wall.line.AddRange(line);
        var (a, b) = (line[0], line[line.Count - 1]);
        wall.top = p =>
        {
            float along = Mathf.Clamp01(Vector2.Dot(p - a, (b - a).normalized) / Mathf.Max((b - a).magnitude, 0.1f)), ends = RiverNoise.Ease(0f, 0.3f, along) * RiverNoise.Ease(1f, 0.7f, along);
            return Mathf.Max(land.At(p - faces * 1.8f).ground, land.At(p).ground) - 0.5f + ends * (high * (0.75f + 0.35f * RiverNoise.Along(seed + 1, along * length / 1.9f)) + 0.2f);
        };
        wall.foot = 0f;
        wall.footAt = p => land.At(p + faces).ground - 0.8f;
        wall.under = p => land.At(p).ground;
        land.walls.Add(wall);
    }
}
