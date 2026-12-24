using System.Collections.Generic;
using UnityEngine;

// Whose feet may be heard near the player (223): whoever moves a person says where they walk this frame (Is), and the sound module takes the list each frame (Taken) and hears the nearest two of them (Sound/WalkersHeard); nothing is kept while nobody listens.
public static class Walkers
{
    public static bool Heard;

    static readonly List<(int id, Vector3 at)> now = new();

    public static void Is(int id, Vector3 at)
    {
        if (Heard) now.Add((id, at));
    }

    public static void Taken(List<(int id, Vector3 at)> into)
    {
        into.Clear();
        into.AddRange(now);
        now.Clear();
    }
}
