// The player's scene part (R02, D7): the player aboard the first boat with two hands, its skin and sleeve, and the helm handed to it.
using UnityEngine;
using static SceneKit;

public class SailorPart : ScenePart
{
    public override int Order => 1300;

    public override void Lay(SceneBuild scene)
    {
        var sailor = new GameObject("Sailor").AddComponent<Sailor>();
        var helm = scene.Get<Helm>("helm");
        sailor.view = scene.Get<Camera>("camera");
        sailor.boat = scene.Get<Boat[]>("boats")[0];
        sailor.handMaterial = Mat("Skin", Lit(), new Color(0.78f, 0.58f, 0.44f), smoothness: 0.3f);
        sailor.sleeveMaterial = Mat("Sleeve", Lit(), new Color(0.55f, 0.5f, 0.42f), smoothness: 0.1f);
        helm.sailor = sailor;
        helm.overview = scene.Get<BoatCamera>("overview");
        helm.aboard = true;
    }
}
