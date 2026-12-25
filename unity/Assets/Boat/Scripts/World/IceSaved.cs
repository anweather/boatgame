using UnityEngine;

// The ice stowed in a boat's bay as the save keeps it (W24, D57; in the world's module, as ChafeSaved is, so the save names it): the boat by her name and the bay by its, the stack's size as it was laid, how far its faces have worn since and how rounded its edges are, what it is wrapped in and how many bales or sacks, and whether a cover lies on it. IceTakenSaved is a piece of drifting ice blocks have been cut from, by its key, and how many.
[System.Serializable]
public struct IceSaved
{
    public string boat, bay;
    public Vector3 size;
    public double worn;
    public float rounded;
    public int wrap, wraps;
    public bool covered;
}

[System.Serializable]
public struct IceTakenSaved
{
    public long piece;
    public int blocks;
}
