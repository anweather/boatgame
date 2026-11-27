// The city scene's own part (C38): the city of the scene (CityScene) and the material its signs are lettered in (URP's unlit, clipped by the font's own alpha, its back culled; C39), laid only into the city's scene (ModuleScenes' "City"), never the sailing test.
using UnityEngine;

public class CityPart : ScenePart
{
    public override int Order => 1400;

    public override bool Wanted => false;

    public override void Lay(SceneBuild scene)
    {
        var city = new GameObject("City").AddComponent<CityScene>();
        var letters = SceneKit.Mat("City letters", Shader.Find("Universal Render Pipeline/Unlit"), new Color(0.08f, 0.06f, 0.04f));
        letters.SetFloat("_AlphaClip", 1f);
        letters.SetFloat("_Cutoff", 0.5f);
        letters.SetFloat("_Cull", 2f);
        letters.EnableKeyword("_ALPHATEST_ON");
        city.letters = letters;
    }
}
