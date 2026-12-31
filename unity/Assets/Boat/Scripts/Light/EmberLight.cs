using UnityEngine;

// The one writer of what the kit's shader reads of its fires' coals (Materials/Shaders/KitEmbers.hlsl): how much the day takes of their glow, and how far the fires nearest the eye have burnt down (EmberBook).
public static class EmberLight
{
    static readonly int EmbersId = Shader.PropertyToID("_KitEmbers"), FiresId = Shader.PropertyToID("_KitEmberFires");

    public static void Show(Vector3 eye, double now, float day)
    {
        int count = EmberBook.Here.Nearest(eye, now);
        Shader.SetGlobalVector(EmbersId, new Vector4(EmberBook.DayTakes * day, count, 0f, 0f));
        if (count > 0) Shader.SetGlobalVectorArray(FiresId, EmberBook.Here.fires);
    }
}
