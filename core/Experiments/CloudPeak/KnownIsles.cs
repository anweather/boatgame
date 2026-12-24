// Eight more islands one knows from afar (brief 416), rough, each made from a seed: a solid of rock (Rock, metres, over nought inside), the sand and the sea's bed round it (Land), where it grows, its colours, its falling water, and the three places it is looked at from. Metres from the island's middle, x east, y up from the sea, z north. Drawn by KnownIslesDrawn.cs; nothing of it is in the game.
using System;
using System.Collections.Generic;
using UnityEngine;

public struct KnownEye
{
    public Vector3 at, to;
    public float fov;
}

public struct KnownFall
{
    public Vector3 lip, foot, across;
}

public abstract class KnownIsle
{
    public const float Deep = 34f;
    public static readonly string[] Names = { "crown", "rift", "steps", "leaners", "blade", "gate", "hat", "tilt" };

    protected readonly int seed;
    public readonly List<(Vector2 at, float round)> beaches = new();
    public readonly List<KnownFall> falls = new();
    public readonly List<(Vector3 at, float turn)> rafts = new();

    protected KnownIsle(int seed) => this.seed = seed;

    public static KnownIsle Of(string name, int seed) => name switch
    {
        "crown" => new CrownIsle(seed), "rift" => new RiftIsle(seed), "steps" => new StepsIsle(seed), "leaners" => new LeanersIsle(seed),
        "blade" => new BladeIsle(seed), "gate" => new GateIsle(seed), "hat" => new HatIsle(seed), "tilt" => new TiltSketch(seed),
        _ => throw new ArgumentException(name),
    };

    public abstract float Reach { get; }
    public abstract float Peak { get; }
    public abstract float Rock(Vector3 p);
    public virtual float Shelf => 90f;
    public virtual float ShelfDeep => 5f;
    public virtual float Wooded(Vector3 top) => 0.75f;
    public virtual bool Grassy(Vector3 top) => Wooded(top) > 0f;
    public virtual float Away(Vector2 p) => p.magnitude - Reach;
    public virtual float FarBearing => 140f;
    public virtual float NearBearing => FarBearing;
    public virtual float NearAway => 1000f;
    public abstract KnownEye Spot { get; }
    public virtual Color Old => new(0.36f, 0.31f, 0.24f);
    public virtual Color Dark => new(0.13f, 0.115f, 0.095f);
    public virtual Color Fresh => new(0.5f, 0.44f, 0.34f);
    public virtual Color Turf => new(0.10f, 0.15f, 0.035f);
    public virtual bool Pool(Vector2 p, out float level) { level = 0f; return false; }

    protected float U(int k) => Seeded.Plan(seed, k);
    protected float N(float x, float y, float z, int salt) => PeakRock.Noise(x + seed * 3.7f, y, z - seed * 1.9f, salt);

    protected float Rough(Vector3 p, float big, float jut)
    {
        float bed = p.y / 16f + 0.6f * N(p.x / 90f, 0f, p.z / 90f, 1), whole = Mathf.Floor(bed), f = bed - whole;
        float Of(float b) => N(p.x / 55f, b * 7.3f, p.z / 55f, 2);
        float ledge = Mathf.Lerp(Of(whole), Of(whole + 1f), Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.72f, 1f, f)));
        float joints = Mathf.Abs(N(p.x / 21f, p.y / 190f, p.z / 21f, 3));
        return big * N(p.x / 110f, p.y / 150f, p.z / 110f, 4) + 0.45f * big * N(p.x / 41f, p.y / 80f, p.z / 41f, 5) + jut * ledge - jut * 0.9f * Mathf.Clamp01(1f - joints * 5f) + 0.9f * N(p.x / 7f, p.y / 5f, p.z / 7f, 6);
    }

    public float Land(Vector2 p)
    {
        float away = Away(p), h = -ShelfDeep - Mathf.Max(0f, away - Shelf) * 0.17f + 1.2f * N(p.x / 60f, 0f, p.y / 60f, 7);
        h = Mathf.Max(h, -Deep);
        foreach (var (at, round) in beaches)
        {
            float d = (p - at).magnitude + 0.18f * round * N(p.x / 40f, 1f, p.y / 40f, 8);
            h = Mathf.Max(h, (round - d) * 0.075f);
        }
        return h;
    }

    public float Top(float x, float z, float from = float.NaN)
    {
        float y = float.IsNaN(from) ? Peak + 30f : from;
        while (y > -4f && Rock(new Vector3(x, y, z)) <= 0f) y -= 3f;
        if (y <= -4f) return -4f;
        float lo = y, hi = y + 3f;
        for (int k = 0; k < 6; k++)
        {
            float m = 0.5f * (lo + hi);
            if (Rock(new Vector3(x, m, z)) > 0f) lo = m;
            else hi = m;
        }
        return lo;
    }

    protected static Vector2 Compass(float bearing) => new(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));
    protected static float Bearing(Vector2 p) => Mathf.Repeat(Mathf.Atan2(p.x, p.y) * Mathf.Rad2Deg, 360f);
    protected static float Joined(float a, float b, float over)
    {
        float t = Mathf.Max(over - Mathf.Abs(a - b), 0f) / over;
        return Mathf.Max(a, b) + t * t * over * 0.25f;
    }
    protected static float Cut(float a, float b, float over) => -Joined(-a, -b, over);
    protected static Vector3 V(Vector2 p, float y) => new(p.x, y, p.y);
}

