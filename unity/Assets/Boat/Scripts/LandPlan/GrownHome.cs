// The home island grown (C151, the island sizes study, section 3): today's home kept to the centimetre round its village and on the village's sea side, its hills the low east foot of a ridge of about 300 m with peaks, saddles, spurs and gullies, winding valleys with streams and deltas, beaches, a lagoon and a reef, and the island flora's zones by height, wetness and slope; plain sums of today's home plan and the seed.
using System.Collections.Generic;
using UnityEngine;

public enum GrownZone
{
    Deep,
    Reef,
    Lagoon,
    Strand,
    SaltScrub,
    Gardens,
    Lowland,
    StreamBank,
    DryLee,
    Montane,
    CloudForest,
    Top,
}

public sealed class GrownStream
{
    public readonly List<Vector2> at = new();
    public readonly List<Vector2> axis = new();
    public readonly List<float> bed = new();
    public readonly List<float> floor = new();
    public readonly List<float> side = new();
    public readonly List<float> down = new();
    public bool weatherSide;
    public Vector2 low, high, mouth, outward;
    LineRuns waterRuns, axisRuns;

    public LineRuns WaterRuns => LineRuns.Kept(ref waterRuns, at);

    public LineRuns AxisRuns => LineRuns.Kept(ref axisRuns, axis);

    public GrownStream Copy()
    {
        var c = new GrownStream { weatherSide = weatherSide, low = low, high = high, mouth = mouth, outward = outward };
        c.at.AddRange(at);
        c.axis.AddRange(axis);
        c.bed.AddRange(bed);
        c.floor.AddRange(floor);
        c.side.AddRange(side);
        c.down.AddRange(down);
        return c;
    }

    public float Length
    {
        get
        {
            float sum = 0f;
            for (int i = 1; i < at.Count; i++) sum += (at[i] - at[i - 1]).magnitude;
            return sum;
        }
    }
}

public readonly struct KeptPiece
{
    public readonly string name;
    public readonly Vector2 from, to;
    public readonly float round;
    public readonly bool water;

    public KeptPiece(string name, Vector2 from, Vector2 to, float round, bool water = true)
    {
        this.name = name;
        this.from = from;
        this.to = to;
        this.round = round;
        this.water = water;
    }

    public float Outside(Vector2 xz) => GrownHome.ToSegment(xz, from, to) - round;
}

public readonly struct KeptLine
{
    readonly float x, y, alongX, alongY, square, round;
    public readonly bool water;

    public KeptLine(in KeptPiece piece)
    {
        var along = piece.to - piece.from;
        (x, y, alongX, alongY, round, water) = (piece.from.x, piece.from.y, along.x, along.y, piece.round, piece.water);
        square = Mathf.Max(1e-4f, along.sqrMagnitude);
    }

    public float Outside(Vector2 p)
    {
        float dx = p.x - x, dy = p.y - y, share = (dx * alongX + dy * alongY) / square;
        if (share < 0f) share = 0f;
        else if (share > 1f) share = 1f;
        dx = p.x - (x + alongX * share);
        dy = p.y - (y + alongY * share);
        return (float)System.Math.Sqrt(dx * dx + dy * dy) - round;
    }
}

public sealed class GrownHome
{
    public const float Blend = 60f, Step = 3f, LaneKept = 80f, LaneHalf = 40f, ForestLane = 1500f, TurnStep = 2f;
    public const float VillageGround = 55f, BeachAside = 45f, BeachHalf = 20f, DockOut = 60f, DockHalf = 30f, LineOut = 1500f, GapOut = 400f;
    public const float ReefSeen = 120f, ReefHalf = 25f, StartHalf = 60f, ArriveFrom = 1400f, ArriveTo = 5200f, WreckHalf = 120f, CrossingOut = 60f;
    public static readonly Vector2 ArriveWay = new Vector2(0.6f, -0.8f), Eastward = new Vector2(0.98768836f, 0.15643445f), FacedFrom = new Vector2(159.41292f, 25.248535f);
    public const int TurnTries = 60, Shaped = 1;
    public const float LaneStep = 5f, OldLift = 3f, SameRidge = 0.5f, TopSearch = 200f, TopStep = 8f;
    public const float Long = 1610f, Wide = 1100f, Peak = 300f, EastEnd = -60f, EastNarrow = 0.4f, EastBroad = 0.92f, TaperReach = 0.45f, Rounding = 2.3f;
    public const float WestRound = 520f, WestTop = 0.15f, WestFlank = 1.8f, WestBroken = 70f, WestBrokenShare = 0.94f, WestGullies = 2.4f, WestSoft = 12f, WestUneven = 0.3f, WestWind = 2.4f, WestAround = 2.2f, WestFine = 0.6f, WestSpurHigh = 45f;
    public const int WestSpurCount = 5;
    public const float PeakAt = 850f, KnobAway = 230f, KnobShare = 0.87f, SpurAway = 300f, SpurShare = 0.55f, SpurFall = 120f;
    public const float SummitAside = 140f, WestAside = 260f, PeakSharp = 1.2f, PeakSharpReach = 200f;
    public const float ButtressHigh = 70f, ButtressFrom = 50f, ButtressTo = 520f, ButtressGully = 0.32f, ButtressWide = 20f, ButtressSpread = 0.07f;
    public const float HangFrom = 140f, HangLip = 210f, FallsDrop = 58f, FallsReach = 380f, HangFloor = 16f, FallsOpen = 260f, FallsFacing = 0.75f;
    public const float EastFall = 330f, WestFall = 185f, FootHigh = 34f, FootRise = 420f, WestFoot = 420f, CrestJoin = 3f, CrestWobble = 0.06f;
    public const float Flank = 1.35f, Crest = 0.09f, GullyShare = 0.15f, GullyEvery = 0.016f, GullyDown = 2.4f;
    public const float WarpBroad = 50f, WarpFine = 9f, EastCalm = 0.35f, OldReach = 560f, OldJoin = 70f, OldSeam = 20f, ShoreClear = 25f, ClearRound = 30f, PointHalf = 50f, PointSpread = 38f, PointReach = 420f;
    public const float ReefOut = 200f, ReefOutEast = 45f, ReefFall = 68f, ReefWidth = 16f, ReefTop = 0.45f, Lagoon = 3.2f, Deep = 28f, JoinRound = 80f, BreakWidth = 14f;
    public const float StreamHalf = 1.6f, StreamCut = 0.4f, MouthBed = -0.6f, StreamStep = 5f, Beyond = 70f, HeadDepth = 3f, MidDepth = 30f;
    public const float FloorTop = 4f, FloorMouth = 26f, Floodplain = 16f, SideTop = 0.8f, SideMouth = 0.22f, SideCurve = 0.004f, ValleySoft = 4f, Shoulder = 4f, ShoulderShare = 0.45f, ShoulderMost = 40f, BendShare = 0.8f, BendEvery = 340f, FallReach = 22f, FallPull = 0.7f, Inertia = 0.75f, Apart = 160f, MeanderShare = 0.6f, MeanderEvery = 75f, CarveReach = 300f;
    public const float Strayed = 1.5f, InnerFlank = 40f, MinFall = 0.002f, DepthShare = 0.6f, DeltaReach = 90f, DeltaTop = 0.6f, DeltaFall = 1.4f;
    public const float CapBase = 220f, TopBelowPeak = 32f, MontaneFrom = 160f, GardensTo = 42f, GardensReach = 400f, GardensSlope = 0.15f;
    public const float StrandTo = 3f, StrandReach = 40f, ScrubTo = 12f, ScrubReach = 70f, BankReach = 22f, LeeDry = 0.38f, MontaneWet = 0.45f, ShadeReach = 120f;
    public const int OldReefBearings = 180, BedSmoothing = 12;

