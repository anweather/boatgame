// Life's scene part (R02, D13, D14): the birds of each island's colonies, what grows on the reef and the lagoon's bed, and the schools of fish and the packs that hunt them.
using UnityEngine;

public class LifePart : ScenePart
{
    public override int Order => 400;

    public override void Lay(SceneBuild scene)
    {
        new GameObject("Birds").AddComponent<Birds>().shader = Shader.Find("Boat/Bird");
        new GameObject("Reef").AddComponent<Reef>().shader = Shader.Find("Boat/Reef");
        new GameObject("Fish").AddComponent<Fish>().shader = Shader.Find("Boat/Fish");
    }
}
