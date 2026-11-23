// The sound's scene part (R02): the world's sounds (wind, wash, rain, landings) and the sounds of deeds, on the sea's object.
using UnityEngine;

public class SoundPart : ScenePart
{
    public override int Order => 310;

    public override void Lay(SceneBuild scene)
    {
        var sea = scene.Get<Sea>("sea");
        sea.gameObject.AddComponent<WorldSound>();
        sea.gameObject.AddComponent<DeedSound>();
    }
}
