using System.Threading.Tasks;
using UnityEngine;

// The castle town's island before anybody came (#1824): one large pine island, a sheer cliff to the west over the open ocean, a gentle climb from a sheltered bay in the east, a stream between. Heights on a grid of 4 m, asked anywhere.
public sealed class CastleLand
{
    public const float Cell = 4f;
    public const int Wide = 401;
    public const float Low = -800f;

    public readonly CastleRecipe recipe;
    public readonly CastleLine stream;
    readonly float[] high = new float[Wide * Wide];
    readonly float[] shore = new float[Wide * Wide];
    readonly Vector2[] climb;

    public CastleLand(CastleRecipe recipe)
    {
        this.recipe = recipe;
        climb = CastleLine.Pairs(recipe.land.climb);
        stream = CastleLine.Bent(CastleLine.Pairs(recipe.land.stream), 6f);
        var ring = CastleLine.Pairs(recipe.land.coast);
        var closed = new Vector2[ring.Length + 1];
        for (int k = 0; k < closed.Length; k++) closed[k] = ring[k % ring.Length];
        var coast = CastleLine.Bent(closed, 14f);
        Parallel.For(0, Wide, j =>
        {
            for (int i = 0; i < Wide; i++)
            {
                var p = new Vector2(Low + i * Cell, Low + j * Cell);
                float rough = 1f - Bay(p), off = coast.Off(p + Wander(p) * (rough * Mathf.Lerp(1f, 0.35f, Cliff(p))));
                float inland = CastleLine.Holds(coast.points, p + Wander(p) * (rough * Mathf.Lerp(1f, 0.35f, Cliff(p)))) ? off : -off;
                inland += Cliff(p) * Bulge(p);
                shore[j * Wide + i] = inland;
                high[j * Wide + i] = Mathf.Max(Made(p, inland), Stack(p));
            }
        });
    }

    Vector2 Wander(Vector2 p) => new((CastleNoise.Rolling(p, 90f, recipe.seed) - 0.5f) * 46f + (CastleNoise.Rolling(p, 24f, recipe.seed + 3) - 0.5f) * 13f, (CastleNoise.Rolling(p, 90f, recipe.seed + 1) - 0.5f) * 46f + (CastleNoise.Rolling(p, 24f, recipe.seed + 4) - 0.5f) * 13f);

    float Bulge(Vector2 p)
    {
        float beside = Mathf.Clamp01((Mathf.Abs(p.y) - 128f) / 40f), headland = Mathf.Max(0f, CastleNoise.Rolling(new Vector2(p.y, 0f), 74f, recipe.seed + 41) - 0.36f), rib = Mathf.Max(0f, CastleNoise.Rolling(new Vector2(p.y, 50f), 23f, recipe.seed + 42) - 0.4f);
        return headland * Mathf.Lerp(26f, 92f, beside) + rib * Mathf.Lerp(16f, 30f, beside);
    }

    static readonly (float x, float y, float wide, float deep, float tall)[] Stacks = { (-522f, -226f, 11f, 8f, 41f), (-538f, -205f, 7f, 6f, 17f), (-506f, 214f, 9f, 12f, 33f), (-497f, -52f, 6f, 8f, 9f) };

    float Stack(Vector2 p)
    {
        float most = -99f;
        foreach (var s in Stacks)
        {
            float u = (p.x - s.x) / s.wide, v = (p.y - s.y) / s.deep, off = Mathf.Sqrt(u * u + v * v) + (CastleNoise.Rolling(p, 9f, recipe.seed + 43) - 0.5f) * 0.5f;
            most = Mathf.Max(most, off < 1f ? s.tall * (1f - 0.25f * off * off) : Mathf.Lerp(0.4f, -14f, (off - 1f) * 0.9f));
        }
        return most;
    }

    float Shelf(Vector2 p, float out_)
    {
        float wide = 9f + 22f * CastleNoise.Rolling(p, 48f, recipe.seed + 44), rough = CastleNoise.Rolling(p, 12f, recipe.seed + 45) * 3.4f - 1.9f;
        return Mathf.Lerp(rough, -30f, Mathf.Clamp01((out_ - wide) / 24f)) - 0.02f * out_;
    }

    public static float Bay(Vector2 p) => Mathf.Clamp01((p.x - 380f) / 60f) * Mathf.Clamp01((150f - Mathf.Abs(p.y)) / 45f);

