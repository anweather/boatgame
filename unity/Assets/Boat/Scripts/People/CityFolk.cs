using System.Collections.Generic;
using UnityEngine;

// A great city's people at one moment as whoever draws them needs them (#562): each one asked for (FolkAsked, from the city's own crowd) in their outfit, at an act eased into from the one before, sized to their own height, their feet carried as far as they go, on a seat at the seat's height; and what they look at: whoever stands or sits nearest, first the one who comes close. Whoever stands with somebody turns to them (Turns), and one who works or stands alone a little to a side of their own; at work and at a stall each keeps their own distance (StepsBack), so that no crowd is a row, and two in wide hats and capes give each other room (Room); whoever works at something stands to it (WorkStands). What weather it is, they wear (FolkWeather). Whoever is told what to do and where (act, keeps, seat) does that. How near each is drawn as which figure (LevelOf), a figure kept until its line is crossed by Slack.
public struct FolkAsked
{
    public int who;
    public Vector3 at;
    public Vector2 heading;
    public float pace, tall;
    public PersonAge age;
    public CityStance stance;
    public string trade, thing;
    public bool bench, poor, cramped, keeps, roofed, under, dashes;
    public PersonAct act;
    public Color32? wears;
    public string outfit;
    public float? seat, gone;
    public Quaternion? tipped;
    public FolkCut? cut;
}

public struct FolkNow
{
    public int who, build, look;
    public float size;
    public bool hat, cloaked, hooded;
    public float wet, donned;
    public WorkStand stand;
    public LiveNow now;

    public readonly FolkLevel Drawn(FolkLevel level, CityWardrobe.Build b) => level == FolkLevel.Less && cloaked && donned >= 0.5f && !(b.loaded && hat) ? FolkLevel.Cloaked : level;

    public readonly bool Top(FolkLevel level, CityWardrobe.Build b) => level == FolkLevel.Cloaked && !b.broad ? hooded : hat;
}

public sealed class CityFolk
{
    public const float Eases = 0.5f, BenchHigh = 0.45f, Meets = 5f, Talks = 3.2f, Slack = 0.06f, StepsBack = 0.45f, BackPace = 0.6f, Room = 0.85f, MostRoom = 0.25f;
    public const float NearTo = 5.5f, MiddleTo = 13f, LessTo = 45f;
    public const int MostNear = 6;

    sealed class Seen
    {
        public PersonAct act, was;
        public double from, wasFrom;
        public float wasTime;
        public int frame;
        public Vector2 aside;
        public double at;
        public FolkCut outfit;
        public bool wears, turning;
        public float turned, wet;
        public double steps;
    }

    readonly CityWardrobe wardrobe;
    readonly Dictionary<int, Seen> seen = new();
    readonly List<int> gone = new();
    readonly List<Vector3> stood = new();
    readonly List<int> whose = new();
    int frame;
    public FolkWeather weather;
    public System.Func<int, bool> cloakReady = _ => true;

    public const float SoaksIn = 28f, DriesIn = 150f, HoodUpAt = 0.8f, WaitersTurn = 0.38f;

    public CityFolk(CityWardrobe wardrobe) => this.wardrobe = wardrobe;

    static bool Goes(in FolkAsked p) => p.pace > 0.05f && p.stance is CityStance.Walking or CityStance.Carrying;

    public void Now(IReadOnlyList<FolkAsked> all, double world, Vector3 eye, List<FolkNow> into)
    {
        into.Clear();
        frame++;
        stood.Clear();
        whose.Clear();
        for (int k = 0; k < all.Count; k++)
        {
            var p = all[k];
            if (Goes(p)) continue;
            stood.Add(p.at);
            whose.Add(p.who);
        }
        for (int k = 0; k < all.Count; k++) into.Add(One(all[k], world, eye));
        gone.Clear();
        foreach (var (who, s) in seen)
            if (s.frame != frame) gone.Add(who);
        foreach (int who in gone) seen.Remove(who);
    }

