using UnityEngine;

// A held pole's swing meeting a player's body (D24, B299): the body a rod from the feet to the crown, the blow the pole's (HeldPole.Blow) at the swing's speed, a push always (the tip's rebound shared with a body of a player's weight), and a knock only when the host lets players hurt players (PlayerHarm).
public static class PlayerBlows
{
    public const float BodyRound = 0.28f, AboveEyes = 0.15f, BodyMass = 80f, StaggerFor = 0.3f;

    public static bool Meets(Vector3 from, Vector3 to, Vector3 feet, Vector3 eyes, out Vector3 at)
    {
        var (onSwing, onBody) = Closest(from, to, feet, eyes + Vector3.up * AboveEyes);
        at = onSwing;
        return (onSwing - onBody).sqrMagnitude <= BodyRound * BodyRound;
    }

    public static float Blow(HeldPole pole, Vector3 swing, Vector3 way) => way.sqrMagnitude < 1e-10f ? 0f : pole.Blow(Vector3.Dot(swing, way.normalized));

    public static Vector3 Stagger(HeldPole pole, Vector3 swing, Vector3 way)
    {
        way.y = 0f;
        if (way.sqrMagnitude < 1e-10f) return Vector3.zero;
        way.Normalize();
        float closing = Vector3.Dot(swing, way);
        if (closing <= 0f) return Vector3.zero;
        return way * ((1f + HeldPole.Rebound) * closing * pole.AtTheTip / (pole.AtTheTip + BodyMass));
    }

    public static bool Knocks(float blow, int by, int struck, bool playersHurtPlayers) => PlayerHarm.Hurts(by, struck, playersHurtPlayers) && blow >= HeldPole.KnocksFrom;

    public static Vector3 Eased(Vector3 stagger, float dt)
    {
        var left = stagger * Mathf.Exp(-dt / StaggerFor);
        return left.sqrMagnitude < 1e-6f ? Vector3.zero : left;
    }

    static (Vector3, Vector3) Closest(Vector3 a0, Vector3 a1, Vector3 b0, Vector3 b1)
    {
        var u = a1 - a0;
        var v = b1 - b0;
        var w = a0 - b0;
        float a = Vector3.Dot(u, u), b = Vector3.Dot(u, v), c = Vector3.Dot(v, v), d = Vector3.Dot(u, w), e = Vector3.Dot(v, w);
        float under = a * c - b * b;
        float s = under > 1e-8f ? Mathf.Clamp01((b * e - c * d) / under) : 0f;
        float t = c > 1e-8f ? Mathf.Clamp01((b * s + e) / c) : 0f;
        s = a > 1e-8f ? Mathf.Clamp01((b * t - d) / a) : 0f;
        return (a0 + u * s, b0 + v * t);
    }
}
