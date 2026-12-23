// The legends' scene part (R02, #1633, #1635): the one object that shows the great bird's shadow and the tracks that glow. It does nothing without -legends.
using UnityEngine;

public class LegendPart : ScenePart
{
    public override int Order => 410;

    public override void Lay(SceneBuild scene)
    {
        new GameObject("Legends").AddComponent<Legends>().marks = Shader.Find("Boat/Ground Marks");
    }
}