    FolkNow One(in FolkAsked p, double world, Vector3 eye)
    {
        bool goes = Goes(p), first = !seen.TryGetValue(p.who, out var s) || world < s.at;
        if (first) seen[p.who] = s = new Seen { outfit = p.cut ?? FolkCut.Of(wardrobe, p) };
        s.frame = frame;
        if (p.cut is { } cut) s.outfit = cut;
        var build = wardrobe.builds[s.outfit.build];
        float size = p.tall / build.frame.height;
        var stance = !goes && p.stance is CityStance.Walking or CityStance.Carrying ? goes ? p.stance : CityStance.Standing : p.stance;
        var act = p.act ?? (p.under ? CityActs.Waiting(p.who, p.age, world) : p.dashes ? CityActs.Dashing(p.who, p.age, s.wears) : null) ?? CityActs.Act(build.name, p.who, p.age, stance, p.bench, p.thing, world, weather, p.cramped);
        if (s.wears && act.hands == HandJob.Over) act = PersonActs.Of("walking");
        var stand = p.keeps ? WorkStand.None : WorkStands.Of(act);
        bool stays = goes || p.keeps || p.under || stand != WorkStand.None;
        var aside = stays ? Vector2.zero : Aside(p);
        s.aside = first ? aside : s.aside + Vector2.ClampMagnitude(aside - s.aside, Mathf.Clamp((float)(world - s.at), 0f, 0.1f) * BackPace);
        double strides = goes ? Strides(p, build.frame, size, act, world) : 0.0;
        float passed = first ? 0f : Mathf.Clamp((float)(world - s.at), 0f, 0.5f), time = goes ? (float)(strides - System.Math.Floor(strides)) * act.seconds : CityActs.Since(p.who, world);
        bool roofed = p.roofed || p.stance == CityStance.Keeping;
        Clad(p, s, first, roofed, passed, strides, ref act, ref time, ref stand);
        s.at = world;
        if (s.act != act)
        {
            (s.was, s.wasTime, s.from) = (s.act, s.wasTime, first ? world - Eases : world);
            s.act = act;
        }
        float share = s.was == null ? 1f : Mathf.Clamp01((float)(world - s.from) / Eases);
        if (share >= 1f) s.was = null;
        if (s.was == null) s.wasTime = time;
        var way = p.heading.sqrMagnitude > 1e-6f ? p.heading : Vector2.up;
        var feet = p.at + new Vector3(s.aside.x, 0f, s.aside.y);
        if (!stays) way = Turned(p, way);
        else if (p.under) way = Waiting(p, way);
        float turn = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, seat = act.Seated ? (p.seat ?? BenchHigh) / size : PersonActing.SeatHigh;
        bool donning = act.hands == HandJob.Dons, cloaked = s.wears || donning;
        float on = donning ? Mathf.Clamp01(s.wears ? 1f - s.turned : s.turned) : 1f;
        bool hooded = cloaked && on >= HoodUpAt && !roofed && (s.wears && !donning ? weather.HoodKept(p.who) : weather.Hooded(p.who)) && !build.broad && !(build.loaded && CityActs.HasHat(build, act));
        return new FolkNow
        {
            who = p.who, build = s.outfit.build, look = s.outfit.look, size = size, stand = stand,
            cloaked = cloaked, hooded = hooded, donned = on, wet = s.wet, hat = !hooded && act.posture != Posture.Lying && !(s.outfit.bare && !build.loaded) && CityActs.HasHat(build, act),
            now = new LiveNow { seen = true, at = feet + (p.tipped is { } leant ? leant * Vector3.up : Vector3.up) * (build.sole * size), turn = turn, tipped = p.tipped ?? default, act = act, actTime = time, was = s.was, wasTime = s.wasTime, share = share, seat = seat, wasSeat = seat, walks = goes, pace = p.pace, speaks = act.speaks, looks = goes || act.atWork || act.hands is HandJob.SkyUp or HandJob.PalmOut or HandJob.Dons ? null : Toward(p, way, eye) },
        };
    }

    void Clad(in FolkAsked p, Seen s, bool first, bool roofed, float passed, double strides, ref PersonAct act, ref float time, ref WorkStand stand)
    {
        bool goes = Goes(p), may = CloakBake.Wears(act) && act.hands != HandJob.Over, dry = roofed || p.under;
        bool puts = !dry && !wardrobe.builds[s.outfit.build].caped && weather.Cloaked(p.who) && (p.keeps || !weather.GoesUnder(p.who)), wants = may && (s.wears ? weather.Keeps(p.who) : puts && cloakReady(s.outfit.build));
        if (first) (s.wears, s.wet) = (wants, weather.rain > 0f ? 0.85f : 0f);
        else if (wants != s.wears && !s.turning && act.hands != HandJob.Over && !(goes && s.wears)) (s.turning, s.turned, s.steps) = (true, 0f, System.Math.Ceiling(strides));
        s.wet = dry || weather.rain <= 0f ? Mathf.Max(0f, s.wet - passed / DriesIn) : Mathf.Min(1f, s.wet + passed / SoaksIn * Mathf.Lerp(0.6f, 1.6f, weather.rain));
        if (s.turning && goes && s.wears) s.turning = false;
        if (!s.turning || goes && strides < s.steps) return;
        var dons = ActsInRain.Dons(act, goes);
        s.turned = goes ? Mathf.Max(s.turned, (float)(strides - s.steps) / ActsInRain.Strides) : s.turned + passed / dons.seconds;
        if (s.turned >= 1f) (s.turning, s.wears) = (false, !s.wears);
        else (act, time, stand) = (dons, (goes || !s.wears ? s.turned : 1f - s.turned) * dons.seconds, WorkStand.None);
    }

