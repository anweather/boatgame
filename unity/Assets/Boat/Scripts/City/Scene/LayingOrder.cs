using UnityEngine;

// Which piece of a great city is laid next for an eye where it is (#1818): first all of what stands within AtHand of it, for that is walked on and looked at; then, of the whole city, the ground, the quay and of every tile the one level seen from here, nearest first, a high one before a low one as far off, so that from the water the quay, the front houses and what stands over them come first; then what else is seen from here, nearest first; then the rest, nearest first. What lies behind the eye comes after what lies as near before it, for one turns round.
public static class LayingOrder
{
    public const float AtHand = 60f, BehindTimes = 1.5f, HighTimes = 6f, Stage = 1e6f;
    public const float MovedPast = 15f, TurnedPast = 0.85f;

    public static float Away(LayingPiece p, Vector3 eye) => Mathf.Max(0f, new Vector2(p.at.x - eye.x, p.at.z - eye.z).magnitude - p.half);

    public static bool SeenFirst(LayingPiece p, float away) => p.kind is LayingKind.Ground or LayingKind.Quay || p.kind is LayingKind.Block or LayingKind.Plain && away <= p.to && (away >= p.from || p.kind == LayingKind.Plain);

    public static int StageOf(LayingPiece p, float away)
    {
        if (p.kind == LayingKind.Root) return 0;
        if (away <= AtHand) return 1;
        if (SeenFirst(p, away)) return 2;
        return p.kind is LayingKind.Whole or LayingKind.Sign or LayingKind.Small && away <= p.to ? 3 : 4;
    }

    static float AtHandFirst(LayingKind k) => k switch
    {
        LayingKind.Ground or LayingKind.Quay => 0f,
        LayingKind.Solid or LayingKind.Box => 20f,
        LayingKind.Plain => 10f,
        LayingKind.Whole => 30f,
        LayingKind.Block => 60f,
        _ => 45f,
    };

    public static float Key(LayingPiece p, Vector3 eye, Vector3 forward)
    {
        float away = Away(p, eye);
        int stage = StageOf(p, away);
        if (stage == 0) return 0f;
        float order = away;
        var to = new Vector2(p.at.x - eye.x, p.at.z - eye.z);
        if (away > 0f && Vector2.Dot(to, new Vector2(forward.x, forward.z)) < 0f) order *= BehindTimes;
        if (stage == 1) order += AtHandFirst(p.kind);
        else if (stage == 2) order = p.kind is LayingKind.Quay or LayingKind.Ground && away > StandIns.CityWhole ? order * 0.5f : Mathf.Max(0f, order - HighTimes * Mathf.Max(0f, p.at.y));
        return stage * Stage + Mathf.Min(order, Stage * 0.5f);
    }

    public static bool Again(Vector3 was, Vector3 wasForward, Vector3 eye, Vector3 forward) => (was - eye).sqrMagnitude > MovedPast * MovedPast || Vector3.Dot(wasForward, forward) < TurnedPast;
}
