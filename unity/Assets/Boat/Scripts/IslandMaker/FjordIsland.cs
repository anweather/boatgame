using System;
using System.Collections.Generic;
using UnityEngine;

// The fjord island (C168, the island sizes study's fjord island, D56's step 8): fixed from home in the cold band as the valley isle is (D55), a mountain block of about 2.0 by 2.6 km whose main inlet is the fjord test ground's trough carried out to the open sea between walls that stand at its mouth and ending at its sill, its delta, river, walls, hanging valley and fall kept exact inside a site ground that holds the fjord village and the fjord town, and round it the island's own: summits of different heights between deep cols, the east massif cut through from sea to sea by a through valley, fells scoured along the rock's grain, cirques opening over a lip to their valleys, tarns with outlets and hanging valleys, the valley's head climbing north behind the delta, a second inlet winding and breathing with a sill and skerries at its mouth, a narrows and a curved head with a delta and a fall from a hanging valley, a coast of bays and headlands where a strandflat cut by sounds into low islands lies in some reaches and the fells meet the weather as cliffs over deep water in others, sand only where the shore is sheltered, and skerries lined along the grain with an outer reef where the swell breaks, all from the seed and never from chance. Metres, x east and z north round the island's middle; the site ground's own frame is the test ground's.
public sealed class FjordIsland
{
    public const float Away = 50500f, Bearing = 10f;
    public const float HalfAcross = 1000f, HalfLong = 1300f, Squareness = 2.6f, Wobble = 0.09f, LandReach = HalfLong * (1f + 1.6f * Wobble) + 1.2f * CoastRagged;
    public const float KeptWest = 240f, KeptSouth = 300f, KeptEast = 700f, KeptNorth = 910f, KeptCorner = 40f, Blend = 120f;
    public const float StrandMost = 330f, StrandTop = 2.6f, CliffRun = 260f, SlopeRun = 560f, FellRough = 40f, Flanks = 55f;
    public const float Weathered = 0.85f, GateWide = 26f, GateNear = 350f, GateFade = 250f, GateOut = 50f, CoastRagged = 80f, Coves = 520f;
    public const float ToTroughs = 20f, ToValleys = 18f;
    public const float HeadRise = 300f, HeadRun = 520f, HeadBelow = 40f, HeadOn = 0.45f, SillReach = 140f, MainNear = 470f, MainFar = 650f;
    public const float SecondLeast = 740f, SecondMost = 860f, SecondReach = 165f, SecondHeadHalf = 205f, SecondOut = 250f, DeltaReach = 140f;
    public const float ColBase = 165f, SummitReach = 520f, ThroughHalf = 110f, ThroughCol = 130f, ThroughEnd = -12f, MainSill = -19f;
    public const float SoundsWidth = 0.11f, SoundDeep = 2.2f, ChannelDeepest = 1.1f;
    public const float SeaRound = 200f, GridStep = 4f, ShipDeep = 4.5f, LaneSeaOut = 800f;
    public static readonly Vector2 SiteMiddle = new(450f, 400f);
    public static readonly Vector2 Centre = World.HomeCentre + IslandShape.Compass(Bearing) * Away;
    public static readonly Vector2 VillageSlipFoot = new(407f, 579f);
    public readonly int seed;
    public readonly SiteGround site;
    public readonly Vector2 secondMouth, secondWay, secondApex, weather, grain;
    public readonly float secondLength;
    public readonly Vector2[] mainLane, secondLane, secondLine, through;
    public readonly (Vector2 at, float top, float reach)[] summits;
    public readonly List<FjordValley> valleys = new();
    internal readonly Vector2 coastNoise, fellNoise, strandNoise, mainMouth, mainOut;
    readonly float secondLineLength;
    public readonly float secondShore;
    static readonly Dictionary<int, FjordIsland> made = new();

    public static FjordIsland For(int seed)
    {
        lock (made)
        {
            if (!made.TryGetValue(seed, out var island)) made[seed] = island = new FjordIsland(seed);
            return island;
        }
    }

