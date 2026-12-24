using System.Collections.Generic;
using UnityEngine;

// The things that grow on a reef and a lagoon's bed, made from numbers into one mesh for a patch of
// sea bed (Reef.cs): branching coral, boulders of brain coral, tables, sea fans, tufts of sea grass,
// and rocks. Each point carries its colour, and in its uv how much it sways (x: 0 stiff, 1 the tip of
// a blade of grass) and when (y: a phase), which Reef.shader moves it by. On what is stiff and as in life the y says
// what its skin is to a hand (RockSkin, FineSkin, FoldedSkin), which the shader draws close by under water.
public sealed class ReefShape
{
    public readonly List<Vector3> verts = new();
    public readonly List<Color> colors = new();
    public readonly List<Vector2> sway = new();
    public readonly List<int> tris = new();

    uint scatter;

    public ReefShape(int seed) => scatter = (uint)seed * 2654435761u + 1u;

    public void Again(int seed)
    {
        verts.Clear();
        colors.Clear();
        sway.Clear();
        tris.Clear();
        scatter = (uint)seed * 2654435761u + 1u;
    }

    public float Next()
    {
        scatter ^= scatter << 13;
        scatter ^= scatter >> 17;
        scatter ^= scatter << 5;
        return (scatter >> 8) / 16777216f;
    }

    int Point(Vector3 p, Color c, float swing, float phase)
    {
        verts.Add(p);
        colors.Add(c);
        sway.Add(new Vector2(swing, phase));
        return verts.Count - 1;
    }

    void Face(int a, int b, int c)
    {
        tris.Add(a); tris.Add(b); tris.Add(c);
    }