public sealed class CrownIsle : KnownIsle
{
    const float Round = 1000f, Half = 24f, Heart = 210f;
    readonly float gap;

    public CrownIsle(int seed) : base(seed)
    {
        gap = 128f + 24f * U(1);
        var way = Compass(gap);
        beaches.Add((way * (Heart - 25f), 75f));
        rafts.Add((V(way * (Round + 22f), 0f) + new Vector3(way.y, 0f, -way.x) * -6f, gap + 180f));
    }

    public override float Reach => Round + 260f;
    public override float Peak => 470f;
    public override float FarBearing => gap;
    public override float NearBearing => gap + 14f;
    public override KnownEye Spot => new() { at = V(Compass(gap) * (Round + 95f), 3.2f), to = V(Compass(gap) * 100f, 118f), fov = 72f };
    public override Color Old => new(0.2f, 0.17f, 0.155f);
    public override Color Dark => new(0.07f, 0.062f, 0.06f);
    public override Color Fresh => new(0.32f, 0.2f, 0.15f);
    public override float Wooded(Vector3 top) => new Vector2(top.x, top.z).magnitude > Round ? 0.8f * Mathf.Clamp01((300f - top.y) / 90f) : 0.9f * Mathf.Clamp01((160f - top.y) / 60f);

    float Rim(float bearing)
    {
        float a = bearing * Mathf.Deg2Rad, x = Mathf.Cos(a), z = Mathf.Sin(a), off = Mathf.Abs(Mathf.DeltaAngle(bearing, gap));
        float teeth = Mathf.Abs(N(x * 9f, 3f, z * 9f, 21));
        float beyond = Mathf.Exp(-(180f - off) * (180f - off) / 700f);
        return (205f + 60f * N(x * 1.7f, 2f, z * 1.7f, 20) + 190f * teeth + 40f * Mathf.Abs(N(x * 23f, 4f, z * 23f, 22)) + 95f * Mathf.Exp(-off * off / 260f)) * (1f - 0.62f * beyond);
    }

    public override float Rock(Vector3 p)
    {
        var q = new Vector2(p.x, p.z);
        float r = q.magnitude;
        if (r < 420f) return HeartRock(p, r);
        if (r > Round + 400f) return Round + 320f - r;
        float top = Rim(Bearing(q)), y = Mathf.Max(p.y, 0f), up = Mathf.Clamp01(y / top);
        float outer = Round + Mathf.Lerp(235f, 6f, Mathf.Pow(up, 0.55f)), inner = Round - 62f + 40f * up;
        var way = Compass(gap);
        float aside = Mathf.Abs(q.x * way.y - q.y * way.x), slot = Vector2.Dot(q, way) > 0f ? aside - Half - 0.3f * y : 99f;
        float d = Cut(Cut(r - inner, (outer - r) * 0.7f, 6f), (top - p.y) * 0.8f, 6f);
        return Cut(d, slot, 8f) + Rough(p, 13f, 5f) * Mathf.Clamp01((slot + 40f) / 60f + 0.25f);
    }

    float HeartRock(Vector3 p, float r)
    {
        float top = 178f - Mathf.Max(0f, r - 46f) * 1.12f - 60f * Mathf.Clamp01((40f - r) / 30f);
        return (Mathf.Max(top, -20f) - p.y) * 0.6f + Rough(p, 9f, 2.5f);
    }
}

