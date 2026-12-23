// The Two Sisters (#1625): two horns of rock, 372 m and 306 m, with a high valley between them that ends at a wall, and the valley's river falling the whole wall, 110 m in one drop, onto flat green ground behind the beach the crew lands on.
using System.Collections.Generic;
using UnityEngine;

public sealed class SistersIsland : SongIsland
{
    public override string Key => "sisters";
    public override string Name => "The Two Sisters";
    public override float HomeBearing => 180f;
    protected override Vector2 LandingNear => new(-24f, -146f);
    public override Vector2 Camp => new(-62f, -84f);
    public override Vector2 Village => new(92f, -48f);
    public override Vector2 Growing => new(-102f, 22f);
    public override Vector2 WaterDrawn => new(6f, -40f);
    public override Vector2 High => new(46f, 152f);
    public override Vector2 Anchorage => new(-10f, -330f);
    public override float Clinging => 0.8f;
    public override Color Stone => new(0.36f, 0.34f, 0.3f);
    public override Color StoneDark => new(0.13f, 0.13f, 0.12f);

    static readonly Vector2 West = new(-372f, -40f), East = new(372f, -96f);

    static readonly Vector2[] Shore =
    {
        new(-690f, -60f), new(-660f, -230f), new(-560f, -380f), new(-420f, -440f), new(-290f, -400f), new(-228f, -300f), new(-196f, -205f), new(-120f, -152f), new(0f, -140f), new(120f, -154f), new(194f, -212f), new(226f, -310f), new(300f, -420f),
        new(430f, -470f), new(570f, -410f), new(670f, -260f), new(680f, -60f), new(610f, 130f), new(470f, 300f), new(280f, 420f), new(60f, 470f), new(-180f, 450f), new(-420f, 370f), new(-600f, 180f),
    };

    static readonly Vector2[] Floor =
    {
        new(-168f, -150f), new(-190f, -60f), new(-178f, 30f), new(-128f, 92f), new(-50f, 118f), new(28f, 112f), new(96f, 92f), new(158f, 44f), new(186f, -40f), new(170f, -150f), new(120f, -260f), new(-120f, -260f),
    };

    readonly List<Vector2> coast = Shaping.Curve(Shore, true, 12f), floor = Shaping.Curve(Floor, true, 8f);

    static float Horn(Vector2 p, Vector2 at, float top, float reach, int salt)
    {
        var off = p - at;
        float turn = Mathf.Atan2(off.y, off.x);
        float ribs = 1f + 0.16f * Mathf.Sin(turn * 5f + salt) + 0.09f * Mathf.Sin(turn * 11f + 2.1f * salt);
        float r = off.magnitude * ribs / reach;
        float cone = top * Mathf.Pow(Mathf.Clamp01(1f - r), 1.75f);
        float stem = top * 0.74f * Shaping.Ease(Mathf.Clamp01(1.32f - r * 5.2f));
        return Shaping.Most(cone, stem, 26f);
    }

    protected override float Before(Vector2 p) => Mathf.Max(Ground(p), Mathf.Max(Shaping.Stack(p, new Vector2(-318f, -476f), 38f, 16f), Shaping.Stack(p, new Vector2(-350f, -500f), 17f, 11f)));

    float Ground(Vector2 p)
    {
        var w = p + new Vector2(Shaping.Rough(p, 170f, 3, 11), Shaping.Rough(p, 170f, 3, 17)) * 22f;
        w += Shaping.Coast(p) * Shaping.Between(210f, 300f, Mathf.Abs(p.x) + Mathf.Max(0f, p.y));
        float inland = Shaping.Inside(coast, w), within = Shaping.Inside(floor, p + new Vector2(Shaping.Noise(p.x / 38f, p.y / 38f, 13), Shaping.Noise(p.x / 38f, p.y / 38f, 14)) * 7f);
        float high = Shaping.Most(Horn(w, West, 372f, 450f, 1), Horn(w, East, 292f, 430f, 2), 30f);
        float valley = 132f + 0.12f * Mathf.Max(0f, p.y - 100f) + 0.0018f * p.x * p.x;
        float ridge = Mathf.Min(valley, 20f + Mathf.Max(0f, 470f - p.y) * 0.95f) * Shaping.Between(-60f, 40f, p.y) * Shaping.Between(430f, 250f, Mathf.Abs(p.x));
        float ground = Shaping.Most(high, ridge, 26f);
        ground += (Shaping.Ridged(p, 170f, 4, 31) - 0.55f) * Mathf.Min(70f, ground * 0.4f) * Shaping.Between(40f, 140f, Mathf.Abs(p.x) + Mathf.Max(0f, p.y - 260f));
        float bay = Shaping.Between(200f, 150f, Mathf.Abs(p.x)) * Shaping.Between(60f, -60f, p.y);
        float flat = 3f + 0.032f * Mathf.Max(0f, p.y + 118f) + 0.5f * Shaping.Noise(p.x / 34f, p.y / 34f, 63);
        ground = within > 0f ? flat : Mathf.Min(Mathf.Max(ground, flat), flat - within * 4.6f);
        float shore = Mathf.Lerp(Rocky(inland, p), inland < 36f ? inland * 0.08f : 2.9f + (inland - 36f) * 0.6f, bay);
        if (inland > 0f) return Shaping.Least(ground, shore, 2f);
        float bayed = Shaping.Between(300f, 190f, Mathf.Abs(p.x)) * Shaping.Between(100f, -100f, p.y);
        return Mathf.Lerp(Mathf.Max(-40f, inland * 0.3f - 1f + 1.2f * Shaping.Noise(p.x / 14f, p.y / 14f, 52)), inland > -90f ? inland * 0.032f : -2.9f + (inland + 90f) * 0.12f, bayed);
    }

