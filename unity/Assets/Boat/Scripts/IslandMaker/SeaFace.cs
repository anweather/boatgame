using UnityEngine;

// An island that stands out of the sea as one bare rock face (#1794), the birds' mountain: behind a narrow foot the ground goes up steeper than anything grows on to the brow, and only there the island's own hills begin. The slope, the brow's height and the foot each vary a little along the shore, so that the face has buttresses and hollows and is not a wall. It is white with the birds, whitest under the brow, and dark where water runs down it.
public static class SeaFace
{
    public const float FootHigh = 3.4f, Eases = 3f, FootVaries = 0.35f, SlopeVaries = 0.1f, BrowVaries = 0.12f, Long = 95f, OverTheBrow = 0.1f;
    public const float CovesEvery = 180f, CoveHalf = 20f, CoveEases = 26f, CoveDeep = 54f, BeachOut = 38f, BeachEases = 14f, BeachFalls = 0.07f;
    public const float RunsEvery = 13f, RunDeep = 0.9f, RunFrom = 0.42f, RunWhole = 0.75f, WhiterBy = 0.35f, BareFrom = 5f, BareOver = 1.5f, BareUnder = 2f;
    public static readonly Color White = new(0.97f, 0.96f, 0.9f), Stained = new(0.83f, 0.81f, 0.73f), Wet = new(0.36f, 0.35f, 0.33f);

    public static bool Is(IslandRecipe asked) => asked.face > 0f;

    public static bool Bare(IslandRecipe asked, Vector2 p, float inland, float height) => Is(asked) && On(asked, p, 0f, inland) is var face && face > BareFrom && Brow(asked, p) is var brow && (face < brow + BareOver || height < brow - BareUnder);

    static float Brow(IslandRecipe asked, Vector2 p) => asked.brow * (1f + BrowVaries * Noise(asked.seed, p / Long, 3));

    public static float On(IslandRecipe asked, Vector2 p, float own, float inland)
    {
        if (!Is(asked)) return own;
        if (inland <= 0f) return inland > -BeachOut && own < inland * BeachFalls ? Mathf.Lerp(own, inland * BeachFalls, CoveAt(asked, p) * EasedShare.Smooth(Mathf.Clamp01((BeachOut + inland) / BeachEases))) : own;
        float foot = Mathf.Lerp(asked.foot * (1f + FootVaries * Noise(asked.seed, p / Long, 1)), CoveDeep, CoveAt(asked, p)) + RunDeep * WaterAt(asked, p), slope = asked.face * (1f + SlopeVaries * Noise(asked.seed, p / Long, 2)), brow = Brow(asked, p);
        float shelf = Mathf.Min(FootHigh, 0.4f + inland * 0.22f), up = Mathf.Max(0f, inland - foot);
        float eased = up < Eases ? up * up / (2f * Eases) : up - Eases * 0.5f;
        float face = shelf + eased * slope;
        return face < brow ? face : Mathf.Max(own, brow + (face - brow) * OverTheBrow);
    }

    public static float CoveAt(IslandRecipe asked, Vector2 p)
    {
        float round = Mathf.Atan2(p.y, p.x) * asked.radius / CovesEvery;
        int which = Down(round);
        float off = Mathf.Abs(round - which - 0.5f - 0.2f * (Seeded.Unit(asked.seed, which, 1847) - 0.5f)) * CovesEvery;
        return 1f - EasedShare.Smooth(Mathf.Clamp01((off - CoveHalf) / CoveEases));
    }

    public static float WaterAt(IslandRecipe asked, Vector2 p)
    {
        float round = Mathf.Atan2(p.y, p.x) * asked.radius / RunsEvery;
        return EasedShare.Smooth(Mathf.Clamp01((0.5f + 0.5f * Along(asked.seed, round) - RunFrom) / (RunWhole - RunFrom))) * Mathf.Clamp01(0.5f + Noise(asked.seed, p / Long, 5));
    }

    public static Color Painted(IslandRecipe asked, Vector2 p, float height)
    {
        float birds = Mathf.Clamp01(0.5f + 0.5f * Noise(asked.seed, p / 21f, 6) + WhiterBy * (height / asked.brow - 0.5f));
        return Color.Lerp(Color.Lerp(Stained, White, birds), Wet, 0.85f * WaterAt(asked, p));
    }

    static int Down(float x) => (int)x is var i && x < i ? i - 1 : i;

    static float Along(int seed, float at)
    {
        int i = Down(at);
        return Mathf.Lerp(Seeded.Unit(seed, i, 1844) * 2f - 1f, Seeded.Unit(seed, i + 1, 1844) * 2f - 1f, EasedShare.Smooth(at - i));
    }

    static float Noise(int seed, Vector2 at, int salt)
    {
        int i = Down(at.x), j = Down(at.y);
        float u = EasedShare.Smooth(at.x - i), v = EasedShare.Smooth(at.y - j);
        float At(int a, int b) => Seeded.Unit(seed, a * 7919 + b, 1840 + salt) * 2f - 1f;
        return Mathf.Lerp(Mathf.Lerp(At(i, j), At(i + 1, j), u), Mathf.Lerp(At(i, j + 1), At(i + 1, j + 1), u), v);
    }
}
