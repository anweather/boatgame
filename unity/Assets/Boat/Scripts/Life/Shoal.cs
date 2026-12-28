using System.Collections.Generic;
using UnityEngine;

// Fish (D14, as the birds): what each does comes from what it needs, and the seed and the clock fix it.
//   - Prey keep together, because a fish alone is a fish eaten: a school stays about its home water
//     (the lagoon inside a reef, the reef's outer edge, a patch of open sea) and wanders it slowly.
//   - A hunter needs the prey: a pack lurks off a school and, at its own fixed times, drives through
//     it. The school breaks round the hunters and closes again behind them. A shark has one school
//     of its own (bait, SharkPlace), and comes up to the surface on its way in and now and then between.
//   - Out past an island's waters the schools gather where the currents gather them (FishGathering):
//     along a stream's line of foam most of all.
// This is the arithmetic: which schools and packs there are near a place, where each one's middle is
// now, and whether a pack is striking, and at which school. It is the same for every player whenever
// they look. The fish themselves (Fish.cs) are bodies near the view that follow it.
public sealed class Shoal
{
    public int seed;
    public FishKind kind;
    public Vector3 home;
    public float range;
    public float bed;
    public float every, strikeFor;
    public Shoal bait;
    public float runsTo = 1f;

    public const float Square = 420f, Held = 0.34f;
    public const float SeaSquare = Square * 0.5f, SeaHeld = Held * 0.25f, OpenRange = 30f, PackRange = 50f, PackOff = 25f;

    public static void Near(int worldSeed, Vector2 xz, float within, List<Shoal> into, List<IslandPlan> islands)
    {
        into.Clear();
        float sea = within + PackRange + PackOff;
        IslandPlan.Near(worldSeed, xz, sea + PlanWater.IslandWaters, islands);
        foreach (var plan in islands)
            foreach (var s in Of(plan)) Add(into, xz, within, s);
        IslandWaters(worldSeed, xz, within, into, islands);
        OpenSea(worldSeed, xz, within, sea, into, islands);
    }

