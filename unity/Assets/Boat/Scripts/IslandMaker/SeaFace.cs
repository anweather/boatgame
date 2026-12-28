using UnityEngine;

// An island that stands out of the sea as one steep face (#1794), the birds' mountain: behind a narrow foot, broader in its bays, the ground goes up at one slope to the brow, and only there the island's own hills begin. The slope, the brow's height and the foot each vary a little along the shore, so that the face has buttresses and hollows and is not a wall.
public static class SeaFace
{
    public const float FootHigh = 3.4f, Eases = 6f, FootVaries = 0.55f, SlopeVaries = 0.16f, BrowVaries = 0.22f, Long = 95f, OverTheBrow = 0.12f;

    public static float On(IslandRecipe asked, Vector2 p, float own, float inland)
    {
        if (asked.face <= 0f || inland <= 0f) return own;
        float foot = asked.foot * (1f + FootVaries * Noise(asked.seed, p, 1)), slope = asked.face * (1f + SlopeVaries * Noise(asked.seed, p, 2)), brow = asked.brow * (1f + BrowVaries * Noise(asked.seed, p, 3));
        float shelf = Mathf.Min(FootHigh, 0.4f + inland * 0.22f), up = Mathf.Max(0f, inland - foot);
        float eased = up < Eases ? up * up / (2f * Eases) : up - Eases * 0.5f;
        float face = shelf + eased * slope;
        return face < brow ? face : Mathf.Max(own, brow + (face - brow) * OverTheBrow);
    }

    static float Noise(int seed, Vector2 p, int salt)
    {
        float x = p.x / Long, y = p.y / Long;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float u = EasedShare.Smooth(x - i), v = EasedShare.Smooth(y - j);
        float At(int a, int b) => Seeded.Unit(seed, a * 7919 + b, 1840 + salt) * 2f - 1f;
        return Mathf.Lerp(Mathf.Lerp(At(i, j), At(i + 1, j), u), Mathf.Lerp(At(i, j + 1), At(i + 1, j + 1), u), v);
    }
}
