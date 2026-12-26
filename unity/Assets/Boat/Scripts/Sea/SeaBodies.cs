using UnityEngine;

// The great bodies in the sea handed to its shader (SeaWhale.hlsl, #1502): a face of the sea that whatever lives in it fills each frame (Life/Whales), so the water heaps, washes white and lies smooth where one swims; None when nobody does.
public static class SeaBodies
{
    static readonly int BonesId = Shader.PropertyToID("_SeaWhaleBones"), RoundsId = Shader.PropertyToID("_SeaWhaleRounds"), BowsId = Shader.PropertyToID("_SeaWhaleBows"), PrintsId = Shader.PropertyToID("_SeaWhalePrints"), CountsId = Shader.PropertyToID("_SeaWhales");

    static int readying;

    public static void Show(Vector4[] bones, Vector4[] rounds, Vector4[] bows, Vector4[] prints, int bodies, int printed)
    {
        bool drawn = bodies + printed > 0 || readying-- > 0;
        LooksCompiled.Whale(drawn);
        Shader.SetGlobalVector(CountsId, new Vector4(bodies, printed, 0f, 0f));
        if (!drawn) return;
        Shader.SetGlobalVectorArray(BonesId, bones);
        Shader.SetGlobalVectorArray(RoundsId, rounds);
        Shader.SetGlobalVectorArray(BowsId, bows);
        Shader.SetGlobalVectorArray(PrintsId, prints);
    }

    public static void Ready() => readying = LooksCompiled.ReadyFrames;

    public static void None()
    {
        Shader.SetGlobalVector(CountsId, Vector4.zero);
        LooksCompiled.Whale(false);
    }
}
