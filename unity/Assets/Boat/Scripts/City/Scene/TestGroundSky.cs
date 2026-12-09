using UnityEngine;

// The test ground's sky held at an hour (C143): the scene's sun turned, coloured and set to the hour's strength (TestGroundLight), the sky's light round it and the haze; the procedural sky follows the sun. Facing is where the eye looks, so golden hour's sun stands behind what it sees.
public static class TestGroundSky
{
    public static void Hold(TestGroundLight light, Vector3 facing)
    {
        var sun = RenderSettings.sun;
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.LookRotation(light.SunTravels(facing));
            sun.color = light.sun;
            sun.intensity = light.strength;
        }
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = light.sky;
        RenderSettings.ambientEquatorColor = light.horizon;
        RenderSettings.ambientGroundColor = light.ground;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = light.haze;
        RenderSettings.fogColor = light.hazeColour;
        DynamicGI.UpdateEnvironment();
    }
}