    public readonly IslandPlan old, oldBare;
    public readonly int seed;
    public readonly Vector2 origin, along, across, seaWay, village, weatherFrom, centre, noiseAt, dockHead, facedFrom, wreckLanding, wreckCentre, gap, gapOut;
    public readonly float turn, length, wide, peak, peakAt, knobAt, spurAt, half, eastEnd, spineSway, spinePhase;
    public readonly int weatherSign, crestSide;
    public int startSide;
    public readonly List<GrownStream> streams = new();
    public readonly List<KeptPiece> kept = new();
    public readonly float[] buttresses = new float[3];
    public GrownStream falls;
    public int fallsLip;
    KeptLine[] keptLines;
    readonly float[] oldReef = new float[OldReefBearings];
    readonly float[] breaks;
    readonly float crestTop;
    float peakWobble;
    Vector2 peakTop, westTop, westShoulder, dockFromPeak;
    float highest = float.NaN;
    Vector2 highestAt;

    public GrownHome(IslandPlan old)
    {
        this.old = old;
        oldBare = old.WithoutPath();
        seed = old.seed;
        origin = old.centre;
        village = old.village;
        seaWay = old.villageWay;
        dockHead = old.DockHead;
        facedFrom = origin + FacedFrom;
        wreckLanding = dockHead + IslandPlan.Compass(IslandPlan.WreckBearing) * IslandPlan.WreckAway;
        wreckCentre = IslandPlan.MakeWreck(old.seed, old).centre;
        var gapWay = new Vector2(Mathf.Sin(old.gapBearing * Mathf.Deg2Rad), -Mathf.Cos(old.gapBearing * Mathf.Deg2Rad));
        gap = origin + gapWay * old.reefAt;
        gapOut = gap + gapWay * GapOut;
        length = Long + (Seeded.Plan(Shaped, 1501) - 0.5f) * 80f;
        wide = Wide + (Seeded.Plan(Shaped, 1502) - 0.5f) * 60f;
        peak = Peak + (Seeded.Plan(Shaped, 1503) - 0.5f) * 30f;
        peakAt = PeakAt + (Seeded.Plan(Shaped, 1504) - 0.5f) * 100f;
        knobAt = peakAt + KnobAway + (Seeded.Plan(Shaped, 1505) - 0.5f) * 80f;
        spurAt = peakAt - SpurAway + (Seeded.Plan(Shaped, 1511) - 0.5f) * 60f;
        spineSway = (Seeded.Plan(Shaped, 1506) - 0.5f) * 0.24f;
        spinePhase = Seeded.Plan(Shaped, 1507) * Mathf.PI * 2f;
        eastEnd = EastEnd;
        weatherFrom = -WeatherSteering.Of(Shaped);
        noiseAt = new Vector2(Seeded.Plan(Shaped, 1508) * 4000f, Seeded.Plan(Shaped, 1509) * 4000f);
        crestSide = Seeded.Plan(Shaped, 1512) < 0.5f ? 1 : -1;
        for (int i = 0; i < buttresses.Length; i++) buttresses[i] = -0.6f + i * 0.55f + (Seeded.Plan(Shaped, 1513 + i) - 0.5f) * 0.2f;
        HoldTheTops();
        crestTop = CrestRaw(peakAt);
        FindOldReef();
        LayKept();
        float wanted = (Seeded.Plan(Shaped, 1500) - 0.5f) * 16f, bestClear = float.MinValue;
        turn = wanted;
        for (int k = 0; k <= TurnTries; k++)
        {
            float tried = wanted + ((k & 1) == 0 ? 1f : -1f) * ((k + 1) / 2) * TurnStep;
            Turn(tried, out along, out across);
            startSide = Local(Vector2.zero).y >= 0f ? 1 : -1;
            float clear = LaneClearance();
            if (clear > bestClear)
            {
                bestClear = clear;
                turn = tried;
            }
            if (clear >= 0f) break;
        }
        Turn(turn, out along, out across);
        startSide = Local(Vector2.zero).y >= 0f ? 1 : -1;
        HoldTheTops();
        weatherSign = Vector2.Dot(weatherFrom, across) >= 0f ? 1 : -1;
        var middle = origin + along * (eastEnd + length * 0.5f);
        centre = origin + new Vector2(Mathf.Round((middle.x - origin.x) / Step) * Step, Mathf.Round((middle.y - origin.y) / Step) * Step);
        half = Mathf.Ceil((length * 0.5f + ReefOut * 1.25f + WarpBroad + WarpFine + ReefFall + 30f) / (Step * 2f)) * Step * 2f;
        breaks = new float[2];
        for (int i = 0; i < breaks.Length; i++) breaks[i] = 140f + i * 110f + Seeded.Plan(seed, 1510 + i) * 60f;
        if (seed == Shaped) LayStreams();
        else
        {
            var shaped = ShapedHome.Value;
            foreach (var laid in shaped.streams)
            {
                var stream = laid.Copy();
                BelowTheGround(stream);
                streams.Add(stream);
                if (laid == shaped.falls) falls = stream;
            }
            fallsLip = shaped.fallsLip;
        }
    }

    static readonly System.Lazy<GrownHome> ShapedHome = new(() => new GrownHome(IslandPlan.MakeKeptHome(Shaped)));

    public static GrownHome OnTheShapedSeed => ShapedHome.Value;

    void HoldTheTops()
    {
        peakWobble = Fbm(new Vector2(peakAt / 130f, 3.7f) + noiseAt * 0.001f, 3);
        peakTop = new Vector2(peakAt, Spine(peakAt));
        westTop = new Vector2(knobAt, Spine(knobAt));
        dockFromPeak = Local(facedFrom) - peakTop;
        var toDock = (Local(facedFrom) - westTop).normalized;
        westShoulder = westTop + new Vector2(-toDock.y, toDock.x) * WestBroken;
    }

    void Turn(float degrees, out Vector2 way, out Vector2 side)
    {
        float a = degrees * Mathf.Deg2Rad;
        var west = -Eastward;
        way = new Vector2(west.x * Mathf.Cos(a) - west.y * Mathf.Sin(a), west.x * Mathf.Sin(a) + west.y * Mathf.Cos(a));
        side = new Vector2(-way.y, way.x);
    }

    void LayKept()
    {
        var side = new Vector2(-seaWay.y, seaWay.x);
        kept.Add(new KeptPiece("the village's ground", village, village, VillageGround, false));
        kept.Add(new KeptPiece("the landing beach", old.dockFrom - side * BeachAside, old.dockFrom + side * BeachAside, BeachHalf, false));
        kept.Add(new KeptPiece("the dock and the water off it", old.dockFrom, dockHead + seaWay * DockOut, DockHalf, false));
        KeepLane("the line out from the dock", dockHead, dockHead + seaWay * LineOut, LaneHalf);
        kept.Add(new KeptPiece("the lane to the reef's gap", dockHead, gap, LaneHalf));
        kept.Add(new KeptPiece("the lane out through the gap", gap, gapOut, LaneHalf));
        var ring = new List<Vector2>();
        float b0 = Mathf.Atan2(gap.y - origin.y, gap.x - origin.x);
        float span = ReefSeen / old.reefAt;
        for (float k = -span; k <= span + 1e-4f; k += span / 8f) ring.Add(origin + new Vector2(Mathf.Cos(b0 + k), Mathf.Sin(b0 + k)) * OldReefAt(b0 + k));
        for (int i = 1; i < ring.Count; i++) kept.Add(new KeptPiece("the reef either side of the gap", ring[i - 1], ring[i], ReefHalf));
        KeepLane("the first crossing", dockHead + (wreckCentre - dockHead).normalized * LaneKept, wreckCentre, LaneKept);
        kept.Add(new KeptPiece("the wreck cay", wreckCentre, wreckCentre, WreckHalf));
        KeepLane("the sail out to the forest island", dockHead, dockHead + IslandPlan.Compass(IslandPlan.ForestBearing) * ForestLane, LaneKept);
        var crossingFrom = old.dockFrom + seaWay * (old.dockLength + CrossingOut);
        KeepLane("the sail out from the crossing's start", crossingFrom, crossingFrom + (IslandPlan.ForestCentreFrom(old) - crossingFrom).normalized * ForestLane, LaneHalf);
        kept.Add(new KeptPiece("the start at sea and the bench's views", Vector2.zero, Vector2.zero, StartHalf));
        kept.Add(new KeptPiece("the bench's arrival", global::World.HomeCentre + ArriveWay * ArriveFrom, global::World.HomeCentre + ArriveWay * ArriveTo, LaneHalf));
    }

