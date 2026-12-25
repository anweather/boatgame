using UnityEngine;

// What the buildings on the giant's back share: its looks, the pads and poles that carry a wall, a slope of thatch and a scale laid on.
public static class GiantCityParts
{
    public const string Scale = "giant.scale", Pearl = "giant.pearl", Weed = "giant.weed", Thicket = "giant.thicket", Barnacle = "giant.barnacle", Rope = CityLooks.Rope;
    public const float Inset = 0.45f;

    public static void Pad(KitRecipe r, Vector3 at) => KitParts.Footing(r, Barnacle, at, 0.18f, 0.24f, Mathf.RoundToInt(at.x * 13f + at.z * 7f), 5);

    public static void Pole(KitRecipe r, Vector3 foot, float high)
    {
        Pad(r, foot);
        KitParts.Post(r, Thicket, foot + Vector3.up * 0.15f, high - 0.15f, 0.12f);
        KitParts.Lashing(r, foot + Vector3.up * (high - 0.1f), 0.12f);
    }

    public static void Slope(KitRecipe r, string look, float x0, float x1, float z0, float y0, float z1, float y1, float thick)
    {
        float run = z1 - z0, fall = y0 - y1;
        r.Begin(KitPart.Panel, look);
        r.Add(SolidShape.Box, look, new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, thick, Mathf.Sqrt(run * run + fall * fall)), Quaternion.Euler(Mathf.Atan2(fall, run) * Mathf.Rad2Deg, 0f, 0f));
    }

    public static void ScaleOn(KitRecipe r, Vector3 at, float tilt, float size = 0.35f)
    {
        r.Begin(KitPart.Panel, Scale);
        r.Add(SolidShape.Dome, Scale, at, new Vector3(size, 0.1f, size * 0.85f), Quaternion.Euler(tilt, 0f, 0f));
    }
}
