using System.Collections.Generic;
using UnityEngine;

// How much room a body has at any place of a raised island: the metres to the nearest rock, palm or trunk that stands there, less than nought inside one, as the island's own making laid them, so that every machine and every test reads the same; a stone one steps over is no hindrance. Kept in squares, for it is asked thousands of times where somebody looks for a way ashore.
public sealed class RoomAshore
{
    public const float Cell = 4f, Most = 4f, SteppedOver = 0.22f, PalmStem = 0.16f;

    readonly Dictionary<(int, int), List<(Vector2 at, float round)>> cells = new();
    readonly Vector2 centre;

    public RoomAshore(RaisedIsland island)
    {
        centre = island.plan.centre;
        if (island.Of<RocksStep.Made>().rocks is { } rocks)
            foreach (var r in rocks.rocks)
                if (r.size.y > SteppedOver) Add(new Vector2(r.at.x, r.at.z), Mathf.Max(r.size.x, r.size.z) * 0.5f);
        if (island.Of<PalmsStep.Made>().palms is { } palms)
            foreach (var p in palms) Add(new Vector2(p.at.x, p.at.z), PalmStem);
        if (island.Of<IslandPlantsStep.Made>().tall is { } tall)
            foreach (var t in tall) Add(t.Local, t.stem);
    }

    void Add(Vector2 at, float round)
    {
        float far = round + Most;
        for (int x = Mathf.FloorToInt((at.x - far) / Cell); x <= Mathf.FloorToInt((at.x + far) / Cell); x++)
            for (int z = Mathf.FloorToInt((at.y - far) / Cell); z <= Mathf.FloorToInt((at.y + far) / Cell); z++)
            {
                if (!cells.TryGetValue((x, z), out var list)) cells[(x, z)] = list = new List<(Vector2, float)>();
                list.Add((at, round));
            }
    }

    public float At(Vector2 scene)
    {
        var p = scene - centre;
        float room = Most;
        if (cells.TryGetValue((Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell)), out var list))
            foreach (var (at, round) in list) room = Mathf.Min(room, (p - at).magnitude - round);
        return room;
    }
}
