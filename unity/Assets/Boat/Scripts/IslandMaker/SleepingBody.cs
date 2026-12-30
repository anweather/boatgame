using System;
using UnityEngine;

// The body that sleeps in the sea with a city on it (#1794), as ground: its limbs, its folds and creases, hand-shaped once (from the giant landing's test ground, which takes them from here) and laid on an island by its recipe: as long as the island is wide, as high as its peak, turned and handed as its seed says. In place of an island's rings and hills it gives how high the hide lies and how far a place is from the water. The places a city hangs on are its own: where it breathes, its brow, the line of its back.
public static class SleepingBody
{
    public const float Span = 600f, HalfLong = 265f, HighestUnit = 38.6f, Cell = 3f, Under = -14f, BreathDeep = 2.4f, BreathWide = 1.9f, RimHigh = 0.35f, FoldDeepest = 2.7f, Grain = 0.4f;
    public static readonly Vector2 Middle = new(281f, 235f), Blowhole = new(207f, 291f), Brow = new(129f, 266f);

    public static bool Is(IslandRecipe asked) => asked.body;

    public readonly struct Limb
    {
        public readonly Vector2 at;
        public readonly float wide, high, square, round;

        public Limb(float x, float z, float wide, float high, float square = 2.3f)
        {
            this.square = square;
            at = new Vector2(x, z);
            this.wide = wide;
            round = wide * wide;
            this.high = high;
        }
    }

    public static readonly Limb[] BodyFrom =
    {
        new(40f, 250f, 21f, 12.5f, 3f), new(58f, 256f, 31f, 14f, 3.3f), new(76f, 263f, 40f, 15f, 3.5f), new(94f, 270f, 47f, 19f, 3.7f), new(111f, 276f, 53f, 34f, 3.8f), new(130f, 279f, 59f, 38.6f, 3.8f), new(152f, 285f, 58f, 36f, 3.6f), new(178f, 292f, 57f, 27f, 2.7f), new(207f, 297f, 66f, 18f, 2.5f), new(234f, 302f, 82f, 21f), new(264f, 306f, 98f, 27f),
        new(306f, 309f, 104f, 28f), new(356f, 310f, 102f, 27f), new(412f, 304f, 88f, 23f), new(462f, 284f, 62f, 16f), new(502f, 250f, 38f, 12f), new(522f, 208f, 25f, 9.5f), new(516f, 166f, 18f, 8f), new(490f, 136f, 14f, 7f), new(462f, 120f, 12f, 5f),
    };

    public static readonly Limb[] ArmFrom = { new(262f, 276f, 44f, 23f), new(268f, 246f, 38f, 17f), new(272f, 216f, 31f, 12.4f), new(277f, 190f, 26f, 8.8f), new(283f, 166f, 24f, 6.2f), new(289f, 144f, 29f, 4.8f), new(291f, 130f, 27f, 4.2f) };

    public static readonly Limb[][] Fingers =
    {
        new Limb[] { new(276f, 140f, 11f, 4.1f), new(266f, 120f, 7.6f, 3.2f), new(262f, 107f, 5.6f, 2.2f) },
        new Limb[] { new(284f, 132f, 11f, 4.3f), new(279f, 108f, 8f, 3.4f), new(277f, 92f, 5.8f, 2.4f) },
        new Limb[] { new(292f, 130f, 11f, 4.3f), new(294f, 104f, 8.2f, 3.5f), new(294f, 87f, 6f, 2.5f) },
        new Limb[] { new(300f, 133f, 11f, 4.2f), new(309f, 109f, 7.8f, 3.3f), new(313f, 94f, 5.8f, 2.3f) },
        new Limb[] { new(306f, 144f, 10f, 3.9f), new(322f, 128f, 7f, 2.9f), new(331f, 118f, 5f, 2f) },
    };

    public static readonly Limb[] HindFrom = { new(424f, 262f, 36f, 15f), new(434f, 232f, 26f, 9f), new(452f, 206f, 21f, 5f), new(474f, 190f, 17f, 3f) };

