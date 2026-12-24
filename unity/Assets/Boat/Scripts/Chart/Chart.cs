using System.Collections.Generic;
using UnityEngine;

// The crew's chart (H10): what the crew has found and how well, kept once for the whole crew (every eye aboard adds to the same chart, in any order, to the same result) and saved. An island is charted side by side, each of its sixteen sides glimpsed from the deck, seen from aloft (the crow's nest, a hilltop, or close by), landed on or walked; the sea is known where it was sailed over; each boat's way is a line of her own, and so is each person's who is aboard none (ChartTrack, #1665), together never more than trackPointsMost points; a place's name is written once learned: heard from a person or read on a sign (NameLearned, which the talk calls), or its settlement visited; an island seen from afar, even landed on, is drawn nameless. The redraws are an event (Redrawn), and the sheet's knotted cord is tied a day's sail apart by the crew's slowest boat (Fleet). Places are kept unwrapped, near what the crew already knows (so two players a world's half apart are drawn where each sailed), so the chart runs on east and west until the crew has sailed round the world. Version goes up whenever what ChartSaved writes of it may have changed.
public enum Charted : byte
{
    Unseen,
    Glimpsed,
    Aloft,
    Landed,
    Walked,
}

public sealed class ChartedIsland
{
    public const int Sides = 16;

    public long key;
    public int x, y, half, top, width;
    public readonly Charted[] sides = new Charted[Sides];
    public bool named;

    public Charted Best
    {
        get
        {
            var best = Charted.Unseen;
            foreach (var s in sides)
                if (s > best) best = s;
            return best;
        }
    }

    public Vector2 Centre => new Vector2(x, y);
}

public struct ChartBox
{
    public float xMin, yMin, xMax, yMax;

    public float CentreX => (xMin + xMax) * 0.5f;

    public float CentreY => (yMin + yMax) * 0.5f;
}

public sealed class ChartPlace
{
    public int key, x, y;
    public bool city;
    public string name;
}

public readonly struct ChartSeen
{
    public readonly int x, y;
    public readonly SeenFar what;

    public ChartSeen(int x, int y, SeenFar what)
    {
        this.x = x;
        this.y = y;
        this.what = what;
    }
}

public sealed partial class Chart
{
    public readonly int worldSeed;
    public readonly ChartSettings settings;
    public readonly SortedDictionary<long, ChartedIsland> islands = new();
    public readonly HashSet<long> sea = new();
    public readonly List<ChartTrack> tracks = new();
    public readonly SortedDictionary<int, ChartPlace> visited = new();
    public readonly ChartSpan span = new();
    public bool whole;
    public float westMost = float.MaxValue, eastMost = float.MinValue;
    public int Version { get; private set; }

    float crewAt;
    bool sailedRound;
    AskBoat slowestBoat = AskBoat.Raft;

    public float crewX
    {
        get => crewAt;
        set
        {
            if (crewAt != value) Version++;
            crewAt = value;
        }
    }

    public bool round
    {
        get => sailedRound;
        set
        {
            if (sailedRound != value) Version++;
            sailedRound = value;
        }
    }

    public AskBoat slowest
    {
        get => slowestBoat;
        set
        {
            if (slowestBoat != value) Version++;
            slowestBoat = value;
        }
    }

    public readonly SortedDictionary<long, string> learned = new();

    public readonly SortedDictionary<long, ChartSeen> seen = new();

    public event System.Action<ChartRedraw> Redrawn;

    float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
    readonly List<IslandPlan> near = new();

    static readonly float[] sideX = new float[ChartedIsland.Sides], sideY = new float[ChartedIsland.Sides];

    static Chart()
    {
        for (int s = 0; s < ChartedIsland.Sides; s++)
        {
            double b = (s + 0.5) * 2.0 * System.Math.PI / ChartedIsland.Sides;
            sideX[s] = (float)System.Math.Sin(b);
            sideY[s] = (float)System.Math.Cos(b);
        }
    }

