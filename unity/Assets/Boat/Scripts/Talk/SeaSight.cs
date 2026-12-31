using System;
using System.Collections.Generic;
using UnityEngine;

// A thing on the open sea that somebody on a raft could point at (-somebody-comes), as whoever knows the sea hands it over: what it is, a name it keeps for the whole voyage, where it truly is in the world, how high it stands and from how far it can be made out by day. SeaSights is filled by whoever lays the sea (Boat.Crossing), who also knows the shores the crew has been told of; nothing here is worked out, kept or sent.
public enum SeaSightKind { Rock, Seals, Gulls, Mast, Isle, Sail, Whale, Shore }

public struct SeaSight
{
    public const int Kinds = 8;
    public const float Rocks = 1000f, SealRocks = 900f, Shoals = 1100f, Masts = 900f, Sails = 2500f, Whales = 1200f, Isles = 5000f, Palms = 2600f;

    public SeaSightKind kind;
    public long key;
    public Vector2 at;
    public float high, seenFrom;

    public static float SeenFrom(SeaSightKind kind) => kind switch
    {
        SeaSightKind.Rock => Rocks,
        SeaSightKind.Seals => SealRocks,
        SeaSightKind.Gulls => Shoals,
        SeaSightKind.Mast => Masts,
        SeaSightKind.Sail => Sails,
        SeaSightKind.Whale => Whales,
        SeaSightKind.Isle => Isles,
        _ => Palms,
    };

    public static SeaSight Of(SeaSightKind kind, long key, Vector2 at, float high) => new() { kind = kind, key = key, at = at, high = high, seenFrom = SeenFrom(kind) };
}

public sealed class SeaSights
{
    public static readonly SeaSights Here = new();

    public Action<Vector2, double, List<SeaSight>> near;
    public Action<List<ShoreHeardOf>> told;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() => (Here.near, Here.told) = (null, null);
}
