using System.Collections.Generic;
using UnityEngine;

// One island's ground from its recipe, as plain arithmetic (D26): how high the ground is at a point and what ground it is, round the island's middle. The shore is a bent ring (two lobes for twins, a bitten ring for a crescent), the landform raises the inside, each beach bends the shore down to a gentle sand slope with shallow water off it, the cliffs stand the rest of the shore up, and a reef rings it with a gap off the first beach. With the recipe's beachesInBays (I40) the beaches lie in the bays its shore already has and the cliffs on its points (IslandShore). A worn recipe (experiment #1301) cuts valleys into its high ground by its age and its weather side, with sea cliffs between their mouths. Any thread, no scene.
public sealed class IslandShape
{
    public const float BeachRise = 0.055f, BeachTop = 0.35f, LandFloor = 0.25f, GapWidth = 28f, LakeBelow = 0.6f, BeachDeep = 34f, CliffDeep = 60f, ShoreShelf = 70f, OpenSlope = 0.15f;

    public readonly IslandRecipe recipe;
    public readonly float[] beachBearings;
    readonly float[] beachHalfArcs;
    readonly IslandShore shore;
    readonly Vector2 noiseAt;
    readonly Vector2 ridgeWay, bayAt;
    readonly float bayRadius;
    readonly List<Vector3> spires = new();
    readonly IslandShape grown;
    readonly bool worn;
    readonly float wear;
    readonly int valleys;
    readonly Vector2 grownAt, away;
    public CityKeep keep;
    public Hinterland hinterland;

    public IslandShape(IslandRecipe recipe)
    {
        this.recipe = recipe;
        if (recipe.Grown)
        {
            grown = new IslandShape(recipe.GrownLand());
            grownAt = recipe.GrownAt;
            away = recipe.Away;
        }
        noiseAt = new Vector2(P(100) * 5000f, P(101) * 5000f);
        float ridge = P(102) * Mathf.PI;
        ridgeWay = new Vector2(Mathf.Cos(ridge), Mathf.Sin(ridge));
        float bay = P(103) * Mathf.PI * 2f;
        bayRadius = recipe.radius * 0.62f;
        bayAt = new Vector2(Mathf.Cos(bay), Mathf.Sin(bay)) * recipe.radius * 0.66f;
        beachBearings = new float[recipe.beaches];
        for (int k = 0; k < recipe.beaches; k++)
            beachBearings[k] = Mathf.Repeat(recipe.beachBearing + k * 360f / recipe.beaches + (k == 0 ? 0f : (P(110 + k) - 0.5f) * 40f), 360f);
        if (recipe.beachesInBays && recipe.radius >= IslandShore.SmallestRadius)
        {
            var read = new IslandShore(p => Inland(p, out _), recipe);
            read.FindBays(recipe.beaches);
            if (read.bays.Count > 0)
            {
                float share = recipe.cliffs > 0f ? NoisyCliffShare() : 0f;
                beachBearings = new float[read.bays.Count];
                beachHalfArcs = new float[read.bays.Count];
                for (int k = 0; k < read.bays.Count; k++)
                {
                    beachBearings[k] = read.bays[k].bearing;
                    beachHalfArcs[k] = read.bays[k].halfArc;
                }
                shore = read;
                shore.LayShore(share, BeachOnBearing);
            }
        }
        worn = recipe.worn && Wears(recipe.form) && recipe.age > YoungBelow;
        if (worn)
        {
            wear = Mathf.InverseLerp(YoungBelow, 1f, recipe.age);
            valleys = Mathf.Clamp(Mathf.RoundToInt(2f * Mathf.PI * recipe.radius / Mathf.Max(ValleyApartLeast, recipe.radius * ValleyApartShare)), FewestValleys, MostValleys);
        }
        if (recipe.form == Landform.Spires)
        {
            int n = 4 + (int)(float)(P(120) * 6f);
            for (int k = 0; k < n; k++)
            {
                float a = P(121 + k * 3) * Mathf.PI * 2f, d = Mathf.Sqrt(P(122 + k * 3)) * 0.7f;
                spires.Add(new Vector3(Mathf.Cos(a) * d, Mathf.Sin(a) * d, Mathf.Lerp(0.45f, 1f, P(123 + k * 3))));
            }
        }
    }