public sealed class RiftIsle : KnownIsle
{
    const float Long = 820f, Wide = 560f, High = 400f, Half = 26f;

    public RiftIsle(int seed) : base(seed)
    {
        beaches.Add((new Vector2(Bend(-Wide - 40f) - 200f, -Wide - 20f), 110f));
        rafts.Add((new Vector3(Bend(-190f) + 6f, 0f, -190f), 8f));
        for (int k = 0; k < 2; k++)
        {
            float z = -40f + 330f * k, side = k == 0 ? -1f : 1f, x = Bend(z) + side * Half;
            falls.Add(new KnownFall { lip = new Vector3(x + side * 34f, 330f, z), foot = new Vector3(x - side * 2f, 0f, z), across = new Vector3(0f, 0f, 5f) });
        }
    }

    float Bend(float z) => 20f * Mathf.Sin(z / 210f + 5f * U(1)) - 20f * Mathf.Sin(-Wide / 210f + 5f * U(1));

    public override float Reach => Long;
    public override float Peak => 480f;
    public override float Away(Vector2 p) => (new Vector2(p.x / Long, p.y / Wide).magnitude - 1f) * Wide;
    public override float FarBearing => 180f;
    public override float NearBearing => 171f;
    public override KnownEye Spot => new() { at = new Vector3(Bend(-250f), 3.2f, -250f), to = new Vector3(Bend(-20f), 95f, -20f), fov = 78f };
    public override Color Old => new(0.43f, 0.22f, 0.13f);
    public override Color Dark => new(0.17f, 0.085f, 0.06f);
    public override Color Fresh => new(0.56f, 0.34f, 0.2f);

    public override float Rock(Vector3 p)
    {
        var e = new Vector2(p.x / Long, p.z / Wide);
        float b = Mathf.Atan2(e.y, e.x), edge = 1f + 0.1f * N(Mathf.Cos(b) * 2f, 1f, Mathf.Sin(b) * 2f, 31) + 0.05f * N(Mathf.Cos(b) * 6f, 1f, Mathf.Sin(b) * 6f, 32);
        float side = (edge - e.magnitude) * Wide - 0.1f * p.y, top = High + 26f * N(p.x / 260f, 0f, p.z / 260f, 33) + 0.05f * p.x - p.y;
        float slot = Mathf.Abs(p.x - Bend(p.z)) - Half - 0.11f * p.y;
        return Cut(Cut(side, top, 10f), slot, 5f) + Rough(p, 9f, 5f) * Mathf.Clamp01(0.4f + slot / 60f);
    }
}

public sealed class StepsIsle : KnownIsle
{
    const float Round = 620f, Crest = 130f, High = 215f, Tread = 70f, Facing = 172f, Arms = 44f;
    const int Many = 7;

    public StepsIsle(int seed) : base(seed)
    {
        beaches.Add((Compass(255f) * 575f, 105f));
        rafts.Add((V(Compass(Facing) * (Round + 80f), 0f), 330f));
        for (int k = 1; k <= Many; k++)
        {
            float b = Facing - Arms;
            for (int s = 0; b < Facing + Arms; s++)
            {
                float wide = 3f + 9f * U(700 + 97 * k + s), turn = wide / (Mathf.Lerp(Round, Crest, (k - 1f) / Many)) * Mathf.Rad2Deg;
                b += turn * (1.2f + 2.2f * U(1700 + 97 * k + s));
                var way = Compass(b);
                float r = Lip(way, k);
                b += turn;
                var at = way * (r + 1.2f);
                if (Hill(at) > Level(k) - 2f) continue;
                falls.Add(new KnownFall { lip = V(at, Level(k) + 1f), foot = V(at + way * 3f, k == 1 ? 0f : Level(k - 1)), across = new Vector3(way.y, 0f, -way.x) * wide });
            }
        }
        var head = Compass(Facing);
        float back = Crest;
        while (back > 0f && Hill(head * back) < Level(Many) + 95f) back -= 1f;
        falls.Add(new KnownFall { lip = V(head * (back + 2f), Level(Many) + 97f), foot = V(head * (back + 26f), Level(Many)), across = new Vector3(head.y, 0f, -head.x) * 9f });
    }

    float Lip(Vector2 way, int k)
    {
        float r = Round + 160f;
        while (r > 0f && Step(way * r) < k) r -= 1f;
        return r;
    }

