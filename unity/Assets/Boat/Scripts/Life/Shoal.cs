using System.Collections.Generic;
using UnityEngine;

// Fish (D14, as the birds): what each does comes from what it needs, and the seed and the clock fix it.
//   - Prey keep together, because a fish alone is a fish eaten: a school stays about its home water
//     (the lagoon inside a reef, the reef's outer edge, a patch of open sea) and wanders it slowly.
//   - A hunter needs the prey: a pack lurks off a school and, at its own fixed times, drives through
//     it. The school breaks round the hunters and closes again behind them.
// This is the arithmetic: which schools and packs there are near a place, where each one's middle is
// now, and whether a pack is striking, and at which school. It is the same for every player whenever
// they look. The fish themselves (Fish.cs) are bodies near the view that follow it.
public sealed class FishKind
{
    public string name;
    public bool hunter;
    [Tooltip("Nose to tail (m), how many swim together, and how far apart they keep (m).")]
    public float length;
    public int count;
    public float apart;
    [Tooltip("Cruising and fleeing (or striking) speeds (m/s).")]
    public float cruise, burst;
    public Color back, belly;

    // Small silver fish of the open water and the reef's outer edge: many, tight, quick to turn.
    public static readonly FishKind Bait = new()
    {
        name = "baitfish", length = 0.14f, count = 90, apart = 0.3f, cruise = 0.9f, burst = 4.5f,
        back = new Color(0.16f, 0.3f, 0.36f), belly = new Color(0.82f, 0.88f, 0.9f),
    };
    // Reef fish of the lagoon: fewer, looser, yellow.
    public static readonly FishKind Reef = new()
    {
        name = "reef fish", length = 0.22f, count = 36, apart = 0.55f, cruise = 0.5f, burst = 3.2f,
        back = new Color(0.75f, 0.6f, 0.12f), belly = new Color(0.95f, 0.9f, 0.6f),
    };
    // Damselfish: small and blue, a little cloud of them over one head of coral, never far from it.
    public static readonly FishKind Damsel = new()
    {
        name = "damselfish", length = 0.09f, count = 16, apart = 0.22f, cruise = 0.35f, burst = 2.6f,
        back = new Color(0.1f, 0.35f, 0.85f), belly = new Color(0.45f, 0.75f, 0.95f),
    };
    // Parrotfish: big, green and few, grazing along the reef.
    public static readonly FishKind Parrot = new()
    {
        name = "parrotfish", length = 0.42f, count = 5, apart = 1.1f, cruise = 0.45f, burst = 3f,
        back = new Color(0.1f, 0.55f, 0.5f), belly = new Color(0.85f, 0.55f, 0.6f),
    };
    // Jacks: hunters as long as an arm, in a pack of a few.
    public static readonly FishKind Jack = new()
    {
        name = "jack", hunter = true, length = 0.8f, count = 4, apart = 1.6f, cruise = 1.4f, burst = 7f,
        back = new Color(0.2f, 0.26f, 0.3f), belly = new Color(0.7f, 0.74f, 0.72f),
    };
    // A shark: alone, slow, and everything gives it room.
    public static readonly FishKind Shark = new()
    {
        name = "shark", hunter = true, length = 2.4f, count = 1, apart = 4f, cruise = 1.1f, burst = 6f,
        back = new Color(0.27f, 0.3f, 0.32f), belly = new Color(0.78f, 0.8f, 0.8f),
    };

    public static readonly FishKind[] All = { Bait, Reef, Damsel, Parrot, Jack, Shark };
}

public sealed class Shoal
{
    public int seed;
    public FishKind kind;
    /// <summary>The middle of its home water (world; y is the depth it keeps, below the sea's level 0), and how far it wanders from it (m).</summary>
    public Vector3 home;
    public float range;
    /// <summary>The ground under its home water (world y; far below in the open sea).</summary>
    public float bed;
    /// <summary>A pack's: seconds from one strike to the next, and how long a strike lasts.</summary>
    public float every, strikeFor;

    /// <summary>The size of the squares of open sea that may each hold a school (m).</summary>
    public const float Square = 420f;

