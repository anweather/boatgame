using System.Collections.Generic;
using UnityEngine;

// One island's ground from its recipe, as plain arithmetic (D26): how high the ground is at a point and what ground it is, round the island's middle. The shore is a bent ring (two lobes for twins, a bitten ring for a crescent), the landform raises the inside, each beach bends the shore down to a gentle sand slope with shallow water off it, the cliffs stand the rest of the shore up, and a reef rings it with a gap off the first beach. A big island's inside is its valleys' (D63, IslandValleys), its shore cut by bays and coves of a bay's own size, its beaches kept to the shore and its cliffs low. With the recipe's beachesInBays (I40) the beaches lie in the bays its shore already has and the cliffs on its points (IslandShore). Any thread, no scene.
public sealed partial class IslandShape
{
    public const float BeachRise = 0.055f, BeachTop = 0.35f, LandFloor = 0.25f, GapWidth = 28f, LakeBelow = 0.6f, BeachDeep = 34f, CliffDeep = 60f, ShoreShelf = 70f, OpenSlope = 0.15f;

    public readonly IslandRecipe recipe;
    public readonly float[] beachBearings;
    readonly float[] beachHalfArcs;
    readonly IslandShore shore;
    readonly OldShore told;
    readonly Vector2 noiseAt;
    readonly Vector2 ridgeWay, bayAt;
    readonly float bayRadius;
    readonly List<Vector3> spires = new();
    readonly IslandShape grown;
    readonly Vector2 grownAt, away;
    IslandValleys valleys;
    OldLand old;
    public CityKeep keep;
    public SiteGround site;
    public Hinterland hinterland;
    public KeptLand kept;
    public IslandMark mark;
    public WindClipped clipped;
    public FirstGround worn;
    public GrownLand lived;
    public StreamRuns runs;

    public StreamRuns Runs => worn?.streams?.runs is { } lines ? worn.round?.Led(lines) ?? lines : runs;

    public WaterLeft left;

    public WaterLeft Left => worn?.left ?? left;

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
        if (recipe.aged)
        {
            told = recipe.OldShore();
            beachBearings = System.Array.ConvertAll(told.bearings, b => (float)b);
            beachHalfArcs = System.Array.ConvertAll(told.halves, b => (float)b);
        }
        else if (recipe.beachesInBays && recipe.radius >= IslandShore.SmallestRadius)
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

    public OldShore Told => told;

    public bool FieldAt(Vector2 p, out int crop, out bool hedge)
    {
        crop = 0;
        hedge = false;
        if (LakeOn(p) != null) return false;
        if (kept != null && kept.Holds(p)) return false;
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
        int ix = (int)p.x, iy = (int)p.y, seed = recipe.seed;
        if (p.x < ix) ix--;
        if (p.y < iy) iy--;
        float tx = p.x - ix, ty = p.y - iy;
        tx = tx * tx * (3f - 2f * tx);
        ty = ty * ty * (3f - 2f * ty);
        Grains(seed, ix, iy, out float a, out float b, out float c, out float d);
        float low = a + (b - a) * tx, high = c + (d - c) * tx;
        return low + (high - low) * ty;
    }

    float Fbm(Vector2 p) => Noise(p) * 0.6f + Noise(p * 2.03f + new Vector2(17f, 5f)) * 0.3f + Noise(p * 4.1f + new Vector2(3f, 41f)) * 0.1f;

    Vector2 Local(Vector2 p)
    {
        var (c, s) = Turned;
        var q = new Vector2(p.x * c - p.y * s, p.x * s + p.y * c);
        return recipe.form == Landform.Twins ? q : new Vector2(q.x / recipe.stretch, q.y);
    }

    float Ring(Vector2 q, float radius, float salt)
    {
        float r = q.magnitude;
        var d = r > 1e-3f ? q / r : Vector2.up;
        float bend = Fbm(d * 1.4f + new Vector2(salt, 0f)) + 0.35f * Noise(d * 4.5f + new Vector2(0f, salt));
        float shore = Edge(0f, radius * 0.7f, r);
        return radius * (1f + recipe.rough * bend * shore) - r - (recipe.coast > 0f ? Cove(d, radius, salt) * shore : 0f);
    }

    float Cove(Vector2 d, float radius, float salt)
    {
        float v = Noise(d * (radius / recipe.CoveAcross) + new Vector2(salt + 211f, 83f));
        return recipe.coast * radius * (Edge(IslandRecipe.CoveFrom, IslandRecipe.CoveWhole, v) - IslandRecipe.CoveOut * Edge(IslandRecipe.CoveFrom, IslandRecipe.CoveWhole, -v));
    }

