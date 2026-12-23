using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where and when a unicorn's tracks glow (K45; the user, 2026-12-22): on a lantern moss island strange enough with a tarn or a stream, one night in every three, the one fixed by the seed and the island, from an hour after dark (D2). Its way is found over the island's own ground: out of the trees, down to the water, along its edge, up over the highest ground it can reach that has trees beyond, and into them, passing the island's draw (D28) when that is no great way round. The unicorn is nowhere: only its prints are.
public sealed class UnicornIsland
{
    public const int Salt = 1635;
    public const float Cell = 3f, Steepest = 0.65f, TreesFrom = 45f, TreesTo = 170f, DrawClear = 1.5f, OnItsOwnWay = 7f, BareAround = 20f, MostAgain = 0.12f;
    static readonly float[] ClimbWithin = { 260f, 160f, 90f };
    const int Near = 8, CornerPasses = 3;

    public readonly int worldSeed, key;
    public readonly Vector2 centre;
    readonly LegendGround ground;
    readonly LegendSettings settings;
    readonly PaceSettings pace;
    readonly float hourShift, latitude, drawRadius;
    readonly Vector2? draw;
    readonly List<int> banks = new(), trees = new();
    readonly Dictionary<long, HoofTrack> known = new();

    public static bool Has(PlacedIsland p, SiteGrant grant, LegendSettings settings) =>
        grant != SiteGrant.City && p.recipe.biome.id == "glowmoss" && p.recipe.strangeness >= settings.tracksStrangeFrom;

    public UnicornIsland(int worldSeed, int key, Vector2 centre, LegendGround ground, IslandSite draw, PaceSettings pace, float hourShift, LegendSettings settings)
    {
        this.worldSeed = worldSeed;
        this.key = key;
        this.centre = centre;
        this.ground = ground;
        this.pace = pace;
        this.hourShift = hourShift;
        this.settings = settings;
        this.draw = draw?.at;
        drawRadius = draw != null ? draw.type.radius * DrawClear + 4f : 0f;
        latitude = Warmth.Latitude(centre.y);
        for (int c = 0; c < ground.Cells; c++)
        {
            if (!ground.Open(c)) continue;
            if (ground.Bank(c)) banks.Add(c);
            else if (ground.GroundOf(c) != IslandGround.High && ground.HeightOf(c) > 2f) trees.Add(c);
        }
    }

    public bool HasWater => banks.Count > 0;

    float U(long night, int k) => Seeded.Unit(unchecked(worldSeed * 7919 + Salt), key, (int)night, k);

    public long NightOf(double world) => (long)System.Math.Floor(pace.DaysAt(world, hourShift, centre) - 0.5);

    public bool Drinks(long night)
    {
        long block = (long)System.Math.Floor(night / (double)settings.nightsBetween);
        return night - block * settings.nightsBetween == Mathf.Min(settings.nightsBetween - 1, Mathf.FloorToInt(U(block, 9000) * settings.nightsBetween));
    }

    public float SunUp(double world) => Mathf.Asin(Mathf.Clamp(Sky.SunDirection(pace.HourAt(world, hourShift, centre), latitude).y, -1f, 1f)) * Mathf.Rad2Deg;

    public float DarkHour
    {
        get
        {
            for (float h = 12f; h < 24f; h += 0.05f)
                if (Mathf.Asin(Sky.SunDirection(h, latitude).y) * Mathf.Rad2Deg <= settings.darkSun) return h;
            return 24f;
        }
    }

    public double BeginsAt(long night) => (night + (DarkHour + settings.hoursAfterDark) / 24.0 - pace.DaysAt(0.0, hourShift, centre)) * pace.DaySeconds;

