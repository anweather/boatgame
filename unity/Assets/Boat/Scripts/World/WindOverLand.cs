using System;
using UnityEngine;

// The wind over the land as any module may ask for it (I33): the way it blows toward (east, north) at its speed in metres a second, which the game hands in from the sea's weather, so a module that does not use the sky (the valley isle's chemistry, whose fire runs downwind) finds it here; still until then. Steady is the belt wind a world's seed fixes at a place, whatever the weather, for the island maker (#1208).
public static class WindOverLand
{
    public static Func<Vector2> Toward { get; set; }
    public static Func<int, Vector2, Vector2> Steady { get; set; }

    public static Vector2 Now => Toward?.Invoke() ?? Vector2.zero;
}