    public static readonly Limb[] body = Laid(BodyFrom, 14), arm = Laid(ArmFrom, 10), hind = Laid(HindFrom, 10);
    public static readonly Limb[][] fingers = Array.ConvertAll(Fingers, f => Laid(f, 10));
    public static readonly Vector2[] Spine = Array.ConvertAll(body, l => l.at);
    public static readonly Vector2[] Fold = Curved(new(268f, 221f), new(258f, 228f), new(247f, 237f), new(238f, 247f), new(231f, 259f), new(222f, 270f), new(215f, 281f));
    public static readonly Vector2[] Mouth = Curved(new(20f, 246f), new(29f, 235.5f), new(44f, 230.5f), new(62f, 229f), new(79f, 229.5f), new(94f, 228.5f), new(112f, 225.3f), new(130f, 225.5f), new(146f, 231f), new(154f, 240f));
    public static readonly Vector2[] Lid = Curved(new(94f, 238.5f), new(100f, 234.4f), new(108f, 231.7f), new(117f, 231.4f), new(125f, 233.6f), new(131f, 238.2f));
    public static readonly Vector2[] browRidge = Curved(new(87f, 241f), new(95f, 245f), new(110f, 245.6f), new(126f, 245.5f), new(139f, 243f));

    public static readonly (Vector2[] line, float deep, float half)[] creases =
    {
        (Curved(new(170f, 226f), new(176f, 244f), new(180f, 264f), new(181f, 286f), new(180f, 312f), new(176f, 340f)), 0.9f, 1.8f),
        (Curved(new(181f, 224f), new(187f, 242f), new(191f, 262f), new(192f, 278f)), 0.8f, 1.5f),
        (Curved(new(163f, 228f), new(168f, 244f), new(171f, 262f)), 0.7f, 1.4f),
        (Curved(new(306f, 192f), new(303f, 210f), new(306f, 226f), new(314f, 238f)), 0.9f, 1.8f),
        (Curved(new(404f, 214f), new(399f, 236f), new(402f, 254f), new(412f, 268f)), 1f, 2f),
        (Curved(new(478f, 224f), new(488f, 240f), new(502f, 258f), new(520f, 274f)), 0.8f, 1.6f),
        (Curved(new(490f, 204f), new(504f, 216f), new(522f, 226f), new(544f, 230f)), 0.7f, 1.4f),
        (Curved(new(33f, 238f), new(30f, 241.5f), new(31.5f, 246f), new(36f, 247.5f)), 1.5f, 1.2f),
    };

    public static Limb[] Laid(Limb[] p, int each)
    {
        var line = new Limb[(p.Length - 1) * each + 1];
        float Curve(float a, float b, float c, float d, float t) => 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
        for (int k = 0; k < line.Length; k++)
        {
            int i = Mathf.Min(k / each, p.Length - 2);
            float t = (k - i * each) / (float)each;
            Limb a = p[Mathf.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Mathf.Min(p.Length - 1, i + 2)];
            line[k] = new Limb(Curve(a.at.x, b.at.x, c.at.x, d.at.x, t), Curve(a.at.y, b.at.y, c.at.y, d.at.y, t), Curve(a.wide, b.wide, c.wide, d.wide, t), Curve(a.high, b.high, c.high, d.high, t), Mathf.Lerp(b.square, c.square, t));
        }
        return line;
    }

    public static float Over(Limb[] limb, Vector2 p)
    {
        float best = -30f;
        for (int k = 0; k < limb.Length; k++)
        {
            var l = limb[k];
            float x = p.x - l.at.x, y = p.y - l.at.y, off = (x * x + y * y) / l.round;
            if (off < 9f && l.high > best && !(best > 0f && off >= 1f)) best = Mathf.Max(best, l.high * (1f - Mathf.Pow(off, 0.5f * l.square)));
        }
        return best;
    }

    public static float Joined(float a, float b, float soft)
    {
        float share = Mathf.Clamp01(0.5f + 0.5f * (a - b) / soft);
        return Mathf.Lerp(b, a, share) + soft * share * (1f - share);
    }

