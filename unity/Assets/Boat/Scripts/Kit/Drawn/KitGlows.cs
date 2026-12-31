using UnityEngine;

// A thing in the kit's paint that gives light of its own, a coal or a lamp's glass: its colour, and how bright it is beside what falls on it. It goes by the kit shader's _KitGlow, a number each thing drawn has for itself, and by no word of the material: the word for a glow (_EMISSION) is off in every material of the kit, so a build has no such form, and a colour given to it is not seen. The coals drawn into a larger shape (KitEmbers) glow by the alpha of their colour: Own gives a coal's own material that, Embers tells the material of a table or a palette that one may lie in it, by a number of the material the kit has no other use for (it lays no detail over its paintings).
public static class KitGlows
{
    static readonly int BaseId = Shader.PropertyToID("_BaseColor"), GlowId = Shader.PropertyToID("_KitGlow");
    static MaterialPropertyBlock block;

    public static Vector4 Of(float bright) => new(0f, 0f, bright, 0f);

    static readonly int EmbersId = Shader.PropertyToID("_DetailAlbedoMapScale");

    public static Material Embers(Material holds)
    {
        if (holds != null) holds.SetFloat(EmbersId, 2f);
        return holds;
    }

    public static Material Own(string look, Material own)
    {
        if (own == null || !KitEmbers.Is(look)) return own;
        own.SetColor(BaseId, KitEmbers.In(look, own.GetColor(BaseId)));
        return Embers(own);
    }

    public static void Give(Renderer drawn, Color colour, float bright)
    {
        block ??= new MaterialPropertyBlock();
        block.SetColor(BaseId, colour);
        block.SetVector(GlowId, Of(bright));
        drawn.SetPropertyBlock(block);
    }
}
