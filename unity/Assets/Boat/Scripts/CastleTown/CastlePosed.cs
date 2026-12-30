using UnityEngine;

// Where what moves in the castle town stands at a moment (#1824): a mill's sails by the clock, an arrow by how far its archer is, a bridge by how far it is down and with it its chains, shorter as it rises, and the windlass's bars. Told as the place, the turn and the size of a shape laid about its own middle, so the game sets a transform and nothing is worked out twice.
public readonly struct CastlePosed
{
    public const float Swift = 46f, Looses = 0.607f, Falls = 0.97f, Bows = 0.012f, CrankTurns = 1200f;

    public readonly Vector3 at;
    public readonly Quaternion turn;
    public readonly float size;

    public CastlePosed(Vector3 at, Quaternion turn, float size = 1f) => (this.at, this.turn, this.size) = (at, turn, size);

    public static CastlePosed Turns(CastleTurning t, float seconds) => new(t.at, Quaternion.AngleAxis(Mathf.Repeat(seconds * t.pace, 360f), t.axis));

    public static CastlePosed? Flies(CastleTurning t, float share)
    {
        float far = t.travel.magnitude, gone = (share - Looses) * t.every / (far / Swift), s = Mathf.Min(1f, gone);
        if (gone < 0f || share > Falls) return null;
        return new CastlePosed(t.at + t.travel * s + Vector3.up * (4f * s * (1f - s) * far * Bows), Quaternion.identity);
    }

    static Quaternion Swing(CastleTurning t, float down) => Quaternion.AngleAxis(-t.swing * (1f - down), t.axis);

    public static CastlePosed Leaf(CastleTurning t, float down) => new(t.at, Swing(t, down));

    public static CastlePosed Crank(CastleTurning t, float down) => new(t.at, Quaternion.AngleAxis((1f - down) * CrankTurns, t.axis));

    public static CastlePosed Chain(CastleTurning t, CastleTurning leaf, float down)
    {
        Vector3 was = t.other - t.at, now = leaf.at + Swing(t, down) * (t.other - leaf.at) - t.at;
        return new CastlePosed(t.at, Quaternion.FromToRotation(was, now), now.magnitude / was.magnitude);
    }
}
