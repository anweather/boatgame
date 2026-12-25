// The sea milky with fine chalk before a fresh fall (#1660): the one patch of it near the eye handed to the sea's shader (SeaChalkMilk.hlsl), and the sea's milky variant drawn only while there is one.
using UnityEngine;
using UnityEngine.Rendering;

public static class SeaMilk
{
    static readonly int Id = Shader.PropertyToID("_SeaChalkMilk");
    static readonly GlobalKeyword Milky = GlobalKeyword.Create("SEA_CHALK_MILK");

    public static void Show(Vector4 middleReachThick)
    {
        bool there = middleReachThick.w > 0f;
        Shader.SetKeyword(Milky, there);
        if (there) Shader.SetGlobalVector(Id, middleReachThick);
    }
}
