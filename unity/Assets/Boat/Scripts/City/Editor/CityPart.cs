// The city scene's own part (C38): the city of the scene (CityScene) with the material its signs are lettered in (URP's unlit, clipped by the font's own alpha, its back culled; C39), the shader its try-works' smoke is drawn in (the village's, C53), the shader its far doorways' dark is drawn in (C66), and the raft and the player laid where the city's scene first puts them, just off the city's island (CityScene.OffshoreOff past its reach on its seed), so the scene's start moves neither 100 km (C40), in the scene's own places, shifted from the world as the scene will be (CityScene.ShiftFor, F38); laid only into the city's scene (ModuleScenes' "City"), never the sailing test.
using UnityEngine;

public class CityPart : ScenePart
{
    public override int Order => 1400;

    public override bool Wanted => false;

    public override void Lay(SceneBuild scene)
    {
        var city = new GameObject("City").AddComponent<CityScene>();
        var letters = SceneKit.Mat("City letters", Shader.Find("Universal Render Pipeline/Unlit"), new Color(0.08f, 0.06f, 0.04f));
        letters.SetFloat("_AlphaClip", 1f);
        letters.SetFloat("_Cutoff", 0.5f);
        letters.SetFloat("_Cull", 2f);
        letters.EnableKeyword("_ALPHATEST_ON");
        city.letters = letters;
        city.smoke = Shader.Find("Boat/Smoke");
        city.fade = Shader.Find("Boat/PersonFade");
        city.doorwayDark = Shader.Find("Boat/DoorwayDark");
        city.windows = Shader.Find("Boat/City Windows");
        city.farLights = Shader.Find("Boat/Far Lights");
        city.glow = SceneKit.Mat("City lamp glow", Shader.Find("Universal Render Pipeline/Unlit"), CityNights.WarmFlame);
        var placed = MadeIslands.Use(new IslandWorld()).CityOf(CityScene.Seed, CityScene.Theme);
        if (placed == null) return;
        var middle = placed.centre - CityScene.ShiftFor(placed.centre);
        var off = new Vector3(middle.x, 0f, middle.y + placed.recipe.Reach + CityScene.OffshoreOff);
        foreach (var b in Object.FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (b.IsTheRaft) b.transform.SetPositionAndRotation(off, Quaternion.LookRotation(Vector3.back));
        foreach (var crew in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            if (crew is ILandCrew)
            {
                crew.transform.position = off + Vector3.up * 1f;
                break;
            }
    }
}
