using System.Collections.Generic;
using UnityEngine;

// One line on the crew's chart (#1665): the way one boat has sailed with someone aboard, or the way one person has gone who is aboard none. A point falls each trackEvery metres; a leap past trackLifts (a boat adrift with nobody aboard, a raft lost and laid again at the dock, a person set down at another island) lifts the pen, and a new leg begins there. Unnamed is the one line an older save kept for the whole crew, until it is given to a boat. Straightened gives up the inner point the line misses least.
public sealed class ChartTrack
{
    public const string Unnamed = "";

    public string of;
    public bool afoot;
    public AskBoat kind;
    public readonly List<List<Vector2Int>> legs = new();

    public int Points
    {
        get
        {
            int n = 0;
            foreach (var leg in legs) n += leg.Count;
            return n;
        }
    }

    public Vector2Int End => legs[^1][^1];

    public bool Drawn => !afoot || legs.Count > 1 || legs.Count == 1 && legs[0].Count > 1;

    public bool Mark(Vector2 at, ChartSettings settings, out Vector2Int point)
    {
        point = new Vector2Int(Mathf.RoundToInt(at.x), Mathf.RoundToInt(at.y));
        if (legs.Count > 0)
        {
            var near = new Vector2(World.Near(at.x, End.x), at.y);
            float gone = (near - Flat(End)).magnitude;
            if (gone < settings.trackEvery) return false;
            if (gone <= settings.trackLifts)
            {
                point.x = Mathf.RoundToInt(near.x);
                legs[^1].Add(point);
                return true;
            }
        }
        Begin(point);
        return true;
    }

    public bool CarriesOn(Vector2Int from, ChartSettings settings) => (Flat(from) - Flat(End)).magnitude <= settings.trackLifts;

    static Vector2 Flat(Vector2Int point) => new Vector2(point.x, point.y);

    void Begin(Vector2Int point)
    {
        if (legs.Count > 0 && legs[^1].Count == 1) legs.RemoveAt(legs.Count - 1);
        legs.Add(new List<Vector2Int> { point });
    }

    public bool Way(out Vector2Int from, out Vector2Int to)
    {
        from = to = default;
        if (legs.Count == 0 || legs[^1].Count < 2) return false;
        from = legs[^1][^2];
        to = legs[^1][^1];
        return true;
    }

    public void Straightened(float longest)
    {
        List<Vector2Int> on = null;
        int least = 0;
        float misses = float.MaxValue;
        foreach (var leg in legs)
            for (int k = 1; k < leg.Count - 1; k++)
            {
                Vector2 a = Flat(leg[k - 1]), b = Flat(leg[k]), c = Flat(leg[k + 1]);
                float across = (c - a).magnitude;
                if (across > longest) continue;
                float miss = Mathf.Abs((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x)) / Mathf.Max(across, 1f);
                if (miss >= misses) continue;
                misses = miss;
                least = k;
                on = leg;
            }
        if (on != null) on.RemoveAt(least);
        else if (legs[0].Count > 1) legs[0].RemoveAt(0);
        else legs.RemoveAt(0);
        if (legs.Count > 1 && legs[0].Count == 1) legs.RemoveAt(0);
    }

    public void Unpick(IEnumerable<Vector2Int> together, ChartSettings settings)
    {
        foreach (var point in together)
        {
            List<Vector2Int> onto = null;
            float nearest = settings.trackLifts;
            for (int k = legs.Count - 1; k >= 0; k--)
            {
                var end = legs[k][^1];
                float gone = new Vector2(World.Near(point.x, end.x) - end.x, point.y - end.y).magnitude;
                if (gone >= nearest) continue;
                nearest = gone;
                onto = legs[k];
                if (k == legs.Count - 1) break;
            }
            bool stayed = onto != null && nearest < settings.trackEvery - 2f;
            if (onto == null) onto = new List<Vector2Int>();
            else legs.Remove(onto);
            legs.Add(onto);
            if (!stayed) onto.Add(point);
        }
        for (int k = legs.Count - 2; k >= 0; k--)
            if (legs[k].Count == 1) legs.RemoveAt(k);
    }
}
