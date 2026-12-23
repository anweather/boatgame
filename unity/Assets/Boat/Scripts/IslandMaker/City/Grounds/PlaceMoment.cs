using System;
using System.Collections.Generic;
using UnityEngine;

// A place at one moment of its own clock, for a place that moves by itself (MadePlace.alive; the first is the giant's back, GiantAlive): how high it lifts what stands at a spot, where a drawn corner is then (by its look), which of its pieces is another then, and the water it throws. The kit bench draws a moment, or a film of many (scenes' --time, film.mjs).
public sealed class PlaceMoment
{
    public Func<float, float, float> lift = (_, _) => 0f;
    public Func<Vector3, string, Vector3> moved = (p, _) => p;
    public Func<KitRecipe, KitRecipe> piece = r => r;
    public Func<int, Vector2> sways = _ => Vector2.zero;
    public readonly List<(Vector3 at, float size, bool mist)> spray = new();
}
