using System.Collections.Generic;
using UnityEngine;

// A settlement as its people know it (D50, K31): its name, its voice, where it lies in the world (its sky's hours are read there), how many live there, the places in it a person gives directions by and works at (the market, the quay, the great building, the shops by their signs, the works, the fields, the quarters), each in its zone of the plan, its streets with their points, its homes, and the other islands round it with where they lie. A home may hand over its household as it is (TalkMember: each one's age, job and trade, and their name where it is known), as the two villages' plans do (#1556, #1724); a town may bring its people's own numbers (habits, standing) and how near its ways must lie to meet (waysMeetWithin; 0 the talk's own joins). Plain data the game (or the tool, from the island maker's plan) fills; the talk knows nothing else of the world.
public enum TalkSpotKind
{
    Market,
    Quay,
    Great,
    Yard,
    Well,
    Gate,
    Inn,
    Sacred,
    Shop,
    Works,
    Store,
    Quarter,
    Field,
}

public enum TalkZone
{
    None,
    Waterfront,
    Market,
    Craft,
    Dwelling,
    Civic,
    Store,
    Garden,
}

public sealed class TalkSpot
{
    public TalkSpotKind kind;
    public TalkZone zone;
    public string name, owner, trade, building;
    public Vector2 at, door, front;

    public string TalkSaid(CityVoice v) => kind == TalkSpotKind.Shop || kind == TalkSpotKind.Works || kind == TalkSpotKind.Store || kind == TalkSpotKind.Quarter || kind == TalkSpotKind.Field ? name : v.Place(Key(kind));

    public static string Key(TalkSpotKind k) => k.ToString().ToLowerInvariant();
}

public sealed class TalkStreet
{
    public string name, word;
    public int rank;
    public float half = 3f;
    public readonly List<Vector2> points = new();
    public readonly List<float> heights = new();

    public string TalkSaid => name ?? word;

    public float Distance(Vector2 p)
    {
        float best = float.PositiveInfinity;
        for (int k = 1; k < points.Count; k++) best = Mathf.Min(best, Segment(p, points[k - 1], points[k]));
        if (points.Count == 1) best = (p - points[0]).magnitude;
        return best;
    }

    public static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = ab.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return (p - (a + ab * t)).magnitude;
    }
}

public readonly struct TalkMember
{
    public readonly AgeBand age;
    public readonly Job job;
    public readonly string trade, name;

    public TalkMember(AgeBand age, Job job, string trade, string name = null)
    {
        this.name = name;
        this.age = age;
        this.job = job;
        this.trade = trade;
    }
}

public sealed class TalkHome
{
    public Vector2 at, door, front;
    public string quarter, street;
    public bool poor, byYard;
    public int dwellers, flat;
    public TalkZone zone = TalkZone.Dwelling;
    public TalkMember[] household;
    public TalkThing craft;
}

public sealed class TalkNeighbour
{
    public int place;
    public string name;
    public Vector2 offset;
    public bool peopled;

    public float Km => offset.magnitude / 1000f;

    public float Bearing => Mathf.Repeat(Mathf.Atan2(offset.x, offset.y) * Mathf.Rad2Deg, 360f);
}

public enum NewsKind
{
    Short,
    Plenty,
}

public sealed class TalkNews
{
    public NewsKind kind;
    public string good;
    public int place;
}

public sealed class TalkTown
{
    public int seed, place, people;
    public Vector2 centre = World.HomeCentre;
    public string name, voice, cast;
    public string[] calls;
    public SettlementKind kind;
    public readonly List<TalkSpot> spots = new();
    public readonly List<TalkStreet> streets = new();
    public readonly List<TalkHome> homes = new();
    public readonly List<(Vector2 at, float y)> floors = new();
    public readonly List<TalkNeighbour> neighbours = new();
    public readonly Dictionary<int, string> names = new();
    public TownGround ground;
    public PeopleSettings habits;
    public CrowdSettings standing;
    public float waysMeetWithin;

    public CityVoice CityVoice => global::CityVoice.Of(voice);

    public string NameOf(int place) => place == this.place ? name : names.TryGetValue(place, out var n) ? n : neighbours.Find(x => x.place == place)?.name ?? "the island over there";

    public TalkSpot Spot(TalkSpotKind kind) => spots.Find(s => s.kind == kind);

    public TalkSpot NearestSpot(Vector2 p, float within = float.PositiveInfinity, System.Predicate<TalkSpot> fits = null)
    {
        TalkSpot best = null;
        float d = within;
        foreach (var s in spots)
        {
            if (s.kind == TalkSpotKind.Quarter || s.kind == TalkSpotKind.Field || fits != null && !fits(s)) continue;
            float e = (s.at - p).magnitude;
            if (e < d)
            {
                d = e;
                best = s;
            }
        }
        return best;
    }

    public TalkStreet NearestStreet(Vector2 p, bool named = false)
    {
        TalkStreet best = null;
        float d = float.PositiveInfinity;
        foreach (var s in streets)
        {
            if (named && s.name == null) continue;
            float e = s.Distance(p);
            if (e < d)
            {
                d = e;
                best = s;
            }
        }
        return best;
    }

    public string QuarterAt(Vector2 p)
    {
        TalkSpot best = null;
        float d = float.PositiveInfinity;
        foreach (var s in spots)
        {
            if (s.kind != TalkSpotKind.Quarter) continue;
            float e = (s.at - p).magnitude;
            if (e < d)
            {
                d = e;
                best = s;
            }
        }
        return best?.name ?? name;
    }
}
