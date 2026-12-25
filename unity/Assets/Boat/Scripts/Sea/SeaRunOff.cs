using UnityEngine;

// The brown water that streams carry out after rain, handed to the sea (#1748; Shaders/SeaRunOff.hlsl draws it): up to Most fans, each a mouth, the way out of it, how far the water has come, how thick it is and how far the drift has carried its end. The sea's shader has its part compiled in (Keyword) only while a fan is near.
public static class SeaRunOff
{
    public const string Keyword = "SEA_RUN_OFF";
    public const int Most = 4;

    static readonly int FansId = Shader.PropertyToID("_SeaFans"), WaysId = Shader.PropertyToID("_SeaFanWays");
    static readonly Vector4[] fans = new Vector4[Most], ways = new Vector4[Most];

    public static void Lay(int k, Vector2 mouth, Vector2 seaward, float reach, float strength, Vector2 drifted)
    {
        fans[k] = new Vector4(mouth.x, mouth.y, reach, strength);
        ways[k] = new Vector4(seaward.x, seaward.y, drifted.x, drifted.y);
    }

    public static void Shown()
    {
        Shader.SetGlobalVectorArray(FansId, fans);
        Shader.SetGlobalVectorArray(WaysId, ways);
        if (!Shader.IsKeywordEnabled(Keyword)) Shader.EnableKeyword(Keyword);
    }

    public static void None()
    {
        if (Shader.IsKeywordEnabled(Keyword)) Shader.DisableKeyword(Keyword);
    }
}
