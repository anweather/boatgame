using System.Collections.Generic;
using UnityEngine;

// The ways of the bone city's landing quarter, by hand, each for its reason. One whale's backbone runs under four of them, the Old One's, from the quay up Kevak Spine, across the market, through the Throat and up the stair into his skull on the brow; the brow stair goes on from the back of his head to the rib hall. Beside it Comb lane, two metres wide, climbs between houses that lean together, and the Needle joins the two under hides; Hata Road goes round by the east for what is too heavy for a stair, the strand runs to the works, Newa lane through the poor's huts back to the well, Pos lane down to the fishers' beach. A way is its middle line with a height at its points (a blank one laid evenly by its length between those given), half its width, and its kind, which is its rank to the eye; the ground is graded to them (BoneLandingGround).
public enum BoneWayKind { Quay, Spine, Road, Strand, Lane, Stair, Path }

public sealed class BoneWay
{
    public readonly string name, why;
    public readonly BoneWayKind kind;
    public readonly float half;
    public readonly Vector2[] line;
    public readonly float[] high;

    public BoneWay(string name, BoneWayKind kind, float half, string why, params (float x, float z, float h)[] points)
    {
        this.name = name;
        this.kind = kind;
        this.half = half;
        this.why = why;
        var sparse = new Vector2[points.Length];
        for (int i = 0; i < points.Length; i++) sparse[i] = new Vector2(points[i].x, points[i].z);
        const int round = 6;
        line = points.Length > 2 ? SettlementSums.Curve(sparse, round) : sparse;
        high = new float[line.Length];
        var along = new float[line.Length];
        for (int i = 1; i < line.Length; i++) along[i] = along[i - 1] + Vector2.Distance(line[i - 1], line[i]);
        var given = new List<(float at, float h)>();
        for (int i = 0; i < points.Length; i++)
        {
            if (float.IsNaN(points[i].h)) continue;
            int near = 0;
            for (int k = 1; k < line.Length; k++)
                if (Vector2.Distance(line[k], sparse[i]) < Vector2.Distance(line[near], sparse[i])) near = k;
            given.Add((along[near], points[i].h));
        }
        for (int i = 0; i < line.Length; i++)
        {
            int k = 1;
            while (k < given.Count - 1 && given[k].at < along[i]) k++;
            high[i] = Mathf.Lerp(given[k - 1].h, given[k].h, Mathf.InverseLerp(given[k - 1].at, given[k].at, along[i]));
        }
    }

    public float Length
    {
        get
        {
            float l = 0f;
            for (int i = 1; i < line.Length; i++) l += Vector2.Distance(line[i - 1], line[i]);
            return l;
        }
    }

    public float Off(Vector2 p, out float height, out float along)
    {
        float best = float.MaxValue, run = 0f;
        height = high[0];
        along = 0f;
        for (int i = 1; i < line.Length; i++)
        {
            var ab = line[i] - line[i - 1];
            float l = ab.magnitude, t = Mathf.Clamp01(Vector2.Dot(p - line[i - 1], ab) / Mathf.Max(l * l, 1e-6f)), d = Vector2.Distance(p, line[i - 1] + ab * t);
            if (d < best)
            {
                best = d;
                height = Mathf.Lerp(high[i - 1], high[i], t);
                along = run + l * t;
            }
            run += l;
        }
        return best;
    }

    public Vector2 At(float along, out Vector2 way, out float height)
    {
        for (int i = 1; i < line.Length; i++)
        {
            float l = Vector2.Distance(line[i - 1], line[i]);
            if (along <= l || i == line.Length - 1)
            {
                float t = l > 0f ? Mathf.Clamp01(along / l) : 0f;
                way = (line[i] - line[i - 1]).normalized;
                height = Mathf.Lerp(high[i - 1], high[i], t);
                return Vector2.Lerp(line[i - 1], line[i], t);
            }
            along -= l;
        }
        way = Vector2.up;
        height = high[0];
        return line[0];
    }
}

