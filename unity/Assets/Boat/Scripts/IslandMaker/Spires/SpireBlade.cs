using UnityEngine;

// One blade of a spire (brief 406): a needle of rock as a solid, for a height map cannot hold one that overhangs. It stands on upright joints, longer along them than across, narrows as Narrows says but never under Tip, or the coarsest skin would lose its end and leave stones in the air, leans a little as it rises and ends in a slanting edge; its faces are broken by its own beds and cracks. Metres from the island's middle, x east, y up from the sea, z north. Inside is above nought, about as many metres as to the nearest face. Plain sums, any thread.
public readonly struct SpireBlade
{
    public const float Buried = 0.12f, ThickAtHalf = 0.53f, FinAlong = 1.28f, FinAcross = 0.8f, Corners = 3f, Widest = 1.65f, Breaks = 0.3f, Tip = 3.1f, Slimmest = 6.3f;

    static readonly float[] Ups = { -1f, 0f, 0.07f, 0.3f, 0.6f, 0.82f, 0.94f, 1f }, Rounds = { 1.65f, 1.14f, 0.9f, 0.69f, 0.44f, 0.23f, 0.08f, 0f };

    public readonly Vector2 at, lean;
    public readonly float foot, top, round, cos, sin, slant, along, across;
    public readonly int salt;

    public SpireBlade(Vector2 at, float foot, float top, float round, float turn, Vector2 lean, float slant, int salt, float along = FinAlong, float across = FinAcross)
    {
        this.along = along;
        this.across = across;
        this.at = at;
        this.foot = foot;
        this.top = top;
        this.round = round;
        this.lean = lean;
        this.slant = slant;
        this.salt = salt;
        cos = Mathf.Cos(turn);
        sin = Mathf.Sin(turn);
    }

    public float High => top - foot;

    public float Thick => 2f * round * ThickAtHalf;

    public float Reaches => round * Widest * Mathf.Max(along, across) + lean.magnitude;

    public static float Narrows(float up)
    {
        if (up <= Ups[0]) return Rounds[0];
        for (int k = 1; k < Ups.Length; k++)
            if (up <= Ups[k]) return Mathf.Lerp(Rounds[k - 1], Rounds[k], (up - Ups[k - 1]) / (Ups[k] - Ups[k - 1]));
        return 0f;
    }

    public Vector2 AxisAt(float y)
    {
        float up = Mathf.Clamp01((y - foot) / High);
        return at + lean * (up * up);
    }

    public float Inside(Vector3 p, bool plain = false)
    {
        var axis = AxisAt(p.y);
        float x = p.x - axis.x, z = p.z - axis.y, a = (x * cos + z * sin) / along, b = (-x * sin + z * cos) / across;
        float off = Mathf.Pow(Mathf.Pow(Mathf.Abs(a), Corners) + Mathf.Pow(Mathf.Abs(b), Corners), 1f / Corners), up = (p.y - foot) / High;
        float over = p.y - top - slant * a;
        if (off > round * 2f + 30f || over > 40f) return -Mathf.Max(off - round * Widest, over) * across;
        float wide = Mathf.Max(round * Narrows(up + slant * a / High), Tip), inside = Mathf.Min((wide - off) * across, -over);
        return plain || Mathf.Abs(inside) > Breaks * round + 3f ? inside : inside + Broken(p, a, b, off) * Mathf.Clamp01((wide - Tip) / (0.3f * round) + 0.15f);
    }

    float Broken(Vector3 p, float a, float b, float off)
    {
        float big = round, soft = Mathf.Clamp01(off / (0.25f * big + 1f)), turned = off > 0.01f ? Mathf.Atan2(b, a) : 0f;
        float flutes = PeakRock.Noise(Mathf.Cos(turned) * 2.6f + salt * 0.37f, p.y / (big * 9f), Mathf.Sin(turned) * 2.6f, salt) * 0.22f * big;
        float bed = (p.y + 0.12f * a) / (big * 0.55f + 5f), step = bed - Mathf.Floor(bed), ledge = PeakRock.Noise(turned * 1.4f + 7f, Mathf.Floor(bed) * 1.7f, salt * 0.61f, salt + 1) * 0.045f * big;
        float seam = -0.03f * big * Mathf.Clamp01(1f - Mathf.Abs(step - 0.5f) * 14f) * Mathf.Clamp01(2f * PeakRock.Noise(turned * 1.1f, Mathf.Floor(bed) * 2.3f, 3f, salt + 4));
        float blocks = 1.6f * PeakRock.Noise(p.x / 13f, p.y / 34f, p.z / 13f, salt + 2) + 0.7f * PeakRock.Noise(p.x / 4.6f, p.y / 5.2f, p.z / 4.6f, salt + 3);
        return (flutes + ledge + seam + blocks * Mathf.Min(1f, big / 14f)) * soft;
    }
}
