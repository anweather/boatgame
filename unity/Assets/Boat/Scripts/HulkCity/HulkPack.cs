using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A city of lashed hulks laid out (#1794), the flagship first: she lies in the middle, bows to the swell, and the ring of planks round her is the first way. Rows of ships were moored before and behind her on the bend of the swell's crests (HulkFan); between two rows runs a way that the sterns open on; across the rows run the main street and, every so many metres, a lane between two ships' sides with a door in each; the rows' ends are joined by a walk round the outside. To the weather lies a row of gutted hulls that takes the sea, and in its lee the half hulls of the poor; to the lee the landing; beside it a basin of quiet water with a mouth for small boats; downwind, on a float that can be cut loose, whatever burns. All in the frame of HulkLanding, whose hulls, brows and swell it uses: the swell comes from low z.
public sealed class HulkPack
{
    public sealed class Tier
    {
        public HulkTierRecipe of;
        public float z0, z1, rowAt, rowHalf, west, east;

        public float End(float side) => side < 0f ? west : east;
        public string south;
        public readonly List<(float from, float to)> open = new();
    }

    public readonly struct Moored
    {
        public readonly string ship, tier;
        public readonly HulkRank rank;
        public readonly int homes;

        public Moored(string ship, string tier, HulkRank rank, int homes) => (this.ship, this.tier, this.rank, this.homes) = (ship, tier, rank, homes);
    }

    public const string Hawser = "Hawser Street", Quay = "the quay", Ring = "the Ring", Forefoot = "the Forefoot", Windward = "the Weather Walk", Leeward = "the Smoke Walk", FireFloat = "the fire float", BoatBridge = "the Boat Bridge", BasinWalk = "the basin walk", BreakersWay = "the breakers' way", FlagRow = "the Captains' Row", RingRow = "the Ring Row";
    internal const float ShipMost = 27f, Brow = 1f, Bow = 1.1f, FlagSide = 15.15f, FlagFore = 280.5f, FlagRowAt = 316f, RingEnd = 356.3f;
    const float RingEast = 1.85f, RingRowAt = 347f;

    public readonly HulkRecipe recipe;
    public readonly HulkLandingPlan plan = new();
    public readonly HulkFan fan;
    public readonly List<Tier> tiers = new();
    public readonly List<Moored> moored = new();
    public readonly List<(string a, string b)> beside = new();
    public readonly List<(Vector2 at, float angle, float length)> through = new();
    public readonly List<HulkYard> yards = new();
    public readonly int smoke, seed;
    public Vector2 basin, basinMouth, landing, berth;
    public float basinWide, basinDeep, quayAt;
    public HulkDock? dock;

    public int Homes => moored.Sum(m => m.homes);

    internal float U(int k, int salt) => Seeded.Unit(seed, k, salt);

    public HulkPack(HulkRecipe recipe, int seed, int smoke)
    {
        this.recipe = recipe;
        this.seed = seed;
        this.smoke = smoke;
        fan = new HulkFan(recipe.pack.crest);
        var leeSide = new HulkLeeSide(this);
        Flagship();
        Rows(leeSide);
        Outside();
        var berths = new HulkBerths(this);
        foreach (var t in tiers) berths.Fill(t);
        leeSide.Burning();
        HulkLanding.Doors(plan);
        HulkHighWay.Lay(this);
        leeSide.Boats();
        leeSide.Places();
    }

    internal void Way(string name, HulkWayKind kind, float half, float clear, float up, params Vector2[] line) => plan.ways.Add(new HulkWay(name, kind, half, clear, up, line));

    void Flagship()
    {
        HulkLanding.Add(plan, HulkLandingKit.Flagship, HulkLanding.FlagAt, new Vector2(0f, -1f), 13f, 50f, HulkLandingKit.Freeboard(HulkLandingKit.Flagship), 38f, RigShapes.Tar, true, true, false, new SettlementHousehold("hall", HulkLanding.Flag, false, CottageTrade.Labourer, Standing.High));
        moored.Add(new Moored(HulkLanding.Flag, "the flagship", HulkRank.Fine, 1));
        Vector2 V(float x, float z) => new(x, z);
        float up = HulkLanding.StreetUp;
        Way(Forefoot, HulkWayKind.Ring, 2.4f, 1.6f, up + 0.08f, V(293f, 284.4f), V(307f, 284.4f));
        Way(Ring, HulkWayKind.Ring, RingEast, 1.1f, up + 0.1f, V(287f, 284f), V(287f, 349f), V(292f, 354.4f), V(308f, 354.4f), V(313f, 349f), V(313f, 284f));
    }

    void Rows(HulkLeeSide leeSide)
    {
        var pack = recipe.pack;
        float street = HulkLanding.StreetUp;
        float End(HulkTierRecipe t, float side)
        {
            float half = t.half > 0f ? t.half : pack.half;
            var by = t.ships == HulkRank.Halves ? recipe.tiers.FirstOrDefault(x => x.row == t.row && x != t) ?? t : t;
            return half + pack.ragged * (2f * U(Array.IndexOf(recipe.tiers, by) * 2 + (side > 0f ? 1 : 0), 31) - 1f);
        }
        Tier Made(HulkTierRecipe of, float z0, float z1, float rowAt, float rowHalf, string south) => new() { of = of, z0 = z0, z1 = z1, rowAt = rowAt, rowHalf = rowHalf, south = south, west = End(of, -1f), east = End(of, 1f) };
        var fore = recipe.Toward(false).Reverse().ToList();
        var flags = fore[0];
        tiers.Add(Made(flags, FlagFore + 2f * pack.row + Bow, FlagRowAt - 1.5f, FlagRowAt, 1.5f, fore[1].row));
        tiers.Add(Made(flags, FlagRowAt + 1.5f + Bow, RingRowAt - pack.row, RingRowAt, pack.row, FlagRow));
        foreach (float side in new[] { -1f, 1f })
        {
            Way(FlagRow + (side > 0f ? ", east" : ""), HulkWayKind.Row, 1.5f, 0.9f, street + 0.1f, fan.Row(side * FlagSide * 0.977f, side * End(flags, side), FlagRowAt));
            Way(RingRow + (side > 0f ? ", east" : ""), HulkWayKind.Row, pack.row, 1f, street + 0.06f, fan.Row(side * FlagSide * 0.977f, side * End(flags, side), RingRowAt));
        }
        float at = FlagFore + pack.row;
        for (int k = 1; k < fore.Count; k++)
        {
            var t = fore[k];
            bool low = t.ships == HulkRank.Gutted;
            float half = low ? 1.15f : pack.row, deep = t.ships == HulkRank.Halves ? 15.4f : t.ships == HulkRank.Gutted ? 25f : ShipMost + Brow + Bow + 0.6f;
            if (t.ships == HulkRank.Halves)
            {
                float top = at - pack.row - Bow;
                if (k > 1 && fore[k - 1].ships != HulkRank.Halves) top = tiers[^1].z0 - 0.5f;
                tiers.Add(Made(t, top - deep, top, top - deep - 1.15f - 0.35f, 1.15f, t.row));
                at = top - deep - 1.15f - 0.35f;
                continue;
            }
            Way(t.row, low ? HulkWayKind.Low : HulkWayKind.Row, half, low ? 0.7f : 1.1f, low ? HulkLanding.LowUp : street, fan.Row(-End(t, -1f), End(t, 1f), at));
            var south = k + 1 < fore.Count ? fore[k + 1] : null;
            tiers.Add(Made(t, at - half - deep, at - half, at, half, south?.row));
            at = at - half - deep - pack.row;
        }
        var lee = recipe.Toward(true);
        float from = RingRowAt + pack.row;
        for (int k = 0; k < lee.Length; k++)
        {
            bool last = k + 1 == lee.Length;
            float half = last ? pack.quay : pack.row, z1 = from + ShipMost + Brow + Bow + 0.6f, row = z1 + half;
            tiers.Add(Made(lee[k], from, z1, row, half, k == 0 ? RingRow : lee[k - 1].row));
            if (!last) Way(lee[k].row, HulkWayKind.Row, half, 1.1f, street, fan.Row(-End(lee[k], -1f), End(lee[k], 1f), row));
            else quayAt = row;
            from = row + half;
        }
        Streets();
        leeSide.Landing();
    }

    void Streets()
    {
        int part = 0;
        foreach (var t in tiers.OrderByDescending(t => t.z0))
        {
            if (Mathf.Abs(t.of.street) > 150f || t.of == tiers[0].of) continue;
            bool lee = t.of.lee, first = lee && t == tiers.Where(x => x.of.lee).OrderBy(x => x.z0).First();
            float south = first && Mathf.Abs(t.of.street) < 12f ? RingEnd : t.z0, angle = fan.Angle(t.of.street, t.z0);
            Cross(part == 0 ? Hawser : $"{Hawser}, {(part == 1 ? "the second length" : part == 2 ? "before the Forefoot" : $"length {part + 1}")}", HulkWayKind.Street, recipe.pack.street, 1.35f, t, angle, south);
            part++;
            if (t.of.through) Through(t, angle);
        }
    }

    void Through(Tier t, float angle)
    {
        float length = t.z1 - t.z0 - 3.2f, half = (HulkThrough.Breadth * 0.5f + recipe.pack.gap) / Round(t);
        through.Add((fan.At(angle, t.z1 - 1.3f - length * 0.5f), angle, length));
        t.open.Add((angle - half, angle + half));
    }

    internal void Cross(string name, HulkWayKind kind, float half, float clear, Tier t, float angle, float z0)
    {
        float up = kind == HulkWayKind.Squeeze ? HulkLanding.StreetUp - 0.08f : HulkLanding.StreetUp + 0.02f, south = z0;
        var below = tiers.Find(x => x != t && Mathf.Abs(x.z1 - t.z0) < 2.2f && x.of.ships == HulkRank.Halves);
        var line = fan.Across(angle, south, t.z1);
        float foot = up;
        if (below != null)
        {
            line = new[] { fan.At(angle, below.rowAt + below.rowHalf), fan.At(angle, below.z1), fan.At(angle, t.z1) };
            below.open.Add((angle - (half + 0.5f) / fan.reach, angle + (half + 0.5f) / fan.reach));
        }
        plan.ways.Add(new HulkWay(name, kind, half, clear, line, line.Select((_, i) => below != null && i == 0 ? HulkLanding.LowUp + 0.1f : i == 0 && below == null ? foot : up).ToArray()));
        t.open.Add((angle - (half + 0.12f) / Round(t), angle + (half + 0.12f) / Round(t)));
    }

    internal float Round(Tier t) => fan.reach + t.z0 - HulkLanding.FlagAt.y;

    void Outside()
    {
        var rows = new List<(float z, float west, float east, float up)>();
        foreach (var t in tiers.OrderBy(t => t.rowAt))
            if (rows.Count == 0 || t.rowAt - rows[^1].z > 1f) rows.Add((t.rowAt, t.west, t.east, t.of.ships is HulkRank.Gutted or HulkRank.Halves ? HulkLanding.LowUp : t.rowAt == quayAt ? HulkLanding.QuayUp : HulkLanding.StreetUp));
        foreach (float side in new[] { -1f, 1f })
        {
            float walk = recipe.pack.walk;
            var line = rows.Select(r => fan.At(fan.Angle(side * ((side < 0f ? r.west : r.east) + walk), r.z), r.z)).ToArray();
            string name = side == smoke ? Leeward : Windward;
            plan.ways.Add(new HulkWay(name, HulkWayKind.Row, walk, 0.8f, line, rows.Select(r => r.up + 0.02f).ToArray()));
        }
    }
}
