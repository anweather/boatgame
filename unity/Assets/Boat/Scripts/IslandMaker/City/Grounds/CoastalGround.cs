using UnityEngine;

// The coastal test ground (C143's biome grounds, the user 2026-12-08: "island/coastal"): a cove 400 m square between two rocky headlands whose sea cliffs stand on a wave-cut platform with tide pools and a sea stack, softening to old grassed cliffs where sand and land lie at their foot; a sand beach curved tight in the west headland's lee and straighter to the east, its foreshore rising to a berm, marram on the foredune behind and dune grass on the older dunes, a damp slack between; a stream from the hills behind running in its valley across the flat land, deflected east behind the dunes by the drift and breaking out over the beach, where its gravel and the east cliff's fall make a stretch of shingle; the hills rained on until gullies cut them; a worn path from the flat by the stream through the dunes to the sand. The sea lies at the water level, 0. Every number is chosen by hand and every unevenness is a fixed hash of the place, never a seed. Metres, x east and z north from its south-west corner.
public static class CoastalGround
{
    public const float Size = 400f, Water = 0f, Backland = 4f;
    public const float Foreshore = 16f, Berm = 1.9f, ShingleCrest = 3f, PlatformTop = 0.45f, PlatformFall = 0.018f;
    public const float Walkable = 0.8f, StripWanted = 24f;
    public static readonly Vector2 Site = new(187f, 236f);
    public const float SiteHalf = 14f;
    public static readonly Vector2 Stack = new(126f, 6f);
    public static readonly Vector2 WindFrom = new Vector2(-0.6f, -0.8f).normalized;

    public static readonly Vector2[] ShoreControl =
    {
        new(-300f, 262f), new(-60f, 258f), new(26f, 234f), new(80f, 168f), new(112f, 136f), new(134f, 115f), new(165f, 102f),
        new(200f, 97f), new(236f, 99f), new(266f, 105f), new(292f, 114f), new(318f, 126f), new(342f, 158f), new(388f, 246f),
        new(460f, 258f), new(700f, 262f),
    };

    public const int CoveFrom = 2, CoveTo = 13, EndFrom = 3, EndTo = 12;

    public static readonly Vector2[] WestAxis = { new(-40f, 320f), new(20f, 240f), new(52f, 166f), new(76f, 96f), new(108f, 38f) };
    public static readonly float[] WestHalf = { 44f, 40f, 34f, 27f, 22f };
    public static readonly float[] WestTop = { 27f, 25f, 22f, 19f, 16f };

    public static readonly Vector2[] EastAxis = { new(440f, 320f), new(386f, 240f), new(350f, 166f), new(325f, 96f), new(292f, 40f) };
    public static readonly float[] EastHalf = { 46f, 42f, 30f, 25f, 22f };
    public static readonly float[] EastTop = { 31f, 29f, 25f, 21f, 18f };

    public static readonly (Vector2 at, float surface, float half, float bank, float valley)[] StreamControl =
    {
        (new Vector2(190f, 440f), 19f, 1.3f, 1.1f, 0.4f),
        (new Vector2(186f, 380f), 14.5f, 1.4f, 1.1f, 0.38f),
        (new Vector2(194f, 318f), 9.6f, 1.6f, 1f, 0.32f),
        (new Vector2(204f, 268f), 5.6f, 1.8f, 0.9f, 0.2f),
        (new Vector2(214f, 236f), 3.55f, 2f, 0.75f, 0.12f),
        (new Vector2(232f, 212f), 3.05f, 2.1f, 0.7f, 0.1f),
        (new Vector2(250f, 194f), 2.7f, 2.2f, 0.7f, 0.12f),
        (new Vector2(263f, 178f), 2.25f, 2.3f, 0.6f, 0.18f),
        (new Vector2(262f, 160f), 1.75f, 2.6f, 0.5f, 0.22f),
        (new Vector2(271f, 143f), 1.15f, 2.9f, 0.45f, 0.25f),
        (new Vector2(280f, 127f), 0.45f, 3.6f, 0.3f, 0.3f),
        (new Vector2(282f, 111f), 0.05f, 4.4f, 0.15f, 0.3f),
        (new Vector2(277f, 88f), -0.6f, 5.5f, 0.1f, 0.3f),
    };