    void KeepLane(string name, Vector2 from, Vector2 to, float half)
    {
        if (Sailable(old, from, to)) kept.Add(new KeptPiece(name, from, to, half));
    }

    public static bool Sailable(IslandPlan today, Vector2 from, Vector2 to)
    {
        float span = (to - from).magnitude;
        var way = (to - from) / Mathf.Max(span, 1e-3f);
        for (float d = 0f; d <= span; d += LaneStep)
            if (today.Height(from + way * d) > 0f) return false;
        return true;
    }

    float OldReefAt(float angle)
    {
        float b = Mathf.Repeat(angle / (Mathf.PI * 2f), 1f) * OldReefBearings;
        int i = (int)b % OldReefBearings, j = (i + 1) % OldReefBearings;
        return Mathf.Lerp(oldReef[i], oldReef[j], b - Mathf.Floor(b));
    }

    public float LaneClearance()
    {
        float least = float.MaxValue;
        foreach (var piece in kept)
            foreach (var at in Around(piece, Blend))
                if (OldReefDistance(at) >= 0f) least = Mathf.Min(least, ReefMetres(at));
        return least;
    }

    public float LandClearance()
    {
        float least = float.MaxValue;
        foreach (var piece in kept)
        {
            if (!piece.water) continue;
            var way = piece.to - piece.from;
            float span = way.magnitude;
            for (float d = 0f; d <= span; d += 15f)
            {
                var at = piece.from + (span > 1e-3f ? way * (d / span) : Vector2.zero);
                least = Mathf.Min(least, -AshoreNew(Warped(at)) - piece.round - Blend - ShoreClear);
            }
        }
        return least;
    }

    public static IEnumerable<Vector2> Around(KeptPiece piece, float beyond)
    {
        var way = piece.to - piece.from;
        float span = way.magnitude, reach = piece.round + beyond;
        if (span < 1e-3f)
        {
            for (int k = 0; k < 24; k++) yield return piece.from + new Vector2(Mathf.Cos(k * Mathf.PI / 12f), Mathf.Sin(k * Mathf.PI / 12f)) * reach;
            yield break;
        }
        var dir = way / span;
        var aside = new Vector2(-dir.y, dir.x);
        for (float d = 0f; d <= span; d += 15f)
        {
            yield return piece.from + dir * d + aside * reach;
            yield return piece.from + dir * d - aside * reach;
        }
    }

    public float ReefMetres(Vector2 xz)
    {
        const float e = 5f;
        float f = NewReefDistance(xz);
        var grad = new Vector2(NewReefDistance(xz + new Vector2(e, 0f)) - NewReefDistance(xz - new Vector2(e, 0f)), NewReefDistance(xz + new Vector2(0f, e)) - NewReefDistance(xz - new Vector2(0f, e))) / (2f * e);
        return f / Mathf.Max(0.05f, grad.magnitude);
    }

    float landShare = -1f;

    public float LandShare
    {
        get
        {
            if (landShare < 0f) landShare = Mathf.Max(1f, LandArea(this.Height, centre, half) / Mathf.Max(1f, LandArea(old.Height, old.centre, old.half)));
            return landShare;
        }
        set => landShare = value;
    }

    public static float LandArea(System.Func<Vector2, float> height, Vector2 middle, float reach)
    {
        const float every = 6f;
        int cells = Mathf.CeilToInt(reach * 2f / every);
        var rows = new int[cells];
        GridRows.Each(cells, j =>
        {
            for (int i = 0; i < cells; i++)
                if (height(middle + new Vector2(-reach + (i + 0.5f) * every, -reach + (j + 0.5f) * every)) >= PalmGroves.AboveSea) rows[j]++;
        });
        int land = 0;
        foreach (int r in rows) land += r;
        return land * every * every;
    }

    public float SMiddle => eastEnd + length * 0.5f;

    public float ShoreRadius => wide * 0.5f;

    public float WarpMost => WarpBroad * 1.5f + WarpFine;

    public IslandExtent ExtentAt(Vector2 middle) => new IslandExtent(middle, ShoreRadius, length / wide, Mathf.Atan2(along.y, along.x), WarpMost / ShoreRadius, ShoreRadius + ReefOut * 1.25f + WarpMost, Highest);

    public float Highest
    {
        get
        {
            if (float.IsNaN(highest)) FindHighest();
            return highest;
        }
    }

    public Vector2 HighestAt
    {
        get
        {
            if (float.IsNaN(highest)) FindHighest();
            return highestAt;
        }
    }

    void FindHighest()
    {
        lock (kept)
        {
            if (!float.IsNaN(highest)) return;
            FindHighestNow();
        }
    }

    void FindHighestNow()
    {
        var best = Summit;
        float top = Height(best);
        foreach (var (reach, step) in new[] { (TopSearch, TopStep), (TopStep, 1f) })
        {
            var around = best;
            for (float x = -reach; x <= reach; x += step)
                for (float z = -reach; z <= reach; z += step)
                {
                    var at = around + new Vector2(x, z);
                    float h = Height(at);
                    if (h > top)
                    {
                        top = h;
                        best = at;
                    }
                }
        }
        highestAt = best;
        highest = top;
    }

    public float Height(Vector2 xz) => Shape(xz, out _, out _, out _);

    float todaysPeak = float.NaN;

    public float TodaysPeak
    {
        get
        {
            float held = System.Threading.Volatile.Read(ref todaysPeak);
            if (!float.IsNaN(held)) return held;
            lock (oldReef)
            {
                if (float.IsNaN(todaysPeak)) System.Threading.Volatile.Write(ref todaysPeak, InlandPlants.Peak(BeachPlants.Heights(old, out _, out _)));
                return todaysPeak;
            }
        }
    }

    public bool OnTodaysHilltop(Vector2 xz, float share) => old.Height(xz) > share * TodaysPeak;

    public float KeptWeight(Vector2 xz) => Smooth01(KeptOutside(xz) / Blend);

    public float KeptOutside(Vector2 xz) => KeptOutside(xz, out _);

    public float WaterClear(Vector2 xz)
    {
        KeptOutside(xz, out float waterClear);
        return waterClear;
    }

    float KeptOutside(Vector2 xz, out float waterClear)
    {
        float least = float.MaxValue, leastWater = float.MaxValue;
        var all = keptLines;
        if (all == null || all.Length != kept.Count) keptLines = all = kept.ConvertAll(k => new KeptLine(k)).ToArray();
        for (int i = 0; i < all.Length; i++)
        {
            ref readonly var one = ref all[i];
            float outside = one.Outside(xz);
            if (outside < least) least = outside;
            if (one.water && outside < leastWater) leastWater = outside;
        }
        waterClear = leastWater - Blend - ShoreClear;
        return least;
    }

    public float PointAshore(Vector2 xz)
    {
        var rel = xz - village;
        float back = -Vector2.Dot(rel, Eastward), aside = Mathf.Abs(Vector2.Dot(rel, new Vector2(-Eastward.y, Eastward.x)));
        if (back <= 0f) return PointHalf - rel.magnitude;
        float spread = PointSpread * Mathf.Deg2Rad;
        return Mathf.Min((PointHalf + back * Mathf.Tan(spread) - aside) * Mathf.Cos(spread), PointReach - back);
    }

    public string KeptBy(Vector2 xz)
    {
        foreach (var piece in kept)
            if (piece.Outside(xz) <= 0f) return piece.name;
        return null;
    }

