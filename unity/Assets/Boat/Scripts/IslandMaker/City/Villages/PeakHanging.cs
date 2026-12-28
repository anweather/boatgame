using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The hanging side of the city above the clouds, the quarter where one arrives (docs/design/studies/city-from-ground/quarters/peak/plan.md): its buildings on ledges, on stilts and on ropes along the ways PeakWays gives over the rock PeakRock gives, and what moves or runs in it as plain lines (the runnels, the nets that comb the cloud, the kites, the lift), for whoever draws them. Everything is set by hand; no seed.
public sealed class PeakRunnel
{
    public readonly Vector3[] line;
    public readonly float round;

    public PeakRunnel(float round, params Vector3[] line)
    {
        this.round = round;
        this.line = line;
    }
}

public static class PeakHanging
{
    public const string Key = "peak-hanging";
    public static readonly Vector3 BasketAt = new(154f, 4.04f, 82.05f), BarrelAt = new(160f, 4.04f, 82.05f), Axle = new(157f, 11.6f, 82.05f);
    public static readonly Vector3 Again = new(153.9f, 4.05f, 87.6f), AgainFaces = new(155.6f, 5.6f, 89.2f);
    public const float WheelRound = 3f;

    readonly struct Home
    {
        public readonly string kit, name;
        public readonly float x, z, wide, deep, floor, eaves;
        public readonly Vector2 front;
        public readonly bool chimney;
        public readonly Standing standing;

        public Home(string kit, string name, float x, float z, Vector2 front, float wide, float deep, float floor, float eaves = 2.35f, bool chimney = false, Standing standing = Standing.Middle)
        {
            this.kit = kit;
            this.name = name;
            this.x = x;
            this.z = z;
            this.front = front;
            this.wide = wide;
            this.deep = deep;
            this.floor = floor;
            this.eaves = eaves;
            this.chimney = chimney;
            this.standing = standing;
        }
    }

    const string On = PeakHangingKit.LedgeHouse, Out = PeakHangingKit.StiltHouse, Hung = PeakHangingKit.HungHouse;
    static readonly Vector2 South = new(0f, -1f), North = new(0f, 1f), East = new(1f, 0f), West = new(-1f, 0f);

    static readonly Home[] Homes =
    {
        new(PeakHangingKit.LiftHouse, "the lift keeper's house", 164.6f, 97.6f, South, 5.4f, 4.8f, 4.12f, 2.35f, true, Standing.High),
        new(PeakHangingKit.Inn, "the inn", 87.8f, 97f, South, 7.4f, 5.2f, 12.12f, 2.5f, true),
        new(On, "the cloth seller", 95.2f, 97.3f, South, 5f, 4.6f, 12.12f), new(On, "the rope maker", 101.4f, 97.2f, South, 5.2f, 4.6f, 12.12f, 2.35f), new(On, "the root dyer", 107.6f, 97.3f, South, 4.9f, 4.6f, 12.12f, 2.3f, true),
        new(On, "the grandmother's house", 63.2f, 107.6f, South, 5f, 4.4f, 14.12f, 2.1f, false, Standing.High), new(On, "the bone setter's house", 69.6f, 107.7f, South, 5.2f, 4.4f, 14.12f, 2.15f), new(On, "the singer's house", 76f, 107.4f, South, 5f, 4.4f, 14.12f, 2.1f),
        new(On, "the goat woman's house", 76.2f, 98.7f, South, 5.4f, 4.6f, 24.12f, 2.3f, true), new(On, "the water keeper's house", 83f, 98.6f, South, 5.6f, 4.7f, 24.12f, 2.3f), new(On, "the bean grower's house", 90f, 98.8f, South, 5.2f, 4.5f, 24.12f, 2.35f, true), new(On, "the carriers' house", 97f, 98.6f, South, 5.6f, 4.8f, 24.12f, 2.3f), new(On, "the twins' house", 103.8f, 98.7f, South, 5f, 4.6f, 24.12f, 2.3f, false, Standing.High), new(On, "the slate layer's house", 128f, 98.6f, South, 5.6f, 4.7f, 24.12f, 2.35f, true),
        new(On, "the kite maker's house", 102.2f, 60.8f, new Vector2(-0.35f, 0.94f), 4.6f, 4f, 17.1f, 2.2f, false, Standing.High), new(On, "the weather reader's house", 58.4f, 68.6f, new Vector2(0.42f, 0.91f), 4.2f, 3.8f, 27.1f, 2.2f),

        new(Out, "the rope walker's house", 143.8f, 88.4f, North, 4.8f, 4.8f, 4.1f, 2.4f), new(Out, "the step sweeper's house", 133.5f, 88.4f, North, 5f, 4.8f, 7.46f, 2.4f, true), new(Out, "the basket mender's house", 149.6f, 85.6f, North, 4.2f, 4.8f, 4.1f, 2.4f),
        new(Out, "the net mender's house", 86.8f, 75.8f, North, 5.2f, 4.8f, 12.1f, 2.45f, true), new(Out, "the weaver's house", 103.2f, 75.8f, North, 5.4f, 4.8f, 12.1f, 2.45f), new(Out, "the drum maker's house", 80.8f, 81.4f, East, 5f, 4.8f, 12.1f, 2.4f), new(Out, "the honey carrier's house", 108.8f, 84f, West, 5.2f, 4.8f, 12.1f, 2.4f),
        new(Out, "the wind listener's house", 98f, 86.4f, North, 4.8f, 4.6f, 24.1f, 2.4f), new(Out, "the lamp filler's house", 108.6f, 86.4f, North, 5f, 4.6f, 24.1f, 2.4f, true), new(Out, "the midwife's house", 127f, 86.4f, North, 5f, 4.6f, 24.1f, 2.4f, false, Standing.High),

        new(Hung, "the first hung house", 147.8f, 90.7f, North, 4.6f, 4.3f, 17.06f, 2.25f), new(Hung, "the lace maker's house", 153.8f, 90.7f, North, 4.7f, 4.3f, 17.06f, 2.25f), new(Hung, "the young couple's house", 159.8f, 90.7f, North, 4.5f, 4.3f, 17.06f, 2.25f), new(Hung, "the knot tier's house", 165.8f, 90.7f, North, 4.8f, 4.3f, 17.06f, 2.25f, false, Standing.High),
        new(Hung, "the bird catcher's house", 60f, 88.6f, North, 4.6f, 4.3f, 7.06f, 2.25f), new(Hung, "the seed keeper's house", 66f, 88.6f, North, 4.7f, 4.3f, 7.06f, 2.25f), new(Hung, "the flute maker's house", 72f, 88.5f, North, 4.6f, 4.3f, 7.06f, 2.25f),
        new(Hung, "the storm watcher's house", 47f, 91.9f, North, 4.6f, 4.3f, 14.08f, 2.25f), new(Hung, "the old brothers' house", 53f, 92.2f, North, 4.6f, 4.3f, 14.08f, 2.25f),
    };