    public Chart(int worldSeed, ChartSettings settings = null)
    {
        this.worldSeed = worldSeed;
        this.settings = settings ?? ChartSettings.Default;
        crewX = World.HomeCentre.x;
    }

    public float Yardstick => WidthOf(IslandPlan.Home(worldSeed));

    public float DaySail => settings.pace.MetresASecond(slowest) * (float)settings.pace.DaySeconds;

    public void Fleet(AskBoat slowestBoat) => slowest = slowestBoat;

    internal void Redrew(ChartRedraw redraw) => Redrawn?.Invoke(redraw);

    public bool NameLearned(Vector2 where, string name)
    {
        if (whole || string.IsNullOrEmpty(name)) return false;
        var at = new Vector2(NearKnown(where.x), where.y);
        var plan = Under(at, settings.nameWithin);
        if (plan == null) return false;
        long key = KeyOf(plan.centre);
        if (learned.TryGetValue(key, out var had) && string.CompareOrdinal(had, name) <= 0) return true;
        learned[key] = name;
        Version++;
        if (islands.TryGetValue(key, out var island)) island.named = true;
        return true;
    }

    public string NameOf(ChartedIsland island) => learned.TryGetValue(island.key, out var name) ? name : ChartNames.Of(worldSeed, island.key);

    public string NameOf(ChartPlace place) => string.IsNullOrEmpty(place.name) ? ChartNames.Of(worldSeed, place.key) : place.name;

    public bool Known(out ChartBox box)
    {
        box = new ChartBox { xMin = minX, yMin = minY, xMax = maxX, yMax = maxY };
        return maxX >= minX;
    }

    public static int SideOf(Vector2 fromCentre)
    {
        int best = 0;
        float most = float.MinValue;
        for (int s = 0; s < ChartedIsland.Sides; s++)
        {
            float d = fromCentre.x * sideX[s] + fromCentre.y * sideY[s];
            if (d > most)
            {
                most = d;
                best = s;
            }
        }
        return best;
    }

    public static Vector2 SideWay(int side) => new Vector2(sideX[side], sideY[side]);

    Vector2 Unwrapped(Vector2 at)
    {
        var u = new Vector2(NearKnown(at.x), at.y);
        crewX = u.x;
        return u;
    }

    float NearKnown(float x)
    {
        float byCrew = World.Near(x, crewX);
        if (round || maxX < minX) return byCrew;
        float west = World.Near(x, minX), east = west + World.Around;
        float fromWest = OutsideKnown(west), fromEast = OutsideKnown(east);
        if (fromWest == fromEast) return byCrew;
        return fromWest < fromEast ? west : east;
    }

    float OutsideKnown(float x) => x < minX ? minX - x : x > maxX ? x - maxX : 0f;

    public void Look(Vector2 eye, float eyeHeight, float seeMetres)
    {
        if (whole) return;
        var at = Unwrapped(eye);
        float r = settings.curveRadius;
        float ownHorizon = Mathf.Sqrt(2f * r * Mathf.Max(eyeHeight, 0.1f));
        float range = Mathf.Min(seeMetres, ownHorizon + Mathf.Sqrt(2f * r * 400f));
        IslandPlan.Near(worldSeed, at, range, near);
        foreach (var plan in near)
        {
            float width = WidthOf(plan), top = TopOf(plan);
            var off = World.Offset(plan.centre, at);
            float d = Mathf.Max(0f, off.magnitude - width * 0.5f);
            if (d > ownHorizon + Mathf.Sqrt(2f * r * top) || d > seeMetres) continue;
            if (d > 0f && width / d < settings.narrowestNoticed) continue;
            bool aloft = d <= settings.closeMetres || (eyeHeight >= settings.aloftFrom && d <= settings.aloftMetres);
            var island = Island(plan, at);
            Raise(island, off, aloft ? settings.aloftFacing : settings.deckFacing, aloft ? Charted.Aloft : Charted.Glimpsed);
            if (aloft) Take(island);
        }
        Sea(at);
        Span();
    }

