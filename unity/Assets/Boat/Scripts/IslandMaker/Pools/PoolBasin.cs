using UnityEngine;

// One basin of an island of pools (brief 419): a lobe whose lower side bulges out of the slope and whose upper side lies buried in it, so that a half moon is seen; its edge scalloped, a thin rim round it a hand's breadth over the water, its floor deepening inward, its wall falling away under the rim in folds, and at two places (its aprons, a small one's at one) lying back so that a body climbs it with hands and feet. At a place on the map: how far inside its edge (Inside), how high its stone stands there (High). Its water stands at level; under DryUnder no water comes any more.
public sealed class PoolBasin
{
    public const float DryUnder = 0.2f, RimHigh = 0.07f, RimWide = 0.32f, FloorFalls = 0.85f, ApronWide = 2.4f, ApronSteep = 1.02f, SteepLeast = 2.3f, SteepMost = 9f, WallReach = 11f;

    public readonly Vector2 at;
    public readonly float level, round, facing, wet, old, deep, reaches, apron, other, broad;
    public readonly int salt;
    public readonly bool hangs;
    readonly PoolIsle isle;
    readonly float cos, sin, lobes, lobed, phase;

    public bool Wet => wet >= DryUnder;
    public float Rim => level + RimHigh;

    public PoolBasin(PoolIsle isle, Vector2 at, float level, float round, float facing, float wet, float old, int salt, bool hangs = false)
    {
        this.hangs = hangs;
        (this.isle, this.at, this.level, this.round, this.facing, this.wet, this.old, this.salt) = (isle, at, level, round, facing, wet, old, salt);
        float V(int k) => Seeded.Plan(isle.seed, 42000 + salt * 7 + k);
        broad = Mathf.Lerp(1.02f, 1.5f, V(1));
        deep = Mathf.Lerp(0.3f, 0.5f, V(2)) + Mathf.Min(0.07f * round, 1.25f) * Mathf.Lerp(0.6f, 1.2f, V(3));
        lobes = Mathf.Round(Mathf.Lerp(3f, 5f, V(4)) + round * 0.22f);
        lobed = Mathf.Lerp(0.03f, 0.13f, V(5));
        phase = V(6) * Mathf.PI;
        apron = -0.15f - 0.8f * V(7);
        other = 0.15f + 0.8f * V(8);
        reaches = round * broad * 1.25f + WallReach;
        (cos, sin) = (Mathf.Cos(facing), Mathf.Sin(facing));
    }

    public Vector2 Way(float turned) => new(Mathf.Sin(facing + turned), Mathf.Cos(facing + turned));

    public float Edge(float turned)
    {
        float c = Mathf.Cos(turned), s = Mathf.Sin(turned) / broad;
        float oval = 1f / Mathf.Sqrt(c * c + s * s), scallop = Mathf.Abs(Mathf.Sin(turned * lobes * 0.5f + phase));
        float bends = 0.13f * isle.Noise(at.x + Mathf.Sin(turned) * 1.3f, salt, at.y + Mathf.Cos(turned) * 1.3f, 530) + 0.05f * isle.Noise(at.x + Mathf.Sin(turned) * 4.1f, salt, at.y + Mathf.Cos(turned) * 4.1f, 531);
        return round * oval * (1f + bends + lobed * (scallop - 0.6f));
    }

    public float Turned(Vector2 off) => Mathf.Atan2(off.x * cos - off.y * sin, off.x * sin + off.y * cos);

    public float Inside(Vector2 p)
    {
        var off = p - at;
        float far = off.magnitude;
        if (far > reaches - WallReach) return reaches - WallReach - far - 0.01f;
        return Edge(Turned(off)) - far;
    }

    float FromAnApron(float turned) => Mathf.Min(Mathf.Abs(Mathf.DeltaAngle(turned * Mathf.Rad2Deg, apron * Mathf.Rad2Deg)), round < 3.4f ? 360f : Mathf.Abs(Mathf.DeltaAngle(turned * Mathf.Rad2Deg, other * Mathf.Rad2Deg))) * Mathf.Deg2Rad * round;

    public bool OnAnApron(float turned, float room) => FromAnApron(turned) < room;

    public float Steep(float turned)
    {
        float laid = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f * ApronWide, 1.15f * ApronWide, FromAnApron(turned)));
        float wall = Mathf.Lerp(SteepLeast, SteepMost, 0.5f + 0.5f * isle.Noise(at.x + Mathf.Sin(turned) * 2.2f, salt + 0.5f, at.y + Mathf.Cos(turned) * 2.2f, 532));
        return 1f / Mathf.Lerp(1f / ApronSteep, 1f / wall, laid);
    }

    public float Floor(float inside) => level - Mathf.Min(deep, FloorFalls * Mathf.Max(inside - RimWide, 0f)) + RimHigh * Mathf.Clamp01(1f - (inside - RimWide * 0.5f) / (RimWide * 0.5f));

    public float AtMost(Vector2 p) => Rim - Mathf.Max(0f, (p - at).magnitude - reaches + WallReach) * ApronSteep;

    public float High(Vector2 p)
    {
        var off = p - at;
        float far = off.magnitude;
        if (far > reaches) return float.MinValue;
        float turned = Turned(off), inside = Edge(turned) - far;
        return inside >= 0f ? Floor(inside) : Rim + inside * Steep(turned);
    }
}
