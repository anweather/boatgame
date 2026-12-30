using System;
using System.Collections.Generic;
using UnityEngine;

// What thousands of years of water took from a made island's hills and laid down in its valleys (#1770), in centimetres on a square grid: IslandShape adds it to its own height, so the shore, the beaches, the cliffs' line and the sea's bed stay as they are and all that is laid on an island is laid on the worn land. Round a gorge with its bridge the young land is held (gorge), and the island wears about it. Worked out from the recipe alone in plain sums (PlainHills, LongAges), the same on every machine.
public sealed class OldLand
{
    public const int Finest = 1024, Widest = 305, WidestGreat = 337, Look = 24;
    public const double SandHeld = 38.0, SandWorn = 78.0, ShoreHeld = 16.0, ShoreWorn = 40.0, StreamFrom = 9000.0, CapFrom = 0.72, GorgeHeld = 42.0, GorgeFree = 150.0;
    public const int AboveFalls = 4;
    public const float Dry = IslandShape.BeachBelow + 0.2f;
    public const double Metre = 65500.0, LowFrom = 2.9, LowRise = 0.017, LowMost = 260.0, LowOver = 1.2, LowDips = 0.12;
    public const float LakesWet = 0.5f, LakesPeak = 25f;

    public readonly List<OldLakes.Lake> lakes = new();

    public static bool Holds(IslandRecipe recipe) => recipe.Years > 0 && recipe.wetness >= LakesWet && recipe.peak >= LakesPeak && !OldLandKind.Of(recipe.biome).young;

    readonly int wide;
    readonly bool whole;
    readonly float cell, fromX, fromY;
    readonly short[] taken;
    readonly OldTors.Tor[] tors;
    readonly byte[] torAt;
    readonly int seed;
    public readonly List<List<Vector3>> streams = new(), inlets = new();

    public float Cell => cell;
    public int Wide => wide;
    public bool Whole => whole;

    public Vector2 At(int x, int y) => new(fromX + x / 256f, fromY + y / 256f);

    public readonly GorgePlan gorge;

    public OldLand(IslandRecipe recipe, YoungLand young) : this(recipe, OldLandKind.Of(recipe.biome).Asked(recipe), young, out _, out _) { }

    public OldLand(IslandRecipe recipe, AgesAsked asked, YoungLand young, out LongAges ages, out StreamBeds beds)
    {
        whole = recipe.form == Landform.Valleys;
        gorge = young?.gorge;
        var hills = new PlainHills(recipe);
        Bounds(recipe, hills, out double west, out double south, out double side);
        int each = Finest;
        while (side * 256.0 / each > (whole ? WidestGreat : Widest) - 1) each += 256;
        wide = (int)Math.Ceiling(side * 256.0 / each / 8.0) * 8 + 1;
        cell = each / 256f;
        (fromX, fromY) = ((float)west, (float)south);
        asked.wide = wide;
        asked.cell = each;
        var today = new int[wide * wide];
        var low = new double[wide * wide];
        asked.ground = new int[wide * wide];
        asked.holds = new int[wide * wide];
        if (whole) Great(recipe, hills, asked, west, south, each / 256.0, low);
        else Laid(recipe, hills, asked, west, south, each / 256.0, low, today);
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
        var worn = new double[laid.Length];
        for (int c = 0; c < laid.Length; c++) worn[c] = laid[c] / Metre is var h && h < low[c] && asked.ground[c] > 0 ? low[c] - (low[c] - h) * LowDips : h;
        new ValleyFloors(worn, wide, each / 256.0, beds, recipe.seed);
        if (Holds(recipe)) lakes = new OldLakes(worn, asked.holds, wide, each / 256.0, beds, recipe.seed).lakes;
        if (!whole)
            for (int c = 0; c < worn.Length; c++) worn[c] = today[c] / Metre + (worn[c] - today[c] / Metre) * Math.Min(256, asked.holds[c] * 3) / 256.0;
        bool turfed = TurfHolds.On(recipe);
        if (turfed) TurfHolds.Lay(worn, asked.holds, wide, each / 256.0, whole ? TurfHolds.OverAGreatShore : 0.0);
        worn = new OldOutlets(worn, wide, each / 256.0, lakes).stands;
        Fed(new OldInlets(worn, wide, each / 256.0, lakes));
        tors = new OldTors(worn, asked.holds, wide, each / 256.0, recipe.seed, whole, lakes, turfed ? 0.0 : OldLandKind.Of(recipe.biome).tors).tors.ToArray();
        seed = recipe.seed;
        torAt = new byte[wide * wide];
        for (int t = 0; t < tors.Length; t++) Mark(t);
        Led(beds);
        taken = new short[laid.Length];
        for (int c = 0; c < laid.Length; c++)
            taken[c] = (short)Math.Max(short.MinValue, Math.Min(short.MaxValue, Math.Floor((worn[c] - (whole ? IslandShape.LandFloor : 0.0)) * 100.0 - (whole ? 0.0 : today[c] / 655.0) + 0.5)));
        if (whole)
            for (int c = 0; c < laid.Length; c++) taken[c] = Math.Max((short)0, taken[c]);
    }

