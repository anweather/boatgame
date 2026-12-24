using System.Collections.Generic;
using UnityEngine;

// The seats somebody set at the views of islands where nobody lives (-somebody-knows): whoever lays them answers which are near a place, in the scene, each with the way it faces, and the sailor sits down on them as on a village's bench. None while nobody answers.
public static class ViewSeats
{
    public static System.Func<Vector3, IReadOnlyList<TownWalk.Rest>> Near;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() => Near = null;

    public static IReadOnlyList<TownWalk.Rest> At(Vector3 place) => Near?.Invoke(place) ?? System.Array.Empty<TownWalk.Rest>();
}