    public FjordIsland(int seed)
    {
        this.seed = seed;
        float turn = InletOut - (Bearing + 180f);
        float c = Mathf.Cos(turn * Mathf.Deg2Rad), s = Mathf.Sin(turn * Mathf.Deg2Rad);
        var place = -new Vector2(SiteMiddle.x * c - SiteMiddle.y * s, SiteMiddle.x * s + SiteMiddle.y * c);
        site = new SiteGround(FjordGround.Height, new Vector2(KeptWest, KeptSouth), new Vector2(KeptEast, KeptNorth), KeptCorner, Blend, place, turn);
        coastNoise = new Vector2(U(1) * 300f, U(2) * 300f);
        fellNoise = new Vector2(U(3) * 900f, U(4) * 900f);
        strandNoise = new Vector2(U(5) * 900f, U(6) * 900f);
        weather = site.SiteWay(WorldSites.WeatherFrom(seed)).normalized;
        grain = IslandShape.Compass(12f + 30f * (U(11) - 0.5f));
        mainMouth = FjordGround.Axis[0];
        mainOut = (FjordGround.Axis[0] - FjordGround.Axis[1]).normalized;
        secondMouth = SiteMiddle + new Vector2(-490f + 100f * (U(7) - 0.5f), -HalfLong);
        secondWay = IslandShape.Compass(6f + 12f * (U(8) - 0.5f));
        secondLength = Mathf.Lerp(SecondLeast, SecondMost, U(9));
        summits = Summits();
        through = Through();
        secondLine = FjordSecondInlet.SecondLine(this, -(8f + 12f * U(10)), out secondApex);
        secondLineLength = Length(secondLine);
        secondShore = -SecondOut;
        while (secondShore < 300f && Inland(FjordSecondInlet.SecondAt(this, secondShore)) < 0f) secondShore += 5f;
        mainLane = MainLane();
        secondLane = FjordSecondInlet.SecondLane(this);
        FjordValleys.Valleys(this);
    }

    internal float U(int k) => Seeded.Unit(seed, 168, k);

    public static float InletOut
    {
        get
        {
            var from = FjordGround.Axis[3];
            var to = FjordGround.Axis[0];
            var way = to - from;
            return Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
        }
    }

    public float Reach => LandReach + SeaRound;

    public FjordCover Cover(Vector2 island) => FjordCovers.Cover(this, island);

    public float Height(Vector2 island) => site.Blended(island, Own);

    public float Own(Vector2 island) => OwnSite(site.ToSite(island));

    public float OwnSite(Vector2 q) => OwnSite(q, out _);

    public float OwnSite(Vector2 q, out float inland)
    {
        inland = Inland(q);
        if (inland < -SillReach) return FjordSea.SeaSide(this, q, inland);
        float fell = Plateau(q);
        float h = Land(q, inland, fell, out float on, out var down);
        if (inland > 60f)
        {
            var fall = new Vector2(Plateau(q - new Vector2(4f, 0f)) - Plateau(q + new Vector2(4f, 0f)), Plateau(q - new Vector2(0f, 4f)) - Plateau(q + new Vector2(0f, 4f))) / 8f;
            float steep = Mathf.Clamp01((fall.magnitude - 0.5f) / 0.5f) * Mathf.Clamp01((inland - 60f) / 80f);
            if (steep > on)
            {
                on = steep;
                down = fall.normalized;
            }
        }
        float gully = 0f;
        foreach (var v in valleys)
        {
            if (!v.Near(q)) continue;
            float hv = v.Height(q, out float wall, out var vd, out _, out _);
            if (hv < h)
            {
                on = Mathf.Lerp(on, wall, Mathf.Clamp01((h - hv) / ToValleys));
                down = vd;
            }
            h = SoftMin(h, hv, Soft(h, hv, ToValleys));
            gully = Mathf.Max(gully, v.Gully(q));
        }
        float pass = Pass(q, fell, out float passWall, out var passDown);
        if (pass < h)
        {
            on = Mathf.Lerp(on, passWall, Mathf.Clamp01((h - pass) / ToTroughs));
            down = passDown;
        }
        h = SoftMin(h, pass, Soft(h, pass, ToTroughs));
        float second = FjordSecondInlet.Second(this, q, fell, out float secondWall, out var secondDown);
        if (second < h)
        {
            on = Mathf.Lerp(on, secondWall, Mathf.Clamp01((h - second) / ToTroughs));
            down = secondDown;
        }
        h = SoftMin(h, second, Soft(h, second, ToTroughs));
        float main = Mathf.Max(Main(q), MainSillAt(q, inland));
        float bare = Mathf.Clamp01((main - h) / ToTroughs + 1f);
        h = SoftMin(h, main, Soft(h, main, ToTroughs));
        h = Grained(q, h, on * bare, down) - gully * Mathf.Clamp01((h - 3f) / 12f);
        foreach (var v in valleys)
            if (v.Near(q) && v.InTarn(q, h, out float level)) h = level;
        if (inland < 0f) h = Mathf.Lerp(h, FjordSea.SeaSide(this, q, inland), FjordGround.Ease(Mathf.Clamp01(-inland / SillReach)));
        return h;
    }

