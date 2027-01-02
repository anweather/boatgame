using System.Collections.Generic;
using UnityEngine;

/// <summary>Where a bird should be and what it is doing (D14).</summary>
public struct BirdAt
{
    public Vector3 at;
    public BirdDoing doing;
    public bool perched, diving;
}

public struct ColonyNow
{
    public Vector2 ground;
    public Vector2? prey;
    public float alarm;
    public ColonyHush? hush;
}

public sealed partial class Colony
{
    public static float Hour => Pace.HourSeconds;

    public static float Day => Hour * 24f;

    public static bool hourStandsStill = true;

    public static System.Func<IslandPlan, int> Crowds;

    public BirdKind kind;
    public IslandPlan island;
    public int seed, count, crowd = 1, loose = 1;
    public Vector3 roost;
    public Colony hunter, quarry;
    readonly List<Colony> bigger = new();

    public static void Of(IslandPlan island, List<Colony> into) => into.AddRange(Kept(KeyOf(island), island).Value);

    static (int, float, float) KeyOf(IslandPlan island) => (island.seed, island.centre.x, island.centre.y);

    static System.Lazy<List<Colony>> Kept((int, float, float) key, IslandPlan island)
    {
        lock (known)
        {
            if (known.TryGetValue(key, out var made)) asked.Remove(key);
            else
            {
                if (known.Count >= MostKnown) LetTheLongestUnaskedGo();
                known[key] = made = new System.Lazy<List<Colony>>(() =>
                {
                    var colonies = new List<Colony>();
                    Make(island, colonies);
                    return colonies;
                });
            }
            asked.Add(key);
            return made;
        }
    }

    public const int MostKnown = 64;
    public const float FarBehind = 15000f, WidestHalf = 3000f;

    static readonly Dictionary<(int, float, float), System.Lazy<List<Colony>>> known = new();
    static readonly List<(int, float, float)> asked = new();
    static HashSet<(int, float, float)> robbable = new();

    public static int KnownNow
    {
        get
        {
            lock (known) return known.Count;
        }
    }

    static void LetFarBehindGo(Vector2 from, float asks)
    {
        float past = Mathf.Max(FarBehind, asks + WidestHalf);
        lock (known)
        {
            int kept = 0;
            for (int k = 0; k < asked.Count; k++)
                if (robbable.Contains(asked[k]) || !(World.Distance(new Vector2(asked[k].Item2, asked[k].Item3), from) > past)) asked[kept++] = asked[k];
            if (kept == asked.Count) return;
            asked.RemoveRange(kept, asked.Count - kept);
            var near = new HashSet<(int, float, float)>(asked);
            foreach (var key in new List<(int, float, float)>(known.Keys))
                if (!near.Contains(key)) known.Remove(key);
        }
    }

    static void LetTheLongestUnaskedGo()
    {
        known.Remove(asked[0]);
        asked.RemoveAt(0);
    }

    public static List<Vector2> RoostsOf(IslandPlan island)
    {
        var colonies = new List<Colony>();
        Of(island, colonies);
        var roosts = new List<Vector2>();
        foreach (var c in colonies)
            if (c.kind.trees) roosts.Add(new Vector2(c.roost.x, c.roost.z));
        return roosts;
    }

    public static string Holding()
    {
        var detail = new int[3];
        int n;
        lock (known)
        {
            n = known.Count;
            foreach (var made in known.Values)
                if (made.IsValueCreated && made.Value.Count > 0) detail[Mathf.Clamp(made.Value[0].island.Detail, 0, 2)]++;
        }
        return $"{n} islands' birds, their plans {detail[0]} stand-ins, {detail[1]} coarse, {detail[2]} whole";
    }

    public static void Forget()
    {
        lock (known)
        {
            known.Clear();
            asked.Clear();
            robbable.Clear();
        }
    }

