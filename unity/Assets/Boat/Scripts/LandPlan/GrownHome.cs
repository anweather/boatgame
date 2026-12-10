// The home island grown (C151, the island sizes study, section 3): today's home kept to the centimetre round its village and on the village's sea side, a ridge of about 300 m rising west of it with valleys, streams, beaches, a lagoon and a reef, and the bands of height and wetness the island flora's zones stand in; plain sums of today's home plan and the seed.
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
    public readonly List<float> bed = new();
    public readonly List<float> floor = new();
    public bool weatherSide;
    public Vector2 low, high;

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

public sealed class GrownHome
{
    public const float Kept = 150f, Blend = 60f, Step = 3f, LaneKept = 80f, ForestLane = 1500f, TurnStep = 2f;
    public const int TurnTries = 60;
    public const float Long = 1650f, Wide = 1100f, Peak = 300f, EastEnd = -130f, EastNarrow = 0.38f, Widening = 650f;
    public const float PeakAt = 830f, KnobAway = 380f, KnobShare = 0.55f, EastFall = 430f, WestFall = 330f, KnobFall = 170f, RidgeFoot = 16f, Flank = 1.5f, Crest = 0.12f;
    public const float WarpBroad = 55f, WarpFine = 14f;
    public const float ReefOut = 200f, ReefOutEast = 40f, ReefFall = 68f, ReefWidth = 16f, ReefTop = 0.45f, Lagoon = 3.2f, Deep = 28f, JoinRound = 80f, BreakWidth = 14f;
    public const float FloorHalf = 9f, SideRise = 0.45f, SideCurve = 0.004f, StreamHalf = 1.6f, StreamCut = 0.4f, ValleyStep = 8f, MouthBed = -0.6f, HeadOff = 80f, MouthFloor = 34f, MouthFrom = 14f, Shoulder = 10f, FallReach = 20f, FallPull = 0.65f, Apart = 140f;
    public const float CapBase = 220f, TopBelowPeak = 40f, MontaneFrom = 160f, GardensTo = 40f, GardensReach = 420f;
    public const float StrandTo = 3f, StrandReach = 40f, ScrubTo = 12f, ScrubReach = 70f, BankReach = 18f, LeeDry = 0.38f, MontaneWet = 0.45f;
    public const int OldReefBearings = 180;

    public readonly IslandPlan old;
    public readonly int seed;
    public readonly Vector2 origin, along, across, seaWay, village, weatherFrom, centre, noiseAt, dockHead, wreckLanding;
    public readonly float turn, length, wide, peak, peakAt, knobAt, half, eastEnd, spineSway, spinePhase;
    public readonly int weatherSign;
    public readonly List<GrownStream> streams = new();
    readonly float[] oldReef = new float[OldReefBearings];
    readonly float[] breaks;

    public GrownHome(IslandPlan old)
    {
        this.old = old;
        seed = old.seed;
        origin = old.centre;
        village = old.village;
        seaWay = old.villageWay;
        dockHead = old.DockHead;
        wreckLanding = dockHead + IslandPlan.Compass(IslandPlan.WreckBearing) * IslandPlan.WreckAway;
        length = Long + (Seeded.Plan(seed, 1501) - 0.5f) * 80f;
        wide = Wide + (Seeded.Plan(seed, 1502) - 0.5f) * 60f;
        peak = Peak + (Seeded.Plan(seed, 1503) - 0.5f) * 30f;
        peakAt = PeakAt + (Seeded.Plan(seed, 1504) - 0.5f) * 120f;
        knobAt = peakAt + KnobAway + (Seeded.Plan(seed, 1505) - 0.5f) * 80f;
        spineSway = (Seeded.Plan(seed, 1506) - 0.5f) * 0.24f;
        spinePhase = Seeded.Plan(seed, 1507) * Mathf.PI * 2f;
        eastEnd = EastEnd;
        weatherFrom = -WeatherSteering.Of(seed);
        noiseAt = new Vector2(Seeded.Plan(seed, 1508) * 4000f, Seeded.Plan(seed, 1509) * 4000f);
        float wanted = (Seeded.Plan(seed, 1500) - 0.5f) * 16f, bestClear = float.MinValue;
        turn = wanted;
        for (int k = 0; k <= TurnTries; k++)
        {
            float tried = wanted + ((k & 1) == 0 ? 1f : -1f) * ((k + 1) / 2) * TurnStep;
            Turn(tried, out along, out across);
            float clear = LaneClearance();
            if (clear > bestClear)
            {
                bestClear = clear;
                turn = tried;
            }
            if (clear >= 0f) break;
        }
        Turn(turn, out along, out across);
        weatherSign = Vector2.Dot(weatherFrom, across) >= 0f ? 1 : -1;
        var middle = origin + along * (eastEnd + length * 0.5f);
        centre = origin + new Vector2(Mathf.Round((middle.x - origin.x) / Step) * Step, Mathf.Round((middle.y - origin.y) / Step) * Step);
        half = Mathf.Ceil((length * 0.5f + ReefOut * 1.25f + WarpBroad + WarpFine + ReefFall + 30f) / (Step * 2f)) * Step * 2f;
        breaks = new float[2];
        for (int i = 0; i < breaks.Length; i++) breaks[i] = 140f + i * 110f + Seeded.Plan(seed, 1510 + i) * 60f;
        FindOldReef();
        LayStreams();
    }

