using System.Collections.Generic;
using UnityEngine;

// What the machine that decides sees of the crew, the raft and the sea a few times a second, for whoever sails along (PassengerVoyage): plain numbers, so that a test or a program that walks a passage can hand over the same. Places on the raft are in her own frame (x to starboard, z to the bow), everything else in the world's metres. asks is where somebody stands who wants to come, at each of the two shores; atShore the one the raft lies at, near enough to step on or off, else Nowhere, and otherLand that she lies at a land nobody meant; lashed, that her rudder is. comesFrom, toTheRaft and toTheirs are the metres from where they were to that place, from there to her side, and from her to whoever they came for.
public static class PassengerShores
{
    public const int Home = 0, Near = 1, Nowhere = -1;
}

public struct PassengerCrew
{
    public int id;
    public bool aboard, raised, handOut, steers, rows, sits, swims;
    public Vector2 on, at;
    public float looks;
}

public sealed class PassengerSeen
{
    public double world;
    public float real, hour = 12f, heel, knock, rain, speed, heading, seesTo = float.PositiveInfinity, toTheRaft = 6f, toTheirs = 60f, comesFrom;
    public int day, atShore = PassengerShores.Nowhere;
    public bool raft, otherLand, storm, lashed;
    public Vector2 at;
    public readonly Vector2[] asks = new Vector2[2];
    public Vector2 seat;
    public readonly List<PassengerCrew> crew = new();
    public readonly List<SeaSight> sights = new();

    public bool Dark => hour is < 5.6f or > 18.7f;
}