    public void Sailed(Vector2 where, string boat = ChartTrack.Unnamed, AskBoat kind = AskBoat.Raft)
    {
        if (whole) return;
        var at = Unwrapped(where);
        Sea(at);
        var track = TrackOf(boat, false) ?? NewTrack(boat, false);
        if (track.kind != kind) Version++;
        track.kind = kind;
        Went(track, at);
        Span();
    }

    public void Afoot(Vector2 where, string who)
    {
        if (whole) return;
        Went(TrackOf(who, true) ?? NewTrack(who, true), Unwrapped(where));
        Span();
    }

    public ChartTrack TrackOf(string of, bool afoot)
    {
        foreach (var track in tracks)
            if (track.afoot == afoot && track.of == of) return track;
        return null;
    }

    ChartTrack NewTrack(string of, bool afoot)
    {
        var track = new ChartTrack { of = of, afoot = afoot };
        tracks.Add(track);
        Version++;
        return track;
    }

    void Went(ChartTrack track, Vector2 at)
    {
        if (!track.Mark(at, settings, out var point)) return;
        Version++;
        Take(point.x, point.y, 0f);
        int points = 0;
        var longest = track;
        foreach (var t in tracks)
        {
            points += t.Points;
            if (t.Points > longest.Points) longest = t;
        }
        for (; points > settings.trackPointsMost; points--) longest.Straightened(settings.trackLongest);
    }

    public bool GiveUnnamed(string boat, AskBoat kind)
    {
        var old = TrackOf(ChartTrack.Unnamed, false);
        if (old == null || string.IsNullOrEmpty(boat)) return false;
        var hers = TrackOf(boat, false);
        if (hers != null)
        {
            old.legs.AddRange(hers.legs);
            tracks.Remove(hers);
        }
        old.of = boat;
        old.kind = kind;
        Version++;
        return true;
    }

    public int NumberOfHerKind(ChartTrack boat)
    {
        int n = 0;
        foreach (var track in tracks)
        {
            if (!track.afoot && track.kind == boat.kind) n++;
            if (track == boat) break;
        }
        return n;
    }

    public void Landed(Vector2 where)
    {
        if (whole) return;
        var at = Unwrapped(where);
        var plan = Under(at, settings.landedWithin);
        if (plan == null) return;
        var island = Island(plan, at);
        if (island.Best < Charted.Landed) KeepSoon.Ask("a new shore landed on");
        Raise(island, World.Offset(plan.centre, at), settings.landedFacing, Charted.Landed);
        Take(island);
        Sea(at);
        Span();
    }

    public void Walked(Vector2 where, float height)
    {
        if (whole) return;
        var at = Unwrapped(where);
        var plan = Under(at, settings.landedWithin);
        if (plan == null) return;
        var island = Island(plan, at);
        if (height >= settings.summitShare * plan.Extent.peak) Raise(island, Vector2.zero, 180f, Charted.Walked);
        else Raise(island, World.Offset(plan.centre, at), settings.walkedFacing, Charted.Walked);
        Take(island);
        Span();
    }

    public void Visited(ChartPlace place)
    {
        if (whole || visited.ContainsKey(place.key)) return;
        var at = Unwrapped(new Vector2(place.x, place.y));
        var kept = new ChartPlace { key = place.key, x = Mathf.RoundToInt(at.x), y = Mathf.RoundToInt(at.y), city = place.city, name = place.name };
        visited[place.key] = kept;
        Version++;
        var plan = Under(at, settings.landedWithin * 4f);
        if (plan != null)
        {
            var island = Island(plan, at);
            island.named = true;
            Take(island);
        }
        Take(kept.x, kept.y, 0f);
        Span();
    }

    public bool SeenFrom(Vector2 where, SeenFar what)
    {
        if (whole) return false;
        var at = new Vector2(NearKnown(where.x), where.y);
        if (what is (SeenFar.Smoke or SeenFar.Isle) && Under(at, settings.nameWithin) is { } plan)
        {
            var island = Island(plan, at);
            if (island.Best == Charted.Unseen) Raise(island, World.Offset(plan.centre, new Vector2(crewX, at.y)), settings.deckFacing, Charted.Glimpsed);
        }
        var mark = new ChartSeen(Mathf.RoundToInt(at.x), Mathf.RoundToInt(at.y), what);
        bool added = seen.TryAdd(KeyOf(where), mark);
        if (added) Version++;
        Take(mark.x, mark.y, 0f);
        Span();
        return added;
    }

