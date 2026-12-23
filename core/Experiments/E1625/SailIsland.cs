// The Standing Sail (#1625): a white wall of coral rock 330 m high on the side the crew comes from, cut like a sail with its sheet hauled in, and behind it one long green slope down to a bay that faces the evening; a spring at the wall's back runs down it and drops over a ledge above the village.
using UnityEngine;

public sealed class SailIsland : SongIsland
{
    public override string Key => "sail";
    public override string Name => "The Standing Sail";
    public override float HomeBearing => 90f;
    protected override Vector2 LandingNear => new(-352f, 20f);
    public override Vector2 Camp => new(-296f, 52f);
    public override Vector2 Village => new(-250f, -52f);
    public override Vector2 Growing => new(-150f, -96f);
    public override Vector2 WaterDrawn => new(-262f, 108f);
    public override Vector2 High => new(268f, 146f);
    public override Vector2 Anchorage => new(-560f, 60f);
    public override Vector2[] ByWayOf => new[] { new Vector2(-40f, -300f), new Vector2(150f, -330f) };
    public override float Clinging => 0.12f;
    public override Color Stone => new(0.86f, 0.83f, 0.74f);
    public override Color StoneDark => new(0.6f, 0.57f, 0.49f);

    static readonly Vector2[] Shore =
    {
        new(40f, -800f), new(170f, -640f), new(262f, -430f), new(312f, -210f), new(330f, 0f), new(316f, 190f), new(262f, 350f), new(190f, 480f), new(60f, 590f), new(-120f, 610f),
        new(-300f, 600f), new(-480f, 540f), new(-590f, 440f), new(-580f, 340f), new(-470f, 285f), new(-380f, 190f), new(-345f, 60f), new(-352f, -80f), new(-420f, -200f), new(-540f, -270f),
        new(-590f, -370f), new(-520f, -500f), new(-380f, -590f), new(-220f, -660f), new(-90f, -770f),
    };

    static readonly Vector2[] Wall =
    {
        new(-820f, 40f), new(-640f, 172f), new(-430f, 262f), new(-210f, 312f), new(0f, 330f), new(190f, 316f), new(350f, 262f), new(480f, 190f), new(600f, 60f),
    };

    static readonly Vector2[] Crest =
    {
        new(-820f, 8f), new(-700f, 26f), new(-580f, 60f), new(-440f, 122f), new(-290f, 200f), new(-140f, 268f), new(0f, 314f), new(90f, 334f), new(165f, 342f), new(212f, 334f), new(246f, 268f), new(280f, 172f), new(324f, 98f), new(390f, 62f), new(480f, 40f), new(600f, 14f),
    };

    readonly System.Collections.Generic.List<Vector2> coast = Shaping.Curve(Shore, true, 12f);

    static float WallAt(float z) => Shaping.Along(Wall, z);

    protected override float Before(Vector2 p) => Mathf.Max(Ground(p), Mathf.Max(Shaping.Stack(p, new Vector2(96f, -852f), 34f, 15f), Shaping.Stack(p, new Vector2(62f, -880f), 15f, 10f)));

    float Ground(Vector2 p)
    {
        var w = p + new Vector2(Shaping.Rough(p, 150f, 3, 11), Shaping.Rough(p, 150f, 3, 17)) * 16f * Shaping.Between(120f, -40f, p.x);
        w += Shaping.Coast(p) * Shaping.Between(200f, 300f, Mathf.Abs(p.y - 20f)) * Shaping.Between(160f, 60f, p.x);
        float inland = Shaping.Inside(coast, w);
        float seams = 5f * Mathf.Abs(Mathf.Sin(p.y / 27f + 0.6f * Shaping.Noise(p.y / 70f, 3.1f, 21))) + 3f * Shaping.Noise(p.y / 11f, p.x / 60f, 22);
        seams += 9f * Mathf.Max(0f, Shaping.Noise(p.y / 95f, 7.7f, 25)) + 5f * Shaping.Ridged(new Vector2(p.x * 0.2f, p.y), 44f, 2, 26);
        float face = WallAt(p.y) - seams - p.x;
        float crest = Shaping.Along(Crest, p.y) + 6f * Shaping.Noise(p.y / 40f, 9.3f, 23) + 4f * Shaping.Noise(p.y / 13f, 2.3f, 24);
        float back = Mathf.Max(0f, WallAt(p.y) - 8f - p.x - 34f), reach = 470f + 40f * Mathf.Sin(p.y / 240f);
        float down = Mathf.Clamp01(1f - back / reach);
        float slope = crest * Mathf.Pow(down, 1.55f);
        float ribs = Shaping.Ridged(new Vector2(p.x * 0.35f, p.y), 120f, 3, 31) - 0.55f;
        slope += ribs * 0.22f * slope * Mathf.Clamp01(back / 90f);
        float arms = 34f * Shaping.Between(150f, 330f, Mathf.Abs(p.y - 20f) + 0.12f * (p.x + 300f)) * Shaping.Between(130f, -60f, p.x) * (0.75f + 0.5f * Shaping.Rough(p, 190f, 3, 41));
        float ground = Shaping.Most(slope, arms, 14f) + 5f;
        ground = Stepped(ground, p);
        float bay = Shaping.Between(330f, 200f, Mathf.Abs(p.y - 30f)) * Shaping.Between(-120f, -300f, p.x);
        float shore = Mathf.Lerp(Rocky(inland, p), Beach(inland), bay);
        float land = Shaping.Least(ground, shore, Mathf.Lerp(3f, 2f, bay));
        float under = Mathf.Lerp(Deeps(inland, p), Shelf(inland), Shaping.Between(420f, 240f, Mathf.Abs(p.y - 30f)) * Shaping.Between(-100f, -260f, p.x));
        float height = inland > 0f ? land : under;
        if (p.x < -60f) return height;
        float wall = face < 0f ? Mathf.Max(-34f, -4f + face * 1.4f) : crest * Shaping.Ease(Mathf.Pow(Mathf.Clamp01(face / 34f), 0.8f)) - 4f * (1f - Mathf.Clamp01(face / 6f));
        float at = Shaping.Between(-60f, 40f, p.x);
        return Mathf.Lerp(height, face < 34f ? Mathf.Min(wall, crest + 5f) : Mathf.Min(ground, inland > -20f || face > 34f ? 400f : 0f), at * Shaping.Between(-815f, -700f, p.y) * Shaping.Between(620f, 520f, p.y));
    }

