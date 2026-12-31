using UnityEngine;

// A thing in the kit's paint that gives light of its own, a coal or a lamp's glass: its colour, and how bright it is beside what falls on it. It goes by the kit shader's _KitGlow, a number each thing drawn has for itself, and by no word of the material: the word for a glow (_EMISSION) is off in every material of the kit, so a build has no such form, and a colour given to it is not seen.
public static class KitGlows
{
    static readonly int BaseId = Shader.PropertyToID("_BaseColor"), GlowId = Shader.PropertyToID("_KitGlow");
    static MaterialPropertyBlock block;

    public static Vector4 Of(float bright) => new(0f, 0f, bright, 0f);

    public static void Give(Renderer drawn, Color colour, float bright)
    {
        block ??= new MaterialPropertyBlock();
        block.SetColor(BaseId, colour);
        block.SetVector(GlowId, Of(bright));
        drawn.SetPropertyBlock(block);
    }
}
