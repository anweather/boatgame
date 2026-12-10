using System;
using System.Collections.Generic;
using UnityEngine;

// The fjord island (C168, the island sizes study's fjord island, D56's step 8): fixed from home in the cold band as the valley isle is (D55), a mountain block of about 2.0 by 2.6 km whose main inlet is the fjord test ground's trough carried out to the open sea between walls that stand at its mouth, its delta, river, walls, hanging valley and fall kept exact inside a site ground that holds the fjord village and the fjord town, and round it the island's own: fells scoured along the rock's grain, cut by cirques, tarns and hanging valleys, the valley's head climbing north behind the delta, a second, bending inlet with a curved head, a delta and a fall from a hanging valley, a coast of bays and headlands where the strandflat is wide in some reaches and the fells meet the weather as cliffs in others, and skerries lined along the grain, all from the seed and never from chance. Metres, x east and z north round the island's middle; the site ground's own frame is the test ground's.
public sealed class FjordIsland
{
    public const float Away = 50500f, Bearing = 10f;
    public const float HalfAcross = 1000f, HalfLong = 1300f, Squareness = 2.6f, Wobble = 0.09f, LandReach = HalfLong * (1f + 1.6f * Wobble) + 1.2f * CoastRagged;
    public const float KeptWest = 240f, KeptSouth = 300f, KeptEast = 700f, KeptNorth = 910f, KeptCorner = 40f, Blend = 120f;
    public const float StrandMost = 330f, StrandTop = 2.6f, CliffRun = 260f, SlopeRun = 560f, FellRough = 40f, Flanks = 55f;
    public const float FellBase = 385f, FellSwell = 70f, PeakHigh = 150f, Weathered = 0.85f, GateWide = 26f, GateNear = 350f, GateFade = 250f, GateOut = 50f, CoastRagged = 80f, Coves = 520f;
    public const float ShelfDrop = 0.06f, ShelfFloor = -42f, ToTroughs = 20f, ToValleys = 18f;
    public const float HeadRise = 300f, HeadRun = 520f, HeadBelow = 40f, HeadOn = 0.45f, SillReach = 140f, MainNear = 470f, MainFar = 650f;
    public const float ChannelDeep = 17.5f, ChannelHalf = 60f, ChannelOut = 300f;
    public const float SecondLeast = 740f, SecondMost = 860f, SecondReach = 235f, SecondHeadHalf = 235f, SecondMouthDeep = -38f, SecondHeadDeep = -18f, SecondOut = 250f, DeltaReach = 140f, DeltaTop = 0.35f;
    public const float SkerryOut = 650f, SkerryLeast = 0.3f, SkerryMost = 1.05f, SkerryTop = 2.6f, SkerrySteep = 30f, SkerryLaneClear = 170f, SkerryFade = 100f, SkerryEdge = 80f;
    public const float SeaRound = 200f, GridStep = 4f, ShipDeep = 4.5f, LaneStep = 2f, LaneSeaOut = 800f;
    public static readonly Vector2 SiteMiddle = new(450f, 400f);
    public static readonly Vector2 Centre = World.HomeCentre + IslandShape.Compass(Bearing) * Away;
    public static readonly Vector2 VillageSlipHead = new(437.5f, 579.5f), VillageSlipFoot = new(407f, 579f);