public readonly struct BoneLevel
{
    public readonly string name;
    public readonly Vector2 at;
    public readonly float wide, deep, height, round, turn;

    public BoneLevel(string name, float x, float z, float wide, float deep, float height, float round, float turn = 0f)
    {
        this.turn = turn;
        this.name = name;
        at = new Vector2(x, z);
        this.wide = wide;
        this.deep = deep;
        this.height = height;
        this.round = round;
    }

    public Vector2[] Middle
    {
        get
        {
            float a = turn * Mathf.Deg2Rad, half = Mathf.Max(0.5f, deep * 0.5f - 1f);
            var along = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * half;
            return new[] { at - along, at + along };
        }
    }

    public float Outside(Vector2 p)
    {
        var d = p - at;
        float c = Mathf.Cos(turn * Mathf.Deg2Rad), s = Mathf.Sin(turn * Mathf.Deg2Rad), x = Mathf.Abs(d.x * c - d.y * s) - wide * 0.5f + round, z = Mathf.Abs(d.x * s + d.y * c) - deep * 0.5f + round;
        return new Vector2(Mathf.Max(x, 0f), Mathf.Max(z, 0f)).magnitude + Mathf.Min(Mathf.Max(x, z), 0f) - round;
    }
}

public static class BoneLandingWays
{
    const float N = float.NaN;

    public const string Spine = "Kevak Spine", Stair = "the Old One's stair", Brow = "the brow stair", Strand = "Salok strand", Newa = "Newa lane", Well = "the Throat", Comb = "Comb lane", Pos = "Pos lane", Road = "Hata Road", Needle = "the Needle", FishSteps = "Fish steps";
    public const float SkullTurn = 30f, SkullFloorAt = 22.2f, HallTurn = 312f;

    public static readonly BoneLevel Quay = new("the landing", 230f, 275f, 72f, 17f, 1.6f, 1f), MarketPlace = new("Tava market", 270f, 193f, 33f, 20f, 8.2f, 4f), WellYard = new("the listeners' well", 220f, 171f, 13f, 12f, 12.6f, 5f),
        SkullFloor = new("the skull's floor", 198f, 131f, 19f, 16f, SkullFloorAt, 4f, SkullTurn), HallYard = new("the hall's yard", 211f, 113f, 22f, 22f, 25.8f, 8f), HallFloor = new("the hall's floor", 250f, 88f, 33f, 77f, 25.8f, 5f, HallTurn), Green = new("the drying green", 326f, 246f, 13f, 12f, 3.6f, 4f), NewaGreen = new("the ribs' green", 197f, 221f, 15f, 14f, 6.6f, 4f);

    public static readonly BoneLevel Fields = new("the ground outside the tail gate", 111f, 238f, 7f, 7f, 5f, 3f), Pasture = new("the pasture outside the hill gate", 360f, 126f, 8f, 8f, 22f, 3f);

    public static readonly BoneLevel Tail = new("the tail landing", 125f, 281f, 11f, 9f, 1.5f, 4f);

    public static readonly BoneLevel[] Levels = { Quay, MarketPlace, WellYard, SkullFloor, HallYard, HallFloor, Green, NewaGreen, Tail, Fields, Pasture };