    float P(int k) => Seeded.Plan(recipe.seed, k);

    public IslandShore Shore => shore;

    public bool FieldAt(Vector2 p, out int crop, out bool hedge)
    {
        crop = 0;
        hedge = false;
        foreach (var f in fields)
            if (f.Plot(p, out crop, out hedge)) return true;
        return false;
    }

    public static float Edge(float from, float to, float x)
    {
        float t = Mathf.InverseLerp(from, to, x);
        return t * t * (3f - 2f * t);
    }

    public static float Bearing(Vector2 p) => Mathf.Repeat(Mathf.Atan2(p.x, p.y) * Mathf.Rad2Deg, 360f);

    public static Vector2 Compass(float bearing) => new Vector2(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));

    public float Noise(Vector2 p)
    {
        p += noiseAt;
        int ix = Mathf.FloorToInt(p.x), iy = Mathf.FloorToInt(p.y);
        float tx = p.x - ix, ty = p.y - iy;
        tx = tx * tx * (3f - 2f * tx);
        ty = ty * ty * (3f - 2f * ty);
        float V(int a, int b) => Seeded.Grain(recipe.seed, a, b) * 2f - 1f;
        return Mathf.LerpUnclamped(Mathf.LerpUnclamped(V(ix, iy), V(ix + 1, iy), tx), Mathf.LerpUnclamped(V(ix, iy + 1), V(ix + 1, iy + 1), tx), ty);
    }

    float Fbm(Vector2 p) => Noise(p) * 0.6f + Noise(p * 2.03f + new Vector2(17f, 5f)) * 0.3f + Noise(p * 4.1f + new Vector2(3f, 41f)) * 0.1f;

    Vector2 Local(Vector2 p)
    {
        float c = Mathf.Cos(-recipe.turn), s = Mathf.Sin(-recipe.turn);
        var q = new Vector2(p.x * c - p.y * s, p.x * s + p.y * c);
        return recipe.form == Landform.Twins ? q : new Vector2(q.x / recipe.stretch, q.y);
    }

    float Ring(Vector2 q, float radius, float salt)
    {
        float r = q.magnitude;
        var d = r > 1e-3f ? q / r : Vector2.up;
        float bend = Fbm(d * 1.4f + new Vector2(salt, 0f)) + 0.35f * Noise(d * 4.5f + new Vector2(0f, salt));
        return radius * (1f + recipe.rough * bend * Edge(0f, radius * 0.7f, r)) - r;
    }

    public float Inland(Vector2 p, out float size)
    {
        var q = Local(p);
        float R = recipe.radius;
        size = R;
        switch (recipe.form)
        {
            case Landform.Twins:
                float off = R * recipe.stretch * 0.42f;
                float a = Ring(q - new Vector2(-off, 0f), R * 0.62f, 3f), b = Ring(q - new Vector2(off, 0f), R * 0.5f, 9f);
                size = R * 0.56f;
                return Mathf.Max(a, b);
            case Landform.Crescent:
                size = R * 0.38f;
                return Mathf.Min(Ring(q, R, 0f), (q - bayAt).magnitude - bayRadius);
            default:
                return Ring(q, R, 0f);
        }
    }

    public float BeachAt(Vector2 p) => GrownWins(p) ? grown.BeachAt(p - grownAt) : OwnBeachAt(p);

    float OwnBeachAt(Vector2 p) => NearTheMiddle(p) ? AroundTheMiddle(p, BeachOnBearing) : BeachOnBearing(Bearing(p));

    public float BeachOnBearing(float bearing)
    {
        float most = 0f;
        if (beachHalfArcs != null)
        {
            for (int k = 0; k < beachBearings.Length; k++)
            {
                float inBay = Mathf.Abs(Mathf.DeltaAngle(bearing, beachBearings[k])) / beachHalfArcs[k];
                most = Mathf.Max(most, 1f - Edge(IslandShore.BeachFrom, 1f, inBay));
            }
            return most;
        }
        foreach (var at in beachBearings)
        {
            float off = Mathf.Abs(Mathf.DeltaAngle(bearing, at)) / (recipe.beachArc * 0.5f);
            most = Mathf.Max(most, 1f - Edge(0.35f, 1f, off));
        }
        return most;
    }

    public const float MiddleWithin = 80f, MiddleSpread = 120f, MiddleStep = 2f;

    public float MiddleReach => Mathf.Min(MiddleWithin, recipe.radius);

    public float MiddleSpan(float r)
    {
        float within = MiddleReach;
        if (r >= within) return 0f;
        if (r * 4f <= within) return 360f;
        return Mathf.Min(360f, MiddleSpread * (within / r - 1f));
    }

    bool NearTheMiddle(Vector2 p) => MiddleSpan(p.magnitude) >= MiddleStep;

    float AroundTheMiddle(Vector2 p, System.Func<float, float> onBearing)
    {
        float bearing = Bearing(p), span = MiddleSpan(p.magnitude);
        int most = Mathf.FloorToInt(span / MiddleStep);
        float sum = 0f, weights = 0f;
        for (int k = -most; k <= most; k++)
        {
            float off = k * MiddleStep, w = 1f - Mathf.Abs(off) / span;
            sum += w * onBearing(bearing + off);
            weights += w;
        }
        return sum / weights;
    }

    public float CliffAt(Vector2 p, float beach) => GrownWins(p) ? grown.CliffAt(p - grownAt, beach) : OwnCliffAt(p, beach);

    float OwnCliffAt(Vector2 p, float beach)
    {
        float own = UnwornCliffAt(p, beach);
        return worn ? Mathf.Max(own, WornCliffAt(p) * (1f - beach)) : own;
    }

    float UnwornCliffAt(Vector2 p, float beach)
    {
        if (recipe.cliffs <= 0f) return 0f;
        return (NearTheMiddle(p) ? AroundTheMiddle(p, CliffOnBearing) : CliffOnBearing(Bearing(p))) * (1f - beach);
    }

    public const float YoungBelow = 0.3f, LeeWear = 0.05f, WornDeepest = 0.85f, ValleyApartLeast = 50f, ValleyApartShare = 0.5f, Meander = 0.45f, HeadLowest = 0.25f, HeadHighest = 0.85f, RidgeReach = 0.7f, FloorShare = 0.35f, SeaCliffFrom = 0.45f, SeaCliffFull = 0.8f;
    public const int FewestValleys = 8, MostValleys = 24, ValleySalt = 970;

    public static bool Wears(Landform form) => form == Landform.Dome || form == Landform.Ridge || form == Landform.Caldera || form == Landform.Twins || form == Landform.Crescent;

    public bool Worn => worn;

    public float Wear => wear;

    public int Valleys => valleys;

    public struct ValleyPlace
    {
        public float across, halfWide, depth, up;
        public Vector2 outward;
        public int index;
    }

    public ValleyPlace ValleyAt(Vector2 p)
    {
        var q = Local(p);
        float R = recipe.radius, t, apart, up = -1f;
        Vector2 outLocal;
        if (recipe.form == Landform.Ridge)
        {
            var normal = new Vector2(-ridgeWay.y, ridgeWay.x);
            float side = Vector2.Dot(q, normal);
            apart = 2f * Mathf.PI * R / valleys;
            t = Vector2.Dot(q, ridgeWay) / apart;
            outLocal = side >= 0f ? normal : -normal;
            up = 1f - Mathf.Clamp01(Mathf.Abs(side) / (R * RidgeReach));
        }
        else
        {
            var middle = Vector2.zero;
            if (recipe.form == Landform.Twins)
            {
                float off = R * recipe.stretch * 0.42f;
                middle = new Vector2(q.x < 0f ? -off : off, 0f);
            }
            var rq = q - middle;
            float r = Mathf.Max(rq.magnitude, 1e-3f);
            t = Mathf.Atan2(rq.y, rq.x) / (2f * Mathf.PI) * valleys;
            apart = 2f * Mathf.PI * r / valleys;
            outLocal = rq / r;
        }
        t += Meander * Fbm(q / (R * 0.3f) + new Vector2(73f, 19f));
        int index = Mathf.FloorToInt(t + 0.5f);
        float c = Mathf.Cos(recipe.turn), s = Mathf.Sin(recipe.turn);
        var o = new Vector2(outLocal.x * (recipe.form == Landform.Twins ? 1f : recipe.stretch), outLocal.y);
        var outward = new Vector2(o.x * c - o.y * s, o.x * s + o.y * c).normalized;
        int salt = ((index % valleys) + valleys) % valleys;
        return new ValleyPlace { across = Mathf.Abs(t - index) * apart, halfWide = apart * 0.5f, depth = Mathf.Lerp(0.55f, 1f, P(ValleySalt + salt)), outward = outward, index = salt, up = up };
    }

    public float WetSide(Vector2 outward) => Mathf.Lerp(LeeWear, 1f, Edge(-0.5f, 0.6f, Vector2.Dot(outward, recipe.WeatherFrom)));

    public float WornAt(Vector2 p) => worn ? WetSide(ValleyAt(p).outward) * wear : 0f;

    float ValleyFloor(ValleyPlace v, float w) => 1f - Edge(v.halfWide * Mathf.Lerp(0.05f, FloorShare, w), v.halfWide * Mathf.Lerp(0.45f, 0.9f, w), v.across);

    float Cut(Vector2 p, float u)
    {
        var v = ValleyAt(p);
        float w = WetSide(v.outward) * wear;
        float grown = Mathf.Sqrt(w), head = Mathf.Lerp(HeadLowest, HeadHighest, grown);
        float along = 1f - Edge(head * 0.6f, head, v.up >= 0f ? Mathf.Max(u, v.up) : u);
        return WornDeepest * grown * v.depth * along * ValleyFloor(v, grown);
    }

    float WornCliffAt(Vector2 p)
    {
        var v = ValleyAt(p);
        float w = WetSide(v.outward) * wear;
        return Edge(SeaCliffFrom, SeaCliffFull, w) * (1f - ValleyFloor(v, Mathf.Sqrt(w)));
    }

    public float CliffOnBearing(float bearing) => shore != null ? shore.CliffOnBearing(bearing) : NoisyCliffOnBearing(bearing);

    float NoisyCliffShare()
    {
        int cliffs = 0;
        for (int b = 0; b < 360; b++)
            if (NoisyCliffOnBearing(b) > 0.5f) cliffs++;
        return cliffs / 360f;
    }

    float NoisyCliffOnBearing(float bearing)
    {
        var d = Compass(bearing);
        float v = (Fbm(d * 2.2f + new Vector2(61f, 13f)) + 1f) * 0.5f;
        return Edge(-0.12f, 0.12f, recipe.cliffs - v);
    }

    float Raised(Vector2 p, float inland, float size)
    {
        float u = Mathf.Clamp01(inland / size), peak = recipe.peak;
        var q = Local(p);
        float h;
        switch (recipe.form)
        {
            case Landform.Ridge:
                float across = Mathf.Abs(Vector2.Dot(q, new Vector2(-ridgeWay.y, ridgeWay.x))) / recipe.radius;
                h = peak * Mathf.Pow(u, 0.8f) * Mathf.Exp(-across * across * 3f);
                break;
            case Landform.Caldera:
                float rim = (u - 0.45f) / 0.2f;
                h = peak * Mathf.Exp(-rim * rim);
                if (u > 0.6f) h -= (u - 0.6f) * peak * 1.6f;
                break;
            case Landform.Mesa:
                h = peak * (0.45f * Edge(0.12f, 0.2f, u) + 0.55f * Edge(0.42f, 0.5f, u + 0.08f * Noise(q / 60f)));
                break;
            case Landform.Spires:
                h = peak * 0.12f * Edge(0f, 1f, u);
                foreach (var s in spires)
                {
                    float d = (q / recipe.radius - new Vector2(s.x, s.y)).magnitude / 0.07f;
                    h = Mathf.Max(h, peak * s.z * Mathf.Exp(-d * d) * Edge(0f, 0.15f, u));
                }
                break;
            case Landform.Shelf:
                h = peak * Edge(0f, 0.35f, u);
                break;
            case Landform.Rolling:
                float swell = 0.5f + 0.5f * Fbm(q / (recipe.radius * 0.28f) + new Vector2(41f, 7f));
                float knolls = 0.5f + 0.5f * Noise(q / (recipe.radius * 0.12f) + new Vector2(3f, 88f));
                h = peak * Edge(0f, 0.22f, u) * (0.25f + 0.55f * swell * swell + 0.2f * knolls);
                break;
            case Landform.Twins:
                h = peak * Edge(0f, 1f, u) * (q.x < 0f ? 1f : 0.7f);
                break;
            default:
                h = peak * Edge(0f, 1f, u);
                break;
        }
        if (!worn) return h + peak * 0.1f * Fbm(q / 40f) * u;
        return (h + peak * 0.1f * Fbm(q / 40f) * u) * (1f - Cut(p, u));
    }

    public float ReefAt(Vector2 p, float inland) => GrownWins(p) ? 0f : OwnReefAt(p, inland);

    float OwnReefAt(Vector2 p, float inland)
    {
        if (recipe.reef == ReefKind.None) return 0f;
        float beyond = -inland - recipe.reefOut;
        float ring = Mathf.Clamp01(1f - Mathf.Abs(beyond - recipe.reefWidth * 0.5f) / (recipe.reefWidth * 0.5f));
        if (ring <= 0f) return 0f;
        float across = Mathf.Abs(Mathf.DeltaAngle(Bearing(p), beachBearings[0])) * Mathf.Deg2Rad * p.magnitude;
        return ring * Edge(GapWidth * 0.5f, GapWidth * 0.5f + 8f, across);
    }

    public bool InsideReef(float inland) => recipe.reef != ReefKind.None && -inland < recipe.reefOut;

    public float Height(Vector2 p) => Height(p, out _, out _);

    public readonly List<Earthwork> works = new();
    public readonly List<Way> ways = new();
    public readonly List<FieldPatch> fields = new();
    public readonly List<RiverWork> rivers = new();
    public readonly List<FloatingQuay> floats = new();
    public Banks banks = new();
    public StreetBeds beds = new();
    public GorgePlan gorge;

    public float Height(Vector2 p, out float inland, out bool lake)
    {
        float h = Natural(p, out inland, out lake);
        if (works.Count == 0 && ways.Count == 0 && rivers.Count == 0 && banks.Count == 0 && beds.Count == 0) return h;
        foreach (var w in works) h = w.Apply(p, h);
        foreach (var r in rivers) h = r.Apply(p, h);
        h = banks.Apply(p, h);
        foreach (var w in ways) h = w.Apply(p, h);
        h = beds.Apply(p, h);
        if (h >= LandFloor) lake = false;
        return h;
    }

    public float Natural(Vector2 p) => Natural(p, out _, out _);

    public float Natural(Vector2 p, out float inland, out bool lake)
    {
        float own = OwnNatural(p, out inland, out lake);
        if (grown == null) return own;
        float h = GrownNatural(p, out float grownInland, out bool grownLake);
        if (h <= own) return own;
        inland = grownInland;
        lake = grownLake;
        return h;
    }

    public const float KeepDrop = 400f, KeepFade = 40f, CutFade = 60f, CutBend = 80f, CutBendEvery = 160f;

    public bool GrownWins(Vector2 p) => grown != null && GrownNatural(p, out _, out _) > OwnNatural(p, out _, out _);

    public float Kept(Vector2 p)
    {
        if (grown == null) return 1f;
        float lateral = Vector2.Dot(p, new Vector2(-away.y, away.x));
        float bend = CutBend * Noise(new Vector2(lateral / CutBendEvery, 7.3f));
        float behind = 1f - Edge(0f, CutFade, Vector2.Dot(p, away) - recipe.keepFrom - bend);
        return keep == null ? behind : Mathf.Max(behind, keep.At(p));
    }

    float GrownNatural(Vector2 p, out float inland, out bool lake)
    {
        float kept = Kept(p);
        if (kept >= 1f)
        {
            inland = -1f;
            lake = false;
            return float.NegativeInfinity;
        }
        float h = grown.Natural(p - grownAt, out inland, out lake) - kept * KeepDrop;
        if (kept > 0f && h < LandFloor)
        {
            lake = false;
            if (h < 0f) inland = Mathf.Min(inland, -1f);
        }
        return h;
    }

    float OwnNatural(Vector2 p, out float inland, out bool lake)
    {
        inland = Inland(p, out float size);
        lake = false;
        float beach = OwnBeachAt(p);
        if (inland > 0f)
        {
            float cliff = OwnCliffAt(p, beach);
            float raised = Raised(p, inland, size);
            float beachH = BeachTop + BeachRise * inland + Mathf.Max(0f, inland - BeachDeep) * 0.5f;
            float h = Mathf.Lerp(raised, Mathf.Min(raised, beachH), beach * (1f - Edge(BeachDeep, BeachDeep * 2.5f, inland)));
            float cliffH = Mathf.Clamp(recipe.peak * 0.45f, 4f, 40f) * Edge(0f, 5f, inland);
            h = Mathf.Lerp(h, Mathf.Max(h, cliffH), cliff * (1f - Edge(Mathf.Min(CliffDeep, size * 0.35f) * 0.5f, Mathf.Min(CliffDeep, size * 0.35f), inland)));
            if (h < LandFloor)
            {
                lake = inland > 30f && h < LandFloor - LakeBelow;
                h = lake ? h : LandFloor;
            }
            return h;
        }
        float dd = -inland;
        float slope = shore != null ? Mathf.Lerp(Mathf.Lerp(0.12f, 0.045f, shore.SeaBeach(p)), 1.2f, shore.SeaCliff(p)) : Mathf.Lerp(Mathf.Lerp(0.12f, 0.045f, beach), 1.2f, UnwornCliffAt(p, beach));
        slope *= 0.75f + 0.5f * (Noise(p / 90f) * 0.5f + 0.5f);
        float floor = -Mathf.Min(recipe.deep, 0.2f + slope * Mathf.Min(dd, ShoreShelf) + OpenSlope * Mathf.Max(0f, dd - ShoreShelf));
        if (InsideReef(inland)) floor = Mathf.Max(floor, -recipe.lagoon);
        float reef = OwnReefAt(p, inland);
        if (reef > 0f) floor = Mathf.Lerp(floor, -recipe.reefTop, reef);
        return floor;
    }

    public IslandGround GroundAt(Vector2 p, float step = 2f, bool hinterlandWays = true)
    {
        float h = Height(p, out float inland, out bool lake);
        if (h < 0f && inland <= 0f)
        {
            if (ReefAt(p, inland) > 0.5f) return IslandGround.Reef;
            return h > -4f ? IslandGround.Shallows : IslandGround.Deep;
        }
        if (lake) return IslandGround.Lake;
        float gx = Height(p + new Vector2(step, 0f)) - Height(p - new Vector2(step, 0f));
        float gz = Height(p + new Vector2(0f, step)) - Height(p - new Vector2(0f, step));
        return LandAt(p, h, Mathf.Sqrt(gx * gx + gz * gz) / (2f * step), BeachAt(p), hinterlandWays);
    }

    public void TakeWorks(IslandShape from)
    {
        works.Clear();
        works.AddRange(from.works);
        ways.Clear();
        ways.AddRange(from.ways);
        fields.Clear();
        fields.AddRange(from.fields);
        rivers.Clear();
        rivers.AddRange(from.rivers);
        floats.Clear();
        floats.AddRange(from.floats);
        banks = from.banks;
        beds = from.beds;
        gorge = from.gorge;
    }

    public bool BehindABank(Vector2 p)
    {
        if (banks.Count == 0) return false;
        float inland = Inland(p, out _);
        if (inland <= 0f || inland > BankLooksBehind) return false;
        var grad = new Vector2(Inland(p + new Vector2(1f, 0f), out _) - Inland(p - new Vector2(1f, 0f), out _), Inland(p + new Vector2(0f, 1f), out _) - Inland(p - new Vector2(0f, 1f), out _));
        if (grad.sqrMagnitude < 1e-6f) return false;
        var toSea = -grad.normalized;
        for (float s = 0f; s <= inland + BankStep; s += BankStep)
            if (banks.On(p + toSea * s)) return true;
        return false;
    }

    public const float BankLooksBehind = 60f, BankStep = 2f;

    public const float CliffSlope = 0.9f;

    public bool Worked => works.Count > 0 || ways.Count > 0 || banks.Count > 0;

    public float Unworked(Vector2 p)
    {
        float h = Natural(p);
        foreach (var r in rivers) h = r.Apply(p, h);
        return h;
    }

    public float UnworkedSlope(Vector2 p, float step)
    {
        float gx = Unworked(p + new Vector2(step, 0f)) - Unworked(p - new Vector2(step, 0f));
        float gz = Unworked(p + new Vector2(0f, step)) - Unworked(p - new Vector2(0f, step));
        return Mathf.Sqrt(gx * gx + gz * gz) / (2f * step);
    }

    public IslandGround LandAt(Vector2 p, float h, float slope, float beach, bool hinterlandWays = true)
    {
        if (slope > CliffSlope) return IslandGround.Cliff;
        foreach (var r in rivers)
            if (r.InWater(p, h)) return IslandGround.River;
        foreach (var w in ways)
            if (w.kind != WayKind.Bridge && (hinterlandWays || !w.hinterland) && w.On(p)) return IslandGround.Road;
        if (banks.Count > 0 && banks.Made(p, Mathf.Max(0f, Natural(p)))) return IslandGround.Road;
        if ((beach > 0.3f && h < 2.6f) || h < 0.9f) return h < 0.9f && BehindABank(p) ? IslandGround.Low : IslandGround.Beach;
        return Inland(p, h, slope);
    }

    IslandGround Inland(Vector2 p, float h, float slope)
    {
        foreach (var patch in fields)
            if ((patch.only != null || slope < FieldPatch.SteepestField) && patch.Holds(p)) return IslandGround.Field;
        float f = h / Mathf.Max(grown != null && GrownWins(p) ? grown.recipe.peak : recipe.peak, 1f);
        return f < 0.35f ? IslandGround.Low : f < 0.7f ? IslandGround.Mid : IslandGround.High;
    }

    public const float SandPerBeach = 3f, NoSand = -1f;

    public bool OnAWay(Vector2 p)
    {
        foreach (var w in ways)
            if (w.kind != WayKind.Bridge && w.On(p)) return true;
        return false;
    }

    public IslandGround Under(Vector2 p, float h, float slope, float beach, IslandGround ground, out float sand)
    {
        bool drawnOver = ground == IslandGround.Beach || (ground == IslandGround.Road && OnAWay(p));
        bool bare = ground == IslandGround.Cliff || ground == IslandGround.River || ground == IslandGround.Lake || (ground == IslandGround.Road && !drawnOver);
        bool sea = ground == IslandGround.Deep || ground == IslandGround.Shallows || ground == IslandGround.Reef;
        sand = bare ? NoSand : sea ? 0.9f - h : Sand(p, h, beach);
        return drawnOver ? Inland(p, h, slope) : ground;
    }

    public float Sand(Vector2 p, float h, float beach)
    {
        float shore = Mathf.Min((beach - 0.3f) * SandPerBeach, 2.6f - h);
        if (h < 2.6f && BehindABank(p)) return Mathf.Min(shore, h - 0.9f);
        return Mathf.Max(shore, 0.9f - h);
    }
}
