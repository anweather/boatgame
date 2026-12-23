using UnityEngine;

// The low sun's light on the land as every shader of it reads it (Shaders/LowSun.hlsl, #1644), written by the sky late in the day (EveningLight): how many times the sun on the land is raised, so the sea can take it as it was; how much of the sun a hill or a wood standing off from the eye lets by, the metres off from which it begins and at which it is whole, and how much of a low sun a blade of grass standing up in it catches. All 0, the light is as it was.
public static class LowSunLight
{
    static readonly int Id = Shader.PropertyToID("_LowSun"), RaisedId = Shader.PropertyToID("_LowSunRaised");

    public static void Set(float raised, float through, float from, float whole, float blades)
    {
        Shader.SetGlobalFloat(RaisedId, raised);
        Shader.SetGlobalVector(Id, new Vector4(through, from, whole, blades));
    }
}