    static float Beach(float inland) => inland < 34f ? inland * 0.075f : 2.55f + (inland - 34f) * 0.05f + Mathf.Max(0f, inland - 190f) * 0.6f;

    static float Shelf(float inland) => inland > -90f ? inland * 0.032f : -2.9f + (inland + 90f) * 0.12f;

    static float Rocky(float inland, Vector2 p) => Mathf.Max(0.3f, inland * (0.9f + 0.7f * Shaping.Rough(p, 60f, 2, 51))) + 2f * Shaping.Between(0f, 6f, inland);

    static float Deeps(float inland, Vector2 p) => Mathf.Max(-40f, inland * 0.28f - 1.2f + 1.2f * Shaping.Noise(p.x / 14f, p.y / 14f, 52));

    static float Stepped(float h, Vector2 p)
    {
        float here = Shaping.Between(-330f, -230f, p.y) * Shaping.Between(330f, 230f, p.y);
        float from = 34f + 7f * Shaping.Noise(p.y / 90f, 4.4f, 61), step = h;
        if (h > from && h < from + 34f)
        {
            float u = (h - from) / 34f;
            step = from + 34f * (u < 0.42f ? u * 0.3f : u < 0.56f ? 0.126f + (u - 0.42f) / 0.14f * 0.62f : 0.746f + (u - 0.56f) / 0.44f * 0.254f);
        }
        return Mathf.Lerp(h, step, here);
    }

    protected override float Wears(Vector2 p, float height)
    {
        float face = WallAt(p.y) - p.x;
        return Shaping.Between(6f, 30f, height) * Shaping.Between(42f, 90f, face) * 0.9f;
    }

    protected override float After(Vector2 p, float height)
    {
        float near = Mathf.Min((p - Village).magnitude, Mathf.Min((p - Growing).magnitude, (p - Camp).magnitude));
        float flat = 5.5f + 0.055f * Mathf.Max(0f, p.x + 330f);
        return height > 1.5f ? Mathf.Lerp(height, Mathf.Min(height, flat + 0.4f * Shaping.Noise(p.x / 30f, p.y / 30f, 63)), Shaping.Between(105f, 55f, near)) : height;
    }

    protected override void Waters()
    {
        var spring = new Vector2(74f, 96f);
        Filled(spring, 9f, Height(spring) - 1f, 1.6f);
        var lip = Lip(new Vector2(20f, 104f), new Vector2(-190f, 112f));
        var foot = lip + new Vector2(-13f, 0.6f);
        Run(3.2f, 0.5f, 7f, 0f, spring + new Vector2(-8f, 0f), Vector2.Lerp(spring, lip, 0.35f) + new Vector2(0f, 9f), Vector2.Lerp(spring, lip, 0.7f) - new Vector2(0f, 7f), lip);
        float top = streams[0].level[^1], below = Height(foot + new Vector2(-10f, 0f)) - 0.3f;
        Filled(foot + new Vector2(-4f, 0f), 13f, below, 2.4f);
        Hung(lip, foot, top, below, 5f);
        Run(4.2f, 0.55f, 9f, -0.2f, foot + new Vector2(-15f, 0f), new Vector2(-215f, 120f), new Vector2(-262f, 104f), new Vector2(-306f, 112f), new Vector2(-352f, 100f), new Vector2(-376f, 102f));
    }

    Vector2 Lip(Vector2 from, Vector2 to)
    {
        float steepest = 0f;
        var at = from;
        for (float t = 0f; t <= 1f; t += 0.01f)
        {
            var p = Vector2.Lerp(from, to, t);
            float fall = Height(p) - Height(p + new Vector2(-10f, 0f));
            if (fall <= steepest) continue;
            steepest = fall;
            at = p;
        }
        return at;
    }

    public override float Wood(Vector2 p, float height, float slope)
    {
        float face = WallAt(p.y) - p.x;
        if (face < 40f || slope > 1.1f || height < 5f) return 0f;
        float stands = Shaping.Rough(p, 130f, 3, 81) + 0.55f - 0.8f * Shaping.Between(120f, 260f, height);
        return Mathf.Clamp01(stands * 1.3f) * Shaping.Between(5f, 14f, height);
    }

    public override float Palms(Vector2 p, float height, float slope) => p.x > 60f || slope > 0.6f ? 0f : Shaping.Between(1.6f, 2.6f, height) * Shaping.Between(34f, 9f, height) * (0.4f + 0.6f * Shaping.Between(-0.2f, 0.4f, Shaping.Rough(p, 70f, 2, 83)));
}
