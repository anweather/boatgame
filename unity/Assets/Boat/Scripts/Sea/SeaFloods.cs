using System.Collections.Generic;

// The great waves now on their way up a beach or draining off it (SeaFlood), for whoever has something lying there: told by who raised the wave, kept until it has drained away.
public static class SeaFloods
{
    static readonly List<SeaFlood> running = new();

    public static IReadOnlyList<SeaFlood> Running => running;

    public static void Told(SeaFlood flood) => running.Add(flood);

    public static void Drop(double world) => running.RemoveAll(f => f.Over(world));

    public static void Clear() => running.Clear();
}
