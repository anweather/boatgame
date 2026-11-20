using UnityEngine;

// A loose thing as a save keeps it (B09, B173): its kind, its state and slot, whether it was ever moved, where it lies and its flame.
[System.Serializable]
public class LooseSaved
{
    public int kind, state, slot = -1;
    public bool moved = true;
    public Vector3 at;
    public Quaternion turn;
    public float flame;
}