    public static readonly Vector2[] PathControl = { new(199f, 218f), new(206f, 210f), new(218f, 192f), new(232f, 176f), new(238f, 156f), new(236f, 138f), new(232f, 124f) };

    public static readonly (float wave, float rise, int salt)[] Hollows = { (85f, 4.2f, 645), (36f, 1.6f, 648) };

    public const float ErodeFromZ = 20f, ErodeCell = 1f, MostCut = 2.4f, ErodeAbove = 5f;
    public const int ErodeWide = 401, ErodeLong = 381, Rains = 60000;

    static readonly CoastalLine shore = new(ShoreControl, 12, 130f);
    static readonly CoastalLine west = new(WestAxis, 10, 80f);
    static readonly CoastalLine east = new(EastAxis, 10, 80f);
    static readonly CoastalLine stream = new(System.Array.ConvertAll(StreamControl, c => c.at), 12, 70f);
    internal static readonly CoastalLine path = new(PathControl, 8, 6f);
    static readonly float coveFrom = shore.AlongOf(CoveFrom), coveTo = shore.AlongOf(CoveTo), endFrom = shore.AlongOf(EndFrom), endTo = shore.AlongOf(EndTo);
    public static Vector2[] StreamLine => stream.points;

    public static float Height(float x, float z) => At(x, z).height;

    public static CoastalPoint At(float x, float z)
    {
        var p = Shaped(x, z);
        float h = p.height;
        var part = p.part;
        if (part != CoastalPart.Sea && part != CoastalPart.Platform && part != CoastalPart.Stream) h += Gullied(x, z);
        float water = p.water;
        if (part == CoastalPart.Platform && Pool(x, z, out float surface, out float bottom))
        {
            h = Mathf.Min(h, bottom);
            water = Mathf.Max(water, surface);
        }
        return new CoastalPoint(h, p.shore, p.along, p.edge, p.exposure, water, p.fromStream, p.streamHalf, part);
    }

