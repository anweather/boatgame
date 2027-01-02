// The great fall one can walk behind (634): a hard bed lies over a soft one, the river has eaten the soft rock out from under it and gone back up its valley, and left a gorge below. From its river's course and the ground as it was: the ground with the gorge cut into it, the ground under the hard bed (a hollow behind the water with a trodden ledge through it), the pool, the great blocks that broke off, and the way that goes up the river, behind the water, out on the other side and up to the rim. Plain sums, the same on every machine.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class GreatFall
{
    public const float High = 13.5f, Half = 7.5f, Hard = 4.6f, Ledge = 2.1f, LedgeWide = 2.5f, Sunk = 0.5f, StepBehind = 2.4f, FloorWide = 5.5f, PoolRound = 10.5f, PoolAhead = 10.2f, WayHalf = 0.8f, StepsHalf = 0.8f, Talus = 0.68f, ClimbsFrom = 4f, TurnsLeast = 3f, Scree = 1.35f, CloseTo = 40f, RockOffTheWay = 11f, WayClear = 1.9f, SheerTo = 82f, WallsOff = 18f, Ravine = 0.8f, StillAhead = 0.8f, OutUnder = 0.2f, BackedFrom = 0.5f, OpensBefore = 17f, OpensLeft = 2f, DryLeast = 0.7f, SkinBack = 5f, ChannelBeside = 3f, HillsAhead = 26f, WallLeast = 7f, OpenLeast = 14f, OpensShort = 16f, FlankFrom = 13f, FlankWhole = 25f, Blends = 5f, StepHigh = 0.72f, Turfed = 0.3f, OverTheSea = 1.2f, Scrambles = 0.78f, ClimbsLeast = 12f, ClimbsEasily = 0.6f, SteepensFrom = 15f, Steepens = 0.7f, BankWhole = 6f, BankTo = 11f, ButtsOut = 1.1f;
    const int WayFrom = 640;

    public readonly int seed;
    public readonly RiverCourse course;
    public readonly RiverFall fall;
    public readonly GreatFallRim rim;
    public readonly Func<Vector2, float> natural;
    public readonly List<Vector2> way = new();
    public readonly Vector2 left;
    public readonly OldFire old;
    public float shifts;
    readonly bool stepped = IslandWorld.Current.PathSteps;

    public float Middle { get; private set; }

    public float LeavesAt => outAt;

    static readonly Vector2[] ShortTurns = { new(2.6f, 1.3f), new(4.2f, 4.6f), new(4.4f, 9f), new(3.4f, 13.5f), new(1.6f, 18f), new(-0.4f, 22.5f), new(-2.4f, 27f) };
    static readonly Vector2[] Turns = { new(3.6f, 1.4f), new(6f, 5f), new(7.2f, 10f), new(7.6f, 16f), new(7f, 23f) };
    float[] tops, bases, slopes;
    bool shortLeft;
    float hillRises, outAt, joins, climbs, climbsFrom, steadyFrom, turnsAt = 1e9f;
    Vector2 cornerLeft;
    Vector2 low, high;
    int ends;
    float sheerRight, sheerLeft;

    public GreatFall(int seed, RiverCourse course, Func<Vector2, float> natural)
    {
        (this.seed, this.course) = (seed, course);
        fall = course.falls[0];
        left = new Vector2(-fall.way.y, fall.way.x);
        this.natural = new GreatFallHills(natural, Out(new Vector2(0f, HillsAhead))).At;
        (sheerRight, sheerLeft) = (15f, 28f);
        hillRises = RiverNoise.Ease(4f, 10f, this.natural(Out(new Vector2(-34f, 26f))) - fall.top);
        Ends();
        var (onRight, onLeft) = (Short(-1f), Along(SheerTo));
        rim = new GreatFallRim(fall.half, onRight, onLeft, shortLeft);
        Heights();
        FindsTheNook();
        Climb();
        Goes();
        LaysSteps();
        old = new OldFire(this);
    }

    void Ends()
    {
        ends = course.steps.Length - 1;
        for (int k = fall.lip + 80; k < course.steps.Length; k++)
        {
            if (natural(course.steps[k].at) - course.steps[k].level > 1.6f) continue;
            ends = k;
            break;
        }
        (low, high) = (Vector2.one * float.MaxValue, Vector2.one * float.MinValue);
        for (int k = Mathf.Max(fall.lip - 40, 0); k <= ends; k++) (low, high) = (Vector2.Min(low, course.steps[k].at), Vector2.Max(high, course.steps[k].at));
        (low, high) = (low - Vector2.one * 60f, high + Vector2.one * 60f);
    }

    void Heights()
    {
        for (int k = 1; k < rim.at.Count; k++) if (rim.at[k - 1].x < 0f && rim.at[k].x >= 0f) (shifts, Middle) = (84f - k * GreatFallRim.Every, k * GreatFallRim.Every);
        tops = new float[rim.at.Count];
        bases = new float[tops.Length];
        for (int k = 0; k < tops.Length; k++) (tops[k], bases[k]) = (TopOf(rim.at[k]) - Notched(k * GreatFallRim.Every, rim.at[k]), course.At(fall.lip * RiverCourse.Every + Mathf.Max(rim.at[k].y, 9f)).level);
        for (float along = Middle; along < rim.Long && cornerLeft != Vector2.zero; along += GreatFallRim.Every)
            if (turnsAt > rim.Long || (rim.Point(along) - cornerLeft).sqrMagnitude < (rim.Point(turnsAt) - cornerLeft).sqrMagnitude) turnsAt = along;
        slopes = new float[tops.Length];
        for (int k = 0; k < tops.Length; k++)
        {
            float along = k * GreatFallRim.Every, turned = Flanked(rim.at[k]);
            if (cornerLeft != Vector2.zero) turned = Mathf.Max(turned, RiverNoise.Ease(turnsAt - 5f, turnsAt + 4f, along));
            if (turned <= 0f || !Flank(Out(rim.at[k] + rim.outs[k] * 3.5f), out float laid)) continue;
            bases[k] = Mathf.Lerp(bases[k], Mathf.Min(laid - 1.15f, tops[k] - 1.7f), turned);
            if (Flank(Out(rim.at[k] + rim.outs[k] * 7.5f), out float further)) slopes[k] = turned * Mathf.Clamp((laid - further) * 0.25f, 0f, Talus * 1.2f);
        }
        for (int k = Mathf.RoundToInt(Middle / GreatFallRim.Every); k >= 0; k--) bases[k] = Mathf.Min(bases[k], bases[k + 1] + Scrambles * GreatFallRim.Every);
        for (int round = 0; round < 16; round++)
            for (int k = 1; k + 1 < slopes.Length; k++) slopes[k] = slopes[k] * 0.5f + (slopes[k - 1] + slopes[k + 1]) * 0.25f;
        for (int round = 0; round < 3; round++)
            for (int k = 1; k + 1 < tops.Length; k++) tops[k] = tops[k] * 0.5f + (tops[k - 1] + tops[k + 1]) * 0.25f;
    }

    public Vector2 In(Vector2 p)
    {
        var d = p - fall.at;
        return new Vector2(Vector2.Dot(d, left), Vector2.Dot(d, fall.way));
    }

    public Vector2 Out(Vector2 local) => fall.at + left * local.x + fall.way * local.y;

    float TopOf(Vector2 local)
    {
        float aside = Mathf.Max(Mathf.Abs(local.x) - fall.half, 0f), beside = fall.top + 0.12f + 0.16f * Mathf.Min(aside, 6f);
        return Mathf.Lerp(beside, Mathf.Max(natural(Out(local)), fall.foot + 3f), RiverNoise.Ease(2f, 9f, aside));
    }

    float Notched(float along, Vector2 local)
    {
        float aside = RiverNoise.Ease(fall.half + 2.5f, fall.half + 6f, Mathf.Abs(local.x)), broad = RiverNoise.Along(seed + 141, along / 5.3f), fine = RiverNoise.Along(seed + 142, along / 1.9f);
        return aside * (1.7f * RiverNoise.Ease(0.05f, 0.75f, broad) + 0.5f * RiverNoise.Ease(0.1f, 0.6f, fine));
    }

    static float On(float[] of, float along)
    {
        float f = Mathf.Clamp(along / GreatFallRim.Every, 0f, of.Length - 1.001f);
        int k = (int)f;
        return Mathf.Lerp(of[k], of[k + 1], f - k);
    }

    public float Top(float along) => On(tops, along);

    public float Base(float along) => On(bases, along);

    public Vector2 Turned(Vector2 local) => left * local.x + fall.way * local.y;

    public float FloorTo(float along) => Mathf.Max(Foot(along) + Nook(along) + LedgeWide + Mathf.Lerp(Mathf.Lerp(4.2f, 2.6f, Flanked(rim.Point(along))), 6.6f, RiverNoise.Ease(3f, 8f, Climbed(along))), 3.2f);

    public float Trodden(float along) => RiverNoise.Ease(joins + 8f, joins + 3f, along);

    public float Falls(float along) => Mathf.Lerp(Mathf.Max(0.16f, Mathf.Min(Climbed(along) * 0.4f, Mathf.Max(Talus, Climbed(along) / 5.2f))), 0.72f, rim.Wet(along)) + On(slopes, along);

    public float DrawnFrom(float along) => -rim.Under(along) - StepBehind - 2f;

    float GorgeFloor(in RiverSpot by)
    {
        float off = Mathf.Max(Mathf.Abs(by.aside) - by.step.half - 0.8f, 0f);
        return by.step.level + 0.45f + 0.1f * off;
    }

    bool Backed(float along, float beyond) => rim.Inside(along) || beyond < -BackedFrom;

    float Sheer(bool talus) => talus ? sheerRight : sheerLeft;

    float Opens(float gone, bool talus) => RiverNoise.Ease(Sheer(talus), Sheer(talus) + (talus ? 20f : 18f), gone);

    float WideAt(float gone, bool talus) => Mathf.Lerp(talus ? 6.2f : WallsOff - 0.9f, (talus ? 11f : 15f) + 3f * RiverNoise.Along(3310 + (talus ? 1 : 0), gone / 17f), Opens(gone, talus));

    float Walls(in RiverSpot by, float gone, Vector2 p)
    {
        bool talus = by.aside < 0f;
        float sheer = talus ? 0f : 1f - Opens(gone, false), juts = 2.1f * RiverNoise.Along(seed + 9 + (talus ? 1 : 0), gone / 7.5f) + 0.9f * RiverNoise.Along(seed + 11 + (talus ? 1 : 0), gone / 2.6f);
        float off = Mathf.Abs(by.aside) - WideAt(gone, talus) - sheer * juts * RiverNoise.Ease(Sheer(talus) + 1f, Sheer(talus) + 9f, gone), rough = 0.9f * RiverNoise.At(seed + 6, p.x / 4.7f, p.y / 4.7f);
        float wall = Mathf.Max(off, 0f) * Mathf.Lerp(talus ? Scree : 4.5f, talus ? Talus : Ravine, Opens(gone, talus)) + rough * Mathf.Clamp01(off * 0.3f) + Mathf.Max(off - SteepensFrom, 0f) * (talus ? Steepens * hillRises : 0f);
        return GorgeFloor(by) + wall;
    }

    public bool Reaches(Vector2 p) => p.x > low.x && p.y > low.y && p.x < high.x && p.y < high.y;

    public float Carved(Vector2 p) => Carved(p, natural(p));

    public float Carved(Vector2 p, float was)
    {
        if (!Reaches(p)) return was;
        var local = In(p);
        bool near = rim.Near(local, out float along, out float beyond);
        if (near && beyond < 0f && Backed(along, beyond) && beyond > -Mathf.Max(rim.Under(along) + 7f, 9f)) return Mathf.Lerp(was, Top(along) + Mathf.Max(-beyond - 3f, 0f) * 0.12f, RiverNoise.Ease(rim.Under(along) + 7f, rim.Under(along) + 1f, -beyond));
        if (near && beyond >= 0f && rim.Inside(along))
        {
            float floor = Floor(along, beyond, p), flat = Mathf.Lerp(floor, Mathf.Max(floor, Base(along) + 0.55f), RiverNoise.Ease(FloorTo(along) - 1.5f, FloorTo(along) + 1.5f, beyond));
            return Mathf.Min(was, Mathf.Lerp(flat, floor, Flanked(rim.Point(along))));
        }
        if (local.y < 0f || !Beside(p, out var by)) return was;
        float gone = by.along - fall.lip * RiverCourse.Every;
        if (gone < Sheer(local.x < 0f) - 8f) return was;
        return RiverNoise.Least(was, Walls(by, gone, p), 1.2f);
    }

    public float Bare(Vector2 p, float ground)
    {
        if (!Reaches(p) || ground < fall.foot - 14f) return 0f;
        float was = natural(p);
        if (was - ground < 0.6f || In(p).y < 0f || !Beside(p, out var by)) return 0f;
        float over = ground - GorgeFloor(by), steep = by.aside < 0f ? 0f : 1f - Opens(by.along - fall.lip * RiverCourse.Every, false);
        return steep * RiverNoise.Ease(0.5f, 1.6f, over);
    }

    bool Beside(Vector2 p, out RiverSpot by)
    {
        by = default;
        float best = float.MaxValue;
        int found = -1;
        for (int k = fall.lip + 8; k <= ends; k += 3)
        {
            float d = (course.steps[k].at - p).sqrMagnitude;
            if (d < best) (best, found) = (d, k);
        }
        if (found < 0 || best > 55f * 55f) return false;
        float along = found * RiverCourse.Every;
        best = float.MaxValue;
        for (int k = Mathf.Max(found - 3, 0); k < Mathf.Min(found + 3, course.steps.Length - 1); k++)
        {
            Vector2 a = course.steps[k].at, ab = course.steps[k + 1].at - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)), d = (a + ab * t - p).sqrMagnitude;
            if (d < best) (best, along) = (d, (k + t) * RiverCourse.Every);
        }
        var s = course.At(along);
        var off = p - s.at;
        float away = Mathf.Sqrt(best), aside = s.way.x * off.y - s.way.y * off.x < 0f ? -away : away, weighs = 0f, level = 0f, gone = 0f;
        for (int k = fall.lip + 8; k <= ends; k += 3)
        {
            float d = (course.steps[k].at - p).sqrMagnitude;
            if (d >= (away + Blends) * (away + Blends)) continue;
            float share = 1f - (Mathf.Sqrt(d) - away) / Blends;
            weighs += share * share;
            level += share * share * course.steps[k].level;
            gone += share * share * k * RiverCourse.Every;
        }
        if (weighs > 0f) (s.level, along) = (level / weighs, gone / weighs);
        float fades = RiverNoise.Ease(ends - 30f, ends, along / RiverCourse.Every);
        by = new RiverSpot { along = along, aside = aside, step = s };
        by.aside *= 1f - (by.aside < 0f ? 0f : 0.35f) * fades;
        return true;
    }

    public RiverHere Round(Vector2 p, RiverHere here)
    {
        if (Above(p, ref here)) return OffTheSea(here);
        here.ground = Flanks(p, here);
        here.face = Mathf.Max(here.face, Bare(p, here.ground));
        return OffTheSea(here);
    }

    RiverHere OffTheSea(RiverHere here)
    {
        if (here.level == fall.foot) here.ground = Mathf.Max(here.ground, Mathf.Min(fall.foot - 1.2f, OverTheSea));
        return here;
    }

    float Flanks(Vector2 p, in RiverHere here)
    {
        if (!Reaches(p) || here.level > here.ground - 0.3f) return here.ground;
        var local = In(p);
        float share = RiverNoise.Ease(FlankFrom, FlankWhole, local.y) * RiverNoise.Ease(3f, 9f, here.beyond);
        if (share <= 0f) return here.ground;
        float carved = Carved(p);
        return Mathf.Lerp(here.ground, Flanked(local) > 0f ? carved : Mathf.Min(carved, here.ground), share);
    }

    bool Above(Vector2 p, ref RiverHere here)
    {
        if (!Reaches(p)) return false;
        var local = In(p);
        if (!rim.Near(local, out float along, out float beyond) || !Backed(along, beyond)) return false;
        if (beyond < 0f && (local.y > 4.2f || Mathf.Abs(local.x) > 19f))
        {
            if (beyond < -rim.Under(along) - 7f)
            {
                if (natural(p) - here.ground < 0.3f) return false;
                (here.ground, here.level, here.gravel, here.face, here.bare) = (natural(p), -1000f, 0f, 0f, 0f);
                return true;
            }
            (here.ground, here.level, here.near, here.face) = (Carved(p), -1000f, true, RiverNoise.Ease(-4.5f, -2.5f, beyond));
            (here.bare, here.gravel, here.still, here.beyond) = (Mathf.Max(here.face, 0.2f), 0f, 0f, 20f);
            return true;
        }
        if (local.y > 4.2f)
        {
            if (Climbed(along) < 0.05f || here.Deep > -0.4f && here.level > -100f || beyond > FloorTo(along) + 14f) return false;
            float scree = Mathf.Min(Floor(along, beyond, p), LedgeRuns(along) + StepHigh - ButtsOut * Mathf.Max(beyond - LedgeEnds(along), 0f) - 3f * Mathf.Max(GreatFallRim.Ends + 2f - along, 0f));
            scree = Mathf.Lerp(here.ground, scree, RiverNoise.Ease(0.05f, 0.9f, Climbed(along)) * RiverNoise.Ease(FloorTo(along) + 14f, FloorTo(along) + 6f, beyond));
            if (scree <= here.ground) return false;
            (here.ground, here.level, here.near, here.gravel, here.bare, here.face, here.beyond) = (scree, -1000f, true, 0f, 0f, 0f, 20f);
            return true;
        }
        if (beyond < 0f)
        {
            float keeps = RiverNoise.Ease(-12f, -8.5f, local.y), aside = Mathf.Abs(local.x) - fall.half;
            if (keeps <= 0f) return false;
            float across = Mathf.Clamp01(1f + aside / fall.half), bed = fall.top - 0.32f * (1f - across * across * across * across) + 0.07f * RiverNoise.At(seed + 7, p.x / 1.3f, p.y / 0.9f);
            float dry = Mathf.Max(Carved(p), fall.top + 0.1f), ground = aside < 0f ? bed : Mathf.Min(dry, fall.top + 0.04f + 0.3f * aside);
            here.ground = Mathf.Lerp(here.ground, ground, keeps);
            here.level = aside < 2.5f ? fall.top : -1000f;
            (here.near, here.bare, here.gravel, here.coarse, here.still, here.beyond) = (true, Mathf.Max(here.bare, RiverNoise.Ease(5f, 2f, aside)), 0.4f * here.gravel, 0.5f, 0f, aside);
            (here.way, here.quick) = (fall.way, Mathf.Max(here.quick, 0.35f + 0.3f * RiverNoise.Ease(-7f, -1f, beyond)));
            here.face = Mathf.Max(here.face, RiverNoise.Ease(6f, 2f, aside));
            return true;
        }
        here.ground = Mathf.Min(Carved(p), here.ground);
        here.level = here.ground < fall.foot + 0.3f || Laps(p, out _, out _) ? fall.foot : -1000f;
        (here.near, here.bare, here.face, here.still, here.quick) = (true, 1f, 1f, 1f, 0f);
        return true;
    }

    public bool CloseBy(Vector2 p)
    {
        if (!Reaches(p)) return false;
        var local = In(p);
        if ((local - new Vector2(0f, 9f)).sqrMagnitude < CloseTo * CloseTo) return true;
        if (rim.Near(local, out float along, out float beyond) && rim.Inside(along) && beyond > -rim.Under(along) - SkinBack && beyond < FloorTo(along) + 1f) return true;
        return OffTheWay(p) < RockOffTheWay || local.y > 0f && Beside(p, out var by) && Mathf.Abs(by.aside) < by.step.half + ChannelBeside;
    }

    public bool UnderTheBed(Vector2 p, out float along, out float beyond)
    {
        (along, beyond) = (0f, 0f);
        if (!Reaches(p)) return false;
        var local = In(p);
        return rim.Near(local, out along, out beyond) && rim.Inside(along) && beyond > -rim.Under(along) - StepBehind && beyond < FloorTo(along) + 0.5f;
    }

    public bool Sheltered(Vector3 at) => UnderTheBed(new Vector2(at.x, at.z), out float along, out float beyond) && beyond < 0f && at.y < Top(along) - Hard + 0.5f;

    public float Cut(Vector2 p, float ground) => UnderTheBed(p, out float along, out float beyond) ? Mathf.Min(ground, Floor(along, Mathf.Max(beyond, Foot(along))) - Sunk) : ground;

    public bool Stands(Vector2 p, float over, out float ground)
    {
        ground = 0f;
        if (!UnderTheBed(p, out float along, out float beyond) || beyond < Foot(along) - 0.15f && over < Top(along) - Hard + 0.5f) return false;
        if (beyond < 0f && over > Top(along) - Hard + 0.5f) return false;
        ground = Floor(along, beyond);
        return true;
    }

    public RiverStill Pool() => new() { name = "under the great fall", kind = RiverStill.Kind.UnderAFall, lip = fall.at, falls = fall.way, brim = 0f, at = Out(new Vector2(0.6f, PoolAhead)), half = Vector2.one * PoolRound, level = fall.foot, deep = 3.2f, shelf = 0.5f, ragged = 0.8f, seed = seed + 2 };

    public RiverWall Wall()
    {
        var wall = new RiverWall { great = this, foot = fall.foot, seed = seed, sprayFrom = fall.at + fall.way, top = p => fall.top, under = natural };
        wall.line.Add(fall.at - left);
        wall.line.Add(fall.at + left);
        return wall;
    }

    public IEnumerable<(Vector2 at, float size, int salt)> Blocks()
    {
        var asked = new (float x, float z, float size)[] { (-10.2f, 6.4f, 4.2f), (-12.6f, 10.6f, 2.6f), (-8.6f, 9.8f, 2.1f), (9.6f, 6.2f, 3.0f), (10.6f, 12.4f, 4.4f), (9.2f, 8.2f, 1.9f), (-3.6f, 17.2f, 3.0f), (3.2f, 20.4f, 2.3f), (-9.4f, 19.5f, 3.6f), (11.4f, 21f, 2.8f), (5.4f, 5.2f, 1.7f), (-5.6f, 4.8f, 1.5f), (-8.2f, 26f, 2.4f), (8.8f, 29f, 3.2f), (1.2f, 34f, 1.8f), (-10.2f, 36f, 2.9f) };
        for (int k = 0; k < asked.Length; k++) yield return (Out(new Vector2(asked[k].x, asked[k].z)), asked[k].size, 1500000 + k * 7);
    }

    public void Settles(RiverThings things)
    {
        var stones = things.stones;
        stones.RemoveAll(s => UnderTheBed(new Vector2(s.at.x, s.at.z), out _, out _) || OffTheWay(new Vector2(s.at.x, s.at.z)) < s.size.x * 0.6f + WayHalf);
        foreach (var (at, size, salt) in Blocks())
        {
            things.Put(at, size, salt, broken: true);
            var s = stones[stones.Count - 1];
            (s.great, s.at.y) = (true, things.land.At(at).ground + s.size.y * 0.24f);
            stones[stones.Count - 1] = s;
        }
        for (int k = 0; k < way.Count; k += 2) things.kept.Add(new Vector3(way[k].x, way[k].y, WayClear));
        foreach (var at in new[] { new Vector2(13f, 9f), new Vector2(-13f, 9f), new Vector2(0f, 20f) }) things.kept.Add(new Vector3(Out(at).x, Out(at).y, 9f));
    }

    public IEnumerable<(Vector2 at, float wide, float along, Vector2 way)> Fine()
    {
        yield return (Out(new Vector2(0f, 9f)), 48f, 40f, fall.way);
        for (int k = fall.lip + 50; k < Mathf.Min(ends, fall.lip + 260); k += 24) yield return (course.steps[k].at, 60f, 15f, course.steps[k].way);
    }

    void Goes()
    {
        int first = Mathf.Min(fall.lip + WayFrom, course.steps.Length - 6);
        while (first > fall.lip + 78 && natural(Bank(first, 1f)) < DryLeast) first -= 6;
        for (int k = first; k > fall.lip + 72; k -= 6) way.Add(Bank(k, 1f));
        for (float along = joins; along > outAt - 1.5f; along -= 1f) way.Add(Out(rim.Point(along) + rim.Out(along) * WayAt(along)));
        Vector2 last = way[way.Count - 1], on = (last - way[way.Count - 4]).normalized;
        for (int k = 1; k <= 12; k++) way.Add(last += (on * (1f - k / 5f) - rim.Out(outAt).x * left - rim.Out(outAt).y * fall.way).normalized * 0.9f);
    }

    Vector2 Bank(int k, float side)
    {
        var s = course.steps[k];
        return s.at + new Vector2(-s.way.y, s.way.x) * (side * (s.half + 2.4f + 0.7f * RiverNoise.Along(seed + 8, k / 21f)));
    }

    public float OffTheWay(Vector2 p)
    {
        float least = float.MaxValue;
        for (int k = 1; k < way.Count; k++)
        {
            Vector2 a = way[k - 1], ab = way[k] - a;
            least = Mathf.Min(least, (a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)) - p).sqrMagnitude);
        }
        return Mathf.Sqrt(least);
    }
}