    public readonly int seed;
    public readonly SiteGround site;
    public readonly Vector2 secondMouth, secondWay, secondApex, weather, grain;
    public readonly float secondLength;
    public readonly Vector2[] mainLane, secondLane, secondLine;
    public readonly List<FjordValley> valleys = new();
    readonly Vector2 coastNoise, fellNoise, strandNoise, mainMouth, mainOut;
    readonly float secondLineLength;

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
        secondLine = SecondLine(-(8f + 12f * U(10)), out secondApex);
        secondLineLength = Length(secondLine);
        mainLane = MainLane();
        secondLane = new[] { secondMouth - secondWay * LaneSeaOut, secondMouth + secondWay * (secondLength * 0.5f) };
        Valleys();
    }

    float U(int k) => Seeded.Unit(seed, 168, k);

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

    public float Height(Vector2 island) => site.Blended(island, Own);

    public float Own(Vector2 island) => OwnSite(site.ToSite(island));

    public float OwnSite(Vector2 q) => OwnSite(q, out _);

    public float OwnSite(Vector2 q, out float inland)
    {
        inland = Inland(q);
        if (inland < -SillReach) return SeaSide(q, inland);
        float fell = Plateau(q);
        float h = Land(q, inland, fell, out float on, out var down);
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
        float second = Second(q, fell, out float secondWall, out var secondDown);
        if (second < h)
        {
            on = Mathf.Lerp(on, secondWall, Mathf.Clamp01((h - second) / ToTroughs));
            down = secondDown;
        }
        h = SoftMin(h, second, Soft(h, second, ToTroughs));
        float main = Main(q);
        float bare = Mathf.Clamp01((main - h) / ToTroughs + 1f);
        h = SoftMin(h, main, Soft(h, main, ToTroughs));
        h = Grained(q, h, on * bare, down) - gully * Mathf.Clamp01((h - 3f) / 12f);
        foreach (var v in valleys)
            if (v.Near(q) && v.InTarn(q, h, out float level)) h = level;
        if (inland < 0f) h = Mathf.Lerp(h, SeaSide(q, inland), FjordGround.Ease(Mathf.Clamp01(-inland / SillReach)));
        return h;
    }

    public float Plateau(Vector2 q)
    {
        float wx = q.x + 120f * TestGround.Noise(q.x / 400f + fellNoise.y, q.y / 400f, 1701);
        float peaks = Mathf.Max(0f, FjordGround.Ridged(wx / 380f + fellNoise.x, q.y / 380f, 1702));
        float aretes = Mathf.Max(0f, FjordGround.Ridged(q.x / 190f + fellNoise.y, wx / 190f, 1705));
        float a = Vector2.Dot(q, grain), b = grain.x * q.y - grain.y * q.x;
        float scoured = 26f * TestGround.Noise(a / 160f, b / 65f, 1706) + 12f * TestGround.Noise(a / 60f, b / 25f, 1707);
        return FellBase + FellSwell * TestGround.Noise(q.x / 650f + fellNoise.x, q.y / 650f + fellNoise.y, 1703) + 35f * TestGround.Noise(q.x / 230f, q.y / 230f + fellNoise.x, 1704) + PeakHigh * peaks * peaks * peaks + 55f * aretes * aretes + scoured;
    }

    public float Land(Vector2 q, float d, float fell, out float on, out Vector2 down)
    {
        on = 0f;
        down = (q - SiteMiddle).normalized;
        if (d < 0f) return Sea(q, d);
        float w = StrandWidth(q);
        float up = d - w;
        float knobs = Mathf.Clamp(Sea(q, -0.01f) - 0.2f, 0f, 7f) * Mathf.Clamp01(1f - up / 120f);
        float rough = 0.6f * (TestGround.Noise(q.x / 23f + strandNoise.x, q.y / 23f, 1685) + 0.5f * TestGround.Noise(q.x / 7f, q.y / 7f + strandNoise.y, 1686));
        float strand = 0.2f + StrandTop * FjordGround.Ease(Mathf.Clamp01(d / Mathf.Max(8f, w))) + rough * Mathf.Clamp01(d / 25f) + knobs;
        if (up <= 0f) return strand;
        float run = Mathf.Lerp(CliffRun, SlopeRun, Mathf.Clamp01(w / 220f));
        float t = Mathf.Clamp01(up / run);
        float steep = fell * 1.7f * Mathf.Pow(1f - t, 0.7f) / run;
        on = Mathf.Clamp01((steep - 0.45f) / 0.5f);
        var round = (q - SiteMiddle).normalized;
        float spurs = Flanks * on * (FjordGround.Ridged(round.x * 9f + fellNoise.x, round.y * 9f + q.x / 400f, 1731) - 0.35f + 0.4f * TestGround.Noise(round.x * 22f, round.y * 22f + fellNoise.y, 1732)) * Mathf.Sin(Mathf.PI * t);
        float rise = fell * (1f - Mathf.Pow(1f - t, 1.7f)) + spurs;
        float crags = FellRough * (FjordGround.Ridged(q.x / 260f + fellNoise.x, q.y / 260f + fellNoise.y, 1687) + 0.4f * TestGround.Noise(q.x / 70f, q.y / 70f + fellNoise.y, 1688)) * Mathf.Clamp01(up / 200f);
        return strand + rise + crags;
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
        float cove = Cove(q) * Mathf.Clamp01(1f - (inland - 120f) / 200f) * (1f - gate);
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

    public float Shelf(Vector2 q, float d)
    {
        float shelf = d > -34f ? 0.2f + d * 0.05f : -1.5f + (d + 34f) * ShelfDrop;
        return Mathf.Max(shelf + 1.5f * TestGround.Noise(q.x / 160f, q.y / 160f, 1726) * Mathf.Clamp01(-d / 60f), ShelfFloor + 2f * TestGround.Noise(q.x / 90f, q.y / 90f, 1684));
    }

    public float Sea(Vector2 q, float d)
    {
        float shelf = Shelf(q, d);
        float r = Relief(q) * LaneRoom(q) * Mathf.Clamp01((Reach - SkerryEdge - Vector2.Distance(q, SiteMiddle)) / SkerryEdge);
        float rise = SkerryLeast + (SkerryMost - SkerryLeast) * Mathf.Clamp01(-d / SkerryOut);
        float rock = SkerryTop + SkerrySteep * (r - rise) + 0.8f * TestGround.Noise(q.x / 9f, q.y / 9f, 1689);
        if (rock < 0f) rock *= 4f;
        return FjordGround.SoftMax(shelf + 2f * r * (1f - Mathf.Clamp01(-d / SkerryOut)), rock, 2f);
    }

    public float LaneRoom(Vector2 q)
    {
        float d = Mathf.Min(FjordValley.Segment(mainLane[0], mainLane[1], q), FjordValley.Segment(secondLane[0], secondLane[1], q));
        return FjordGround.Ease(Mathf.Clamp01((d - SkerryLaneClear) / SkerryFade));
    }

    public float SeaSide(Vector2 q, float d)
    {
        float sea = Sea(q, d);
        if (-d > ChannelOut) return sea;
        float across = FjordValley.Segment(mainMouth - mainOut * 150f, mainMouth + mainOut * ChannelOut, q);
        float channel = -ChannelDeep + Mathf.Max(0f, across - ChannelHalf) * 0.4f;
        return SoftMin(sea, channel, 4f);
    }

    Vector2[] SecondLine(float bend, out Vector2 apex)
    {
        var points = new List<Vector2> { secondMouth - secondWay * SecondOut, secondMouth };
        var at = secondMouth;
        float heading = Mathf.Atan2(secondWay.x, secondWay.y) * Mathf.Rad2Deg;
        for (int k = 1; k <= 3; k++)
        {
            heading += bend / 3f;
            at += IslandShape.Compass(heading) * (secondLength / 3f);
            points.Add(at);
        }
        heading += bend / 6f;
        apex = at + IslandShape.Compass(heading) * DeltaReach;
        points.Add(apex);
        return points.ToArray();
    }

    public Vector2 SecondEnd => secondLine[secondLine.Length - 2];

    public Vector2 SecondAt(float s)
    {
        float want = s + SecondOut, run = 0f;
        for (int k = 1; k < secondLine.Length; k++)
        {
            float len = Vector2.Distance(secondLine[k - 1], secondLine[k]);
            if (run + len >= want || k == secondLine.Length - 1) return Vector2.LerpUnclamped(secondLine[k - 1], secondLine[k], (want - run) / len);
            run += len;
        }
        return secondLine[secondLine.Length - 1];
    }

    public float Second(Vector2 q, float fell, out float wall, out Vector2 down)
    {
        wall = 0f;
        down = Vector2.zero;
        float d = FjordGround.Distance(secondLine, q, out float along, out _);
        float total = secondLength + DeltaReach;
        float s = along - SecondOut;
        float half = Mathf.Lerp(SecondReach, SecondHeadHalf, Mathf.Clamp01(s / total)) + 22f * TestGround.Noise(s / 160f, 4.5f + fellNoise.x, 1691);
        if (d > half * 1.9f) return 1e4f;
        float bottom = Mathf.Lerp(SecondMouthDeep, SecondHeadDeep, Mathf.Clamp01(s / secondLength)) + 1.5f * TestGround.Noise(q.x / 40f, q.y / 40f, 1690);
        var from = q - secondApex;
        float r = from.magnitude;
        var way = r > 1e-3f ? from / r : Vector2.up;
        float front = DeltaReach * (1f + 0.18f * TestGround.Noise(way.x * 2.5f + 3.1f, way.y * 2.5f, 1697));
        float delta = r < front ? DeltaTop + 0.012f * (front - r) + 0.25f * TestGround.Noise(q.x / 15f, q.y / 15f, 1698) : DeltaTop - 0.35f * (r - front);
        float floor = FjordGround.SoftMax(bottom, delta, 4f);
        float flat = 0.3f + 0.25f * FjordGround.Ease(Mathf.Clamp01((s - secondLength + 160f) / 220f));
        float t = Mathf.Max(0f, d / half - flat) / (1f - flat);
        float rim = 0.82f * fell + 30f * FjordGround.Ridged(q.x / 170f + fellNoise.x, q.y / 170f, 1696);
        wall = Mathf.Clamp01((t - 0.2f) / 0.3f) * Mathf.Clamp01(1.5f - t);
        if (d > 1e-3f)
        {
            FjordValley.Nearest(secondLine, q, out _, out var at);
            down = (at - q) / d;
        }
        return floor + (rim - floor) * Mathf.Pow(t, 2.2f);
    }

    void Valleys()
    {
        var headWay = (secondApex - SecondEnd).normalized;
        float tilt = (U(20) < 0.5f ? -1f : 1f) * (20f + 20f * U(21));
        var dir = Turned(headWay, tilt);
        var lip = secondApex + headWay * (SecondHeadHalf * 0.92f);
        float len = 380f + 160f * U(22);
        Add(lip + dir * len, lip, 50f * (U(23) - 0.5f), 95f + 25f * U(24), 0f, 185f + 40f * U(25), 130f, secondApex + headWay * 20f, true, true);

        var east = new Vector2(790f, FjordGround.HangingZ(790f));
        var eastHead = east;
        while (Inland(eastHead + new Vector2(10f, 0f)) > 300f) eastHead += new Vector2(10f, 0f);
        eastHead.y += 60f * (U(26) - 0.5f);
        float eastFloor = FjordGround.LipHeight + FjordGround.LipRise * (east.x - 640f);
        Add(eastHead, east, 40f * (U(27) - 0.5f), 125f, eastFloor + 75f + 40f * U(28), eastFloor, 150f, east, false, true);

        for (int k = 0; k < 3; k++)
        {
            float z = -650f + 280f * k + 80f * U(30 + k);
            var mouth = new Vector2(FjordGround.Along(FjordGround.Axis, z) + 265f, z);
            var way = IslandShape.Compass(90f + 40f * (U(33 + k) - 0.5f));
            Add(mouth + way * (330f + 170f * U(36 + k)), mouth, 60f * (U(39 + k) - 0.5f), 105f + 35f * U(42 + k), 0f, 210f + 60f * U(45 + k), 110f + 40f * U(48 + k), mouth - new Vector2(170f, 0f), true, false);
        }

        for (int k = 0; k < 3; k++)
        {
            float s = 280f + 170f * k + 60f * U(50 + k);
            var at = SecondAt(s);
            var ahead = (SecondAt(s + 5f) - SecondAt(s - 5f)).normalized;
            var west = new Vector2(-ahead.y, ahead.x);
            var mouth = at + west * (SecondReach * 0.9f);
            var way = Turned(west, 40f * (U(53 + k) - 0.5f));
            Add(mouth + way * (320f + 160f * U(56 + k)), mouth, 60f * (U(59 + k) - 0.5f), 100f + 35f * U(62 + k), 0f, 200f + 60f * U(65 + k), 110f + 40f * U(68 + k), at + west * (SecondReach * 0.3f), true, false);
        }

        const int bearings = 16;
        for (int k = 0; k < bearings; k++)
        {
            float bearing = (k + 0.7f * (U(70 + k) - 0.5f)) * 360f / bearings;
            var way = IslandShape.Compass(bearing);
            float coast = CoastRadius(way);
            var shore = SiteMiddle + way * coast;
            float w = StrandWidth(shore - way);
            len = 380f + 260f * U(90 + k);
            float half = 80f + 55f * U(110 + k);
            bool cliff = w < 40f;
            var inner = SiteMiddle + way * (coast - 45f);
            float atLip = Land(inner, 45f, Plateau(inner), out _, out _);
            int before = valleys.Count;
            foreach (float turn in new[] { 0f, 30f, -30f })
            {
                if (valleys.Count > before) break;
                var inward = Turned(-way, turn);
                if (cliff && U(130 + k) < 0.45f && atLip > 60f)
                    Add(inner + inward * len, inner, 70f * (U(150 + k) - 0.5f), half, 0f, 0.7f * atLip, 100f + 60f * U(170 + k), shore + way * 30f, true, false);
                else
                {
                    var mouth = SiteMiddle + way * (coast + (cliff ? 40f : -0.55f * w));
                    Add(mouth + inward * len, mouth, 70f * (U(150 + k) - 0.5f), half, 0f, cliff ? -14f - 8f * U(190 + k) : 1.8f, 100f + 60f * U(170 + k), mouth, false, false);
                }
            }
        }
    }

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float c = Mathf.Cos(degrees * Mathf.Deg2Rad), s = Mathf.Sin(degrees * Mathf.Deg2Rad);
        return new Vector2(v.x * c + v.y * s, -v.x * s + v.y * c);
    }

    static Vector2[] Line(Vector2 head, Vector2 mouth, float bow)
    {
        var way = (mouth - head).normalized;
        var side = new Vector2(way.y, -way.x);
        return new[] { head, Vector2.Lerp(head, mouth, 0.5f) + side * bow, mouth };
    }

    void Add(Vector2 head, Vector2 mouth, float bow, float half, float headFloor, float mouthFloor, float cirque, Vector2 fallTo, bool falls, bool always)
    {
        const float Step = 30f;
        float shortest = mouthFloor < 0f ? 170f : 260f;
        var inward = (head - mouth).normalized;
        for (float len = Vector2.Distance(head, mouth); len >= shortest; len -= Step)
        {
            var line = Line(mouth + inward * len, mouth, bow * len / Vector2.Distance(head, mouth));
            float fell = Plateau(line[0]);
            float floor = headFloor > 0f ? headFloor : Mathf.Max(mouthFloor + 70f, fell - 70f - 50f * U(200 + valleys.Count));
            floor = Mathf.Min(floor, fell - 45f);
            if (always) floor = Mathf.Max(floor, mouthFloor + 50f);
            if (floor < mouthFloor + 30f) continue;
            var valley = new FjordValley(line, half, floor, mouthFloor, Mathf.Min(cirque, 0.35f * len), 230f, falls, fallTo, valleys.Count == 1 || U(210 + valleys.Count) < 0.3f);
            if (always || Clear(valley, out _))
            {
                valleys.Add(valley);
                return;
            }
            if (always) return;
        }
    }

    bool Clear(FjordValley v, out string why)
    {
        why = "";
        float length = v.length;
        for (float s = -v.half * 0.5f; s <= length; s += 15f)
        {
            var p = PointOn(v.line, s);
            bool end = s > length - Mathf.Max(0.28f * length, 2.3f * v.half);
            float room = v.HalfAt(Mathf.Max(0f, s)) * 0.85f;
            if (site.Outside(p) < Blend + room) { why = $"kept at {s:0}"; return false; }
            if (Inland(p) < (end ? -60f : 120f)) { why = $"coast at {s:0}"; return false; }
            if (!end && FjordGround.Distance(FjordGround.Axis, p, out _, out _) < 330f + room) { why = $"main at {s:0}"; return false; }
            if (!end && FjordGround.Distance(secondLine, p, out _, out _) < SecondReach + room) { why = $"second at {s:0}"; return false; }
            foreach (var o in valleys)
            {
                float apart = FjordGround.Distance(o.line, p, out _, out _);
                if (apart < (room + o.half) * 1.05f) { why = $"valley at {s:0}"; return false; }
            }
        }
        return true;
    }

    static Vector2 PointOn(Vector2[] line, float s)
    {
        if (s <= 0f) return line[0] + (line[0] - line[1]).normalized * -s;
        float run = 0f;
        for (int k = 1; k < line.Length; k++)
        {
            float len = Vector2.Distance(line[k - 1], line[k]);
            if (run + len >= s) return Vector2.Lerp(line[k - 1], line[k], (s - run) / len);
            run += len;
        }
        return line[line.Length - 1];
    }

    public List<(Vector2 at, float area, float off, float along, float across)> Skerries(float step)
    {
        float from = -Reach;
        int n = Mathf.CeilToInt(2f * Reach / step) + 1;
        var high = new float[n * n];
        var inland = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                var q = SiteMiddle + new Vector2(from + i * step, from + j * step);
                high[j * n + i] = OwnSite(q, out float d);
                inland[j * n + i] = d;
            }
        });
        var found = new List<(Vector2, float, float, float, float)>();
        var seen = new bool[n * n];
        var stack = new Stack<int>();
        for (int k = 0; k < n * n; k++)
        {
            if (seen[k] || high[k] <= 0f) continue;
            seen[k] = true;
            stack.Push(k);
            int count = 0;
            bool mainland = false;
            var sum = Vector2.zero;
            var cells = new List<Vector2>();
            while (stack.Count > 0)
            {
                int c = stack.Pop();
                int ci = c % n, cj = c / n;
                count++;
                var q = SiteMiddle + new Vector2(from + ci * step, from + cj * step);
                sum += q;
                cells.Add(q);
                if (inland[c] >= 0f) mainland = true;
                for (int e = 0; e < 4; e++)
                {
                    int ni = ci + (e == 0 ? 1 : e == 1 ? -1 : 0), nj = cj + (e == 2 ? 1 : e == 3 ? -1 : 0);
                    if (ni < 0 || nj < 0 || ni >= n || nj >= n) continue;
                    int m = nj * n + ni;
                    if (seen[m] || high[m] <= 0f) continue;
                    seen[m] = true;
                    stack.Push(m);
                }
            }
            if (mainland) continue;
            var at = sum / count;
            float along = 0f, across = 0f;
            var side = new Vector2(grain.y, -grain.x);
            float a0 = float.MaxValue, a1 = float.MinValue, b0 = float.MaxValue, b1 = float.MinValue;
            foreach (var c in cells)
            {
                float a = Vector2.Dot(c, grain), b = Vector2.Dot(c, side);
                a0 = Mathf.Min(a0, a);
                a1 = Mathf.Max(a1, a);
                b0 = Mathf.Min(b0, b);
                b1 = Mathf.Max(b1, b);
            }
            along = a1 - a0 + step;
            across = b1 - b0 + step;
            found.Add((at, count * step * step, -Inland(at), along, across));
        }
        return found;
    }

    public bool OnTheDelta(Vector2 q, float h) => h > 0.15f && FjordValley.Segment(secondApex, SecondEnd, q) < 2.6f;

    public FjordCover CoverOf(Vector2 s, float h, float slope, float hollow)
    {
        if (site.Outside(s) <= 0f) return FjordGround.Cover(s.x, s.y);
        if (h < FjordGround.Water) return FjordCover.Water;
        foreach (var v in valleys)
            if (v.Water(s, h)) return FjordCover.Water;
        if (OnTheDelta(s, h)) return FjordCover.Water;
        FjordForm form;
        if (h < 1.2f && slope < 0.3f) form = FjordForm.Flat;
        else if (h < 14f && slope < 0.2f && (hollow > 0.05f || Relief(s) < 0.08f)) form = FjordForm.Plain;
        else form = FjordForm.Rock;
        return FjordGround.Look(s.x, s.y, h, slope, hollow, form);
    }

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

    public FjordCover Cover(Vector2 island)
    {
        var s = site.ToSite(island);
        if (site.Outside(s) <= 0f) return FjordGround.Cover(s.x, s.y);
        float h = Height(island);
        const float e = 1f;
        float hx = Height(island + new Vector2(e, 0f)) - Height(island - new Vector2(e, 0f));
        float hz = Height(island + new Vector2(0f, e)) - Height(island - new Vector2(0f, e));
        float slope = Mathf.Sqrt(hx * hx + hz * hz) / (2f * e);
        const float r = 6f;
        float hollow = (Height(island + new Vector2(r, 0f)) + Height(island - new Vector2(r, 0f)) + Height(island + new Vector2(0f, r)) + Height(island - new Vector2(0f, r))) * 0.25f - h;
        return CoverOf(s, h, slope, hollow);
    }

    public IslandGround GroundAt(Vector2 island)
    {
        var cover = Cover(island);
        float h = Height(island);
        switch (cover)
        {
            case FjordCover.Water: return h < -3f ? IslandGround.Deep : h < 0f ? IslandGround.Shallows : IslandGround.River;
            case FjordCover.Mud:
            case FjordCover.Sand:
            case FjordCover.Shingle: return IslandGround.Beach;
            case FjordCover.Grass:
            case FjordCover.Moss: return h < 60f ? IslandGround.Low : IslandGround.Mid;
            case FjordCover.Heather: return h < 200f ? IslandGround.Mid : IslandGround.High;
            case FjordCover.Snow: return IslandGround.High;
            default:
                float hx = Height(island + new Vector2(1f, 0f)) - Height(island - new Vector2(1f, 0f));
                float hz = Height(island + new Vector2(0f, 1f)) - Height(island - new Vector2(0f, 1f));
                return Mathf.Sqrt(hx * hx + hz * hz) * 0.5f > 0.9f ? IslandGround.Cliff : IslandGround.High;
        }
    }

    public float[] Grid(float step, out int points, out float from)
    {
        from = -Reach;
        points = Mathf.CeilToInt(2f * Reach / step) + 1;
        int n = points;
        float start = from;
        var heights = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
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

    public static readonly Vector2 RiverMouth = new(396f, 440f);

    public float LaneLeast(bool fjord)
    {
        float least = float.MaxValue;
        bool inRiver = false;
        for (int k = 1; k < mainLane.Length; k++)
        {
            float len = Vector2.Distance(mainLane[k - 1], mainLane[k]);
            for (float t = 0f; t <= len; t += LaneStep)
            {
                var q = Vector2.Lerp(mainLane[k - 1], mainLane[k], t / len);
                if (q.y >= RiverMouth.y) inRiver = true;
                if (inRiver == fjord) continue;
                least = Mathf.Min(least, -Height(site.ToIsland(q)));
            }
        }
        return least;
    }

    public bool LandsAtTheSlip() => LandsAtTheSlip(out _);

    public bool LandsAtTheSlip(out Vector2 shore)
    {
        var head = site.ToIsland(VillageSlipHead);
        var way = site.IslandWay((VillageSlipFoot - VillageSlipHead).normalized);
        float from = Vector2.Distance(VillageSlipHead, VillageSlipFoot) + 4f;
        bool lands = IslandCheck.Landable(p => Height(head + p), p => GroundAt(head + p), way, from, out var at);
        shore = site.ToSite(head + at);
        return lands;
    }

    public List<(float z, float wide, float west, float east)> InletWidths(float fromZ = -800f, float toZ = 400f, float step = 100f)
    {
        var found = new List<(float, float, float, float)>();
        for (float z = fromZ; z <= toZ; z += step)
        {
            var mid = new Vector2(FjordGround.Along(FjordGround.Axis, z), z);
            var along = new Vector2(FjordGround.Along(FjordGround.Axis, z + 5f), z + 5f) - new Vector2(FjordGround.Along(FjordGround.Axis, z - 5f), z - 5f);
            var across = new Vector2(along.y, -along.x).normalized;
            float H(float d) => Height(site.ToIsland(mid + across * d));
            float wide = 0f, west = 0f, east = 0f;
            for (float d = 0f; d < 330f && H(-d) < 0f; d += 1f) wide += 1f;
            for (float d = 1f; d < 330f && H(d) < 0f; d += 1f) wide += 1f;
            for (float d = 0f; d < 700f; d += 5f)
            {
                west = Mathf.Max(west, H(-d));
                east = Mathf.Max(east, H(d));
            }
            found.Add((z, wide, west, east));
        }
        return found;
    }

    public const float LaneClear = 1000f, PlaceClear = 1000f;

    public static float Clearance(List<PlacedIsland> placed, List<SeaLane> lanes, IEnumerable<(Vector2 centre, float half)> planned, Vector2 at, float reach, out string what)
    {
        float clear = float.MaxValue;
        what = "";
        foreach (var p in placed)
        {
            float c = World.Distance(p.centre, at) - p.recipe.LandReach - reach - IslandLayout.Apart;
            if (c < clear)
            {
                clear = c;
                what = $"the maker's island {p.key}";
            }
        }
        foreach (var (centre, half) in planned)
        {
            float c = World.Distance(centre, at) - half - reach - IslandLayout.Apart;
            if (c < clear)
            {
                clear = c;
                what = $"the plan's island at ({centre.x:0}, {centre.y:0})";
            }
        }
        foreach (var lane in lanes)
        {
            var a = lane.a;
            var b = World.Near(lane.b, a);
            var near = World.Near(at, a);
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(near - a, ab) / Mathf.Max(1f, ab.sqrMagnitude));
            float c = Vector2.Distance(near, a + ab * t) - reach - LaneClear;
            if (c < clear)
            {
                clear = c;
                what = $"the sea lane {lane.from}-{lane.to}";
            }
        }
        return clear;
    }
}
