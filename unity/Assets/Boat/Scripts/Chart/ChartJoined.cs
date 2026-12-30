using System.Collections.Generic;
using UnityEngine;

// One chart's finds put onto another (#1670): what a crew saw while it did not know where it was, or a friend while they were parted, joins the chart it belongs on: the better of each side of an island, the sea, the names and the places of both, and each line carried on from where it ended.
public sealed partial class Chart
{
    public readonly List<LeadingLine> leads = new();

    public bool Leads(IReadOnlyList<LeadingLine> standing, IReadOnlyList<Vector2> eyes, float within)
    {
        if (whole || !LeadingLine.Known(leads, standing, eyes, within)) return false;
        Version++;
        return true;
    }

    public bool Bare => islands.Count == 0 && sea.Count == 0 && tracks.Count == 0 && visited.Count == 0 && learned.Count == 0 && seen.Count == 0 && leads.Count == 0;

    public Chart Beside() => new(worldSeed, settings) { crewX = crewX, round = round, slowest = slowest };

    public void Join(Chart other)
    {
        if (whole || other == null || other.Bare) return;
        foreach (var name in other.learned)
            if (!learned.TryGetValue(name.Key, out var had) || string.CompareOrdinal(name.Value, had) < 0) learned[name.Key] = name.Value;
        foreach (var found in other.islands.Values) Join(found);
        foreach (var name in learned.Keys)
            if (islands.TryGetValue(name, out var island)) island.named = true;
        foreach (long k in other.sea)
        {
            if (!sea.Add(k)) continue;
            var c = CellOf(k);
            Take((c.x + 0.5f) * settings.seaCell, (c.y + 0.5f) * settings.seaCell, settings.seaCell * 0.5f);
        }
        foreach (var place in other.visited.Values)
        {
            if (visited.ContainsKey(place.key)) continue;
            visited[place.key] = place;
            Take(place.x, place.y, 0f);
        }
        foreach (var mark in other.seen)
            if (seen.TryAdd(mark.Key, mark.Value)) Take(mark.Value.x, mark.Value.y, 0f);
        foreach (var line in other.leads)
            if (!leads.Contains(line)) leads.Add(line);
        foreach (var track in other.tracks) Join(track);
        foreach (var island in islands.Values)
            if (island.Best >= Charted.Aloft || Settled(island)) Take(island);
        crewX = other.crewX;
        round |= other.round;
        Straighten();
        Span();
        Version++;
    }

    void Join(ChartedIsland found)
    {
        if (!islands.TryGetValue(found.key, out var island))
            islands[found.key] = island = new ChartedIsland { key = found.key, x = found.x, y = found.y, half = found.half, top = found.top, width = found.width };
        for (int s = 0; s < ChartedIsland.Sides; s++)
            if (found.sides[s] > island.sides[s]) island.sides[s] = found.sides[s];
        island.named |= found.named;
    }

    void Join(ChartTrack other)
    {
        var track = TrackOf(other.of, other.afoot) ?? NewTrack(other.of, other.afoot);
        track.kind = other.kind;
        foreach (var leg in other.legs)
        {
            if (leg.Count == 0) continue;
            if (track.legs.Count > 0 && track.CarriesOn(leg[0], settings)) track.legs[^1].AddRange(leg);
            else track.legs.Add(new List<Vector2Int>(leg));
            foreach (var point in leg) Take(point.x, point.y, 0f);
        }
    }

    void Straighten()
    {
        int points = 0;
        foreach (var t in tracks) points += t.Points;
        for (; points > settings.trackPointsMost; points--)
        {
            var longest = tracks[0];
            foreach (var t in tracks)
                if (t.Points > longest.Points) longest = t;
            longest.Straightened(settings.trackLongest);
        }
    }
}