    float Level(int k) => k <= 0 ? -6f : High * (k - 0.6f) / Many + (k > 1 && k < Many ? 13f * (U(60 + k) - 0.5f) : 0f);

    float Step(Vector2 p)
    {
        float r = p.magnitude + 78f * N(p.x / 170f, 0f, p.y / 170f, 41) + 62f * Mathf.Abs(N(p.x / 74f, 0f, p.y / 74f, 42)) + 12f * Mathf.Abs(N(p.x / 21f, 0f, p.y / 21f, 43));
        return (Round - r) / (Round - Crest) * Many + 1f;
    }

    public override float Reach => Round + 30f;
    public override float Peak => 440f;
    public override float FarBearing => Facing - 3f;
    public override float NearBearing => Facing - 12f;
    public override KnownEye Spot
    {
        get
        {
            var way = Compass(Facing + 5f);
            float r = Lip(way, Many - 1);
            return new() { at = V(way * (r - 1.5f), Level(Many - 1) + 4f), to = V(Compass(Facing - 6f) * (r + 330f), 25f), fov = 82f };
        }
    }
    public override Color Old => new(0.58f, 0.37f, 0.17f);
    public override Color Dark => new(0.26f, 0.14f, 0.07f);
    public override Color Fresh => new(0.72f, 0.54f, 0.31f);
    public override float Wooded(Vector3 top) => Hill(new Vector2(top.x, top.z)) > top.y - 5f ? 0.95f : 0f;

    float Hill(Vector2 p)
    {
        float r = p.magnitude, off = Mathf.Abs(Mathf.DeltaAngle(Bearing(p), Facing)) + 9f * N(p.x / 140f, 2f, p.y / 140f, 48);
        float bowl = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Arms + 12f, Arms - 6f, off)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(55f, 125f, r));
        return 385f * (1f - Mathf.Pow(Mathf.Min(r / (Round + 25f), 1.2f), 1.7f)) * (1f + 0.22f * N(p.x / 190f, 0f, p.y / 190f, 45)) + 26f * N(p.x / 60f, 0f, p.y / 60f, 46) - 8f - 420f * bowl;
    }

    public override bool Pool(Vector2 p, out float level)
    {
        float q = Step(p);
        int k = Mathf.FloorToInt(q);
        level = Level(k) + 0.55f;
        return k >= 1 && k <= Many && q - k > 0.02f && Mathf.Abs(Mathf.DeltaAngle(Bearing(p), Facing)) < Arms + 22f && Hill(p) < level + 2f;
    }

    public override float Rock(Vector3 p)
    {
        var flat = new Vector2(p.x, p.z);
        float q = Step(flat), hill = Hill(flat) - p.y, d = -60f;
        int whole = Mathf.FloorToInt(q);
        if (Mathf.Abs(Mathf.DeltaAngle(Bearing(flat), Facing)) < Arms + 24f)
            for (int k = whole - 1; k <= Mathf.Min(whole + 2, Many); k++)
            {
                float f = q - k, rim = 1.1f - 2.1f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.03f, 0.12f, f));
                d = Mathf.Max(d, Mathf.Min(Level(k) + rim - p.y, f * Tread * 0.6f));
            }
        return Joined(d + 0.4f * N(p.x / 5f, p.y / 9f, p.z / 5f, 47) + 1.6f * N(p.x / 13f, p.y / 60f, p.z / 13f, 49) * Mathf.Clamp01(Mathf.Abs(d) < 3f ? 0.3f : 1f), hill * 0.75f + Rough(p, 4f, 3f), 3f);
    }
}

public sealed class LeanersIsle : KnownIsle
{
    readonly struct Stone
    {
        public readonly Vector2 at, lean;
        public readonly float high, round;
        public Stone(Vector2 at, Vector2 lean, float high, float round) => (this.at, this.lean, this.high, this.round) = (at, lean, high, round);
    }

    readonly List<Stone> stones = new();

