using System.Collections.Generic;
using UnityEngine;

// The sea's dangers at a place that come and go (R46): what lies on the water for a while and is not the seed's own (a cast iceberg, a rogue wave), each put by what made it under its own key with where it is, how far it reaches and the world's time it lasts until, put again as it moves and taken away when it is gone; anything may read those near a place (Near), the hurry's look among them (HurryDangers). Each play session begins with none (Reset).
public static class SeaDangers
{
    public enum Kind { Ice, Wave, Rock }

    public readonly struct Danger
    {
        public readonly Kind kind;
        public readonly Vector2 at;
        public readonly float reach;
        public readonly double until;

        public Danger(Kind kind, Vector2 at, float reach, double until)
        {
            this.kind = kind;
            this.at = at;
            this.reach = reach;
            this.until = until;
        }

        public bool Holds(double world) => world < until;
    }

    static readonly Dictionary<object, Danger> put = new();

    public static int Count => put.Count;

    public static void Put(object key, Danger danger) => put[key] = danger;

    public static void Remove(object key) => put.Remove(key);

    public static void Near(Vector2 at, float far, double world, List<Danger> into)
    {
        into.Clear();
        foreach (var d in put.Values)
            if (d.Holds(world) && World.Distance(at, d.at) <= far + d.reach) into.Add(d);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() => put.Clear();
}
