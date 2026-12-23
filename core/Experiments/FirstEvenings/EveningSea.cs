// The seed's sea as the goals module asks of it (IAskWorld) for one crew: what islands lie near, whose goods, who lives there, and what this crew has sighted and charted so far, so the board's finds and charts and carries come and go with what they know; and the way between two places by the islands they have sighted, in legs no longer than the boat's reach (AskPace), shore to shore.
using System.Collections.Generic;
using UnityEngine;

public sealed class EveningSea : IAskWorld
{
    public const float RoundAnIsleKm = 0.3f, LeastKm = 0.3f, StraightFromKm = 500f;
    public static int never = int.MinValue;

    public readonly EveningWorld world;
    public readonly HashSet<int> sighted = new(), charted = new(), visited = new();
    readonly Dictionary<int, Isle> byKey = new();
    readonly Dictionary<int, List<int>> nearest = new();
    readonly Dictionary<(int, int, float), float> ways = new();
    int waysKnown = -1;

    public EveningSea(EveningWorld world)
    {
        this.world = world;
        foreach (var i in world.isles) byKey[i.key] = i;
    }

    public Isle Of(int place) => byKey[place];

    public void Widen(IEnumerable<Isle> more)
    {
        foreach (var i in more)
        {
            if (byKey.ContainsKey(i.key)) continue;
            world.isles.Add(i);
            byKey[i.key] = i;
        }
        nearest.Clear();
        ways.Clear();
    }

    public IReadOnlyList<int> Near(int place, int most)
    {
        if (!nearest.TryGetValue(place, out var all))
        {
            all = new List<int>();
            foreach (var i in world.isles)
                if (i.key != place && i.key != never) all.Add(i.key);
            all.Sort((a, b) => KmBetween(place, a) != KmBetween(place, b) ? KmBetween(place, a).CompareTo(KmBetween(place, b)) : a.CompareTo(b));
            nearest[place] = all;
        }
        return all.GetRange(0, System.Math.Min(most, all.Count));
    }

    public bool Charted(int place) => charted.Contains(place);
    public bool Sighted(int place) => sighted.Contains(place);
    public bool Peopled(int place) => byKey[place].people != null;
    public string[] GoodsOf(int place) => byKey[place].Goods;
    public string[] FishOf(int place) => byKey[place].Fish;
    public string[] BeastsOf(int place) => byKey[place].Hunts;
    public string[] WrecksOf(int place) => byKey[place].Wrecks;
    public float KmBetween(int a, int b) => (byKey[a].centre - byKey[b].centre).magnitude / 1000f;

    public float LegKm(int a, int b) => a == b ? 0f : Mathf.Max(LeastKm, KmBetween(a, b) - (byKey[a].land + byKey[b].land) / 1000f);

    public List<int> Way(int from, int to, float reachKm)
    {
        if (from == to) return new List<int> { from };
        if (reachKm >= StraightFromKm) return new List<int> { from, to };
        var km = new Dictionary<int, float> { [from] = 0f };
        var prev = new Dictionary<int, int>();
        var done = new HashSet<int>();
        while (true)
        {
            int u = 0;
            float least = float.PositiveInfinity;
            foreach (var kv in km)
                if (!done.Contains(kv.Key) && (kv.Value < least || kv.Value == least && kv.Key < u))
                {
                    least = kv.Value;
                    u = kv.Key;
                }
            if (float.IsInfinity(least)) return null;
            if (u == to) break;
            done.Add(u);
            foreach (var i in world.isles)
            {
                if (done.Contains(i.key) || i.key != to && !sighted.Contains(i.key)) continue;
                float leg = LegKm(u, i.key);
                if (leg > reachKm) continue;
                float sum = least + leg + (i.key == to ? 0f : RoundAnIsleKm);
                if (km.TryGetValue(i.key, out var had) && had <= sum) continue;
                km[i.key] = sum;
                prev[i.key] = u;
            }
        }
        var path = new List<int> { to };
        while (path[0] != from) path.Insert(0, prev[path[0]]);
        return path;
    }

    public float WayKm(int from, int to, float reachKm)
    {
        if (waysKnown != sighted.Count)
        {
            ways.Clear();
            waysKnown = sighted.Count;
        }
        if (ways.TryGetValue((from, to, reachKm), out var known)) return known;
        return ways[(from, to, reachKm)] = Sum(from, to, reachKm);
    }

    float Sum(int from, int to, float reachKm)
    {
        if (reachKm >= StraightFromKm) return LegKm(from, to);
        var way = Way(from, to, reachKm);
        if (way == null) return float.PositiveInfinity;
        float km = 0f;
        for (int k = 1; k < way.Count; k++) km += LegKm(way[k - 1], way[k]) + (k > 1 ? RoundAnIsleKm : 0f);
        return km;
    }

    public bool Sees(Vector2 eye, float eyeHeight, float seeMetres, Isle i)
    {
        var s = ChartSettings.Default;
        float width = 2f * i.land, d = Mathf.Max(0f, World.Distance(i.centre, eye) - i.land);
        return d <= Reaches(i, eyeHeight) && d <= seeMetres && (d <= 0f || width / d >= s.narrowestNoticed);
    }

    public static float Reaches(Isle i, float eyeHeight)
    {
        var s = ChartSettings.Default;
        return Mathf.Min(Mathf.Sqrt(2f * s.curveRadius * eyeHeight) + Mathf.Sqrt(2f * s.curveRadius * (i.peak + s.trees)), 2f * i.land / s.narrowestNoticed);
    }
}
