using UnityEngine;

// A place in a boat where ice is stowed (W24, D57), part of her stowage: its name, the middle of its floor in the hull's frame, its room (across, up, along), whether it lies below deck, and whether what melts there runs to the bilge or off her deck into the sea.
public readonly struct IceBay
{
    public readonly string Name;
    public readonly Vector3 At, Room;
    public readonly bool Below, ToBilge;

    public IceBay(string name, Vector3 at, Vector3 room, bool below, bool toBilge)
    {
        Name = name;
        At = at;
        Room = room;
        Below = below;
        ToBilge = toBilge;
    }

    public float Volume => Room.x * Room.y * Room.z;
}
