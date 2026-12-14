// The ice wall's calvings' scene part (W05): the watch that plays each calving near the eye, on the sea's object beside the ice wall it cuts its slabs from, laid just after the sea (SeaPart), which cannot name the meteor's module.
public class IceCalvingsPart : ScenePart
{
    public override int Order => 307;

    public override void Lay(SceneBuild scene)
    {
        var calvings = scene.Get<Sea>("sea").gameObject.AddComponent<IceCalvings>();
        calvings.spray = UnityEngine.Shader.Find("Boat/IceSpray");
    }
}