    public static void Make(IslandPlan island, List<Colony> into)
    {
        foreach (var kind in BirdKind.All)
        {
            bool lives = island.kind switch
            {
                IslandKind.High => kind != BirdKind.Booby,
                IslandKind.Atoll => !kind.hunter,
                IslandKind.Cay => kind == BirdKind.Booby || (kind == BirdKind.Tern && island.palms > 0f),
                IslandKind.Tall => !kind.hunter,
                _ => kind == BirdKind.Booby,
            };
            if (!lives) continue;
            int k = System.Array.IndexOf(BirdKind.All, kind);
            var c = new Colony { kind = kind, island = island, seed = island.seed * 31 + k * 977 + 5 };
            c.count = kind.fewest + Mathf.FloorToInt(Seeded.Unit(c.seed, 0, 0) * (kind.most - kind.fewest + 0.99f));
            if (island.kind == IslandKind.Cay || island.kind == IslandKind.Islet) c.count = Mathf.Max(kind.fewest, c.count * 2 / 3);
            if (island.kind == IslandKind.Tall) c.count *= CliffColony;
            c.crowd = Crowds != null && !kind.pirate && !kind.hunter ? Mathf.Max(1, Crowds(island)) : 1;
            c.count *= c.crowd;
            if (TrueSize.On && c.crowd == 1 && !kind.pirate && !kind.hunter) c.count *= c.loose = BirdStartle.Crowd;
            c.patrolRound = island.centre;
            c.patrolOver = island.Extent.peak * 0.9f;
            if (c.FindRoost()) into.Add(c);
        }
        foreach (var c in into)
            foreach (var other in into)
                if (other.kind.span > c.kind.span) c.bigger.Add(other);
        Colony hunter = null, quarry = null;
        foreach (var c in into)
        {
            if (c.island != island) continue;
            if (c.kind.hunter) hunter = c;
            else if (!c.kind.pirate && quarry == null) quarry = c;
        }
        if (hunter != null && quarry != null)
        {
            hunter.quarry = quarry;
            hunter.PatrolBy(quarry.roost);
            foreach (var c in into)
                if (c.island == island && !c.kind.hunter)
                {
                    c.hunter = hunter;
                    c.RingsOverTheTrees();
                }
        }
    }

    public static void Near(int worldSeed, Vector2 xz, float range, List<Colony> into, List<IslandPlan> islands)
    {
        into.Clear();
        float furthest = 0f;
        foreach (var kind in BirdKind.All) furthest = Mathf.Max(furthest, kind.range);
        LetFarBehindGo(xz, range + furthest);
        IslandPlan.Near(worldSeed, xz, range + furthest, islands);
        foreach (var island in islands)
        {
            int from = into.Count;
            Of(island, into);
            for (int i = into.Count - 1; i >= from; i--)
                if ((new Vector2(into[i].roost.x, into[i].roost.z) - xz).magnitude > range + into[i].kind.range + 300f) into.RemoveAt(i);
        }
    }

    public static Colony Robbed(int worldSeed, Colony pirate, float hour, double clock, System.Func<Vector2, float> storm, List<Colony> scratch, List<IslandPlan> islands)
    {
        Robbable(worldSeed, pirate, scratch, islands);
        return Robbed(scratch, hour, storm);
    }

    public static Colony Robbed(List<Colony> nearestFirst, float hour, System.Func<Vector2, float> storm)
    {
        foreach (var c in nearestFirst)
        {
            if (hour < c.kind.leave + 1.2f || hour > c.kind.home) continue;
            if (storm != null && storm(new Vector2(c.roost.x, c.roost.z)) > 0.45f) continue;
            return c;
        }
        return null;
    }

