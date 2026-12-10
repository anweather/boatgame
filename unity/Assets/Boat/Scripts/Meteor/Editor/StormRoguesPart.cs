// The great storm's rogue waves' scene part (B163): the watch for a rogue due near the crew, on the sea's object, laid just after the sea (SeaPart), which cannot name the meteor's module.
public class StormRoguesPart : ScenePart
{
    public override int Order => 306;

    public override void Lay(SceneBuild scene) => scene.Get<Sea>("sea").gameObject.AddComponent<StormRoguesComing>();
}