    public static readonly BoneWay[] All =
    {
        new(Spine, BoneWayKind.Spine, 2.3f, "the quay to the market, on the Old One's backbone", (228f, 282f, 1.6f), (229f, 268f, 1.8f), (236f, 250f, N), (249f, 234f, N), (259f, 219f, N), (264f, 202f, 8.2f)),
        new(Well, BoneWayKind.Spine, 1.6f, "the market to the well, between the Old One's neck ribs", (256f, 191f, 8.2f), (244f, 186f, N), (234f, 179f, N), (223f, 173f, 12.6f)),
        new(Stair, BoneWayKind.Stair, 1.7f, "the well to the skull, inside the Old One", (217f, 168f, 12.6f), (212.5f, 158f, N), (207f, 147.5f, N), (201.4f, 136.8f, SkullFloorAt)),
        new(Brow, BoneWayKind.Stair, 1.5f, "out by the back of the skull to the rib hall", (193.9f, 123.7f, SkullFloorAt), (197.4f, 118.4f, N), (203.4f, 115f, 25.8f)),
        new(Road, BoneWayKind.Road, 2f, "what is too heavy for a stair, the market to the hall", (284f, 195f, 8.2f), (302f, 190f, N), (322f, 182f, N), (337f, 169f, N), (336f, 154f, N), (320f, 143f, N), (304f, 137f, N), (292f, 130f, N), (281f, 122f, 25.8f)),
        new("the brow walk", BoneWayKind.Path, 1.4f, "along the brow, the bay below", (281f, 122f, 25.8f), (264f, 123f, 25.8f), (250f, 128f, 25.8f), (237f, 132f, 25.8f), (224f, 129f, 25.8f), (214f, 121f, 25.8f)),
        new(Strand, BoneWayKind.Strand, 2.2f, "the landing to the works", (216f, 273f, 1.6f), (196f, 271f, 1.8f), (172f, 269f, 1.8f), (150f, 270f, 1.8f), (128f, 280f, 1.5f)),
        new(Newa, BoneWayKind.Lane, 1.1f, "the works' people home, and on to the well", (168f, 269f, 1.8f), (167f, 252f, N), (162f, 240f, N), (160f, 228f, N), (164f, 215f, N), (174f, 205f, N), (188f, 196f, N), (204f, 184f, N), (216f, 175f, 12.6f)),
        new("the green path", BoneWayKind.Path, 0.9f, "Newa and Comb lane to the children's green between them", (161f, 224f, 6.1f), (176f, 222.4f, N), (190f, 221f, 6.6f), (204f, 220f, 6.6f), (213f, 214f, N), (221.4f, 209f, 8.5f)),
        new(Pos, BoneWayKind.Lane, 1.3f, "the fishers' houses, down to the drying beach", (254.6f, 231.6f, 5.35f), (268f, 230f, N), (286f, 234f, 5f), (304f, 243f, 4.2f), (318f, 257f, 2.8f), (324f, 268f, 1.9f)),
        new("the tail path", BoneWayKind.Path, 1.2f, "the works to the tail gate and the kelp fields outside it", (126f, 278f, 1.5f), (122.6f, 262f, N), (123f, 246f, N), (112f, 238.6f, 5f)),
        new("the hill path", BoneWayKind.Path, 1.2f, "Hata Road to the hill gate and the goose pasture outside it", (337f, 162f, 16.2f), (341.6f, 148f, N), (347.2f, 135.2f, N), (358.6f, 126.6f, 22f)),
        new("the short path", BoneWayKind.Path, 0.8f, "Pos lane to the children's drying green", (308.6f, 247.2f, 3.8f), (321f, 246f, 3.6f)),
        new("the garden path", BoneWayKind.Path, 0.75f, "the well to the rye gardens and the road above", (227f, 169f, 12.6f), (240f, 157.6f, N), (258f, 156.4f, N), (278f, 155f, N), (296f, 150f, N), (314f, 141.8f, 20.7f)),
        new("the drying beach", BoneWayKind.Path, 0.9f, "the drying beach to the landing", (324f, 268f, 1.9f), (304f, 271f, 1.7f), (282f, 272f, 1.7f), (264f, 273f, 1.6f)),
        new(FishSteps, BoneWayKind.Lane, 0.95f, "Pos lane to the market", (285f, 233f, 5f), (287f, 218f, N), (283f, 201f, 8.2f)),
        new(Comb, BoneWayKind.Lane, 1f, "the short way up to the well, between houses that lean together", (237f, 249f, 3.4f), (228f, 238f, N), (222f, 224f, N), (221.5f, 207f, N), (225f, 191f, N), (226f, 177f, 12.6f)),
        new(Needle, BoneWayKind.Lane, 0.8f, "from the Spine through to Comb lane, under hides", (254.4f, 226.4f, 5.75f), (244f, 222f, N), (233f, 218.6f, N), (222f, 217.4f, 7.35f)),
    };

    public static BoneWay Of(string name) => System.Array.Find(All, w => w.name == name);

    public static float Nearest(Vector2 p, out BoneWay way, out float height)
    {
        float best = float.MaxValue;
        way = null;
        height = 0f;
        foreach (var w in All)
        {
            float d = w.Off(p, out float h, out _) - w.half;
            if (d >= best) continue;
            best = d;
            way = w;
            height = h;
        }
        return best;
    }
}