    public static void Robbable(int worldSeed, Colony pirate, List<Colony> nearestFirst, List<IslandPlan> islands)
    {
        nearestFirst.Clear();
        var home = new Vector2(pirate.roost.x, pirate.roost.z);
        float reach = pirate.Far + pirate.kind.wheel * 1.5f;
        IslandPlan.Near(worldSeed, home, reach, islands);
        foreach (var island in islands) Of(island, nearestFirst);
        for (int k = nearestFirst.Count - 1; k >= 0; k--)
            if (nearestFirst[k] is var c && (c.kind.pirate || c.kind.hunter || Apart(c, home) + c.Far > reach)) nearestFirst.RemoveAt(k);
        for (int i = 1; i < nearestFirst.Count; i++)
        {
            var c = nearestFirst[i];
            int at = i;
            for (; at > 0 && Apart(nearestFirst[at - 1], home) > Apart(c, home); at--) nearestFirst[at] = nearestFirst[at - 1];
            nearestFirst[at] = c;
        }
    }

    static float Apart(Colony c, Vector2 home) => (new Vector2(c.roost.x, c.roost.z) - home).magnitude;

    public static void KeepRobbable(IEnumerable<IslandPlan> islands)
    {
        var kept = new HashSet<(int, float, float)>();
        foreach (var island in islands) kept.Add(KeyOf(island));
        lock (known) robbable = kept;
    }

    bool FindRoost()
    {
        var size = island.Extent;
        float reach = size.radius > 0f ? size.radius * 1.3f * size.stretch : size.reefAt * 1.3f * size.stretch;
        int start = System.Array.IndexOf(BirdKind.All, kind) * 37;
        bool found = false;
        for (int k = 0; k < 500; k++)
        {
            float a = (k + start) * 2.39996f, r = Mathf.Sqrt((k + 0.5f) / 500f) * reach;
            var xz = island.centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            float h = island.Shape(xz, out _, out float rock, out float ashore);
            if (kind.hunter)
            {
                if (ashore > 4f && h > roost.y)
                {
                    roost = new Vector3(xz.x, h, xz.y);
                    found = true;
                }
                continue;
            }
            bool good = island.kind == IslandKind.Tall && !kind.trees ? rock > 0.5f && h > CliffLow && h < CliffHigh
                : kind.trees ? h > 1.6f && h < 14f && ashore > 6f && rock < 0.3f : h > (island.kind == IslandKind.Islet ? 3f : 1.2f);
            if (!good) continue;
            roost = new Vector3(xz.x, h, xz.y);
            return true;
        }
        return found;
    }

    public const int Neighbours = 5;

    public static int NeighbourCount(int count) => Mathf.Clamp(count - 1, 0, Neighbours);

    public static int Neighbour(int bird, int k, int count) => (bird + 1 + k * Mathf.Max(1, (count - 1) / Neighbours)) % count;

    public const float FlightHours = 2.5f, Slack = 1.1f, CliffLow = 15f, CliffHigh = 70f;
    public const int CliffColony = 3;

    public static float Furthest(BirdKind kind) => Mathf.Min(kind.range * 0.92f, kind.speed * FlightHours * Hour / Slack - kind.wheel * 1.5f);

    public float Far => Mathf.Max(Furthest(kind), island.half + 320f);

    public float FlightSeconds => (Far + kind.wheel * 1.5f) / kind.speed * Slack;

    public float StreamHours => Mathf.Max((kind.hunter ? Climb / kind.speed * 2.5f : FlightSeconds) / Hour, 0.15f);

    float Climb => (new Vector2(roost.x, roost.z) - patrolRound).magnitude + kind.wheel * PatrolMost * patrolWide + Mathf.Abs(patrolOver + kind.high - roost.y);

