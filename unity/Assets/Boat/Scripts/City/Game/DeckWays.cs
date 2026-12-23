using System.Collections.Generic;
using UnityEngine;

// The ways the village's people walk aboard the ship that carries them (#1631), in her own frame: the shortest way between two places on her decks by the player's own walking (ShipWalk: her decks, stairs, walls, rails and masts), round what lies on her decks (Lumber, read off her own look) and round whoever sits in the way, with its corners taken off. Worked out once on a worker for every place in CarryPlan.
public sealed class DeckWays
{
    public const float Cell = 0.2f, SittersCost = 6f;
    const int Most = 60000;

    public static readonly (ShipPlan.Deck deck, ShipPlan.Box box)[] Lumber =
    {
        (ShipPlan.Deck.Main, new(-3f, 0.2f, -1.9f, 1.95f)), (ShipPlan.Deck.Main, new(-0.6f, 1.35f, 0.6f, 2.45f)), (ShipPlan.Deck.Main, new(-3.3f, -0.85f, -2.55f, 0f)), (ShipPlan.Deck.Main, new(-3.3f, -3.85f, -2.6f, -2f)),
        (ShipPlan.Deck.Main, new(1.95f, -4.3f, 3.3f, -3.3f)), (ShipPlan.Deck.Main, new(2.15f, -3.2f, 3.3f, -1.85f)), (ShipPlan.Deck.Main, new(2.4f, -1.05f, 3.3f, -0.25f)), (ShipPlan.Deck.Main, new(2.25f, 0.25f, 3.3f, 0.95f)), (ShipPlan.Deck.Main, new(2.35f, 3.25f, 3.3f, 3.95f)),
        (ShipPlan.Deck.Main, new(0.55f, 2.6f, 1.35f, 3.4f)), (ShipPlan.Deck.Main, new(-3.3f, 3.1f, -2f, 4.15f)), (ShipPlan.Deck.Main, new(-0.6f, 0.15f, 0.6f, 1.35f)), (ShipPlan.Deck.Main, new(-0.6f, -5.85f, 0.6f, -4.7f)), (ShipPlan.Deck.Main, new(-0.65f, 5.95f, 0.65f, 7.35f)),
        (ShipPlan.Deck.Main, new(0.8f, 4.95f, 1.1f, 5.25f)), (ShipPlan.Deck.Main, new(-1.1f, 4.95f, -0.8f, 5.25f)), (ShipPlan.Deck.Main, new(-0.6f, -12.45f, 0.6f, -10.35f)),
        (ShipPlan.Deck.Wheel, new(-1.65f, -9.45f, -0.35f, -9f)), (ShipPlan.Deck.Wheel, new(-1f, -12.1f, -0.2f, -11.5f)), (ShipPlan.Deck.Wheel, new(-1.65f, -13f, -1.1f, -12.4f)), (ShipPlan.Deck.Wheel, new(-0.55f, -11.2f, 0.5f, -10.65f)), (ShipPlan.Deck.Wheel, new(0.15f, -11f, 1.3f, -10.15f)),
        (ShipPlan.Deck.Fore, new(-1.9f, 10.35f, -0.35f, 10.75f)), (ShipPlan.Deck.Fore, new(-2.3f, 8.55f, -0.95f, 9f)), (ShipPlan.Deck.Fore, new(1.1f, 10.65f, 2f, 11.3f)),
        (ShipPlan.Deck.Lower, new(-0.45f, -6.95f, 0.45f, -4.8f)), (ShipPlan.Deck.Lower, new(1.2f, -8.45f, 2.8f, -7.1f)), (ShipPlan.Deck.Lower, new(-0.85f, -7.8f, 0.85f, -7f)), (ShipPlan.Deck.Lower, new(-0.85f, 2.15f, 0.85f, 2.65f)), (ShipPlan.Deck.Lower, new(-0.85f, 4.65f, 0.85f, 5.15f)),
    };

