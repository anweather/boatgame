// The sea's second scene part (R02), after its sounds: under the water (its colour, the sun's shafts, bubbles), the waterline across the view and its splash (#1506) and the wind seen as lines in the air that ride it.
using UnityEngine;

public class UnderSeaPart : ScenePart
{
    public override int Order => 320;

    public override void Lay(SceneBuild scene)
    {
        var sea = scene.Get<Sea>("sea");
        var under = sea.gameObject.AddComponent<Underwater>();
        under.shader = Shader.Find("Boat/Underwater");
        under.specks = Shader.Find("Boat/Spray");
        var line = sea.gameObject.AddComponent<Waterline>();
        line.shader = Shader.Find("Boat/Waterline");
        line.specks = under.specks;
        sea.gameObject.AddComponent<WindLines>().shader = Shader.Find("Boat/Wind Line");
    }
}