    public static float ToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float k = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude));
        return (p - (a + ab * k)).magnitude;
    }

    public float Shape(Vector2 xz, out float coral, out float rock, out float ashore, bool tunnels = true, HillPath path = null)
    {
        float w = Smooth01(KeptOutside(xz, out float waterClear) / Blend);
        if (w <= 0f) return old.Shape(xz, out coral, out rock, out ashore, tunnels);
        float h = Grown(xz, waterClear, out coral, out rock, out ashore, tunnels, true);
        if (w < 1f)
        {
            float oh = oldBare.Shape(xz, out float oc, out float or, out float oa, tunnels);
            coral = Mathf.Lerp(oc, coral, w);
            rock = Mathf.Lerp(or, rock, w);
            ashore = Mathf.Lerp(oa, ashore, w);
            h = Mathf.Lerp(oh, h, w);
        }
        return path != null ? path.Graded(xz, h) : h;
    }

    public bool TunnelsReach(Vector2 xz) => old.TunnelsMayReach(xz) || oldBare.TunnelsMayReach(xz);

    public Vector2 Local(Vector2 xz)
    {
        var d = xz - origin;
        return new Vector2(Vector2.Dot(d, along), Vector2.Dot(d, across));
    }

    public Vector2 World(float s, float t) => origin + along * s + across * t;

    public Vector2 Warped(Vector2 xz)
    {
        var np = xz + noiseAt;
        var warp = new Vector2(IslandPlan.Noise(np * 0.004f + new Vector2(11f, 3f)), IslandPlan.Noise(np * 0.004f + new Vector2(47f, 29f))) * (WarpBroad * 2f)
            + new Vector2(IslandPlan.Noise(np * 0.016f + new Vector2(5f, 61f)), IslandPlan.Noise(np * 0.016f + new Vector2(91f, 17f))) * (WarpFine * 2f);
        float calm = Mathf.Lerp(EastCalm, 1f, Smooth01((Local(xz).x - 50f) / 400f));
        return Local(xz + warp * calm);
    }

    float Taper(float s, float t) => Mathf.Lerp(t * startSide > 0f ? EastNarrow : EastBroad, 1f, Smooth01((s - eastEnd) / (length * TaperReach)));

    public float Breadth(float s, float t)
    {
        float u = Mathf.Abs((s - SMiddle) / (length * 0.5f));
        if (u >= 1f) return 0f;
        return wide * 0.5f * Taper(s, t) * Mathf.Pow(1f - Mathf.Pow(u, Rounding), 1f / Rounding);
    }

    public float Breadth(float s) => 0.5f * (Breadth(s, 1f) + Breadth(s, -1f));

    public float CrestAside(float s)
    {
        float toSummit = Smooth01((s - eastEnd - 150f) / (peakAt - eastEnd - 150f));
        float toWest = Smooth01((s - peakAt) / (knobAt - peakAt));
        return crestSide * (SummitAside * toSummit - (SummitAside + WestAside) * toWest);
    }

    public float Spine(float s) => Breadth(s) * spineSway * Mathf.Sin(s / 700f * Mathf.PI + spinePhase) * Smooth01((s - 100f) / 300f) * 0.5f + CrestAside(s);

    public Vector2 Summit => World(peakAt, Spine(peakAt));

    public Vector2 WestPeak => World(WestTopAt.x, WestTopAt.y);

    float Outline(Vector2 st, float alongReach, float eastReach, float sideReach)
    {
        float s = st.x, t = st.y;
        float hl = length * 0.5f + (s < SMiddle ? eastReach : alongReach);
        float hb = wide * 0.5f * Taper(s, t) + sideReach;
        float u = Mathf.Abs(s - SMiddle) / hl, v = Mathf.Abs(t) / hb;
        float e = Mathf.Pow(Mathf.Pow(u, Rounding) + Mathf.Pow(v, Rounding), 1f / Rounding);
        if (e < 1e-4f) return -hb;
        float k = Mathf.Pow(e, Rounding - 1f);
        float grad = Mathf.Sqrt(Sq(Mathf.Pow(u, Rounding - 1f) / hl) + Sq(Mathf.Pow(v, Rounding - 1f) / hb)) / k;
        return Mathf.Max(-hb, (e - 1f) / Mathf.Max(1e-5f, grad));
    }

    public float AshoreNew(Vector2 st) => -Outline(st, 0f, 0f, 0f);

    float ReefOutAt(float s, Vector2 xz)
    {
        float far = ReefOut * (0.75f + 0.5f * (IslandPlan.Noise((xz + noiseAt) * 0.0025f + new Vector2(71f, 13f)) + 0.5f));
        return Mathf.Lerp(ReefOutEast, far, Smooth01((s - 50f) / 450f));
    }

    public float NewReefDistance(Vector2 xz) => NewReefDistance(xz, Warped(xz), WaterClear(xz));

    float NewReefDistance(Vector2 xz, Vector2 st, float waterClear)
    {
        float reach = ReefOutAt(st.x, xz);
        return SMax(Outline(st, reach, ReefOutEast, reach), -waterClear, ClearRound);
    }

    public float OldReefDistance(Vector2 xz)
    {
        var d = xz - origin;
        float b = Mathf.Repeat(Mathf.Atan2(d.y, d.x) / (Mathf.PI * 2f), 1f) * OldReefBearings;
        int i = (int)b % OldReefBearings, j = (i + 1) % OldReefBearings;
        return d.magnitude - Mathf.Lerp(oldReef[i], oldReef[j], b - Mathf.Floor(b));
    }

    public float ReefDistance(Vector2 xz) => SMin(NewReefDistance(xz), OldReefDistance(xz), JoinRound);

    float RidgeRaw(float s)
    {
        float foot = FootHigh * Smooth01((s - eastEnd) / FootRise) * (1f - Smooth01((s - (eastEnd + length - WestFoot)) / WestFoot));
        float main = peak * Mathf.Exp(-Sq((s - peakAt) / (s <= peakAt ? EastFall : WestFall)));
        float spur = peak * SpurShare * Mathf.Exp(-Sq((s - spurAt) / SpurFall));
        float joined = Mathf.Pow(Mathf.Pow(foot, CrestJoin) + Mathf.Pow(main, CrestJoin) + Mathf.Pow(spur, CrestJoin), 1f / CrestJoin);
        float wobble = 1f + CrestWobble * 2f * (Fbm(new Vector2(s / 130f, 3.7f) + noiseAt * 0.001f, 3) - peakWobble) * Smooth01(Mathf.Abs(s - peakAt) / 60f);
        return joined * wobble;
    }

    float Joined(float a, float b) => Mathf.Pow(Mathf.Pow(a, CrestJoin) + Mathf.Pow(b, CrestJoin), 1f / CrestJoin);

    float CrestRaw(float s) => Joined(RidgeRaw(s), WestRaw(new Vector2(s, Spine(s))));

    public float CrestHeight(float s) => CrestRaw(s) * peak / Mathf.Max(1f, crestTop);

    public Vector2 WestTopAt => westTop;

    public Vector2 WestShoulderAt => westShoulder;

    float WestRaw(Vector2 st) => SMax(Dome(st, WestTopAt, peak * KnobShare), Dome(st, WestShoulderAt, peak * KnobShare * WestBrokenShare), WestSoft);

    float Dome(Vector2 st, Vector2 top, float high)
    {
        var off = st - top;
        var way = off / Mathf.Max(1e-3f, off.magnitude);
        float u = off.magnitude / (WestRound * (1f + WestUneven * 2f * Fbm(way * 1.1f + noiseAt * 0.001f + new Vector2(5f, 3f), 2)));
        if (u >= 1f) return 0f;
        float rounded = (Mathf.Sqrt(u * u + WestTop * WestTop) - WestTop) / (Mathf.Sqrt(1f + WestTop * WestTop) - WestTop);
        return high * Mathf.Pow(1f - rounded, WestFlank);
    }

    public float Relief(Vector2 st)
    {
        float s = st.x, t = st.y;
        float breadth = Breadth(s);
        if (breadth <= 1f) return 0f;
        float spine = Spine(s);
        float sideHalf = t >= spine ? Breadth(s, 1f) - spine : Breadth(s, -1f) + spine;
        if (sideHalf <= 1f) return 0f;
        float a = Mathf.Abs(t - spine) / sideHalf;
        if (a >= 1f) return 0f;
        float rounded = (Mathf.Sqrt(a * a + Crest * Crest) - Crest) / (Mathf.Sqrt(1f + Crest * Crest) - Crest);
        float scale = peak / Mathf.Max(1f, crestTop);
        float e = RidgeRaw(s) * scale;
        float sharp = PeakSharp * Mathf.Exp(-Sq((s - peakAt) / PeakSharpReach));
        float ridge = e * Mathf.Pow(1f - rounded, Flank + sharp);
        ridge += Buttress(st, ridge);
        float bend = Fbm(new Vector2(s * 0.004f, a * 1.3f) + noiseAt * 0.002f, 2) * 70f;
        var q = new Vector2((s + bend) * GullyEvery, a * GullyDown + (t >= spine ? 0f : 41f)) + noiseAt * 0.003f;
        float mid = Smooth01(a / 0.22f) * (1f - Smooth01((a - 0.62f) / 0.38f));
        ridge = Mathf.Max(0f, ridge + GullyShare * e * mid * Gully(q));
        float west = WestRaw(st) * scale;
        if (west <= 0f) return ridge;
        var off = st - WestTopAt;
        float u = off.magnitude / WestRound;
        var way = off / Mathf.Max(1e-3f, off.magnitude);
        var wind = new Vector2(Fbm(way * 1.7f + new Vector2(u * 1.3f, 31f) + noiseAt * 0.002f, 2), Fbm(way * 1.7f + new Vector2(u * 1.3f, 77f) + noiseAt * 0.002f, 2)) * WestWind;
        var w = way * WestAround + wind + new Vector2(u, u * 0.7f) * WestGullies + noiseAt * 0.003f;
        float wmid = Smooth01((u - WestTop * 0.5f) / 0.22f) * (1f - Smooth01((u - 0.6f) / 0.4f));
        float deep = 0.35f + 0.65f * Smooth01(Fbm(way * 2.3f + new Vector2(u * 2f, 151f) + noiseAt * 0.002f, 2) * 2f + 0.5f);
        west = Mathf.Max(0f, west + WestSpurs(off, u, west) + GullyShare * WestFine * peak * KnobShare * wmid * deep * Gully(w));
        return Joined(ridge, west);
    }

    float WestSpurs(Vector2 off, float u, float high)
    {
        float r = off.magnitude;
        if (r < 1f) return 0f;
        float most = 0f, bearing = Mathf.Atan2(off.y, off.x) * Mathf.Rad2Deg;
        for (int i = 0; i < WestSpurCount; i++)
        {
            float at = (i + Seeded.Plan(Shaped, 1540 + i) * 0.6f) * 360f / WestSpurCount;
            float bend = Fbm(new Vector2(u * 2.2f, i * 7.3f) + noiseAt * 0.002f, 2) * 40f;
            float aside = Mathf.Abs(Mathf.DeltaAngle(bearing, at + bend)) * Mathf.Deg2Rad * r;
            most = Mathf.Max(most, Mathf.Exp(-Sq(aside / (ButtressWide + ButtressSpread * r))));
        }
        float amp = WestSpurHigh * Smooth01((u - 0.08f) / 0.25f) * (1f - Smooth01((u - 0.55f) / 0.4f)) * Mathf.Clamp01(high / 50f);
        return amp * (most - ButtressGully);
    }

    static float Gully(Vector2 q)
    {
        float c1 = Sq(1f - Mathf.Abs(2f * IslandPlan.Noise(q)));
        float c2 = Sq(1f - Mathf.Abs(2f * IslandPlan.Noise(Rotate(q) * 2.1f + new Vector2(17f, 5f))));
        return 0.47f - c1 - 0.45f * c2;
    }

    public float Buttress(Vector2 st, float high)
    {
        var v = st - peakTop;
        float r = v.magnitude;
        if (r < 1f || r > ButtressTo * 1.6f) return 0f;
        float phi = Vector2.SignedAngle(dockFromPeak, v) * Mathf.Deg2Rad;
        float most = 0f;
        foreach (float at in buttresses)
        {
            float bend = Mathf.Sin(r / 230f + at * 3f) * 0.12f;
            float aside = Mathf.Abs(Mathf.DeltaAngle(phi * Mathf.Rad2Deg, (at + bend) * Mathf.Rad2Deg)) * Mathf.Deg2Rad * r;
            most = Mathf.Max(most, Mathf.Exp(-Sq(aside / (ButtressWide + ButtressSpread * r))));
        }
        float facing = Mathf.Clamp01(1.4f - Mathf.Abs(phi) / 1.1f);
        float amp = ButtressHigh * Smooth01((r - ButtressFrom) / 140f) * (1f - Smooth01((r - ButtressTo * 0.7f) / (ButtressTo * 0.8f))) * facing * Mathf.Clamp01(high / 50f);
        return amp * (most - ButtressGully);
    }

    public float Grown(Vector2 xz, out float coral, out float rock, out float ashore, bool tunnels, bool valleys) => Grown(xz, WaterClear(xz), out coral, out rock, out ashore, tunnels, valleys);

    float Grown(Vector2 xz, float waterClear, out float coral, out float rock, out float ashore, bool tunnels, bool valleys)
    {
        var np = xz + noiseAt;
        float n = IslandPlan.Noise(np * 0.03f) * 0.6f + IslandPlan.Noise(np * 0.11f) * 0.25f;
        var st = Warped(xz);
        float dNew = NewReefDistance(xz, st, waterClear), dOld = OldReefDistance(xz);
        float dReef = SMin(dNew, dOld, JoinRound);
        float floorIn = -Lagoon * (0.75f + 0.9f * (IslandPlan.Noise(np * 0.02f + new Vector2(7f, 7f)) + 0.5f)) - n * 0.6f;
        float reefAcross = ReefWidth * (0.55f + 0.95f * (IslandPlan.Noise(np * 0.006f + new Vector2(23f, 71f)) + 0.5f));
        float reefShape = Mathf.Exp(-Sq(dReef / (reefAcross * 0.5f)));
        float open = 1f;
        var fromMiddle = xz - centre;
        float bearing = Mathf.Repeat(Mathf.Atan2(fromMiddle.y, fromMiddle.x) * Mathf.Rad2Deg - Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg, 360f);
        foreach (float at in breaks)
            open = Mathf.Min(open, Mathf.Clamp01(Mathf.Abs(Mathf.DeltaAngle(bearing, at)) * Mathf.Deg2Rad * fromMiddle.magnitude / BreakWidth * 2f - 0.6f));
        float crest = Mathf.Max(0.15f, ReefTop + n * 0.35f + IslandPlan.Noise(np * 0.21f) * 0.45f);
        float reefDepth = Mathf.Lerp(1.15f, crest, open);
        float floor = dReef < 0f ? floorIn : Mathf.Lerp(floorIn, -Deep, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(dReef / ReefFall)));
        float sea = Mathf.Max(floor, Mathf.Lerp(floor, -reefDepth, reefShape));
        coral = reefShape * open;
        rock = 0f;
        float aNew = AshoreNew(st);
        bool nearOld = (xz - origin).sqrMagnitude < OldReach * OldReach;
        float oh = 0f, oc = 0f, or = 0f, oa = -1000f;
        if (nearOld) oh = oldBare.Shape(xz, out oc, out or, out oa, tunnels);
        aNew = SMin(SMax(aNew, PointAshore(xz), OldJoin), waterClear, ClearRound);
        ashore = nearOld ? SMax(aNew, oa, OldSeam) : aNew;
        if (ashore < -16f && dReef < -reefAcross)
        {
            float head = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((IslandPlan.Noise(np * 0.075f + new Vector2(123f, 45f)) - 0.27f) / 0.1f));
            head *= Mathf.Clamp01((-ashore - 16f) / 10f) * Mathf.Clamp01((-dReef - reefAcross) / 10f);
            sea = Mathf.Lerp(sea, Mathf.Max(sea, -0.9f + n * 0.5f), head);
            coral = Mathf.Max(coral, head);
        }
        float oldShare = nearOld ? Smooth01((dNew - dOld) / 120f + 0.5f) : 0f;
        if (oldShare > 0f)
        {
            sea = Mathf.Lerp(sea, oh, oldShare);
            coral = Mathf.Lerp(coral, oc, oldShare);
            rock = Mathf.Lerp(rock, or, oldShare);
        }
        float h = sea;
        if (ashore > -12f)
        {
            float beach = Mathf.Lerp(6f, 22f, IslandPlan.Noise(np * 0.004f + new Vector2(83f, 83f)) + 0.5f);
            float high = Relief(st);
            high = Mathf.Max(0f, high + (Fbm(np * 0.028f + new Vector2(5f, 9f), 3) * 5f + IslandPlan.Noise(np * 0.1f) * 1.2f) * Mathf.Clamp01(high / 25f + 0.2f));
            float up = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((ashore - beach * 0.5f) / (beach * 0.5f + 50f)));
            float land = Mathf.SmoothStep(floorIn, 1.15f + n * 0.5f, Mathf.Clamp01((ashore + 12f) / (12f + beach))) + high * up;
            land += 2.4f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((ashore - beach) / 26f));
            h = Mathf.Max(h, land);
        }
        if (nearOld && oa > -20f)
        {
            float keep = Smooth01((oa + 20f) / 10f);
            h = Mathf.Lerp(h, SMax(h, oh, Mathf.Max(1e-3f, OldLift * Smooth01(oh / OldLift))), keep);
            rock = Mathf.Lerp(rock, Mathf.Max(rock, or), keep);
        }
        if (valleys)
        {
            h = Carved(xz, h);
        }
        return h;
    }

    float Deltas(Vector2 xz, float h)
    {
        foreach (var stream in streams)
        {
            var q = xz - stream.mouth;
            if (q.sqrMagnitude > Sq(DeltaReach * 1.6f)) continue;
            float ahead = Vector2.Dot(q, stream.outward);
            if (ahead < -DeltaReach * 0.4f) continue;
            float aside = Vector2.Dot(q, new Vector2(-stream.outward.y, stream.outward.x));
            float k = Mathf.Clamp01(ahead / DeltaReach);
            float spread = DeltaReach * (0.35f + 0.55f * k);
            var np = xz + noiseAt;
            float r = Mathf.Sqrt(Sq(Mathf.Max(0f, ahead) / DeltaReach) + Sq(aside / spread)) + IslandPlan.Noise(np * 0.05f + new Vector2(301f, 7f)) * 0.35f;
            float lobe = (1f - Smooth01((r - 0.55f) / 0.5f)) * Smooth01(WaterClear(xz) / ShoreClear);
            if (lobe <= 0f) continue;
            float top = DeltaTop - DeltaFall * k + IslandPlan.Noise(np * 0.09f) * 0.2f;
            if (top > h) h = Mathf.Lerp(h, top, lobe);
        }
        return h;
    }

    public float Carved(Vector2 xz, float h)
    {
        System.Span<float> offs = stackalloc float[streams.Count];
        System.Span<float> beds = stackalloc float[streams.Count];
        for (int i = 0; i < streams.Count; i++)
        {
            var stream = streams[i];
            if (!Inside(stream, xz)) continue;
            float valley = Valley(stream, xz, out float floorBed);
            offs[i] = Nearest(stream, xz, out float bed);
            beds[i] = bed;
            h = Mathf.Max(SMin(h, valley, Shoulder + ShoulderShare * Mathf.Clamp(h - floorBed, 0f, ShoulderMost)), Mathf.Min(h, bed));
        }
        h = Deltas(xz, h);
        for (int i = 0; i < streams.Count; i++)
        {
            if (!Inside(streams[i], xz)) continue;
            float d = offs[i], bed = beds[i];
            if (d < StreamHalf) h = Mathf.Min(h, bed - StreamCut * (1f - Sq(d / StreamHalf)));
        }
        return h;
    }

    static bool Inside(GrownStream stream, Vector2 xz) => xz.x >= stream.low.x && xz.y >= stream.low.y && xz.x <= stream.high.x && xz.y <= stream.high.y;

    static float Valley(GrownStream stream, Vector2 xz, out float floorBed)
    {
        var runs = stream.AxisRuns;
        System.Span<float> away = stackalloc float[runs.Count], offs = stackalloc float[stream.axis.Count], shares = stackalloc float[stream.axis.Count];
        System.Span<bool> known = stackalloc bool[runs.Count];
        float least = float.MaxValue;
        for (int run = runs.Away(xz, away), looked = 0; looked < runs.Count; looked++, run = (run + 1) % runs.Count)
        {
            if (away[run] > least) continue;
            known[run] = true;
            for (int i = runs.From(run), to = runs.To(run); i < to; i++) least = Mathf.Min(least, offs[i] = Mathf.Sqrt(runs.SquareFrom(i, xz, out shares[i])));
        }
        float weights = 0f, bed = 0f, floor = 0f, sides = 0f;
        for (int run = 0; run < runs.Count; run++)
        {
            if (away[run] > least + ValleySoft * 6f) continue;
            for (int i = runs.From(run), to = runs.To(run); i < to; i++)
            {
                if (!known[run]) offs[i] = Mathf.Sqrt(runs.SquareFrom(i, xz, out shares[i]));
                float d = offs[i], k = shares[i];
                if (d > least + ValleySoft * 6f) continue;
                float w = Mathf.Exp(-(d - least) / ValleySoft);
                weights += w;
                bed += w * Mathf.Lerp(stream.bed[i - 1], stream.bed[i], k);
                floor += w * Mathf.Lerp(stream.floor[i - 1], stream.floor[i], k);
                sides += w * Mathf.Lerp(stream.side[i - 1], stream.side[i], k);
            }
        }
        bed /= weights;
        floorBed = bed;
        floor /= weights;
        sides /= weights;
        float off = Mathf.Max(0f, least - ValleySoft * Mathf.Log(weights) * 0.5f - floor);
        off = SMax(off, 0f, 2f);
        return bed + off * sides + off * off * SideCurve;
    }

    public static float Nearest(GrownStream stream, Vector2 xz, out float bed) => Nearest(stream, xz, out bed, out _, out _, out _);

    public static float Nearest(GrownStream stream, Vector2 xz, out float bed, out float floorHalf, out float sides, out float down)
    {
        float best = float.MaxValue;
        bed = 0f;
        floorHalf = FloorTop;
        sides = SideTop;
        down = 0f;
        var runs = stream.WaterRuns;
        if (runs.Count == 0) return Mathf.Sqrt(best);
        System.Span<float> away = stackalloc float[runs.Count];
        int nearest = runs.Away(xz, away), at = 0;
        float within = float.MaxValue, along = 0f;
        for (int i = runs.From(nearest), to = runs.To(nearest); i < to; i++) within = Mathf.Min(within, runs.SquareFrom(i, xz, out _));
        within = Mathf.Sqrt(within);
        for (int run = 0; run < runs.Count; run++)
        {
            if (away[run] > within) continue;
            for (int i = runs.From(run), to = runs.To(run); i < to; i++)
            {
                float d = runs.SquareFrom(i, xz, out float k);
                if (d >= best) continue;
                best = d;
                at = i;
                along = k;
            }
        }
        bed = Mathf.Lerp(stream.bed[at - 1], stream.bed[at], along);
        floorHalf = Mathf.Lerp(stream.floor[at - 1], stream.floor[at], along);
        sides = Mathf.Lerp(stream.side[at - 1], stream.side[at], along);
        down = Mathf.Lerp(stream.down[at - 1], stream.down[at], along);
        return Mathf.Sqrt(best);
    }

    public float StreamDistance(Vector2 xz) => StreamDistance(xz, out _);

    public float StreamDistance(Vector2 xz, out float down)
    {
        float best = float.MaxValue;
        down = 0f;
        foreach (var stream in streams)
        {
            float d = Nearest(stream, xz, out _, out _, out _, out float k);
            if (d < best)
            {
                best = d;
                down = k;
            }
        }
        return best;
    }

    void FindOldReef()
    {
        for (int k = 0; k < OldReefBearings; k++)
        {
            float a = k * Mathf.PI * 2f / OldReefBearings;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float best = -1e9f, at = old.reefAt;
            for (float r = old.reefAt * 0.6f; r <= old.reefAt * 1.6f; r += 2f)
            {
                float h = old.Shape(origin + way * r, out float coral, out _, out float ashore, false);
                if (coral > 0.3f && ashore < -10f && h > best)
                {
                    best = h;
                    at = r;
                }
            }
            oldReef[k] = at;
        }
    }

    Vector2 CrestPoint(float s)
    {
        Vector2 best = World(s, Spine(s));
        float top = float.MinValue;
        for (float t = -160f; t <= 160f; t += 4f)
        {
            var at = World(s, Spine(s) + t);
            float h = Grown(at, out _, out _, out _, true, false);
            if (h > top)
            {
                top = h;
                best = at;
            }
        }
        return best;
    }

    void LayStreams()
    {
        var plans = new[]
        {
            (side: weatherSign, from: peakAt, to: 230f + Seeded.Plan(Shaped, 1524) * 80f),
            (side: -weatherSign, from: (peakAt + knobAt) * 0.5f + (Seeded.Plan(Shaped, 1522) - 0.5f) * 40f, to: peakAt - 60f + Seeded.Plan(Shaped, 1525) * 80f),
            (side: crestSide, from: knobAt + 30f + (Seeded.Plan(Shaped, 1523) - 0.5f) * 40f, to: knobAt + 260f + Seeded.Plan(Shaped, 1526) * 60f),
        };
        int count = plans.Length;
        for (int i = 0; i < count; i++)
        {
            var p = plans[i];
            bool hanging = i == 0;
            var head = hanging ? HangingHead() : CrestPoint(p.from) + across * (p.side * InnerFlank);
            var stream = new GrownStream { weatherSide = p.side == weatherSign };
            int lip = hanging ? Mathf.RoundToInt((HangLip - HangFrom) / StreamStep) : -1;
            var target = World(p.to, p.side * (Breadth(p.to) + 80f));
            float phase = Seeded.Plan(Shaped, 1527 + i) * Mathf.PI * 2f;
            float wave = BendEvery * (0.85f + 0.3f * Seeded.Plan(Shaped, 1533 + i));
            float meanderPhase = Seeded.Plan(Shaped, 1536 + i) * Mathf.PI * 2f;
            var walk = new List<Vector2> { head };
            var heading = (target - head).normalized;
            var pos = head;
            float walked = 0f, ashoreAt = -1f;
            while (walked < 2500f)
            {
                float here = Grown(pos, out _, out _, out _, true, false);
                if (ashoreAt < 0f && here < 0f) ashoreAt = walked;
                if (ashoreAt >= 0f && walked - ashoreAt >= Beyond) break;
                var fall = -new Vector2(Grown(pos + new Vector2(FallReach, 0f), out _, out _, out _, true, false) - Grown(pos - new Vector2(FallReach, 0f), out _, out _, out _, true, false),
                    Grown(pos + new Vector2(0f, FallReach), out _, out _, out _, true, false) - Grown(pos - new Vector2(0f, FallReach), out _, out _, out _, true, false));
                var toward = (target - pos).normalized;
                var want = ashoreAt >= 0f || fall.sqrMagnitude < 1e-6f ? heading : (fall.normalized * FallPull + toward * (1f - FallPull)).normalized;
                if (ashoreAt < 0f && walked > (target - head).magnitude * Strayed) want = (want + across * (p.side * 2f)).normalized;
                want = (want + new Vector2(-want.y, want.x) * (BendShare * Mathf.Sin(walked / wave * Mathf.PI * 2f + phase))).normalized;
                if (hanging && walked < HangLip - HangFrom + FallsOpen) want = ((facedFrom - pos).normalized * FallsFacing + want * (1f - FallsFacing)).normalized;
                foreach (var other in streams)
                {
                    float apart = ToPolyline(other.axis, pos);
                    if (apart < Apart) want = (want + (pos - Closest(other.axis, pos)).normalized * (1f - apart / Apart) * 1.5f).normalized;
                }
                heading = (heading * Inertia + want * (1f - Inertia)).normalized;
                pos += heading * StreamStep;
                walked += StreamStep;
                walk.Add(pos);
            }
            var coast = walk[Mathf.Clamp(Mathf.RoundToInt(ashoreAt / StreamStep), 0, walk.Count - 1)];
            if (ashoreAt < 0f) ashoreAt = walked;
            float span = Mathf.Max(StreamStep, ashoreAt);
            float prev = float.MaxValue;
            for (int k = 0; k < walk.Count; k++)
            {
                float d = k * StreamStep, u = Mathf.Clamp01(d / span);
                var at = walk[k];
                float ground = Grown(at, out _, out _, out _, true, false);
                float depth = Mathf.Lerp(HeadDepth, MidDepth, Smooth01(u / 0.4f)) * (1f - Smooth01((u - 0.55f) / 0.42f));
                if (hanging) depth = k <= lip ? HeadDepth + 2f : depth + FallsDrop * (1f - Smooth01((d - lip * StreamStep) / FallsReach));
                depth = Mathf.Min(depth, Mathf.Max(0f, ground) * DepthShare);
                float bed = d > span ? MouthBed : Mathf.Max(MouthBed, Mathf.Min(ground - depth, prev - MinFall * StreamStep));
                bed = Mathf.Min(bed, prev);
                stream.axis.Add(at);
                stream.bed.Add(bed);
                stream.down.Add(u);
                stream.floor.Add(FloorTop);
                stream.side.Add(Mathf.Lerp(SideTop, SideMouth, Smooth01((u - 0.1f) / 0.9f)));
                prev = bed;
            }
            if (hanging && lip > 0 && lip < stream.bed.Count - 2)
            {
                var upper = stream.bed.GetRange(0, lip + 1);
                var lower = stream.bed.GetRange(lip + 1, stream.bed.Count - lip - 1);
                Smoothed(upper, BedSmoothing);
                Smoothed(lower, BedSmoothing);
                lower[0] = Mathf.Min(lower[0], upper[^1] - FallsDrop * 0.9f);
                for (int k = 1; k < lower.Count; k++) lower[k] = Mathf.Min(lower[k], lower[k - 1]);
                stream.bed.Clear();
                stream.bed.AddRange(upper);
                stream.bed.AddRange(lower);
            }
            else Smoothed(stream.bed, BedSmoothing);
            for (int k = 0; k < stream.floor.Count; k++) stream.floor[k] = k <= lip ? HangFloor : Mathf.Lerp(FloorTop, FloorMouth, Smooth01((Floodplain - stream.bed[k]) / Floodplain));
            for (int k = 0; k < stream.axis.Count; k++)
            {
                var tangent = (stream.axis[Mathf.Min(k + 1, stream.axis.Count - 1)] - stream.axis[Mathf.Max(k - 1, 0)]).normalized;
                var normal = new Vector2(-tangent.y, tangent.x);
                float d = k * StreamStep;
                float room = Mathf.Max(0f, stream.floor[k] - StreamHalf - 2f) * MeanderShare * Smooth01((stream.down[k] - 0.6f) / 0.3f) * (1f - Smooth01((d - span) / 20f));
                float meander = Mathf.Sin(d / MeanderEvery * Mathf.PI * 2f + meanderPhase) + 0.35f * Mathf.Sin(d / MeanderEvery * Mathf.PI * 4.3f + meanderPhase * 1.7f);
                stream.at.Add(stream.axis[k] + normal * (room * meander / 1.35f));
            }
            BelowTheGround(stream);
            stream.mouth = coast;
            stream.outward = (stream.at[^1] - stream.at[stream.at.Count - 1 - Mathf.Min(stream.at.Count - 1, (int)(Beyond / StreamStep))]).normalized;
            var lo = new Vector2(float.MaxValue, float.MaxValue);
            var hi = new Vector2(float.MinValue, float.MinValue);
            foreach (var q in stream.axis)
            {
                lo = Vector2.Min(lo, q);
                hi = Vector2.Max(hi, q);
            }
            stream.low = lo - new Vector2(CarveReach, CarveReach);
            stream.high = hi + new Vector2(CarveReach, CarveReach);
            streams.Add(stream);
            if (hanging)
            {
                falls = stream;
                fallsLip = lip;
            }
        }
    }

    void BelowTheGround(GrownStream stream)
    {
        for (int k = 0; k < stream.at.Count; k++)
        {
            float below = Mathf.Min(Grown(stream.at[k], out _, out _, out _, true, false), Grown(stream.axis[k], out _, out _, out _, true, false)) - 0.05f;
            stream.bed[k] = Mathf.Max(MouthBed, Mathf.Min(stream.bed[k], below));
            if (k > 0) stream.bed[k] = Mathf.Min(stream.bed[k], stream.bed[k - 1]);
        }
    }

    Vector2 HangingHead()
    {
        var top = new Vector2(peakAt, Spine(peakAt));
        var toDock = (Local(facedFrom) - top).normalized;
        float mid = (buttresses[0] + buttresses[1]) * 0.5f;
        var way = new Vector2(toDock.x * Mathf.Cos(mid) - toDock.y * Mathf.Sin(mid), toDock.x * Mathf.Sin(mid) + toDock.y * Mathf.Cos(mid));
        var st = top + way * HangFrom;
        return World(st.x, st.y);
    }

    public List<Vector2> OldHillTops()
    {
        var tops = new List<Vector2>();
        var way = new Vector2(Mathf.Cos(old.ridge), Mathf.Sin(old.ridge));
        var side = new Vector2(-way.y, way.x);
        for (int i = 0; i < old.hills; i++)
        {
            float place = old.hills > 1 ? Mathf.Lerp(-0.55f, 0.55f, (i + Seeded.Plan(old.seed, 300 + i) * 0.6f + 0.2f) / old.hills) : (Seeded.Plan(old.seed, 300) - 0.5f) * 0.3f;
            tops.Add(old.centre + (way * place + side * ((Seeded.Plan(old.seed, 310 + i) - 0.5f) * 0.35f)) * old.radius);
        }
        return tops;
    }

    public Vector2 FallsAt => falls.at[Mathf.Clamp(fallsLip, 0, falls.at.Count - 1)];

    static float ToPolyline(List<Vector2> line, Vector2 p)
    {
        float best = float.MaxValue;
        for (int i = 1; i < line.Count; i++) best = Mathf.Min(best, ToSegment(p, line[i - 1], line[i]));
        return best;
    }

    static Vector2 Closest(List<Vector2> line, Vector2 p)
    {
        var best = line[0];
        foreach (var q in line)
            if ((q - p).sqrMagnitude < (best - p).sqrMagnitude) best = q;
        return best;
    }

    static void Smoothed(List<float> bed, int passes)
    {
        var copy = new float[bed.Count];
        for (int pass = 0; pass < passes; pass++)
        {
            bed.CopyTo(copy);
            for (int k = 1; k < bed.Count - 1; k++) bed[k] = (copy[k - 1] + copy[k] * 2f + copy[k + 1]) * 0.25f;
        }
        for (int k = 1; k < bed.Count; k++) bed[k] = Mathf.Min(bed[k], bed[k - 1]);
    }

    public float TopFrom => peak - TopBelowPeak;

    public float Wetness(Vector2 xz) => Wetness(xz, out _);

    public float Wetness(Vector2 xz, out float slope) => Wetness(xz, Height(xz), out slope);

    float Wetness(Vector2 xz, float h, out float slope)
    {
        const float e = 6f;
        float gx = (Height(xz + new Vector2(e, 0f)) - Height(xz - new Vector2(e, 0f))) / (2f * e);
        float gz = (Height(xz + new Vector2(0f, e)) - Height(xz - new Vector2(0f, e))) / (2f * e);
        var downhill = -new Vector2(gx, gz);
        slope = downhill.magnitude;
        float facing = slope > 1e-4f ? Vector2.Dot(downhill / slope, weatherFrom) * Mathf.Clamp01(slope * 5f) : 0f;
        var st = Warped(xz);
        float shade = Mathf.Clamp((st.y - Spine(st.x)) * weatherSign / ShadeReach, -1f, 1f);
        float ridge = Mathf.Clamp01(CrestHeight(Mathf.Clamp(st.x, eastEnd, eastEnd + length)) / 140f);
        float wet = 0.42f + 0.22f * facing + 0.15f * shade * ridge + 0.35f * Mathf.Clamp01((h - 90f) / (CapBase - 90f));
        float toStream = StreamDistance(xz);
        if (toStream < 50f) wet += 0.3f * (1f - toStream / 50f);
        float weight = Smooth01(KeptOutside(xz, out float waterClear) / Blend);
        if (weight > 0f)
        {
            float uncarved = Grown(xz, waterClear, out _, out _, out _, true, false);
            float hollow = uncarved - (weight >= 1f ? h : Carved(xz, uncarved));
            wet += 0.2f * Mathf.Clamp01(hollow / 12f);
        }
        wet -= 0.16f * Mathf.Clamp01((slope - 0.35f) / 0.4f);
        wet += 0.08f * Fbm((xz + noiseAt) * 0.01f + new Vector2(61f, 3f), 2);
        if (h >= CapBase) wet = Mathf.Max(wet, 0.8f);
        return Mathf.Clamp01(wet);
    }

    public GrownZone Zone(Vector2 xz)
    {
        float h = Shape(xz, out float coral, out _, out float ashore);
        if (h < -0.2f) return coral > 0.4f ? GrownZone.Reef : h > -9f ? GrownZone.Lagoon : GrownZone.Deep;
        var np = xz + noiseAt;
        float jit = Fbm(np * 0.012f + new Vector2(13f, 37f), 3);
        float fine = IslandPlan.Noise(np * 0.06f + new Vector2(3f, 91f));
        if (h <= StrandTo + jit * 1.5f && ashore < StrandReach + jit * 12f) return GrownZone.Strand;
        float wet = Wetness(xz, h, out float slope);
        if (h >= TopFrom + jit * 18f + fine * 4f) return GrownZone.Top;
        float cap = CapBase - (wet - 0.7f) * 50f + jit * 22f + fine * 5f;
        if (h >= cap) return GrownZone.CloudForest;
        float toStream = StreamDistance(xz, out float down);
        if (toStream < BankReach * (0.6f + 1.1f * down) + (jit + fine) * 6f && h < CapBase) return GrownZone.StreamBank;
        float fromVillage = (xz - village).magnitude;
        float plots = IslandPlan.Noise(np * 0.03f + new Vector2(211f, 5f)) + fine * 0.3f;
        bool garden = h <= GardensTo + jit * 10f && slope < GardensSlope + fine * 0.05f && fromVillage < GardensReach + jit * 140f && wet > 0.3f
            && plots > -0.6f + 0.7f * Smooth01(fromVillage / GardensReach);
        if (garden && h > 4f && ashore > 22f) return GrownZone.Gardens;
        if (h <= ScrubTo + jit * 5f && ashore < ScrubReach + jit * 25f) return GrownZone.SaltScrub;
        if (garden) return GrownZone.Gardens;
        if (h >= MontaneFrom - (wet - 0.55f) * 120f + jit * 20f + fine * 6f && wet >= MontaneWet + jit * 0.08f) return GrownZone.Montane;
        if (wet < LeeDry + jit * 0.08f + fine * 0.03f && h > ScrubTo) return GrownZone.DryLee;
        return GrownZone.Lowland;
    }

    static Vector2 Rotate(Vector2 p) => new Vector2(p.x * 0.8f - p.y * 0.6f, p.x * 0.6f + p.y * 0.8f);

    static float Fbm(Vector2 p, int octaves)
    {
        float sum = 0f, amp = 0.5f, norm = 0f;
        for (int i = 0; i < octaves; i++)
        {
            sum += IslandPlan.Noise(p) * 2f * amp;
            norm += amp;
            p = Rotate(p) * 2.03f + new Vector2(19.1f, 7.3f);
            amp *= 0.5f;
        }
        return sum / norm * 0.5f;
    }

    static float Smooth01(float x)
    {
        x = Mathf.Clamp01(x);
        return x * x * (3f - 2f * x);
    }

    static float Sq(float x) => x * x;

    static float SMin(float a, float b, float k)
    {
        float h = Mathf.Clamp01(0.5f + 0.5f * (b - a) / k);
        return Mathf.Lerp(b, a, h) - k * h * (1f - h);
    }

    static float SMax(float a, float b, float k) => -SMin(-a, -b, k);
}