    public static CoastalPoint Shaped(float x, float z)
    {
        var (sFrom, sSide, sAlong) = shore.Near(x, z);
        float s = sFrom * sSide;
        float past = Ease(Mathf.Clamp01((sAlong - endTo) / 40f)) + Ease(Mathf.Clamp01((endFrom - sAlong) / 40f));
        s += 80f * past * Ease(Mathf.Clamp01(s / 6f));
        float beachy = Ease(Mathf.Clamp01((sAlong - coveFrom + 30f) / 30f)) * Ease(Mathf.Clamp01((coveTo + 30f - sAlong) / 30f));
        var part = CoastalPart.Land;
        float h = Coast(x, z, s, sAlong, beachy, ref part);

        float water = float.NegativeInfinity, fromStream = float.MaxValue, half = 0f, channel = float.MaxValue;
        (part, h, water, fromStream, half, channel) = StreamCut(x, z, part, h, water, fromStream, half, channel);

        h = PathWorn(x, z, s, part, h);

        float exposure = 1f - Ease(Mathf.Clamp01((h - 0.8f) / 3f));
        float edge = float.MaxValue;
        foreach (var (line, halves, tops, salt) in Headlands)
        {
            var (d, side, a) = line.Near(x, z);
            if (d > 120f) continue;
            float k = a / line.Length * (halves.Length - 1);
            int i = Mathf.Min((int)k, halves.Length - 2);
            float f = k - i;
            float geo = Mathf.Max(0f, TestGround.Noise(a / 13f + 0.3f * TestGround.Noise(x / 9f, z / 9f, salt + 22), side * 7f, salt + 20) - 0.42f) * Mathf.Lerp(26f, 18f, Mathf.Clamp01(d / 30f)) * Ease(Mathf.Clamp01(a / line.Length * 1.6f - 0.2f));
            float broad = Mathf.Lerp(halves[i], halves[i + 1], f);
            float w = broad + 7f * TestGround.Noise(x / 26f, z / 26f, salt) + 2.6f * TestGround.Noise(x / 8f, z / 8f, salt + 1) - Mathf.Min(geo, 0.3f * broad);
            float e = d - w;
            edge = Mathf.Min(edge, e);
            float top = Mathf.Lerp(tops[i], tops[i + 1], f) + 3.5f * TestGround.Noise(x / 75f, z / 75f, salt + 6) + 1.5f * TestGround.Noise(x / 40f, z / 40f, salt + 2) + 0.5f * TestGround.Noise(x / 13f, z / 13f, salt + 3);
            if (e >= 0f)
            {
                float plat = Platform(x, z, e, salt);
                if (plat > h)
                {
                    h = plat;
                    part = plat > Water - 0.6f ? CoastalPart.Platform : CoastalPart.Sea;
                }
                continue;
            }
            float run = Mathf.Lerp(20f, 3.2f, exposure) * (0.8f + 0.4f * (TestGround.Noise(x / 17f, z / 17f, salt + 4) * 0.5f + 0.5f));
            float upper = top - 2.6f * (1f - Ease(Mathf.Clamp01(-e / 28f)));
            float foot = Mathf.Max(h, PlatformTop + Talus(x, z, 0f, salt) * exposure);
            float c;
            CoastalPart made;
            upper += Ease(Mathf.Clamp01(-e / 20f)) * (0.9f * TestGround.Noise(x / 24f, z / 24f, salt + 7) + 0.35f * TestGround.Noise(x / 7f, z / 7f, salt + 8));
            if (e <= -run)
            {
                c = upper;
                made = CoastalPart.Top;
            }
            else
            {
                float t = (e + run) / run;
                float sharp = Mathf.Clamp01(t + 0.07f * TestGround.Noise(x / 9f, z / 9f, salt + 5));
                float soft = Ease(t);
                c = upper + (foot - upper) * Mathf.Lerp(soft, sharp, exposure);
                made = CoastalPart.Face;
            }
            if (c > h)
            {
                h = c;
                part = made;
            }
        }

        if (part == CoastalPart.Platform && channel < h)
        {
            h = channel;
            part = CoastalPart.Stream;
        }

        (part, h) = StackRisen(x, z, part, h);

        if (h < Water && water < Water) water = Water;
        if (h < Water && part != CoastalPart.Platform) part = CoastalPart.Sea;
        return new CoastalPoint(h, s, sAlong, edge, exposure, water, fromStream, half, part);
    }

    static (CoastalPart part, float h, float water, float fromStream, float half, float channel) StreamCut(float x, float z, CoastalPart part, float h, float water, float fromStream, float half, float channel)
    {
        var (stFrom, _, stAlong) = stream.Near(x, z);
        if (stFrom < 70f)
        {
            var (surface, sHalf, bank, valley) = StreamAt(stAlong);
            fromStream = stFrom + 0.8f * TestGround.Noise(x / 11f, z / 11f, 611);
            fromStream = Mathf.Max(0f, fromStream);
            half = sHalf + 0.4f * TestGround.Noise(x / 4f, z / 4f, 613);
            float g = fromStream - half;
            float cut;
            if (g < 0f)
            {
                float depth = Mathf.Lerp(0.18f, 0.4f, Mathf.Clamp01((surface - 0.3f) / 3f)) * (0.8f + 0.2f * TestGround.Noise(x / 3f, z / 3f, 617));
                cut = surface - depth * (1f - (fromStream / half) * (fromStream / half));
            }
            else cut = surface + bank * Ease(Mathf.Clamp01(g / 1.4f)) + Mathf.Max(0f, g - 1.4f) * valley;
            if (g < 1f) channel = cut;
            if (cut < h)
            {
                h = cut;
                if (g < 0.6f) part = CoastalPart.Stream;
            }
            if (g < 1.2f) water = surface;
        }
        return (part, h, water, fromStream, half, channel);
    }

