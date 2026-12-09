using UnityEngine;

// The test ground's sky held at an hour (C143): the scene's sun turned, coloured and set to the hour's strength (TestGroundLight), the sky's light round it and the haze; the procedural sky (the scene's own "Test ground sky" material) follows the sun, its air, tint and exposure the hour's; the sky's colour low and high handed to the river's water (_TestGroundSkyLow, _TestGroundSkyHigh). Facing is where the eye looks, so golden hour's sun stands behind what it sees.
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
        var sky = RenderSettings.skybox;
        if (sky != null && sky.HasProperty("_AtmosphereThickness"))
        {
            sky.SetFloat("_AtmosphereThickness", light.air);
            sky.SetColor("_SkyTint", light.tint);
            sky.SetFloat("_Exposure", light.exposure);
            sky.SetFloat("_SunSize", light.disc);
        }
        Shader.SetGlobalColor("_TestGroundSkyLow", light.skyLow);
        Shader.SetGlobalColor("_TestGroundSkyHigh", light.skyHigh);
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
