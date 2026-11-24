using System.Collections.Generic;
using UnityEngine;

/// <summary>Where a bird should be and what it is doing (D14).</summary>
public struct BirdAt
{
    public Vector3 at;
    public BirdDoing doing;
    /// <summary>Whether it sits (on its roost or its nest) and whether it is in the plunge of a dive.</summary>
    public bool perched, diving;
}

// A colony: the birds of one kind that roost on one island (D14). It answers, for any bird of it, at any
// hour of the day and moment of the shared clock: where should this bird be, and what is it doing?
// The answer is plain arithmetic from the seed (D2): every player sees the same birds doing the same
// things, the same every day at that hour, whenever they arrive. The scene's birds (Birds.cs) fly
// after these places, flocking as they go.
//
// What a bird does comes from what it needs:
//   - rest: by night it is on its roost. Each bird leaves a little after dawn and is home a little
//     before dusk, so they stream out from the land in the morning and back toward it in the evening:
//     the oldest sign of land there is;
//   - safety: a storm over its island keeps it ashore;
//   - food: by day it flies to where the fish are (a place the seed fixes for the day, no further
//     from home than its kind will go), and wheels and dives there until it is full;
//   - young: a kind with young to feed then carries its catch home, stays a while at the nest, and
//     goes out again: all day, a thin line of birds each way between the land and the fishing;
//   - a pirate needs other birds' fish: it soars over the nearest fishing in its reach to rob them,
//     and with none in reach it has no reason to leave home, so it idles there.
public sealed class Colony
{
    public static float Hour => Pace.HourSeconds;

    public static float Day => Hour * 24f;

    /// <summary>Whether the hour of the day is set by hand and stands still while the clock runs (so it is
    /// until the day runs by the clock: the night sky has to come first). It changes only how the morning
    /// and evening streams are kept flowing.</summary>
    public static bool hourStandsStill = true;

    public BirdKind kind;
    public IslandPlan island;
    public int seed, count;
    /// <summary>The middle of its roost (world; y is the ground's height).</summary>
    public Vector3 roost;
    /// <summary>The colony that hunts this one at its roost, if its island has one; and for a hunter, the colony it hunts.</summary>
    public Colony hunter, quarry;

    /// <summary>The colonies of an island: which kinds roost on it goes by what the island is.</summary>
    public static void Of(IslandPlan island, List<Colony> into)
    {
        // Kept once worked out (finding a roost walks the island's ground: asked for every island in
        // reach every two seconds, it was an 85 ms hitch). An island's colonies never change.
        var key = (island.seed, island.centre.x, island.centre.y);
        List<Colony> made;
        lock (known)
        {
            if (!known.TryGetValue(key, out made))
            {
                if (known.Count > 400) known.Clear();
                made = new List<Colony>();
                Make(island, made);
                known[key] = made;
            }
        }
        into.AddRange(made);
    }

    static readonly Dictionary<(int, float, float), List<Colony>> known = new();

    public static string Holding()
    {
        var detail = new int[3];
        int n;
        lock (known)
        {
            n = known.Count;
            foreach (var list in known.Values)
                if (list.Count > 0) detail[Mathf.Clamp(list[0].island.Detail, 0, 2)]++;
        }
        return $"{n} islands' birds, their plans {detail[0]} stand-ins, {detail[1]} coarse, {detail[2]} whole";
    }

    public static void Forget()
    {
        lock (known) known.Clear();
    }

    static void Make(IslandPlan island, List<Colony> into)
    {
        foreach (var kind in BirdKind.All)
        {
            bool lives = island.kind switch
            {
                // (A hawk needs high ground and birds enough to live on: high islands only.)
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
            if (c.FindRoost()) into.Add(c);
        }
        // Who hunts whom on this island: the hunter knows where its quarry roosts, and the quarry knows
        // its hunter (it is the hunter's stoops that send them up off the roost).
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
            foreach (var c in into)
                if (c.island == island && !c.kind.hunter) c.hunter = hunter;
        }
    }

