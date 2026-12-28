using UnityEngine;

// The walls the sea stands between, told to its shader (brief 421, Shaders/SeaWalls.hlsl) by whoever knows of such a place; told of none, it asks one number and looks no further. Carried by SEA_MET, the word for what is met now and then (LooksCompiled), so a build compiles no form of the sea for it.
public static class SeaWalls
{
    static readonly int AtId = Shader.PropertyToID("_SeaWallsAt"), ById = Shader.PropertyToID("_SeaWallsBy"), HighId = Shader.PropertyToID("_SeaWallsHigh"), RockId = Shader.PropertyToID("_SeaWallsRock"), LineId = Shader.PropertyToID("_SeaWallsLine");

    public static void Stand(Vector4 at, Vector4 by, Vector4 high, Vector4 rock, Vector4[] line)
    {
        Shader.SetGlobalVector(AtId, at);
        Shader.SetGlobalVector(ById, by);
        Shader.SetGlobalVector(HighId, high);
        Shader.SetGlobalVector(RockId, rock);
        Shader.SetGlobalVectorArray(LineId, line);
        LooksCompiled.Walls(true);
    }

    public static void None()
    {
        Shader.SetGlobalVector(ById, Vector4.zero);
        LooksCompiled.Walls(false);
    }
}