    public LeanersIsle(int seed) : base(seed)
    {
        var way = Compass(62f + 20f * U(1));
        for (int k = 0; k < 900 && stones.Count < 96; k++)
        {
            float r = 640f * Mathf.Sqrt(U(10 + 6 * k)), b = 360f * U(11 + 6 * k), in1 = 1f - r / 640f;
            var at = new Vector2(1.35f * r * Compass(b).x, 0.75f * r * Compass(b).y);
            float high = Mathf.Lerp(45f, 120f, U(12 + 6 * k)) + 170f * in1 * U(13 + 6 * k), round = 4f + high * Mathf.Lerp(0.085f, 0.135f, U(14 + 6 * k));
            bool free = Mathf.Abs(at.x * 0.35f + at.y + 60f) > round + 26f;
            foreach (var o in stones) free &= (o.at - at).magnitude > (o.round + round) * 1.2f + 15f;
            if (free) stones.Add(new Stone(at, (way + 0.35f * Compass(360f * U(15 + 6 * k))) * Mathf.Lerp(0.42f, 0.62f, U(16 + 6 * k)), high, round));
        }
        beaches.Add((new Vector2(-190f, 190f), 70f));
        rafts.Add((new Vector3(150f, 0f, -112f), 290f));
    }

    public override float Reach => 880f;
    public override float Peak => 300f;
    public override float Shelf => 260f;
    public override float ShelfDeep => 2.6f;
    public override float FarBearing => 158f;
    public override float NearBearing => 165f;
    public override float NearAway => 700f;
    public override float Away(Vector2 p) => new Vector2(p.x, p.y * 1.7f).magnitude - Reach;
    public override KnownEye Spot => new() { at = new Vector3(215f, 3.2f, -135f), to = new Vector3(20f, 42f, -67f), fov = 78f };
    public override Color Old => new(0.45f, 0.43f, 0.38f);
    public override Color Dark => new(0.17f, 0.17f, 0.16f);
    public override Color Fresh => new(0.62f, 0.57f, 0.47f);

    public override float Rock(Vector3 p)
    {
        float most = -40f, y = Mathf.Max(p.y, 0f);
        foreach (var s in stones)
        {
            float dx = p.x - s.at.x - s.lean.x * p.y, dz = p.z - s.at.y - s.lean.y * p.y;
            if (Mathf.Abs(dx) > s.round * 1.3f + 60f || Mathf.Abs(dz) > s.round * 1.3f + 60f) continue;
            float up = y / s.high, shape = s.round * (0.62f + 0.4f * Mathf.Clamp01(y / 14f) + 0.16f * Mathf.Sin(up * 3f));
            float round = up > 0.88f ? shape * Mathf.Sqrt(Mathf.Max(0.02f, 1f - Mathf.Pow((up - 0.88f) / 0.15f, 2f))) : shape;
            most = Mathf.Max(most, Mathf.Min(round - Mathf.Sqrt(dx * dx + dz * dz), (s.high - p.y) * 0.8f));
        }
        return most < -25f ? most : most + Rough(p, 3.5f, 2.6f);
    }
}

public sealed class BladeIsle : KnownIsle
{
    const float Long = 620f, Thick = 15f;
    static readonly Vector3 Eye = new(-90f, 96f, 0f);

    public BladeIsle(int seed) : base(seed)
    {
        beaches.Add((new Vector2(-470f, -60f), 70f));
        rafts.Add((new Vector3(-30f, 0f, -150f), 80f));
    }

    public override float Reach => Long;
    public override float Peak => 520f;
    public override float Away(Vector2 p) => new Vector2(Mathf.Max(0f, Mathf.Abs(p.x) - Long), Mathf.Max(0f, Mathf.Abs(p.y) - 60f)).magnitude;
    public override float FarBearing => 176f;
    public override float NearBearing => 101f;
    public override KnownEye Spot => new() { at = new Vector3(20f, 3.2f, -235f), to = new Vector3(-70f, 160f, 0f), fov = 78f };
    public override Color Old => new(0.24f, 0.24f, 0.25f);
    public override Color Dark => new(0.085f, 0.085f, 0.095f);
    public override Color Fresh => new(0.4f, 0.37f, 0.33f);
    public override float Wooded(Vector3 top) => 0.12f;