    public float Plateau(Vector2 q)
    {
        float wx = q.x + 120f * TestGround.Noise(q.x / 400f + fellNoise.y, q.y / 400f, 1701);
        float horns = Mathf.Max(0f, FjordGround.Ridged(wx / 300f + fellNoise.x, q.y / 300f, 1702));
        float aretes = Mathf.Max(0f, FjordGround.Ridged(q.x / 190f + fellNoise.y, wx / 190f, 1705));
        float a = Vector2.Dot(q, grain), b = grain.x * q.y - grain.y * q.x;
        float scoured = 26f * TestGround.Noise(a / 160f, b / 65f, 1706) + 12f * TestGround.Noise(a / 60f, b / 25f, 1707);
        float cols = ColBase + 45f * TestGround.Noise(q.x / 650f + fellNoise.x, q.y / 650f + fellNoise.y, 1703) + 25f * TestGround.Noise(q.x / 230f, q.y / 230f + fellNoise.x, 1704);
        float peaks = float.MinValue;
        var warp = 70f * new Vector2(TestGround.Noise(q.x / 260f, q.y / 260f + fellNoise.y, 1708), TestGround.Noise(q.x / 260f + fellNoise.x, q.y / 260f, 1709));
        foreach (var (at, top, reach) in summits)
        {
            var u = q + warp - at;
            float r = u.magnitude / reach;
            var way = r > 1e-4f ? u.normalized : Vector2.up;
            float ribs = 0.18f * FjordGround.Ridged(way.x * 2.2f + at.x / 97f, way.y * 2.2f, 1710) * Mathf.Clamp01(r * 2.5f);
            peaks = Mathf.Max(peaks, top - (top - ColBase + 60f) * Mathf.Pow(r, 0.85f) * (1f - ribs));
        }
        float fell = FjordGround.SoftMax(cols, peaks, 70f);
        float high = Mathf.Clamp01((fell - ColBase - 40f) / 200f);
        return fell + 70f * horns * horns * horns * high + 40f * aretes * aretes * high + scoured * (0.5f + 0.5f * high);
    }

    (Vector2, float, float)[] Summits()
    {
        var spots = new (Vector2 at, float top, float reach)[]
        {
            (new Vector2(-330f, -260f), 425f, SummitReach), (new Vector2(90f, 40f), 560f, SummitReach), (new Vector2(200f, -500f), 420f, 0.6f * SummitReach), (new Vector2(-230f, 980f), 500f, SummitReach), (new Vector2(160f, 1480f), 455f, SummitReach),
            (new Vector2(850f, -640f), 480f, SummitReach), (new Vector2(900f, -120f), 440f, 0.6f * SummitReach), (new Vector2(1240f, -430f), 565f, SummitReach), (new Vector2(1150f, 800f), 640f, SummitReach), (new Vector2(1250f, 1050f), 520f, SummitReach), (new Vector2(1170f, 290f), 545f, 0.8f * SummitReach),
        };
        var found = new (Vector2, float, float)[spots.Length];
        for (int k = 0; k < spots.Length; k++)
            found[k] = (spots[k].at + new Vector2(90f * (U(240 + k) - 0.5f), 90f * (U(250 + k) - 0.5f)), spots[k].top + 50f * (U(260 + k) - 0.5f), spots[k].reach);
        return found;
    }

    Vector2[] Through()
    {
        float shift = 60f * (U(270) - 0.5f);
        return new[]
        {
            new Vector2(1030f + shift, -1000f), new Vector2(1040f + shift, -820f), new Vector2(1060f + shift, -420f), new Vector2(1110f, -150f), new Vector2(1290f, 20f), new Vector2(1480f, 110f), new Vector2(1680f, 140f),
        };
    }

