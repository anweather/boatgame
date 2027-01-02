using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

// The roads the great whales swim (#1502), fixed by the seed: a road between every two rows and every two columns of the islands' squares, so a crossing from an island to its neighbour meets one about half way, bent to the widest water between the islands it passes. A row's road goes round the world and over its seam; a column's runs to the far north and back. A group swims at one pace, one day's swim behind the place of the group ahead, so whatever passes a place passes it at the same hours every day, and a crew can learn them; which places in that line are filled, and by whom, is the seed's. Nothing is rolled and nothing is kept but the bends already worked out.
public sealed class WhaleRoads
{
    public const float Pace = 2f, Widest = 2700f, Held = 0.7f, Clear = 350f;
    public const int Bends = 6;
    const int Columns = World.SquaresAround, Rows = World.SquaresNorthSouth - 1, ColumnEdges = Rows - 1;
    const float Step = 300f, Enough = 1500f, Keeps = 0.12f;

    readonly int seed;
    readonly double daySeconds;
    readonly ConcurrentDictionary<long, Vector2> bends = new();
    readonly object bending = new();
    readonly List<IslandPlan> islands = new();
    readonly int sources;

    public WhaleRoads(int seed, double daySeconds)
    {
        this.seed = seed;
        this.daySeconds = daySeconds;
        sources = IslandPlan.Sources;
    }

    public int Seed => seed;

    public bool Like(WhaleRoads other) => seed == other.seed && daySeconds == other.daySeconds;

    public WhaleRoads AsTheLandIs => sources == IslandPlan.Sources ? this : new WhaleRoads(seed, daySeconds);

    static int EdgesOf(int road) => road < Rows ? Columns : 2 * ColumnEdges;

    public int PlacesOn(int road) => Mathf.Max(1, Mathf.RoundToInt((float)(EdgesOf(road) * World.Square / (Pace * daySeconds))));

    public double EdgesASecond(int road) => EdgesOf(road) / (PlacesOn(road) * daySeconds);

    public Vector2 Bend(int road, long n)
    {
        int all = EdgesOf(road) * Bends;
        long rounds = (long)System.Math.Floor(n / (double)all);
        int at = (int)(n - rounds * all);
        long key = road * 100000L + at;
        if (!bends.TryGetValue(key, out var place))
            lock (bending)
                if (!bends.TryGetValue(key, out place)) bends[key] = place = Found(road, at);
        return road < Rows ? new Vector2(place.x + rounds * World.Around, place.y) : place;
    }

    Vector2 Found(int road, int at)
    {
        Vector2 on, aside;
        if (road < Rows)
        {
            on = new Vector2(World.West + at * World.Square / Bends, World.South + (road + 1) * World.Square);
            aside = Vector2.up;
        }
        else
        {
            int up = at <= ColumnEdges * Bends ? at : 2 * ColumnEdges * Bends - at;
            on = new Vector2(World.West + (road - Rows) * World.Square, World.South + World.Square + up * World.Square / Bends);
            aside = Vector2.right;
        }
        IslandPlan.NearInWorld(seed, on, Widest + Enough, islands);
        float best = float.NegativeInfinity, off = 0f, lean = (Seeded.Unit(seed, road, 5) - 0.5f) * 2f * Step;
        for (int k = -(int)(Widest / Step); k <= (int)(Widest / Step); k++)
        {
            float o = Mathf.Clamp(k * Step + lean, -Widest, Widest);
            var p = on + aside * o;
            float open = Enough;
            foreach (var isle in islands) open = Mathf.Min(open, (isle.centre - p).magnitude - isle.half);
            float worth = (open < Clear * 2f ? open * 4f - Clear * 6f : open) - Keeps * Mathf.Abs(o);
            if (worth <= best) continue;
            best = worth;
            off = o;
        }
        return on + aside * off;
    }

    public Vector2 At(int road, double edges)
    {
        double n = edges * Bends, whole = System.Math.Floor(n);
        long k = (long)whole;
        float t = (float)(n - whole), t2 = t * t, t3 = t2 * t;
        Vector2 a = Bend(road, k - 1), b = Bend(road, k), c = Bend(road, k + 1), d = Bend(road, k + 2);
        return b * ((3f * t3 - 6f * t2 + 4f) / 6f) + a * ((1f - t) * (1f - t) * (1f - t) / 6f) + c * ((-3f * t3 + 3f * t2 + 3f * t + 1f) / 6f) + d * (t3 / 6f);
    }

