using System;
using System.Collections.Generic;
using UnityEngine;

// What feet go round among an island's own plants (#1802): its trunks, its hedges as what a body cannot pass, and the stones and logs that lie in its wood, still known when the planting they came from has been let go. Of a small island the stones and logs are kept as places alone; of a big one, worked out by squares (PlantSquares), they are worked out again when asked, so whoever asks does it on a worker.
public sealed class WalkedRound
{
    public readonly struct Thing
    {
        public readonly Vector2 at;
        public readonly float stem, size;

        public Thing(Vector2 at, float stem, float size) => (this.at, this.stem, this.size) = (at, stem, size);
    }

    public readonly HedgeRuns hedges;
    readonly List<PlantedPiece> trunks;
    readonly Vector3[] lying;
    readonly PlantSquares squares;
    readonly Func<int, int, List<PlantedPiece>> lowIn;

    public WalkedRound(List<PlantedPiece> trunks, List<PlantedPiece> pieces, PlantSquares squares, Func<int, int, List<PlantedPiece>> lowIn)
    {
        this.trunks = trunks;
        hedges = HedgeRuns.Of(trunks);
        this.squares = squares;
        this.lowIn = lowIn;
        var lie = pieces.FindAll(p => Lies(p.kind));
        lying = new Vector3[lie.Count];
        for (int k = 0; k < lying.Length; k++) lying[k] = new Vector3(lie[k].at.x, lie[k].at.z, lie[k].size);
    }

    public static bool Lies(IslandPlant kind) => kind is IslandPlant.GreyStones or IslandPlant.MossLog;

    public List<Thing> All()
    {
        var all = new List<Thing>(trunks.Count + lying.Length);
        foreach (var p in trunks) all.Add(new Thing(p.Local, p.stem, p.size));
        foreach (var l in lying) all.Add(new Thing(new Vector2(l.x, l.y), 0f, l.z));
        if (squares == null) return all;
        foreach (var p in squares.InEverySquare(lowIn)) all.Add(new Thing(p.Local, 0f, p.size));
        return all;
    }
}