    // A fixed number in [0, 1) from a seed and two indices (no randomness, D2).
    static float Unit(int seed, int i, int k = 0)
    {
        unchecked
        {
            uint h = (uint)seed * 374761393u + (uint)i * 668265263u + (uint)k * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }

    /// <summary>The schools and the packs whose home water comes within a range of a place.</summary>
    public static void Near(int worldSeed, Vector2 xz, float within, List<Shoal> into, List<IslandPlan> islands)
    {
        into.Clear();
        // Round each island near: reef fish in the lagoon, baitfish off the reef's outer edge, jacks
        // that work the edge, and at some islands a shark.
        IslandPlan.Near(worldSeed, xz, within + 400f, islands);
        foreach (var plan in islands)
        {
            int inside = 3 + (int)(Unit(plan.seed, 700) * 4f), outside = 2 + (int)(Unit(plan.seed, 701) * 3f);
            for (int i = 0; i < inside + outside; i++)
            {
                bool lagoon = i < inside;
                float bearing = (i + Unit(plan.seed, 710 + i)) / (inside + outside) * Mathf.PI * 2f * 2.6f;
                var way = new Vector2(Mathf.Sin(bearing), Mathf.Cos(bearing));
                // Out from the middle to water of the right depth: 1.5 to 4 m in a lagoon, 6 m and more outside.
                float want = lagoon ? 2.2f : 7f, r = lagoon ? 20f : plan.half * 0.55f;
                float bed = 0f;
                bool found = false;
                for (; r < plan.half + 120f; r += 6f)
                {
                    bed = plan.Height(plan.centre + way * r);
                    if (bed < -want) { found = true; break; }
                }
                if (!found) continue;
                float deep = lagoon ? Mathf.Min(-bed * 0.55f, 2.2f) : 2f + 3f * Unit(plan.seed, 730 + i);
                Add(into, xz, within, new Shoal
                {
                    seed = plan.seed * 31 + i, kind = lagoon ? FishKind.Reef : FishKind.Bait,
                    home = new Vector3(plan.centre.x + way.x * r, -deep, plan.centre.y + way.y * r), range = lagoon ? 7f : 16f, bed = bed,
                });
                // A pack of jacks to every other school of baitfish.
                if (!lagoon && (i & 1) == 0)
                    Add(into, xz, within, new Shoal
                    {
                        seed = plan.seed * 31 + 100 + i, kind = FishKind.Jack,
                        home = new Vector3(plan.centre.x + way.x * (r + 18f), -deep - 1f, plan.centre.y + way.y * (r + 18f)), range = 40f, bed = bed,
                        every = 45f + 40f * Unit(plan.seed, 750 + i), strikeFor = 20f,
                    });
            }
            // On the coral itself: little clouds of damselfish each over its own head of coral, and a few
            // parrotfish that graze along the reef.
            int clouds = 10 + (int)(Unit(plan.seed, 780) * 8f);
            for (int i = 0; i < clouds + 3; i++)
            {
                bool parrot = i >= clouds;
                float bearing = (i + Unit(plan.seed, 790 + i)) / (clouds + 3) * Mathf.PI * 2f * 1.7f;
                var way = new Vector2(Mathf.Sin(bearing), Mathf.Cos(bearing));
                for (float r = 20f; r < plan.half; r += 3f)
                {
                    float bed = plan.Shape(plan.centre + way * r, out float coral, out _, out _);
                    if (coral < 0.55f || bed > -1.3f || bed < -7f) continue;
                    Add(into, xz, within, new Shoal
                    {
                        seed = plan.seed * 31 + 300 + i, kind = parrot ? FishKind.Parrot : FishKind.Damsel,
                        home = new Vector3(plan.centre.x + way.x * r, bed + (parrot ? 0.9f : 0.7f), plan.centre.y + way.y * r), range = parrot ? 9f : 1.2f, bed = bed,
                    });
                    break;
                }
            }
            if (Unit(plan.seed, 770) < 0.4f)
            {
                float bearing = Unit(plan.seed, 771) * Mathf.PI * 2f, r = plan.half + 40f;
                Add(into, xz, within, new Shoal
                {
                    seed = plan.seed * 31 + 200, kind = FishKind.Shark,
                    home = new Vector3(plan.centre.x + Mathf.Sin(bearing) * r, -6f, plan.centre.y + Mathf.Cos(bearing) * r), range = 90f, bed = -30f,
                    every = 130f + 90f * Unit(plan.seed, 772), strikeFor = 30f,
                });
            }
        }
        // The open sea: a school of baitfish in about one square in three, and jacks with one in three of those.
        int i0 = Mathf.FloorToInt((xz.x - within) / Square), i1 = Mathf.FloorToInt((xz.x + within) / Square);
        int j0 = Mathf.FloorToInt((xz.y - within) / Square), j1 = Mathf.FloorToInt((xz.y + within) / Square);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                int cell = worldSeed * 7919 + i * 92821 + j * 68917;
                if (Unit(cell, 1) > 0.34f) continue;
                var at = new Vector2((i + 0.15f + 0.7f * Unit(cell, 2)) * Square, (j + 0.15f + 0.7f * Unit(cell, 3)) * Square);
                bool overLand = false;
                foreach (var plan in islands) overLand |= (plan.centre - at).magnitude < plan.half + 60f;
                if (overLand) continue;
                float deep = 2.5f + 5f * Unit(cell, 4);
                Add(into, xz, within, new Shoal { seed = cell, kind = FishKind.Bait, home = new Vector3(at.x, -deep, at.y), range = 30f, bed = -200f });
                if (Unit(cell, 5) < 0.33f)
                    Add(into, xz, within, new Shoal
                    {
                        seed = cell + 1, kind = FishKind.Jack, home = new Vector3(at.x + 25f, -deep - 2f, at.y), range = 50f, bed = -200f,
                        every = 50f + 40f * Unit(cell, 6), strikeFor = 20f,
                    });
            }
    }