    public static float Cliff(Vector2 p) => Mathf.Clamp01((-300f - p.x) / 60f) * Mathf.Clamp01((430f - Mathf.Abs(p.y)) / 160f);

    float Climbed(float east)
    {
        for (int k = 0; k + 1 < climb.Length; k++)
            if (east <= climb[k + 1].x) return Mathf.LerpUnclamped(climb[k].y, climb[k + 1].y, Mathf.Clamp01((east - climb[k].x) / (climb[k + 1].x - climb[k].x)));
        return climb[climb.Length - 1].y;
    }

    static float Hill(Vector2 p, float x, float y, float wide, float deep, float tall)
    {
        float u = (p.x - x) / wide, v = (p.y - y) / deep;
        return tall * Mathf.Exp(-(u * u + v * v));
    }

    float Made(Vector2 p, float inland)
    {
        float lower = Mathf.SmoothStep(0f, 1f, (-p.y - 190f) / 330f), beyond = Mathf.SmoothStep(0f, 1f, (Mathf.Abs(p.y) - 185f) / 120f);
        float along = p.x + Mathf.Min(40f, p.y * p.y / 900f) + (CastleNoise.Rolling(p, 170f, recipe.seed + 21) - 0.5f) * 70f * Mathf.Clamp01((p.x + 150f) / 120f);
        float body = Climbed(along) * (1f - 0.42f * lower);
        body += beyond * (Hill(p, -110f, 455f, 230f, 135f, 62f) + Hill(p, 250f, 430f, 190f, 120f, 58f) + Hill(p, 560f, 235f, 70f, 70f, 26f) + Hill(p, -300f, -420f, 150f, 110f, 22f) + Hill(p, 565f, -235f, 75f, 80f, 27f) + Hill(p, 300f, -430f, 140f, 80f, 14f));
        body += (CastleNoise.Rolling(p, 140f, recipe.seed + 9) - 0.5f) * 20f * beyond + (CastleNoise.Rolling(p, 38f, recipe.seed + 11) - 0.5f) * Mathf.Lerp(1.2f, 7f, beyond);
        float off = stream.Off(p, out float metres, out _), valley = Mathf.Exp(-off * off / 1500f), shallower = Mathf.Lerp(0.3f, 1f, beyond);
        body -= valley * Mathf.Lerp(11f, 2f, metres / stream.Length) * shallower;
        float cliff = Cliff(p), bay = Bay(p), wide = Mathf.Lerp(Mathf.Lerp(70f, recipe.land.cliff, cliff), 26f, bay);
        if (inland < 0f)
        {
            float drop = Mathf.Lerp(Mathf.Lerp(0.32f, 1.6f, cliff), 0.1f, bay);
            return Mathf.Max(-24f, Mathf.Lerp(inland * drop - 0.15f, Shelf(p, -inland), cliff * cliff));
        }
        float up = Mathf.Clamp01(inland / wide);
        up = Mathf.Lerp(Mathf.Lerp(up * (1.6f - 0.6f * up), 1f - (1f - up) * (1f - up) * (1f - up), cliff), up, bay);
        if (cliff > 0f)
        {
            float ledge = Mathf.Floor(up * 6f + CastleNoise.Rolling(p, 30f, recipe.seed + 17) * 2f) / 6f;
            up = Mathf.Lerp(up, Mathf.Clamp01(Mathf.Lerp(up, ledge, 0.35f)), cliff * (up < 0.97f ? 1f : 0f));
        }
        return Mathf.Max(0.2f, body) * up;
    }

    float Asked(float[] of, Vector2 p)
    {
        float u = Mathf.Clamp((p.x - Low) / Cell, 0f, Wide - 1.001f), v = Mathf.Clamp((p.y - Low) / Cell, 0f, Wide - 1.001f);
        int i = (int)u, j = (int)v, k = j * Wide + i;
        float s = u - i, t = v - j;
        return Mathf.LerpUnclamped(Mathf.LerpUnclamped(of[k], of[k + 1], s), Mathf.LerpUnclamped(of[k + Wide], of[k + Wide + 1], s), t);
    }

    public float High(Vector2 p) => Asked(high, p);

    public float Inland(Vector2 p) => Asked(shore, p);

    public float Steep(Vector2 p)
    {
        const float by = 4f;
        float x = High(p + new Vector2(by, 0f)) - High(p - new Vector2(by, 0f)), y = High(p + new Vector2(0f, by)) - High(p - new Vector2(0f, by));
        return Mathf.Sqrt(x * x + y * y) / (2f * by);
    }
}
