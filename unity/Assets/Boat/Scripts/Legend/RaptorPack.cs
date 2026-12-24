using System.Collections.Generic;
using UnityEngine;

// The pack of three at any moment (K44, D14), a plain sum of the seed and the clock: it lies up in its lair by day and by night, and at dusk and at dawn goes round by the long-necks' stands and the water's paths, waiting a while at each, and home again. It never comes near a landing. What it does when it finds a sailor is PackRush's.
public enum RaptorDoing
{
    Lying,
    Trotting,
    Waiting,
}

public struct RaptorAt
{
    public Vector2 at, heading;
    public RaptorDoing doing;
    public float lying, gone;
    public Trail trail;
}

public sealed class RaptorPack
{
    public const int Count = 3;
    public const float TurnOver = 1.2f, RiseSeconds = 4f, WaitSeconds = 14f, NoHuntStorm = 0.45f, LairOffAWay = 9f, LairFrom = 45f, LairTo = 120f;

    readonly DinosaurRange range;
    readonly LegendSettings s;
    readonly LongNecks herds;
    readonly System.Func<Vector2, float> onAWay;
    readonly Dictionary<long, DayRounds[]> days = new();
    readonly List<int> lairSpots;
    public readonly Vector2 lair;
    public Vector2? fire;

    public RaptorPack(DinosaurRange range, LongNecks herds, System.Func<Vector2, float> onAWay = null)
    {
        this.onAWay = onAWay;
        this.range = range;
        this.herds = herds;
        s = range.settings;
        lair = Lair();
        lairSpots = range.Spots(range.narrow, lair, Count, 4f, 3.5f, 41);
    }

    public bool Camp(Vector2 at) => !range.OffTheLandings(at, s.campRound) || fire.HasValue && (at - fire.Value).sqrMagnitude < s.campRound * s.campRound;

    float U(int a, int k) => Seeded.Unit(range.Mix(200 + a), range.key, k);

    Vector2 Lair()
    {
        var ground = range.narrow;
        var paths = Paths();
        int best = -1;
        float least = float.MaxValue;
        for (int k = 0; k < 4000; k++)
        {
            int c = (int)(U(k, 0) * ground.Cells);
            if (c >= ground.Cells || !ground.Open(c) || ground.GroundOf(c) == IslandGround.High) continue;
            var p = ground.At(c);
            if (!range.OffTheLandings(p, s.packOffTheLanding * 1.5f)) continue;
            if (onAWay != null && k < 3000 && (onAWay(p) < LairOffAWay || ground.SlopeAt(p, 2f) > 0.25f)) continue;
            float near = float.MaxValue;
            foreach (var q in paths) near = Mathf.Min(near, (q - p).magnitude);
            float off = near < LairFrom ? LairFrom - near : near > LairTo ? near - LairTo : 0f;
            if (off >= least) continue;
            least = off;
            best = c;
            if (off <= 0f) break;
        }
        return best >= 0 ? ground.At(best) : ground.At(ground.NearestOpen(Vector2.zero, ground.half));
    }

    List<Vector2> Paths()
    {
        var paths = new List<Vector2>();
        for (int h = 0; h < herds.Herds; h++) paths.Add(herds.WaterOf(h));
        foreach (int c in range.stands) paths.Add(range.wide.At(c));
        return paths;
    }

    public static (float from, float to) Hours(LegendSettings s, int hunt) => hunt == 0 ? (s.dawnHuntFrom, s.dawnHuntTo) : (s.duskHuntFrom, s.duskHuntTo);

    public bool Hunting(double world, float storm, out long hunt)
    {
        double days = range.DaysAt(world), day = System.Math.Floor(days);
        float hour = (float)((days - day) * 24.0);
        hunt = (long)day * 2;
        for (int k = 0; k < 2; k++)
        {
            var (from, to) = Hours(s, k);
            if (hour < from || hour >= to) continue;
            hunt += k;
            return storm <= NoHuntStorm;
        }
        hunt = -1;
        return false;
    }

