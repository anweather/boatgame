// The crossing's scene part (-somebody-knows): one object that draws the shores' signs far off, laid for the shader it holds, which a build would leave out otherwise. The rest of the crossing makes itself when the game starts.
using UnityEngine;

public class CrossingPart : ScenePart
{
    public override int Order => 1420;

    public override void Lay(SceneBuild scene) => new GameObject("Shores' signs").AddComponent<ShoreSignsShown>().look = Shader.Find("Boat/Shore Sign");
}
