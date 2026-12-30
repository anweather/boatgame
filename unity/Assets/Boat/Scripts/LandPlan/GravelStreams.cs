using System.Collections.Generic;
using UnityEngine;

// The switch of the gravel beds along the streams inland (#1819), and what an island says of its streams for them: its stations from a stream's head down, each where it lies, half the water's breadth, how broad the gravel lies on its left and on its right, how high the gravel may climb, how quick the water runs, how far inland it is (nought on a beach, where a stream stays as it is drawn without the switch), and how far down the stream. TurfAt is what would be drawn at a place if no stream ran there, asked at the ground's own points (PointsApart metres) alone. Only what is drawn changes: no height, no plant and no house asks it.
public static class GravelStreams
{
    public const string Flag = "-gravel-streams";

    public static readonly bool On = Asked(CommandLine.Given);

    public static bool Asked(string[] args) => RiverSwitch.OnIn(args) || args != null && System.Array.IndexOf(args, Flag) >= 0;
}

public struct StreamStation
{
    public Vector2 at;
    public float half, left, right, top, quick, inland, along;
    public bool first;
}

public interface IStreamBanks
{
    bool Graveled { get; }

    IReadOnlyList<StreamStation> Stations { get; }

    float OpenToGravel(Vector2 local);

    float InlandAt(Vector2 local);

    float PointsApart { get; }

    Color TurfAt(Vector2 local);

    void Looks(out Color gravel, out Color stain);
}
