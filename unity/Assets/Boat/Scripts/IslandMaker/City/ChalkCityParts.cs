using UnityEngine;

// What the chalk city's buildings share: its looks and the measures of a flint wall.
public static class ChalkCityParts
{
    public const string Flint = "chalk.flint", Chalk = "chalk.chalk", Sarsen = "chalk.sarsen", Oak = "chalk.oak", Ash = "chalk.ash", Straw = "chalk.straw", RoofStraw = "chalk.roofstraw", Wool = "chalk.wool";
    public const float Plinth = 0.5f, Thick = KitBuildings.WallThick, Inset = 0.3f;

    public static void Slope(KitRecipe r, string look, float x0, float x1, float y0, float z0, float y1, float z1)
    {
        r.Begin(KitPart.Panel, look);
        var d = new Vector3(0f, y1 - y0, z1 - z0);
        r.Add(SolidShape.Box, look, new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, 0.1f, d.magnitude), Quaternion.FromToRotation(Vector3.forward, d.normalized));
    }
}
