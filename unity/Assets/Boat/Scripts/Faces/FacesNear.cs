using System.Collections.Generic;
using UnityEngine;

// The faces near this machine's eye (D50): whoever draws people says each frame where theirs are, so that words in the air cover none of them and the player's own step keeps an arm's length. The middle of a face a little before the eyes' own depth, how it is turned about the up axis in degrees, and how large its owner is beside somebody grown.
public struct FaceNear
{
    public Vector3 at;
    public float turn, size;
    public int who;
}

public static class FacesNear
{
    public const float Within = 12f;

    static readonly Dictionary<object, List<FaceNear>> all = new();

    public static Dictionary<object, List<FaceNear>>.ValueCollection All => all.Values;

    public static void Stand(object whose, List<FaceNear> faces)
    {
        if (faces == null || faces.Count == 0) all.Remove(whose);
        else all[whose] = faces;
    }

    public static void Forget() => all.Clear();
}
