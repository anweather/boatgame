// The city scene's own part (C38): the city of the scene (CityScene), laid only into the city's scene (ModuleScenes' "City"), never the sailing test.
using UnityEngine;

public class CityPart : ScenePart
{
    public override int Order => 1400;

    public override bool Wanted => false;

    public override void Lay(SceneBuild scene)
    {
        new GameObject("City").AddComponent<CityScene>();
    }
}
