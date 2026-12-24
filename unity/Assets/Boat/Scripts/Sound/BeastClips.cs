using System.Collections.Generic;
using UnityEngine;

// The animals' recordings (#99, BeastTakes) in Unity: each take asked for ahead and read in the background, played when it is asked for by name; a voice whose take is not read yet leaves it to its recipe if there is one.
public static class BeastClips
{
    static readonly Dictionary<string, ResourceRequest> read = new();

    static ResourceRequest Asked(string file)
    {
        if (!read.TryGetValue(file, out var r)) read[file] = r = Resources.LoadAsync<AudioClip>(BeastTakes.Folder + file);
        return r;
    }

    public static bool Ready(string name)
    {
        if (BeastTakes.Find(name) is not { } t) return false;
        for (int k = 0; k < t.takes; k++) Asked(BeastTakes.FileOf(t, k));
        return true;
    }

    public static AudioClip Take(string name, int count)
    {
        if (BeastTakes.Find(name) is not { } t) return null;
        var r = Asked(BeastTakes.FileOf(t, BeastTakes.TakeOf(t, count)));
        return r.isDone ? r.asset as AudioClip : null;
    }
}
