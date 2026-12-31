using System;
using UnityEngine;

// The coals of every fire the kit draws (the look CityLooks.Ember, whatever it is laid under): they give light of their own by their colour alone, whose alpha is nought where every other look's is one, so a coal glows in whatever larger shape it is drawn into, a room, a street, a town far off, for no draw more. Whoever colours a shape by looks, in a material of the look's own or in a table or a palette of many, puts the colour through In, and the material through KitGlows.Embers; the kit's shader does the rest (KitEmbers.hlsl).
public static class KitEmbers
{
    public static bool Is(string look) => look != null && look.StartsWith(CityLooks.Ember, StringComparison.Ordinal);

    public static Color In(string look, Color colour) => Is(look) ? new Color(colour.r, colour.g, colour.b, 0f) : colour;
}
