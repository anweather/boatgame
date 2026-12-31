using System.Collections.Generic;
using UnityEngine;

// The materials of skins with no places on their paint's picture (KitEven, a great city's walls, #480): the paint's own material without its picture, in the look's own colour, one a look kept for every caller; and skins whose looks are drawn with another of their town (CityLook.DrawnWith, the cap town's roofs with its walls, #483) as one mesh in one draw, their colours in a small table.
public static class EvenDrawn
{
    static readonly int LeafLetsId = Shader.PropertyToID("_DetailNormalMapScale");
    static readonly Dictionary<string, Material> made = new();
    static readonly Dictionary<string, ColourTable> tables = new();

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
        return made[look] = KitGlows.Own(look, mat);
    }

    public static ColourTable Table(string shared)
    {
        if (tables.TryGetValue(shared, out var table) && table.look != null) return table;
        if (Of(shared) is not { } from) return null;
        tables[shared] = table = new ColourTable(from, from.name + ", many colours", KitTints.Of(shared));
        KitGlows.Embers(table.look);
        return table;
    }

    public static MeshRenderer Skins(Transform root, string name, List<KitMesh.Skin> skins)
    {
        if (skins.Count == 1) return KitDrawn.Skin(root, name, skins[0], false, homely: false, even: true);
        string shared = KitTogether.DrawnIn(KitTogether.SharedAs(skins[0].look));
        if (Table(shared) is not { } table) return null;
        return KitDrawn.Together(root, name, skins, table, look => Of(KitTogether.DrawnIn(look)), false);
    }
}
