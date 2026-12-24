using UnityEngine;

// The storms about handed to the sea's and the sky's shaders (StormOnTheSea, -storm-on-the-sea), and their words turned on only while one can show.
public sealed class StormOnTheSeaShown
{
    public static readonly bool Switched = CommandLine.Has(StormOnTheSea.Flag);

    static readonly int AtId = Shader.PropertyToID("_SeaBlow"), WayId = Shader.PropertyToID("_SeaBlowWay"), ForceId = Shader.PropertyToID("_SeaBlowForce"), NumbersId = Shader.PropertyToID("_SeaBlowNumbers"), StormId = Shader.PropertyToID("_SeaStorm");
    readonly Vector4[] at = new Vector4[StormOnTheSea.Most], way = new Vector4[StormOnTheSea.Most], force = new Vector4[StormOnTheSea.Most];
    bool shown;
    int readying = LooksCompiled.ReadyFrames;

    public void Set(WeatherCells.Systems systems, Vector2 eye, Vector2 shift, Vector4[] storms, int count)
    {
        if (!Switched) return;
        int blows = StormOnTheSea.Blows(systems, eye, shift, at, way, force);
        bool now = StormOnTheSea.Shows(true, storms, count, blows, eye - shift);
        Shader.SetGlobalVector(StormId, new Vector4(now ? 1f : 0f, blows, 0f, 0f));
        now |= readying > 0;
        if (readying > 0) readying--;
        if (now)
        {
            Shader.SetGlobalVectorArray(AtId, at);
            Shader.SetGlobalVectorArray(WayId, way);
            Shader.SetGlobalVectorArray(ForceId, force);
            Shader.SetGlobalVector(NumbersId, StormOnTheSea.Numbers);
        }
        if (now == shown) return;
        shown = now;
        LooksCompiled.Storm(now);
        if (now) Shader.EnableKeyword(SkyParts.Storm);
        else Shader.DisableKeyword(SkyParts.Storm);
    }
}