    public void Advance(float seconds) => span.Advance(seconds, settings);

    IslandPlan Under(Vector2 at, float within)
    {
        IslandPlan.Near(worldSeed, at, within, near);
        IslandPlan best = null;
        float nearest = float.MaxValue;
        foreach (var plan in near)
        {
            float d = OffShore(plan, at);
            if (d < nearest)
            {
                nearest = d;
                best = plan;
            }
        }
        return nearest <= within ? best : null;
    }

    float OffShore(IslandPlan plan, Vector2 at)
    {
        var e = plan.Extent;
        float round = World.Distance(plan.centre, at) - WidthOf(plan) * 0.5f;
        var from = World.Offset(e.centre, at);
        float along = e.Local(e.centre + from).magnitude;
        return along <= e.ShoreRadius ? Mathf.Min(round, 0f) : Mathf.Min(round, from.magnitude * (1f - e.ShoreRadius / along));
    }

    public bool LandedOn(Vector2 where, out long key)
    {
        var plan = Under(Unwrapped(where), settings.landedWithin);
        key = plan != null ? KeyOf(plan.centre) : 0L;
        return plan != null && islands.ContainsKey(key);
    }

    public float WidthOf(IslandPlan plan)
    {
        var e = plan.Extent;
        return 2f * (e.radius > 0f ? e.radius : e.reefAt) * Mathf.Sqrt(e.stretch);
    }

    public float TopOf(IslandPlan plan) => Mathf.Max(plan.Extent.peak, 0f) + (plan.palms > 0f ? settings.trees : 0f);

    public static long KeyOf(Vector2 centre) => ((long)Mathf.RoundToInt(World.Wrap(centre.x) / 10f) << 32) ^ (uint)Mathf.RoundToInt(centre.y / 10f);

    public static Vector2 CentreOf(long key) => new Vector2((int)(key >> 32) * 10f, (int)(uint)key * 10f);

    ChartedIsland Island(IslandPlan plan, Vector2 near)
    {
        long key = KeyOf(plan.centre);
        if (islands.TryGetValue(key, out var known)) return known;
        var centre = new Vector2(World.Near(plan.centre.x, near.x), plan.centre.y);
        var island = new ChartedIsland
        {
            key = key,
            x = Mathf.RoundToInt(centre.x),
            y = Mathf.RoundToInt(centre.y),
            half = Mathf.CeilToInt(plan.half),
            top = Mathf.RoundToInt(TopOf(plan)),
            width = Mathf.RoundToInt(WidthOf(plan)),
            named = learned.ContainsKey(key),
        };
        islands[key] = island;
        Version++;
        return island;
    }

    void Raise(ChartedIsland island, Vector2 toward, float facing, Charted level)
    {
        float least = Mathf.Cos(facing * Mathf.Deg2Rad);
        float length = toward.magnitude;
        for (int s = 0; s < ChartedIsland.Sides; s++)
        {
            if (island.sides[s] >= level) continue;
            if (facing < 180f && length > 0f && (toward.x * sideX[s] + toward.y * sideY[s]) / length < least) continue;
            island.sides[s] = level;
            Version++;
        }
    }