    Vector2 Waiting(in FolkAsked p, Vector2 way)
    {
        if (Beside(p, null) is not { } company) return way;
        float from = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, to = Mathf.Atan2(company.x - p.at.x, company.z - p.at.z) * Mathf.Rad2Deg, a = (from + Mathf.Clamp(Mathf.DeltaAngle(from, to), -90f, 90f) * WaitersTurn) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(a), Mathf.Cos(a));
    }

    Vector2 Aside(in FolkAsked p)
    {
        if (p.stance is CityStance.Sitting or CityStance.Keeping or CityStance.Crafting) return Vector2.zero;
        var from = Vector2.zero;
        for (int i = 0; i < stood.Count; i++)
        {
            var off = new Vector2(p.at.x - stood[i].x, p.at.z - stood[i].z);
            if (whose[i] != p.who && off.sqrMagnitude < Room * Room && off.sqrMagnitude > 1e-4f) from += off.normalized * ((Room - off.magnitude) * 0.5f);
        }
        from = Vector2.ClampMagnitude(from, MostRoom);
        return p.stance is CityStance.AtWork or CityStance.Buying ? from - p.heading.normalized * (StepsBack * Seeded.Unit(p.who, 5625)) : from;
    }

    static float Turns(CityStance s) => s switch
    {
        CityStance.Standing => 80f,
        CityStance.Buying => 35f,
        CityStance.AtWork => 60f,
        CityStance.Playing => 60f,
        _ => 0f,
    };

    Vector2 Turned(in FolkAsked p, Vector2 way)
    {
        float most = Turns(p.stance), from = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, by = (Seeded.Unit(p.who, 5624) - 0.5f) * most;
        if (most == 0f) return way;
        if ((p.stance != CityStance.AtWork || Seeded.Unit(p.who, 5626) < 0.5f) && Beside(p, null) is { } other) by = Mathf.Clamp(0.75f * Mathf.DeltaAngle(from, Mathf.Atan2(other.x - p.at.x, other.z - p.at.z) * Mathf.Rad2Deg), -most, most);
        float a = (from + by) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(a), Mathf.Cos(a));
    }

    static double Strides(in FolkAsked p, PersonFrame frame, float size, PersonAct act, double world) => (p.gone ?? world * p.pace) / ((act.move == "Chase" ? VillageLife.RunMetres : VillageLife.StrideMetres) * frame.share * size) + Seeded.Unit(p.who, 5622);

    static bool Before(Vector3 from, Vector2 way, Vector3 at) => Vector2.Dot(new Vector2(at.x - from.x, at.z - from.z).normalized, way.normalized) > 0.1f;

    Vector3? Toward(in FolkAsked p, Vector2 way, Vector3 eye) => (eye - p.at).magnitude < Meets && Before(p.at, way, eye) && Seeded.Unit(p.who, 5623) < 0.7f ? eye : Beside(p, way);

    Vector3? Beside(in FolkAsked p, Vector2? way)
    {
        float least = Talks * Talks;
        Vector3? best = null;
        for (int i = 0; i < stood.Count; i++)
        {
            if (whose[i] == p.who) continue;
            float d = (stood[i] - p.at).sqrMagnitude;
            if (d >= least || way is { } w && !Before(p.at, w, stood[i])) continue;
            least = d;
            best = stood[i] + Vector3.up * 1.45f;
        }
        return best;
    }

    public static FolkLevel LevelOf(float metres, int nearer, FolkLevel? was)
    {
        float Line(float at, FolkLevel inside) => at * (was is not { } w ? 1f : w <= inside ? 1f + Slack : 1f - Slack);
        if (metres < Line(NearTo, FolkLevel.Near) && nearer < MostNear) return FolkLevel.Near;
        return metres < Line(MiddleTo, FolkLevel.Middle) ? FolkLevel.Middle : metres < Line(LessTo, FolkLevel.Less) ? FolkLevel.Less : FolkLevel.Far;
    }
}