    struct At
    {
        public int from;
        public Vector3 feet;
        public float cost;
    }

    readonly List<Vector3> sitters;
    readonly Dictionary<(Vector3, Vector3), Vector3[]> known = new();

    public DeckWays(IEnumerable<Vector3> sitters = null) => this.sitters = new List<Vector3>(sitters ?? new Vector3[0]);

    public static ShipPlan.Deck DeckAt(float y) => y < ShipPlan.MainDeck - 1.4f ? ShipPlan.Deck.Lower : y < ShipPlan.MainDeck + 1f ? ShipPlan.Deck.Main : y < ShipPlan.WheelDeck - 0.3f ? ShipPlan.Deck.Fore : ShipPlan.Deck.Wheel;

    public static bool InLumber(Vector3 feet, float round)
    {
        var deck = DeckAt(feet.y);
        foreach (var (on, b) in Lumber)
            if (on == deck && feet.x > b.xMin - round && feet.x < b.xMax + round && feet.z > b.zMin - round && feet.z < b.zMax + round) return true;
        return false;
    }

    static bool OnAStair(Vector3 feet)
    {
        foreach (var s in ShipPlan.Stairs)
            if (ShipWalk.OnStair(s, feet.x, feet.z, out float y) && Mathf.Abs(y - feet.y) < 0.1f) return true;
        return false;
    }

    public static bool Free(Vector3 feet, float round = 0.12f) => ShipWalk.SurfaceAt(feet, out _) && !ShipWalk.Blocked(feet, out _) && (OnAStair(feet) || !InLumber(feet, round));

    float Beside(Vector3 feet, Vector3 a, Vector3 b)
    {
        float cost = 0f;
        foreach (var s in sitters)
        {
            if (Mathf.Abs(s.y - feet.y) > 0.6f || Flat(s - a) < 0.3f || Flat(s - b) < 0.3f) continue;
            float d = Flat(s - feet);
            if (d < 0.5f) cost += SittersCost * (1f - d / 0.5f);
        }
        return cost;
    }

    static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;

    static (int, int, int) Key(Vector3 p) => (Mathf.RoundToInt(p.x / Cell), Mathf.RoundToInt(p.z / Cell), Mathf.RoundToInt(p.y / 0.7f));

    static Vector3 Entered(Vector3 seat)
    {
        if (Free(seat)) return seat;
        var best = seat;
        float least = float.PositiveInfinity;
        for (float r = 0.2f; r <= 1.2f && float.IsPositiveInfinity(least); r += 0.1f)
            for (int k = 0; k < 24; k++)
            {
                float a = k * Mathf.PI / 12f;
                var p = seat + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * r;
                if (!ShipWalk.SurfaceAt(p, out float y)) continue;
                p.y = y;
                if (!Free(p) || Mathf.Abs(p.x) + r * 0.1f >= least) continue;
                least = Mathf.Abs(p.x) + r * 0.1f;
                best = p;
            }
        return best;
    }

    public Vector3[] Way(Vector3 from, Vector3 to)
    {
        lock (known)
            if (known.TryGetValue((from, to), out var had)) return had;
        var made = Found(from, to);
        lock (known) known[(from, to)] = made;
        return made;
    }

    Vector3[] Found(Vector3 from, Vector3 to)
    {
        Vector3 a = Entered(from), b = Entered(to);
        var got = Searched(a, b);
        if (got == null) return null;
        var way = new List<Vector3>();
        if ((from - a).sqrMagnitude > 1e-4f) way.Add(from);
        way.AddRange(Drawn(got, from, to));
        if ((to - b).sqrMagnitude > 1e-4f) way.Add(to);
        return way.ToArray();
    }

