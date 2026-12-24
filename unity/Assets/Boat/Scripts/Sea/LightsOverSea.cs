using UnityEngine;

// How much of a small light far off is seen from the eye over the seas the scene has now (OverTheSeas has the sums): for the raft's lamp afar, home's great lamp and the villages' fires on a dark night.
public static class LightsOverSea
{
    public static float Seen(Vector3 eye, Vector3 light)
    {
        if (SeaInScene.Handed.InScene is not { } sea) return 1f;
        float level = SkyFaces.SeaLevel, away = new Vector2(light.x - eye.x, light.z - eye.z).magnitude;
        return OverTheSeas.Seen(eye.y - level, light.y - level, away, WorldShapes.Now.Radius, sea.Waves.SignificantHeight);
    }
}
