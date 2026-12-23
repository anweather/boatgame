using System;
using System.Linq;
using UnityEngine;

// The giant landing's test ground (docs/design/studies/city-from-ground/quarters/giant/): a 600 m square of sea holding one sleeping giant, hand-shaped from its own limbs and no seed: the great head lying to the west with its eye shut, the nape dipping behind it round the blowhole, the shoulder and the long back with its knobs, the tail curled round to the south, one arm stretched out into the sea in the lee of the jaw, its five fingers in the water, and a hind limb. Its cover: grey cracked hide, weed combed down the back, pale old scars, barnacle crust where the sea washes it, hide polished pale where feet go. Nothing on it is cut or levelled.
public sealed class GiantLandingGround : ITestGround
{
    public const string BareKey = "giant-landing-bare";
    public const float Span = 600f, MarketHigh = 17.6f, BrowHigh = 37f;
    public static readonly Vector2 Blowhole = new(207f, 291f), Brow = new(129f, 266f), Eye = new(112f, 234.5f), Lap = new(299f, 256f);

    readonly struct Limb
    {
        public readonly Vector2 at;
        public readonly float wide, high, square;

        public Limb(float x, float z, float wide, float high, float square = 2.3f)
        {
            this.square = square;
            at = new Vector2(x, z);
            this.wide = wide;
            this.high = high;
        }
    }

    static readonly Limb[] BodyFrom =
    {
        new(40f, 250f, 21f, 12.5f, 3f), new(58f, 256f, 31f, 14f, 3.3f), new(76f, 263f, 40f, 15f, 3.5f), new(94f, 270f, 47f, 19f, 3.7f), new(111f, 276f, 53f, 34f, 3.8f), new(130f, 279f, 59f, 38.6f, 3.8f), new(152f, 285f, 58f, 36f, 3.6f), new(178f, 292f, 57f, 27f, 2.7f), new(207f, 297f, 66f, 18f, 2.5f), new(234f, 302f, 82f, 21f), new(264f, 306f, 98f, 27f),
        new(306f, 309f, 104f, 28f), new(356f, 310f, 102f, 27f), new(412f, 304f, 88f, 23f), new(462f, 284f, 62f, 16f), new(502f, 250f, 38f, 12f), new(522f, 208f, 25f, 9.5f), new(516f, 166f, 18f, 8f), new(490f, 136f, 14f, 7f), new(462f, 120f, 12f, 5f),
    };

    static readonly Limb[] ArmFrom = { new(262f, 276f, 44f, 23f), new(268f, 246f, 38f, 17f), new(272f, 216f, 31f, 12.4f), new(277f, 190f, 26f, 8.8f), new(283f, 166f, 24f, 6.2f), new(289f, 144f, 29f, 4.8f), new(291f, 130f, 27f, 4.2f) };

    static readonly Limb[][] Fingers =
    {
        new Limb[] { new(276f, 140f, 11f, 4.1f), new(266f, 120f, 7.6f, 3.2f), new(262f, 107f, 5.6f, 2.2f) },
        new Limb[] { new(284f, 132f, 11f, 4.3f), new(279f, 108f, 8f, 3.4f), new(277f, 92f, 5.8f, 2.4f) },
        new Limb[] { new(292f, 130f, 11f, 4.3f), new(294f, 104f, 8.2f, 3.5f), new(294f, 87f, 6f, 2.5f) },
        new Limb[] { new(300f, 133f, 11f, 4.2f), new(309f, 109f, 7.8f, 3.3f), new(313f, 94f, 5.8f, 2.3f) },
        new Limb[] { new(306f, 144f, 10f, 3.9f), new(322f, 128f, 7f, 2.9f), new(331f, 118f, 5f, 2f) },
    };

    static readonly Limb[] HindFrom = { new(424f, 262f, 36f, 15f), new(434f, 232f, 26f, 9f), new(452f, 206f, 21f, 5f), new(474f, 190f, 17f, 3f) };

    static readonly Limb[] body = Laid(BodyFrom, 14), arm = Laid(ArmFrom, 10), hind = Laid(HindFrom, 10);
    static readonly Limb[][] fingers = Array.ConvertAll(Fingers, f => Laid(f, 10));

