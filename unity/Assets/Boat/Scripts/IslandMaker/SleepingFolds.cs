using System;
using UnityEngine;
using static SleepingBody;

// The folds of the ground on the body that sleeps (#1794, brief 570), metres deep and wide and shaped in the height alone, so that the sun and what grows in them draw them and nothing else does. They were laid out from one place, the palm of its hand (Palm), and stretched from there over the land: from the palm they lie together as a brow, a shut lid, a long mouth and a cheek, and from the sea they are a raised beach, a ledge and gullies like any headland's. A body has them when its island had its life before its city (IslandRecipe.Folded); without it the ground is what it was.
public static class SleepingFolds
{
    public static readonly Vector2 Palm = new(289f, 144f), SeenFromThePalm = new(118f, 240f), HeadTo = new(158f, 254f);

    public readonly struct Fold
    {
        public readonly Vector2[] line;
        public readonly float up, half;

        public Fold(float up, float half, params Vector2[] line)
        {
            this.up = up;
            this.half = half;
            this.line = Curved(line);
        }
    }

    public readonly struct Swell
    {
        public readonly Vector2 at, wide;
        public readonly float up, turn;

        public Swell(float x, float y, float along, float across, float up, float turn = 0f)
        {
            at = new Vector2(x, y);
            wide = new Vector2(along, across);
            this.up = up;
            this.turn = turn * Mathf.Deg2Rad;
        }

        public float At(Vector2 b)
        {
            float c = Mathf.Cos(turn), s = Mathf.Sin(turn), x = b.x - at.x, y = b.y - at.y;
            float u = (x * c + y * s) / wide.x, v = (y * c - x * s) / wide.y, off = u * u + v * v;
            return off > 9f ? 0f : up * Mathf.Exp(-off);
        }
    }

    public static readonly Fold[] Lines =
    {
        new(-5.2f, 3.4f, new(113f, 237f), new(121f, 234.6f), new(130f, 233.6f), new(138f, 234.2f), new(144f, 236.6f), new(148f, 240.4f)),
        new(-3f, 2.6f, new(76f, 238f), new(88f, 235.6f), new(100f, 237.6f), new(110f, 237.4f)),
        new(-3f, 2.6f, new(145f, 236f), new(152f, 235f), new(160f, 237f), new(169f, 242.5f)),
        new(-4.8f, 3f, new(48f, 230.5f), new(62f, 229f), new(80f, 228f), new(100f, 226.6f), new(118f, 223.8f), new(130f, 223.2f), new(138f, 224.4f), new(144f, 227.4f)),
        new(-2.2f, 2.2f, new(146f, 228.6f), new(149.5f, 226.6f), new(151.5f, 223.8f)),
        new(-3f, 2.8f, new(170f, 226f), new(175f, 242f), new(177f, 254f)),
        new(-2.6f, 2.5f, new(183f, 224f), new(188f, 240f), new(190f, 250f)),
        new(-2.4f, 2.4f, new(159f, 226f), new(163f, 240f), new(165f, 250f)),
        new(-0.9f, 2.4f, new(306f, 192f), new(303f, 210f), new(306f, 226f), new(314f, 238f)),
        new(-1f, 2.6f, new(404f, 214f), new(399f, 236f), new(402f, 254f), new(412f, 268f)),
        new(-0.8f, 2.2f, new(478f, 224f), new(488f, 240f), new(502f, 258f), new(520f, 274f)),
        new(-0.7f, 2.2f, new(490f, 204f), new(504f, 216f), new(522f, 226f), new(544f, 230f)),
    };

    static readonly Swell Hood = new(131f, 240f, 13f, 4.4f, 4.6f);

    public static readonly Swell[] Swells =
    {
        new(103f, 247.5f, 7f, 5.5f, 5f),
        new(123f, 250.5f, 15f, 4.4f, 4.2f),
        new(96f, 238f, 7f, 5f, -4f),
        Hood,
        new(133f, 227.4f, 12f, 4.2f, 2.2f),
        new(47f, 246f, 7f, 11f, 4f),
        new(76f, 250f, 9f, 14f, -2.6f),
        new(154f, 243f, 5f, 5f, 3.4f),
    };

    public static float At(Vector2 b)
    {
        float up = 0f;
        foreach (var f in Lines) up += f.up * Ridge(f.line, b, f.half);
        foreach (var s in Swells) up += s.At(b);
        return up;
    }

    public const float HoldsFrom = 1.6f, RimOver = 0.8f, RimHalf = 1.5f, SeepFrom = 0.25f, Calm = 0.6f, HoodShade = 0.6f;

    static float Rim(Vector2 b) => b.x > ManeFrom ? 0f : Ridge(Lines[0].line, new Vector2(b.x, b.y - RimOver), RimHalf);

    public static bool OnTheHead(IslandRecipe asked, Vector2 p) => asked.Folded && OnTheBody(asked, p) is var b && b.x < HeadTo.x && b.y < HeadTo.y;

    public static bool Holds(IslandRecipe asked, Vector2 p)
    {
        if (!asked.Folded) return false;
        var b = OnTheBody(asked, p);
        float broken = TestGround.Noise(b.x / 6f, b.y / 6f, 8541);
        return b.x < ManeFrom ? Rim(b) > 0.5f + 0.25f * broken : At(b) + 1.1f * broken < -HoldsFrom;
    }

    public const float LowRound = 9f, LowOut = 90f, LowSpread = 0.26f;

    public static bool KeptLow(IslandRecipe asked, Vector2 p)
    {
        if (!asked.Folded) return false;
        Vector2 off = OnTheBody(asked, p) - Palm, way = (SeenFromThePalm - Palm).normalized;
        float along = Vector2.Dot(off, way), aside = Mathf.Abs(off.x * way.y - off.y * way.x);
        return off.magnitude < LowRound || along > 0f && along < LowOut && aside < LowRound * 0.6f + LowSpread * along;
    }

    static readonly Color Moss = new(0.235f, 0.25f, 0.2f), Seep = new(0.29f, 0.285f, 0.28f), Lime = new(0.62f, 0.61f, 0.58f), Even = new(0.44f, 0.44f, 0.435f);

    public static Color Weathered(Color hide, Vector2 b)
    {
        float broken = 0.5f + 0.5f * TestGround.Noise(b.x / 3.4f, b.y / 3.4f, 8542), hollow = EasedShare.Smooth((-At(b) - 1.4f) / 3f);
        float calm = Calm * EasedShare.Smooth((ManeFrom + 6f - b.x) / 14f), stained = 1f - 0.6f * calm / Calm;
        float seep = TestGround.Noise(b.x / 2.3f, b.y / 13f, 8543), lime = TestGround.Noise(b.x / 3.1f, b.y / 11f, 8544);
        hide = Color.Lerp(hide, Even, calm);
        hide = Color.Lerp(hide, Seep, HoodShade * Hood.At(b) / Hood.up);
        hide = Color.Lerp(hide, Seep, 0.6f * stained * EasedShare.Smooth((seep - SeepFrom) / 0.35f));
        hide = Color.Lerp(hide, Lime, 0.45f * stained * EasedShare.Smooth((lime - 0.35f) / 0.3f));
        return Color.Lerp(hide, Moss, hollow * (0.4f + 0.45f * broken));
    }
}
