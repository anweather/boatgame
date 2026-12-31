using System.Collections.Generic;
using UnityEngine;

// How far the fires near the eye have burnt down, told by whoever knows (a village's hearths by the hour, a city's rooms by their doors, a supper's fire, a fire somebody is lighting) and read by the kit's shader for the coals that lie in them (KitEmberGlow): 1 a fire in full burn, a banked one a third, 0 out. A coal by no fire that is told of glows as in full burn. What is told is good for Lasts seconds, so a place that has gone needs no word.
public sealed class EmberBook
{
    public const int Most = 16;
    public const float Wide = 1.4f, Lasts = 3f, DayTakes = 0.25f;

    public static readonly EmberBook Here = new();

    readonly Dictionary<object, (double at, List<Vector4> fires)> told = new();
    readonly List<Vector4> near = new();
    readonly List<object> gone = new();

    public readonly Vector4[] fires = new Vector4[Most];

    public void Begin(object who, double now)
    {
        var own = told.TryGetValue(who, out var known) ? known.fires : new List<Vector4>();
        own.Clear();
        told[who] = (now, own);
    }

    public void Say(object who, Vector3 at, float burns) => told[who].fires.Add(new Vector4(at.x, at.y, at.z, Mathf.Clamp01(burns)));

    public void Rooms(object who, double now, IReadOnlyList<Vector4> rooms, int count, float full)
    {
        Begin(who, now);
        for (int i = 0; i < count; i++)
            if (rooms[i].w > 0f) Say(who, rooms[i], Mathf.Sqrt(rooms[i].w / full));
    }

    public int Nearest(Vector3 eye, double now)
    {
        near.Clear();
        gone.Clear();
        foreach (var (who, (at, own)) in told)
            if (now - at > Lasts || now < at) gone.Add(who);
            else near.AddRange(own);
        foreach (var who in gone) told.Remove(who);
        if (near.Count > Most) near.Sort((a, b) => ((Vector3)a - eye).sqrMagnitude.CompareTo(((Vector3)b - eye).sqrMagnitude));
        int count = Mathf.Min(Most, near.Count);
        for (int i = 0; i < count; i++) fires[i] = near[i];
        return count;
    }
}