    static void Add(List<Shoal> into, Vector2 xz, float within, Shoal s)
    {
        if ((new Vector2(s.home.x, s.home.z) - xz).magnitude - s.range <= within) into.Add(s);
    }

    /// <summary>Where the school's middle is now: wandering its home water on a slow fixed round.</summary>
    public Vector3 Middle(double clock)
    {
        // (A round slow enough that the middle never outruns the fish, and that stays inside the home water.)
        float a = Unit(seed, 1) * 6.28f, b = Unit(seed, 2) * 6.28f, period = Mathf.Max(70f + 50f * Unit(seed, 3), 12f * range / kind.cruise);
        float t = (float)(clock / period % 1.0) * Mathf.PI * 2f;
        float deep = Mathf.Min(-home.y + 0.35f * Mathf.Abs(home.y) * Mathf.Sin(t * 3f + a), -bed - 0.5f); // (whole turns of the round: no jump where it comes back to its start)
        return new Vector3(home.x + range * 0.75f * Mathf.Sin(t + a), -Mathf.Max(deep, 0.6f), home.z + range * 0.62f * Mathf.Sin(t * 2f + b));
    }

    /// <summary>A pack's: whether it is striking now, how far through the strike (0 to 1), and which of the
    /// schools near it is the one (the nearest prey to its home water that it can reach).</summary>
    public bool Striking(double clock, List<Shoal> near, out float through, out Shoal prey)
    {
        through = 0f;
        prey = null;
        if (!kind.hunter || every <= 0f) return false;
        float best = 30f; // (prey within a short dash of its home water: a strike is no faster than a hunter swims)
        foreach (var s in near)
        {
            if (s.kind.hunter) continue;
            float d = (s.home - home).magnitude;
            if (d < best) { best = d; prey = s; }
        }
        if (prey == null) return false;
        double since = (clock + Unit(seed, 9) * every) % every;
        if (since > strikeFor) return false;
        through = (float)(since / strikeFor);
        return true;
    }

    /// <summary>Where a pack's middle is now: lurking on a slow round off its prey, or driving through it.</summary>
    public Vector3 PackMiddle(double clock, List<Shoal> near)
    {
        float a = Unit(seed, 4) * 6.28f, period = 55f + 35f * Unit(seed, 5);
        float t = (float)(clock / period % 1.0) * Mathf.PI * 2f + a;
        var lurk = new Vector3(home.x + range * 0.35f * Mathf.Sin(t), home.y, home.z + range * 0.35f * Mathf.Cos(t));
        if (!Striking(clock, near, out float through, out var prey)) return lurk;
        // In from where it lurks, through the school's middle and out the far side, and back.
        var mid = prey.Middle(clock);
        var beyond = mid + (mid - lurk).normalized * 9f;
        return through < 0.5f ? Vector3.Lerp(lurk, beyond, Mathf.SmoothStep(0f, 1f, through / 0.5f)) : Vector3.Lerp(beyond, lurk, Mathf.SmoothStep(0f, 1f, (through - 0.5f) / 0.5f));
    }
}