    void Sea(Vector2 at)
    {
        float cell = settings.seaCell, reach = settings.seaSeenMetres;
        int i0 = Mathf.FloorToInt((at.x - reach) / cell), i1 = Mathf.FloorToInt((at.x + reach) / cell);
        int j0 = Mathf.FloorToInt((Mathf.Max(at.y - reach, World.South)) / cell), j1 = Mathf.FloorToInt((Mathf.Min(at.y + reach, World.North - 0.01f)) / cell);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                float dx = (i + 0.5f) * cell - at.x, dy = (j + 0.5f) * cell - at.y;
                if (dx * dx + dy * dy > reach * reach) continue;
                if (!sea.Add(CellKey(i, j))) continue;
                Version++;
                Take((i + 0.5f) * cell, (j + 0.5f) * cell, cell * 0.5f);
            }
    }

    public static long CellKey(int i, int j) => ((long)i << 32) ^ (uint)j;

    public static Vector2Int CellOf(long key) => new Vector2Int((int)(key >> 32), (int)(uint)key);

    void Take(ChartedIsland island) => Take(island.x, island.y, island.half);

    void Take(float x, float y, float half)
    {
        minX = Mathf.Min(minX, x - half);
        maxX = Mathf.Max(maxX, x + half);
        minY = Mathf.Min(minY, y - half);
        maxY = Mathf.Max(maxY, y + half);
        westMost = Mathf.Min(westMost, x);
        eastMost = Mathf.Max(eastMost, x);
        if (eastMost - westMost >= World.Around) round = true;
    }

    public void Span()
    {
        var was = (span.step, span.joined, span.redraws);
        span.Fit(this);
        if (was != (span.step, span.joined, span.redraws)) Version++;
    }

    public void Recount()
    {
        minX = minY = westMost = float.MaxValue;
        maxX = maxY = eastMost = float.MinValue;
        bool wasRound = round;
        foreach (var k in sea)
        {
            var c = CellOf(k);
            Take((c.x + 0.5f) * settings.seaCell, (c.y + 0.5f) * settings.seaCell, settings.seaCell * 0.5f);
        }
        foreach (var track in tracks)
            foreach (var leg in track.legs)
                foreach (var t in leg) Take(t.x, t.y, 0f);
        foreach (var i in islands.Values)
            if (i.Best >= Charted.Aloft || Settled(i)) Take(i);
        foreach (var p in visited.Values) Take(p.x, p.y, 0f);
        foreach (var s in seen.Values) Take(s.x, s.y, 0f);
        round |= wasRound;
    }

    public bool Settled(ChartedIsland island)
    {
        foreach (var p in visited.Values)
            if (Mathf.Abs(p.x - island.x) < island.half && Mathf.Abs(p.y - island.y) < island.half) return true;
        return false;
    }

    public static Chart Whole(int worldSeed, ChartSettings settings = null, IEnumerable<ChartPlace> places = null)
    {
        var chart = new Chart(worldSeed, settings);
        var found = new List<IslandPlan>();
        var home = World.HomeCentre;
        for (int j = -World.SquaresNorthSouth / 2; j <= World.SquaresNorthSouth / 2; j++)
            for (int i = -World.SquaresAround / 2; i < World.SquaresAround / 2; i++)
            {
                var middle = new Vector2(World.Near(i * IslandPlan.Square, home.x), j * IslandPlan.Square);
                IslandPlan.Near(worldSeed, middle, IslandPlan.Square * 0.75f, found);
                foreach (var plan in found)
                {
                    if (chart.islands.ContainsKey(KeyOf(plan.centre))) continue;
                    var island = chart.Island(plan, home);
                    chart.Take(island);
                    for (int s = 0; s < ChartedIsland.Sides; s++) island.sides[s] = Charted.Walked;
                    island.named = true;
                }
            }
        if (places != null)
            foreach (var p in places) chart.visited[p.key] = new ChartPlace { key = p.key, x = Mathf.RoundToInt(World.Near(p.x, home.x)), y = p.y, city = p.city, name = p.name };
        chart.whole = chart.round = true;
        chart.Take(home.x - World.Half, World.South, 0f);
        chart.Take(home.x + World.Half, World.North, 0f);
        chart.Span();
        chart.span.Settle();
        return chart;
    }

    public static Chart Shown(Chart chart, ref Chart unlocked, IEnumerable<ChartPlace> places = null)
    {
        if (!chart.settings.wholeChartUnlocked) return chart;
        return unlocked ??= Whole(chart.worldSeed, chart.settings, places);
    }
}