    public float Pass(Vector2 q, float fell, out float wall, out Vector2 down)
    {
        wall = 0f;
        down = Vector2.zero;
        float d = FjordValley.Nearest(through, FjordValley.Warped(q), out float along, out var at);
        float half = ThroughHalf * (1f + 0.25f * TestGround.Noise(along / 170f, 7.7f, 1761));
        if (d > half * 3f) return 1e4f;
        float total = Length(through), col = 0.52f * total;
        float from = Mathf.Abs(along - col) / (along < col ? col : total - col);
        float floor = ThroughCol + (ThroughEnd - ThroughCol) * Mathf.Pow(Mathf.Clamp01(from), 0.8f) + 4f * TestGround.Noise(q.x / 50f, q.y / 50f, 1762);
        float t = Mathf.Max(0f, d / half - 0.25f) / 0.75f;
        float rim = fell + 30f;
        wall = Mathf.Clamp01((t - 0.25f) / 0.3f) * Mathf.Clamp01(1.6f - t);
        if (d > 1e-3f) down = (at - q) / d;
        return floor + Mathf.Max(0f, rim - floor) * Mathf.Min(1f, Mathf.Pow(t / 1.3f, 2f));
    }

    public float MainSillAt(Vector2 q, float inland)
    {
        float off = Vector2.Distance(q, mainMouth);
        if (off > 700f) return -1e4f;
        return MainSill - 0.3f * Mathf.Max(0f, inland - 60f) - 2f * TestGround.Noise(q.x / 40f, q.y / 40f, 1763);
    }

    public float Land(Vector2 q, float d, float fell, out float on, out Vector2 down)
    {
        on = 0f;
        down = (q - SiteMiddle).normalized;
        if (d < 0f) return FjordSea.Sea(this, q, d);
        float w = StrandWidth(q);
        float up = d - w;
        float knobs = Mathf.Clamp(FjordSea.Sea(this, q, -0.01f) - 0.2f, 0f, 7f) * Mathf.Clamp01(1f - up / 120f);
        float rough = 0.6f * (TestGround.Noise(q.x / 23f + strandNoise.x, q.y / 23f, 1685) + 0.5f * TestGround.Noise(q.x / 7f, q.y / 7f + strandNoise.y, 1686));
        float strand = 0.2f + StrandTop * FjordGround.Ease(Mathf.Clamp01(d / Mathf.Max(8f, w))) + rough * Mathf.Clamp01(d / 25f) + knobs;
        strand = Sounds(q, d, w, strand);
        if (up <= 0f) return strand;
        float run = Mathf.Lerp(CliffRun, SlopeRun, Mathf.Clamp01(w / 220f)) * (1f - 0.45f * (1f - Mathf.Clamp01((Vector2.Distance(q, mainMouth) - GateNear) / GateFade)));
        float t = Mathf.Clamp01(up / run);
        float steep = fell * 1.7f * Mathf.Pow(1f - t, 0.7f) / run;
        on = Mathf.Clamp01((steep - 0.45f) / 0.5f);
        var round = (q - SiteMiddle).normalized;
        float spurs = Flanks * on * (FjordGround.Ridged(round.x * 9f + fellNoise.x, round.y * 9f + q.x / 400f, 1731) - 0.35f + 0.4f * TestGround.Noise(round.x * 22f, round.y * 22f + fellNoise.y, 1732)) * Mathf.Sin(Mathf.PI * t);
        float rise = fell * (1f - Mathf.Pow(1f - t, 1.7f)) + spurs;
        float crags = FellRough * (FjordGround.Ridged(q.x / 260f + fellNoise.x, q.y / 260f + fellNoise.y, 1687) + 0.4f * TestGround.Noise(q.x / 70f, q.y / 70f + fellNoise.y, 1688)) * Mathf.Clamp01(up / 200f);
        return strand + rise + crags;
    }

    public float Sounds(Vector2 q, float d, float w, float strand)
    {
        if (w < 50f || d > w || Vector2.Distance(q, secondApex) < 1.6f * DeltaReach) return strand;
        float open = Mathf.Clamp01((w - 50f) / 100f) * Mathf.Clamp01((w - d) / 40f);
        var wq = q + 45f * new Vector2(TestGround.Noise(q.x / 210f, q.y / 210f, 1781), TestGround.Noise(q.x / 210f + 3.3f, q.y / 210f, 1782));
        float tidal = -ChannelDeepest + Mathf.Abs(TestGround.Noise(wq.x / 110f + strandNoise.x, wq.y / 110f, 1783)) / SoundsWidth * (ChannelDeepest + 3f);
        float sound = -SoundDeep + Mathf.Abs(TestGround.Noise(wq.x / 260f, wq.y / 260f + strandNoise.y, 1784)) / (1.6f * SoundsWidth) * (SoundDeep + 4f);
        float inner = TestGround.Noise(q.x / 450f + strandNoise.y, q.y / 450f, 1785) > -0.1f ? -SoundDeep + Mathf.Abs(d - 0.78f * w) / (0.09f * w) * (SoundDeep + 4f) : 1e4f;
        float cut = Mathf.Min(tidal, Mathf.Min(sound, inner));
        return Mathf.Lerp(strand, Mathf.Min(strand, cut), open);
    }

