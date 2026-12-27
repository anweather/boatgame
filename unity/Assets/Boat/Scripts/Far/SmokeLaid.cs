using UnityEngine;

// The places a village's smoke is laid by where it stands beside its great tree, handed to its shader (Air/Shaders/BesideCrown.hlsl): the crown as its trunk's place, its reach and its underside's height, and the hearth. The same for the village fire's own smoke and for the far one.
public static class SmokeLaid
{
    static readonly int CrownId = Shader.PropertyToID("_SmokeCrown"), HearthId = Shader.PropertyToID("_SmokeHearth");

    public static void Lay(MaterialPropertyBlock block, Vector4 crown, Vector3 hearth, bool handsOver)
    {
        block.SetVector(CrownId, crown);
        block.SetVector(HearthId, new Vector4(hearth.x, hearth.z, handsOver ? SmokeOrder.HandsOverFrom : 0f, SmokeOrder.HandsOverTill));
    }
}
