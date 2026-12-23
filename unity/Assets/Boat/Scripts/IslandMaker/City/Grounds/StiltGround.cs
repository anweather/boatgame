using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The stilt city's landing quarter's test ground (docs/design/studies/city-from-ground/quarters/stilt/): grey mud flats 480 m square with no seed, seen at two states of the tide by two keys (high water, the game's sea level, and low water, Range under it). A dredged fairway comes in from the sea to a harbour; behind it the mud lies just under high water, cut by channels that follow the plan's rings (one between the two rings, one outside them), a creek in from the harbour's west side, the market's pool and the temple's pool, and by the runnels the ebb leaves; banks of white shell lie where the water slackens; mangroves stand in the water round it all, thickest and highest inland, where the mud rises to low hummocks. Its scatter is oyster-crusted stones on the banks and the mangroves; every unevenness is a fixed hash of the place.
public sealed class StiltGround : ITestGround
{
    public const string High = "stilt-flats", Low = "stilt-flats-low";
    public const float Side = 480f, Range = 1.1f, Mud = -0.58f, HarbourBed = -3.3f, ForestFrom = 128f;

    public static readonly Vector2 Hub = new(240f, 150f), MarketPool = new(235f, 203f), TemplePool = new(205f, 263f);

    public static Vector2 At(float degrees, float out_) => StiltQuarter.At(Hub, degrees, out_);

    readonly struct Channel
    {
        public readonly Vector2[] line;
        public readonly float half, bed, bank;

        public Channel(float half, float bed, float bank, params Vector2[] line)
        {
            this.line = line;
            this.half = half;
            this.bed = bed;
            this.bank = bank;
        }
    }

    static Vector2[] Arc(float from, float to, float out_)
    {
        var line = new Vector2[13];
        for (int i = 0; i < line.Length; i++) line[i] = At(Mathf.Lerp(from, to, i / 12f), out_ + 1.6f * Mathf.Sin(i * 1.7f));
        return line;
    }

    static readonly Channel[] channels =
    {
        new(15f, HarbourBed, 14f, new(240f, 134f), new(247f, 84f), new(233f, 24f), new(238f, -120f)),
        new(4f, -1.3f, 5f, new(206f, 138f), new(194f, 150f), new(193f, 168f), new(203f, 186f), new(216f, 197f), MarketPool),
        new(3.6f, -1.02f, 5f, Arc(-66f, 66f, 54f)),
        new(4.4f, -1.18f, 6f, Arc(-88f, 27f, 91f)),
        new(4f, -1.18f, 6f, At(27f, 91f), new(292f, 246f), new(316f, 256f), new(338f, 246f)),
        new(3f, -1.26f, 5f, MarketPool, new(228f, 222f), new(222f, 240f), TemplePool),
        new(5f, -1.3f, 6f, TemplePool, new(178f, 296f), new(166f, 346f), new(126f, 420f), new(110f, 500f)),
        new(4f, -1.2f, 6f, TemplePool, new(246f, 294f), new(282f, 338f), new(300f, 420f), new(330f, 500f)),
        new(5f, -1.3f, 6f, new(276f, 134f), new(300f, 138f), new(326f, 160f), new(337f, 200f), new(338f, 246f), new(360f, 300f), new(420f, 340f)),
        new(6f, -1.4f, 8f, new(206f, 136f), new(166f, 126f), new(146f, 152f), new(132f, 206f), new(120f, 260f), new(60f, 300f), new(-20f, 330f)),
    };

    public static readonly TestPalette Colours = new(new Color(0.2f, 0.3f, 0.11f), new Color(0.36f, 0.36f, 0.2f), new Color(0.42f, 0.4f, 0.26f),
        new Color(0.4f, 0.37f, 0.31f), new Color(0.3f, 0.28f, 0.235f), new Color(0.72f, 0.68f, 0.6f), new Color(0.23f, 0.21f, 0.165f), new Color(0.3f, 0.28f, 0.24f), new Color(0.68f, 0.64f, 0.56f), new Color(0.56f, 0.52f, 0.42f));

    static readonly Lazy<ISettlementGround> high = new(() => Handed(false)), low = new(() => Handed(true));
    static readonly Lazy<StiltQuarterPlan> plan = new(() => StiltQuarter.Make(high.Value)), planLow = new(() => StiltQuarter.Make(low.Value));

    public static ISettlementGround HighTide => high.Value;
    public static ISettlementGround LowTide => low.Value;
    public static StiltQuarterPlan Plan => plan.Value;
    public static StiltQuarterPlan PlanLow => planLow.Value;

    public const float MudUnder = -0.6f, RaftOver = 0.42f;

    static bool OfTown(SettlementBuilding h) => Array.IndexOf(StiltTownKit.Kinds, h.kit) >= 0;

    static readonly PlaceKit Kit = new(StiltQuarterKit.Kinds.Concat(StiltTownKit.Kinds).ToArray(), (h, below) => OfTown(h) ? StiltTownKit.Make(h, below) : StiltQuarterKit.Make(h, below),
        h => OfTown(h) ? StiltTownKit.Said(h) : StiltQuarterKit.Said(h), h => OfTown(h) ? StiltTownKit.Features(h) : StiltQuarterKit.Features(h)) { alone = h => (h.kit == StiltQuarterKit.Raft ? MudUnder + RaftOver : h.floor, MudUnder) };

    public static readonly MadePlace[] Places =
    {
        new(StiltQuarter.Key, () => StiltQuarter.Settlement(Plan, StiltQuarter.Key), () => Laid(StiltQuarter.Key, false), Kit) { people = () => Plan.People, stands = Rides },
        new(StiltQuarter.LowKey, () => StiltQuarter.Settlement(PlanLow, StiltQuarter.LowKey), () => Laid(StiltQuarter.LowKey, true), Kit) { people = () => PlanLow.People, stands = Rides },
    };

    static (Vector3 corner, Quaternion turn) Rides(SettlementBuilding h, float rock)
    {
        var (corner, turn) = MadePlace.Upright(h);
        if (rock == 0f || h.kit != StiltQuarterKit.Raft) return (corner, turn);
        var tilted = turn * Quaternion.Euler(rock * 0.5f, 0f, rock);
        var middle = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f);
        return (corner + turn * middle - tilted * middle, tilted);
    }

    readonly float water;

    public StiltGround(string key, float water)
    {
        Key = key;
        this.water = water;
    }

    public string Key { get; }
    public float Size => Side;
    public float Water => water;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public TestPalette Palette => Colours;
    public float Folded(float v) => BiomeGrounds.Fold(v, Side);

    static float Ease(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    static float Noise(float x, float z, int salt) => TestGround.Noise(x, z, salt);

    public float Height(float x, float z) => HeightAt(x, z);

    public static float HeightAt(float x, float z)
    {
        var p = new Vector2(x, z);
        float wobble = 1.4f * Noise(x / 9f, z / 9f, 7101) + 0.5f * Noise(x / 2.6f, z / 2.6f, 7102);
        float h = Mud + 0.13f * Noise(x / 24f, z / 24f, 7103) + 0.06f * Noise(x / 6f, z / 6f, 7104) + 0.022f * Noise(x / 1.1f, z / 1.1f, 7105);
        float away = Vector2.Distance(p, Hub);
        float inland = Ease((z - 318f - 26f * Noise(x / 60f, z / 60f, 7106)) / 130f);
        h += inland * Mathf.Max(0.4f, 3.4f + 3f * Noise(x / 48f, z / 48f, 7107) + 1f * Noise(x / 17f, z / 17f, 7108));
        h += 0.3f * Ease((away - 150f) / 60f) * Ease((z - 120f) / 60f);
        float seaward = Ease((132f - z + 10f * Noise(x / 40f, 0f, 7109)) / 120f);
        h -= seaward * 0.85f + 5.5f * Ease((58f - z) / 110f);
        float runnel = 1f - Mathf.Abs(Noise(x / 17f + 0.4f * Noise(x / 7f, z / 7f, 7111), z / 17f, 7110)) * 9f;
        if (runnel > 0f) h -= 0.17f * Ease(runnel) * (1f - inland);
        foreach (var c in channels)
        {
            float d = Off(c.line, p) + wobble;
            if (d > c.half + c.bank) continue;
            float bed = c.bed + 0.07f * Noise(x / 5f, z / 5f, 7112);
            h = Mathf.Min(h, Mathf.Lerp(bed, h, Ease((d - c.half * 0.55f) / (c.half * 0.45f + c.bank))));
        }
        h = Pool(h, p, MarketPool, new Vector2(23f, 15f), -1.0f, wobble);
        h = Pool(h, p, TemplePool, new Vector2(25f, 23f), -1.2f, wobble);
        h = Pool(h, p, new Vector2(240f, 124f), new Vector2(52f, 24f), HarbourBed, wobble);
        h = Pool(h, p, StiltQuarter.DuckPool, new Vector2(9.5f, 9f), -1.25f, wobble * 0.5f);
        float beds = Mathf.Max(Mathf.Abs(x - StiltQuarter.Gardens.x) / 18f, Mathf.Abs(z - StiltQuarter.Gardens.y) / 13f) + wobble * 0.05f;
        if (beds < 1.3f) h = Mathf.Max(h, Mathf.Lerp(0.62f + 0.05f * Noise(x / 3f, z / 3f, 7113), h, Ease((beds - 0.8f) / 0.5f)));
        foreach (var (at, reach, top) in Banks)
        {
            float d = Vector2.Distance(p, at) + wobble * 1.4f;
            if (d < reach) h = Mathf.Max(h, Mathf.Lerp(top, h, Ease(d / reach)));
        }
        return h;
    }

    static float Pool(float h, Vector2 p, Vector2 at, Vector2 reach, float bed, float wobble)
    {
        var d = new Vector2((p.x - at.x) / reach.x, (p.y - at.y) / reach.y);
        float r = d.magnitude + wobble / Mathf.Min(reach.x, reach.y);
        return r >= 1f ? h : Mathf.Min(h, Mathf.Lerp(bed, h, Ease((r - 0.62f) / 0.38f)));
    }

    public static readonly (Vector2 at, float reach, float top)[] Banks =
    {
        (StiltQuarter.ShellGreen, 15f, 0.55f), (new(182f, 137f), 12f, 0.3f), (new(199f, 212f), 9f, -0.18f), (new(311f, 154f), 17f, 0.34f), (new(246f, 244f), 10f, -0.1f), (new(151f, 250f), 15f, 0.25f),
    };

    static float Off(Vector2[] line, Vector2 p)
    {
        float best = float.MaxValue;
        for (int i = 1; i < line.Length; i++)
        {
            var a = line[i - 1];
            var ab = line[i] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-5f, ab.sqrMagnitude));
            best = Mathf.Min(best, Vector2.Distance(p, a + ab * t));
        }
        return best;
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        float over = height - water;
        float bed = 1f - Ease((height + 1.12f + 0.12f * Noise(x / 3f, z / 3f, 7121)) / 0.2f);
        float shell = 0f;
        foreach (var (at, reach, _) in Banks)
            shell = Mathf.Max(shell, 1f - Ease((Vector2.Distance(new Vector2(x, z), at) + 2.5f * Noise(x / 3f, z / 3f, 7122) - reach * 0.3f) / (reach * 0.35f)));
        shell = Mathf.Max(shell, 0.3f * Ease((Noise(x / 2.2f, z / 2.2f, 7123) - 0.42f) / 0.3f) * Ease((Noise(x / 15f, z / 15f, 7124) - 0.1f) / 0.3f));
        float green = Ease((height - 0.12f - 0.25f * Noise(x / 6f, z / 6f, 7125)) / 0.7f);
        float dry = Ease((over - 0.35f + 0.3f * Noise(x / 8f, z / 8f, 7126)) / 0.5f) * 0.75f;
        float rest = 1f - bed;
        shell *= rest * 0.85f;
        rest -= shell;
        green *= rest;
        rest -= green;
        return new TestLook(bed, rest * (1f - dry), shell, rest * dry, 0.55f + 0.4f * Noise(x / 11f, z / 11f, 7127), 0.2f);
    }

    public static float Wooded(float x, float z)
    {
        var p = new Vector2(x, z);
        float away = Vector2.Distance(p, Hub), side = Mathf.Abs(x - Hub.x);
        float ragged = 16f * Noise(x / 26f, z / 26f, 7131) + 6f * Noise(x / 9f, z / 9f, 7132);
        float belt = Ease((away + ragged - ForestFrom) / 14f);
        if (z < 128f) belt *= Ease((side + ragged * 0.6f - 92f - (128f - z) * 1.1f) / 16f) * Ease((z - 70f - ragged) / 16f);
        float pool = Ease((Vector2.Distance(p, TemplePool) + ragged * 0.35f - 33f) / 9f);
        float back = Ease((z - 236f + ragged * 0.6f) / 16f) * pool;
        float beds = Ease((Mathf.Max(Mathf.Abs(x - StiltQuarter.Gardens.x) / 19f, Mathf.Abs(z - StiltQuarter.Gardens.y) / 14f) - 0.9f) / 0.2f);
        return Mathf.Max(belt * pool, back) * beds;
    }

    public static readonly (Vector2 at, float high)[] Lone =
    {
        (new(172f, 133f), 6.4f), (new(184.4f, 162.4f), 7.6f), (new(198f, 208f), 6.8f), (new(203f, 214f), 5f), (new(247f, 243f), 7.6f), (new(252f, 248f), 5.6f), (new(241f, 250f), 6f), (new(319f, 146f), 6.2f), (new(322f, 152f), 4.8f), (new(172f, 238f), 7f), (new(226f, 172f), 4.6f), (new(284f, 190f), 6f),
    };

    TestGroundScatter scatter;

    public static ISettlementGround Handed(bool low) =>
        new TestSettlementGround(new StiltGround(low ? Low : High, low ? -Range : 0f), HeightAt, new SiteMarks().Point(StiltQuarter.Hub, Hub).Point(StiltQuarter.TemplePool, TemplePool));

    public static WorkedGround Laid(string key, bool low)
    {
        SettlementPlan drawn = null;
        SettlementPlan Drawn() => drawn ??= TestGroundVillages.Plan(key);
        return new WorkedGround(key, new ClearedGround(new StiltGround(low ? Low : High, low ? -Range : 0f), Side, Drawn), _ => Array.Empty<EarthPad>(), null, (_, h) => QuarterPieces.Village(Drawn(), h, key));
    }

    public TestGroundScatter Scatter()
    {
        if (scatter != null) return scatter;
        var s = new TestGroundScatter();
        const float cell = 5.2f;
        int n = Mathf.CeilToInt(Side / cell);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                float U(int k) => 0.5f + 0.5f * TestGround.Hash(i * 13 + k, j * 7 - k, 7141);
                float x = (i + 0.15f + 0.7f * U(1)) * cell, z = (j + 0.15f + 0.7f * U(2)) * cell;
                float wooded = Wooded(x, z);
                if (U(3) > wooded * 0.96f) continue;
                float h = HeightAt(x, z);
                if (h < -1.15f) continue;
                float tall = Mathf.Lerp(4.6f, 7.4f, U(4)) + 5.5f * Ease((Vector2.Distance(new Vector2(x, z), Hub) - 150f) / 90f) * (0.6f + 0.4f * U(5));
                tall *= 0.98f + 0.5f * Noise(x / 34f, z / 34f, 7133) * Ease((Vector2.Distance(new Vector2(x, z), Hub) - 120f) / 60f);
                s.trees.Add(Mangrove(new Vector3(x, h, z), tall, U(6), U(7)));
            }
        foreach (var (at, high) in Lone) s.trees.Add(Mangrove(new Vector3(at.x, HeightAt(at.x, at.y), at.y), high, TestGround.Hash((int)at.x, (int)at.y, 7142) * 0.5f + 0.5f, 0.6f));
        foreach (var (at, reach, _) in Banks)
            for (int k = 0; k < 60; k++)
            {
                float U(int m) => 0.5f + 0.5f * TestGround.Hash((int)at.x + k * 5, (int)at.y + m, 7143);
                var p = at + new Vector2(Mathf.Cos(6.283f * U(1)), Mathf.Sin(6.283f * U(1))) * (reach * 0.8f * Mathf.Sqrt(U(2)));
                float size = 0.12f + 0.4f * U(3) * U(3);
                s.stones.Add(new TestStone(new Vector3(p.x, HeightAt(p.x, p.y), p.y), size, 0.5f, 360f * U(4), U(5), 0));
            }
        return scatter = s;
    }

    static TestTree Mangrove(Vector3 foot, float high, float tone, float turn) =>
        new(foot, high, high * 0.92f, 0.12f + high * 0.022f, 4f, 360f * turn, tone, TestTreeKind.Broadleaf, TestSpecies.Mangrove, high * 0.3f);
}