    public static readonly Vector2[] Spine = Array.ConvertAll(body, l => l.at);
    public static readonly Vector2[] Fold = Curved(new(268f, 221f), new(258f, 228f), new(247f, 237f), new(238f, 247f), new(231f, 259f), new(222f, 270f), new(215f, 281f));
    public static readonly Vector2[] Tendon = Curved(new(197f, 291f), new(189f, 293f), new(179f, 294f), new(169f, 289f), new(161f, 279f), new(156f, 269f), new(153.5f, 266f));
    public static readonly Vector2[] Mouth = Curved(new(20f, 246f), new(29f, 235.5f), new(44f, 230.5f), new(62f, 229f), new(79f, 229.5f), new(94f, 228.5f), new(112f, 225.3f), new(130f, 225.5f), new(146f, 231f), new(154f, 240f));
    public static readonly Vector2[] Lid = Curved(new(94f, 238.5f), new(100f, 234.4f), new(108f, 231.7f), new(117f, 231.4f), new(125f, 233.6f), new(131f, 238.2f));
    static readonly Vector2[] browRidge = Curved(new(87f, 241f), new(95f, 245f), new(110f, 245.6f), new(126f, 245.5f), new(139f, 243f));

    static readonly (Vector2[] line, float deep, float half)[] creases =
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

    public static readonly (Vector2[] line, float half)[] Scars =
    {
        (Curved(new(326f, 226f), new(336f, 243f), new(350f, 262f), new(368f, 282f)), 1.9f),
        (Curved(new(337f, 222f), new(347f, 240f), new(361f, 258f), new(380f, 277f)), 2.4f),
        (Curved(new(350f, 220f), new(359f, 237f), new(373f, 254f), new(390f, 268f)), 1.6f),
        (Curved(new(60f, 258f), new(66f, 246f), new(69f, 238f), new(77f, 229f)), 1.2f),
        (Curved(new(148f, 262f), new(154f, 250f), new(152f, 238f)), 1.1f),
        (Curved(new(258f, 196f), new(268f, 190f), new(281f, 189f), new(294f, 193f)), 0.7f),
        (Curved(new(421f, 215f), new(423f, 250f), new(424f, 290f), new(423f, 330f)), 0.8f),
        (Curved(new(320f, 270f), new(321f, 290f), new(321f, 330f)), 0.7f),
    };

    static Vector2[] Curved(params Vector2[] p) => SettlementSums.Curve(p, 6);

    static Limb[] Laid(Limb[] p, int each)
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

    static float Over(Limb[] limb, Vector2 p)
    {
        float best = -30f;
        foreach (var l in limb)
        {
            float off = (p - l.at).sqrMagnitude / (l.wide * l.wide);
            if (off < 9f) best = Mathf.Max(best, l.high * (1f - Mathf.Pow(off, 0.5f * l.square)));
        }
        return best;
    }

    static float Joined(float a, float b, float soft)
    {
        float share = Mathf.Clamp01(0.5f + 0.5f * (a - b) / soft);
        return Mathf.Lerp(b, a, share) + soft * share * (1f - share);
    }

    static float Smooth(float v)
    {
        v = Mathf.Clamp01(v);
        return v * v * (3f - 2f * v);
    }

    static float Mound(Vector2 p, Vector2 at, float across, float along) => Mathf.Exp(-((p.x - at.x) * (p.x - at.x) / (across * across) + (p.y - at.y) * (p.y - at.y) / (along * along)));