    public float Grained(Vector2 q, float h, float on, Vector2 down)
    {
        if (on <= 0.01f) return h;
        float ex = down.x * down.x, ez = down.y * down.y;
        float ribsX = 12f * FjordGround.Ridged(q.x / 110f, q.y / 38f, 511) + 5f * TestGround.Noise(q.x / 45f, q.y / 15f, 512) + 2f * TestGround.Noise(q.x / 20f, q.y / 6f, 515);
        float ribsZ = 12f * FjordGround.Ridged(q.y / 110f, q.x / 38f, 1711) + 5f * TestGround.Noise(q.y / 45f, q.x / 15f, 1712) + 2f * TestGround.Noise(q.y / 20f, q.x / 6f, 1715);
        float ribs = (ribsX * ex + ribsZ * ez) / Mathf.Max(1e-3f, ex + ez);
        float slab = FjordGround.Slabby(q.x, q.y);
        float rough = 1.6f * TestGround.Noise(q.x / 7f, q.y / 7f, 513);
        h += on * (ribs * (1f - 0.7f * slab) + rough * (1f - 0.85f * slab));
        return FjordGround.Ledged(q.x, q.y, h, on * (1f - slab));
    }

    public float Main(Vector2 q)
    {
        float ad = Mathf.Abs(q.x - FjordGround.Along(FjordGround.Axis, q.y));
        if (ad > MainFar) return 1e4f;
        float main = Trough(q) + 900f * FjordGround.Ease(Mathf.Clamp01((ad - MainNear) / (MainFar - MainNear)));
        float from = KeptNorth + Blend;
        if (q.y <= from - 60f) return main;
        float rise = q.y - from + 25f * TestGround.Noise(q.x / 120f + fellNoise.x, 1.5f, 1695);
        float lift = -HeadBelow + (HeadRise + HeadBelow) * FjordGround.Ease(Mathf.Clamp01(rise / HeadRun)) + HeadOn * SoftPlus(rise - HeadRun, 60f);
        return FjordGround.SoftMax(main, lift, 12f);
    }

    public float Trough(Vector2 q)
    {
        float o = site.Outside(q);
        if (o <= Blend) return FjordGround.Height(q.x, q.y);
        float whole = FjordGround.SoftMax(FjordGround.Rock(q.x, q.y, false), FjordGround.Fill(q.x, q.y, out _), 6f);
        float t = FjordGround.Ease(Mathf.Clamp01((o - Blend) / 100f));
        return t >= 1f ? whole : Mathf.Lerp(FjordGround.Height(q.x, q.y), whole, t);
    }

    public static float SoftPlus(float x, float k) => x > 20f * k ? x : k * Mathf.Log(1f + Mathf.Exp(x / k));

    public float Inland(Vector2 q)
    {
        var u = q - SiteMiddle;
        float r = u.magnitude;
        if (r < 1e-3f) return HalfAcross;
        float gate = 1f - Mathf.Clamp01((Vector2.Distance(q, FjordGround.Axis[0]) - GateNear) / GateFade);
        float ragged = Ragged(q);
        float inland = CoastRadius(u / r) - r + Mathf.Lerp(ragged, Mathf.Max(ragged, GateOut), gate);
        float cove = Cove(q) * Mathf.Clamp01(1f - (inland - 120f) / 200f) * Mathf.Clamp01((inland + 80f) / 80f) * (1f - gate);
        if (cove > 0f && secondLine != null) cove *= Mathf.Clamp01((FjordGround.Distance(secondLine, q, out _, out _) - SecondReach - 120f) / 200f);
        return inland - cove;
    }

    public float Ragged(Vector2 q) => CoastRagged * (TestGround.Noise(q.x / 380f + coastNoise.x, q.y / 380f, 1680) + 0.4f * TestGround.Noise(q.x / 120f, q.y / 120f + coastNoise.y, 1679));

    public float Cove(Vector2 q)
    {
        float cove = Mathf.Max(0f, TestGround.Noise(q.x / 210f + coastNoise.y, q.y / 210f + coastNoise.x, 1678) - 0.1f);
        return Coves * cove * cove;
    }