    static float Rocky(float inland, Vector2 p) => Mathf.Max(0.3f, inland * (1.3f + 0.8f * Shaping.Rough(p, 60f, 2, 51))) + 3f * Shaping.Between(0f, 6f, inland);

    protected override float Wears(Vector2 p, float height) => Shaping.Between(14f, 40f, height) * Shaping.Between(48f, 95f, -Shaping.Inside(floor, p));

    protected override void Waters()
    {
        var lip = Lip();
        var foot = lip + new Vector2(0f, -30f);
        Run(5f, 0.7f, 10f, 0f, new Vector2(-46f, 330f), new Vector2(-24f, 268f), new Vector2(14f, 214f), new Vector2(-10f, 164f), lip);
        float top = streams[0].level[^1], below = Height(new Vector2(foot.x, 62f)) - 0.5f;
        var pool = foot + new Vector2(0f, -12f);
        Filled(pool, 21f, below, 3.5f);
        Hung(lip, foot, top, below, 9f);
        Run(6f, 0.6f, 9f, -0.2f, pool + new Vector2(0f, -20f), new Vector2(16f, 24f), new Vector2(2f, -30f), new Vector2(18f, -80f), new Vector2(14f, -126f), new Vector2(18f, -168f));
    }

    protected override List<Vector3> Ledge()
    {
        int from = 0, to = 0;
        for (int k = 0; k < floor.Count; k++)
        {
            if ((floor[k] - new Vector2(173f, -128f)).magnitude < (floor[from] - new Vector2(173f, -128f)).magnitude) from = k;
            if ((floor[k] - new Vector2(64f, 104f)).magnitude < (floor[to] - new Vector2(64f, 104f)).magnitude) to = k;
        }
        float whole = 0f, along = 0f, end = Surface(High);
        for (int k = from; k > to; k--) whole += (floor[k - 1] - floor[k]).magnitude;
        whole += 60f;
        var line = new List<Vector3>();
        for (int k = from; k > to; k--)
        {
            var way = (floor[k - 1] - floor[k + 1]).normalized;
            var outward = new Vector2(way.y, -way.x);
            float level = Mathf.Lerp(6f, end, along / whole);
            var at = floor[k] - outward * 14f;
            for (float d = -14f; d < 60f && Surface(at) < level; d += 0.5f) at = floor[k] + outward * d;
            line.Add(new Vector3(at.x, level, at.y));
            along += (floor[k - 1] - floor[k]).magnitude;
        }
        line.Add(new Vector3(High.x, end, High.y));
        return line;
    }

    Vector2 Lip()
    {
        for (float z = 60f; z < 180f; z += 1f)
            if (Height(new Vector2(0f, z)) > 122f) return new Vector2(0f, z + 3f);
        return new Vector2(0f, 120f);
    }

    public override float Wood(Vector2 p, float height, float slope)
    {
        if (slope > 1.7f || height < 6f) return 0f;
        float stands = Shaping.Rough(p, 120f, 3, 81) + 0.85f - 0.5f * Shaping.Between(230f, 330f, height) - 0.5f * Shaping.Between(0.9f, 1.7f, slope);
        return Mathf.Clamp01(stands * 1.3f) * Shaping.Between(6f, 14f, height);
    }

    public override float Palms(Vector2 p, float height, float slope) => slope > 0.7f || p.y > 120f ? 0f : Shaping.Between(1.6f, 2.8f, height) * Shaping.Between(40f, 10f, height) * (0.35f + 0.65f * Shaping.Between(-0.2f, 0.4f, Shaping.Rough(p, 70f, 2, 83)));
}
