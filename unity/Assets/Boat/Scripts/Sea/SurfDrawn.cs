using UnityEngine;

// How much of the drawn island's surf the sea's shaders draw (F45, SurfShown): the one writer of _SeaBedShown, set by the islands' surf step beside the bed it hands the sea.
public static class SurfDrawn
{
    static readonly int ShownId = Shader.PropertyToID("_SeaBedShown");

    public static void Shown(float share) => Shader.SetGlobalFloat(ShownId, share);
}
