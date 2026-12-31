using UnityEngine;

// A palm between the last boat and a lamp (-last-boat; LastBoatWater), as plain sums: its trunk, thick at the foot and bent as the drawn ones are, and the heart of its crown, where the fronds lie so close that no lamp is seen through them; between their tips it is. It hides a lamp only where a player who looks along the same line would say that it stands in the way.
public readonly struct BoatPalm
{
    public const float FootThick = 0.08f, ThickPerHeight = 0.027f, TopShare = 0.5f, HeartWide = 0.6f, HeartHigh = 0.34f, HeartUnder = 0.06f, ClearOfTheLamp = 0.4f;

    public readonly Vector2 foot, leans;
    public readonly float ground, high, crown;

    public BoatPalm(Vector2 foot, Vector2 leans, float ground, float high, float crown)
    {
        this.foot = foot;
        this.leans = leans;
        this.ground = ground;
        this.high = high;
        this.crown = crown;
    }

    public float Reach => leans.magnitude + crown;

    public Vector2 TrunkAt(float up) => foot + leans * (1f - (1f - up) * (1f - up));

    public float ThickAt(float up) => (FootThick + ThickPerHeight * high) * Mathf.Lerp(1f, TopShare, up);

    public bool Hides(Vector2 lamp, float lampHigh, Vector2 eye, float eyeHigh)
    {
        var way = eye - lamp;
        float far = way.magnitude;
        if (far < 1f) return false;
        way = way / far;
        float past = Vector2.Dot(foot - lamp, way), aside = (lamp + way * past - foot).magnitude;
        if (past < -Reach || past > far + Reach || aside > Reach) return false;
        return Crown(lamp, lampHigh, way, far, eyeHigh) || Trunk(lamp, lampHigh, way, far, eyeHigh);
    }

    bool Trunk(Vector2 lamp, float lampHigh, Vector2 way, float far, float eyeHigh)
    {
        var at = foot;
        float up = 0f;
        for (int k = 0; k < 4; k++)
        {
            float past = Vector2.Dot(at - lamp, way);
            if (past < ClearOfTheLamp || past > far) return false;
            up = (Mathf.Lerp(lampHigh, eyeHigh, past / far) - ground) / high;
            if (up < 0f || up > 1f) return false;
            at = TrunkAt(up);
        }
        float on = Vector2.Dot(at - lamp, way);
        return (lamp + way * on - at).magnitude < ThickAt(up);
    }

    bool Crown(Vector2 lamp, float lampHigh, Vector2 way, float far, float eyeHigh)
    {
        var middle = foot + leans;
        float past = Vector2.Dot(middle - lamp, way);
        if (past < ClearOfTheLamp || past > far) return false;
        float aside = (lamp + way * past - middle).magnitude / (crown * HeartWide), over = (Mathf.Lerp(lampHigh, eyeHigh, past / far) - (ground + high - crown * HeartUnder)) / (crown * HeartHigh);
        return aside * aside + over * over < 1f;
    }
}
