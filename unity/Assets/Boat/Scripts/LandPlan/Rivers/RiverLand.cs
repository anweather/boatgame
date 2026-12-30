// The land a river has made round itself (#1756): from the ground as it was, its course and side streams (RiverCourse), its still waters (RiverStill) and what it has filled the valley with, the height of the ground at any place, the water's level and depth there, how fast it runs, and what lies there: gravel laid on the inside of a bend, a bank cut under on the outside with its turf slumped before it, stones by the water's strength, mud where it stands. Plain sums, the same on every machine.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class RiverLand
{
    public const float Reach = 26f, Cell = 6f, Marked = Reach + 2f * Cell, FillCell = 8f, Bar = 0.6f, OverTheSea = 0.05f, FillsDown = 80f, WallFrom = 6f, WallBegins = 1f, WallStands = 7f;
    const int EveryStation = 3;

    public readonly int seed;
    public readonly List<RiverCourse> courses;
    public readonly List<RiverStill> stills;
    public readonly List<RiverWall> walls = new();
    public readonly Func<Vector2, float> before;
    public readonly Func<Vector2, float, float> worked;
    readonly Dictionary<long, List<(int course, int station)>> index = new();
    readonly List<RiverSource> sources;
    readonly Vector2 fillFrom;
    readonly int fillWide, fillDeep;
    readonly float[] fill;
    readonly Reaching reaches;
    public readonly bool walled;
    public readonly Vector2 low, high;
    public Func<Vector2, float> seaward;
    public Func<Vector2, bool> sea;
    public RiverClad clad;
    public string biome;

    public RiverLand(int seed, Func<Vector2, float> before, List<RiverCourse> courses, List<RiverStill> stills, List<RiverSource> more = null, Func<Vector2, float, float> worked = null)
    {
        this.seed = seed;
        this.before = before;
        this.courses = courses;
        this.stills = stills;
        this.worked = worked;
        walled = courses.Exists(c => c.walled);
        low = Vector2.one * float.MaxValue;
        high = Vector2.one * float.MinValue;
        for (int c = 0; c < courses.Count; c++)
            for (int k = 0; k < courses[c].steps.Length; k += EveryStation)
            {
                var at = courses[c].steps[k].at;
                (low, high) = (Vector2.Min(low, at), Vector2.Max(high, at));
                Indexed(at, (c, k));
            }
        foreach (var still in stills) (low, high) = (Vector2.Min(low, still.at - still.half), Vector2.Max(high, still.at + still.half));
        reaches = new Reaching(this);
        sources = Sources(more);
        float slopes = 40f;
        foreach (var s in sources) slopes = Mathf.Max(slopes, Mathf.Min((s.high + 1f) / s.slope, 260f));
        fillFrom = low - Vector2.one * slopes;
        var size = high + Vector2.one * slopes - fillFrom;
        (fillWide, fillDeep) = ((int)(size.x / FillCell) + 2, (int)(size.y / FillCell) + 2);
        fill = new float[fillWide * fillDeep];
        GridRows.Each(fillDeep, Filled);
    }

    public IEnumerable<RiverFall> EveryFall
    {
        get
        {
            foreach (var course in courses)
                foreach (var fall in course.falls) yield return fall;
        }
    }

    void Indexed(Vector2 at, (int, int) station)
    {
        int i0 = Down((at.x - Reach) / Cell), i1 = Down((at.x + Reach) / Cell), j0 = Down((at.y - Reach) / Cell), j1 = Down((at.y + Reach) / Cell), wide = i1 - i0 + 1;
        for (int o = 0; o < wide * (j1 - j0 + 1); o++)
        {
            long key = Key(i0 + o % wide, j0 + o / wide);
            if (!index.TryGetValue(key, out var here)) index[key] = here = new List<(int, int)>();
            here.Add(station);
        }
    }

    static int Down(float v) => Mathf.FloorToInt(v);

    static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

    List<RiverSource> Sources(List<RiverSource> more)
    {
        var all = new List<RiverSource>();
        foreach (var c in courses)
            for (int k = 0; k < c.steps.Length; k += 6)
            {
                var s = c.steps[k];
                if (s.sand > 0.4f && s.level < 1f) continue;
                float steep = 0f;
                for (int o = -8; o <= 8; o++) steep = Mathf.Max(steep, c.steps[Mathf.Clamp(k + o * 6, 0, c.steps.Length - 1)].steep);
                all.Add(new RiverSource { at = s.at, high = s.level + Mathf.Lerp(0.55f, 0.95f, Mathf.Clamp01(s.half - 0.8f)), slope = Mathf.Lerp(0.055f * Mathf.Clamp(2.4f / s.half, 1f, 3f), 0.5f, c.plain ? 1f : RiverNoise.Ease(0.08f, 0.15f, steep)) });
            }
        if (more != null) all.AddRange(more);
        return all;
    }

    void Filled(int j)
    {
        float y = fillFrom.y + j * FillCell;
        for (int i = 0; i < fillWide; i++) fill[j * fillWide + i] = -1000f;
        foreach (var s in sources)
        {
            float round = (s.high + FillsDown) / s.slope + 7f, off = y - s.at.y;
            if (Mathf.Abs(off) > round) continue;
            float half = Mathf.Sqrt(round * round - off * off);
            int last = Mathf.Min(Down((s.at.x + half - fillFrom.x) / FillCell) + 1, fillWide - 1);
            for (int i = Mathf.Max(Down((s.at.x - half - fillFrom.x) / FillCell), 0); i <= last; i++)
            {
                float across = fillFrom.x + i * FillCell - s.at.x;
                fill[j * fillWide + i] = Mathf.Max(fill[j * fillWide + i], s.high - s.slope * Mathf.Max(Mathf.Sqrt(across * across + off * off) - 7f, 0f));
            }
        }
    }

    float FillAt(Vector2 p)
    {
        var f = (p - fillFrom) / FillCell;
        if (f.x < 0f || f.y < 0f || f.x >= fillWide - 1 || f.y >= fillDeep - 1) return -1000f;
        int i = (int)f.x, j = (int)f.y, k = j * fillWide + i;
        return Mathf.Lerp(Mathf.Lerp(fill[k], fill[k + 1], f.x - i), Mathf.Lerp(fill[k + fillWide], fill[k + fillWide + 1], f.x - i), f.y - j);
    }

    public float Base(Vector2 p)
    {
        float was = before(p), filled = FillAt(p);
        if (seaward != null && filled > was) filled -= 40f * seaward(p);
        if (filled > was - 1.5f && sea != null && sea(p)) filled = -1000f;
        if (filled > was - 1.5f)
        {
            float rolls = 0.22f * RiverNoise.At(seed + 11, p.x / 19f, p.y / 19f) + 0.09f * RiverNoise.At(seed + 12, p.x / 6f, p.y / 6f);
            was = RiverNoise.Most(was, filled + rolls * Mathf.Clamp01((filled - was) * 0.5f + 0.3f), 1.5f);
        }
        return worked != null ? worked(p, was) : was;
    }

    public bool Beside(Vector2 p, int course, out RiverSpot place)
    {
        place = default;
        return index.TryGetValue(Key(Down(p.x / Cell), Down(p.y / Cell)), out var here) && Beside(p, course, here, out place);
    }

    bool Beside(Vector2 p, int course, List<(int course, int station)> here, out RiverSpot place)
    {
        place = default;
        float best = Reach * Reach;
        int found = -1;
        foreach (var (c, k) in here)
        {
            if (c != course) continue;
            float d = (courses[c].steps[k].at - p).sqrMagnitude;
            if (d < best) (best, found) = (d, k);
        }
        if (found < 0) return false;
        var steps = courses[course].steps;
        int from = Mathf.Max(found - EveryStation - 1, 0), till = Mathf.Min(found + EveryStation + 1, steps.Length - 1);
        best = float.MaxValue;
        float along = 0f;
        for (int k = from; k < till; k++)
        {
            Vector2 a = steps[k].at, ab = steps[k + 1].at - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)), d = (a + ab * t - p).sqrMagnitude;
            if (d < best) (best, along) = (d, (k + t) * RiverCourse.Every);
        }
        var s = courses[course].At(along);
        var off = p - s.at;
        float aside = s.way.x * off.y - s.way.y * off.x, away = Mathf.Sqrt(best);
        place = new RiverSpot { course = course, along = along, aside = aside < 0f ? -away : away, step = s };
        return true;
    }

    public static float DeepAcross(in RiverStep s, float aside)
    {
        float sharp = Mathf.Abs(s.bend), t = -aside / s.half * (s.bend >= 0f ? 1f : -1f), middle = 0.5f * sharp;
        float u = t > middle ? (t - middle) / (1f - middle) : (middle - t) / (1f + middle);
        u = Mathf.Clamp01(u);
        float bowl = 1f - u * u, sheer = 1f - u * u * u * u;
        return s.deep * Mathf.Lerp(bowl, t > middle ? sheer : bowl * Mathf.Lerp(1f, bowl, sharp), 0.75f);
    }

    public float Slumped(int course, float along) => RiverNoise.Ease(0.1f, 0.35f, RiverNoise.Along(seed + 21 + course, along / 7.5f));

    float Falls(in RiverSpot p, out float past)
    {
        past = 0f;
        foreach (var fall in courses[p.course].falls)
        {
            past = p.along - fall.lip * RiverCourse.Every;
            if (past > -4f && past < 5f) return fall.High;
        }
        return 0f;
    }

    float Rise(in RiverSpot p, float beyond, out float bar)
    {
        var s = p.step;
        float outer = p.aside * s.bend < 0f ? 1f : -1f, sharp = RiverNoise.Ease(0.1f, 0.7f, Mathf.Abs(s.bend)) * (1f - s.fall) * (1f - s.sand);
        float plain = beyond * 0.42f + 0.05f, cut = 0f;
        bar = 0f;
        if (outer > 0f)
        {
            float torn = Torn(p.course, p.along), e = Mathf.Max(beyond - 0.35f + torn * 0.6f, 0f), slump = Slumped(p.course, p.along);
            e = Mathf.Max(e - RiverBanks.Behind * Lined(p), 0f);
            float sheer = e * 2.6f, fallen = Mathf.Min(e * 1.5f, 0.5f) + Mathf.Max(e - 1.9f, 0f) * 2.2f - 0.12f * RiverNoise.Ease(0.5f, 1.2f, e) * (1f - RiverNoise.Ease(1.4f, 1.9f, e));
            cut = LaidBack(Mathf.Lerp(sheer, fallen, slump), Stands(p.course, p.along));
        }
        else
        {
            float wide = 1.6f + 1.7f * s.half * sharp;
            bar = sharp * (1f - RiverNoise.Ease(wide * 0.8f, wide * 1.35f, beyond));
            float focus = s.half * 5.2f / Mathf.Max(Mathf.Abs(s.bend), 0.05f);
            cut = beyond * 0.1f + 0.06f * RiverNoise.Wave(beyond / 3.1f) * Mathf.Clamp01(beyond) + Mathf.Max(beyond - wide, 0f) * 0.45f + Mathf.Max(beyond + s.half - focus * 0.6f, 0f) * 0.4f;
        }
        float rise = Mathf.Lerp(plain, cut, sharp);
        rise = Mathf.Lerp(rise, Mathf.Min(beyond, 1.1f) * 0.55f + Mathf.Max(beyond - 1.1f, 0f) * 0.17f, s.fall) + Mathf.Max(beyond - 5.5f, 0f) * Mathf.Lerp(0.28f, 0.12f, s.fall);
        return Mathf.Lerp(rise, beyond * 0.06f + Dune(p.along, beyond) + Mathf.Max(beyond - 13f, 0f) * 0.22f, s.sand);
    }

    public float Torn(int course, float along) => 0.45f * RiverNoise.Along(seed + 23 + course, along / 2.3f) + 0.3f * RiverNoise.Along(seed + 24 + course, along / 0.9f);

    public float Stands(int course, float along) => 1.75f + 0.55f * RiverNoise.Along(seed + 25 + course, along / 6.1f);

    public float Lined(in RiverSpot p)
    {
        var s = p.step;
        float ends = Mathf.Min(p.along, courses[p.course].Length - p.along);
        foreach (var fall in courses[p.course].falls) ends = Mathf.Min(ends, Mathf.Abs(p.along - fall.lip * RiverCourse.Every) - 5f);
        return RiverNoise.Ease(0.3f, 0.62f, Mathf.Abs(s.bend)) * (1f - RiverNoise.Ease(0.1f, 0.4f, s.fall)) * (1f - RiverNoise.Ease(0.05f, 0.3f, s.sand)) * RiverNoise.Ease(1.2f, 1.9f, s.half) * RiverNoise.Ease(2f, 6f, ends);
    }

    static float LaidBack(float rise, float stands) => RiverNoise.Least(rise, stands + Mathf.Max(rise - stands, 0f) * 0.24f, 0.4f);

    float Sandy(Vector2 p, float sand) => sand <= 0f || sand >= 1f ? sand : RiverNoise.Ease(0.38f, 0.62f, sand + 0.3f * RiverNoise.At(seed + 40, p.x / 4.3f, p.y / 4.3f) + 0.22f * RiverNoise.At(seed + 41, p.x / 1.3f, p.y / 1.3f) + 0.14f * RiverNoise.At(seed + 42, p.x / 0.6f, p.y / 0.6f));

    float Dune(float place, float beyond) => RiverNoise.Ease(4f, 9f, beyond) * (0.45f + 0.45f * RiverNoise.At(seed + 38, place / 5.3f, beyond / 4.1f) + 0.2f * RiverNoise.At(seed + 39, place / 1.9f, beyond / 1.7f));

    public bool Grows(Vector2 p, float within)
    {
        for (int c = 0; c < courses.Count; c++)
            if (Beside(p, c, out var place) && Mathf.Abs(place.aside) < place.step.half + (place.step.half < 1.4f ? within * 0.35f : within)) return true;
        foreach (var still in stills)
            if (still.Out(p) < within * 0.5f) return true;
        return false;
    }

    public float Rocky(Vector2 p, in RiverHere here)
    {
        if (here.stepped < 0.05f || here.Deep > 0f) return here.face;
        const float Off = 0.8f;
        float east = At(p + new Vector2(Off, 0f)).ground - here.ground, north = At(p + new Vector2(0f, Off)).ground - here.ground, steep = Mathf.Sqrt(east * east + north * north) / Off;
        return Mathf.Max(here.face, here.stepped * (1f - here.gravel) * RiverNoise.Ease(0.46f, 0.66f, steep + 0.12f * RiverNoise.At(seed + 43, p.x / 2.9f, p.y / 2.9f)));
    }

    public bool WaterNear(Vector2 p, float sandy = 0f, float within = 3f)
    {
        for (int c = 0; c < courses.Count; c++)
            if (Beside(p, c, out var place) && Mathf.Abs(place.aside) < place.step.half + within + sandy * place.step.sand) return true;
        foreach (var still in stills)
            if (still.Out(p) < within) return true;
        return false;
    }

    public float LevelBeside(Vector2 p)
    {
        float level = -1000f, least = float.MaxValue;
        for (int c = 0; c < courses.Count; c++)
            if (Beside(p, c, out var place) && Mathf.Abs(place.aside) < least) (level, least) = (place.step.level, Mathf.Abs(place.aside));
        foreach (var still in stills)
            if (still.Out(p) < 3f && still.level > level) level = still.level;
        return level;
    }

    public float SandBeside(Vector2 p)
    {
        float most = 0f;
        for (int c = 0; c < courses.Count; c++)
            if (Beside(p, c, out var place)) most = Mathf.Max(most, place.step.sand);
        return most;
    }

    public float Churned(Vector2 p)
    {
        float most = 0f;
        foreach (var course in courses)
            foreach (var fall in course.falls)
            {
                float off = (p - fall.at - fall.way * (0.95f + 0.12f * fall.High)).magnitude;
                most = Mathf.Max(most, Mathf.Clamp01(1.25f - off / (1.1f + fall.half * 1.15f + 0.25f * fall.High)));
            }
        return most;
    }

    public RiverHere At(Vector2 p)
    {
        var here = new RiverHere { ground = Base(p), level = -1000f, beyond = 100f };
        if (!Reached(p)) return here;
        float top = here.ground;
        if (index.TryGetValue(Key(Down(p.x / Cell), Down(p.y / Cell)), out var beside))
            for (int c = 0; c < courses.Count; c++)
                if (Beside(p, c, beside, out var place)) Run(p, place, top, ref here);
        foreach (var still in stills) Stand(p, still, top, ref here);
        return here;
    }

    void Run(Vector2 p, in RiverSpot place, float top, ref RiverHere here)
    {
        var s = place.step;
        float past = Mathf.Abs(place.aside), beyond = past - s.half;
        float ends = Mathf.Min(place.along, courses[place.course].Length - place.along);
        if (ends <= 0.01f && beyond > -s.half * 0.2f && past > s.half) return;
        here.near = true;
        here.beyond = Mathf.Min(here.beyond, beyond);
        if (here.along == 0f || beyond < 0.4f) (here.along, here.aside) = (place.along + place.course * 977f, place.aside);
        float falls = Falls(place, out float lip);
        if (falls > 0f && beyond > 0.25f && beyond < 6f)
        {
            here.face = (1f - RiverNoise.Ease(2.2f, 6f, beyond)) * RiverNoise.Ease(-2.2f, -0.6f, lip) * (1f - RiverNoise.Ease(1.2f, 3f, lip));
        }
        else if (falls > 0f) here.face = RiverNoise.Ease(-2.2f, -0.6f, lip) * (1f - RiverNoise.Ease(1.2f, 3f, lip));
        float rough = (0.35f + 0.65f * s.fall) * Mathf.Min(s.stone, 0.5f), grit = rough * (0.5f * RiverNoise.At(seed + 31, p.x / 1.1f, p.y / 1.1f) + 0.3f * RiverNoise.At(seed + 32, p.x / 0.55f, p.y / 0.55f));
        if (beyond < 0f)
        {
            float deep = DeepAcross(s, place.aside), bed = s.level - deep + grit * Mathf.Clamp01(deep * 4f);
            if (s.level > 0.15f) bed = Mathf.Max(bed, Mathf.Min(s.level - 0.1f, OverTheSea + 0.12f * grit));
            bed += RiverMouth.Bar(seed, s, place, deep);
            if (bed > here.ground)
            {
                if (s.sand <= 0f || here.level > -100f) return;
                (here.level, here.way, here.quick) = (here.ground + s.level - bed, s.way, s.quick);
                (here.sand, here.bare) = (Mathf.Max(here.sand, Sandy(p, s.sand)), 1f);
                return;
            }
            here.ground = bed;
            if (here.level < s.level) here.level = s.level;
            here.way = s.way;
            here.quick = Mathf.Max(here.quick, s.quick);
            here.still = Mathf.Max(here.still, s.pool * (1f - s.quick));
            float slack = s.pool * (1f - s.fall) * RiverNoise.Ease(0.4f, 0.9f, deep / Mathf.Max(s.deep, 0.1f)) * RiverNoise.Ease(0.035f, 0.01f, s.steep);
            here.gravel = 1f - 0.8f * Sandy(p, s.sand);
            here.coarse = Mathf.Max(here.coarse, RiverNoise.Ease(0.12f, 0.45f, s.stone));
            here.mud = Mathf.Max(here.mud, 0.3f * slack);
            here.sand = Mathf.Max(here.sand, Sandy(p, s.sand));
            here.bare = 1f;
            return;
        }
        float rise = Rise(place, beyond, out float bar), bank = s.level + rise + grit * Mathf.Clamp01(1f - beyond * 0.4f);
        if (courses[place.course].walled && top - WallFrom > bank) bank = Walled(bank, top, beyond + grit, ref here);
        float h = RiverNoise.Least(top, bank, 0.35f);
        float stands = RiverMouth.Beside(s, beyond, Mathf.Min(h, here.ground));
        if (here.level < stands && beyond < (falls > 0f && lip > -2.5f && lip < 2.5f ? 0.3f : 3f + RiverGround.SandBeyond * s.sand)) here.level = stands;
        if (beyond < 3f && here.way == Vector2.zero) (here.way, here.quick) = (s.way, s.quick);
        here.sand = Mathf.Max(here.sand, Sandy(p, s.sand) * (1f - RiverNoise.Ease(16f, 25f, beyond)));
        if (beyond < 20f) here.stepped = Mathf.Max(here.stepped, RiverNoise.Ease(0.4f, 0.8f, s.fall) * RiverNoise.Ease(20f, 13f, beyond));
        if (h >= here.ground) return;
        here.ground = h;
        float over = h - s.level, ragged = 0.18f * RiverNoise.At(seed + 33, p.x / 2.7f, p.y / 2.7f) + 0.1f * RiverNoise.At(seed + 34, p.x / 0.9f, p.y / 0.9f);
        float laid = bar * (1f - RiverNoise.Ease(Bar * 0.55f, Bar, over + ragged)), edge = (1f - RiverNoise.Ease(0.12f, 0.4f, over + ragged)) * (1f - RiverNoise.Ease(0.5f, 1.6f, beyond + ragged * 3f)), stony = s.fall * (1f - RiverNoise.Ease(1.2f, 3.2f, beyond + ragged * 5f));
        here.gravel = Mathf.Max(here.gravel, Mathf.Max(laid, Mathf.Max(edge, stony)) * (1f - s.sand));
        here.coarse = Mathf.Max(here.coarse, Mathf.Max(stony, RiverNoise.Ease(0.16f, 0.5f, s.stone) * (0.5f + 0.5f * edge)));
        here.bare = Mathf.Max(here.bare, Mathf.Max(here.gravel, here.sand));
    }

    static float Walled(float bank, float top, float beyond, ref RiverHere here)
    {
        float wall = Mathf.Lerp(bank, top - WallFrom, RiverNoise.Ease(WallBegins, WallStands, beyond));
        here.face = Mathf.Max(here.face, RiverNoise.Ease(0.02f, 0.45f, wall - bank));
        return wall;
    }

    void Stand(Vector2 p, RiverStill still, float top, ref RiverHere here)
    {
        if ((p - still.at).sqrMagnitude > StillRound(still) * StillRound(still)) return;
        float outside = still.Out(p);
        if (outside > 22f) return;
        if (still.kind == RiverStill.Kind.UnderAFall && outside > 0f) here.stepped = Mathf.Max(here.stepped, RiverNoise.Ease(13f, 7f, outside));
        if (still.Behind(p)) return;
        float h = outside < 0f ? still.level - still.Deep(outside) : RiverNoise.Least(top, still.level + still.Rise(outside), 0.3f);
        if (outside < 0f || h < here.ground)
        {
            here.near = true;
            here.beyond = Mathf.Min(here.beyond, outside);
            if (h < here.ground) here.ground = h;
        }
        if (outside < 2.5f && here.level < still.level && (outside <= 0f || here.level < -100f || !walled)) here.level = still.level;
        float ragged = 0.5f * RiverNoise.At(seed + 35, p.x / 3.3f, p.y / 3.3f) + 0.25f * RiverNoise.At(seed + 36, p.x / 1.1f, p.y / 1.1f), into = -outside;
        if (into > 0f)
        {
            here.still = 1f;
            here.quick *= RiverNoise.Ease(3f, 0f, into);
            here.bare = 1f;
        }
        float shore = 1f - RiverNoise.Ease(0.6f, 2.2f, outside + ragged * 1.6f);
        if (still.kind == RiverStill.Kind.Lake)
        {
            here.mud = Mathf.Max(here.mud * shore, shore * (0.95f - here.gravel * 0.9f));
            here.bare = Mathf.Max(here.bare, shore);
            if (into > 1.5f) here.gravel *= RiverNoise.Ease(9f, 2f, into);
        }
        else if (still.kind == RiverStill.Kind.Spring)
        {
            float sandy = RiverNoise.Ease(-1.2f, 1.8f, into + ragged);
            here.sand = Mathf.Max(here.sand, sandy);
            here.gravel = Mathf.Max(here.gravel, shore) * (1f - sandy);
            here.coarse = Mathf.Max(here.coarse, 0.7f * shore);
            here.bare = Mathf.Max(here.bare, shore);
        }
        else
        {
            here.gravel = Mathf.Max(here.gravel, shore);
            if (outside > 0.9f && h < top - 0.3f) here.face = Mathf.Max(here.face, RiverNoise.Ease(0.9f, 2f, outside));
            here.coarse = Mathf.Max(here.coarse, shore);
            here.bare = Mathf.Max(here.bare, shore);
        }
    }
}