    float Crest(float x)
    {
        float u = Mathf.Clamp(x / Long, -1f, 1f), whole = Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(u + 0.2f * (1f - u * u)), 2.1f)), 0.75f);
        return 445f * whole * (1f + 0.13f * N(x / 120f, 0f, 0f, 51)) + 48f * whole * Mathf.Abs(N(x / 34f, 0f, 0f, 52)) - 8f;
    }

    public override float Rock(Vector3 p)
    {
        float bend = 34f * Mathf.Sin(p.x / 260f + 6f * U(2)), z = p.z - bend + 34f * Mathf.Sin(Eye.x / 260f + 6f * U(2)), top = Crest(p.x), up = Mathf.Clamp01(p.y / Mathf.Max(top, 1f));
        float half = Thick * (1.35f - 0.95f * up) + 26f * Mathf.Pow(Mathf.Clamp01(1f - p.y / 60f), 2f), wall = half - Mathf.Abs(z);
        float hole = new Vector2((p.x - Eye.x - 0.25f * (p.y - Eye.y)) / 36f, (p.y - Eye.y) / 72f).magnitude - 1f;
        float d = Cut(Mathf.Min(wall, Long - Mathf.Abs(p.x)), (top - p.y) * 0.7f, 6f);
        float rock = d + Rough(p, 6f, 3.2f) * Mathf.Clamp01(0.35f + half / 40f);
        return hole < 3f ? Mathf.Min(rock, hole * 36f + 2.5f * N(p.x / 12f, p.y / 12f, 0f, 53)) : rock;
    }
}

public sealed class GateIsle : KnownIsle
{
    const float Outer = 520f, Inner = 235f, High = 335f, Under = 238f;

    public GateIsle(int seed) : base(seed)
    {
        beaches.Add((new Vector2(-400f, -190f), 95f));
        beaches.Add((new Vector2(420f, 150f), 80f));
        rafts.Add((new Vector3(22f, 0f, -178f), 340f));
    }

    public override float Reach => Outer + 60f;
    public override float Peak => 400f;
    public override float FarBearing => 186f;
    public override float NearBearing => 158f;
    public override KnownEye Spot => new() { at = new Vector3(60f, 3.2f, -260f), to = new Vector3(-10f, 128f, 0f), fov = 84f };
    public override Color Old => new(0.47f, 0.37f, 0.23f);
    public override Color Dark => new(0.17f, 0.125f, 0.085f);
    public override Color Fresh => new(0.6f, 0.49f, 0.32f);

    public override float Rock(Vector3 p)
    {
        float y = Mathf.Max(p.y, 0f), lean = p.x + 0.3f * y, bumps = 1f + 0.06f * p.x / Outer + 0.13f * N(p.x / 150f, 0f, 3f, 61);
        float outer = (1f - new Vector2(lean / Outer, y / (High * bumps)).magnitude) * High * 0.9f, inner = (new Vector2((p.x + 0.16f * y) / Inner, y / Under).magnitude - 1f) * Inner * 0.95f;
        float foot = Mathf.Clamp01(1f - y / 260f), half = 40f + 130f * foot * foot * Mathf.Clamp01((Mathf.Abs(p.x) - Inner * 0.8f) / 160f), wall = half - Mathf.Abs(p.z - 24f * Mathf.Sin(p.x / 190f));
        return Cut(Cut(outer, wall, 14f), inner, 8f) + Rough(p, 9f, 4.5f);
    }
}

public sealed class HatIsle : KnownIsle
{
    const float Stem = 105f, Brim = 400f, BrimLow = 78f, High = 215f;

    public HatIsle(int seed) : base(seed)
    {
        beaches.Add((Compass(205f) * 118f, 48f));
        rafts.Add((new Vector3(-24f, 0f, -205f), 200f));
        for (int k = 0; k < 5; k++)
        {
            float b = 100f + 32f * k + 24f * U(30 + k);
            var way = Compass(b);
            float r = Brim * 1.3f;
            while (r > Stem && Rock(V(way * r, BrimLow + 13f)) < 0f) r -= 0.5f;
            falls.Add(new KnownFall { lip = V(way * (r - 0.4f), BrimLow + 13f), foot = V(way * (r + 4f), 0f), across = new Vector3(way.y, 0f, -way.x) * (5f + 9f * U(40 + k)) });
        }
    }

    float Edge(float bearing)
    {
        var way = Compass(bearing);
        return 1f + 0.12f * N(way.x * 1.8f, 0f, way.y * 1.8f, 71) + 0.05f * N(way.x * 5f, 0f, way.y * 5f, 72);
    }

    public override float Reach => Brim + 40f;
    public override float Peak => 270f;
    public override float FarBearing => 150f;
    public override float Away(Vector2 p) => p.magnitude - 230f;
    public override float ShelfDeep => 4f;
    public override float Wooded(Vector3 top) => top.y > BrimLow ? 0.9f : 0f;
    public override KnownEye Spot => new() { at = new Vector3(-70f, 3.2f, -165f), to = new Vector3(150f, 36f, -330f), fov = 88f };
    public override Color Old => new(0.5f, 0.47f, 0.4f);
    public override Color Dark => new(0.19f, 0.175f, 0.15f);
    public override Color Fresh => new(0.66f, 0.6f, 0.49f);

