using UnityEngine;

// Whether all an eye sees lies nearer than a distance (#1647): looking down, its picture ends on the ground a few metres off, and what is drawn only for things farther (the sun's far rings of shadow, ShadeRings) is in no dot of it. Its looks, that long, end under the ground when they have met it before, and the eye stands over it; they are asked a pane at a time, the highest end of a pane (one of its corners, for the ways steeper than an angle are a round cone) against the lowest ground under all of it. That ground is the hills' own (HillGround): a little below the drawn, and bottomless where the grid does not say what is drawn or there is none, which answers no; so does an eye that does not stand Over it, as in a cave.
public sealed class PictureEnds
{
    public const float Over = 0.3f, Bulges = 0.25f;
    const int Across = 14, Down = 8;

    readonly Vector3[] ways = new Vector3[(Across + 1) * (Down + 1)];

    public void Look(Vector3 right, Vector3 up, Vector3 forward, Vector2 tan)
    {
        for (int k = 0; k < ways.Length; k++)
        {
            float x = k % (Across + 1) * 2f / Across - 1f, y = 1f - k / (Across + 1) * 2f / Down;
            ways[k] = (forward + right * (x * tan.x) + up * (y * tan.y)).normalized;
        }
    }

    public bool All(HillGround ground, Vector3 eye, float reach)
    {
        if (eye.y < ground.Lowest(Cell(ground, eye.x), Cell(ground, eye.z)) + HillGround.Under + Over) return false;
        for (int j = 0; j < Down; j++)
            for (int i = 0; i < Across; i++)
            {
                int k = j * (Across + 1) + i;
                Vector3 a = ways[k], b = ways[k + 1], c = ways[k + Across + 1], d = ways[k + Across + 2];
                float high = Mathf.Max(Mathf.Max(a.y, b.y), Mathf.Max(c.y, d.y));
                if (high >= 0f || !Under(ground, Vector3.Min(Vector3.Min(a, b), Vector3.Min(c, d)) * reach + eye, Vector3.Max(Vector3.Max(a, b), Vector3.Max(c, d)) * reach + eye)) return false;
            }
        return true;
    }

    static bool Under(HillGround ground, Vector3 lo, Vector3 hi)
    {
        int i0 = Cell(ground, lo.x - Bulges), i1 = Cell(ground, hi.x + Bulges), j0 = Cell(ground, lo.z - Bulges), j1 = Cell(ground, hi.z + Bulges);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
                if (ground.Lowest(i, j) < hi.y) return false;
        return true;
    }

    static int Cell(HillGround ground, float x) => Mathf.FloorToInt((x + ground.half) / ground.step);
}