    public double EdgesAt(int road, int place, double world)
    {
        double pace = EdgesASecond(road), from = Seeded.Unit(seed, road, 6) * EdgesOf(road);
        return from + (Backward(road) ? -1.0 : 1.0) * (world + place * daySeconds) * pace;
    }

    public bool Backward(int road) => road < Rows && Seeded.Unit(seed, road, 7) < 0.5f;

    public Vector2 PlaceAt(int road, int place, double world) => At(road, EdgesAt(road, place, world));

    public bool Filled(int road, int place) => Seeded.Unit(seed, road, place, 8) < Held;

    public WhaleGroup Group(int road, int place) => new WhaleGroup(this, road, place);

    public void Near(Vector2 xz, float within, double world, List<WhaleGroup> into)
    {
        into.Clear();
        float reach = within + Widest + 1f;
        for (int r = 0; r < Rows; r++)
            if (Mathf.Abs(World.South + (r + 1) * World.Square - xz.y) <= reach) Gather(r, (xz.x - World.West) / World.Square, within / World.Square + 1f, xz, within, world, into);
        for (int c = 0; c < Columns; c++)
        {
            if (Mathf.Abs(World.Toward(xz.x, World.West + c * World.Square)) > reach) continue;
            float up = (xz.y - World.South) / World.Square - 1f, wide = within / World.Square + 1f;
            Gather(Rows + c, up, wide, xz, within, world, into);
            Gather(Rows + c, 2f * ColumnEdges - up, wide, xz, within, world, into);
        }
    }

    public void Ahead(List<WhaleGroup> groups, double world, double seconds)
    {
        foreach (var g in groups)
            for (double t = 0.0; t <= seconds; t += AheadStep) PlaceAt(g.road, g.place, world + t);
    }

    const double AheadStep = 20.0;

    void Gather(int road, float middle, float wide, Vector2 xz, float within, double world, List<WhaleGroup> into)
    {
        int places = PlacesOn(road), edges = EdgesOf(road);
        double apart = edges / (double)places, first = EdgesAt(road, 0, world), way = Backward(road) ? -1.0 : 1.0;
        long k0 = (long)System.Math.Ceiling(way > 0.0 ? (middle - wide - first) / apart : (first - middle - wide) / apart), k1 = k0 + (long)System.Math.Ceiling(2.0 * wide / apart) + 1;
        for (long k = k0; k <= k1; k++)
        {
            int place = (int)(((k % places) + places) % places);
            if (!Filled(road, place) || World.Distance(PlaceAt(road, place, world), xz) > within) continue;
            if (into.Exists(g => g.road == road && g.place == place)) continue;
            into.Add(Group(road, place));
        }
    }

    public (int road, Vector2 at) Nearest(Vector2 xz)
    {
        int best = 0;
        var on = Vector2.zero;
        float least = float.PositiveInfinity;
        void Look(int road, float middle)
        {
            for (float e = middle - 1.2f; e <= middle + 1.2f; e += 0.05f)
            {
                var p = At(road, e);
                float off = World.Distance(p, xz);
                if (off < least) (least, best, on) = (off, road, World.Near(p, xz));
            }
        }
        for (int r = 0; r < Rows; r++)
            if (Mathf.Abs(World.South + (r + 1) * World.Square - xz.y) < World.Square) Look(r, (xz.x - World.West) / World.Square);
        for (int c = 0; c < Columns; c++)
            if (Mathf.Abs(World.Toward(xz.x, World.West + c * World.Square)) < World.Square) Look(Rows + c, (xz.y - World.South) / World.Square - 1f);
        return (best, on);
    }

    public float HourAt(Vector2 xz, int road, double world, PaceSettings pace)
    {
        double best = double.PositiveInfinity, at = world;
        for (int place = 0; place < PlacesOn(road); place++)
        {
            float off = World.Distance(PlaceAt(road, place, world), xz);
            if (off >= best) continue;
            best = off;
            at = world;
            var toward = World.Offset(PlaceAt(road, place, world), xz);
            var going = World.Offset(PlaceAt(road, place, world), PlaceAt(road, place, world + 1.0));
            at += Vector2.Dot(toward, going) / Mathf.Max(going.sqrMagnitude, 1e-4f);
        }
        return pace.HourAt(at, 0f, xz);
    }
}
