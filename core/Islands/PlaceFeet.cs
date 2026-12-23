// The game's own feet walked over a small place without the game (the rules of Play/SailorFeet and SailorDeeds.Stepped): the ground is the highest thing met by a look down from LooksFrom over the feet, but for an upper floor that is over the head (HighFloors); a step up is taken only as steep as a body climbs; and the eyes come into no wall. Every place that can be come to from where it starts is found, a floor over another a place of its own.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class PlaceFeet
{
    public const float Step = 0.2f, LooksFrom = 3f, Steepest = 1.5f, EyesHigh = 1.6f, Round = 0.08f, Reach = 70f, Floors = 0.9f, Over = 0.6f;

    readonly Func<float, float, float> ground;
    readonly Dictionary<Vector2Int, List<PlaceSolids.Box>> cells = new();
    readonly Vector2 from;
    readonly List<Vector2> round;
    readonly Dictionary<(int x, int z, int level), float> floors = new();

    public float Area => floors.Count * Step * Step;

    public PlaceFeet(List<PlaceSolids.Box> solids, Func<float, float, float> ground, Vector2 from, IEnumerable<Vector2> round)
    {
        this.ground = ground;
        this.from = from;
        this.round = round.ToList();
        foreach (var s in solids)
        {
            float r = s.size.magnitude * 0.5f + 0.4f;
            for (int x = Mathf.FloorToInt((s.middle.x - r) / 4f); x <= Mathf.FloorToInt((s.middle.x + r) / 4f); x++)
                for (int z = Mathf.FloorToInt((s.middle.z - r) / 4f); z <= Mathf.FloorToInt((s.middle.z + r) / 4f); z++)
                {
                    if (!cells.TryGetValue(new Vector2Int(x, z), out var l)) cells[new Vector2Int(x, z)] = l = new List<PlaceSolids.Box>();
                    l.Add(s);
                }
        }
        Walk();
    }

    static readonly List<PlaceSolids.Box> none = new();

    List<PlaceSolids.Box> Near(Vector2 p) => cells.TryGetValue(new Vector2Int(Mathf.FloorToInt(p.x / 4f), Mathf.FloorToInt(p.y / 4f)), out var l) ? l : none;

    float Under(Vector2 p, float feet)
    {
        float best = ground(p.x, p.y);
        foreach (var s in Near(p))
            if (s.TopAt(p) is { } top && top > best && top <= feet + LooksFrom && !(s.overhead && top > feet + Over)) best = top;
        return best;
    }

    bool Walled(Vector2 p, float feet)
    {
        foreach (var s in Near(p))
            if (s.Holds(new Vector3(p.x, feet + EyesHigh, p.y), Round)) return true;
        return false;
    }

    Vector2 At(int x, int z) => from + new Vector2(x, z) * Step;

    void Walk()
    {
        float first = ground(from.x, from.y);
        var open = new Queue<(int x, int z, float floor)>();
        floors[(0, 0, Level(first))] = first;
        open.Enqueue((0, 0, first));
        while (open.Count > 0)
        {
            var (x, z, floor) = open.Dequeue();
            foreach (var (dx, dz) in new[] { (0, 1), (0, -1), (1, 0), (-1, 0) })
            {
                var p = At(x + dx, z + dz);
                float next = Under(p, floor);
                var key = (x + dx, z + dz, Level(next));
                if (floors.ContainsKey(key) || floors.ContainsKey((key.Item1, key.Item2, key.Item3 - 1)) && Mathf.Abs(floors[(key.Item1, key.Item2, key.Item3 - 1)] - next) < Floors * 0.5f) continue;
                if (next - floor > Step * Steepest || next < 0.05f || !round.Any(r => (r - p).sqrMagnitude < Reach * Reach) || Walled(p, next)) continue;
                floors[key] = next;
                open.Enqueue((key.Item1, key.Item2, next));
            }
        }
    }

    static int Level(float floor) => Mathf.FloorToInt(floor / Floors);

    public float ShortOf(Vector2 at, float floor)
    {
        float best = 999f;
        foreach (var pair in floors)
            if (float.IsNaN(floor) || Mathf.Abs(pair.Value - floor) < 0.15f) best = Mathf.Min(best, (At(pair.Key.x, pair.Key.z) - at).magnitude);
        return best;
    }

    public string There(Vector2 at) => string.Join(", ", Near(at).Where(s => s.TopAt(at) != null).Select(s => $"{s.what} to {s.TopAt(at) - ground(at.x, at.y):0.00}"));
}