    public Vector2 Ground(double clock)
    {
        double days = clock / Day;
        long day = (long)System.Math.Floor(days);
        float into = (float)(days - day);
        float hour = Hour;
        var on = glide;
        if (on == null || on.day != day || on.hour != hour)
        {
            on = new Glide { day = day, hour = hour };
            GroundOn(day, out on.way, out on.far);
            GroundOn(day + 1, out float next, out on.farNext);
            on.turn = Mathf.DeltaAngle(on.way * Mathf.Rad2Deg, next * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            glide = on;
        }
        float way = on.way + on.turn * into;
        return new Vector2(roost.x, roost.z) + new Vector2(Mathf.Cos(way), Mathf.Sin(way)) * Mathf.Lerp(on.far, on.farNext, into);
    }

    sealed class Glide
    {
        public long day;
        public float hour, way, turn, far, farNext;
    }

    Glide glide;

    void GroundOn(long day, out float way, out float far)
    {
        float nearest = island.half + 220f, furthest = Far, u = Seeded.Unit(seed, (int)day, 2);
        way = Seeded.Unit(seed, (int)day, 1) * Mathf.PI * 2f;
        far = kind.pirate ? Mathf.Lerp(nearest, Mathf.Min(nearest + kind.range * 0.12f, furthest), u) : Mathf.Lerp(Mathf.Min(Mathf.Max(nearest, kind.range * 0.4f), furthest), furthest, u);
    }

    public ColonyNow Now(float hour, double clock, float storm, Vector2? prey = null, ColonyHush? hush = null) =>
        new() { ground = Fishing(clock, prey), prey = prey, alarm = Mathf.Max(hunter != null ? hunter.Alarm(hour, clock, storm) : 0f, Mathf.Max(Frights.Over(new Vector2(roost.x, roost.z), clock), TrueSize.On ? BirdStartle.Of(seed, clock) : 0f)), hush = hush };

    public BirdAt At(int bird, float hour, double clock, float storm, Vector2? prey = null) => At(bird, hour, clock, storm, Now(hour, clock, storm, prey));

    public BirdAt At(int bird, float hour, double clock, float storm, in ColonyNow shared)
    {
        var now = Round(bird, hour, clock, storm, shared.prey, shared.ground);
        if (shared.hush is { } hush && now.doing != BirdDoing.Sheltering && Hushed(bird, hour, clock, storm, shared.prey, now, hush, out var still)) return still;
        if (shared.alarm <= 0f || now.doing == BirdDoing.Sheltering) return now;
        float alarm = shared.alarm;
        alarm *= Mathf.SmoothStep(0f, 1f, (260f - new Vector2(now.at.x - roost.x, now.at.z - roost.z).magnitude) / 220f);
        if (alarm <= 0.01f) return now;
        float wide = Mathf.Lerp(RingLeast, RingMost, Seeded.Unit(seed, bird + 1, 16));
        float turn = (float)(clock * (kind.speed * 1.2f / wide) % (Mathf.PI * 2.0)) * (Seeded.Unit(seed, bird + 1, 19) < 0.5f ? 1f : -1f) + Seeded.Unit(seed, bird + 1, 17) * Mathf.PI * 2f;
        var up = new Vector3(roost.x + Mathf.Cos(turn) * wide, RingFloor(wide) + Mathf.Lerp(RingLow, RingHigh, Seeded.Unit(seed, bird + 1, 18)), roost.z + Mathf.Sin(turn) * wide);
        float height = Mathf.Lerp(now.at.y, up.y, alarm * (2f - alarm));
        now.at = Vector3.Lerp(now.at, up, alarm);
        now.at.y = height;
        now.doing = BirdDoing.Alarmed;
        now.perched = false;
        now.diving = false;
        return now;
    }

    const float RingLeast = 10f, RingMost = 38f, RingLow = 8f, RingHigh = 30f, RingStep = 4f, RingSample = 5f, CrownReach = 8f, OverTheTrees = 2f;

    float[] highestWithin;

    static float Treetops(IslandPlan island) => island.made != null ? ForestTrees.Tallest : island.Grown != null ? GrownForest.TallTallest : PalmGroves.Tallest * 1.2f;

    float RingFloor(float wide)
    {
        if (highestWithin == null) RingsOverTheTrees();
        return Mathf.Max(roost.y, highestWithin[(int)(wide / RingStep)] + Treetops(island) + OverTheTrees - RingLow);
    }

    void RingsOverTheTrees()
    {
        int rings = (int)(RingMost / RingStep) + 1, half = Mathf.CeilToInt((rings * RingStep + CrownReach) / RingSample), across = half * 2 + 1;
        var heights = new float[across * across];
        Vector2 Off(int k) => new Vector2(k % across - half, k / across - half) * RingSample;
        GridRows.Each(heights.Length, k =>
        {
            if (Off(k).magnitude <= rings * RingStep + CrownReach) heights[k] = island.Height(new Vector2(roost.x, roost.z) + Off(k));
        });
        highestWithin = new float[rings];
        for (int ring = 0; ring < rings; ring++)
            for (int k = 0; k < heights.Length; k++)
                if (Off(k).magnitude <= (ring + 1) * RingStep + CrownReach) highestWithin[ring] = Mathf.Max(highestWithin[ring], heights[k]);
    }

    public float Hunt => 75f + 45f * Seeded.Unit(seed, 0, 5);

    public float Alarm(float hour, double clock, float storm)
    {
        if (!kind.hunter || quarry == null || storm > 0.45f) return 0f;
        float most = 0f;
        for (int i = 0; i < count; i++)
        {
            if (!Hunts(i, hour, clock, out float s)) continue;
            most = Mathf.Max(most, Frights.Level(s, 9f));
        }
        return most;
    }

    bool Hunts(int bird, float hour, double clock, out float s)
    {
        float round = Hunt;
        s = (float)((clock + bird * (double)round / count) % round);
        float leave = Leave(bird);
        if (hourStandsStill) return hour > leave + 0.3f && hour < Home(bird) - 0.3f;
        float began = hour - s / Hour;
        return began >= leave + StreamHours && began <= Depart(bird) - 9f / Hour;
    }

    float U(int bird, int k) => Seeded.Unit(seed, bird + 1, k);

    float Leave(int bird) => kind.leave + U(bird, 2) * 0.9f;

    float Home(int bird) => kind.home - U(bird, 3) * 0.7f;

    float Depart(int bird) => Mathf.Max(Home(bird) - StreamHours, Leave(bird) + StreamHours);

    float Cruise(int bird) => Mathf.Lerp(kind.low, kind.high, U(bird, 9));

    float Lane(int bird) => (U(bird, 11) - 0.5f) * Mathf.Min(70f, kind.wheel);

    Vector3[] spots;
    bool[] spotted;
    bool spotsBroken;

    const int PerchesTried = 40, FirstPerch = 20;

    Vector3 Chosen(int bird, int next)
    {
        int k = next == 0 ? 0 : FirstPerch + next * 2;
        return roost + new Vector3((U(bird, k) - 0.5f) * 2f, 0f, (U(bird, k + 1) - 0.5f) * 2f) * ((kind.trees ? 11f : 16f) * Mathf.Sqrt(crowd * loose));
    }

    bool Taken(int bird, Vector3 spot, bool byItsOwnToo)
    {
        foreach (var other in bigger)
            for (int i = 0; i < other.count; i++)
                if (Closer(spot, other.Spot(i), (kind.span + other.kind.span) * 0.5f)) return true;
        if (!byItsOwnToo) return false;
        for (int i = 0; i < count; i++)
            if (i != bird && Closer(spot, i < bird ? Spot(i) : Chosen(i, 0), kind.span)) return true;
        return false;
    }

    static bool Closer(Vector3 a, Vector3 b, float apart) => new Vector2(a.x - b.x, a.z - b.z).sqrMagnitude < apart * apart;

    Vector3 Spot(int bird)
    {
        if (spots == null || spots.Length != count || spotsBroken != island.Broken)
        {
            spotsBroken = island.Broken;
            spotted = new bool[count];
            spots = new Vector3[count];
        }
        if (spotted[bird]) return spots[bird];
        var spot = Chosen(bird, 0);
        bool given = false;
        if (spotsBroken && !kind.trees && Ledge(bird, out var ledge)) spot = ledge;
        else
            for (int next = 1; next <= PerchesTried && Taken(bird, spot, given); next++)
            {
                spot = Chosen(bird, next);
                given = true;
            }
        spot.y = Mathf.Max(island.Standing(new Vector2(spot.x, spot.z)), 0.4f) + 0.12f;
        spots[bird] = spot;
        spotted[bird] = true;
        return spot;
    }

    const int LedgeTries = 24;
    const float LedgeWithin = 34f, LedgeWide = 0.35f, LedgeRises = 0.3f, LedgeLeast = 4f;

    bool Ledge(int bird, out Vector3 at)
    {
        for (int k = 0; k < LedgeTries; k++)
        {
            float a = U(bird, 200 + 2 * k) * Mathf.PI * 2f, r = LedgeWithin * Mathf.Sqrt(U(bird, 201 + 2 * k));
            var xz = new Vector2(roost.x + Mathf.Cos(a) * r, roost.z + Mathf.Sin(a) * r);
            float up = island.Standing(xz);
            at = new Vector3(xz.x, up, xz.y);
            if (up < LedgeLeast || Mathf.Abs(up - island.Height(xz)) < 1f || Taken(bird, at, true)) continue;
            bool flat = true;
            for (int w = 0; w < 4 && flat; w++) flat = Mathf.Abs(island.Standing(xz + new Vector2(w == 0 ? LedgeWide : w == 1 ? -LedgeWide : 0f, w == 2 ? LedgeWide : w == 3 ? -LedgeWide : 0f)) - up) < LedgeRises;
            if (flat) return true;
        }
        at = default;
        return false;
    }

    static BirdAt Sitting(Vector3 spot, BirdDoing doing) => new() { at = spot, doing = doing, perched = true };

    Vector2 Fishing(double clock, Vector2? prey) => kind.pirate && prey.HasValue ? prey.Value : Ground(clock);

    static float Rise(float up, float distance) => Mathf.Max(Mathf.Min(Mathf.Max(60f, 2f * Mathf.Abs(up)), distance), 1f);

    BirdAt Round(int bird, float hour, double clock, float storm, Vector2? prey, Vector2 ground)
    {
        var spot = Spot(bird);
        float leave = Leave(bird), home = Home(bird);
        if (storm > 0.45f) return Sitting(spot, BirdDoing.Sheltering);
        if (hour < leave || hour >= home) return Sitting(spot, BirdDoing.Roosting);
        if (StaysHome(bird)) return AtHome(bird, clock, spot);
        if (hourStandsStill) return Held(bird, hour, clock, prey, ground, spot, leave, home);
        float hours = StreamHours, arrive = leave + hours, depart = Depart(bird);
        if (hour < arrive) return Leaving(bird, clock, ground, spot, (hour - leave) / hours);
        if (hour < depart) return Out(bird, hour, (hour - arrive) * (double)Hour, clock, prey, ground, spot);
        double then = clock - (hour - depart) * (double)Hour;
        var from = Out(bird, depart, (depart - arrive) * (double)Hour, then, prey, kind.hunter ? ground : Fishing(then, prey), spot);
        return Homing(bird, from.at, kind.hunter ? from.at.y : Cruise(bird), spot, Mathf.Clamp01((hour - depart) / Mathf.Max(home - depart, 1e-4f)));
    }

    BirdAt Held(int bird, float hour, double clock, Vector2? prey, Vector2 ground, Vector3 spot, float leave, float home)
    {
        float hours = StreamHours;
        bool morning = hour < leave + hours, evening = hour >= home - hours;
        if (kind.hunter || (!morning && !evening)) return Out(bird, hour, clock + 60.0 + U(bird, 6) * (double)Day, clock, prey, ground, spot);
        float through = morning ? (hour - leave) / hours : (hour - (home - hours)) / hours;
        if (U(bird, 14) < (morning ? 1f - through : through) * 0.85f) return Sitting(spot, BirdDoing.Roosting);
        float there = FlightSeconds, back = there / Slack;
        float s = (float)((clock + U(bird, 15) * (double)(there + back)) % (there + back));
        bool onward = s < there;
        float t = onward ? s / there : 1f - (s - there) / back;
        BirdDoing doing;
        if (morning) doing = onward ? BirdDoing.Outbound : kind.young ? BirdDoing.Carrying : BirdDoing.Homing;
        else
        {
            t = 1f - t;
            doing = onward ? BirdDoing.Homing : BirdDoing.Outbound;
        }
        return new BirdAt { at = Way(bird, spot, ground, t), doing = doing };
    }

    BirdAt Leaving(int bird, double clock, Vector2 ground, Vector3 spot, float p)
    {
        var at = kind.hunter ? Vector3.Lerp(spot, Patrol(bird, clock), p) : Way(bird, spot, ground, p);
        return new BirdAt { at = at, doing = BirdDoing.Outbound };
    }

    BirdAt Homing(int bird, Vector3 from, float cruise, Vector3 spot, float p)
    {
        var start = new Vector3(from.x, 0f, from.z);
        var away = new Vector3(spot.x, 0f, spot.z) - start;
        float distance = away.magnitude;
        if (distance < 3f && Mathf.Abs(from.y - spot.y) < 3f) return Sitting(spot, BirdDoing.Roosting);
        var across = distance > 1f ? new Vector3(-away.z, 0f, away.x) / distance : Vector3.right;
        var at = start + away * p + across * (Lane(bird) * Mathf.Sin(Mathf.PI * p));
        float rise = Rise(cruise - spot.y, distance), gone = p * distance;
        float high = Mathf.Lerp(from.y, cruise, Mathf.Clamp01(gone / rise));
        at.y = Mathf.Lerp(spot.y, high, Mathf.Clamp01((distance - gone) / rise));
        return new BirdAt { at = at, doing = BirdDoing.Homing };
    }

    Vector3 Way(int bird, Vector3 spot, Vector2 ground, float t)
    {
        var from = new Vector3(spot.x, 0f, spot.z);
        var away = new Vector3(ground.x, 0f, ground.y) - from;
        float distance = away.magnitude, height = Cruise(bird);
        var across = distance > 1f ? new Vector3(-away.z, 0f, away.x) / distance : Vector3.right;
        var p = from + away * t + across * (Lane(bird) * Mathf.Sin(Mathf.PI * t));
        p.y = Mathf.Lerp(spot.y, height, Mathf.Clamp01(t * distance / Rise(height - spot.y, distance)));
        return p;
    }

    const float PatrolLeast = 0.7f, PatrolMost = 1.3f, PatrolFromRoost = 100f, PatrolClose = 0.5f;
    const int PatrolBearings = 48, PatrolRings = 3;

    Vector2 patrolRound;
    float patrolOver, patrolWide = 1f;

    void PatrolBy(Vector3 hunted)
    {
        var below = new Vector2(hunted.x, hunted.z);
        if ((island.centre - below).magnitude <= PatrolFromRoost) return;
        patrolRound = below;
        patrolWide = PatrolClose;
        var heights = new float[PatrolBearings * PatrolRings];
        GridRows.Each(heights.Length, k =>
        {
            float bearing = k / PatrolRings * Mathf.PI * 2f / PatrolBearings, round = kind.wheel * patrolWide * Mathf.Lerp(PatrolLeast, PatrolMost, k % PatrolRings / (PatrolRings - 1f));
            heights[k] = island.Height(patrolRound + new Vector2(Mathf.Cos(bearing), Mathf.Sin(bearing)) * round);
        });
        patrolOver = Mathf.Min(patrolOver, Mathf.Max(heights));
    }

    Vector3 Patrol(int bird, double clock)
    {
        float around = kind.wheel * (0.7f + 0.6f * U(bird, 7)) * patrolWide, over = patrolOver + Cruise(bird);
        float circling = (float)(clock * (kind.speed * 0.6f / around) % (Mathf.PI * 2.0)) + U(bird, 8) * Mathf.PI * 2f;
        return new Vector3(patrolRound.x + Mathf.Cos(circling) * around, over, patrolRound.y + Mathf.Sin(circling) * around);
    }

    BirdAt Out(int bird, float hour, double seconds, double clock, Vector2? prey, Vector2 ground, Vector3 spot)
    {
        if (kind.hunter)
        {
            var hunt = new BirdAt { at = Patrol(bird, clock), doing = BirdDoing.Patrolling };
            if (quarry != null && Hunts(bird, hour, clock, out float s) && s < 9f)
            {
                float down = Mathf.Pow(Mathf.Sin(Mathf.PI * s / 9f), 1.5f);
                hunt.at = Vector3.Lerp(hunt.at, quarry.roost + Vector3.up * 7f, down);
                if (down > 0f) hunt.doing = BirdDoing.Stooping;
            }
            return hunt;
        }
        float height = Cruise(bird);
        if (kind.pirate)
        {
            float wide = kind.wheel * (0.6f + 0.8f * U(bird, 7)), radius = wide * Mathf.SmoothStep(0f, 1f, (float)(seconds / 90.0));
            float turn = (float)(clock * (kind.speed * 0.8f / wide) % (Mathf.PI * 2.0)) + U(bird, 8) * Mathf.PI * 2f;
            return new BirdAt
            {
                at = new Vector3(ground.x + Mathf.Cos(turn) * radius, height, ground.y + Mathf.Sin(turn) * radius),
                doing = prey.HasValue ? BirdDoing.Soaring : BirdDoing.Loitering,
            };
        }
        float flight = FlightSeconds;
        float fish = kind.fishHours * Hour * (0.7f + 0.6f * U(bird, 4)), nest = kind.young ? kind.nestHours * Hour * (0.7f + 0.6f * U(bird, 5)) : 0f;
        float round = kind.young ? fish + flight + nest + flight : fish;
        float phase = (float)(seconds % round);
        if (phase < fish)
        {
            float wheel = Mathf.Lerp(12f, kind.wheel, Mathf.Sqrt(U(bird, 7)));
            float settled = Mathf.SmoothStep(0f, 1f, Mathf.Min(phase, fish - phase) / 12f), radius = wheel * settled + 0.5f;
            float turn = (float)(clock * (kind.speed * 0.7f / wheel) % (Mathf.PI * 2.0)) * (U(bird, 12) < 0.5f ? 1f : -1f) + U(bird, 8) * Mathf.PI * 2f;
            var now = new BirdAt { at = new Vector3(ground.x + Mathf.Cos(turn) * radius, height, ground.y + Mathf.Sin(turn) * radius), doing = BirdDoing.Fishing };
            if (kind.dive > 0f)
            {
                float every = kind.dive * (0.7f + 0.6f * U(bird, 10)), since = (float)((clock + U(bird, 13) * (double)every) % every);
                float plunge = (1f - Mathf.Clamp01(Mathf.Abs(since - (every - 1.3f)) / 1.3f)) * settled;
                if (plunge > 0f)
                {
                    now.at.y = Mathf.Lerp(height, 0.2f, plunge * plunge * (3f - 2f * plunge));
                    now.diving = true;
                }
            }
            return now;
        }
        if (phase < fish + flight) return new BirdAt { at = Way(bird, spot, ground, 1f - (phase - fish) / flight), doing = BirdDoing.Carrying };
        if (phase < fish + flight + nest) return Sitting(spot, BirdDoing.AtNest);
        return new BirdAt { at = Way(bird, spot, ground, (phase - fish - flight - nest) / flight), doing = BirdDoing.Outbound };
    }
}
