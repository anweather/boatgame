using UnityEngine;

// The walls the sea stands between, told to its shader (brief 421, Shaders/SeaWalls.hlsl) by whoever knows of such a place; told of none, the shader has it not compiled in.
public static class SeaWalls
{
    public const string Keyword = "SEA_WALLS";
    static readonly int AtId = Shader.PropertyToID("_SeaWallsAt"), ById = Shader.PropertyToID("_SeaWallsBy"), HighId = Shader.PropertyToID("_SeaWallsHigh"), RockId = Shader.PropertyToID("_SeaWallsRock"), LineId = Shader.PropertyToID("_SeaWallsLine");

    public static void Stand(Vector4 at, Vector4 by, Vector4 high, Vector4 rock, Vector4[] line)
    {
        Shader.SetGlobalVector(AtId, at);
        Shader.SetGlobalVector(ById, by);
        Shader.SetGlobalVector(HighId, high);
        Shader.SetGlobalVector(RockId, rock);
        Shader.SetGlobalVectorArray(LineId, line);
        Shader.EnableKeyword(Keyword);
    }

    public static void None() => Shader.DisableKeyword(Keyword);
}
