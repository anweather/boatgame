using UnityEngine;

// The flood nearest the eye handed to the sea's shader (SeaFlood.hlsl), and taken from it once it has drained: with none running the shader works nothing out.
public static class SeaFloodDrawn
{
    static readonly int floodId = Shader.PropertyToID("_SeaFlood"), sinceId = Shader.PropertyToID("_SeaFloodSince"), wayId = Shader.PropertyToID("_SeaFloodWay");

    public static void Draw(double world, Vector2 eye)
    {
        SeaFloods.Drop(world);
        SeaFlood? near = null;
        foreach (var f in SeaFloods.Running)
            if (world >= f.Begins && (near is not { } n || (f.at - eye).sqrMagnitude < (n.at - eye).sqrMagnitude)) near = f;
        if (near is not { } on)
        {
            if (Shader.GetGlobalVector(floodId).w > 0f) Shader.SetGlobalVector(floodId, Vector4.zero);
            return;
        }
        Shader.SetGlobalVector(floodId, new Vector4(on.at.x, on.at.y, on.radius, on.high));
        Shader.SetGlobalVector(sinceId, new Vector4((float)(world - on.peaks), on.DrawnBack(world), on.breaks, on.rolls));
        Shader.SetGlobalVector(wayId, new Vector4(on.seaward.x, on.seaward.y, 0f, 0f));
    }
}
