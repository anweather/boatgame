using System.Collections.Generic;
using UnityEngine;

// A walker's ground round a landing (#1595), the field the maker of a village keeps while it lays: the ground on the worn ways' one-metre grid (WayField), the sea closed, a stream dear to wade, dry ground a little easier here and harder there so a long way bends as feet bend, each pad laid closed with room to pass it, how far each place is from the landing, and the way from a place to the landing found again whenever something is laid across it, so a building is taken only while every door is still reached.
public sealed class VillageWalk
{
    public const float Half = 170f, Most = 320f, KeepOff = 0.9f, StreamGoing = 5f, DeepWade = 0.6f, LandingReach = 3.5f, ShoreRise = 0.25f, MeadowGoing = 1.8f, Uneven = 0.45f, UnevenAcross = 13f;
    public static readonly WayWalker Walker = new(1f / 4f, 0.3f, 0.3f);

    public readonly WayField field;
    public readonly ISettlementGround ground;
    public readonly bool[] sea, wet;
    public float[] reach;

    public VillageWalk(ISettlementGround g, Vector2 landing)
    {
        ground = g;
        float Going(Vector2 p)
        {
            float h = g.Height(p.x, p.y);
            if (h < g.Water + ShoreRise) return WayField.Closed;
            if (!g.Wet(p.x, p.y)) return 1f + Uneven * SettlementSums.Noise(p.x / UnevenAcross, p.y / UnevenAcross, 1595);
            return g.WaterAt(p.x, p.y) - h > DeepWade ? WayField.Closed : StreamGoing;
        }
        var corner = new Vector2(Mathf.Floor(landing.x), Mathf.Floor(landing.y));
        field = new WayField(Vector2.Max(corner - Vector2.one * Half, g.Bounds.min), Vector2.Min(corner + Vector2.one * Half, g.Bounds.max), g.Height, Going, p => Vector2.Distance(p, landing) < LandingReach && g.Height(p.x, p.y) > g.Water + ShoreRise);
        sea = new bool[field.going.Length];
        wet = new bool[field.going.Length];
        for (int k = 0; k < sea.Length; k++)
        {
            var p = field.At(k);
            float h = g.Height(p.x, p.y);
            sea[k] = h < g.Water + ShoreRise;
            wet[k] = !sea[k] && g.Wet(p.x, p.y);
        }
        Spread();
    }

    public void Spread() => reach = field.Far(Walker);

    public float ReachAt(Vector2 p)
    {
        int k = field.CellOf(p);
        return k < 0 ? float.MaxValue : reach[k];
    }

    public bool Reached(Vector2 p) => ReachAt(p) <= Most;

    public List<(int cell, float going)> Close(FjordPad pad, float room = KeepOff) => Set(pad, room, WayField.Closed);

    public List<(int cell, float going)> Set(FjordPad pad, float room, float going)
    {
        var before = new List<(int cell, float going)>();
        float r = pad.size.magnitude * 0.5f + room + 1f;
        for (float z = pad.centre.y - r; z <= pad.centre.y + r; z += WayField.Cell)
            for (float x = pad.centre.x - r; x <= pad.centre.x + r; x += WayField.Cell)
            {
                int k = field.CellOf(new Vector2(x, z));
                if (k < 0 || field.going[k] <= 0f || !pad.Holds(field.At(k), room)) continue;
                before.Add((k, field.going[k]));
                field.going[k] = going <= 0f ? going : field.going[k] * going;
            }
        return before;
    }

    public void Undo(List<(int cell, float going)> before)
    {
        for (int i = before.Count - 1; i >= 0; i--) field.going[before[i].cell] = before[i].going;
    }

    public List<int> Route(Vector2 from)
    {
        int start = field.CellOf(from);
        if (!field.Open(start) || reach[start] > Most) return null;
        var cost = new Dictionary<int, float> { [start] = 0f };
        var back = new Dictionary<int, int>();
        var open = new WayFinder.Heap();
        open.Push(start, reach[start]);
        while (open.Count > 0)
        {
            int k = open.Pop(out float whole);
            if (whole > Most) return null;
            if (whole > cost[k] + reach[k] + 1e-3f) continue;
            if (field.leads[k])
            {
                var cells = new List<int> { k };
                while (back.TryGetValue(k, out int before)) cells.Add(k = before);
                return cells;
            }
            foreach (var (m, step) in field.Beside(k, Walker))
            {
                if (reach[m] > Most) continue;
                float to = cost[k] + step;
                if (cost.TryGetValue(m, out float had) && had <= to) continue;
                cost[m] = to;
                back[m] = k;
                open.Push(m, to + reach[m]);
            }
        }
        return null;
    }
}
