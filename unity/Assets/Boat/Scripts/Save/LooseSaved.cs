using UnityEngine;

// A loose thing as a save keeps it (B09, B173): its kind, its state and slot, whether it was ever moved, where it lies and its flame, and the boat it lies aboard by her key (B335; "" the raft, as every save before).
[System.Serializable]
public class LooseSaved
{
    public int kind, state, slot = -1;
    public bool moved = true;
    public Vector3 at;
    public Quaternion turn;
    public float flame;
    public string boat = "";
}