    public static float Ridge(Vector2[] line, Vector2 p, float half)
    {
        float near = float.MaxValue;
        for (int k = 1; k < line.Length; k++)
        {
            Vector2 a = line[k - 1], ab = line[k] - a, d = p - (a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude));
            if (d.sqrMagnitude < near) near = d.sqrMagnitude;
        }
        float off = Mathf.Sqrt(near);
        return off > 3f * half ? 0f : Mathf.Exp(-off * off / (half * half));
    }

    public static Vector2[] Curved(params Vector2[] p) => SettlementSums.Curve(p, 6);

    static float Long(IslandRecipe asked) => asked.radius / HalfLong;

    static float High(IslandRecipe asked) => asked.peak / HighestUnit;

    static float Hand(IslandRecipe asked) => (asked.seed & 1) == 0 ? 1f : -1f;

    public static Vector2 OnTheBody(IslandRecipe asked, Vector2 p)
    {
        float c = Mathf.Cos(asked.turn), s = Mathf.Sin(asked.turn);
        return Middle + new Vector2(p.x * c + p.y * s, (p.y * c - p.x * s) * Hand(asked)) / Long(asked);
    }

    public static Vector2 OnTheIsland(IslandRecipe asked, Vector2 b)
    {
        float c = Mathf.Cos(asked.turn), s = Mathf.Sin(asked.turn);
        var q = (b - Middle) * Long(asked);
        q.y *= Hand(asked);
        return new Vector2(q.x * c - q.y * s, q.x * s + q.y * c);
    }

    public static Vector2[] BackOn(IslandRecipe asked) => Array.ConvertAll(Array.FindAll(Spine, b => b.x > Brow.x), b => OnTheIsland(asked, b));

    public static float Height(IslandRecipe asked, Vector2 p) => Mathf.Max(-asked.deep, Hide(OnTheBody(asked, p), asked.folded) * High(asked));

    public static float Inland(IslandRecipe asked, Vector2 p) => shores.Value.At(OnTheBody(asked, p)) * Long(asked);

    static float Hide(Vector2 b, bool folded = false)
    {
        float h = Joined(Over(body, b), Over(arm, b), 3f), hand = -30f;
        foreach (var f in fingers) hand = Mathf.Max(hand, Over(f, b));
        h = Joined(Joined(h, hand, 0.7f), Over(hind, b), 2.5f);
        if (h < Under) return h;
        float dry = EasedShare.Smooth((h + 1f) / 3f), well = Vector2.Distance(b, Blowhole);
        if (dry > 0f) h = folded ? h + dry * (SleepingFolds.At(b) - FoldDeepest * Ridge(Fold, b, 3.6f)) : Creased(b, h, dry);
        h += RimHigh * Mathf.Exp(-Mathf.Pow((well - 2.6f) / 0.8f, 2f)) - BreathDeep * EasedShare.Smooth((BreathWide - well) / 0.9f);
        return dry > 0f ? h + dry * Grain * TestGround.Noise(b.x / 24f, b.y / 24f, 8501) : h;
    }

    static float Creased(Vector2 b, float h, float dry)
    {
        h += dry * (2.6f * Ridge(browRidge, b, 3f) - Ridge(Lid, b, 1f) - 1.5f * Ridge(Mouth, b, 1.5f) - FoldDeepest * Ridge(Fold, b, 3.6f));
        foreach (var (line, deep, half) in creases) h -= dry * deep * Ridge(line, b, half);
        return h;
    }

    public static bool Bare(IslandRecipe asked, Vector2 p, float slope)
    {
        var b = OnTheBody(asked, p);
        float broad = TestGround.Noise(b.x / 19f, b.y / 26f, 8532), streak = TestGround.Noise(b.x / 1.6f, b.y / 9f, 8533), broken = TestGround.Noise(b.x / 4f, b.y / 4f, 8531);
        return BareFrom + 0.85f * broad + 0.2f * streak + 0.25f * broken - 1.3f * slope - OnTheFace * EasedShare.Smooth((Brow.x + 45f - b.x) / 20f) < 0f;
    }

    public static bool OnTheMane(IslandRecipe asked, Vector2 p) => OnTheBody(asked, p) is var b && b.x > 60f && (b.x > ManeFrom + 9f * Mathf.Sin(b.y / 9f) || b.y > 272f);

    public const float ManeFrom = 156f;

    public static float Warmth(IslandRecipe asked, Vector2 p) => PlantFields.At(asked.seed, PlantFields.BreathSalt, p, PlantFields.BreathWide);

    public static Color Painted(IslandRecipe asked, Vector2 p)
    {
        var b = OnTheBody(asked, p);
        float patch = 0.5f + 0.5f * TestGround.Noise(b.x / 5.5f, b.y / 5.5f, 8536), fine = 0.5f + 0.5f * TestGround.Noise(b.x / 1.3f, b.y / 1.3f, 8534);
        float warm = EasedShare.Smooth((Warmth(asked, p) - WarmFrom) / WarmOver);
        var hide = Color.Lerp(Color.Lerp(Deep, Pale, 0.65f * patch + 0.35f * fine), Warm, 0.4f * warm);
        return asked.folded ? SleepingFolds.Weathered(hide, b) : Color.Lerp(hide, Crease, Drawn(b));
    }

    static float Drawn(Vector2 b)
    {
        float dark = Mathf.Max(0.9f * Ridge(Mouth, b, 1.1f), Ridge(Lid, b, 0.9f));
        foreach (var (line, _, half) in creases) dark = Mathf.Max(dark, 0.55f * Ridge(line, b, half * 0.7f));
        return dark;
    }

    public static Color Skin(IslandRecipe asked, Vector2 p, bool wet)
    {
        var c = Painted(asked, p);
        c = new Color(c.r * SkinPale, c.g * SkinPale * 1.02f, c.b * SkinPale * 1.08f, 1f);
        if (!wet) return c;
        var b = OnTheBody(asked, p);
        return Color.Lerp(c * 0.5f, Crust, EasedShare.Smooth(0.5f + TestGround.Noise(b.x / 2.1f, b.y / 2.1f, 8537)) * 0.55f);
    }

    public const float SkinPale = 1.3f;
    public static readonly Color Waterline = new(0.4f, 0.4f, 0.385f);
    static readonly Color Crust = new(0.6f, 0.58f, 0.52f);

    public const float BareFrom = 0.1f, OnTheFace = 0.75f, WarmFrom = 0.55f, WarmOver = 0.1f;
    static readonly Color Deep = new(0.35f, 0.355f, 0.36f), Pale = new(0.5f, 0.495f, 0.485f), Warm = new(0.53f, 0.47f, 0.445f), Crease = new(0.2f, 0.19f, 0.19f);

    static readonly Lazy<Shores> shores = new(() => new Shores());

    sealed class Shores
    {
        const int Wide = (int)(Span / Cell) + 1;
        readonly float[] off = new float[Wide * Wide];

        public Shores()
        {
            var dry = new bool[off.Length];
            for (int j = 0; j < Wide; j++)
                for (int i = 0; i < Wide; i++) dry[j * Wide + i] = Hide(new Vector2(i, j) * Cell) > 0f;
            float[] toWater = Far(dry, false), toLand = Far(dry, true);
            for (int c = 0; c < off.Length; c++) off[c] = (dry[c] ? toWater[c] - 0.5f : 0.5f - toLand[c]) * Cell;
        }

        static float[] Far(bool[] dry, bool from)
        {
            var far = new float[dry.Length];
            for (int c = 0; c < far.Length; c++) far[c] = dry[c] == from ? 0f : 1e6f;
            for (int pass = 0; pass < 2; pass++)
                for (int n = 0; n < far.Length; n++)
                {
                    int c = pass == 0 ? n : far.Length - 1 - n, back = pass == 0 ? -1 : 1, x = c % Wide, y = c / Wide;
                    void By(int dx, int dy, float step)
                    {
                        if (x + dx >= 0 && x + dx < Wide && y + dy >= 0 && y + dy < Wide) far[c] = Mathf.Min(far[c], far[(y + dy) * Wide + x + dx] + step);
                    }
                    By(back, 0, 1f);
                    By(0, back, 1f);
                    By(back, back, 1.4142f);
                    By(-back, back, 1.4142f);
                }
            return far;
        }

        public float At(Vector2 b)
        {
            var held = new Vector2(Mathf.Clamp(b.x, 0f, Span - 0.01f), Mathf.Clamp(b.y, 0f, Span - 0.01f));
            int i = (int)(held.x / Cell), j = (int)(held.y / Cell);
            float u = held.x / Cell - i, v = held.y / Cell - j;
            int c = j * Wide + i;
            return Mathf.Lerp(Mathf.Lerp(off[c], off[c + 1], u), Mathf.Lerp(off[c + Wide], off[c + Wide + 1], u), v) - Vector2.Distance(b, held);
        }
    }
}
