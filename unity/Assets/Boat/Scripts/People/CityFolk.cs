using System.Collections.Generic;
using UnityEngine;

// A great city's people at one moment as whoever draws them needs them (#562): each one asked for (FolkAsked, from the city's own crowd) in their outfit, at an act eased into from the one before, sized to their own height, their feet carried as far as they go, on a seat at the seat's height; and what they look at: whoever stands or sits nearest, first the one who comes close. Whoever stands with somebody turns to them (Turns), and one who works or stands alone a little to a side of their own, so that no crowd is a row. How near each is drawn as which figure (LevelOf), a figure kept until its line is crossed by Slack.
public struct FolkAsked
{
    public int who;
    public Vector3 at;
    public Vector2 heading;
    public float pace, tall;
    public PersonAge age;
    public CityStance stance;
    public string trade, thing;
    public bool bench, poor;
}

public struct FolkNow
{
    public int who, build, look;
    public float size;
    public LiveNow now;
}

public sealed class CityFolk
{
    public const float Eases = 0.5f, BenchHigh = 0.45f, Meets = 5f, Talks = 3.2f, Slack = 0.06f;
    public const float NearTo = 5.5f, MiddleTo = 13f, LessTo = 45f;
    public const int MostNear = 6;

    sealed class Seen
    {
        public PersonAct act, was;
        public double from, wasFrom;
        public float wasTime;
        public int frame;
        public (int build, int look) outfit;
    }

    readonly CityWardrobe wardrobe;
    readonly Dictionary<int, Seen> seen = new();
    readonly List<int> gone = new();
    readonly List<Vector3> stood = new();
    readonly List<int> whose = new();
    int frame;

    public CityFolk(CityWardrobe wardrobe) => this.wardrobe = wardrobe;

    static bool Goes(CityStance s, float pace) => pace > 0.05f && s is CityStance.Walking or CityStance.Carrying;

    public void Now(IReadOnlyList<FolkAsked> all, double world, Vector3 eye, List<FolkNow> into)
    {
        into.Clear();
        frame++;
        stood.Clear();
        whose.Clear();
        foreach (var p in all)
        {
            if (Goes(p.stance, p.pace)) continue;
            stood.Add(p.at);
            whose.Add(p.who);
        }
        foreach (var p in all) into.Add(One(p, world, eye));
        gone.Clear();
        foreach (var (who, s) in seen)
            if (s.frame != frame) gone.Add(who);
        foreach (int who in gone) seen.Remove(who);
    }

    FolkNow One(in FolkAsked p, double world, Vector3 eye)
    {
        bool goes = Goes(p.stance, p.pace), first = !seen.TryGetValue(p.who, out var s);
        if (first) seen[p.who] = s = new Seen { outfit = CityActs.Outfit(wardrobe, p.who, p.age, p.trade, p.poor) };
        s.frame = frame;
        var build = wardrobe.builds[s.outfit.build];
        float size = p.tall / build.frame.height;
        var stance = !goes && p.stance is CityStance.Walking or CityStance.Carrying ? goes ? p.stance : CityStance.Standing : p.stance;
        var act = CityActs.Act(build.name, p.who, p.age, stance, p.bench, p.thing, world);
        float time = goes ? Stepped(p, build.frame, size, act, world) : CityActs.Since(p.who, world);
        if (s.act != act)
        {
            (s.was, s.wasTime, s.from) = (s.act, s.wasTime, first ? world - Eases : world);
            s.act = act;
        }
        float share = s.was == null ? 1f : Mathf.Clamp01((float)(world - s.from) / Eases);
        if (share >= 1f) s.was = null;
        if (s.was == null) s.wasTime = time;
        var way = p.heading.sqrMagnitude > 1e-6f ? p.heading : Vector2.up;
        if (!goes) way = Turned(p, way);
        float turn = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, seat = act.Seated ? BenchHigh / size : PersonActing.SeatHigh;
        return new FolkNow
        {
            who = p.who, build = s.outfit.build, look = s.outfit.look, size = size,
            now = new LiveNow { seen = true, at = p.at, turn = turn, act = act, actTime = time, was = s.was, wasTime = s.wasTime, share = share, seat = seat, wasSeat = seat, walks = goes, pace = p.pace, speaks = act.speaks, looks = goes || act.atWork ? null : Toward(p, way, eye) },
        };
    }

    static float Turns(CityStance s) => s switch
    {
        CityStance.Standing => 80f,
        CityStance.Buying => 35f,
        CityStance.AtWork => 25f,
        CityStance.Playing => 60f,
        _ => 0f,
    };

    Vector2 Turned(in FolkAsked p, Vector2 way)
    {
        float most = Turns(p.stance), from = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, by = (Seeded.Unit(p.who, 5624) - 0.5f) * most;
        if (most == 0f) return way;
        if (p.stance != CityStance.AtWork && Beside(p, null) is { } other) by = Mathf.Clamp(0.75f * Mathf.DeltaAngle(from, Mathf.Atan2(other.x - p.at.x, other.z - p.at.z) * Mathf.Rad2Deg), -most, most);
        float a = (from + by) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(a), Mathf.Cos(a));
    }

    static float Stepped(in FolkAsked p, PersonFrame frame, float size, PersonAct act, double world)
    {
        double turns = world * p.pace / (VillageLife.StrideMetres * frame.share * size) + Seeded.Unit(p.who, 5622);
        return (float)(turns - System.Math.Floor(turns)) * act.seconds;
    }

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
