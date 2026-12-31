using System.Collections.Generic;
using UnityEngine;

// Home and the islands within a raft's reach of it, as the asks see them (#1554, IAskWorld): it is handed its places, each a number, where it is and what a hand can bring from there, and knows nothing else of the land. Which of them has people is handed in with it. A place with people is known to the others with people, who have kin there; any other island counts as sighted or charted by the crew's chart as it is now, if one is handed in (Reads: a load makes another chart). It may be handed the islands farther out later (Widens), since they take longer to read off the land than a board can wait; not once home has moved.
public readonly struct AskPlace
{
    public readonly int key;
    public readonly Vector2 at;
    public readonly string[] goods, fish;
    public readonly long island;
    public readonly bool peopled;
    public readonly float wide, top;

    public AskPlace(int key, Vector2 at, string[] goods, string[] fish, long island = 0, bool peopled = false, float wide = 0f, float top = 0f)
    {
        this.top = top;
        this.wide = wide;
        this.peopled = peopled || key == HomeSea.Home;
        this.key = key;
        this.at = at;
        this.goods = goods ?? System.Array.Empty<string>();
        this.fish = fish ?? System.Array.Empty<string>();
        this.island = island;
    }
}

public sealed class HomeSea : IAskWorld
{
    public const int Home = 1;

    static readonly string[] None = System.Array.Empty<string>();

    readonly SortedDictionary<int, AskPlace> places = new();
    public System.Func<Chart> Reads;

    public HomeSea(IEnumerable<AskPlace> handed, float reachKm = 8f, Chart chart = null)
    {
        if (chart != null) Reads = () => chart;
        var all = new List<AskPlace>(handed);
        int home = all.FindIndex(p => p.key == Home);
        if (home < 0) throw new System.ArgumentException("home is not among the places");
        foreach (var p in all)
            if (World.Distance(all[home].at, p.at) <= reachKm * 1000f) places.Add(p.key, p);
    }

    List<AskPlace> before;

    public void Widens(IEnumerable<AskPlace> farther)
    {
        foreach (var p in farther)
            if (p.key == Home) continue;
            else if (before == null) places[p.key] = p;
            else before.Add(p);
    }

    public void MovesTo(Vector2 at)
    {
        before ??= new List<AskPlace>(places.Values);
        var home = places[Home];
        places.Clear();
        places.Add(Home, new AskPlace(Home, at, home.goods, home.fish, home.island));
    }

    public void MovesBack()
    {
        if (before == null) return;
        places.Clear();
        foreach (var p in before) places[p.key] = p;
        before = null;
    }

    public static HomeSea Of(IEnumerable<AskPlace> handed) => new(handed);

    public const float Ashore = 60f;

    public int PlaceAt(Vector2 world)
    {
        foreach (var p in places.Values)
            if (p.key != Home && World.Distance(p.at, world) < p.wide + Ashore) return p.key;
        return NextShore.None;
    }

    public IEnumerable<AskPlace> Places => places.Values;

    public IReadOnlyList<int> Near(int place, int most)
    {
        var near = new List<int>();
        if (!places.ContainsKey(place)) return near;
        foreach (var p in places.Keys)
            if (p != place) near.Add(p);
        near.Sort((a, b) =>
        {
            int nearer = KmBetween(place, a).CompareTo(KmBetween(place, b));
            return nearer != 0 ? nearer : a.CompareTo(b);
        });
        if (near.Count > most) near.RemoveRange(most, near.Count - most);
        return near;
    }

    public bool Sighted(int place) => Peopled(place) || Found(place, global::Charted.Glimpsed, false);

    public bool Charted(int place) => place == Home || Found(place, global::Charted.Aloft, true);

    public ChartedIsland OnTheChart(int place) => places.TryGetValue(place, out var p) && Reads?.Invoke() is { } chart && chart.islands.TryGetValue(p.island, out var island) ? island : null;

    public int ShoreDrawn(int place) => OnTheChart(place) is { } island ? ChartDeeds.ShoreDrawn(island) : 0;

    public AskPlace? Place(int place) => places.TryGetValue(place, out var p) ? p : null;

    bool Found(int place, global::Charted least, bool everySide)
    {
        if (OnTheChart(place) is not { } island) return false;
        foreach (var side in island.sides)
            if (side >= least != everySide) return !everySide;
        return everySide;
    }

    public string[] GoodsOf(int place) => places.TryGetValue(place, out var p) ? p.goods : None;

    public string[] FishOf(int place) => places.TryGetValue(place, out var p) ? p.fish : None;

    public string[] BeastsOf(int place) => None;

    public string[] WrecksOf(int place) => None;

    public bool Peopled(int place) => places.TryGetValue(place, out var p) && p.peopled;

    public float KmBetween(int a, int b) => places.TryGetValue(a, out var p) && places.TryGetValue(b, out var q) ? World.Distance(p.at, q.at) / 1000f : float.PositiveInfinity;
}