    static readonly Lazy<float[]> grid = new(() =>
    {
        int n = (int)Span + 1;
        var h = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) h[j * n + i] = Shaped(new Vector2(i, j));
        });
        return h;
    });

    public static float HeightAt(float x, float z)
    {
        int n = (int)Span + 1;
        x = Mathf.Clamp(x, 0f, Span - 0.001f);
        z = Mathf.Clamp(z, 0f, Span - 0.001f);
        int i = (int)x, j = (int)z;
        float u = x - i, v = z - j;
        var h = grid.Value;
        return Mathf.Lerp(Mathf.Lerp(h[j * n + i], h[j * n + i + 1], u), Mathf.Lerp(h[(j + 1) * n + i], h[(j + 1) * n + i + 1], u), v);
    }

    static float Shaped(Vector2 p)
    {
        float h = Joined(Over(body, p), Over(arm, p), 3f);
        float hand = -30f;
        foreach (var f in fingers) hand = Mathf.Max(hand, Over(f, p));
        h = Joined(Joined(h, hand, 0.7f), Over(hind, p), 2.5f);
        if (h < -14f) return -11f;
        float dry = Smooth((h + 1f) / 3f);
        for (int k = 144; k < body.Length - 6; k += 5)
        {
            var l = body[k];
            float size = l.wide / 100f, tall = (k % 2 == 0 ? 2.3f : 1.9f) * Mathf.Lerp(0.5f, 1f, size);
            h += tall * dry * Mathf.Exp(-Mathf.Pow(Vector2.Distance(l.at, p) / (2.2f + 1.9f * size), 3f));
        }
        h += dry * (2.6f * Mound(p, Eye + new Vector2(0f, 0.5f), 15f, 5f) + 2.6f * Ridge(browRidge, p, 3f) - 1f * Ridge(Lid, p, 1f));
        h -= dry * 1.5f * Ridge(Mouth, p, 1.5f);
        foreach (var (line, deep, half) in creases) h -= dry * deep * Ridge(line, p, half);
        h = Mathf.Lerp(h, BrowHigh, 0.94f * Smooth(1.6f - new Vector2((p.x - Brow.x) / 19f, (p.y - Brow.y) / 8f).magnitude));
        float well = Vector2.Distance(p, Blowhole);
        h = Mathf.Lerp(h, MarketHigh, 0.94f * Smooth((37f - well) / 24f));
        h = Mathf.Lerp(h, HighAt(Lap), 0.85f * Smooth((10.5f - Vector2.Distance(p, Lap)) / 6f));
        float beside = SettlementSums.Nearest(Tendon, p, out float left);
        if (beside < 14f) h = Mathf.Lerp(h, Mathf.Lerp(BrowHigh - 0.1f, MarketHigh + 0.4f, Mathf.Clamp01(left / 55f)), 0.95f * Smooth((13f - beside) / 10f));
        h += 0.5f * Mathf.Exp(-Mathf.Pow((well - 4.2f) / 1.1f, 2f)) - 2.4f * Smooth((3.6f - well) / 1.6f);
        h -= dry * 2.7f * FoldDeep(p);
        return Mathf.Max(-11f, h + dry * (0.4f * TestGround.Noise(p.x / 24f, p.y / 24f, 8501) + 0.12f * TestGround.Noise(p.x / 7f, p.y / 7f, 8502)));
    }

    static float HighAt(Vector2 p) => Joined(Over(body, p), Over(arm, p), 3f);

    static float FoldDeep(Vector2 p)
    {
        float off = SettlementSums.Nearest(Fold, p, out _), ends = Mathf.Min(Vector2.Distance(p, Fold[0]), Vector2.Distance(p, Fold[^1]));
        return off > 9f ? 0f : Mathf.Exp(-Mathf.Pow(off / 3.6f, 2.4f)) * Smooth((ends - 2f) / 12f);
    }

    static float Ridge(Vector2[] line, Vector2 p, float half)
    {
        float off = SettlementSums.Nearest(line, p, out _);
        return off > 3f * half ? 0f : Mathf.Exp(-off * off / (half * half));
    }

    static float Cracked(float x, float z, float cell, int salt)
    {
        x += 0.35f * cell * TestGround.Noise(x / cell, z / cell, salt + 5);
        z += 0.35f * cell * TestGround.Noise(x / cell, z / cell, salt + 6);
        int i = Mathf.FloorToInt(x / cell), j = Mathf.FloorToInt(z / cell);
        float near = 9f, next = 9f;
        for (int a = i - 1; a <= i + 1; a++)
            for (int b = j - 1; b <= j + 1; b++)
            {
                float dx = a + 0.5f + 0.42f * TestGround.Hash(a, b, salt) - x / cell, dz = b + 0.5f + 0.42f * TestGround.Hash(a, b, salt + 1) - z / cell, d = dx * dx + dz * dz;
                if (d < near) (near, next) = (d, near);
                else if (d < next) next = d;
            }
        return Mathf.Clamp01(1f - (Mathf.Sqrt(next) - Mathf.Sqrt(near)) / 0.17f);
    }

    readonly Func<float, float, float> worn;
    readonly Func<Vector2, float, bool> clear;

    public GiantLandingGround(Func<float, float, float> worn = null, Func<Vector2, float, bool> clear = null)
    {
        this.worn = worn;
        this.clear = clear;
    }

    public string Key => BareKey;
    public float Size => Span;
    public float Water => 0f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;

    public static readonly TestPalette Colours = new(new Color(0.3f, 0.37f, 0.23f), new Color(0.45f, 0.46f, 0.31f), new Color(0.55f, 0.5f, 0.36f), new Color(0.55f, 0.51f, 0.47f), new Color(0.225f, 0.215f, 0.21f), new Color(0.47f, 0.455f, 0.44f), new Color(0.3f, 0.33f, 0.31f),
        new Color(0.385f, 0.38f, 0.385f), new Color(0.62f, 0.555f, 0.535f), new Color(0.6f, 0.575f, 0.51f));

    public TestPalette Palette => Colours;

    public float Height(float x, float z)
    {
        float h = HeightAt(x, z);
        return h < -0.5f ? h : h + 0.04f - 0.045f * Cracked(x, z, 0.9f, 8511) - 0.09f * Cracked(x, z, 4.6f, 8521);
    }

    static float OnFace(float x) => Smooth((166f - x) / 14f);

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        if (height < -0.35f) return new TestLook(0.75f, 0.15f, 0f, 0f, 0f, sand: 0.1f);
        var p = new Vector2(x, z);
        float broken = TestGround.Noise(x / 4f, z / 4f, 8531), broad = TestGround.Noise(x / 19f, z / 26f, 8532), streak = TestGround.Noise(x / 1.6f, z / 9f, 8533), fine = TestGround.Noise(x / 0.5f, z / 0.5f, 8534);
        float crust = Mathf.Clamp01((1.35f + 0.7f * broken - height) / 0.6f) * (0.8f + 0.2f * fine);
        float scar = 0f;
        foreach (var (line, half) in Scars)
        {
            float off = SettlementSums.Nearest(line, p, out float end);
            if (off < half * 1.6f) scar = Mathf.Max(scar, Smooth((half * (1f + 0.3f * broken) - off) / (0.45f * half)) * 0.85f);
        }
        float dark = 0.95f * Ridge(Mouth, p, 0.95f) + Ridge(Lid, p, 0.7f) + 0.4f * FoldDeep(p);
        foreach (var (line, _, half) in creases) dark = Mathf.Max(dark, 0.6f * Ridge(line, p, half * 0.6f));
        float cheek = OnFace(x) * Smooth((262f - z) / 16f);
        float weed = Smooth(0.72f + 0.85f * broad + 0.35f * streak + 0.2f * broken - 0.95f * slope - 0.9f * cheek - 0.35f * OnFace(x)) * Smooth((height - 1.4f) / 2.5f) * (1f - scar) * (1f - Mathf.Clamp01(dark * 1.4f));
        float wear = worn == null ? 0f : Mathf.Clamp01(worn(x, z) * (1f + 0.25f * TestGround.Noise(x / 0.9f, z / 0.9f, 8535)));
        weed *= 1f - wear;
        float bare = 1f - weed, cracks = Mathf.Max(0.75f * Cracked(x, z, 0.9f, 8511) * (1f - 0.55f * wear), 0.85f * Cracked(x, z, 4.6f, 8521)) * (1f - 0.7f * scar);
        float wet = bare * Mathf.Clamp01(Mathf.Max(dark, 0.62f * cracks)), left = bare - wet;
        float sand = left * crust, pale = (left - sand) * scar, trod = (left - sand - pale) * wear * 0.85f, rest = left - sand - pale - trod, plate = rest * Mathf.Clamp01(0.45f + 0.9f * TestGround.Noise(x / 5.5f, z / 5.5f, 8536) + 0.25f * fine);
        float lid = rest * 0.55f * Smooth(1.5f - 1.25f * new Vector2((x - Eye.x - 0.5f) / 17f, (z - Eye.y - 0.8f) / 5.2f).magnitude);
        plate = Mathf.Min(plate, rest - lid);
        pale += lid;
        rest -= lid;
        return new TestLook(0f, wet, plate, trod, Mathf.Clamp01(0.45f + 0.7f * broad + 0.35f * broken), 0.15f + 0.3f * Mathf.Clamp01(streak), rest - plate, pale, sand);
    }

    public TestGroundScatter Scatter()
    {
        var s = new TestGroundScatter();
        for (int i = 14; i < 160; i++)
            for (int j = 60; j < 118; j++)
            {
                var p = new Vector2((i + 0.5f + 0.45f * TestGround.Hash(i, j, 8541)) * 3.4f, (j + 0.5f + 0.45f * TestGround.Hash(i, j, 8542)) * 3.4f);
                float h = Height(p.x, p.y);
                if (h < 4f || TestGrounds.Slope(this, p.x, p.y) > 0.75f || p.x < 186f && p.y < 330f) continue;
                float thick = 0.5f + 0.5f * TestGround.Noise(p.x / 15f, p.y / 15f, 8543) - (p.y < 312f ? 0.45f : 0.1f), roll = 0.5f + 0.5f * TestGround.Hash(i, j, 8544);
                if (roll > 1.5f * thick - 0.45f || clear != null && !clear(p, 2.2f)) continue;
                float high = Mathf.Lerp(0.9f, 3f, 0.5f + 0.5f * TestGround.Hash(i, j, 8545));
                s.trees.Add(new TestTree(new Vector3(p.x, h, p.y), high, high * 1.3f, 0.08f, 0f, 6f * roll, 0.35f * TestGround.Hash(i, j, 8546), TestTreeKind.Shrub, TestSpecies.Gorse, 0f));
            }
        return s;
    }

    static readonly Lazy<GiantLandingPlan> plan = new(() => GiantLanding.Make(Site));
    static readonly Lazy<GiantTown> town = new(() => new GiantTown(Plan, TestGroundVillages.Plan(GiantLanding.Key)));

    public static ISettlementGround Site => new TestSettlementGround(new GiantLandingGround(), HeightAt, new SiteMarks().Point(GiantLanding.BlowholeMark, Blowhole).Line(GiantLanding.FoldMark, Fold).Line(GiantLanding.TendonMark, Tendon));
    public static GiantLandingPlan Plan => plan.Value;

    public static readonly MadePlace[] Places =
    {
        new(GiantLanding.Key, () => GiantLanding.Settlement(Plan), Drawn, new PlaceKit(GiantLandingKit.Kinds, GiantLandingKit.Make, GiantLandingKit.Said, GiantLandingKit.Features) { alone = h => (GiantLanding.FloorOver(h.kit), 0f) })
        {
            people = () => Plan.buildings.Select(b => GiantHousehold.Of(b.household.name)).Where(h => h != null).Sum(h => h.People),
            folk = hour => town.Value.Folk(hour),
            glows = new PlaceGlow[] { new(CityLooks.PearlLit, 0.62f), new(CityLooks.Ember, 0.1f, burns: true) },
            alive = GiantAlive.At,
            heights = () => Plan.ways.Where(w => w.kind != GiantWay.Door).Select(w => (w.name, w.line.Select(p => new Vector3(p.x, TestGrounds.Of(GiantLanding.Key).Height(p.x, p.y), p.y)).ToArray(), w.half)),
        },
    };

    public static ITestGround Drawn() => new WorkedGround(GiantLanding.Key, new GiantLandingGround(Trodden, (q, room) => Plan.Off(q) > room && Plan.OffWalls(q) > room && Plan.OffRopes(q) > 0.8f * room), _ => Array.Empty<EarthPad>(), null, (_, h) => QuarterPieces.Village(TestGroundVillages.Plan(GiantLanding.Key), h, GiantLanding.Key));

    static readonly Lazy<WornLines> trod = new(() => new WornLines(Plan.ways.Where(w => w.kind != GiantWay.Quay).Select(w => (w.line, w.half * 0.8f))));

    static float Trodden(float x, float z)
    {
        float well = Vector2.Distance(new Vector2(x, z), Blowhole), market = Mathf.Clamp01((GiantLanding.MarketReach - well + 1.5f * TestGround.Noise(x / 3f, z / 3f, 8621)) / 2f) * Mathf.Clamp01((well - 3.4f) / 0.8f);
        return Mathf.Max(trod.Value.Worn(x, z), 0.9f * market);
    }
}