    void Turn(float degrees, out Vector2 way, out Vector2 side)
    {
        float a = degrees * Mathf.Deg2Rad;
        var west = -seaWay;
        way = new Vector2(west.x * Mathf.Cos(a) - west.y * Mathf.Sin(a), west.x * Mathf.Sin(a) + west.y * Mathf.Cos(a));
        side = new Vector2(-way.y, way.x);
    }

    public float LaneClearance()
    {
        float least = float.MaxValue;
        var forest = dockHead + IslandPlan.Compass(IslandPlan.ForestBearing) * ForestLane;
        for (float k = 0f; k <= 1f; k += 0.01f)
            foreach (var at in new[] { Vector2.Lerp(dockHead, wreckLanding, k), Vector2.Lerp(dockHead, forest, k) })
                if ((at - village).magnitude > Kept + Blend + LaneKept && OldReefDistance(at) > 0f) least = Mathf.Min(least, ReefMetres(at) - LaneKept);
        var line = new Vector2(-seaWay.y, seaWay.x);
        for (float d = Kept + Blend; d <= Long; d += 15f)
            foreach (var at in new[] { village + line * d, village - line * d })
                if (OldReefDistance(at) > 0f) least = Mathf.Min(least, ReefMetres(at));
        return least;
    }

    public float ReefMetres(Vector2 xz)
    {
        const float e = 5f;
        float f = NewReefDistance(xz);
        var grad = new Vector2(NewReefDistance(xz + new Vector2(e, 0f)) - NewReefDistance(xz - new Vector2(e, 0f)), NewReefDistance(xz + new Vector2(0f, e)) - NewReefDistance(xz - new Vector2(0f, e))) / (2f * e);
        return f / Mathf.Max(0.05f, grad.magnitude);
    }

    public float SMiddle => eastEnd + length * 0.5f;

    public float Height(Vector2 xz) => Shape(xz, out _, out _, out _);

    public float KeptWeight(Vector2 xz)
    {
        float round = Smooth01(((xz - village).magnitude - Kept) / Blend);
        float landward = Smooth01(Vector2.Dot(village - xz, seaWay) / Blend);
        float lanes = Mathf.Min(ToSegment(xz, dockHead, wreckLanding), ToSegment(xz, dockHead, dockHead + IslandPlan.Compass(IslandPlan.ForestBearing) * ForestLane));
        return Mathf.Min(Mathf.Min(round, landward), Smooth01((lanes - LaneKept) / Blend));
    }