    static float PathWorn(float x, float z, float s, CoastalPart part, float h)
    {
        if (part == CoastalPart.Dune || part == CoastalPart.Land || part == CoastalPart.Beach)
        {
            var (pFrom, _, _) = path.Near(x, z);
            float wide = 0.9f + 0.3f * TestGround.Noise(x / 6f, z / 6f, 621);
            if (pFrom < wide + 1.2f && s > Foreshore + 4f)
            {
                float worn = part == CoastalPart.Dune ? 0.45f : 0.12f;
                h -= worn * (1f - Ease(Mathf.Clamp01((pFrom - wide) / 1.2f)));
            }
        }
        return h;
    }

    static (CoastalPart part, float h) StackRisen(float x, float z, CoastalPart part, float h)
    {
        float sr = Vector2.Distance(new Vector2(x, z), Stack) / (5.5f + 1.2f * TestGround.Noise(x / 3f, z / 3f, 631));
        if (sr < 1.4f)
        {
            float stackTop = 12.5f + 0.8f * TestGround.Noise(x / 2.5f, z / 2.5f, 633);
            float c = sr < 1f ? stackTop * (1f - Mathf.Pow(sr, 8f)) + PlatformTop * Mathf.Pow(sr, 8f) : PlatformTop + 0.9f * (1.4f - sr);
            if (c > h)
            {
                h = c;
                part = sr < 1f ? CoastalPart.Stack : CoastalPart.Platform;
            }
        }
        return (part, h);
    }

    static readonly (CoastalLine line, float[] halves, float[] tops, int salt)[] Headlands = { (west, WestHalf, WestTop, 700), (east, EastHalf, EastTop, 720) };

    public static float Platform(float x, float z, float e, int salt)
    {
        float wide = 24f + 15f * TestGround.Noise(x / 45f, z / 45f, salt + 9) + 6f * TestGround.Noise(x / 13f, z / 13f, salt + 15);
        var strike = new Vector2(0.86f, 0.5f);
        float across = (-strike.y * x + strike.x * z) / 2.6f, alongStrike = (strike.x * x + strike.y * z) / 21f;
        float bedding = 0.13f * Mathf.Abs(TestGround.Noise(across + 0.6f * TestGround.Noise(alongStrike, across * 0.2f, salt + 11), alongStrike, salt + 10)) - 0.05f;
        float rough = 0.06f * TestGround.Noise(x / 1.3f, z / 1.3f, salt + 12);
        float joint = (strike.x * x + strike.y * z) / 11f + 0.5f * TestGround.Noise(x / 17f, z / 17f, salt + 16);
        float line = Mathf.Abs(TestGround.Noise(joint, (-strike.y * x + strike.x * z) / 40f, salt + 17));
        float width = 0.05f + 0.04f * TestGround.Noise(x / 9f, z / 9f, salt + 18);
        float channel = (1f - Ease(Mathf.Clamp01(line / width))) * Ease(Mathf.Clamp01((e - 1.5f) / 4f)) * (0.7f + 0.3f * TestGround.Noise(x / 5f, z / 5f, salt + 19));
        float top = PlatformTop - PlatformFall * e + bedding + rough + Talus(x, z, e, salt) - 0.9f * channel;
        if (e <= wide) return top;
        return Mathf.Lerp(top, -2.8f, Ease(Mathf.Clamp01((e - wide) / 4f)));
    }

