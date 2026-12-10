using UnityEngine;

// The looks of growth over old stone (B154, the forest island's old shrine): moss as the leaf's swatch over a stone's material with the moss's painting, and roots as the bark's swatch over a log's; made from the library's own materials, each new for its caller.
public static class Overgrown
{
    public const float MossGloss = 0.05f;

    public static Material Moss(Material stone, Texture2D painting)
    {
        var m = new Material(stone) { name = "Moss", hideFlags = HideFlags.DontSave };
        m.SetTexture("_BaseMap", painting);
        m.SetColor("_BaseColor", Swatches.Of(Substance.Leaf).colour);
        m.SetFloat("_Smoothness", MossGloss);
        return m;
    }

    public static Material Roots(Material log)
    {
        var m = new Material(log) { name = "Roots", hideFlags = HideFlags.DontSave };
        m.SetColor("_BaseColor", Swatches.Of(Substance.Wood, form: SwatchForm.Bark).colour);
        return m;
    }
}
