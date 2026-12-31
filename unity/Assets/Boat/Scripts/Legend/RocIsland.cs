using System.Collections.Generic;
using UnityEngine;

// Where and when the giant bird's shadow passes (K43; the user, 2026-12-22): over a bird mountain island strange enough, or over the strangest of them in a world where none is, at a moment fixed by the seed, the island, the clock and the weather (D2). The clock is cut into stretches of half a game's day (shadowEverySeconds), about half the hours of the day being under cloud; of the moments the seed gives a stretch, the first that keeps the whole passing in the sun, high enough, with no cloud, fog or storm over the island or between it and the sun, is the one, and a stretch with none has no passing. The way is a straight line in from the sea over the island's top and out again.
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

    public static bool Has(PlacedIsland p, SiteGrant grant, LegendSettings settings) => IsBirds(p, grant) && p.recipe.strangeness >= settings.shadowStrangeFrom;

    static bool IsBirds(PlacedIsland p, SiteGrant grant) => grant != SiteGrant.City && p.recipe.biome.id == "birdmount";

    public static List<PlacedIsland> Among(IEnumerable<PlacedIsland> placed, System.Func<PlacedIsland, SiteGrant> grantOf, LegendSettings settings)
    {
        var has = new List<PlacedIsland>();
        PlacedIsland strangest = null;
        foreach (var p in placed)
        {
            var grant = grantOf(p);
            if (!IsBirds(p, grant)) continue;
            if (Has(p, grant, settings)) has.Add(p);
            if (strangest == null || p.recipe.strangeness > strangest.recipe.strangeness || p.recipe.strangeness == strangest.recipe.strangeness && p.key < strangest.key) strangest = p;
        }
        if (has.Count == 0 && strangest != null) has.Add(strangest);
        return has;
    }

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

    public RocPassing Held(double world)
    {
        long slot = SlotOf(world);
        for (long s = slot - 1; s <= slot + 1; s++)
        {
            var p = In(s);
            if (p != null && world <= System.Math.Max(p.ends, p.rises)) return p;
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
        float least = Mathf.Sin(settings.leastSun * Mathf.Deg2Rad), half = settings.shadowSpan * 0.5f;
        for (int k = 0; k < settings.shadowTries; k++)
        {
            double over = (slot + Mathf.Lerp(StretchFrom, StretchTo, U(slot, 1 + k))) * settings.shadowEverySeconds;
            if (Sun(over).y < least || !Clear(centre, over)) continue;
            Shores(RocPassing.AtSea(top, topHeight, Sun(over)), way, out float before, out float after);
            double reaches = over - (before + half) / settings.shadowSpeed, leaves = over + (after + half) / settings.shadowSpeed;
            double begins = reaches - settings.runIn / settings.shadowSpeed, ends = leaves + settings.runIn / settings.shadowSpeed;
            if (begins < 0.0 || Sun(begins).y < least || Sun(ends).y < least || Sun(over).y < least || !InTheSun(begins, ends)) continue;
            var sun = Sun(over);
            return new RocPassing
            {
                slot = slot,
                begins = begins,
                silent = reaches - settings.hushBefore,
                flat = reaches - settings.flatBefore,
                reaches = reaches,
                over = over,
                leaves = leaves,
                rises = leaves + settings.riseAfter,
                ends = ends,
                way = way,
                overAt = RocPassing.AtSea(top, topHeight, sun),
                speed = settings.shadowSpeed,
                span = settings.shadowSpan,
                birdHigh = settings.birdHigh,
                showsOver = settings.showsOver,
                beatTakes = settings.beatTakes,
                beatLift = settings.beatLift,
                rushWide = settings.rushWide,
                rushAhead = settings.rushAhead,
                rushBehind = settings.rushBehind,
                sun = Sun,
            };
        }
        return null;
    }

    void Shores(Vector2 through, Vector2 way, out float before, out float after)
    {
        var side = new Vector2(-way.y, way.x);
        float half = settings.shadowSpan * 0.5f;
        before = after = 0f;
        for (float s = 0f; s <= reach * 2f; s += 5f)
            for (float across = -half; across <= half; across += half / 3f)
            {
                if (height(through - way * s + side * across) > 0f) before = s;
                if (height(through + way * s + side * across) > 0f) after = s;
            }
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
        using var exact = PlansAway.AtOnce();
        var m = WeatherAhead.At(worldSeed, at, world, pace, hourShift, latitude, systems);
        var l = m.local.Seen;
        return l.storm <= 0.01f && l.overcast <= settings.clearOvercast && l.humidity <= settings.clearHumidity && Mathf.Max(l.mid, Mathf.Max(l.stratus, l.rainSheet)) <= settings.clearSheet && m.fog <= 0.05f;
    }
}
