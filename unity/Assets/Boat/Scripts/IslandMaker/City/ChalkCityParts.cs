using UnityEngine;

// What the chalk city's buildings share: its looks, the measures of a flint wall, and its straw roof: two thick slopes under a ridge cap, the walls carried up to its underside and its gables standing in the walls' own plane, so no light shows under the eaves.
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

    public const float StrawThick = 0.26f, RidgeHalf = 0.5f, RidgeProud = 0.06f, GableThick = 0.35f, EavesOut = 0.05f;

    public static void StrawRoof(KitRecipe r, string gable, Vector3 lo, float wide, float deep, float rise, bool ridgeAlongZ, float overSide, float overEnd, float doorway = 0f)
    {
        r.Begin(KitPart.ShingleRoof, RoofStraw);
        float span = ridgeAlongZ ? wide : deep, run = ridgeAlongZ ? deep : wide, half = span * 0.5f, steep = rise / half, slope = Mathf.Sqrt(half * half + rise * rise), angle = Mathf.Atan2(rise, half);
        Vector3 At(float across, float y, float along) => lo + (ridgeAlongZ ? new Vector3(across, y, along) : new Vector3(along, y, across));
        Vector3 Sized(float across, float y, float along) => ridgeAlongZ ? new Vector3(across, y, along) : new Vector3(along, y, across);
        float sin = rise / slope, cos = half / slope, cut = Mathf.Max(0f, StrawThick * sin - EavesOut) / cos, length = slope - cut;
        for (int side = -1; side <= 1; side += 2)
        {
            var middle = new Vector2(half - half * (cut + length * 0.5f) / slope + sin * StrawThick * 0.5f, rise * (cut + length * 0.5f) / slope + cos * StrawThick * 0.5f);
            float turned = angle * Mathf.Rad2Deg * (side < 0 ? 1f : -1f);
            r.Add(SolidShape.Box, RoofStraw, At(half + side * middle.x, middle.y, run * 0.5f), Sized(length, StrawThick, run), ridgeAlongZ ? Quaternion.Euler(0f, 0f, turned) : Quaternion.Euler(-turned, 0f, 0f), 0, KitParts.ShingleCourse);
        }
        float cap = Mathf.Min(RidgeHalf, half * 0.5f), top = rise + StrawThick / cos + RidgeProud / cos;
        r.Add(SolidShape.Prism, CityLooks.RidgeStraw, At(half, top - cap * steep * 0.5f, run * 0.5f), new Vector3(cap * 2f, cap * steep, run - 0.02f), ridgeAlongZ ? Quaternion.identity : Quaternion.Euler(0f, 90f, 0f));
        if (gable == null) return;
        float under = overSide * steep, wall = span - overSide * 2f, thick = Mathf.Min(GableThick, wall * 0.5f), from = overEnd, to = run - overEnd;
        r.Begin(KitPart.Wall, gable);
        for (int end = 0; end < 2; end++)
        {
            float z = end == 0 ? from + thick * 0.5f : to - thick * 0.5f;
            r.Add(SolidShape.Prism, gable, At(half, (under + rise) * 0.5f, z), new Vector3(wall, rise - under, thick), ridgeAlongZ ? Quaternion.identity : Quaternion.Euler(0f, 90f, 0f));
            if (under > 0.02f && end == 0 && doorway > 0f)
                for (int hand = -1; hand <= 1; hand += 2)
                    r.Add(SolidShape.Box, gable, At(half + hand * (wall + doorway) * 0.25f, under * 0.5f, z), Sized((wall - doorway) * 0.5f, under, thick), Quaternion.identity);
            else if (under > 0.02f) r.Add(SolidShape.Box, gable, At(half, under * 0.5f, z), Sized(wall, under, thick), Quaternion.identity);
            if (under > 0.02f) r.Add(SolidShape.Box, gable, At(end == 0 ? overSide + thick * 0.5f : span - overSide - thick * 0.5f, under * 0.5f, run * 0.5f), Sized(thick, under, to - from - thick * 2f), Quaternion.identity);
        }
    }
}
