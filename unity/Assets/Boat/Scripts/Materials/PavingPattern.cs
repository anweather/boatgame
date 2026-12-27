using UnityEngine;

// Where paving's stones lie (#1769): the same sums as the shader's (PavingAged.hlsl), so that a place answers with the stone that is drawn there. A place in metres is laid out in stones (Bent), each stone having the whole numbers of its own square there; found stones lie by whose middle is nearest, cut ones (coursed) in rows of slabs of unequal length.
public static class PavingPattern
{
    public struct Stone
    {
        public Vector2Int own;
        public float inside;
        public Vector2 middle, toward;
    }

    public static Stone At(PavingLaying how, Vector2 p) => how.coursed ? Coursed(how, p) : Found(how, p);

    public static Vector2 MiddleOf(PavingLaying how, Vector2Int own)
    {
        if (!how.coursed) return Straight(how, Seat(how, own.x, own.y));
        float low = Row(how, own.y), high = Row(how, own.y + 1), left = End(how, own.x, own.y), right = End(how, own.x + 1, own.y);
        return new Vector2((left + right) * 0.5f, (low + high) * 0.5f);
    }

    public static (Vector2 min, Vector2 max) Bounds(PavingLaying how, Vector2Int own) => (new Vector2(End(how, own.x, own.y), Row(how, own.y)), new Vector2(End(how, own.x + 1, own.y), Row(how, own.y + 1)));

    public static Vector2Int SquareOf(PavingLaying how, Vector2 p)
    {
        if (how.coursed) return At(how, p).own;
        var q = Bent(how, p);
        return new Vector2Int(Mathf.FloorToInt(q.x), Mathf.FloorToInt(q.y));
    }

    static Vector2 Bent(PavingLaying how, Vector2 p)
    {
        float x = p.x / how.wide + 0.3f * Mathf.Sin(p.y * 2.7f + 1.3f);
        return new Vector2(x, p.y / how.wide + 0.3f * Mathf.Sin(x * 0.97f));
    }

    static Vector2 Straight(PavingLaying how, Vector2 q)
    {
        float y = (q.y - 0.3f * Mathf.Sin(q.x * 0.97f)) * how.wide;
        return new Vector2((q.x - 0.3f * Mathf.Sin(y * 2.7f + 1.3f)) * how.wide, y);
    }

    static Vector2 Seat(PavingLaying how, int i, int j) => new(i + 0.5f + how.jitter * (Hash(i + 3.1f, j + 3.1f, j + 3.1f) - 0.5f), j + 0.5f + how.jitter * (Hash(j + 17.7f, i + 17.7f, i + 17.7f) - 0.5f));

    static Stone Found(PavingLaying how, Vector2 p)
    {
        var q = Bent(how, p);
        int bi = Mathf.FloorToInt(q.x), bj = Mathf.FloorToInt(q.y), who = 0;
        var all = new Vector2[9];
        float best = 9f, inside = 9f;
        for (int k = 0; k < 9; k++)
        {
            all[k] = Seat(how, bi + k % 3 - 1, bj + k / 3 - 1) - q;
            if (all[k].sqrMagnitude >= best) continue;
            best = all[k].sqrMagnitude;
            who = k;
        }
        var toward = Vector2.zero;
        for (int k = 0; k < 9; k++)
        {
            if (k == who) continue;
            var apart = (all[k] - all[who]).normalized;
            float to = 0.5f * Vector2.Dot(all[k] + all[who], apart), share = Mathf.Clamp01(0.5f + 0.5f * (inside - to) / how.corner);
            inside = Mathf.Lerp(inside, to, share) - how.corner * share * (1f - share);
            toward = Vector2.Lerp(toward, apart, share);
        }
        return new Stone { own = new Vector2Int(bi + who % 3 - 1, bj + who / 3 - 1), inside = inside * how.wide, middle = Straight(how, q + all[who]), toward = toward };
    }

    static float Row(PavingLaying how, int j) => (j + 0.5f * how.jitter * (Hash(j + 0.7f, 3.3f, j + 5.1f) - 0.5f)) * how.deep;
    static float End(PavingLaying how, int i, int j) => (i + 0.5f * (j & 1) + how.jitter * (Hash(i + 7.9f, j + 2.3f, i + 1.7f) - 0.5f)) * how.wide;

    static Stone Coursed(PavingLaying how, Vector2 p)
    {
        int j = Mathf.FloorToInt(p.y / how.deep);
        if (p.y < Row(how, j)) j--;
        else if (p.y >= Row(how, j + 1)) j++;
        int i = Mathf.FloorToInt(p.x / how.wide - 0.5f * (j & 1));
        if (p.x < End(how, i, j)) i--;
        else if (p.x >= End(how, i + 1, j)) i++;
        float left = p.x - End(how, i, j), right = End(how, i + 1, j) - p.x, low = p.y - Row(how, j), high = Row(how, j + 1) - p.y;
        var toward = new Vector2(left < right ? -1f : 1f, low < high ? -1f : 1f);
        float x = Mathf.Min(left, right), y = Mathf.Min(low, high), round = how.corner, inside = Mathf.Min(x, y);
        if (x < round && y < round)
        {
            var off = new Vector2(round - x, round - y);
            inside = round - off.magnitude;
            toward *= off / Mathf.Max(off.magnitude, 1e-5f);
        }
        else toward = x < y ? new Vector2(toward.x, 0f) : new Vector2(0f, toward.y);
        var own = new Vector2Int(i, j);
        return new Stone { own = own, inside = inside, middle = MiddleOf(how, own), toward = toward };
    }

    public static float Hash(float x, float y, float z)
    {
        x = Part(x * 0.1031f);
        y = Part(y * 0.1030f);
        z = Part(z * 0.0973f);
        float d = x * (y + 33.33f) + y * (x + 33.33f) + z * (z + 33.33f);
        return Part((x + y + 2f * d) * (z + d));
    }

    public static float Drift(int seed, Vector2 p)
    {
        int i = Mathf.FloorToInt(p.x), j = Mathf.FloorToInt(p.y);
        float u = p.x - i, v = p.y - j;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        return Mathf.Lerp(Mathf.Lerp(Seeded.Unit(seed, i, j, 40), Seeded.Unit(seed, i + 1, j, 40), u), Mathf.Lerp(Seeded.Unit(seed, i, j + 1, 40), Seeded.Unit(seed, i + 1, j + 1, 40), u), v);
    }

    static float Part(float v) => v - Mathf.Floor(v);
}
