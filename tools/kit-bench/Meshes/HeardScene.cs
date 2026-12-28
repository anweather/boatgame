// A first sign of the three cities laid into the bench's scene of a place (`--trade heard:<sign>:<x>/<up>/<z>/<turn>`, its height given; marks as markAboveTheClouds, markInTheCave, markUnderTheSea) by the game's own shapes (HeardShapes).
using System;
using System.Globalization;
using UnityEngine;

public static class HeardScene
{
    const string Marks = "mark";

    public static bool Is(string word) => word.StartsWith("heard:");

    public static (KitRecipe recipe, Vector3 corner, float turn) Of(string word)
    {
        var w = word.Split(':');
        var n = Array.ConvertAll(w[2].Split('/'), s => float.Parse(s, CultureInfo.InvariantCulture));
        var recipe = w[1].StartsWith(Marks) ? HeardShapes.Mark(Enum.Parse<HeardCity>(w[1].Substring(Marks.Length)), 7) : HeardShapes.Of(Enum.Parse<HeardAs>(w[1]), 7);
        return (recipe, new Vector3(n[0], n[1], n[2]), n[3]);
    }
}
