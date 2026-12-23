// The Evening Door (#1625): a ring of green cliffs round a hidden bay, its one deep way in an arch of stone 95 m high and 92 m wide that the ship sails through; the ring sinks to a low neck of sand opposite, so the dawn stands in the door for whoever comes from the west, and each evening the sun comes in by it and lies across the water to the village. The ground is cut away past the stone's own wall (CutTo) by more than a cell of the game's 4 m ground, so none of it shows in the way in, and the stone reaches past the cut (StoneTo) onto whole ground.
using UnityEngine;

public sealed class DoorIsland : SongIsland
{
    public const float HalfWide = 46f, Crown = 95f, DoorNorth = -10f, Sill = -13f, CutTo = 1.13f, WholeFrom = 1.2f, StoneTo = 1.34f;

    public override string Key => "door";
    public override string Name => "The Evening Door";
    public override float HomeBearing => 270f;
    protected override Vector2 LandingNear => new(222f, 6f);
    public override Vector2 Camp => new(268f, 34f);
    public override Vector2 Village => new(300f, -58f);
    public override Vector2 Growing => new(392f, 10f);
    public override Vector2 WaterDrawn => new(272f, 96f);
    public override Vector2 High => new(-312f, -8f);
    public override Vector2 Anchorage => new(20f, -10f);
    public override Vector2[] ByWayOf => new[] { new Vector2(190f, -300f), new Vector2(-40f, -330f) };
    public override float Clinging => 0.5f;
    public override Color Stone => new(0.5f, 0.42f, 0.33f);
    public override Color StoneDark => new(0.22f, 0.19f, 0.16f);

    static readonly Vector2[] Shore =
    {
        new(-362f, -10f), new(-372f, 130f), new(-380f, 290f), new(-290f, 440f), new(-120f, 540f), new(90f, 560f), new(290f, 490f), new(430f, 360f), new(500f, 210f), new(520f, 60f), new(515f, -90f), new(480f, -250f), new(380f, -400f), new(210f, -500f),
        new(20f, -530f), new(-170f, -480f), new(-310f, -360f), new(-372f, -190f),
    };

    static readonly Vector2[] Bay =
    {
        new(-262f, -12f), new(-246f, 96f), new(-170f, 176f), new(-40f, 204f), new(90f, 186f), new(180f, 122f), new(216f, 30f), new(212f, -70f), new(160f, -150f), new(50f, -198f), new(-90f, -200f), new(-200f, -150f), new(-250f, -80f),
    };

    static readonly Vector2[] Rim =
    {
        new(-180f, 176f), new(-150f, 214f), new(-128f, 226f), new(-95f, 212f), new(-60f, 156f), new(-38f, 74f), new(-22f, 24f), new(-8f, 9f), new(12f, 9f), new(26f, 26f), new(42f, 104f), new(58f, 196f), new(78f, 262f), new(104f, 300f), new(132f, 268f), new(156f, 208f), new(180f, 176f),
    };

    readonly System.Collections.Generic.List<Vector2> coast = Shaping.Curve(Shore, true, 12f), bay = Shaping.Curve(Bay, true, 10f);

