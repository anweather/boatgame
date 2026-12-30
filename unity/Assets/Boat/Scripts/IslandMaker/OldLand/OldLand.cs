using System;
using System.Collections.Generic;
using UnityEngine;

// What thousands of years of water took from a made island's hills and laid down in its valleys (#1770), in centimetres on a square grid: IslandShape adds it to its own height, so the shore, the beaches, the cliffs' line and the sea's bed stay as they are and all that is laid on an island is laid on the worn land. Round a gorge with its bridge the young land is held (gorge), and the island wears about it. Worked out from the recipe alone in plain sums (PlainHills, LongAges), the same on every machine.
public sealed class OldLand
{
    public const int Finest = 1024, Widest = 305, Look = 24;
    public const double SandHeld = 38.0, SandWorn = 78.0, ShoreHeld = 16.0, ShoreWorn = 40.0, StreamFrom = 9000.0, CapFrom = 0.72, GorgeHeld = 42.0, GorgeFree = 150.0;
    public const int AboveFalls = 4;
    public const float Dry = IslandShape.BeachBelow + 0.2f;

    readonly int wide;
    readonly float cell, fromX, fromY;
    readonly short[] taken;
    public readonly List<List<Vector3>> streams = new();

    public float Cell => cell;
    public int Wide => wide;

    public readonly GorgePlan gorge;

    public OldLand(IslandRecipe recipe, GorgePlan gorge) : this(recipe, OldLandKind.Of(recipe.biome).Asked(recipe), gorge, out _, out _) { }

    public OldLand(IslandRecipe recipe, AgesAsked asked, GorgePlan gorge, out LongAges ages, out StreamBeds beds)
    {
        this.gorge = gorge;
        var hills = new PlainHills(recipe);
        Bounds(recipe, hills, out double west, out double south, out double side);
        int each = Finest;
        while (side * 256.0 / each > Widest - 1) each += 256;
        wide = (int)Math.Ceiling(side * 256.0 / each / 8.0) * 8 + 1;
        cell = each / 256f;
        (fromX, fromY) = ((float)west, (float)south);
        asked.wide = wide;
        asked.cell = each;
        var today = new int[wide * wide];
        asked.ground = new int[wide * wide];
        asked.holds = new int[wide * wide];
        for (int c = 0; c < asked.ground.Length; c++)
        {
            double x = west + c % wide * (each / 256.0), y = south + c / wide * (each / 256.0), free = Free(gorge, x, y);
            double h = hills.Height(x, y, out double inland, out double beach);
            today[c] = (int)Math.Floor(h * 100.0 + 0.5) * 655;
            asked.ground[c] = h <= 0.25 ? today[c] : (int)Math.Floor(h * (1.0 + free * asked.stoodOver * PlainSums.Edge(ShoreWorn, ShoreWorn + 0.3 * recipe.radius, inland)) * 100.0 + 0.5) * 655;
            asked.holds[c] = inland <= 0.0 ? 0 : (int)Math.Floor(free * PlainSums.Edge(ShoreHeld + (SandHeld - ShoreHeld) * beach, ShoreWorn + (SandWorn - ShoreWorn) * beach, inland) * 256.0);
        }
        if (asked.level)
        {
            int highest = 0;
            foreach (int g in asked.ground) highest = Math.Max(highest, g);
            asked.capped = (int)Math.Floor(highest * CapFrom);
        }
        double from = Seeded.Plan(recipe.seed, 1773) * PlainSums.Turn;
        asked.RainFrom((int)Math.Floor(PlainSums.Cos(from) * 100.0 + 0.5), (int)Math.Floor(PlainSums.Sin(from) * 100.0 + 0.5));
        ages = new LongAges(asked);
        beds = new StreamBeds(ages, StreamFrom);
        var laid = beds.Whole();
        Led(beds);
        taken = new short[laid.Length];
        for (int c = 0; c < laid.Length; c++)
            if (asked.holds[c] > 0) taken[c] = (short)Math.Max(short.MinValue, Math.Min(short.MaxValue, Math.Floor((laid[c] - (double)today[c]) * Math.Min(256, asked.holds[c] * 3) / 256.0 / 655.0 + 0.5)));
    }

    public const int EveryStation = 4, FewestStations = 60, StreamsKept = 8;
    public const double RunsFrom = 18000.0;

    void Led(StreamBeds beds)
    {
        foreach (var s in beds.all)
        {
            if (s.into >= 0 || streams.Count >= StreamsKept) continue;
            int first = 0;
            while (first < s.many && s.water[first] < RunsFrom) first++;
            if (s.many - first < FewestStations) continue;
            var line = new List<Vector3>();
            for (int k = first; k < s.many; k += EveryStation) line.Add(new Vector3(fromX + s.x[k] / 256f, fromY + s.y[k] / 256f, Mathf.Clamp(IslandValleys.StreamLeastHalf * 0.7f + (float)WaterCuts.Root(s.water[k]) * IslandValleys.StreamHalfPerMetre * 2f, 1f, 3f)));
            streams.Add(line);
        }
    }

    public uint Print
    {
        get
        {
            uint sum = 2166136261;
            foreach (short t in taken) sum = unchecked((sum ^ (ushort)t) * 16777619);
            return sum;
        }
    }

    static double Free(GorgePlan gorge, double x, double y)
    {
        if (gorge == null) return 1.0;
        double least = GorgeFree * GorgeFree;
        for (int k = Math.Max(0, gorge.falls - AboveFalls); k < gorge.river.Count; k++)
        {
            double dx = Math.Floor(gorge.river[k].at.x + 0.5) - x, dy = Math.Floor(gorge.river[k].at.y + 0.5) - y;
            least = Math.Min(least, dx * dx + dy * dy);
        }
        return PlainSums.Edge(GorgeHeld, GorgeFree, Math.Sqrt(least));
    }

    static void Bounds(IslandRecipe recipe, PlainHills hills, out double west, out double south, out double side)
    {
        double most = Math.Ceiling(recipe.OwnLandReach / Look) * Look, east = -most, north = -most;
        west = south = most;
        for (double y = -most; y <= most; y += Look)
            for (double x = -most; x <= most; x += Look)
            {
                if (hills.Inland(x, y, out _) <= -Look) continue;
                west = Math.Min(west, x);
                south = Math.Min(south, y);
                east = Math.Max(east, x);
                north = Math.Max(north, y);
            }
        (west, south) = (west - Look, south - Look);
        side = Math.Max(east - west, north - south) + Look;
    }

    public float By(Vector2 p)
    {
        float x = (p.x - fromX) / cell, y = (p.y - fromY) / cell;
        if (!(x > 0f && y > 0f && x < wide - 1 && y < wide - 1)) return 0f;
        int i = (int)x, j = (int)y, c = j * wide + i;
        x -= i;
        y -= j;
        if (cell > SmoothFrom && i > 0 && j > 0 && i < wide - 2 && j < wide - 2) return Through(Row(c - wide, x), Row(c, x), Row(c + wide, x), Row(c + 2 * wide, x), y) * 0.01f;
        float a = taken[c] + (taken[c + 1] - taken[c]) * x, b = taken[c + wide] + (taken[c + wide + 1] - taken[c + wide]) * x;
        return (a + (b - a) * y) * 0.01f;
    }

    const float SmoothFrom = 4.5f;

    float Row(int c, float x) => Through(taken[c - 1], taken[c], taken[c + 1], taken[c + 2], x);

    static float Through(float a, float b, float c, float d, float t) => b + 0.5f * t * (c - a + t * (2f * a - 5f * b + 4f * c - d + t * (3f * (b - c) + d - a)));
}
