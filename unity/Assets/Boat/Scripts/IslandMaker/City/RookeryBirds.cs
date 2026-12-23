using UnityEngine;

// The cliff city's birds as still shapes in a building kit recipe: a gannet standing on a ledge (white, a yolk-yellow head, black at the tail), one on her nest, a gannet on the wing with bent, black-tipped wings, and a gannet hung up to dry.
public static class RookeryBirds
{
    const string White = "rookery.feather", Yolk = CityLooks.Yolk, Black = CityLooks.Soot, Bill = CityLooks.CliffStreak, Straw = "rookery.tussock";

    static float U(int k, int n, int salt) => 0.5f + 0.5f * KitNoise.Hash(k, n, salt);

    static void Spindle(Grown g, Vector3 a, Vector3 b, Vector3 up, float wide, float high, float share, string look, string last = null)
    {
        var mid = Vector3.Lerp(a, b, share);
        var side = Vector3.Cross(up, (b - a).normalized) * wide;
        var ring = new[] { mid + side, mid + up * high, mid - side, mid - up * high };
        for (int k = 0; k < 4; k++)
        {
            var p = ring[k];
            var q = ring[(k + 1) % 4];
            Out(g, a, p, q, mid, look);
            Out(g, b, q, p, mid, last ?? look);
        }
    }

    static void Out(Grown g, Vector3 a, Vector3 b, Vector3 c, Vector3 from, string look)
    {
        if (Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f - from) < 0f) (b, c) = (c, b);
        g.Facet(a, b, c, look);
    }

    static void Both(Grown g, Vector3 a, Vector3 b, Vector3 c, string look)
    {
        g.Facet(a, b, c, look);
        g.Facet(a, c, b, look);
    }

    public static void Standing(Grown g, Vector3 at, float facing, float size, int number, bool nesting = false)
    {
        var was = g.shown;
        var q = Quaternion.Euler(0f, facing, 0f);
        Vector3 P(float x, float y, float z) => at + q * new Vector3(x, y, z) * size;
        float drop = nesting ? 0.1f : 0f, turn = 0.12f * (U(number, 1, 8701) - 0.5f), proud = 0.05f * U(number, 2, 8701);
        g.shown = GrownShown.Whole;
        Spindle(g, P(0f, 0.12f - drop * 0.5f, -0.46f), P(0f, 0.36f - drop, 0.2f), q * new Vector3(0f, 0.9f, -0.35f), 0.17f * size, 0.17f * size, 0.62f, White);
        Spindle(g, P(0f, 0.3f - drop, 0.08f), P(turn, 0.72f - drop + proud, 0.19f), q * Vector3.forward, 0.075f * size, 0.08f * size, 0.45f, White);
        Spindle(g, P(turn, 0.66f - drop + proud, 0.12f), P(turn * 2f, 0.71f - drop + proud, 0.34f), q * Vector3.up, 0.065f * size, 0.07f * size, 0.35f, Yolk);
        Both(g, P(turn * 2f - 0.02f, 0.72f - drop + proud, 0.29f), P(turn * 2f + 0.02f, 0.68f - drop + proud, 0.29f), P(turn * 3f, 0.68f - drop + proud, 0.47f), Bill);
        Both(g, P(-0.1f, 0.24f - drop, -0.26f), P(0.1f, 0.24f - drop, -0.26f), P(0f, 0.08f - drop * 0.4f, -0.62f), Black);
        if (nesting) Spindle(g, P(0f, 0.13f, -0.02f), P(0f, -0.06f, -0.02f), q * Vector3.forward, 0.32f * size, 0.32f * size, 0.6f, Straw);
        g.shown = GrownShown.Plain;
        Spindle(g, P(0f, 0.08f, -0.42f), P(0f, 0.7f - drop, 0.2f), q * new Vector3(0f, 0.7f, -0.6f), 0.18f * size, 0.18f * size, 0.45f, White);
        g.shown = was;
    }

    public static void Flying(Grown g, Vector3 at, float heading, float size, int number)
    {
        float flap = Mathf.Lerp(-0.25f, 0.5f, U(number, 1, 8711)), bank = 50f * (U(number, 2, 8711) - 0.5f), pitch = 16f * (U(number, 3, 8711) - 0.4f);
        var q = Quaternion.Euler(-pitch, heading, bank);
        Vector3 P(float x, float y, float z) => at + q * new Vector3(x, y, z) * size;
        var was = g.shown;
        void Wings()
        {
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 r0 = P(0.06f * s, 0.03f, 0.16f), r1 = P(0.06f * s, 0.02f, -0.14f), e0 = P(0.52f * s, 0.03f + 0.32f * flap, 0.24f), e1 = P(0.5f * s, 0.03f + 0.3f * flap, 0.02f), t0 = P(0.8f * s, 0.03f + 0.36f * flap, 0.1f), t1 = P(0.76f * s, 0.03f + 0.35f * flap, -0.02f), tip = P(1.08f * s, 0.03f + 0.3f * flap, -0.16f);
                Both(g, r0, e0, e1, White);
                Both(g, r0, e1, r1, White);
                Both(g, e0, t0, t1, White);
                Both(g, e0, t1, e1, White);
                Both(g, t0, tip, t1, Black);
            }
        }
        g.shown = GrownShown.Whole;
        Wings();
        Spindle(g, P(0f, 0f, 0.36f), P(0f, 0f, -0.56f), q * Vector3.up, 0.085f * size, 0.085f * size, 0.4f, White);
        Spindle(g, P(0f, 0f, 0.62f), P(0f, 0f, 0.28f), q * Vector3.up, 0.045f * size, 0.05f * size, 0.6f, Yolk);
        g.shown = GrownShown.Plain;
        Wings();
        g.shown = was;
    }

    public static void Hung(Grown g, Vector3 from, float turn, float size)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        Vector3 P(float x, float y, float z) => from + q * new Vector3(x, y, z) * size;
        Spindle(g, P(0f, 0f, 0f), P(0f, -0.52f, 0f), q * Vector3.forward, 0.12f * size, 0.1f * size, 0.62f, White);
        Spindle(g, P(0f, -0.46f, 0f), P(0.02f, -0.78f, 0.03f), q * Vector3.forward, 0.045f * size, 0.045f * size, 0.55f, White, Yolk);
        foreach (float s in new[] { -1f, 1f }) Both(g, P(0.05f * s, -0.16f, 0f), P(0.2f * s, -0.3f, 0.02f), P(0.1f * s, -0.72f, 0f), Black);
    }
}