    public override float Rock(Vector3 p)
    {
        var q = new Vector2(p.x, p.z);
        float r = q.magnitude, brim = Brim * Edge(Bearing(q)), u = r / brim;
        float under = BrimLow - 52f * Mathf.Exp(-Mathf.Max(0f, r - Stem) / 46f) + 7f * N(p.x / 60f, 0f, p.z / 60f, 73), top = BrimLow + 22f + (High - BrimLow - 22f) * Mathf.Sqrt(Mathf.Max(0f, 1f - u * u)) + 16f * N(p.x / 90f, 0f, p.z / 90f, 74);
        float cap = Cut(Cut(p.y - under, top - p.y, 10f), brim - r, 16f), stem = Stem * (0.86f + 0.14f * Mathf.Clamp01(p.y / 12f)) + 0.25f * Mathf.Max(0f, p.y - 20f) - r;
        return Joined(cap, Mathf.Min(stem, BrimLow + 30f - p.y), 26f) + Rough(p, 6f, 3.6f);
    }
}

public sealed class TiltSketch : KnownIsle
{
    const float South = -900f, North = 620f, Wide = 470f, High = 560f;

    public TiltSketch(int seed) : base(seed)
    {
        beaches.Add((new Vector2(30f, South - 5f), 130f));
        rafts.Add((new Vector3(Mathf.Lerp(Spot.at.x, Spot.to.x, 0.45f), 0f, Mathf.Lerp(Spot.at.z, Spot.to.z, 0.5f)), 60f));
    }

    public override float Reach => 900f;
    public override float Peak => 640f;
    public override float FarBearing => 88f;
    public override float NearBearing => 146f;
    public override bool Grassy(Vector3 top) => true;
    public override float Away(Vector2 p) => new Vector2(Mathf.Max(0f, Mathf.Abs(p.x) - Wide), Mathf.Max(0f, Mathf.Abs(p.y + 140f) - 760f)).magnitude;
    public override KnownEye Spot
    {
        get
        {
            var prow = new Vector2(0f, -1e6f);
            for (float x = -330f; x <= 330f; x += 15f)
            {
                float z = North + 120f;
                while (Top(x, z) < High * 0.86f) z -= 1f;
                if (z > prow.y) prow = new Vector2(x, z);
            }
            float back = prow.x > 0f ? -1f : 1f;
            return new() { at = new Vector3(prow.x, Top(prow.x, prow.y - 3f) + 3f, prow.y + 1.5f), to = new Vector3(prow.x + back * 330f, 60f, prow.y + 250f), fov = 88f };
        }
    }
    public override Color Old => new(0.27f, 0.25f, 0.23f);
    public override Color Dark => new(0.1f, 0.09f, 0.085f);
    public override Color Fresh => new(0.42f, 0.36f, 0.29f);
    public override Color Turf => new(0.17f, 0.24f, 0.05f);
    public override float Wooded(Vector3 top) => 0.5f * Mathf.Clamp01((190f - top.y) / 120f) * Mathf.Clamp01(0.3f + 2f * N(top.x / 120f, 0f, top.z / 120f, 83));

    public override float Rock(Vector3 p)
    {
        float along = (p.z - South) / (North - South), top = High * Mathf.Pow(Mathf.Clamp01(along), 1.12f) + 11f * N(p.x / 210f, 0f, p.z / 210f, 81) * Mathf.Clamp01(along * 4f) + 0.03f * p.x - 2f + Mathf.Min(0f, along) * 200f;
        float wide = Wide * (0.72f + 0.28f * Mathf.Clamp01(along * 1.6f)) + 55f * N(p.z / 230f, p.x > 0f ? 1f : 5f, 0f, 82), side = wide - Mathf.Abs(p.x) - 0.12f * p.y;
        float north = North + 0.1f * p.y + 40f * N(p.x / 160f, 3f, 0f, 84) - p.z, d = Cut(Mathf.Min(side, north), 900f, 1f);
        return Cut(d + Rough(p, 14f, 6f), (top - p.y) * 0.93f + 0.6f * N(p.x / 18f, 0f, p.z / 18f, 85), 5f);
    }
}