    List<Vector3> Searched(Vector3 a, Vector3 b)
    {
        var all = new List<At>();
        var best = new Dictionary<(int, int, int), int>();
        var open = new SortedSet<(float, int)>();
        all.Add(new At { from = -1, feet = a });
        best[Key(a)] = 0;
        open.Add((Flat(b - a), 0));
        var goal = Key(b);
        while (open.Count > 0 && all.Count < Most)
        {
            var first = open.Min;
            open.Remove(first);
            int i = first.Item2;
            var here = all[i];
            var key = Key(here.feet);
            if (best[key] != i) continue;
            if (key == goal || Mathf.Abs(here.feet.y - b.y) < 0.2f && Flat(here.feet - b) < Cell * 0.8f)
            {
                var way = new List<Vector3> { b };
                for (int k = i; k >= 0; k = all[k].from) way.Add(all[k].feet);
                way.Reverse();
                return way;
            }
            for (int dx = -1; dx <= 1; dx++)
                for (int dz = -1; dz <= 1; dz++)
                {
                    if (dx == 0 && dz == 0) continue;
                    var p = new Vector3((key.Item1 + dx) * Cell, here.feet.y, (key.Item2 + dz) * Cell);
                    if (!ShipWalk.SurfaceAt(p, out float y)) continue;
                    p.y = y;
                    if (!Free(p)) continue;
                    float cost = here.cost + (p - here.feet).magnitude * (1f + Beside(p, a, b));
                    var k = Key(p);
                    if (best.TryGetValue(k, out int was) && all[was].cost <= cost + 1e-4f) continue;
                    best[k] = all.Count;
                    open.Add((cost + Flat(b - p), all.Count));
                    all.Add(new At { from = i, feet = p, cost = cost });
                }
        }
        return null;
    }

    List<Vector3> Drawn(List<Vector3> way, Vector3 from, Vector3 to)
    {
        var out_ = new List<Vector3> { way[0] };
        int at = 0;
        while (at < way.Count - 1)
        {
            int far = at + 1;
            for (int k = Mathf.Min(way.Count - 1, at + 24); k > at + 1; k--)
                if (Straight(way[at], way[k], from, to))
                {
                    far = k;
                    break;
                }
            out_.Add(way[far]);
            at = far;
        }
        return out_;
    }

    bool Straight(Vector3 a, Vector3 b, Vector3 from, Vector3 to)
    {
        int n = Mathf.CeilToInt(Flat(b - a) / 0.1f);
        var p = a;
        for (int k = 1; k < n; k++)
        {
            var q = Vector3.Lerp(a, b, k / (float)n);
            if (!ShipWalk.SurfaceAt(new Vector3(q.x, p.y, q.z), out float y)) return false;
            if (Mathf.Abs(y - q.y) > 0.06f) return false;
            p = new Vector3(q.x, y, q.z);
            if (!Free(p) || Beside(p, from, to) > 0.5f) return false;
        }
        return true;
    }

    public static float Length(IReadOnlyList<Vector3> way)
    {
        float sum = 0f;
        for (int k = 1; k < way.Count; k++) sum += (way[k] - way[k - 1]).magnitude;
        return sum;
    }

    public static Vector3 Heads(IReadOnlyList<Vector3> way, float metres, float round)
    {
        var d = Along(way, metres + round, out var ahead) - Along(way, Mathf.Max(0f, metres - round), out _);
        d.y = 0f;
        ahead.y = 0f;
        return d.sqrMagnitude > 1e-4f ? d.normalized : ahead.normalized;
    }

    public static Vector3 Along(IReadOnlyList<Vector3> way, float metres, out Vector3 heading)
    {
        heading = Vector3.forward;
        for (int k = 1; k < way.Count; k++)
        {
            var d = way[k] - way[k - 1];
            float l = d.magnitude;
            if (l < 1e-5f) continue;
            heading = new Vector3(d.x, 0f, d.z);
            if (metres <= l || k == way.Count - 1) return way[k - 1] + d * Mathf.Clamp01(metres / l);
            metres -= l;
        }
        return way[way.Count - 1];
    }
}