    public float Inland(Vector2 p, out float size)
    {
        size = recipe.radius;
        if (SleepingBody.Is(recipe)) return SleepingBody.Inland(recipe, p);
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
            case Landform.Valleys:
                return Ring(q, R, 0f) - Bays(q) * Edge(0f, R * 0.7f, q.magnitude);
            default:
                return Ring(q, R, 0f);
        }
    }

    public const float BayDeep = 560f, BayDeepOfRadius = 0.32f, BayAcross = 560f, CoveDeep = 90f, CoveAcross = 190f, ValleyGrain = 3f, BeachesReach = 90f, LowCliff = 13f, LowCliffTimes = 3f, LowCliffDeep = 240f;

    float Bays(Vector2 q)
    {
        float r = q.magnitude, R = recipe.radius;
        var d = r > 1e-3f ? q / r : Vector2.up;
        return recipe.bays * Mathf.Min(BayDeep, R * BayDeepOfRadius) * Edge(0.4f, 1f, 0.5f + 0.5f * Noise(d * (R / BayAcross) + new Vector2(31f, 7f))) + CoveDeep * (0.5f + 0.5f * Noise(d * (R / CoveAcross) + new Vector2(19f, 71f)));
    }

    public IslandValleys Valleys
    {
        get
        {
            if (recipe.form != Landform.Valleys || recipe.Years > 0) return null;
            if (System.Threading.Volatile.Read(ref valleys) is { } known) return known;
            lock (works) return valleys ??= new IslandValleys(recipe, p => Inland(p, out _));
        }
    }

    public OldLand Old
    {
        get
        {
            if (recipe.Years == 0) return null;
            if (System.Threading.Volatile.Read(ref old) is { } known) return known;
            lock (works) return old ??= recipe.Old();
        }
    }

    public IslandShape GrownShape => grown;

    public Vector2 GrownAt => grownAt;

    public float BeachAt(Vector2 p) => BeachAt(p, GrownWins(p));

    public float BeachAt(Vector2 p, bool grownWins) => grownWins ? grown.BeachAt(p - grownAt) : OwnBeachAt(p);

    float OwnBeachAt(Vector2 p) => OwnBeachAt(p, recipe.form == Landform.Valleys ? Inland(p, out _) : 0f);

    float OwnBeachAt(Vector2 p, float inland) => recipe.form == Landform.Valleys ? BeachOnBearing(Bearing(p)) * (1f - Edge(BeachesReach, BeachesReach * 2f, inland)) : NearTheMiddle(p) ? AroundTheMiddle(p, BeachOnBearing) : BeachOnBearing(Bearing(p));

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

    public float CliffAt(Vector2 p, float beach) => CliffAt(p, beach, GrownWins(p));

    public float CliffAt(Vector2 p, float beach, bool grownWins) => grownWins ? grown.CliffAt(p - grownAt, beach) : OwnCliffAt(p, beach);

    float OwnCliffAt(Vector2 p, float beach)
    {
        if (recipe.cliffs <= 0f || beach >= 1f) return 0f;
        return (NearTheMiddle(p) ? AroundTheMiddle(p, CliffOnBearing) : CliffOnBearing(Bearing(p))) * (1f - beach);
    }

    float Headland(Vector2 p, float share) => (float)told.Headland(Bearing(p), Mathf.Max(share * IslandRecipe.HeadlandSpread, MiddleSpan(p.magnitude) / IslandRecipe.HeadlandTaps));

    public float CliffOnBearing(float bearing) => told != null ? (float)told.Cliff(bearing) : shore != null ? shore.CliffOnBearing(bearing) : NoisyCliffOnBearing(bearing);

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
            case Landform.Valleys:
                h = recipe.Years > 0 ? (old ?? Old).By(p) : (valleys ?? Valleys).Height(p);
                return LandFloor + h + ValleyGrain * Fbm(p / 45f) * Edge(2f, 25f, h);
            case Landform.Twins:
                h = peak * Edge(0f, 1f, u) * (q.x < 0f ? 1f : 0.7f);
                break;
            default:
                h = peak * Edge(0f, 1f, u);
                break;
        }
        return h + peak * 0.1f * Fbm(q / 40f) * u;
    }

    public float ReefAt(Vector2 p, float inland)
    {
        float reef = OwnReefAt(p, inland);
        return reef > 0f && GrownWins(p) ? 0f : reef;
    }

    public const float BeachReadUnder = 3.6f, BeachReadOver = -4f;

    public static bool BeachIsRead(float h, float inland) => h < BeachReadUnder && (inland > 0f || h > BeachReadOver);

    float OwnReefAt(Vector2 p, float inland)
    {
        if (recipe.reef == ReefKind.None) return 0f;
        float beyond = -inland - recipe.reefOut;
        float ring = Mathf.Clamp01((1f - Mathf.Abs(beyond - recipe.reefWidth * 0.5f) / (recipe.reefWidth * 0.5f)) / (1f - recipe.reefFlat));
        if (ring <= 0f) return 0f;
        float across = Mathf.Abs(Mathf.DeltaAngle(Bearing(p), beachBearings[0])) * Mathf.Deg2Rad * p.magnitude;
        return ring * Edge(GapWidth * 0.5f, GapWidth * 0.5f + 8f, across);
    }

    public bool InsideReef(float inland) => recipe.reef != ReefKind.None && -inland < recipe.reefOut;

    public float Height(Vector2 p) => site == null || !site.Reaches(p) ? OwnHeight(p, out _, out _, false) : Height(p, out _, out _);

    public readonly List<Earthwork> works = new();
    public readonly List<Way> ways = new();
    public readonly List<FieldPatch> fields = new();
    public readonly List<RiverWork> rivers = new();
    public readonly List<FloatingQuay> floats = new();
    public Banks banks = new();
    public StreetBeds beds = new();
    public GorgePlan gorge;
    HillWater water;

    public HillWater Water
    {
        get => water;
        set => water = value;
    }

    public float Height(Vector2 p, out float inland, out bool lake)
    {
        if (site == null || !site.Reaches(p)) return OwnHeight(p, out inland, out lake);
        float h = site.Keeps(p) ? site.SiteHeight(p) : site.Blended(p, q => OwnHeight(q, out _, out _));
        inland = site.Inland(p, Inland(p, out _));
        inland = h < 0f ? Mathf.Min(inland, -SiteShore) : Mathf.Max(inland, SiteShore);
        lake = false;
        return h;
    }

    public const float SiteShore = 0.01f;

    float OwnHeight(Vector2 p, out float inland, out bool lake, bool saysInland = true)
    {
        float h = WorkedHeight(p, out inland, out lake, true, saysInland);
        return mark == null || lake ? h : mark.Apply(p, h);
    }

    public float HeightBySide(Vector2 p, out float side, out bool lake) => site == null && recipe.reef == ReefKind.None ? OwnHeight(p, out side, out lake, false) : Height(p, out side, out lake);

    public float Hill(Vector2 p) => WorkedHeight(p, out _, out _, false, false);

    float WorkedHeight(Vector2 p, out float inland, out bool lake, bool bedded = true, bool saysInland = true)
    {
        float h = Natural(p, out inland, out lake, saysInland);
        return WorkedOver(p, h, ref lake, bedded);
    }

    public bool OnlyGiven => given != null && site == null && mark == null;

    public float GivenHeight(Vector2 p)
    {
        bool lake = false;
        return WorkedOver(p, given(p), ref lake, true);
    }

    float WorkedOver(Vector2 p, float h, ref bool lake, bool bedded)
    {
        if (works.Count == 0 && ways.Count == 0 && rivers.Count == 0 && banks.Count == 0 && beds.Count == 0) return h;
        float own = h;
        for (int k = 0; k < works.Count; k++) h = works[k].Apply(p, h);
        if (lake && own > 0f)
        {
            if (h <= own) return own;
            lake = false;
        }
        for (int k = 0; k < rivers.Count; k++) h = rivers[k].Apply(p, h);
        h = banks.Apply(p, h);
        for (int k = 0; k < ways.Count && h > 0f; k++) h = ways[k].Apply(p, h);
        if (bedded) h = beds.Apply(p, h);
        if (water != null) h = water.Banked(p, own, h);
        if (h >= LandFloor) lake = false;
        return h;
    }

    public bool IsLand(Vector2 p) => Inland(p, out _) > 0f || (grown != null && grown.Inland(p - grownAt, out _) > 0f && Kept(p) < 0.03f);

    public float Natural(Vector2 p) => Natural(p, out _, out _, false);

    public float WithoutRivers(Vector2 p)
    {
        float h = Natural(p, out _, out bool lake, false), own = h;
        foreach (var w in works) h = w.Apply(p, h);
        if (lake && own > 0f && h <= own) return own;
        h = banks.Apply(p, h);
        foreach (var w in ways) h = w.Apply(p, h);
        return beds.Apply(p, h);
    }

    public System.Func<Vector2, float> given;
    public System.Func<Vector2, bool> givenWet;

    float Given(Vector2 p, out float inland, out bool lake, bool saysInland)
    {
        float h = given(p);
        (inland, lake) = (h < 0f ? -SiteShore : SiteShore, false);
        if (!saysInland) return h;
        inland = Inland(p, out _);
        inland = h < 0f ? Mathf.Min(inland, -SiteShore) : Mathf.Max(inland, SiteShore);
        return h;
    }

    public float Natural(Vector2 p, out float inland, out bool lake, bool saysInland = true)
    {
        if (given != null) return Given(p, out inland, out lake, saysInland);
        float own = Faced(p, out inland, out lake, saysInland);
        float dry = own;
        if (water != null)
        {
            own = water.Raised(p, own);
            var on = water.LakeAt(p, own);
            if (on != null)
            {
                own = on.surface;
                lake = true;
            }
        }
        if (grown == null) return own;
        float h = GrownNatural(p, out float grownInland, out bool grownLake);
        asked = new Asked { shape = this, keep = keep, at = p, wins = h > dry };
        if (h <= own) return own;
        inland = grownInland;
        lake = grownLake;
        return h;
    }

    public float NaturalFrom(Vector2 p, out float ownInland)
    {
        if (given != null || worn != null || water != null)
        {
            ownInland = Inland(p, out _);
            return Natural(p);
        }
        float own = Faced(p, out ownInland, out _, true);
        return grown == null ? own : Mathf.Max(own, GrownNatural(p, out _, out _));
    }

    public float Dry(Vector2 p) => Faced(p, out _, out _, false);

    float Faced(Vector2 p, out float inland, out bool lake, bool saysInland)
    {
        float own = OwnNatural(p, out inland, out lake, saysInland);
        return recipe.face > 0f && worn?.Holds(p) != true ? SeaFace.On(recipe, p, own, inland) : own;
    }

    public float LakeBed(Vector2 p) => water == null ? Dry(p) : water.Raised(p, Dry(p));

    public HillLake LakeOn(Vector2 p) => water == null || water.lakes.Count == 0 ? null : water.LakeAt(p, LakeBed(p));

    public const float KeepDrop = 400f, KeepFade = 40f, CutFade = 60f, CutBend = 80f, CutBendEvery = 160f;

    public const float SeaFlatFrom = 260f, SeaFlatDeep = 30f;

    struct Asked
    {
        public IslandShape shape;
        public CityKeep keep;
        public Vector2 at;
        public bool wins;
    }

    [System.ThreadStatic] static Asked asked;

    public bool GrownWins(Vector2 p)
    {
        if (grown == null) return false;
        if (asked.shape != this || asked.keep != keep || asked.at.x != p.x || asked.at.y != p.y) asked = new Asked { shape = this, keep = keep, at = p, wins = GrownNatural(p, out _, out _) > OwnNatural(p, out _, out _, false) };
        return asked.wins;
    }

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

    float OwnNatural(Vector2 p, out float inland, out bool lake, bool saysInland)
    {
        (inland, lake) = (0f, false);
        if (!saysInland && worn != null && worn.Holds(p))
        {
            float laid = worn.Height(p);
            inland = laid < 0f ? -SiteShore : SiteShore;
            return laid;
        }
        if (!saysInland && FarAtSea(p, out inland)) return -recipe.deep;
        inland = Inland(p, out float size);
        if (worn != null && worn.Holds(p))
        {
            float was = worn.Height(p);
            inland = was < 0f ? Mathf.Min(inland, -SiteShore) : Mathf.Max(inland, SiteShore);
            return was;
        }
        if (SleepingBody.Is(recipe)) return SleepingBody.Height(recipe, p);
        if (-inland >= SeaFlatFrom && recipe.deep <= SeaFlatDeep && recipe.reefOut + recipe.reefWidth < SeaFlatFrom) return -recipe.deep;
        if (inland > 0f)
        {
            bool low = recipe.form == Landform.Valleys;
            bool head = recipe.coast > 0f && !low;
            float cliffDeep = low ? LowCliffDeep : head ? Mathf.Min(IslandRecipe.HeadlandDeep, size * IslandRecipe.HeadlandDeepOfSize) : Mathf.Min(CliffDeep, size * 0.35f);
            float beachShare = 1f - Edge(BeachDeep, BeachDeep * 2.5f, inland), cliffShare = 1f - Edge(cliffDeep * (head ? IslandRecipe.HeadlandLevel : 0.5f), cliffDeep, inland);
            float raised = Raised(p, inland, size), h = raised;
            float beach = beachShare > 0f || cliffShare > 0f ? OwnBeachAt(p, inland) : 0f;
            if (beachShare > 0f)
            {
                float beachH = BeachTop + BeachRise * inland + Mathf.Max(0f, inland - BeachDeep) * 0.5f;
                h = Mathf.Lerp(h, Mathf.Min(h, beachH), beach * beachShare);
            }
            if (cliffShare > 0f)
            {
                float cliffH = (low ? Mathf.Min(LowCliff, raised * LowCliffTimes) : Mathf.Clamp(recipe.peak * 0.45f, 4f, 40f)) * Edge(0f, 5f, inland);
                h = Mathf.Lerp(h, Mathf.Max(h, cliffH), (head && inland > IslandRecipe.HeadlandFace ? Headland(p, (inland - IslandRecipe.HeadlandFace) / (cliffDeep - IslandRecipe.HeadlandFace)) * (1f - beach) : OwnCliffAt(p, beach)) * cliffShare);
            }
            if (recipe.Years > 0 && !low && h > LandFloor) h = Mathf.Max(h + (old ?? Old).By(p), Mathf.Min(h, OldLand.Dry));
            if (h < LandFloor)
            {
                lake = inland > 30f && h < LandFloor - LakeBelow;
                h = lake ? h : LandFloor;
            }
            return h;
        }
        float dd = -inland;
        float floor = -recipe.deep;
        if (0.2f + GentlestSlope * Mathf.Min(dd, ShoreShelf) + OpenSlope * Mathf.Max(0f, dd - ShoreShelf) <= recipe.deep)
        {
            float beach = shore != null || told != null ? 0f : OwnBeachAt(p);
            float slope = told != null ? SeaSlope(p) : shore != null ? Mathf.Lerp(Mathf.Lerp(0.12f, 0.045f, shore.SeaBeach(p)), 1.2f, shore.SeaCliff(p)) : Mathf.Lerp(Mathf.Lerp(0.12f, 0.045f, beach), 1.2f, OwnCliffAt(p, beach));
            slope *= 0.75f + 0.5f * (Noise(p / 90f) * 0.5f + 0.5f);
            floor = -Mathf.Min(recipe.deep, 0.2f + slope * Mathf.Min(dd, ShoreShelf) + OpenSlope * Mathf.Max(0f, dd - ShoreShelf));
        }
        if (InsideReef(inland)) floor = Mathf.Max(floor, -recipe.lagoon);
        float reef = OwnReefAt(p, inland);
        if (reef > 0f) floor = Mathf.Lerp(floor, -recipe.reefTop, reef);
        return floor;
    }

    float SeaSlope(Vector2 p)
    {
        float bearing = Bearing(p);
        return Mathf.Lerp(Mathf.Lerp(0.12f, 0.045f, (float)told.Beached(bearing)), 1.2f, (float)told.Headland(bearing, OldShore.SeaSpread));
    }

    public const float GentlestSlope = 0.03f;

    public const float BeachBelow = 2.6f, BeachFrom = 0.3f;

    public IslandGround GroundAt(Vector2 p, float step = 2f, bool hinterlandWays = true)
    {
        float h = Height(p, out float inland, out bool lake);
        return GroundAt(p, h, inland, lake, step, hinterlandWays);
    }

    public IslandGround GroundAt(Vector2 p, float h, float inland, bool lake, float step, bool hinterlandWays = true)
    {
        if (h < 0f && inland <= 0f)
        {
            if (ReefAt(p, inland) > 0.5f) return IslandGround.Reef;
            return h > -4f ? IslandGround.Shallows : IslandGround.Deep;
        }
        if (lake) return IslandGround.Lake;
        float gx = Height(p + new Vector2(step, 0f)) - Height(p - new Vector2(step, 0f));
        float gz = Height(p + new Vector2(0f, step)) - Height(p - new Vector2(0f, step));
        return GroundOnLand(p, h, Mathf.Sqrt(gx * gx + gz * gz) / (2f * step), hinterlandWays);
    }

    public IslandGround GroundOnLand(Vector2 p, float h, float slope, bool hinterlandWays) => LandAt(p, h, slope, slope <= CliffFrom && h < BeachBelow ? BeachAt(p) : 0f, hinterlandWays);

    public bool OnACliff(Vector2 p, float step = 2f)
    {
        float h = Height(p, out float inland, out bool lake);
        if (lake || (h < 0f && inland <= 0f)) return false;
        float gx = Height(p + new Vector2(step, 0f)) - Height(p - new Vector2(step, 0f));
        float gz = Height(p + new Vector2(0f, step)) - Height(p - new Vector2(0f, step));
        return Mathf.Sqrt(gx * gx + gz * gz) / (2f * step) > CliffFrom;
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
        site = from.site;
        water = from.water;
        worn = from.worn;
        lived = from.lived;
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

    public const float CliffSlope = 0.9f, GreenSlope = 1.25f;

    public bool Clothed => recipe.Years > 0 && OldLandKind.Of(recipe.biome).green;

    public float CliffFrom => Clothed ? GreenSlope : CliffSlope;

    public bool StreetsLaid => banks.Count > 0 || beds.Count > 0 || keep != null || hinterland != null;

    public bool Worked => works.Count > 0 || ways.Count > 0 || banks.Count > 0;

    public float Unworked(Vector2 p)
    {
        float own = Natural(p, out _, out bool lake, false), h = own;
        if (lake && own > 0f) return own;
        foreach (var r in rivers) h = r.Apply(p, h);
        return water == null ? h : water.Banked(p, own, h);
    }

    public float UnworkedSlope(Vector2 p, float step)
    {
        float gx = Unworked(p + new Vector2(step, 0f)) - Unworked(p - new Vector2(step, 0f));
        float gz = Unworked(p + new Vector2(0f, step)) - Unworked(p - new Vector2(0f, step));
        return Mathf.Sqrt(gx * gx + gz * gz) / (2f * step);
    }

    public IslandGround LandAt(Vector2 p, float h, float slope, float beach, bool hinterlandWays = true)
    {
        if (slope > CliffFrom) return IslandGround.Cliff;
        if (site != null && site.Wet(p) || givenWet != null && givenWet(p) || worn != null && worn.Wet(p)) return IslandGround.River;
        foreach (var r in rivers)
            if (r.InWater(p, h)) return IslandGround.River;
        foreach (var w in ways)
            if (w.kind != WayKind.Bridge && (hinterlandWays || !w.hinterland) && w.On(p)) return IslandGround.Road;
        if (banks.Count > 0 && banks.Made(p, Mathf.Max(0f, Natural(p)))) return IslandGround.Road;
        if ((beach > BeachFrom && h < BeachBelow) || h < 0.9f) return h < 0.9f && BehindABank(p) ? IslandGround.Low : IslandGround.Beach;
        return Inland(p, h, slope);
    }

    public IslandGround WithNoStream(Vector2 p) => Inland(p, Height(p), 0f);

    IslandGround Inland(Vector2 p, float h, float slope)
    {
        foreach (var patch in fields)
            if ((kept == null || !kept.Holds(p)) && (patch.only != null || slope < FieldPatch.SteepestField) && patch.Holds(p)) return IslandGround.Field;
        var own = SleepingBody.Is(recipe) && SleepingBody.Bare(recipe, p, slope) ? IslandGround.Cliff : Rise(h, recipe.peak);
        if (grown == null) return own;
        var grownRise = Rise(h, grown.recipe.peak);
        return own != grownRise && GrownWins(p) ? grownRise : own;
    }

    static IslandGround Rise(float h, float peak)
    {
        float f = h / Mathf.Max(peak, 1f);
        return f < 0.35f ? IslandGround.Low : f < 0.7f ? IslandGround.Mid : IslandGround.High;
    }

    public const float SandPerBeach = 3f, NoSand = -1f, SandEnds = 0.9f;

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
        sand = bare ? SandOnBare(ground, h) : sea ? SandEnds - h : Sand(p, h, beach);
        return drawnOver ? Inland(p, h, slope) : ground;
    }

    float SandOnBare(IslandGround ground, float h) => ground != IslandGround.Cliff ? NoSand : lived != null ? SandEnds - h : SleepingBody.Is(recipe) ? Mathf.Min(NoSand, SandEnds - h) : NoSand;

    public float Sand(Vector2 p, float h, float beach)
    {
        float shore = Mathf.Min((beach - BeachFrom) * SandPerBeach, BeachBelow - h);
        if (h < BeachBelow && BehindABank(p)) return Mathf.Min(shore, h - 0.9f);
        return Mathf.Max(shore, 0.9f - h);
    }
}