    static float ToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float k = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude));
        return (p - (a + ab * k)).magnitude;
    }

    public float Shape(Vector2 xz, out float coral, out float rock, out float ashore, bool tunnels = true)
    {
        float w = KeptWeight(xz);
        if (w <= 0f) return old.Shape(xz, out coral, out rock, out ashore, tunnels);
        float h = Grown(xz, out coral, out rock, out ashore, tunnels, true);
        if (w >= 1f) return h;
        float oh = old.Shape(xz, out float oc, out float or, out float oa, tunnels);
        coral = Mathf.Lerp(oc, coral, w);
        rock = Mathf.Lerp(or, rock, w);
        ashore = Mathf.Lerp(oa, ashore, w);
        return Mathf.Lerp(oh, h, w);
    }

    public Vector2 Local(Vector2 xz)
    {
        var d = xz - origin;
        return new Vector2(Vector2.Dot(d, along), Vector2.Dot(d, across));
    }

    public Vector2 World(float s, float t) => origin + along * s + across * t;

    Vector2 Warped(Vector2 xz)
    {
        var np = xz + noiseAt;
        var warp = new Vector2(IslandPlan.Noise(np * 0.004f + new Vector2(11f, 3f)), IslandPlan.Noise(np * 0.004f + new Vector2(47f, 29f))) * (WarpBroad * 2f)
            + new Vector2(IslandPlan.Noise(np * 0.016f + new Vector2(5f, 61f)), IslandPlan.Noise(np * 0.016f + new Vector2(91f, 17f))) * (WarpFine * 2f);
        return Local(xz + warp);
    }

    public float Breadth(float s) => wide * 0.5f * Mathf.Lerp(EastNarrow, 1f, Smooth01((s - eastEnd) / Widening));

    public float Chord(float s)
    {
        float u = (s - SMiddle) / (length * 0.5f);
        return Breadth(s) * Mathf.Sqrt(Mathf.Max(0f, 1f - u * u));
    }

    public float Spine(float s) => Chord(s) * spineSway * Mathf.Sin(s / 700f * Mathf.PI + spinePhase) * Smooth01((s - 100f) / 300f);

    public float Ridge(float s)
    {
        float fall = s <= peakAt ? EastFall : WestFall;
        float main = Mathf.Exp(-Sq((s - peakAt) / fall));
        float knob = KnobShare * Mathf.Exp(-Sq((s - knobAt) / KnobFall));
        float top = Mathf.Max(main, knob) + 0.25f * Mathf.Min(main, knob);
        return RidgeFoot + (peak - RidgeFoot) * Mathf.Min(1f, top);
    }

    public float Base(float s, float t)
    {
        float spine = Spine(s), chord = Chord(s);
        float side = t >= spine ? chord - spine : chord + spine;
        if (side <= 1f) return 0f;
        float a = Mathf.Abs(t - spine) / side;
        if (a >= 1f) return 0f;
        float rounded = (Mathf.Sqrt(a * a + Crest * Crest) - Crest) / (Mathf.Sqrt(1f + Crest * Crest) - Crest);
        return Ridge(s) * Mathf.Pow(1f - rounded, Flank);
    }

    public float Ashore(Vector2 st)
    {
        float s = st.x, t = st.y;
        float u = (s - SMiddle) / (length * 0.5f), v = t / Mathf.Max(1f, Breadth(s));
        float e = Mathf.Sqrt(u * u + v * v);
        return (1f - e) * Breadth(s);
    }

    float ReefOutAt(float s, Vector2 xz)
    {
        float far = ReefOut * (0.75f + 0.5f * (IslandPlan.Noise((xz + noiseAt) * 0.0025f + new Vector2(71f, 13f)) + 0.5f));
        return Mathf.Lerp(ReefOutEast, far, Smooth01((s - 50f) / 450f));
    }

    public float NewReefDistance(Vector2 xz)
    {
        var st = Warped(xz);
        float s = st.x, t = st.y;
        float reach = ReefOutAt(s, xz);
        float along = s < SMiddle ? length * 0.5f + ReefOutEast : length * 0.5f + reach;
        float breadth = Breadth(s) + reach;
        float u = (s - SMiddle) / along, v = t / breadth;
        return (Mathf.Sqrt(u * u + v * v) - 1f) * breadth;
    }

    public float OldReefDistance(Vector2 xz)
    {
        var d = xz - origin;
        float b = Mathf.Repeat(Mathf.Atan2(d.y, d.x) / (Mathf.PI * 2f), 1f) * OldReefBearings;
        int i = (int)b % OldReefBearings, j = (i + 1) % OldReefBearings;
        return d.magnitude - Mathf.Lerp(oldReef[i], oldReef[j], b - Mathf.Floor(b));
    }

    public float ReefDistance(Vector2 xz) => SMin(NewReefDistance(xz), OldReefDistance(xz), JoinRound);

    public float Grown(Vector2 xz, out float coral, out float rock, out float ashore, bool tunnels, bool valleys)
    {
        var np = xz + noiseAt;
        float n = IslandPlan.Noise(np * 0.03f) * 0.6f + IslandPlan.Noise(np * 0.11f) * 0.25f;
        float dNew = NewReefDistance(xz), dOld = OldReefDistance(xz);
        float dReef = SMin(dNew, dOld, JoinRound);
        float floorIn = -Lagoon * (0.75f + 0.9f * (IslandPlan.Noise(np * 0.02f + new Vector2(7f, 7f)) + 0.5f)) - n * 0.6f;
        float across = ReefWidth * (0.55f + 0.95f * (IslandPlan.Noise(np * 0.006f + new Vector2(23f, 71f)) + 0.5f));
        float reefShape = Mathf.Exp(-Sq(dReef / (across * 0.5f)));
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
        var st = Warped(xz);
        ashore = Ashore(st);
        if (ashore < -16f && dReef < -across)
        {
            float head = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((IslandPlan.Noise(np * 0.075f + new Vector2(123f, 45f)) - 0.27f) / 0.1f));
            head *= Mathf.Clamp01((-ashore - 16f) / 10f) * Mathf.Clamp01((-dReef - across) / 10f);
            sea = Mathf.Lerp(sea, Mathf.Max(sea, -0.9f + n * 0.5f), head);
            coral = Mathf.Max(coral, head);
        }
        float oldShare = Smooth01((dNew - dOld) / 120f + 0.5f);
        if (oldShare > 0f)
        {
            float oh = old.Shape(xz, out float oc, out float or, out float oa, tunnels);
            sea = Mathf.Lerp(sea, oh, oldShare);
            coral = Mathf.Lerp(coral, oc, oldShare);
            rock = Mathf.Lerp(rock, or, oldShare);
            ashore = Mathf.Max(ashore, Mathf.Lerp(ashore, oa, oldShare));
        }
        float h = sea;
        if (ashore > -12f)
        {
            float beach = Mathf.Lerp(5f, 22f, IslandPlan.Noise(np * 0.004f + new Vector2(83f, 83f)) + 0.5f);
            float high = Base(st.x, st.y);
            float furrow = Mathf.Abs(IslandPlan.Noise(np * 0.009f + new Vector2(31f, 77f))) * 2f;
            high = Mathf.Max(0f, high * (1f - 0.3f * furrow) + (IslandPlan.Noise(np * 0.03f + new Vector2(5f, 9f)) * 8f + IslandPlan.Noise(np * 0.1f) * 2f) * Mathf.Clamp01(high / 20f + 0.2f));
            float up = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((ashore - beach * 0.5f) / (beach * 0.5f + 60f)));
            float land = Mathf.SmoothStep(floorIn, 1.15f + n * 0.5f, Mathf.Clamp01((ashore + 12f) / (12f + beach))) + high * up;
            land += 2.4f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((ashore - beach) / 26f));
            h = Mathf.Max(h, land);
        }
        if (valleys) h = Carved(xz, h);
        return h;
    }

    public float Carved(Vector2 xz, float h)
    {
        foreach (var stream in streams)
        {
            if (xz.x < stream.low.x || xz.y < stream.low.y || xz.x > stream.high.x || xz.y > stream.high.y) continue;
            float d = Nearest(stream, xz, out float bed, out float floorHalf);
            float side = Mathf.Max(0f, d - floorHalf);
            h = Mathf.Max(SMin(h, bed + side * SideRise + side * side * SideCurve, Shoulder), Mathf.Min(h, bed));
            if (d < StreamHalf) h = Mathf.Min(h, bed - StreamCut * (1f - Sq(d / StreamHalf)));
        }
        return h;
    }

    public static float Nearest(GrownStream stream, Vector2 xz, out float bed) => Nearest(stream, xz, out bed, out _);

    public static float Nearest(GrownStream stream, Vector2 xz, out float bed, out float floorHalf)
    {
        float best = float.MaxValue;
        bed = 0f;
        floorHalf = FloorHalf;
        for (int i = 1; i < stream.at.Count; i++)
        {
            var a = stream.at[i - 1];
            var ab = stream.at[i] - a;
            float k = Mathf.Clamp01(Vector2.Dot(xz - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude));
            float d = (xz - (a + ab * k)).sqrMagnitude;
            if (d < best)
            {
                best = d;
                bed = Mathf.Lerp(stream.bed[i - 1], stream.bed[i], k);
                floorHalf = Mathf.Lerp(stream.floor[i - 1], stream.floor[i], k);
            }
        }
        return Mathf.Sqrt(best);
    }

    public float StreamDistance(Vector2 xz)
    {
        float best = float.MaxValue;
        foreach (var stream in streams) best = Mathf.Min(best, Nearest(stream, xz, out _));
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

    void LayStreams()
    {
        int count = Seeded.Plan(seed, 1520) > 0.35f ? 3 : 2;
        for (int i = 0; i < count; i++)
        {
            int side = i == 1 ? -weatherSign : weatherSign;
            float mouthS = i == 0 ? 430f + Seeded.Plan(seed, 1521) * 80f : i == 1 ? 690f + Seeded.Plan(seed, 1522) * 120f : 1110f + Seeded.Plan(seed, 1523) * 120f;
            float headS = Mathf.Lerp(mouthS, peakAt, 0.35f) + (Seeded.Plan(seed, 1524 + i) - 0.5f) * 120f;
            float sway = (Seeded.Plan(seed, 1527 + i) - 0.5f) * 0.6f;
            var head = new Vector2(headS, Spine(headS) + side * HeadOff);
            var mouth = new Vector2(mouthS, side * (Chord(mouthS) + 160f));
            var stream = new GrownStream { weatherSide = side == weatherSign };
            float span = (mouth - head).magnitude;
            float depthTop = 4f, prev = float.MaxValue, walked = 0f;
            int dry = 0;
            var local = head;
            while (walked <= span * 2f)
            {
                float u = Mathf.Clamp01(walked / span);
                var at = World(local.x, local.y);
                float ground = Grown(at, out _, out _, out _, true, false);
                float depth = depthTop + 22f * Smooth01(u / 0.35f) * (1f - Smooth01((u - 0.55f) / 0.35f));
                float bed = Mathf.Max(MouthBed, Mathf.Min(ground - depth, prev - 0.05f * ValleyStep));
                stream.at.Add(at);
                stream.bed.Add(bed);
                stream.floor.Add(Mathf.Lerp(FloorHalf, MouthFloor, Smooth01((MouthFrom - ground) / MouthFrom)));
                prev = bed;
                if (ground < MouthBed && ++dry >= 2) break;
                var fall = -new Vector2(Base(local.x + FallReach, local.y) - Base(local.x - FallReach, local.y), Base(local.x, local.y + FallReach) - Base(local.x, local.y - FallReach));
                var toward = (mouth - local).normalized;
                var way = fall.sqrMagnitude > 1e-6f ? fall.normalized * FallPull + toward * (1f - FallPull) : toward;
                way = (way + new Vector2(-way.y, way.x) * sway * Mathf.Sin(walked / span * Mathf.PI * 2f)).normalized;
                foreach (var other in streams)
                {
                    float apart = Nearest(other, at, out _);
                    if (apart >= Apart) continue;
                    var nearest = other.at[0];
                    foreach (var q in other.at)
                        if ((q - at).sqrMagnitude < (nearest - at).sqrMagnitude) nearest = q;
                    var away = Local(at) - Local(nearest);
                    if (away.sqrMagnitude > 1e-4f) way = (way + away.normalized * (1f - apart / Apart) * 2f).normalized;
                }
                local += way * ValleyStep;
                walked += ValleyStep;
            }
            float reach = 300f;
            var lo = new Vector2(float.MaxValue, float.MaxValue);
            var hi = new Vector2(float.MinValue, float.MinValue);
            foreach (var p in stream.at)
            {
                lo = Vector2.Min(lo, p);
                hi = Vector2.Max(hi, p);
            }
            stream.low = lo - new Vector2(reach, reach);
            stream.high = hi + new Vector2(reach, reach);
            streams.Add(stream);
        }
    }

    public float TopFrom => peak - TopBelowPeak;

    public float Wetness(Vector2 xz)
    {
        var st = Local(xz);
        float e = 15f;
        float gs = (Base(st.x + e, st.y) - Base(st.x - e, st.y)) / (2f * e);
        float gt = (Base(st.x, st.y + e) - Base(st.x, st.y - e)) / (2f * e);
        var downhill = -(along * gs + across * gt);
        float slope = downhill.magnitude;
        float facing = slope > 1e-4f ? Vector2.Dot(downhill / slope, weatherFrom) : 0f;
        float h = Height(xz);
        float wet = 0.42f + 0.42f * facing * Mathf.Clamp01(slope * 8f) + 0.4f * Mathf.Clamp01((h - 100f) / (CapBase - 100f));
        float toStream = StreamDistance(xz);
        if (toStream < 40f) wet += 0.25f * (1f - toStream / 40f);
        if (h >= CapBase) wet = Mathf.Max(wet, 0.8f);
        return Mathf.Clamp01(wet);
    }

    public GrownZone Zone(Vector2 xz)
    {
        float h = Shape(xz, out float coral, out _, out float ashore);
        if (h < -0.2f) return coral > 0.4f ? GrownZone.Reef : h > -9f ? GrownZone.Lagoon : GrownZone.Deep;
        if (h >= TopFrom) return GrownZone.Top;
        if (h >= CapBase) return GrownZone.CloudForest;
        if (StreamDistance(xz) < BankReach) return GrownZone.StreamBank;
        if (h <= StrandTo && ashore < StrandReach) return GrownZone.Strand;
        if (h <= ScrubTo && ashore < ScrubReach) return GrownZone.SaltScrub;
        if (h <= GardensTo && (xz - village).magnitude < GardensReach) return GrownZone.Gardens;
        float wet = Wetness(xz);
        if (h >= MontaneFrom && wet >= MontaneWet) return GrownZone.Montane;
        if (wet < LeeDry && h > ScrubTo) return GrownZone.DryLee;
        return GrownZone.Lowland;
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
}
