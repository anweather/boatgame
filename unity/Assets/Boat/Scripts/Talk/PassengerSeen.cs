using System.Collections.Generic;
using UnityEngine;

// What the machine that decides sees of the crew, the raft and the sea a few times a second, for whoever sails along (PassengerVoyage): plain numbers, so that a test or a program that walks a passage can hand over the same. Places on the raft are in her own frame (x to starboard, z to the bow), everything else in the world's metres. asks is where somebody stands who wants to come, at each of the two shores; atShore the one the raft lies at, near enough to step on or off, else Nowhere, and otherLand that she lies at a land nobody meant; lashed, that her rudder is. toOwn is the way from whoever meets them at home to their own day; comesFrom, toTheRaft and toTheirs are the metres from where they were to that place, from there to her side, and from her to whoever they came for, or on a shore told of to where they do what they came for (then asks has where they step ashore). told is every shore the crew has heard of that is neither village, with whether it has been walked and the good somebody asked the crew for that grows there, and toldHere the one she lies at; carriesFor the shore something of the crew's is meant for, that everybody knows of; way is how one comes from her to the shore she lies at and on what is done there by kind of want (StepsAshore), no why there is none and looking that it is still being looked for; toHer the way to her from where somebody stands and asks or waits, and noWayToHer that there is none; railed, that the boat is the ship, with a rail round her and no rudder a child can reach; leans, how far she lies over to starboard, in degrees, which heel is without a side. canoe is the village's own as it can be paddled out to a ship that lies too far off, away the same as it can take somebody home over the water next morning and awaySoon that whoever paddles is not up yet or the way still looked for; tooSmallAt the shore the crew has come to by a boat that can take nobody; up, who is out of bed; onHer the metres from the ship's side to their place, fromTheCanoe from where it lands to whoever they came for, toTheCanoe from where they ask to where they step into it, awayTo the same from their day.
public static class PassengerShores
{
    public const int Home = 0, Near = 1, Told = 2, Nowhere = -1, Many = 3;

    public static long SightOf(long isle) => isle ^ long.MinValue;
}

public struct ShoreHeardOf
{
    public long key;
    public string land, good;
    public Vector2 at;
    public float half;
    public bool walked;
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
    public float real, hour = 12f, heel, leans, knock, rain, speed, heading, seesTo = float.PositiveInfinity, toTheRaft = 6f, toTheirs = 60f, comesFrom, toOwn;
    public int day, atShore = PassengerShores.Nowhere, carriesFor = PassengerShores.Nowhere;
    public long toldHere;
    public string boat = "";
    public bool raft, otherLand, storm, lashed, railed, eveningTaken, looking, noWayToHer;
    public ShoreWay way, toHer;
    public ShoreWay[] on;
    public ShoreNo no;
    public PassengerCanoe canoe;
    public readonly PassengerCanoe[] away = new PassengerCanoe[PassengerWords.Many];
    public readonly bool[] awaySoon = new bool[PassengerWords.Many];
    public readonly bool[] up = System.Array.ConvertAll(new bool[PassengerWords.Many], _ => true);
    public int tooSmallAt = PassengerShores.Nowhere;
    public float onHer, fromTheCanoe, toTheCanoe;
    public readonly float[] awayTo = new float[PassengerWords.Many];
    public Vector2 at;
    public readonly Vector2[] asks = new Vector2[PassengerShores.Many];
    public Vector2 seat;
    public readonly List<PassengerCrew> crew = new();
    public readonly List<SeaSight> sights = new();
    public readonly List<ShoreHeardOf> told = new();

    public bool Dark => hour is < 5.6f or > 18.7f;
}