    static void IslandWaters(int worldSeed, Vector2 xz, float within, List<Shoal> into, List<IslandPlan> islands)
    {
        if (islands.Count == 0) return;
        var from = World.Of(xz);
        int i0 = Mathf.FloorToInt((from.x - within) / Square), i1 = Mathf.FloorToInt((from.x + within) / Square);
        int j0 = Mathf.FloorToInt((from.y - within) / Square), j1 = Mathf.FloorToInt((from.y + within) / Square);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                int cell = worldSeed * 7919 + i * 92821 + j * 68917;
                if (Seeded.Shoal(cell, 1) > Held) continue;
                var at = World.InScene(Place(cell, i, j, Square));
                if (!PlanWater.Inside(islands, at) || OverLand(islands, at)) continue;
                School(cell, at, xz, within, into);
            }
    }

    static void OpenSea(int worldSeed, Vector2 xz, float within, float sea, List<Shoal> into, List<IslandPlan> islands)
    {
        var from = World.Of(xz);
        FishGathering tile = null;
        int i0 = Mathf.FloorToInt((from.x - sea) / SeaSquare), i1 = Mathf.FloorToInt((from.x + sea) / SeaSquare);
        int j0 = Mathf.FloorToInt((from.y - sea) / SeaSquare), j1 = Mathf.FloorToInt((from.y + sea) / SeaSquare);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                int cell = worldSeed * 7919 + i * 92821 + j * 68917 + 1000003;
                float draw = Seeded.Shoal(cell, 1);
                if (draw > SeaHeld * FishGathering.MostTimes) continue;
                var world = Place(cell, i, j, SeaSquare);
                if ((world - from).sqrMagnitude > sea * sea) continue;
                var at = World.InScene(world);
                if (PlanWater.Inside(islands, at)) continue;
                if (tile == null || !tile.Covers(world)) tile = FishGathering.Of(worldSeed, world);
                if (draw > SeaHeld * tile.Times(world)) continue;
                School(cell, at, xz, within, into);
            }
    }

    static Vector2 Place(int cell, int i, int j, float square) => new((i + 0.15f + 0.7f * Seeded.Shoal(cell, 2)) * square, (j + 0.15f + 0.7f * Seeded.Shoal(cell, 3)) * square);

    static bool OverLand(List<IslandPlan> islands, Vector2 at)
    {
        foreach (var plan in islands)
            if ((plan.centre - at).magnitude < plan.half + 60f) return true;
        return false;
    }

    static void School(int cell, Vector2 at, Vector2 xz, float within, List<Shoal> into)
    {
        float deep = 2.5f + 5f * Seeded.Shoal(cell, 4);
        Add(into, xz, within, new Shoal { seed = cell, kind = FishKind.Bait, home = new Vector3(at.x, -deep, at.y), range = OpenRange, bed = -200f });
        if (Seeded.Shoal(cell, 5) < 0.33f)
            Add(into, xz, within, new Shoal
            {
                seed = cell + 1,
                kind = FishKind.Jack,
                home = new Vector3(at.x + PackOff, -deep - 2f, at.y),
                range = PackRange,
                bed = -200f,
                every = 50f + 40f * Seeded.Shoal(cell, 6),
                strikeFor = 24f,
            });
    }

    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<IslandPlan, List<Shoal>> kept = new();

    public static List<Shoal> Of(IslandPlan plan)
    {
        lock (kept)
            if (kept.TryGetValue(plan, out var had)) return had;
        var all = new List<Shoal>();
        int inside = 3 + (int)(Seeded.Shoal(plan.seed, 700) * 4f), outside = 2 + (int)(Seeded.Shoal(plan.seed, 701) * 3f);
        for (int i = 0; i < inside + outside; i++)
        {
            bool lagoon = i < inside;
            float bearing = (i + Seeded.Shoal(plan.seed, 710 + i)) / (inside + outside) * Mathf.PI * 2f * 2.6f;
            var way = new Vector2(Mathf.Sin(bearing), Mathf.Cos(bearing));
            float want = lagoon ? 2.2f : 7f, r = lagoon ? 20f : plan.half * 0.55f;
            float bed = 0f;
            bool found = false;
            for (; r < plan.half + 120f; r += 6f)
            {
                bed = plan.Height(plan.centre + way * r);
                if (bed < -want && !plan.Taken(plan.centre + way * r)) { found = true; break; }
            }
            if (!found) continue;
            float deep = lagoon ? Mathf.Min(-bed * 0.55f, 2.2f) : 2f + 3f * Seeded.Shoal(plan.seed, 730 + i);
            all.Add(new Shoal
            {
                seed = plan.seed * 31 + i,
                kind = lagoon ? FishKind.Reef : FishKind.Bait,
                home = new Vector3(plan.centre.x + way.x * r, -deep, plan.centre.y + way.y * r),
                range = lagoon ? 7f : 16f,
                bed = bed,
            });
            if (!lagoon && (i & 1) == 0)
                all.Add(new Shoal
                {
                    seed = plan.seed * 31 + 100 + i,
                    kind = FishKind.Jack,
                    home = new Vector3(plan.centre.x + way.x * (r + 18f), -deep - 1f, plan.centre.y + way.y * (r + 18f)),
                    range = 40f,
                    bed = bed,
                    every = 45f + 40f * Seeded.Shoal(plan.seed, 750 + i),
                    strikeFor = 20f,
                });
        }
        int clouds = 10 + (int)(Seeded.Shoal(plan.seed, 780) * 8f);
        for (int i = 0; i < clouds + 3; i++)
        {
            bool parrot = i >= clouds;
            float bearing = (i + Seeded.Shoal(plan.seed, 790 + i)) / (clouds + 3) * Mathf.PI * 2f * 1.7f;
            var way = new Vector2(Mathf.Sin(bearing), Mathf.Cos(bearing));
            for (float r = 20f; r < plan.half; r += 3f)
            {
                float bed = plan.Shape(plan.centre + way * r, out float coral, out _, out _);
                if (coral < 0.55f || bed > -1.3f || bed < -7f || plan.Taken(plan.centre + way * r)) continue;
                all.Add(new Shoal
                {
                    seed = plan.seed * 31 + 300 + i,
                    kind = parrot ? FishKind.Parrot : FishKind.Damsel,
                    home = new Vector3(plan.centre.x + way.x * r, bed + (parrot ? 0.9f : 0.7f), plan.centre.y + way.y * r),
                    range = parrot ? 9f : 1.2f,
                    bed = bed,
                });
                break;
            }
        }
        if (Seeded.Shoal(plan.seed, 770) < 0.4f)
        {
            float bearing = Seeded.Shoal(plan.seed, 771) * Mathf.PI * 2f, r = plan.half + 40f;
            all.Add(SharkPlace.Of(plan, all, new Shoal
            {
                seed = plan.seed * 31 + 200,
                kind = FishKind.Shark,
                home = new Vector3(plan.centre.x + Mathf.Sin(bearing) * r, -6f, plan.centre.y + Mathf.Cos(bearing) * r),
                range = 90f,
                bed = -30f,
                every = 130f + 90f * Seeded.Shoal(plan.seed, 772),
                strikeFor = 30f,
            }));
        }
        lock (kept)
        {
            if (kept.TryGetValue(plan, out var had)) return had;
            kept.Add(plan, all);
        }
        return all;
    }

    static void Add(List<Shoal> into, Vector2 xz, float within, Shoal s)
    {
        if ((new Vector2(s.home.x, s.home.z) - xz).magnitude - s.range <= within) into.Add(s);
    }

    public float Round => Mathf.Max(70f + 50f * Seeded.Shoal(seed, 3), 12f * range / kind.cruise);

    public Vector3 Middle(double clock)
    {
        float a = Seeded.Shoal(seed, 1) * 6.28f, b = Seeded.Shoal(seed, 2) * 6.28f;
        float t = (float)(clock / Round % 1.0) * Mathf.PI * 2f;
        float deep = Mathf.Min(-home.y + 0.35f * Mathf.Abs(home.y) * Mathf.Sin(t * 3f + a), -bed - 0.5f);
        return new Vector3(home.x + range * 0.75f * Mathf.Sin(t + a), -Mathf.Max(deep, 0.6f), home.z + range * 0.62f * Mathf.Sin(t * 2f + b));
    }

    public bool Striking(double clock, List<Shoal> near, out float through, out Shoal prey)
    {
        through = 0f;
        prey = null;
        if (!kind.hunter || every <= 0f) return false;
        float best = 30f;
        if (bait != null) prey = bait;
        else foreach (var s in near)
            {
                if (s.kind.hunter) continue;
                float d = (s.home - home).magnitude;
                if (d < best) { best = d; prey = s; }
            }
        if (prey == null) return false;
        double since = (clock + Seeded.Shoal(seed, 9) * every) % every;
        if (since > strikeFor) return false;
        through = (float)(since / strikeFor);
        return true;
    }

    public Vector3 Lurk(float round) => new(home.x + range * 0.35f * Mathf.Sin(round), home.y, home.z + range * 0.35f * Mathf.Cos(round));

    public Vector3 Beyond(Vector3 from, Vector3 prey)
    {
        var to = prey + (prey - from).normalized * 9f;
        if (bait != null) to.y = Mathf.Min(to.y, -0.6f);
        return to;
    }

    public Vector3 PackMiddle(double clock, List<Shoal> near)
    {
        float a = Seeded.Shoal(seed, 4) * 6.28f, period = 55f + 35f * Seeded.Shoal(seed, 5);
        var lurk = Lurk((float)(clock / period % 1.0) * Mathf.PI * 2f + a);
        if (!Striking(clock, near, out float through, out var prey)) return lurk;
        var turns = Beyond(lurk, prey.Middle(clock));
        if (runsTo < 1f) turns = Vector3.Lerp(lurk, turns, runsTo);
        return through < 0.5f ? Vector3.Lerp(lurk, turns, Mathf.SmoothStep(0f, 1f, through / 0.5f)) : Vector3.Lerp(turns, lurk, Mathf.SmoothStep(0f, 1f, (through - 0.5f) / 0.5f));
    }

    public const float UpFrom = 0.35f, UpTo = 0.65f, UpOverBait = 3.5f;

    public bool Up(double clock, List<Shoal> near)
    {
        if (bait == null) return false;
        if (Striking(clock, near, out float through, out _)) return through < 0.5f;
        double part = (clock + Seeded.Shoal(seed, 9) * every) % every / every;
        return part > UpFrom && part < UpTo && -bait.Middle(clock).y < UpOverBait;
    }
}
