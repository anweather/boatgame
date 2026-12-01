// The great cities in the sailing world (C68): an object holding what a city laid in the world draws with (CitiesInWorld: its signs' letters, its try-works' smoke, its people's fading, its far doorways' dark, its lamps' glow and its lights seen from far off (F46), as the city's own scene part gives them) and the kit's paints its look draws with (KitPaints); laid into the sailing test, never the city's own scene (which lays its own city, CityPart). It lays a city only with the island maker's islands on.
using UnityEngine;

public class CitiesPart : ScenePart
{
    public override int Order => 1400;

    public override void Lay(SceneBuild scene)
    {
        var cities = new GameObject("Cities in the world").AddComponent<CitiesInWorld>();
        var letters = SceneKit.Mat("City letters", Shader.Find("Universal Render Pipeline/Unlit"), new Color(0.08f, 0.06f, 0.04f));
        letters.SetFloat("_AlphaClip", 1f);
        letters.SetFloat("_Cutoff", 0.5f);
        letters.SetFloat("_Cull", 2f);
        letters.EnableKeyword("_ALPHATEST_ON");
        cities.letters = letters;
        cities.smoke = Shader.Find("Boat/Smoke");
        cities.fade = Shader.Find("Boat/PersonFade");
        cities.doorwayDark = Shader.Find("Boat/DoorwayDark");
        cities.glow = SceneKit.Mat("City lamp glow", Shader.Find("Universal Render Pipeline/Unlit"), CityLamps.Flame);
        cities.farLights = Shader.Find("Boat/Far Lights");
        cities.windows = Shader.Find("Boat/City Windows");
        WorkbenchPart.Paints(cities.gameObject);
    }
}
