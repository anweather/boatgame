// Life's scene part (R02, D13, D14): the birds of each island's colonies, the animals ashore (#246, drawn only with -animals-ashore), what grows on the reef and the lagoon's bed, and the schools of fish and the packs that hunt them.
using UnityEngine;
using static SceneKit;

public class LifePart : ScenePart
{
    public override int Order => 400;

    public override void Lay(SceneBuild scene)
    {
        new GameObject("Birds").AddComponent<Birds>().material = Instanced("Bird", "Boat/Bird");
        new GameObject("Reef").AddComponent<Reef>().shader = Shader.Find("Boat/Reef");
        new GameObject("Animals ashore").AddComponent<AshoreAnimals>().material = Mat("Ashore", Shader.Find("Boat/Ashore"), Color.white);
        var whales = new GameObject("Whales").AddComponent<Whales>();
        whales.whale = Shader.Find("Boat/Whale");
        whales.spout = Shader.Find("Boat/WhaleSpout");
        new GameObject("Fish").AddComponent<Fish>().material = Instanced("Fish", "Boat/Fish");
    }

    static Material Instanced(string name, string shader)
    {
        var m = Mat(name, Shader.Find(shader), Color.white);
        m.enableInstancing = true;
        return m;
    }
}
