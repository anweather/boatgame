using System.Collections.Generic;
using UnityEngine;

// A great city's hinterland (C95, the user: "The rest of the island exists to support the city. People wouldn't build a city on an island without any supporting industry"): the island's land outside the city on a Step grid, given its uses by the city's kind (HinterlandShares) and what the island's biome can give (fields only where the biome is farmed, woods only where it grows trees), filled outward from the city by the walk over land, ragged by a broad noise (RingRag), the nearest first in the order a city needs them (Thunen's rings: gardens, then fields, pasture and woods), a quarry or a mine on the highest rough ground and the kind's own ground (the salt pans, the kelp wrack, the bird cliffs, the cap fields) where it lies; then its villages, farmsteads and fishing hamlets, spread by the farthest first, and the roads from the city's gates to them (roads to the villages, paths to the rest), each from the nearest gate or village it can be reached from, and a path to a village no road can reach. Laid (`Lay`, C96) when the island is settled, so the island cache keeps it: its farmland is D30's field patches held to the farmland's cells, and the ground is drawn by its use (`Looks`: each field plot its crop, the gardens in holdings of beds, the pasture the biome's grass or, where the biome's ground is not green, rye pasture), the woods grown with trees and the open uses kept clear of them.
public sealed class Hinterland
{
    public const float Step = 8f;

    public HinterlandShares shares;
    public int cells;
    public Vector2 origin;
    public HinterlandUse[] uses;
    public readonly Dictionary<HinterlandUse, float> areas = new();
    public readonly List<HinterlandPlace> places = new();
    public readonly List<VillageLaid> villages = new();
    public float land, city;

    public float Hinter => land - city;

    public float AreaOf(HinterlandUse use) => areas.TryGetValue(use, out var a) ? a : 0f;

    public static HinterlandShares[] Kinds => HinterlandShares.Kinds;

    public static HinterlandShares SharesOf(string kind) => HinterlandShares.SharesOf(kind);

    public static Hinterland Lay(IslandShape shape, IslandSites sites)
    {
        var h = Plan(shape, sites);
        shape.hinterland = h;
        HinterlandVillages.Lay(shape, sites.city, h);
        shape.fields.Clear();
        new HinterlandFields(shape, h).Lay();
        return h;
    }

    public static Hinterland Plan(IslandShape shape, IslandSites sites) => new HinterlandMaker(shape, sites.city).Made();

    public HinterlandUse UseAt(Vector2 p)
    {
        int i = Mathf.RoundToInt((p.x - origin.x) / Step), j = Mathf.RoundToInt((p.y - origin.y) / Step);
        return i < 0 || j < 0 || i >= cells || j >= cells ? HinterlandUse.Wild : uses[j * cells + i];
    }

    public static bool Tilled(HinterlandUse u) => u == HinterlandUse.Farmland || u == HinterlandUse.Pasture || u == HinterlandUse.Gardens || u == HinterlandUse.CapFields;

    public Vector2 At(int i, int j) => origin + new Vector2(i * Step, j * Step);

    public const float GardenLong = 40f, GardenShort = 18f, Wobble = 7f, DugShare = 0.85f;

    public static readonly GroundLook RyePasture = new("rye pasture", new Color(0.55f, 0.58f, 0.33f, 1f));
    public static readonly GroundLook[] BoneBeds = { new("beach rye beds", new Color(0.60f, 0.60f, 0.38f, 1f)), new("sea kale beds", new Color(0.42f, 0.51f, 0.37f, 1f)), new("dug earth", new Color(0.42f, 0.35f, 0.26f, 1f)) };
    public static readonly GroundLook[] Beds = { new("green beds", new Color(0.34f, 0.48f, 0.22f, 1f)), new("bean rows", new Color(0.42f, 0.52f, 0.26f, 1f)), new("dug earth", new Color(0.42f, 0.35f, 0.26f, 1f)) };

    public const float GardenIn = 0.04f;

    public bool InAVillage(Vector2 p)
    {
        foreach (var v in villages)
            if ((p - v.middle).sqrMagnitude < v.reach * v.reach) return true;
        return false;
    }

    public const float PlotCell = 16f;
    public readonly List<FieldPlot> plots = new();
    public int[] plotStart, plotIndex;
    public Vector2 plotOrigin;
    public int plotAcross;

    public int PlotAt(Vector2 p)
    {
        if (plotStart == null) return -1;
        var q = p - plotOrigin;
        int i = Mathf.FloorToInt(q.x / PlotCell), j = Mathf.FloorToInt(q.y / PlotCell);
        if (i < 0 || j < 0 || i >= plotAcross || j >= plotAcross) return -1;
        int c = j * plotAcross + i;
        for (int k = plotStart[c]; k < plotStart[c + 1]; k++)
            if (plots[plotIndex[k]].Holds(p)) return plotIndex[k];
        return -1;
    }

