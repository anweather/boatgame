using UnityEngine;

// A loose thing as a save keeps it (B09, B173): its kind, its state and slot, whether it was ever moved, where it lies and its flame, and the boat it lies aboard by her key (B335; "" the raft, as every save before), and when it was got (the world's clock, 0 not known: from the load), by which a fish spoils (39), and whether the sea or the rain has been at it (a parcel, 46), and where and by whom it was first taken up (TakenUpAt's text, -our-shelf; empty without it); Aboard is the state its place is the boat's own, not the world's (LooseState.Aboard).
[System.Serializable]
public class LooseSaved
{
    public const int Aboard = 3;

    public int kind, state, slot = -1;
    public bool moved = true;
    public Vector3 at;
    public Quaternion turn;
    public float flame;
    public string boat = "";
    public double gotAt;
    public bool wet;
    public string takenUp = "";
}
