using UnityEngine;

// A skin that says nowhere where it lies on its paint's picture (a great city's walls, #480): a picture read there gives its first dot for all of the skin (Tarred's a thirtieth of its colour), so it is drawn with no picture, in the look's own colour, which is what the picture's mean is held to elsewhere. It costs no corner a place and no draw. A look with places of its own, plaited, cut or missing keeps its picture.
public static class KitEven
{
    public static bool Is(KitMesh.Skin k) => !k.Painted && k.look != CityLooks.Missing && !Plaited(k.look) && System.Array.IndexOf(CityLooks.CutSheets, k.look) < 0;

    static bool Plaited(string look) => KitMesh.Outdoors(look) is CityLooks.Plait or CityLooks.OldPlait;

    public static Color ColourOf(string look) => KitMesh.ColourOf(KitMesh.Outdoors(look));
}
