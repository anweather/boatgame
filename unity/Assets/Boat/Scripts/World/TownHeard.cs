using System.Collections.Generic;
using UnityEngine;

// A town that has sounds of its own, handed over by whoever lays it (CapTownInWorld) to the sound module that plays them (-town-sound), in the town's own metres: which town, where its corner stands in the world, its rooms (floor's middle, half its width and depth with its whole height between, its turn in degrees, its doors) and the great caps over it (the top's place and, last, how far each reaches).
public sealed class TownHeard
{
    public sealed class Room
    {
        public Vector3 at, size;
        public float turn;
        public readonly List<Vector3> doors = new();
    }

    public static TownHeard Here { get; set; }

    public string town, list;
    public Vector3 corner;
    public readonly List<Room> rooms = new();
    public readonly List<Vector4> canopies = new();
}
