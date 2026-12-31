using System.Collections.Generic;
using UnityEngine;

// The ground of a great city's island made land first (#1794), as numbers kept with the island (IslandsKept) and not as the planner that made them: the land worn by water, the ground the city levelled over it, its landing cut down under the pier, its squares sunk by their paving, and where its streams run. IslandShape asks it in place of its own hills; what is grown behind the city, the beds of the streets and the works of sites are laid over it as over any island.
public sealed class FirstGround
{
    public LandField land;
    public LevelledTiles levelled;
    public StreamCells streams;
    public BankAndDitch bank;
    public WaterLeft left;
    public StreamRound round;
    public Vector2 quay, seaward;
    public float pier, pierHalf, underPier, sunk, stepsSunk, squareRim;
    public readonly List<LevelledTiles> towns = new();
    public readonly List<Vector3> squares = new();
    public readonly List<SquareForm> shaped = new();

    public bool Holds(Vector2 p) => land.Holds(p);

    public bool Wet(Vector2 p) => round == null ? streams.Wet(p) : round.Wet(p, streams.Wet);

    public float Height(Vector2 p) => bank == null ? Bended(p) : Bended(p) + bank.By(p);

    float Bended(Vector2 p) => round == null ? Bare(p) : round.Height(p, Bare);

    LevelledTiles LastTown(Vector2 p)
    {
        for (int k = towns.Count - 1; k >= 0; k--)
            if (towns[k].Moved(p)) return towns[k];
        return null;
    }

    float Bare(Vector2 p)
    {
        var by = LastTown(p) ?? levelled;
        if (by == null || !by.Holds(p)) return land[p];
        float h = by[p];
        var off = p - quay;
        float along = Vector2.Dot(off, seaward);
        if (along > 0.4f && along < pier && Mathf.Abs(off.x * seaward.y - off.y * seaward.x) < pierHalf) return Mathf.Min(h, underPier);
        foreach (var s in squares)
            if ((p - new Vector2(s.x, s.y)).sqrMagnitude < (s.z - squareRim) * (s.z - squareRim)) return h - sunk;
        foreach (var s in shaped)
            if (s.Holds(p, squareRim)) return h - (s.tread > 0f ? stepsSunk : sunk);
        return h;
    }
}
