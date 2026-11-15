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
    /// <summary>An hour of the day in seconds of the shared clock (a day is 48 minutes), and a day.</summary>
    public const float Hour = 120f, Day = Hour * 24f;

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
                _ => kind == BirdKind.Booby,
            };
            if (!lives) continue;
            int k = System.Array.IndexOf(BirdKind.All, kind);
            var c = new Colony { kind = kind, island = island, seed = island.seed * 31 + k * 977 + 5 };
            c.count = kind.fewest + Mathf.FloorToInt(Unit(c.seed, 0, 0) * (kind.most - kind.fewest + 0.99f));
            if (island.kind == IslandKind.Cay || island.kind == IslandKind.Islet) c.count = Mathf.Max(kind.fewest, c.count * 2 / 3);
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

    /// <summary>Whose fishing a pirate colony soars over now: the nearest fishing of other birds within its
    /// reach of home, among colonies that are out fishing (by day, in fair weather). None: it has no
    /// reason to leave home. `storm`: how much of a storm is over a place (0..1).</summary>
    public static Colony Robbed(int worldSeed, Colony pirate, float hour, double clock, System.Func<Vector2, float> storm, List<Colony> scratch, List<IslandPlan> islands)
    {
        var home = new Vector2(pirate.roost.x, pirate.roost.z);
        Near(worldSeed, home, pirate.kind.range, scratch, islands);
        Colony best = null;
        float nearest = pirate.kind.range;
        foreach (var c in scratch)
        {
            if (c.kind.pirate || c.kind.hunter) continue;
            if (hour < c.kind.leave + 1.2f || hour > c.kind.home - 1.2f) continue; // not out yet, or going home
            if (storm != null && storm(new Vector2(c.roost.x, c.roost.z)) > 0.45f) continue; // kept ashore
            float d = (c.Ground(clock) - home).magnitude;
            if (d < nearest)
            {
                nearest = d;
                best = c;
            }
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
            bool good = kind.trees ? h > 1.6f && h < 14f && ashore > 6f && rock < 0.3f : h > (island.kind == IslandKind.Islet ? 3f : 1.2f);
            if (!good) continue;
            roost = new Vector3(xz.x, h, xz.y);
            return true;
        }
        return found;
    }

    /// <summary>Where the colony fishes at a moment: a place the seed fixes for the day, out to sea within the
    /// kind's range, drifting slowly as a shoal does.</summary>
    public Vector2 Ground(double clock)
    {
        long day = (long)System.Math.Floor(clock / Day);
        float into = (float)(clock - day * (double)Day);
        float a = Unit(seed, (int)day, 1) * Mathf.PI * 2f;
        float nearest = island.half + 220f, furthest = Mathf.Max(kind.range * 0.92f, nearest + 100f);
        // A pirate with no one to rob keeps close to home: it has no reason to go far.
        float d = kind.pirate ? Mathf.Lerp(nearest, nearest + kind.range * 0.12f, Unit(seed, (int)day, 2)) : Mathf.Lerp(Mathf.Max(nearest, kind.range * 0.4f), furthest, Unit(seed, (int)day, 2));
        float drift = Unit(seed, (int)day, 3) * Mathf.PI * 2f;
        var home = new Vector2(roost.x, roost.z);
        return home + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d + new Vector2(Mathf.Cos(drift), Mathf.Sin(drift)) * (0.25f * (into - Day * 0.5f));
    }

    /// <summary>Where a bird of the colony should be and what it is doing. `storm`: how much of a storm is
    /// over its island (0..1). `prey`: for a pirate, the nearest fishing of other birds in its reach, if any.</summary>
    public BirdAt At(int bird, float hour, double clock, float storm, Vector2? prey = null)
    {
        var now = Round(bird, hour, clock, storm, prey);
        // Safety: a hunter coming down on the roost sends up every bird that is there, in a cloud that
        // wheels over it until the hunter has gone. (It is seen from far off: birds going up over an
        // island, and coming down again.)
        if (hunter == null || now.doing == BirdDoing.Sheltering) return now;
        float alarm = hunter.Alarm(hour, clock, storm);
        // (Only the birds at the roost: one flying in is drawn into the cloud as it nears, not all at once.)
        alarm *= Mathf.SmoothStep(0f, 1f, (130f - new Vector2(now.at.x - roost.x, now.at.z - roost.z).magnitude) / 70f);
        if (alarm <= 0.01f) return now;
        // Round and round over the roost, each at its own distance, as fast as it can fly.
        float wide = Mathf.Lerp(10f, 38f, Unit(seed, bird + 1, 16));
        float turn = (float)(clock * (kind.speed * 1.2f / wide) % (Mathf.PI * 2.0)) * (Unit(seed, bird + 1, 19) < 0.5f ? 1f : -1f) + Unit(seed, bird + 1, 17) * Mathf.PI * 2f;
        var up = new Vector3(roost.x + Mathf.Cos(turn) * wide, roost.y + Mathf.Lerp(8f, 30f, Unit(seed, bird + 1, 18)), roost.z + Mathf.Sin(turn) * wide);
        now.at = Vector3.Lerp(now.at, up, alarm);
        now.doing = BirdDoing.Alarmed;
        now.perched = false;
        now.diving = false;
        return now;
    }

    /// <summary>How long a hunter's round is (s): it comes down on the roost once in each.</summary>
    public float Hunt => 75f + 45f * Unit(seed, 0, 5);

    /// <summary>For a hunter colony: how alarmed the birds at the roost are now (0 calm .. 1 all up), from where
    /// each hunter is in its round. Nothing by night or in a storm: the hunters are on their own roost.</summary>
    public float Alarm(float hour, double clock, float storm)
    {
        if (!kind.hunter || quarry == null || storm > 0.45f) return 0f;
        float most = 0f, round = Hunt;
        for (int i = 0; i < count; i++)
        {
            float leave = kind.leave + Unit(seed, i + 1, 2) * 0.9f + 0.3f, home = kind.home - Unit(seed, i + 1, 3) * 0.7f - 0.3f;
            if (hour < leave || hour > home) continue;
            float s = (float)((clock + i * (double)round / count) % round);
            // Up as it comes down (it takes 9 s over the roost), settling over the 14 s after.
            float level = s < 9f ? Mathf.SmoothStep(0f, 1f, s / 3f) : 1f - Mathf.SmoothStep(0f, 1f, (s - 9f) / 14f);
            most = Mathf.Max(most, level);
        }
        return most;
    }

    // What the bird's own needs have it doing (before any alarm).
    BirdAt Round(int bird, float hour, double clock, float storm, Vector2? prey)
    {
        float U(int k) => Unit(seed, bird + 1, k);
        // Its own place at the roost, and its own hours.
        var spot = roost + new Vector3((U(0) - 0.5f) * 2f, 0f, (U(1) - 0.5f) * 2f) * (kind.trees ? 11f : 16f);
        spot.y = Mathf.Max(island.Height(new Vector2(spot.x, spot.z)), 0.4f) + 0.12f;
        float leave = kind.leave + U(2) * 0.9f, home = kind.home - U(3) * 0.7f;

        // Safety, then rest: a storm keeps it ashore; by night it roosts.
        if (storm > 0.45f) return new BirdAt { at = spot, doing = BirdDoing.Sheltering, perched = true };
        if (hour < leave || hour >= home) return new BirdAt { at = spot, doing = BirdDoing.Roosting, perched = true };

        if (kind.hunter)
        {
            // A hunter circles over its island, above the hills, wide and slow: it is watching. Once in
            // each round it comes down fast on its quarry's roost, passes low over it and climbs back.
            float around = kind.wheel * (0.7f + 0.6f * U(7)), over = island.peak * 0.9f + Mathf.Lerp(kind.low, kind.high, U(9));
            float circling = (float)(clock * (kind.speed * 0.6f / around) % (Mathf.PI * 2.0)) + U(8) * Mathf.PI * 2f;
            var high = new Vector3(island.centre.x + Mathf.Cos(circling) * around, over, island.centre.y + Mathf.Sin(circling) * around);
            var hunt = new BirdAt { at = high, doing = BirdDoing.Patrolling };
            if (quarry != null && hour > leave + 0.3f && hour < home - 0.3f)
            {
                float s = (float)((clock + bird * (double)Hunt / count) % Hunt);
                if (s < 9f)
                {
                    float down = Mathf.Pow(Mathf.Sin(Mathf.PI * s / 9f), 1.5f);
                    hunt.at = Vector3.Lerp(high, quarry.roost + Vector3.up * 7f, down);
                    if (down > 0.05f) hunt.doing = BirdDoing.Stooping;
                }
            }
            return hunt;
        }

        // Food: where the fishing is, and this bird's own place in it.
        var ground = kind.pirate && prey.HasValue ? prey.Value : Ground(clock);
        float height = Mathf.Lerp(kind.low, kind.high, U(9));
        var away = new Vector3(ground.x, 0f, ground.y) - new Vector3(roost.x, 0f, roost.z);
        float distance = away.magnitude, flight = distance / kind.speed;
        var across = distance > 1f ? new Vector3(-away.z, 0f, away.x) / distance : Vector3.right;
        float lane = (U(11) - 0.5f) * Mathf.Min(70f, kind.wheel);

        // A point on the way between the roost and the fishing: `t` 0 at the roost, 1 at the fishing. It
        // climbs away from the roost, keeps its own lane, and comes down to it again.
        Vector3 Way(float t)
        {
            var p = Vector3.Lerp(new Vector3(spot.x, 0f, spot.z), new Vector3(ground.x, 0f, ground.y), t) + across * (lane * Mathf.Sin(Mathf.PI * t));
            p.y = Mathf.Lerp(spot.y, height, Mathf.Clamp01(Mathf.Min(t, 1f) * distance / 60f));
            return p;
        }

        BirdAt now;
        if (kind.pirate)
        {
            // A pirate circles high over the fishing (or, with none to rob, near home), wide and slow.
            float radius = kind.wheel * (0.6f + 0.8f * U(7)), turn = (float)(clock * (kind.speed * 0.8f / radius) % (Mathf.PI * 2.0)) + U(8) * Mathf.PI * 2f;
            now = new BirdAt
            {
                at = new Vector3(ground.x + Mathf.Cos(turn) * radius, height, ground.y + Mathf.Sin(turn) * radius),
                doing = prey.HasValue ? BirdDoing.Soaring : BirdDoing.Loitering,
            };
        }
        else
        {
            // The day's round: fish until full, carry the catch home, stay at the nest, fly out again.
            // (A kind with no young to feed stays out and fishes.)
            float fish = kind.fishTime * (0.7f + 0.6f * U(4)), nest = kind.young ? kind.nestTime * (0.7f + 0.6f * U(5)) : 0f;
            float round = kind.young ? fish + flight + nest + flight : fish;
            float phase = (float)((clock + U(6) * (double)round) % round);
            if (phase < fish)
            {
                // Wheeling over the fish, and now and then a plunge to the water.
                // (It spirals out into the wheel as it arrives and in again as it leaves, so its place never jumps.)
                float wide = Mathf.Lerp(12f, kind.wheel, Mathf.Sqrt(U(7)));
                float radius = wide * Mathf.SmoothStep(0f, 1f, Mathf.Min(phase, fish - phase) / 12f) + 0.5f;
                float turn = (float)(clock * (kind.speed * 0.7f / wide) % (Mathf.PI * 2.0)) * (U(12) < 0.5f ? 1f : -1f) + U(8) * Mathf.PI * 2f;
                now = new BirdAt { at = new Vector3(ground.x + Mathf.Cos(turn) * radius, height, ground.y + Mathf.Sin(turn) * radius), doing = BirdDoing.Fishing };
                if (kind.dive > 0f)
                {
                    float every = kind.dive * (0.7f + 0.6f * U(10)), since = (float)((clock + U(13) * (double)every) % every);
                    float plunge = 1f - Mathf.Clamp01(Mathf.Abs(since - (every - 1.3f)) / 1.3f); // down and up over the last 2.6 s
                    if (plunge > 0f)
                    {
                        now.at.y = Mathf.Lerp(height, 0.2f, plunge * plunge * (3f - 2f * plunge));
                        now.diving = true;
                    }
                }
            }
            else if (phase < fish + flight) now = new BirdAt { at = Way(1f - (phase - fish) / flight), doing = BirdDoing.Carrying };
            else if (phase < fish + flight + nest) now = new BirdAt { at = spot, doing = BirdDoing.AtNest, perched = true };
            else now = new BirdAt { at = Way((phase - fish - flight - nest) / flight), doing = BirdDoing.Outbound };
        }

        // Morning and evening: the birds leave the roost over the time the flight out takes, and come
        // home over the time the flight back takes. So after dawn they stream away from the land, and
        // before dusk they stream toward it.
        float hours = Mathf.Max(flight / Hour, 0.15f) * 1.1f;
        bool morning = hour < leave + hours, evening = hour > home - hours;
        if (!morning && !evening) return now;
        float through = morning ? (hour - leave) / hours : (hour - (home - hours)) / hours; // 0 to 1 through the morning or the evening
        if (hourStandsStill)
        {
            // The hour is set by hand and stands still while the clock runs (until the day runs by the
            // clock): the stream is kept flowing the right way. Through the evening more and more of the
            // birds are home already; the rest fly in from the fishing, one after another, for as long as
            // the hour stands. The morning is the same, outward.
            bool done = U(14) < (morning ? 1f - through : through) * 0.85f;
            if (done) return new BirdAt { at = spot, doing = BirdDoing.Roosting, perched = true };
            float along = (float)((clock / (flight * 1.1 + 4.0) + U(15)) % 1.0);
            now.at = Way(morning ? along : 1f - along);
        }
        else
        {
            // The day runs: each bird flies between its roost and wherever its day's round has it.
            float t = Mathf.SmoothStep(0f, 1f, morning ? through : 1f - through);
            now.at = Vector3.Lerp(spot, now.at, t);
        }
        now.doing = morning ? BirdDoing.Outbound : BirdDoing.Homing;
        now.perched = false;
        now.diving = false;
        return now;
    }

    // A fixed number in [0, 1) from a seed and two indices (no randomness, D2).
    static float Unit(int seed, int i, int k)
    {
        unchecked
        {
            uint h = (uint)seed * 0x9E3779B1u ^ (uint)(i + 1) * 0x85EBCA77u ^ (uint)(k + 1) * 0xC2B2AE3Du;
            h ^= h >> 15;
            h *= 0x2C1B3C6Du;
            h ^= h >> 12;
            h *= 0x297A2D39u;
            h ^= h >> 15;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }
}
