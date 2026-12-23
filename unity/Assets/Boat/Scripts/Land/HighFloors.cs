using System.Collections.Generic;
using UnityEngine;

// The upper floors of buildings a body walks into, told apart from every other floor: a body's look down for its ground begins well over its head (Sailor.Ground), so a floor above it would be taken for the ground it stands on. One listed here counts only once the feet are within Over of it, which is by its stair. None is listed but by a small place with a room upstairs (SmallPlaceShown).
public static class HighFloors
{
    public const float Over = 0.6f;

    static readonly HashSet<Collider> all = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget() => all.Clear();

    public static void Add(Collider floor) => all.Add(floor);

    public static void Drop(Collider floor) => all.Remove(floor);

    public static bool Overhead(Collider floor, float top, float feet) => all.Count > 0 && top > feet + Over && all.Contains(floor);
}