    float Walled(Vector2 p)
    {
        var w = p + new Vector2(Shaping.Rough(p, 120f, 3, 11), Shaping.Rough(p, 120f, 3, 17)) * 18f;
        w += Shaping.Coast(p) * Shaping.Between(300f, 360f, new Vector2(p.x * 0.75f, p.y).magnitude) * Shaping.Between(470f, 380f, p.x + 0.4f * Mathf.Abs(p.y));
        float outer = Shaping.Inside(coast, w), inner = -Shaping.Inside(bay, p + new Vector2(Shaping.Noise(p.x / 40f, p.y / 40f, 13), Shaping.Noise(p.x / 40f, p.y / 40f, 14)) * 9f);
        float turn = Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg;
        float west = Shaping.Between(110f, 150f, Mathf.Abs(turn));
        outer += west * (20f * (Shaping.Ridged(new Vector2(p.x * 0.25f, p.y), 74f, 3, 27) - 0.62f) - 4f);
        float low = Shaping.Between(44f, 20f, Mathf.Abs(turn - 1f));
        float rim = Shaping.Along(Rim, turn) * (1f + 0.1f * Shaping.Rough(p, 90f, 2, 23)) + west * 34f * (Shaping.Ridged(p, 62f, 3, 28) - 0.6f);
        float into = Mathf.Lerp(1.9f, 5.5f, west), away = Mathf.Lerp(1.05f, 6f, west);
        into *= 1f + 0.35f * Shaping.Rough(p, 60f, 2, 25);
        float up = Mathf.Min(inner * into + 1.5f, outer * away + 1.5f);
        float ribs = (Shaping.Ridged(p, 110f, 4, 31) - 0.55f) * Mathf.Min(48f, up * 0.34f) * (1f - 0.75f * west);
        float wall = Shaping.Least(up + ribs, rim + 0.25f * ribs, 24f);
        float lintel = west * Shaping.Between(95f, 62f, Mathf.Abs(p.y - DoorNorth));
        wall = Mathf.Lerp(wall, Shaping.Least(wall, 167f + 0.00012f * (p.y - DoorNorth) * (p.y - DoorNorth) * 60f + 0.6f * Shaping.Noise(p.x / 9f, p.y / 9f, 29), 4f), lintel);
        float neck = Mathf.Min(inner < 34f ? inner * 0.085f : 2.9f + (inner - 34f) * 0.038f, outer < 40f ? outer * 0.1f : 4f + (outer - 40f) * 0.05f) + 0.5f * Shaping.Noise(p.x / 30f, p.y / 30f, 63) * Mathf.Clamp01(Mathf.Min(inner, outer) / 40f);
        if (inner < 0f)
        {
            float shoal = inner > -95f ? inner * 0.032f : -3f + (inner + 95f) * 0.13f, steep = Mathf.Max(-13f, inner * 0.5f - 0.5f);
            return Mathf.Max(-13f, Mathf.Lerp(steep, shoal, Shaping.Between(60f, 34f, Mathf.Abs(turn - 1f))));
        }
        if (outer < 0f) return Mathf.Max(-40f, Mathf.Lerp(outer * 0.32f - 1f, outer > -90f ? outer * 0.02f - 0.2f : -2f + (outer + 90f) * 0.3f, low) + 1.2f * Shaping.Noise(p.x / 14f, p.y / 14f, 52) * (1f - low));
        return Mathf.Lerp(wall, neck, low);
    }

    protected override float Before(Vector2 p) => Mathf.Max(Walled(p), Mathf.Max(Shaping.Stack(p, new Vector2(-436f, 96f), 46f, 17f), Mathf.Max(Shaping.Stack(p, new Vector2(-418f, 142f), 21f, 12f), Shaping.Stack(p, new Vector2(-426f, -178f), 33f, 15f))));

    protected override float Wears(Vector2 p, float height) => Shaping.Between(16f, 50f, height) * Shaping.Between(-235f, -150f, p.x) * 0.9f;

    static bool Way(Vector2 p, out float aside)
    {
        aside = (p.y - DoorNorth) / (HalfWide * (1f + 0.07f * Shaping.Noise(p.x / 26f, p.y / 60f, 91)));
        return p.x < -215f && p.x > -520f;
    }

    protected override float After(Vector2 p, float height)
    {
        if (!Way(p, out float aside)) return height;
        float side = Mathf.Abs(aside) / CutTo;
        if (side >= 1f) return p.x < -345f && height < 3f ? Mathf.Lerp(Mathf.Min(height, Sill), height, Shaping.Between(1f, 1.8f, side)) : height;
        return Mathf.Min(height, Sill + 9f * Mathf.Pow(side, 6f));
    }

