using UnityEngine;

// What the animals ashore leave to be seen (#246): a hole with its thrown earth or its scraped sand, a rope's end round a goat's neck, a nest of grass with its eggs.
public static partial class AshoreShapes
{
    public static void Hole(AshoreBody b, Vector3 at, Vector3 up, float size, bool sand)
    {
        var x = Vector3.Cross(up, Vector3.forward).normalized;
        var z = Vector3.Cross(x, up);
        Color dark = C(0.02f, 0.015f, 0.011f), rim = sand ? C(0.5f, 0.42f, 0.28f) : C(0.16f, 0.1f, 0.06f), pile = sand ? C(0.62f, 0.54f, 0.38f) : C(0.2f, 0.13f, 0.08f);
        b.frame = new AshoreBody.Frame { at = at, x = x, y = up, z = z };
        const int round = 7;
        for (int k = 0; k < round; k++)
        {
            float a = k * Mathf.PI * 2f / round, c = (k + 1) * Mathf.PI * 2f / round;
            Vector3 A = V(Mathf.Cos(a), 0f, Mathf.Sin(a)), B = V(Mathf.Cos(c), 0f, Mathf.Sin(c));
            float lift = size * 0.16f;
            b.Face(V(0f, 0.012f, 0f), A * size + V(0f, lift, 0f), B * size + V(0f, lift, 0f), dark, dark, dark);
            b.Kite(A * size + V(0f, lift, 0f), A * (size * 1.7f) - V(0f, 0.01f, 0f), B * (size * 1.7f) - V(0f, 0.01f, 0f), B * size + V(0f, lift, 0f), rim, pile);
        }
        b.frame = AshoreBody.Frame.Still;
    }

    public static void Nest(AshoreBody b, Vector3 at, Vector3 up, int eggs)
    {
        Hole(b, at + up * 0.05f, up, 0.2f, false);
        for (int e = 0; e < eggs; e++)
        {
            float a = e * 2.1f;
            b.Bead(at + new Vector3(Mathf.Cos(a) * 0.07f, 0.1f, Mathf.Sin(a) * 0.07f), 0.045f, C(0.68f, 0.64f, 0.52f));
        }
    }

    public static void Line(AshoreBody b, Vector3 from, Vector3 to, float sag, float thick, Color c)
    {
        for (int r = 0; r < 5; r++)
        {
            float t = r / 4f;
            b.rings[r] = new AshoreBody.Ring(Vector3.Lerp(from, to, t) + Vector3.down * (sag * 4f * t * (1f - t)), thick, thick, c, c * 0.8f);
        }
        b.Tube(5, 3, false);
    }

    public static void Collar(AshoreBody b, Vector3 at, Vector3 way, float round, Color c)
    {
        b.rings[0] = new AshoreBody.Ring(at - way * 0.018f, round, round * 1.35f, c, c);
        b.rings[1] = new AshoreBody.Ring(at + way * 0.018f, round, round * 1.35f, c, c * 0.8f);
        b.Tube(2, 6, false);
    }
}