    public static float Talus(float x, float z, float e, int salt)
    {
        float fallen = Mathf.Clamp01(0.4f + 1.3f * TestGround.Noise(x / 14f, z / 14f, salt + 13));
        return 1.4f * fallen * Mathf.Exp(-e / 3.2f) * (0.8f + 0.3f * TestGround.Noise(x / 2f, z / 2f, salt + 14));
    }

    public static bool Pool(float x, float z, out float surface, out float bottom)
    {
        surface = float.NegativeInfinity;
        bottom = float.MaxValue;
        const float cell = 7f;
        int ci = Mathf.FloorToInt(x / cell), cj = Mathf.FloorToInt(z / cell);
        bool any = false;
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                int i = ci + di, j = cj + dj;
                if (TestGround.Hash(i, j, 651) < 0.05f) continue;
                var at = new Vector2((i + 0.5f + 0.35f * TestGround.Hash(i, j, 652)) * cell, (j + 0.5f + 0.35f * TestGround.Hash(i, j, 653)) * cell);
                float rx = 1.1f + 1.4f * (TestGround.Hash(i, j, 654) * 0.5f + 0.5f), rz = rx * (0.5f + 0.45f * (TestGround.Hash(i, j, 655) * 0.5f + 0.5f));
                float turn = TestGround.Hash(i, j, 656) * Mathf.PI;
                float c = Mathf.Cos(turn), s = Mathf.Sin(turn);
                float dx = x - at.x, dz = z - at.y;
                float wob = 1f + 0.18f * TestGround.Noise(x / 0.9f, z / 0.9f, 657);
                float u = (c * dx + s * dz) / rx * wob, v = (-s * dx + c * dz) / rz * wob;
                float r2 = u * u + v * v;
                if (r2 >= 1f) continue;
                if (!PoolHolds(at, rx, out float rim)) continue;
                float depth = 0.22f + 0.35f * (TestGround.Hash(i, j, 658) * 0.5f + 0.5f);
                float level = rim - 0.035f;
                surface = Mathf.Max(surface, level);
                bottom = Mathf.Min(bottom, level - depth * (1f - r2));
                any = true;
            }
        return any;
    }

    static bool PoolHolds(Vector2 at, float r, out float rim)
    {
        rim = float.MaxValue;
        var middle = Shaped(at.x, at.y);
        if (middle.part != CoastalPart.Platform || middle.edge < 3f || middle.height < Water + 0.12f || middle.height > 1.3f) return false;
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            var p = Shaped(at.x + Mathf.Cos(a) * r * 1.1f, at.y + Mathf.Sin(a) * r * 1.1f);
            if (p.part != CoastalPart.Platform) return false;
            rim = Mathf.Min(rim, p.height);
        }
        return rim > Water + 0.1f;
    }

    public static (float surface, float half, float bank, float valley) StreamAt(float along)
    {
        int n = StreamControl.Length;
        if (along <= 0f) return (StreamControl[0].surface, StreamControl[0].half, StreamControl[0].bank, StreamControl[0].valley);
        for (int i = 1; i < n; i++)
        {
            float a0 = stream.AlongOf(i - 1), a1 = stream.AlongOf(i);
            if (along > a1 && i < n - 1) continue;
            float t = Mathf.Clamp01((along - a0) / (a1 - a0));
            var p = StreamControl[i - 1];
            var q = StreamControl[i];
            return (Mathf.Lerp(p.surface, q.surface, t), Mathf.Lerp(p.half, q.half, t), Mathf.Lerp(p.bank, q.bank, t), Mathf.Lerp(p.valley, q.valley, t));
        }
        var last = StreamControl[n - 1];
        return (last.surface, last.half, last.bank, last.valley);
    }

    public static float Inland(float x, float z)
    {
        float up = Ease(Mathf.Clamp01((z - 248f) / 165f));
        float hills = up * (24f + 7f * TestGround.Noise(x / 130f, 3.1f, 641)) + up * 4.5f * TestGround.Noise(x / 85f, z / 85f, 642);
        float roll = (0.22f * TestGround.Noise(x / 47f, z / 47f, 643) + 0.08f * TestGround.Noise(x / 16f, z / 16f, 644)) * (1f + 4f * up);
        float bySite = Vector2.Distance(new Vector2(x, z), Site) / 45f;
        float sheltered = Mathf.Lerp(0.35f, 1f, Ease(Mathf.Clamp01(bySite - 0.4f)));
        float hollows = 0f;
        foreach (var (wave, rise, salt) in Hollows)
        {
            float wx = x + 0.4f * wave * TestGround.Noise(x / (wave * 1.7f), z / (wave * 1.7f), salt + 1);
            float wz = z + 0.4f * wave * TestGround.Noise(x / (wave * 1.7f), z / (wave * 1.7f), salt + 2);
            hollows += rise * TestGround.Noise(wx / wave, wz / wave, salt);
        }
        float onHill = Ease(Mathf.Clamp01((z - 258f) / 60f));
        return Backland + hills + roll * Mathf.Lerp(sheltered, 1f, up) + hollows * onHill;
    }

    static float Coast(float x, float z, float s, float along, float beachy, ref CoastalPart part)
    {
        float inland = Inland(x, z);
        float rocky = s < 0f ? -1f + 0.06f * s : Mathf.Min(inland, 1f + 2.5f * s);
        if (beachy <= 0f)
        {
            part = s < 0f ? CoastalPart.Sea : CoastalPart.Land;
            return rocky;
        }
        float shingle = Shingle01(x, along);
        float front;
        if (s <= 0f) front = -0.035f * -s - 0.0004f * s * s + 0.35f * Mathf.Exp(-((s + 38f) / 9f) * ((s + 38f) / 9f));
        else
        {
            float fs = Foreshore + 2f * TestGround.Noise(along / 37f, 1.3f, 661);
            float crest = Berm + 0.15f * TestGround.Noise(along / 29f, 2.7f, 662);
            float sand = s < fs ? crest * Mathf.Pow(s / fs, 1.1f) : crest - 0.22f * Mathf.Exp(-((s - fs - 6f) / 3f) * ((s - fs - 6f) / 3f)) + 0.4f * Ease(Mathf.Clamp01((s - fs - 8f) / 14f));
            const float sfs = 8.5f;
            float pebbly = s < sfs ? ShingleCrest * Mathf.Pow(s / sfs, 0.9f) : ShingleCrest - 0.75f * Ease(Mathf.Clamp01((s - sfs - 3f) / 11f));
            front = Mathf.Lerp(sand, pebbly, shingle);
        }
        float lee = Ease(Mathf.Clamp01((s - 36f) / 44f));
        float baseline = Mathf.Lerp(2.3f, 3.7f, lee);
        float strength = (0.45f + 0.55f * Ease(Mathf.Clamp01((along - coveFrom - 20f) / 80f))) * (1f - 0.65f * shingle);
        float crestAt = 48f + 5f * TestGround.Noise(along / 70f, 4.1f, 663);
        float crestUp = 3.3f + 1.2f * TestGround.Noise(along / 40f, 5.3f, 664);
        float face = Mathf.Lerp(10f, 5.5f, Ease(Mathf.Clamp01((along - coveFrom - 40f) / 60f)));
        float fore = s < crestAt ? Mathf.Pow(Mathf.Clamp01((s - (crestAt - face)) / face), 0.7f) : 1f - Ease(Mathf.Clamp01((s - crestAt) / 21f));
        fore = s < crestAt ? Ease(Mathf.Clamp01(fore * 1.1f)) * 0.3f + fore * 0.7f : fore;
        var wind = WindFrom;
        float wx = (wind.x * x + wind.y * z) / 34f, wz = (-wind.y * x + wind.x * z) / 13f;
        float hummock = Mathf.Max(0f, TestGround.Noise(wx + 0.4f * TestGround.Noise(x / 20f, z / 20f, 666), wz, 665) + 0.15f) * 2f
            + 0.35f * TestGround.Noise(x / 6f, z / 6f, 667);
        float zone = Ease(Mathf.Clamp01((s - 50f) / 10f)) * (1f - Ease(Mathf.Clamp01((s - 92f) / 14f)));
        float blowout = Ease(Mathf.Clamp01((TestGround.Noise(along / 26f, 6.7f, 668) - 0.35f) / 0.2f));
        float slack = 0.5f * Mathf.Exp(-((s - 71f) / 7f) * ((s - 71f) / 7f)) * Ease(Mathf.Clamp01(TestGround.Noise(x / 25f, z / 25f, 669) * 2f + 0.6f));
        float dunes = baseline + strength * (crestUp * fore * (1f - 0.7f * blowout) + hummock * zone) - slack;
        float beach = Mathf.Lerp(front, dunes, Ease(Mathf.Clamp01((s - 30f) / 8f)));
        float back = Back(x, z, s);
        float h = Mathf.Lerp(beach, inland, Ease(Mathf.Clamp01((back - 88f) / 22f)));
        h = Mathf.Lerp(rocky, h, beachy);
        if (s < 0f && h < Water) part = CoastalPart.Sea;
        else if (s < 36f) part = CoastalPart.Beach;
        else if (back < 102f && beachy > 0.5f) part = CoastalPart.Dune;
        else part = CoastalPart.Land;
        return h;
    }

    public static float Back(float x, float z, float s) => s - 16f * TestGround.Noise(x / 55f, z / 55f, 672) - 6f * TestGround.Noise(x / 17f, z / 17f, 673);

    public static float Shingle01(float x, float along)
    {
        float east = Ease(Mathf.Clamp01((x - 276f) / 12f));
        float west = 0.75f * (1f - Ease(Mathf.Clamp01((x - 112f) / 16f)));
        float ragged = 0.15f * TestGround.Noise(along / 9f, 7.7f, 671);
        return Mathf.Clamp01(Mathf.Max(east, west) + ragged * Mathf.Max(east, west));
    }

    public static float Gullied(float x, float z)
    {
        float gx = x / ErodeCell, gz = (z - ErodeFromZ) / ErodeCell;
        if (gx < 0f || gz < 0f || gx > ErodeWide - 1 || gz > ErodeLong - 1) return 0f;
        var cut = CoastalRain.Cut;
        int i = Mathf.Min((int)gx, ErodeWide - 2), j = Mathf.Min((int)gz, ErodeLong - 2);
        float fx = gx - i, fz = gz - j;
        int k = j * ErodeWide + i;
        return Mathf.Lerp(Mathf.Lerp(cut[k], cut[k + 1], fx), Mathf.Lerp(cut[k + ErodeWide], cut[k + ErodeWide + 1], fx), fz);
    }

    public static float Slope(float x, float z)
    {
        const float h = 0.5f;
        float dx = (Height(x + h, z) - Height(x - h, z)) / (2f * h);
        float dz = (Height(x, z + h) - Height(x, z - h)) / (2f * h);
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    public static float Hollow(float x, float z)
    {
        const float h = 5f;
        float around = (Height(x + h, z) + Height(x - h, z) + Height(x, z + h) + Height(x, z - h)) * 0.25f;
        return around - Height(x, z);
    }

    public static CoastalSurface Surface(float x, float z)
    {
        var p = At(x, z);
        return CoastalCovers.Look(x, z, p, Slope(x, z), Hollow(x, z)).Most;
    }

    internal static int Salt(float x) => x < Size * 0.5f ? 700 : 720;

    public static float Ease(float t) => t * t * (3f - 2f * t);

    public static CoastalLook Look(float x, float z, CoastalPoint p, float slope, float hollow) => CoastalCovers.Look(x, z, p, slope, hollow);
}
