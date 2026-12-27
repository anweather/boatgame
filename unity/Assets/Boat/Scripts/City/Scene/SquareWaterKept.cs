using System.Collections.Generic;
using UnityEngine;

// What the water of a city's squares was made with (CitySquaresDrawn): its materials and meshes, let go with the city.
public sealed class SquareWaterKept : MonoBehaviour
{
    readonly List<Object> kept = new();

    public void Keep(params Object[] made) => kept.AddRange(made);

    void OnDestroy()
    {
        foreach (var o in kept) Destroy(o);
    }
}