    public DayRounds RoundsOf(int member, long day)
    {
        lock (days)
        {
            if (days.TryGetValue(day, out var known)) return known[member];
            if (days.Count > 12) days.Clear();
            var made = new DayRounds[Count];
            for (int m = 0; m < Count; m++) made[m] = new DayRounds(s.packPace, TurnOver);
            for (int hunt = 0; hunt < 2; hunt++) Hunt(made, day, hunt);
            days[day] = made;
            return made[member];
        }
    }

    void Hunt(DayRounds[] made, long day, int hunt)
    {
        var (from, to) = Hours(s, hunt);
        double hour = range.HourSeconds, begins = from * hour, spare = (to - from) * hour - 2.0 * WaitSeconds - Count * s.packApartSeconds - RiseSeconds;
        float most = (float)(spare * s.packPace);
        var paths = Paths();
        var ground = range.narrow;
        for (int k = 0; k < 80; k++)
        {
            int salt = unchecked((int)day * 200 + hunt * 100 + k);
            var a = paths[Mathf.Min(paths.Count - 1, (int)(U(1, salt) * paths.Count))];
            var b = paths[Mathf.Min(paths.Count - 1, (int)(U(2, salt) * paths.Count))];
            float share = k < 20 ? 1f : 1f - (k % 20) / 24f;
            if (k >= 40) b = a;
            a = Vector2.Lerp(lair, a, share);
            b = Vector2.Lerp(lair, b, share);
            if ((a - lair).magnitude + (b - a).magnitude + (lair - b).magnitude > most * 0.95f) continue;
            var atA = range.Spots(ground, a, Count, 5f, 3.5f, 42);
            var atB = k >= 40 ? atA : range.Spots(ground, b, Count, 5f, 3.5f, 43);
            var trails = new Trail[Count, 3];
            bool fits = true;
            for (int m = 0; m < Count && fits; m++)
            {
                trails[m, 0] = Between(lairSpots[m], atA[m]);
                trails[m, 1] = Between(atA[m], atB[m]);
                trails[m, 2] = Between(atB[m], lairSpots[m]);
                float length = 0f;
                for (int l = 0; l < 3; l++)
                {
                    fits &= trails[m, l] != null && KeepsOff(trails[m, l]);
                    length += trails[m, l]?.length ?? 0f;
                }
                fits &= length <= most;
            }
            if (!fits) continue;
            for (int m = 0; m < Count; m++)
            {
                double behind = m * s.packApartSeconds + RiseSeconds, leaves = begins + behind;
                for (int l = 0; l < 3; l++)
                {
                    made[m].Go(trails[m, l], leaves);
                    leaves = made[m].legs[made[m].legs.Count - 1].arrives + WaitSeconds;
                }
            }
            return;
        }
    }

    bool KeepsOff(Trail trail)
    {
        foreach (var p in trail.points)
            if (!range.OffTheLandings(p, s.packOffTheLanding * 0.75f)) return false;
        return true;
    }

    Trail Between(int a, int b)
    {
        if (a < 0 || b < 0) return null;
        var way = range.narrow.Route(range.narrow.At(a), range.narrow.At(b));
        return way == null ? null : new Trail(range.narrow.Eased(way));
    }

    public RaptorAt At(int member, double world)
    {
        double days = range.DaysAt(world);
        long day = (long)System.Math.Floor(days);
        double second = (days - day) * range.pace.DaySeconds;
        var r = RoundsOf(member, day);
        float a = U(3 + member, 0) * Mathf.PI * 2f;
        var facing = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        if (r.legs.Count == 0) return new RaptorAt { at = range.narrow.At(lairSpots[member]), heading = facing, doing = RaptorDoing.Lying, lying = 1f };
        var m = r.At(second, facing);
        var now = new RaptorAt { at = m.at, heading = m.heading, gone = m.gone, trail = m.trail, doing = m.walking ? RaptorDoing.Trotting : RaptorDoing.Waiting };
        if (m.walking || m.stay % 3 != 0) return now;
        now.lying = Mathf.Min(m.since < RiseSeconds ? (float)(m.since / RiseSeconds) : 1f, m.until < RiseSeconds ? (float)(m.until / RiseSeconds) : 1f);
        now.lying = Mathf.SmoothStep(0f, 1f, now.lying);
        if (now.lying > 0f) now.doing = RaptorDoing.Lying;
        return now;
    }
}
