// When the valley isle's chemistry has nothing to do: nobody has stirred it and nobody has walked into another chunk for longer than a chunk takes to settle, and in the awake chunks nothing burns, smokes, flows, stands in a pool, dries or ages. Then a tick would change no cell but the grass's by the hour, so that alone is done (OnlyTheGrassesHour), and the world's own clock waits. A deed, a step into another chunk or a crew member come or gone has it tick again.
using System.Collections.Generic;
using Chem;
using UnityEngine;

public sealed class ValleyRest
{
    readonly ValleyChemistry chem;
    readonly ValleyCellLook look;
    readonly List<(int cx, int cy)> stood = new List<(int cx, int cy)>();
    int movedAt;

    public ValleyRest(ValleyChemistry chem, ValleyCellLook look)
    {
        this.chem = chem;
        this.look = look;
        movedAt = chem.world.Tick;
    }

    public int Rested { get; private set; }

    public bool Rests(IReadOnlyList<Vector2> players)
    {
        if (chem.Busy) return false;
        if (Moved(players)) movedAt = chem.world.Tick;
        int since = chem.world.Tick - Mathf.Max(movedAt, chem.StirredAt);
        if (since <= chem.world.Rules.Sim.Streaming.SettleTicks || !look.Quiet || !chem.Settled) return false;
        chem.OnlyTheGrassesHour();
        Rested++;
        return true;
    }

    bool Moved(IReadOnlyList<Vector2> players)
    {
        bool moved = stood.Count != players.Count;
        for (int k = 0; k < players.Count; k++)
        {
            var (x, y) = chem.CellOf(players[k]);
            var chunk = (Chunks.ChunkOf(x), Chunks.ChunkOf(y));
            if (k == stood.Count) stood.Add(chunk);
            else if (stood[k] != chunk)
            {
                stood[k] = chunk;
                moved = true;
            }
        }
        if (stood.Count > players.Count) stood.RemoveRange(players.Count, stood.Count - players.Count);
        return moved;
    }
}
