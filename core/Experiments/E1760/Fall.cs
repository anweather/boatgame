// A slab fallen from a spire (#1760, the second round): the hole it left, flat at the back along a crack, between two beds, its sides leaning a little. A fresh fall is cut crisp, an old one is dulled by weather.
using UnityEngine;

public readonly struct Fall
{
    public readonly float fresh, wide;
    readonly Vector2 n, side, at;
    readonly float low, high, deep, askew, lean;

    public Fall(Vector2 n, Vector2 at, float low, float high, float wide, float deep, float askew, float lean, float fresh)
    {
        (this.n, this.at, this.low, this.high, this.wide, this.deep, this.lean, this.fresh) = (n, at, low, high, wide, deep, lean, fresh);
        this.askew = Mathf.Tan(askew * Mathf.Deg2Rad);
        side = new Vector2(-n.y, n.x);
    }

    public float Off(Vector3 p, float level)
    {
        var o = new Vector2(p.x, p.z) - at;
        float along = Vector2.Dot(o, side) + askew * (level - low), into = Vector2.Dot(o, n) + deep + lean * (level - 0.5f * (low + high));
        return Mathf.Max(Mathf.Max(Mathf.Abs(along) - wide * 0.5f, Mathf.Max(low - level, level - high - 0.35f * along)), -into);
    }

    public float Cut(float f, Vector3 p, float level)
    {
        if (level < low - 2f || level > high + 0.35f * wide + 2f) return f;
        float hole = -Off(p, level);
        return hole < f - 1f ? f : fresh > 0f ? Mathf.Max(f, hole) : Shaping.Most(f, hole, 0.7f);
    }
}