    public HinterlandUse UseNear(Vector2 p) => UseAt(p + (new Vector2(Mathf.Sin(p.y * 0.11f + 2f * Mathf.Sin(p.x * 0.07f)), Mathf.Sin(p.x * 0.13f + 2f * Mathf.Sin(p.y * 0.05f))) + 0.6f * new Vector2(Mathf.Sin(p.y * 0.37f + p.x * 0.11f), Mathf.Sin(p.x * 0.41f - p.y * 0.09f))) * (Wobble / 1.6f));

    public bool Looks(IslandShape shape, IslandGround g, Vector2 p, out Color colour)
    {
        colour = default;
        var biome = shape.recipe.biome;
        if (g == IslandGround.Field)
        {
            if (!shape.FieldAt(p, out int crop, out _)) return false;
            var crops = biome.Crops;
            colour = crops[crop % crops.Length].colour;
            return true;
        }
        if (g != IslandGround.Low && g != IslandGround.Mid && g != IslandGround.High) return false;
        bool village = InAVillage(p);
        if (!village && WholeGarden(p, shape.recipe.seed, out int holding))
        {
            var beds = shares.ryeBeds ? BoneBeds : Beds;
            float held = holding / 1000f;
            colour = Color.Lerp(beds[0].colour, beds[1].colour, held / DugShare);
            if (held > DugShare) colour = Color.Lerp(beds[1].colour, beds[2].colour, 0.6f);
            return true;
        }
        if (!village && !OpenNear(p)) return false;
        if (Green(biome.Look(g).colour)) return false;
        colour = RyePasture.colour;
        return true;
    }

    public const float OpenReach = 1.6f;

    public bool OpenNear(Vector2 p)
    {
        float fi = (p.x - origin.x) / Step, fj = (p.y - origin.y) / Step;
        int ci = Mathf.FloorToInt(fi), cj = Mathf.FloorToInt(fj), r = Mathf.CeilToInt(OpenReach);
        float open = 0f, all = 0f;
        for (int j = cj - r + 1; j <= cj + r; j++)
            for (int i = ci - r + 1; i <= ci + r; i++)
            {
                float d = Mathf.Sqrt((i - fi) * (i - fi) + (j - fj) * (j - fj));
                if (d >= OpenReach) continue;
                float w = 1f - IslandShape.Edge(0f, OpenReach, d);
                all += w;
                if (i >= 0 && j >= 0 && i < cells && j < cells && Tilled(uses[j * cells + i])) open += w;
            }
        return all > 0f && open > all * 0.5f;
    }

    public static bool Green(Color c) => c.g > c.r && c.g > c.b * 1.15f && c.g > 0.25f;

    public static int Garden(Vector2 p, int seed)
    {
        Holding(p, seed, out int column, out int row);
        return (int)(Seeded.Grain(seed + 1501, column, row) * 1000f);
    }

    static void Holding(Vector2 p, int seed, out int column, out int row)
    {
        float turn = Seeded.Plan(seed, 1500) * Mathf.PI, cs = Mathf.Cos(turn), sn = Mathf.Sin(turn);
        var q = new Vector2(p.x * cs + p.y * sn, -p.x * sn + p.y * cs);
        row = Mathf.FloorToInt(q.y / GardenShort);
        column = Mathf.FloorToInt((q.x + row * GardenLong * 0.37f) / GardenLong);
    }

    public static Vector2 HoldingCorner(int column, int row, int seed, float u, float v)
    {
        float turn = Seeded.Plan(seed, 1500) * Mathf.PI, cs = Mathf.Cos(turn), sn = Mathf.Sin(turn);
        float qy = (row + v) * GardenShort, qx = (column + u) * GardenLong - row * GardenLong * 0.37f;
        return new Vector2(qx * cs - qy * sn, qx * sn + qy * cs);
    }

    public bool WholeGarden(Vector2 p, int seed, out int holding)
    {
        Holding(p, seed, out int column, out int row);
        holding = (int)(Seeded.Grain(seed + 1501, column, row) * 1000f);
        foreach (var (u, v) in new[] { (0.5f, 0.5f), (GardenIn, GardenIn), (1f - GardenIn, GardenIn), (GardenIn, 1f - GardenIn), (1f - GardenIn, 1f - GardenIn) })
            if (UseAt(HoldingCorner(column, row, seed, u, v)) != HinterlandUse.Gardens) return false;
        return true;
    }

    public bool Treed(Vector2 p) => (UseNear(p) is HinterlandUse.Woods or HinterlandUse.Wild) && !InAVillage(p);

    public bool Open(Vector2 p) => (UseNear(p) is HinterlandUse.Farmland or HinterlandUse.Gardens or HinterlandUse.Pasture or HinterlandUse.CapFields or HinterlandUse.Pans) || InAVillage(p);

    public int Count(HinterlandPlaceKind kind)
    {
        int k = 0;
        foreach (var p in places)
            if (p.kind == kind) k++;
        return k;
    }
}
