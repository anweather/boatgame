using System.Collections.Generic;
using UnityEngine;

// What a look with no painting of its own is truly drawn as on a great city's buildings (#477): their meshes carry no texture places, so the paint's picture is read at its first dot alone, and a colour set for the picture's mean comes out as this share of itself. Measured from the pictures by tools/kit-bench/first-dots.test.mjs, which fails when a picture changes; to go when the near walls are given their places.
public static class KitFirstDots
{
    static readonly Dictionary<string, Vector3> shares = new()
    {
        ["WornPlank"] = new(0.541f, 0.537f, 0.525f),
        ["FreshPlank"] = new(0.359f, 0.355f, 0.354f),
        ["Log"] = new(0.909f, 0.912f, 0.912f),
        ["Pole"] = new(1.034f, 1.053f, 1.053f),
        ["Rope"] = new(0.909f, 0.912f, 0.912f),
        ["Thatch"] = new(0.909f, 0.912f, 0.912f),
        ["Mat"] = new(0.549f, 0.548f, 0.551f),
        ["Cloth"] = new(0.549f, 0.548f, 0.551f),
        ["Sealed"] = new(1.034f, 1.053f, 1.053f),
        ["Tarred"] = new(0.034f, 0.032f, 0.031f),
        ["Adzed"] = new(0.794f, 0.791f, 0.793f),
        ["Sail"] = new(0.549f, 0.548f, 0.551f),
        ["Fish"] = new(0.779f, 0.780f, 0.771f),
    };

    public static Vector3 Of(string look) => shares.TryGetValue(KitMesh.PaintOf(look), out var share) ? share : Vector3.one;
}