    static readonly List<(Vector3 lo, Vector3 hi)> housed = Rooms();

    static List<(Vector3 lo, Vector3 hi)> Rooms()
    {
        var all = new List<(Vector3 lo, Vector3 hi)>();
        foreach (var h in Homes)
        {
            if (h.kit != Hung && h.kit != Out) continue;
            bool turned = Mathf.Abs(h.front.x) > 0.5f;
            var half = new Vector3((turned ? h.deep : h.wide) * 0.5f + 0.45f, 0f, (turned ? h.wide : h.deep) * 0.5f + 0.45f);
            all.Add((new Vector3(h.x, h.floor - 0.5f, h.z) - half, new Vector3(h.x, h.floor + h.eaves + 1.7f, h.z) + half));
        }
        return all;
    }

    public static float Housed(Vector3 p)
    {
        float most = -9f;
        foreach (var (lo, hi) in housed) most = Mathf.Max(most, Mathf.Min(Mathf.Min(p.x - lo.x, hi.x - p.x), Mathf.Min(Mathf.Min(p.y - lo.y, hi.y - p.y), Mathf.Min(p.z - lo.z, hi.z - p.z))));
        return most;
    }

    public static IReadOnlyList<SettlementBuilding> Buildings => buildings.Value;

    static readonly Lazy<List<SettlementBuilding>> buildings = new(() => Homes.Select((h, i) => new SettlementBuilding(new Vector2(h.x, h.z), h.front, h.wide, h.deep, h.floor, h.eaves, 1f, PeakParts.Board, PeakParts.Slate, false, h.chimney, 311 * i + 17, new SettlementHousehold(h.name.EndsWith("house") ? "home" : h.kit == PeakHangingKit.Inn ? "inn" : "shop", h.name, true, CottageTrade.Labourer, h.standing), VillageWalling.Plank, h.kit)).ToList());

    public static SettlementPlan Settlement()
    {
        var plan = new SettlementPlan(Key);
        plan.buildings.AddRange(Buildings);
        foreach (var w in PeakWays.All) plan.ways.Add((w.line.Select(p => new Vector2(p.x, p.z)).ToArray(), w.half));
        plan.pieces.AddRange(PeakHangingWorks.Pieces());
        return plan;
    }