    public float Shown(double world) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-2f, settings.darkSun, SunUp(world)));

    public float Glow(in HoofPrint print, double world) => print.Glow(world, settings.glowSeconds) * Shown(world);

    public HoofTrack Now(double world)
    {
        long night = NightOf(world);
        var t = On(night);
        return t != null && world >= t.begins && world < t.ends ? t : null;
    }

    public HoofTrack On(long night)
    {
        if (!HasWater || !Drinks(night) || BeginsAt(night) < 0.0) return null;
        lock (known)
        {
            if (known.TryGetValue(night, out var t)) return t;
            if (known.Count > 8) known.Clear();
            return known[night] = Find(night);
        }
    }

    HoofTrack Find(long night)
    {
        for (int k = 0; k < settings.trackTries; k++)
        {
            var t = Way(night, 10 + k * Near, ClimbWithin[k * ClimbWithin.Length / settings.trackTries]);
            if (t == null) continue;
            t.night = night;
            t.begins = BeginsAt(night);
            t.Lay(ground, settings);
            return t;
        }
        return null;
    }

    int Pick(List<int> from, long night, int k) => from[Mathf.Min(from.Count - 1, (int)(U(night, k) * from.Count))];

    int Within(List<int> from, Vector2 of, float least, float most, long night, int k, System.Func<int, float> best = null)
    {
        int found = -1;
        float highest = float.MinValue;
        int start = Mathf.Min(from.Count - 1, (int)(U(night, k) * from.Count)), step = 1 + from.Count / 1500;
        for (int i = 0; i < from.Count; i += step)
        {
            int c = from[(start + i) % from.Count];
            float d = (ground.At(c) - of).magnitude;
            if (d < least || d > most) continue;
            if (best == null) return c;
            float v = best(c);
            if (v <= highest) continue;
            highest = v;
            found = c;
        }
        return found;
    }

    HoofTrack Way(long night, int k, float climbWithin)
    {
        var drinks = ground.At(Pick(banks, night, k));
        int along = Within(banks, drinks, settings.alongWater * 0.6f, settings.alongWater * 1.4f, night, k + 1);
        int from = trees.Count > 0 ? Within(trees, drinks, TreesFrom, TreesTo, night, k + 2) : -1;
        if (along < 0 || from < 0) return null;
        var leaves = ground.At(along);
        var (high, to) = OverIntoTheTrees(leaves, climbWithin, night, k);
        if (high < 0) return null;
        var over = ground.At(high);
        var down = ground.Route(ground.At(from), drinks);
        var beside = ground.Route(drinks, leaves, float.MaxValue, true);
        var up = ground.Route(leaves, over);
        var away = ground.Route(over, ground.At(to));
        if (down == null || beside == null || up == null || away == null) return null;
        float besideLong = Length(beside);
        if (besideLong > settings.alongWater * 3f) return null;
        bool draws = false;
        if (draw.HasValue)
        {
            var by = PastTheDraw(over, ground.At(to));
            if (by != null && Length(by) <= Length(away) + (settings.drawDetour - 1f) * (Length(down) + besideLong + Length(up) + Length(away)))
            {
                away = by;
                draws = true;
            }
        }
        var line = new List<Vector2>();
        foreach (var part in new[] { down, beside, up, away })
        {
            var eased = ground.Eased(part);
            for (int i = line.Count == 0 ? 0 : 1; i < eased.Count; i++) line.Add(eased[i]);
        }
        var trail = new Trail(ground.Smoothed(line, CornerPasses));
        if (trail.length < settings.shortestTrack || trail.length > settings.longestTrack) return null;
        if (Again(trail) > MostAgain) return null;
        return new HoofTrack { trail = trail, drinksAt = Length(down), leavesWaterAt = Length(down) + besideLong, climbsTo = ground.HeightOf(high), passesTheDraw = draws || PassesTheDraw(trail) };
    }

    (int high, int to) OverIntoTheTrees(Vector2 leaves, float climbWithin, long night, int k)
    {
        var tried = new List<int>();
        int wooded = Within(trees, leaves, 40f, climbWithin, night, k + 3, ground.HeightOf);
        if (wooded >= 0) tried.Add(wooded);
        tried.AddRange(HighNear(leaves, climbWithin));
        var bare = new List<Vector2>();
        foreach (int high in tried.OrderByDescending(ground.HeightOf))
        {
            var over = ground.At(high);
            if (bare.Exists(b => (b - over).sqrMagnitude < BareAround * BareAround)) continue;
            var on = (over - leaves).normalized;
            int to = Within(trees, over, 40f, 140f, night, k + 4, c => Vector2.Dot((ground.At(c) - over).normalized, on));
            if (to >= 0) return (high, to);
            bare.Add(over);
        }
        return (-1, -1);
    }

    static float Again(Trail trail)
    {
        int again = 0, all = 0;
        for (float s = 0f; s < trail.length; s += 4f, all++)
            for (float back = 0f; back < s - OnItsOwnWay * 3f; back += 4f)
                if ((trail.At(s) - trail.At(back)).sqrMagnitude < OnItsOwnWay * OnItsOwnWay)
                {
                    again++;
                    break;
                }
        return again / (float)Mathf.Max(all, 1);
    }

    IEnumerable<int> HighNear(Vector2 at, float within)
    {
        int c = ground.CellAt(at), reach = Mathf.CeilToInt(within / ground.cell);
        for (int y = -reach; y <= reach; y += 4)
            for (int x = -reach; x <= reach; x += 4)
            {
                int cx = c % ground.n + x, cy = c / ground.n + y;
                if (cx < 0 || cy < 0 || cx >= ground.n || cy >= ground.n || x * x + y * y > reach * reach) continue;
                int o = cy * ground.n + cx;
                if (ground.Open(o)) yield return o;
            }
    }

    List<Vector2> PastTheDraw(Vector2 over, Vector2 to)
    {
        var side = over - draw.Value;
        int c = ground.NearestOpen(draw.Value + (side.sqrMagnitude > 1f ? side.normalized : Vector2.up) * drawRadius, 12f);
        if (c < 0) return null;
        var a = ground.Route(over, ground.At(c));
        var b = a == null ? null : ground.Route(ground.At(c), to);
        if (b == null) return null;
        for (int i = 1; i < b.Count; i++) a.Add(b[i]);
        return a;
    }

    bool PassesTheDraw(Trail trail)
    {
        if (!draw.HasValue) return false;
        foreach (var p in trail.points)
            if ((p - draw.Value).magnitude < drawRadius + 15f) return true;
        return false;
    }

    static float Length(List<Vector2> line)
    {
        float sum = 0f;
        for (int k = 1; k < line.Count; k++) sum += (line[k] - line[k - 1]).magnitude;
        return sum;
    }
}