    public float CoastRadius(Vector2 d)
    {
        float norm = Mathf.Pow(Mathf.Pow(Mathf.Abs(d.x / HalfAcross), Squareness) + Mathf.Pow(Mathf.Abs(d.y / HalfLong), Squareness), 1f / Squareness);
        float wobble = 1f + Wobble * (1.1f * TestGround.Noise(d.x * 2.2f + coastNoise.x, d.y * 2.2f + coastNoise.y, 1681) + 0.5f * TestGround.Noise(d.x * 5f + coastNoise.x, d.y * 5f + coastNoise.y, 1682));
        return wobble / norm;
    }

    public float StrandWidth(Vector2 q)
    {
        var u = (q - SiteMiddle).normalized;
        float n = 0.7f * TestGround.Noise(u.x * 3f + strandNoise.x, u.y * 3f + strandNoise.y, 1683) + 0.9f * TestGround.Noise(q.x / 300f + strandNoise.y, q.y / 300f, 1684);
        float open = 0.75f + 0.8f * n - Weathered * Mathf.Max(0f, Vector2.Dot(u, weather));
        float w = StrandMost * FjordGround.Ease(Mathf.Clamp01(open));
        w *= Gate(u, (mainMouth - SiteMiddle).normalized, 1f) * Gate(u, (secondMouth - SiteMiddle).normalized, 0.7f);
        return w;
    }

    static float Gate(Vector2 u, Vector2 mouth, float depth)
    {
        float off = Vector2.Angle(u, mouth);
        return 1f - depth * (1f - FjordGround.Ease(Mathf.Clamp01((off - GateWide * 0.5f) / GateWide)));
    }

    public float Relief(Vector2 q)
    {
        float a = Vector2.Dot(q, grain), b = grain.x * q.y - grain.y * q.x;
        float bend = 0.35f * TestGround.Noise(q.x / 260f, q.y / 260f, 1721);
        float lines = Mathf.Max(0f, FjordGround.Ridged(a / 520f + bend, b / 120f, 1726));
        float blobs = TestGround.Noise(a / 75f, b / 30f, 1722) + 0.5f * TestGround.Noise(a / 32f, b / 14f, 1723);
        float cluster = 0.6f + 0.4f * TestGround.Noise(q.x / 420f + strandNoise.x, q.y / 420f, 1725);
        return Mathf.Max(0f, 0.55f * blobs + 0.75f * lines * lines - 0.15f) * cluster;
    }

    internal static float Sq(float x) => x * x;

    public Vector2 SecondEnd => secondLine[secondLine.Length - 2];

    Vector2[] MainLane()
    {
        var axis = FjordGround.Axis;
        var outward = (axis[0] - axis[1]).normalized;
        var points = new List<Vector2> { axis[0] + outward * LaneSeaOut, axis[0], axis[1], axis[2], axis[3], axis[4], axis[5] };
        foreach (var p in RiverUp()) points.Add(p);
        return points.ToArray();
    }

    static IEnumerable<Vector2> RiverUp()
    {
        var river = FjordGround.RiverLine;
        for (int k = river.Length - 1; k >= 0; k--)
        {
            var p = river[k];
            if (p.y > VillageSlipFoot.y) yield break;
            yield return p;
        }
    }

    public Vector2[] LaneInIsland()
    {
        var into = new Vector2[mainLane.Length];
        for (int k = 0; k < mainLane.Length; k++) into[k] = site.ToIsland(mainLane[k]);
        return into;
    }

    public float[] Grid(float step, out int points, out float from)
    {
        from = -Reach;
        points = Mathf.CeilToInt(2f * Reach / step) + 1;
        int n = points;
        float start = from;
        var heights = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = Height(new Vector2(start + i * step, start + j * step));
        });
        return heights;
    }

    static float Soft(float a, float b, float k) => Mathf.Clamp(k * Mathf.Min(a, b) / 60f, 1f, k);

    public static float SoftMin(float a, float b, float k) => FjordGround.SoftMin(a, b, k);

    public static float ToLine(Vector2[] line, Vector2 p) => FjordGround.Distance(line, p, out _, out _);

    public static float Length(Vector2[] line)
    {
        float l = 0f;
        for (int k = 1; k < line.Length; k++) l += Vector2.Distance(line[k - 1], line[k]);
        return l;
    }

    public const float SkylineOff = 3000f, SkylineField = 52f, PeakStands = 0.5f;

    public Vector2 SkylineEyeAt => site.ToIsland(FjordGround.Axis[0] + (FjordGround.Axis[0] - FjordGround.Axis[1]).normalized * SkylineOff);

    public const float PlaceClear = 1000f;
}