    static float Arched(Vector2 p, float aside) => -14f + (Crown + 14f) * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(aside), 2.6f)), 0.55f) * (1f + 0.05f * Shaping.Rough(p, 34f, 3, 93));

    public override bool Vaulted(Vector2 p, out float under, out float over)
    {
        under = over = 0f;
        if (!Way(p, out float aside) || Mathf.Abs(aside) >= WholeFrom) return false;
        over = Walled(p);
        under = Arched(p, aside);
        return over > under && over > 1f;
    }

    public float Whole(Vector2 p) => Walled(p);

    public static bool Opening(Vector2 p, out float under, out float aside)
    {
        under = 0f;
        if (!Way(p, out aside)) return false;
        under = Arched(p, aside);
        return true;
    }

    public override void Vault(out Vector3[,] under, out Vector3[,] over)
    {
        const int Round = 150, Through = 110;
        under = new Vector3[Round + 1, Through + 1];
        over = new Vector3[Round + 1, Through + 1];
        for (int k = 0; k <= Round; k++)
        {
            float u = 2f * k / Round - 1f, aside = StoneTo * Mathf.Sin(u * Mathf.PI * 0.5f);
            Vector2 Stood(float x) => new(x, DoorNorth + aside * HalfWide * (1f + 0.07f * Shaping.Noise(x / 26f, DoorNorth / 60f, 91)));
            float Spare(float x) => Walled(Stood(x)) - Arched(Stood(x), aside);
            float middle = -300f;
            for (float x = -330f; x < -262f; x += 4f)
                if (Spare(x) > Spare(middle)) middle = x;
            float front = Edge(Spare, middle, -430f), back = Edge(Spare, middle, -200f);
            for (int i = 0; i <= Through; i++)
            {
                float t = i / (float)Through, x = Mathf.Lerp(front, back, 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI));
                var p = Stood(x);
                under[k, i] = new Vector3(p.x, Arched(p, aside), p.y);
                float top = Mathf.Lerp(Walled(p), Mathf.Max(Height(p), 0f), Shaping.Between(WholeFrom, 0.5f * (WholeFrom + StoneTo), Mathf.Abs(aside)));
                over[k, i] = new Vector3(p.x, Mathf.Max(top, under[k, i].y), p.y);
            }
        }
    }

    static float Edge(System.Func<float, float> spare, float within, float beyond)
    {
        float step = Mathf.Sign(beyond - within), at = within;
        while (spare(at) > 0f && (beyond - at) * step > 0f) at += step;
        float low = at - step, high = at;
        for (int k = 0; k < 12; k++)
        {
            float half = 0.5f * (low + high);
            if (spare(half) > 0f) low = half;
            else high = half;
        }
        return low;
    }

    protected override void Waters()
    {
        var lip = new Vector2(152f, 262f);
        var way = (new Vector2(118f, 176f) - lip).normalized;
        var foot = lip;
        while (Height(foot) > 15f) foot += way * 2f;
        float level = Height(foot) - 5f;
        var pool = foot - way * 6f;
        Filled(pool, 14f, level, 2.8f, 2f);
        var at = pool;
        while (Height(at) < 112f && (at - pool).magnitude < 70f) at -= way;
        at -= way * 3f;
        var head = at - way * 60f;
        Run(3.6f, 0.6f, 8f, 0f, head, Vector2.Lerp(head, at, 0.5f) + new Vector2(5f, 4f), at);
        Hung(at, pool, streams[0].level[^1], level, 7f);
        Run(4.6f, 0.55f, 9f, -0.2f, pool + new Vector2(13f, -4f), new Vector2(222f, 128f), new Vector2(276f, 108f), new Vector2(262f, 74f), new Vector2(226f, 62f), new Vector2(196f, 58f));
    }

    public override float Wood(Vector2 p, float height, float slope)
    {
        if (slope > 1.9f || height < 7f) return 0f;
        float stands = Shaping.Rough(p, 110f, 3, 81) + 0.85f - 0.55f * Shaping.Between(1.1f, 1.9f, slope) - 0.7f * Shaping.Between(-250f, -300f, p.x);
        return Mathf.Clamp01(stands * 1.3f) * Shaping.Between(8f, 18f, height);
    }

    public override float Palms(Vector2 p, float height, float slope) => slope > 0.6f || p.x < 60f ? 0f : Shaping.Between(1.5f, 2.6f, height) * Shaping.Between(40f, 12f, height) * (0.45f + 0.55f * Shaping.Between(-0.2f, 0.4f, Shaping.Rough(p, 70f, 2, 83)));
}