    public static readonly PeakRunnel[] Runnels =
    {
        new(0.085f, new(121.2f, 40f, 104f), new(121f, 29.8f, 98f), new(113.4f, 26.75f, 95.5f)),
        new(0.085f, new(113.4f, 26.7f, 95.45f), new(100.4f, 26.55f, 95.35f), new(86f, 26.4f, 95.35f), new(73f, 26.27f, 95.35f)),
        new(0.085f, new(121.2f, 29.3f, 98f), new(119.4f, 27.1f, 93.6f), new(118.06f, 26.2f, 86.1f)),
        new(0.085f, new(121.8f, 13.4f, 94.6f), new(130.6f, 8.7f, 94.3f), new(136.6f, 8.4f, 94.3f), new(141.6f, 5.4f, 94.3f), new(149.8f, 5.1f, 94.5f)),
        new(0.085f, new(113.6f, 14.75f, 94.6f), new(100f, 14.5f, 94.35f), new(85.6f, 14.35f, 94.35f)),
        new(0.07f, new(98.25f, 14.4f, 94.3f), new(98.25f, 12.95f, 93.75f)),
        new(0.085f, new(82.6f, 17.1f, 105.6f), new(79f, 16.9f, 104.7f), new(66f, 16.55f, 104.7f), new(59.6f, 16.35f, 104.9f)),
        new(0.085f, new(122.4f, 26.75f, 95.5f), new(133.2f, 26.4f, 95.6f)),
        new(0.08f, new(133.2f, 26.3f, 95.7f), new(143.4f, 18.3f, 95.6f), new(170f, 17.9f, 95.4f)),
        new(0.085f, new(161.4f, 7.3f, 98.4f), new(160.7f, 6.35f, 83.2f)),
    };

    public const int StreetRunnel = 3;
    public static readonly Vector3 RopeEdge = new(118f, 12.04f, 91.1f), RopePost = new(119f, 12.04f, 92.4f), RopeHook = new(118f, 14.8f, 85.8f), RopeSwings = new(119.9f, 14.55f, 91.05f), RopeSpout = new(118.06f, 26.1f, 85.98f), RopeHead = new(121.7f, 14.3f, 94.55f);
    public static readonly Vector3[] RopeTubs = { new(123f, 12.04f, 94.02f), new(133.6f, 7.4f, 93.98f), new(145f, 4.04f, 94f), new(149.7f, 4.04f, 94.2f) };
    public const float RopeBeamTop = 12.56f, RopeBeamEnds = 85.4f;

    public static readonly Vector3 ReadersBench = new(63f, 26.94f, 69.2f);

    public static readonly (Vector3 a, Vector3 b, float drop)[] Nets =
    {
        (new(76f, 47.5f, 104.5f), new(86f, 48.4f, 105f), 5.6f), (new(87f, 48.6f, 105.2f), new(97.4f, 49.2f, 106f), 5.8f), (new(98.6f, 49.4f, 106.2f), new(109f, 48.8f, 106.4f), 5.6f), (new(125f, 48f, 104.6f), new(136f, 48.8f, 104f), 5.8f), (new(137f, 48.8f, 104f), new(148f, 47.6f, 104.6f), 5.6f),
        (new(56.6f, 33.6f, 73.4f), new(63.4f, 33.2f, 71.6f), 3.6f), (new(95.6f, 22.6f, 65f), new(98f, 22.8f, 58.4f), 3.2f), (new(95.3f, 23.3f, 64.4f), new(86.9f, 25.6f, 66f), 3.4f), (new(86.6f, 25.7f, 66f), new(78.2f, 28.3f, 67.6f), 3.4f), (new(77.9f, 28.4f, 67.7f), new(69.5f, 31.4f, 69.3f), 3.4f), (new(25.2f, 25f, 113.35f), new(34.8f, 25.6f, 114.35f), 3.3f),
    };

    public static readonly (Vector3 from, Vector3 toward, float length, float size, bool blue)[] Kites =
    {
        (new(103.8f, 19.4f, 58f), new(-0.45f, 0.62f, -0.64f), 58f, 3.4f, true), (new(99.2f, 18.2f, 59f), new(-0.75f, 0.45f, -0.5f), 38f, 1.7f, false), (new(23.4f, 21.6f, 109f), new(-0.8f, 0.5f, -0.3f), 46f, 2.2f, true), (new(92f, 13.4f, 79f), new(-0.5f, 0.5f, -0.75f), 66f, 1.5f, false), (new(168f, 20f, 88f), new(0.35f, 0.5f, -0.8f), 52f, 2.4f, false),
    };
}
