using UnityEngine;
using static CastleShape;

// The dam as it is read from a kilometre and more at sea (702): the wall in its eight widest courses with the patch of red stone, the white overflow down its side, the gatehouse on the crest, the ring of bare stone and the dark lake behind, about three hundred triangles. Ground and trees have their own far levels.
public static class DamIsleFar
{
    public const float From = 1150f;
    static readonly Color Coursed = new(0.50f, 0.47f, 0.41f), White = new(0.86f, 0.88f, 0.88f), Lake = new(0.10f, 0.15f, 0.13f), Hewn = new(0.36f, 0.36f, 0.31f), Roof = new(0.36f, 0.35f, 0.33f);

    public static CastleShape Make()
    {
        var s = new CastleShape { firm = false };
        Wall(s);
        Overflow(s);
        House(s);
        Water(s);
        return s;
    }

    static void Wall(CastleShape s)
    {
        const int Along = 14, High = 7;
        Vector3 P(int i, int k, float more = 0f)
        {
            float y = Mathf.Lerp(3f, DamSite.CrestHigh, k / (float)High);
            var at = DamSite.At(Mathf.Lerp(-DamSite.HalfLong, DamSite.HalfLong, i / (float)Along), DamSite.Face(y) - more);
            return new Vector3(at.x, y, at.y);
        }
        for (int i = 0; i < Along; i++)
            for (int k = 0; k < High; k++)
                s.Quad(P(i, k), P(i + 1, k), P(i + 1, k + 1), P(i, k + 1), CastleIsleStuff.Earth, Coursed * Mathf.Lerp(0.72f, 1.02f, (k + 0.6f * Seeded.Grain(DamSite.Seed, i, k)) / High), Vector3.back);
        for (int i = 0; i < Along; i++)
        {
            Vector2 a = DamSite.At(Mathf.Lerp(-DamSite.HalfLong, DamSite.HalfLong, i / (float)Along), DamSite.CrestHalf), b = DamSite.At(Mathf.Lerp(-DamSite.HalfLong, DamSite.HalfLong, (i + 1f) / Along), DamSite.CrestHalf);
            Vector3 c = new(a.x, DamSite.CrestHigh, a.y), d = new(b.x, DamSite.CrestHigh, b.y);
            s.Quad(P(i, High), P(i + 1, High), d, c, CastleIsleStuff.Earth, Coursed * 1.05f, Vector3.up);
            s.Quad(c, d, d + Vector3.down * 4f, c + Vector3.down * 4f, CastleIsleStuff.Earth, Coursed * 0.9f, Vector3.forward);
        }
    }

    static void Overflow(CastleShape s)
    {
        DamOverflow.Water((a, b, c, d) => s.Quad(a, b, c, d, CastleIsleStuff.Earth, White * 0.8f, Vector3.up), (a, b, c, d) => s.Quad(a, b, c, d, CastleIsleStuff.Earth, White, new Vector3(DamSpill.Goes.x, 0.4f, DamSpill.Goes.y)));
        s.Frame(new Vector3(DamSpill.From.x, 0f, DamSpill.From.y), DamSpill.Degrees);
        foreach (int side in new[] { -1, 1 })
            for (int k = 0; k < 4; k++)
            {
                float x = DamSpill.Long * k / 4f, y = DamSpill.High(x + 0.1f) + 1f, z = side * (DamSite.SpillHalf + 0.6f);
                s.Box(x, x + DamSpill.Long / 4f, y - 9f, y, z - 0.6f, z + 0.6f, CastleIsleStuff.Earth, Hewn);
            }
    }

    static void House(CastleShape s)
    {
        var g = DamSite.At(DamSite.GateAt, 0f);
        s.Frame(new Vector3(g.x, 0f, g.y), DamSite.Degrees(DamSite.GateAt));
        s.Box(-3.1f, 3.1f, DamSite.CrestHigh, DamSite.CrestHigh + 3.1f, 1.75f, 6.2f, CastleIsleStuff.Earth, Coursed * 0.86f);
        float top = DamSite.CrestHigh + 3f;
        foreach (int side in new[] { -1, 1 }) s.Quad(V(side * 3.6f, top, 1.3f), V(side * 3.6f, top, 6.6f), V(0f, top + 2.1f, 6.6f), V(0f, top + 2.1f, 1.3f), CastleIsleStuff.Earth, Roof, V(side, 1.5f, 0f));
    }

    static void Water(CastleShape s)
    {
        s.Frame(Vector3.zero);
        const int Round = 20;
        for (int k = 0; k < Round; k++) s.Triangle(new Vector3(DamSite.Basin.x, DamWater.Full(), DamSite.Basin.y), Shore(k, Round), Shore(k + 1, Round), CastleIsleStuff.Earth, Lake, Vector3.up);
    }

    static Vector3 Shore(int k, int round)
    {
        float a = k * 2f * Mathf.PI / round;
        return new Vector3(DamSite.Basin.x + Mathf.Sin(a) * 66f, DamWater.Full(), DamSite.Basin.y + Mathf.Cos(a) * 78f);
    }
}