    /// <summary>The colonies whose birds can come within a range of a place.</summary>
    public static void Near(int worldSeed, Vector2 xz, float range, List<Colony> into, List<IslandPlan> islands)
    {
        into.Clear();
        float furthest = 0f;
        foreach (var kind in BirdKind.All) furthest = Mathf.Max(furthest, kind.range);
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
        var home = new Vector2(pirate.roost.x, pirate.roost.z);
        Near(worldSeed, home, pirate.Far, scratch, islands);
        Colony best = null;
        float nearest = float.MaxValue, reach = pirate.Far + pirate.kind.wheel * 1.5f;
        foreach (var c in scratch)
        {
            if (c.kind.pirate || c.kind.hunter) continue;
            if (hour < c.kind.leave + 1.2f || hour > c.kind.home) continue;
            if (storm != null && storm(new Vector2(c.roost.x, c.roost.z)) > 0.45f) continue;
            float apart = (new Vector2(c.roost.x, c.roost.z) - home).magnitude;
            if (apart + c.Far > reach || apart >= nearest) continue;
            nearest = apart;
            best = c;
        }
        return best;
    }

    // A place on the island to roost: among the trees (gentle ground behind a beach) or on open ground
    // or rock. Looked for outward from the middle in a fixed spiral.
    bool FindRoost()
    {
        float reach = island.radius > 0f ? island.radius * 1.3f * island.stretch : island.reefAt * 1.3f * island.stretch;
        int start = System.Array.IndexOf(BirdKind.All, kind) * 37;
        bool found = false;
        for (int k = 0; k < 500; k++)
        {
            float a = (k + start) * 2.39996f, r = Mathf.Sqrt((k + 0.5f) / 500f) * reach;
            var xz = island.centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            float h = island.Shape(xz, out _, out float rock, out float ashore);
            if (kind.hunter)
            {
                // A hunter roosts on the highest ground there is: it sees everything from there.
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

    public const float FlightHours = 2.5f, Slack = 1.1f, CliffLow = 15f, CliffHigh = 70f;
    public const int CliffColony = 3;

    public static float Furthest(BirdKind kind) => Mathf.Min(kind.range * 0.92f, kind.speed * FlightHours * Hour / Slack - kind.wheel * 1.5f);

    public float Far => Mathf.Max(Furthest(kind), island.half + 320f);

    public float FlightSeconds => (Far + kind.wheel * 1.5f) / kind.speed * Slack;

    public float StreamHours => Mathf.Max((kind.hunter ? Climb / kind.speed * 2.5f : FlightSeconds) / Hour, 0.15f);

    float Climb => new Vector2(roost.x - island.centre.x, roost.z - island.centre.y).magnitude + kind.wheel * 1.3f + Mathf.Abs(island.peak * 0.9f + kind.high - roost.y);

    public Vector2 Ground(double clock)
    {
        double days = clock / Day;
        long day = (long)System.Math.Floor(days);
        float into = (float)(days - day);
        GroundOn(day, out float way0, out float far0);
        GroundOn(day + 1, out float way1, out float far1);
        float way = way0 + Mathf.DeltaAngle(way0 * Mathf.Rad2Deg, way1 * Mathf.Rad2Deg) * Mathf.Deg2Rad * into;
        return new Vector2(roost.x, roost.z) + new Vector2(Mathf.Cos(way), Mathf.Sin(way)) * Mathf.Lerp(far0, far1, into);
    }

    void GroundOn(long day, out float way, out float far)
    {
        float nearest = island.half + 220f, furthest = Far, u = Seeded.Unit(seed, (int)day, 2);
        way = Seeded.Unit(seed, (int)day, 1) * Mathf.PI * 2f;
        far = kind.pirate ? Mathf.Lerp(nearest, Mathf.Min(nearest + kind.range * 0.12f, furthest), u) : Mathf.Lerp(Mathf.Min(Mathf.Max(nearest, kind.range * 0.4f), furthest), furthest, u);
    }

    public BirdAt At(int bird, float hour, double clock, float storm, Vector2? prey = null)
    {
        var now = Round(bird, hour, clock, storm, prey);
        if (hunter == null || now.doing == BirdDoing.Sheltering) return now;
        float alarm = hunter.Alarm(hour, clock, storm);
        alarm *= Mathf.SmoothStep(0f, 1f, (260f - new Vector2(now.at.x - roost.x, now.at.z - roost.z).magnitude) / 220f);
        if (alarm <= 0.01f) return now;
        float wide = Mathf.Lerp(10f, 38f, Seeded.Unit(seed, bird + 1, 16));
        float turn = (float)(clock * (kind.speed * 1.2f / wide) % (Mathf.PI * 2.0)) * (Seeded.Unit(seed, bird + 1, 19) < 0.5f ? 1f : -1f) + Seeded.Unit(seed, bird + 1, 17) * Mathf.PI * 2f;
        var up = new Vector3(roost.x + Mathf.Cos(turn) * wide, roost.y + Mathf.Lerp(8f, 30f, Seeded.Unit(seed, bird + 1, 18)), roost.z + Mathf.Sin(turn) * wide);
        now.at = Vector3.Lerp(now.at, up, alarm);
        now.doing = BirdDoing.Alarmed;
        now.perched = false;
        now.diving = false;
        return now;
    }

    public float Hunt => 75f + 45f * Seeded.Unit(seed, 0, 5);

    public float Alarm(float hour, double clock, float storm)
    {
        if (!kind.hunter || quarry == null || storm > 0.45f) return 0f;
        float most = 0f;
        for (int i = 0; i < count; i++)
        {
            if (!Hunts(i, hour, clock, out float s)) continue;
            float level = s < 9f ? Mathf.SmoothStep(0f, 1f, s / 4.5f) : 1f - Mathf.SmoothStep(0f, 1f, (s - 9f) / 14f);
            most = Mathf.Max(most, level);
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

    Vector3 Spot(int bird)
    {
        var spot = roost + new Vector3((U(bird, 0) - 0.5f) * 2f, 0f, (U(bird, 1) - 0.5f) * 2f) * (kind.trees ? 11f : 16f);
        spot.y = Mathf.Max(island.Height(new Vector2(spot.x, spot.z)), 0.4f) + 0.12f;
        return spot;
    }

    static BirdAt Sitting(Vector3 spot, BirdDoing doing) => new() { at = spot, doing = doing, perched = true };

    Vector2 Fishing(double clock, Vector2? prey) => kind.pirate && prey.HasValue ? prey.Value : Ground(clock);

    static float Rise(float up, float distance) => Mathf.Max(Mathf.Min(Mathf.Max(60f, 2f * Mathf.Abs(up)), distance), 1f);

    BirdAt Round(int bird, float hour, double clock, float storm, Vector2? prey)
    {
        var spot = Spot(bird);
        float leave = Leave(bird), home = Home(bird);
        if (storm > 0.45f) return Sitting(spot, BirdDoing.Sheltering);
        if (hour < leave || hour >= home) return Sitting(spot, BirdDoing.Roosting);
        if (hourStandsStill) return Held(bird, hour, clock, prey, spot, leave, home);
        float hours = StreamHours, arrive = leave + hours, depart = Depart(bird);
        if (hour < arrive) return Leaving(bird, clock, prey, spot, (hour - leave) / hours);
        if (hour < depart) return Out(bird, hour, (hour - arrive) * (double)Hour, clock, prey, spot);
        double then = clock - (hour - depart) * (double)Hour;
        var from = Out(bird, depart, (depart - arrive) * (double)Hour, then, prey, spot);
        return Homing(bird, from.at, kind.hunter ? from.at.y : Cruise(bird), spot, Mathf.Clamp01((hour - depart) / Mathf.Max(home - depart, 1e-4f)));
    }

    BirdAt Held(int bird, float hour, double clock, Vector2? prey, Vector3 spot, float leave, float home)
    {
        float hours = StreamHours;
        bool morning = hour < leave + hours, evening = hour >= home - hours;
        if (kind.hunter || (!morning && !evening)) return Out(bird, hour, clock + 60.0 + U(bird, 6) * (double)Day, clock, prey, spot);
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
        return new BirdAt { at = Way(bird, spot, Fishing(clock, prey), t), doing = doing };
    }

    BirdAt Leaving(int bird, double clock, Vector2? prey, Vector3 spot, float p)
    {
        var at = kind.hunter ? Vector3.Lerp(spot, Patrol(bird, clock), p) : Way(bird, spot, Fishing(clock, prey), p);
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

    Vector3 Patrol(int bird, double clock)
    {
        float around = kind.wheel * (0.7f + 0.6f * U(bird, 7)), over = island.peak * 0.9f + Cruise(bird);
        float circling = (float)(clock * (kind.speed * 0.6f / around) % (Mathf.PI * 2.0)) + U(bird, 8) * Mathf.PI * 2f;
        return new Vector3(island.centre.x + Mathf.Cos(circling) * around, over, island.centre.y + Mathf.Sin(circling) * around);
    }

    BirdAt Out(int bird, float hour, double seconds, double clock, Vector2? prey, Vector3 spot)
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
        var ground = Fishing(clock, prey);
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
