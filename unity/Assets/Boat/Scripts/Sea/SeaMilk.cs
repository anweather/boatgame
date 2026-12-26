// The sea milky with fine chalk before a fresh fall (#1660): the one patch of it near the eye handed to the sea's shader (SeaChalkMilk.hlsl), and the sea's variant for what is met (LooksCompiled) drawn while there is one.
using UnityEngine;

public static class SeaMilk
{
    static readonly int Id = Shader.PropertyToID("_SeaChalkMilk");

    public static void Show(Vector4 middleReachThick)
    {
        Shader.SetGlobalVector(Id, middleReachThick);
        LooksCompiled.Milk(middleReachThick.w > 0f);
    }
}
