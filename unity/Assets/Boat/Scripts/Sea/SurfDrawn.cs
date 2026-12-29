using UnityEngine;

// How much of the drawn island's surf the sea's shaders draw (F45, SurfShown): the one writer of _SeaBedShown, and of what lies on the sea's floor there (#1819, SEA_MET; nothing for an island without), set by the islands' surf step beside the bed it hands the sea.
public static class SurfDrawn
{
    static readonly int ShownId = Shader.PropertyToID("_SeaBedShown"), LiesId = Shader.PropertyToID("_SeaFloorLies");

    public static void Shown(float share) => Shader.SetGlobalFloat(ShownId, share);

    public static void Floor(Texture lies)
    {
        LooksCompiled.SeaOverDirt(lies != null);
        if (lies != null) Shader.SetGlobalTexture(LiesId, lies);
    }
}
