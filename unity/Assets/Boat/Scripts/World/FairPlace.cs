using System;
using System.Collections.Generic;
using UnityEngine;

// Where whoever is saved stands when the save is opened again, if where they are now will not be there: in a basket on its way, on a beam with a rope round them, in the bell half way down. Who keeps such a thing says here where that is (Knows), by the player's number and their feet; nobody having said anything it is where they stand. And who keeps such a thing hears here that a save was opened (Loaded).
public static class FairPlace
{
    sealed class Kept
    {
        public readonly List<Func<int, Vector3, Vector3?>> all = new();
        public Action loaded;
    }

    static readonly Kept kept = new();

    public static event Action Loaded
    {
        add => kept.loaded += value;
        remove => kept.loaded -= value;
    }

    public static void Knows(Func<int, Vector3, Vector3?> says) => kept.all.Add(says);

    public static void Forgets(Func<int, Vector3, Vector3?> says) => kept.all.Remove(says);

    public static Vector3 Of(int who, Vector3 feet)
    {
        foreach (var says in kept.all)
            if (says(who, feet) is { } fair) return fair;
        return WingHeld.Kept(who, feet);
    }

    public static void Opened() => kept.loaded?.Invoke();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        kept.all.Clear();
        kept.loaded = null;
    }
}
