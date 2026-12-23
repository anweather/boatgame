using System.Collections.Generic;
using UnityEngine;

// Where and when the giant bird's shadow passes (K43; the user, 2026-12-22): over a bird mountain island strange enough, at a moment fixed by the seed, the island, the clock and the weather (D2). The clock is cut into stretches of an hour, about half the hours of the day being under cloud; of the moments the seed gives a stretch, the first that keeps the whole passing in the sun, high enough, with no cloud, fog or storm over the island or between it and the sun, is the one, and a stretch with none has no passing. The way is a straight line in from the sea over the island's top and out again; at the shore it lies off to the side of the top by as far as the sun's ray slants down from it, and the land it reaches first and leaves last is read there.
public sealed class RocIsland
{
    public const int Salt = 1633;
    public const float LookEvery = 20f, TopStep = 12f, StretchFrom = 0.08f, StretchTo = 0.92f;

    public readonly int worldSeed, key;
    public readonly Vector2 centre, top;
    public readonly float topHeight, reach;
    readonly LegendSettings settings;
    readonly PaceSettings pace;
    readonly float hourShift, latitude;
    readonly System.Func<Vector2, float> height;
    readonly Dictionary<long, RocPassing> known = new();
    readonly WeatherCells.Systems systems = new();

    public static bool Has(PlacedIsland p, SiteGrant grant, LegendSettings settings) =>
        grant != SiteGrant.City && p.recipe.biome.id == "birdmount" && p.recipe.strangeness >= settings.shadowStrangeFrom;

    public RocIsland(int worldSeed, int key, Vector2 centre, float reach, System.Func<Vector2, float> height, PaceSettings pace, float hourShift, LegendSettings settings)
    {
        this.worldSeed = worldSeed;
        this.key = key;
        this.centre = centre;
        this.reach = reach;
        this.height = height;
        this.pace = pace;
        this.hourShift = hourShift;
        this.settings = settings;
        latitude = Warmth.Latitude(centre.y);
        for (float y = -reach; y <= reach; y += TopStep)
            for (float x = -reach; x <= reach; x += TopStep)
            {
                float h = height(new Vector2(x, y));
                if (h <= topHeight) continue;
                topHeight = h;
                top = new Vector2(x, y);
            }
    }

    float U(long slot, int k) => Seeded.Unit(unchecked(worldSeed * 7919 + Salt), key, (int)slot, k);

    public long SlotOf(double world) => (long)System.Math.Floor(world / settings.shadowEverySeconds);

    public Vector3 Sun(double world) => Sky.SunDirection(pace.HourAt(world, hourShift, centre), latitude);

    public RocPassing In(long slot)
    {
        lock (known)
        {
            if (known.TryGetValue(slot, out var p)) return p;
            if (known.Count > 64) known.Clear();
            return known[slot] = slot < 0 ? null : Find(slot);
        }
    }

    public RocPassing Now(double world)
    {
        long slot = SlotOf(world);
        for (long s = slot - 1; s <= slot + 1; s++)
        {
            var p = In(s);
            if (p != null && world >= System.Math.Min(p.begins, p.silent) && world <= System.Math.Max(p.ends, p.rises)) return p;
        }
        return null;
    }

    public RocPassing Next(double world)
    {
        long slot = SlotOf(world);
        for (long s = System.Math.Max(0, slot - 1); s < slot + 100; s++)
        {
            var p = In(s);
            if (p != null && p.begins >= world) return p;
        }
        return null;
    }

    RocPassing Find(long slot)
    {
        float turn = U(slot, 0) * Mathf.PI * 2f;
        var way = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
        var byTheTop = Shores(top, way);
        for (int k = 0; k < settings.shadowTries; k++)
        {
            double over = (slot + Mathf.Lerp(StretchFrom, StretchTo, U(slot, 1 + k))) * settings.shadowEverySeconds;
            if (!InTheSun(over, byTheTop, out _)) continue;
            var sun = Sun(over);
            var overAt = RocPassing.AtSea(top, topHeight, sun);
            if (!InTheSun(over, Shores(overAt, way), out var t)) continue;
            return new RocPassing
            {
                slot = slot,
                begins = t.begins,
                silent = t.reaches - settings.hushBefore,
                flat = t.reaches - settings.flatBefore,
                reaches = t.reaches,
                over = over,
                leaves = t.leaves,
                rises = t.leaves + settings.riseAfter,
                ends = t.ends,
                way = way,
                overAt = overAt,
                speed = settings.shadowSpeed,
                span = settings.shadowSpan,
                birdHigh = settings.birdHigh,
                showsOver = settings.showsOver,
                sun = Sun,
            };
        }
        return null;
    }

    bool InTheSun(double over, (float before, float after) shores, out (double begins, double reaches, double leaves, double ends) t)
    {
        float least = Mathf.Sin(settings.leastSun * Mathf.Deg2Rad), half = settings.shadowSpan * 0.5f;
        t.reaches = over - (shores.before + half) / settings.shadowSpeed;
        t.leaves = over + (shores.after + half) / settings.shadowSpeed;
        t.begins = t.reaches - settings.runIn / settings.shadowSpeed;
        t.ends = t.leaves + settings.runIn / settings.shadowSpeed;
        return t.begins >= 0.0 && Sun(t.begins).y >= least && Sun(t.ends).y >= least && Sun(over).y >= least && InTheSun(t.begins, t.ends);
    }

    (float before, float after) Shores(Vector2 through, Vector2 way)
    {
        var side = new Vector2(-way.y, way.x);
        float half = settings.shadowSpan * 0.5f;
        float before = 0f, after = 0f;
        for (float s = 0f; s <= reach * 2f; s += 5f)
            for (float across = -half; across <= half; across += half / 3f)
            {
                if (height(through - way * s + side * across) > 0f) before = s;
                if (height(through + way * s + side * across) > 0f) after = s;
            }
        return (before, after);
    }

    bool InTheSun(double from, double to)
    {
        for (double t = from; ; t = System.Math.Min(t + LookEvery, to))
        {
            var sun = Sun(t);
            if (!Clear(centre, t) || !Clear(centre + new Vector2(sun.x, sun.z) * (settings.cloudBase / sun.y), t)) return false;
            if (t >= to) return true;
        }
    }

    public bool Clear(Vector2 at, double world)
    {
        var m = WeatherAhead.At(worldSeed, at, world, pace, hourShift, latitude, systems);
        var l = m.local.Seen;
        return l.storm <= 0.01f && l.overcast <= settings.clearOvercast && l.humidity <= settings.clearHumidity && Mathf.Max(l.mid, Mathf.Max(l.stratus, l.rainSheet)) <= settings.clearSheet && m.fog <= 0.05f;
    }
}
