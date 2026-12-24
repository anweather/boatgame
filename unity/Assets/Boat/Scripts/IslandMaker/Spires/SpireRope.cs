using UnityEngine;

// The rope left hanging between two needles of a middle island of spires (brief 427), found and not drawn by hand: from the face of a needle one can walk to, across the open air to the broken top of a lower blade of another, where the nest with the strange spar lies. Of all the pairs it is the one nearest the saddle whose rope hangs free of rock and high over the ground. Metres from the island's middle.
public sealed class SpireRope
{
    public const float Shortest = 16f, Longest = 95f, LeastOver = 14f, MostOver = 120f, Sags = 0.11f, Higher = 5f, FreeFrom = 2.5f, NearTheWay = 20f;
    const int Along = 24;

    public Vector3 near, far;

    public Vector2 Flat => new(far.x - near.x, far.z - near.z);

    public Vector3 At(float t) => Vector3.Lerp(near, far, t) + Vector3.down * (4f * t * (1f - t) * Sags * (far - near).magnitude);

    public static SpireRope Of(SpireIsle isle, Vector2 saddle)
    {
        SpireRope best = null;
        float least = float.MaxValue;
        foreach (var a in isle.spires)
            foreach (var b in isle.spires)
            {
                if (a == b || a.stand == SpireStand.Sea || b.stand == SpireStand.Sea || (a.at - b.at).magnitude > Longest + a.round + b.round) continue;
                if (Nearest(isle, a, b, saddle, ref least) is { } rope) best = rope;
            }
        return best;
    }

    static SpireRope Nearest(SpireIsle isle, SpireIsle.Spire a, SpireIsle.Spire b, Vector2 saddle, ref float least)
    {
        SpireRope best = null;
        foreach (var end in b.blades)
        {
            if (Between(isle, a.blades[0], end) is not { } rope) continue;
            float worth = (a.at - saddle).magnitude + 1.5f * Mathf.Abs(rope.Flat.magnitude - 38f) + 2f * (rope.near.y - isle.Land(new Vector2(rope.near.x, rope.near.z)));
            if (worth < least) (least, best) = (worth, rope);
        }
        return best;
    }

    static SpireRope Between(SpireIsle isle, SpireBlade a, SpireBlade b)
    {
        var far = new Vector3(b.heart.x, b.summit, b.heart.y);
        float over = far.y - isle.Land(b.heart), high = far.y + Higher;
        if (over < LeastOver || over > MostOver || a.summit < high + 12f) return null;
        var way = (b.heart - a.heart).normalized;
        var face = a.heart + way * a.RoundAt(high, way);
        var rope = new SpireRope { near = new Vector3(face.x, high, face.y), far = far };
        float length = rope.Flat.magnitude;
        if (length < Shortest || length > Longest || Vector2.Dot(rope.Flat, way) <= 0f || high - isle.Land(face) > MostOver) return null;
        if ((SpireWay.Beside(isle, face, new Vector2(far.x, far.z), SpireWay.Half(isle) + SpireWay.OffTheRock) - face).magnitude > NearTheWay) return null;
        for (int k = 1; k < Along; k++)
        {
            float t = k / (float)Along;
            var p = rope.At(t);
            if (p.y < isle.Land(new Vector2(p.x, p.z)) + LeastOver * 0.6f) return null;
            if (t * length > FreeFrom && (1f - t) * length > FreeFrom && isle.Spires(p) > 0f) return null;
        }
        return rope;
    }
}
