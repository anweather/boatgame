// The sea's own sound's scene part (R25): the sea's sound on the sea's object, laid just after the sea (SeaPart), which lies in the sea's own folder and cannot name the sound.
public class SeaSoundPart : ScenePart
{
    public override int Order => 305;

    public override void Lay(SceneBuild scene) => scene.Get<Sea>("sea").gameObject.AddComponent<SeaSound>();
}
