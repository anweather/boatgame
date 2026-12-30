using UnityEngine;

// Bare granite on the castle island's heights and headlands (#1823), as weather opens it: sheets a dozen metres wide with their joints between them, each lifted, sunk or tipped a little against its neighbour, a ledge where two meet. Metres to add to the ground's height; nothing where earth lies.
public static class CastleGranite
{
    const int Salt = 330;

    static float G(int a, int b, int salt) => Seeded.Grain(CastleIsleRock.Seed + Salt + salt, a + 4000, b + 4000);

    public static float Bare(float high, float steep, Vector2 p)
    {
        float wavy = 0.13f * CastleIsleRock.Noise(p, 17f, Salt + 9), up = CastleIsleRock.Smooth(66f, 92f, high) * 0.16f;
        return CastleIsleRock.Smooth(0.36f, 0.52f, steep + wavy + up);
    }

    public static float Lifted(Vector2 p)
    {
        const float Across = 9.5f, Up = 6.5f;
        float bend = 2.2f * CastleIsleRock.Noise(p, 15f, Salt + 7), x = (p.x + bend) / Across, y = (p.y - bend) / Up, one = 9f, two = 9f, lift = 0f;
        int i0 = Mathf.FloorToInt(x), j0 = Mathf.FloorToInt(y);
        for (int j = j0 - 1; j <= j0 + 1; j++)
            for (int i = i0 - 1; i <= i0 + 1; i++)
            {
                float dx = i + 0.5f + 0.7f * (G(i, j, 0) - 0.5f) - x, dy = j + 0.5f + 0.7f * (G(i, j, 1) - 0.5f) - y, d = Mathf.Max(Mathf.Abs(dx) + 0.35f * Mathf.Abs(dy), Mathf.Abs(dy) + 0.2f * Mathf.Abs(dx));
                if (d < one)
                {
                    (one, two) = (d, one);
                    lift = 2.4f * (G(i, j, 2) - 0.5f) + 1.7f * (G(i, j, 3) - 0.5f) * dx + 1.7f * (G(i, j, 4) - 0.5f) * dy;
                }
                else if (d < two) two = d;
            }
        return lift - 0.8f * CastleIsleRock.Smooth(0.15f, 0.02f, two - one);
    }
}
