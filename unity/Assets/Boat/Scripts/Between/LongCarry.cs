// A long thing in the hands of two, or dragged by one, as plain sums (-between-two): its ends go where the two pairs of hands are, its length stays what it is, and what is over or short is walked off by the feet, each machine moving its own player by half. Alone one drags it, the far end trailing on the ground.
using UnityEngine;

public static class LongCarry
{
    public const float Give = 0.12f, Draws = 3f, DrawsMost = 1.6f, ApartMost = 1.5f;

    static Vector3 Way(Vector3 from, Vector3 to, Vector3 or) => (to - from).sqrMagnitude > 1e-6f ? (to - from).normalized : or;

    public static (Vector3 a, Vector3 b) Between(Vector3 handsA, Vector3 handsB, float length)
    {
        var half = Way(handsA, handsB, Vector3.forward) * (length * 0.5f);
        var middle = (handsA + handsB) * 0.5f;
        return (middle - half, middle + half);
    }

    public static Vector3 Trails(Vector3 hands, Vector3 farWas, float length, float floor)
    {
        var low = new Vector3(farWas.x, floor, farWas.z);
        var flat = new Vector3(low.x - hands.x, 0f, low.z - hands.z);
        float down = hands.y - floor, out_ = Mathf.Sqrt(Mathf.Max(0.01f, length * length - down * down));
        flat = Way(Vector3.zero, flat, Vector3.back) * out_;
        return new Vector3(hands.x + flat.x, floor, hands.z + flat.z);
    }

    public static bool TooFar(Vector3 handsA, Vector3 handsB, float length) => (handsA - handsB).magnitude > length + ApartMost;

    public static Vector3 Walks(Vector3 step, Vector3 mine, Vector3 other, float length, float dt)
    {
        var way = other - (mine + step);
        float rise = way.y;
        way.y = 0f;
        float apart = way.magnitude, most = Mathf.Sqrt(Mathf.Max(0.01f, length * length - rise * rise)), over = apart - most;
        if (Mathf.Abs(over) <= Give || apart < 1e-3f) return step;
        over -= Mathf.Sign(over) * Give;
        return step + way / apart * Mathf.Clamp(over * Draws * dt, -DrawsMost * dt, DrawsMost * dt);
    }

    public static (float along, Vector3 off) Nearest(Vector3 a, Vector3 b, Vector3 foot)
    {
        var way = new Vector3(b.x - a.x, 0f, b.z - a.z);
        var to = new Vector3(foot.x - a.x, 0f, foot.z - a.z);
        float t = Mathf.Clamp01(Vector3.Dot(to, way) / Mathf.Max(1e-6f, way.sqrMagnitude));
        return (t, way * t - to);
    }
}