    void Limb(Vector3 from, Vector3 to, float thick, float thin, Color c, float swingFrom, float swingTo, float phase)
    {
        var along = (to - from).normalized;
        var side = Vector3.Cross(along, Mathf.Abs(along.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
        var other = Vector3.Cross(along, side);
        int first = verts.Count;
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 0.4f;
            var round = side * Mathf.Cos(a) + other * Mathf.Sin(a);
            Point(from + round * thick, c * 0.75f, swingFrom, phase);
            Point(to + round * thin, c, swingTo, phase);
        }
        int tip = Point(to + along * thin * 0.6f, c * 1.1f, swingTo, phase);
        for (int i = 0; i < 5; i++)
        {
            int a = first + i * 2, b = first + (i + 1) % 5 * 2;
            Face(a, a + 1, b);
            Face(b, a + 1, b + 1);
            Face(a + 1, tip, b + 1);
        }
    }

    public void Branching(Vector3 at, float size, Color c)
    {
        float phase = Next() * 6.28f;
        void Grow(Vector3 from, Vector3 way, float length, float thick, int forks)
        {
            var to = from + way * length;
            Limb(from, to, thick, thick * 0.7f, c, 0f, 0.03f, phase);
            if (forks == 0) return;
            int n = 2 + (Next() < 0.4f ? 1 : 0);
            for (int i = 0; i < n; i++)
            {
                float a = (i + Next() * 0.6f) / n * Mathf.PI * 2f, lean = 0.5f + 0.5f * Next();
                var next = (way + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * lean).normalized;
                Grow(to, next, length * (0.62f + 0.2f * Next()), thick * 0.68f, forks - 1);
            }
        }
        Grow(at - Vector3.up * 0.05f, (Vector3.up + new Vector3(Next() - 0.5f, 0f, Next() - 0.5f) * 0.3f).normalized, size * 0.3f, size * 0.07f, 2);
    }

    public void Boulder(Vector3 at, float size, Color c, float lumps)
    {
        const int around = 7, up = 3;
        int first = verts.Count;
        float turn = Next() * 6.28f;
        for (int j = 0; j <= up; j++)
        {
            float lift = j / (float)up * Mathf.PI * 0.5f;
            for (int i = 0; i < around; i++)
            {
                float a = i * Mathf.PI * 2f / around + turn;
                float r = size * (1f + lumps * (Next() - 0.5f)) * Mathf.Cos(lift);
                Point(at + new Vector3(Mathf.Cos(a) * r, size * 0.75f * Mathf.Sin(lift) * (1f + lumps * 0.5f * (Next() - 0.5f)) - 0.05f, Mathf.Sin(a) * r),
                    c * (0.65f + 0.45f * j / up + 0.15f * Next()), 0f, 0f);
            }
        }
        for (int j = 0; j < up; j++)
            for (int i = 0; i < around; i++)
            {
                int a = first + j * around + i, b = first + j * around + (i + 1) % around, c2 = a + around, d = b + around;
                Face(a, c2, b);
                Face(b, c2, d);
            }
    }

    public void Table(Vector3 at, float size, Color c)
    {
        var top = at + Vector3.up * size * 0.45f;
        Limb(at - Vector3.up * 0.05f, top, size * 0.09f, size * 0.07f, c * 0.8f, 0f, 0f, 0f);
        int middle = Point(top - Vector3.up * size * 0.04f, c * 0.8f, 0f, 0f), first = verts.Count;
        for (int i = 0; i < 9; i++)
        {
            float a = i * Mathf.PI * 2f / 9f, r = size * (0.5f + 0.12f * Next());
            Point(top + new Vector3(Mathf.Cos(a) * r, size * 0.05f, Mathf.Sin(a) * r), c * (0.95f + 0.2f * Next()), 0.02f, a);
        }
        for (int i = 0; i < 9; i++)
        {
            Face(middle, first + (i + 1) % 9, first + i);
        }
    }

    const int PlateLobes = 9, PlateRound = 18;

    public void Plate(Vector3 at, float size, Color c)
    {
        var top = at + Vector3.up * size * 0.2f;
        Limb(at - Vector3.up * 0.05f, at + Vector3.up * size * 0.03f, size * 0.16f, size * 0.2f, c * 0.35f, 0f, 0f, 0f);
        var lobes = new float[PlateLobes];
        for (int i = 0; i < PlateLobes; i++) lobes[i] = Next();
        float turn = lobes[0] * 6.28f, tilt = 0.08f * (lobes[1] - 0.5f);
        Vector3 On(float a, float r, float lift) => top + new Vector3(Mathf.Cos(a + turn) * r, lift + tilt * r * Mathf.Cos(a), Mathf.Sin(a + turn) * r);
        int middle = Point(top - Vector3.up * size * 0.02f, c * 0.7f, 0f, 0f), first = verts.Count;
        for (int i = 0; i < PlateRound; i++)
        {
            float a = i * Mathf.PI * 2f / PlateRound, across = i * 0.5f, lobe = Mathf.Lerp(lobes[(int)across], lobes[((int)across + 1) % PlateLobes], across - (int)across);
            float r = size * (0.42f + 0.2f * lobe) * (i % 2 == 0 ? 1.04f : 0.97f), lift = size * (0.03f + 0.05f * lobe);
            Point(On(a, r * 0.62f, lift * 0.3f), c * (0.72f + 0.35f * lobe), 0f, 0f);
            Point(On(a, r * 0.93f, lift), c * (0.95f + 0.2f * lobe), 0f, 0f);
            Point(On(a, r, lift - size * 0.015f), Color.Lerp(c * 1.5f, new Color(0.62f, 0.55f, 0.42f), 0.35f), 0f, 0f);
            Point(On(a, r * 0.94f, lift - size * 0.075f), c * 0.3f, 0f, 0f);
        }
        int under = Point(top - Vector3.up * size * 0.09f, c * 0.18f, 0f, 0f);
        for (int i = 0; i < PlateRound; i++)
        {
            int here = first + i * 4, next = first + (i + 1) % PlateRound * 4;
            Face(middle, next, here);
            for (int k = 0; k < 3; k++)
            {
                Face(here + k, next + k, here + k + 1);
                Face(here + k + 1, next + k, next + k + 1);
            }
            Face(under, here + 3, next + 3);
        }
    }

    public void Fan(Vector3 at, float size, Color c)
    {
        float turn = Next() * Mathf.PI, phase = Next() * 6.28f;
        var across = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
        int foot = Point(at - Vector3.up * 0.05f, c * 0.6f, 0f, phase), first = verts.Count;
        for (int i = 0; i <= 6; i++)
        {
            float a = (i / 6f - 0.5f) * 2.2f, r = size * (0.75f + 0.25f * Next());
            Point(at + across * (Mathf.Sin(a) * r) + Vector3.up * (Mathf.Cos(a) * r), c * (0.9f + 0.25f * Next()), 0.35f, phase);
        }
        for (int i = 0; i < 6; i++)
        {
            Face(foot, first + i, first + i + 1);
        }
    }

    public void Grass(Vector3 at, float size, Color c)
    {
        int blades = 4 + (int)(Next() * 4f);
        for (int b = 0; b < blades; b++)
        {
            float a = Next() * 6.28f, tall = size * (0.6f + 0.6f * Next()), wide = 0.025f + 0.02f * Next(), phase = Next() * 6.28f;
            var foot = at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (0.12f * Next()) - Vector3.up * 0.04f;
            var across = new Vector3(Mathf.Cos(a + 1.3f), 0f, Mathf.Sin(a + 1.3f)) * wide;
            var lean = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * tall * 0.25f;
            int first = verts.Count;
            for (int k = 0; k <= 3; k++)
            {
                float f = k / 3f;
                var mid = foot + Vector3.up * (tall * f) + lean * f * f;
                var shade = c * (0.6f + 0.6f * f);
                Point(mid - across * (1f - 0.7f * f), shade, f * f, phase);
                Point(mid + across * (1f - 0.7f * f), shade, f * f, phase);
            }
            for (int k = 0; k < 3; k++)
            {
                int q = first + k * 2;
                Face(q, q + 2, q + 1); Face(q + 1, q + 2, q + 3);
            }
        }
    }

    public static Color CoralInLife(float u) => ReefPalette.Coral(u);

    public static Color FootInLife(bool head) => head ? ReefPalette.HeadRock : ReefPalette.ReefRock;

    public static Color GreenInLife(bool weed) => weed ? ReefPalette.Weed : ReefPalette.Grass;

    public void InLife(Vector3 at, float kind, float size, Color colour, float room)
    {
        if (kind < 0.36f) Branching(at, Mathf.Min(size * 1.3f, room), colour);
        else if (kind < 0.62f) Knobbed(at, size * 0.55f, Color.Lerp(colour, ReefPalette.Brain, 0.5f), 0.25f, FoldedSkin);
        else if (kind < 0.84f) Plates(at, size * 1.2f, colour);
        else if (kind < 0.93f) FanInLife(at, size, ReefPalette.Fan(Next()));
        else Grass(at, Mathf.Min(0.5f + 0.5f * size, room), ReefPalette.Weed);
    }

    const int PlateRound = 14, FanWide = 9, KnobRound = 10, KnobUp = 4, BoulderDraws = 85;

    public const float RockSkin = 0f, FineSkin = 3f, FoldedSkin = 6.8f;

    public void Knobbed(Vector3 at, float size, Color c, float lumps, float skin = RockSkin)
    {
        uint drawn = scatter;
        for (int i = 0; i < BoulderDraws; i++) Next();
        uint after = scatter;
        scatter = drawn;
        float turn = Next() * 6.28f, first1 = Next() * 6.28f, first2 = Next() * 6.28f, first3 = Next() * 6.28f, squat = 0.7f + 0.2f * Next();
        int first = verts.Count;
        for (int j = 0; j < KnobUp; j++)
        {
            float lift = j / (float)KnobUp * Mathf.PI * 0.5f;
            for (int i = 0; i < KnobRound; i++)
            {
                float a = (i + 0.5f * (j % 2)) * Mathf.PI * 2f / KnobRound;
                float swells = Mathf.Sin(a * 2f + first1 + lift * 2f) * 0.35f + Mathf.Sin(a * 3f + first2 - lift * 3f) * 0.35f + Mathf.Sin(a * 5f + first3 + lift * 5f) * 0.22f + 0.2f * (Next() - 0.5f);
                float r = size * (1f + lumps * swells), waist = Mathf.Cos(lift) * (j == 0 ? 0.86f : 1f);
                Point(at + new Vector3(Mathf.Cos(a + turn) * r * waist, squat * r * Mathf.Sin(lift) - 0.05f, Mathf.Sin(a + turn) * r * waist),
                    c * (j == 0 ? 0.62f : 0.68f + 0.42f * j / KnobUp + 0.35f * lumps * swells + 0.1f * Next()), 0f, skin);
            }
        }
        int top = Point(at + Vector3.up * (squat * size * (1f + 0.3f * lumps * (Next() - 0.5f)) - 0.05f), c * 1.15f, 0f, skin);
        for (int j = 0; j < KnobUp; j++)
            for (int i = 0; i < KnobRound; i++)
            {
                int a = first + j * KnobRound + i, b = first + j * KnobRound + (i + 1) % KnobRound;
                if (j == KnobUp - 1)
                {
                    Face(a, top, b);
                    continue;
                }
                int d = a + KnobRound, e = b + KnobRound;
                if (j % 2 == 0)
                {
                    Face(a, d, b);
                    Face(b, d, e);
                }
                else
                {
                    Face(a, d, e);
                    Face(a, e, b);
                }
            }
        scatter = after;
    }

    void Plates(Vector3 at, float size, Color c)
    {
        int tiers = size > 0.7f ? 3 : 2;
        float turn = Next() * 6.28f;
        for (int t = 0; t < tiers; t++)
        {
            float a = turn + t * 2.4f, off = t == 0 ? 0f : size * (0.24f + 0.12f * Next()), wide = size * (t == 0 ? 0.56f : 0.4f - 0.07f * t) * (0.9f + 0.25f * Next());
            var middle = at + new Vector3(Mathf.Cos(a) * off, size * (0.13f - 0.075f * t) + 0.03f, Mathf.Sin(a) * off);
            Plate(middle, wide, c * (0.85f + 0.3f * Next()));
        }
    }

    void FanInLife(Vector3 at, float size, Color c)
    {
        float turn = Next() * Mathf.PI, phase = Next() * 6.28f, lobes = Next() * 6.28f, cups = 0.25f * (Next() - 0.5f);
        var across = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
        var out_ = new Vector3(-across.z, 0f, across.x);
        int foot = Point(at - Vector3.up * 0.05f, c * 0.35f, 0f, phase), first = verts.Count;
        for (int i = 0; i <= FanWide; i++)
        {
            float a = (i / (float)FanWide - 0.5f) * 2.3f, r = size * (0.86f + 0.1f * Mathf.Sin(a * 5f + lobes) + 0.12f * (Next() - 0.5f)), rib = i % 2 == 0 ? 0.68f : 1.05f;
            var way = across * Mathf.Sin(a) + Vector3.up * Mathf.Cos(a);
            Point(at + way * (r * 0.55f) + out_ * (cups * size * a * a * 0.3f), c * (0.8f * rib), 0.15f, phase);
            Point(at + way * r + out_ * (cups * size * a * a), c * rib, 0.35f, phase);
        }
        for (int i = 0; i < FanWide; i++)
        {
            int a = first + i * 2;
            Face(foot, a, a + 2);
            Face(a, a + 1, a + 2);
            Face(a + 2, a + 1, a + 3);
        }
    }

    void Plate(Vector3 middle, float wide, Color c)
    {
        float lobes = Next() * 6.28f, frills = Next() * 6.28f, leans = Next() * 6.28f, lean = 0.05f + 0.13f * Next();
        var pale = Color.Lerp(c, ReefPalette.Rim, 0.55f);
        int heart = Point(middle - Vector3.up * wide * 0.1f, c * 0.7f, 0f, 0f), first = verts.Count;
        for (int i = 0; i < PlateRound; i++)
        {
            float a = i * Mathf.PI * 2f / PlateRound, r = wide * (1f + 0.15f * Mathf.Sin(a * 3f + lobes) + 0.09f * Mathf.Sin(a * 5f + frills) + 0.08f * (Next() - 0.5f));
            var way = new Vector3(Mathf.Cos(a), lean * Mathf.Cos(a - leans), Mathf.Sin(a));
            float mottled = 0.82f + 0.36f * Next();
            Point(middle + way * (r * 0.62f) - Vector3.up * wide * 0.035f, c * mottled, 0f, FineSkin);
            Point(middle + way * (r * 0.9f) + Vector3.up * wide * 0.02f, Color.Lerp(c, pale, 0.3f) * mottled, 0f, FineSkin);
            Point(middle + way * r + Vector3.up * wide * 0.015f, pale, 0f, FineSkin);
            Point(middle + way * (r * 0.93f) - Vector3.up * wide * 0.06f, c * 0.22f, 0f, FineSkin);
        }
        int foot = Point(middle - Vector3.up * wide * 0.42f, c * 0.1f, 0f, FineSkin);
        for (int i = 0; i < PlateRound; i++)
        {
            int a = first + i * 4, b = first + (i + 1) % PlateRound * 4;
            Face(heart, b, a);
            for (int ring = 0; ring < 3; ring++)
            {
                Face(a + ring, b + ring, a + ring + 1);
                Face(b + ring, b + ring + 1, a + ring + 1);
            }
            Face(a + 3, b + 3, foot);
        }
    }

    public const float SwaysOut = 1f;
}