    void Laid(IslandRecipe recipe, PlainHills hills, AgesAsked asked, double west, double south, double each, double[] low, int[] today)
    {
        var gullies = OldLandKind.Of(recipe.biome).young && recipe.form != Landform.Twins ? new YoungGullies(recipe) : null;
        for (int c = 0; c < asked.ground.Length; c++)
        {
            double x = west + c % wide * each, y = south + c / wide * each, free = Free(gorge, x, y);
            double h = hills.Height(x, y, out double inland, out double beach);
            low[c] = Math.Min(LowOn(inland), h + LowOver);
            today[c] = (int)Math.Floor(h * 100.0 + 0.5) * 655;
            asked.ground[c] = h <= 0.25 ? today[c] : (int)Math.Floor(h * (1.0 + free * asked.stoodOver * PlainSums.Edge(ShoreWorn, ShoreWorn + 0.3 * recipe.radius, inland)) * 100.0 + 0.5) * 655;
            double wet = gullies?.Wet(x, y) ?? 1.0;
            if (gullies != null && h > 1.0) asked.ground[c] -= (int)Math.Floor(gullies.Cut(x, y) * wet * free * 100.0 + 0.5) * 655;
            asked.holds[c] = inland <= 0.0 ? 0 : (int)Math.Floor(wet * free * PlainSums.Edge(ShoreHeld + (SandHeld - ShoreHeld) * beach, ShoreWorn + (SandWorn - ShoreWorn) * beach, inland) * 256.0);
        }
    }

    void Great(IslandRecipe recipe, PlainHills hills, AgesAsked asked, double west, double south, double each, double[] low)
    {
        var inland = new double[wide * wide];
        for (int c = 0; c < inland.Length; c++) inland[c] = hills.Inland(west + c % wide * each, south + c / wide * each, out _);
        var stood = new GreatHills(recipe, hills).On(west, south, each, wide, inland);
        for (int c = 0; c < inland.Length; c++)
        {
            low[c] = LowOn(inland[c]);
            asked.ground[c] = (int)Math.Floor(stood[c] * 100.0 + 0.5) * 655;
            asked.holds[c] = inland[c] <= 0.0 ? 0 : 256;
        }
    }

    static double LowOn(double inland) => LowFrom + LowRise * Math.Max(0.0, Math.Min(LowMost, inland - ShoreWorn));

    public const int EveryStation = 4, FewestStations = 60, StreamsKept = 8, StreamsOfAGreat = 16;
    public const double RunsFrom = 18000.0;

    void Fed(OldInlets from)
    {
        foreach (var way in from.lines)
        {
            var line = new List<Vector3>();
            for (int k = 0; k < way.Count; k++)
            {
                if (k % 2 == 1 && k < way.Count - 1) continue;
                var (a, b) = (way[Math.Max(0, k - 1)], way[Math.Min(way.Count - 1, k + 1)]);
                line.Add(new Vector3(fromX + (a.x + 2 * way[k].x + b.x) * 0.25f * cell, fromY + (a.y + 2 * way[k].y + b.y) * 0.25f * cell, HalfOf(way[k].water)));
            }
            inlets.Add(line);
        }
    }

    static float HalfOf(double water) => Mathf.Clamp(IslandValleys.StreamLeastHalf * 0.7f + (float)WaterCuts.Root(water) * IslandValleys.StreamHalfPerMetre * 2f, 1f, 3f);

    void Led(StreamBeds beds)
    {
        foreach (var s in beds.all)
        {
            if (s.into >= 0 || streams.Count >= (whole ? StreamsOfAGreat : StreamsKept)) continue;
            int first = 0;
            while (first < s.many && s.water[first] < RunsFrom) first++;
            if (s.many - first < FewestStations) continue;
            var line = new List<Vector3>();
            for (int k = first; k < s.many; k += EveryStation) line.Add(new Vector3(fromX + s.x[k] / 256f, fromY + s.y[k] / 256f, HalfOf(s.water[k])));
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

    void Mark(int t)
    {
        double reach = tors[t].Reach + cell;
        int i0 = Math.Max(0, (int)((tors[t].x - reach) / cell)), i1 = Math.Min(wide - 1, (int)((tors[t].x + reach) / cell)), j0 = Math.Max(0, (int)((tors[t].y - reach) / cell)), j1 = Math.Min(wide - 1, (int)((tors[t].y + reach) / cell));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++) torAt[j * wide + i] = (byte)(t + 1);
    }

    public IEnumerable<Vector3> Tors()
    {
        foreach (var t in tors) yield return new Vector3(fromX + (float)t.x, fromY + (float)t.y, (float)Math.Max(t.along, t.across));
    }

    public float By(Vector2 p)
    {
        float x = (p.x - fromX) / cell, y = (p.y - fromY) / cell;
        if (!(x > 0f && y > 0f && x < wide - 1 && y < wide - 1)) return 0f;
        int i = (int)x, j = (int)y, c = j * wide + i;
        float tor = torAt[c] == 0 ? 0f : (float)OldTors.Over(tors[torAt[c] - 1], seed, x * (double)cell, y * (double)cell);
        x -= i;
        y -= j;
        if (cell > SmoothFrom && i > 0 && j > 0 && i < wide - 2 && j < wide - 2) return Through(Row(c - wide, x), Row(c, x), Row(c + wide, x), Row(c + 2 * wide, x), y) * 0.01f + tor;
        float a = taken[c] + (taken[c + 1] - taken[c]) * x, b = taken[c + wide] + (taken[c + wide + 1] - taken[c + wide]) * x;
        return (a + (b - a) * y) * 0.01f + tor;
    }

    const float SmoothFrom = 4.5f;

    float Row(int c, float x) => Through(taken[c - 1], taken[c], taken[c + 1], taken[c + 2], x);

    static float Through(float a, float b, float c, float d, float t) => b + 0.5f * t * (c - a + t * (2f * a - 5f * b + 4f * c - d + t * (3f * (b - c) + d - a)));
}
