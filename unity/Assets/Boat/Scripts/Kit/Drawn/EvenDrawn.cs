using System.Collections.Generic;
using UnityEngine;

// The materials of skins with no places on their paint's picture (KitEven, a great city's walls, #480): the paint's own material without its picture, in the look's own colour, one a look kept for every caller.
public static class EvenDrawn
{
    static readonly int LeafLetsId = Shader.PropertyToID("_DetailNormalMapScale");
    static readonly Dictionary<string, Material> made = new();

    public static Material Of(string look)
    {
        if (made.TryGetValue(look, out var known) && known != null) return known;
        var paint = System.Enum.TryParse<KitLook>(KitMesh.PaintOf(look), out var l) && KitDrawn.Paint(l) != null ? l : KitLook.Stone;
        var from = KitDrawn.Paint(paint);
        if (from == null) return null;
        if (made.Count == 0) KitDrawn.Indoors();
        var mat = MaterialFaces.Materials.Averaging(paint, null, KitEven.ColourOf(look), KitDrawn.MeanSide, from.name + " (" + look + ", even)");
        if (mat != null && KitLeaves.Lets(look) is > 0f and var lets) mat.SetFloat(LeafLetsId, 1f + lets);
        if (RainyTowns.On && mat != null) TownRain.Stuff(mat, KitWetLooks.Of(look));
        return made[look] = mat;
    }
}
