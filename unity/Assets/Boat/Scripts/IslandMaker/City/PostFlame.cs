using UnityEngine;

// A great city's lamp posts and panes after dark as they are drawn (#1790), the one set of numbers the game (CityLamps, the window shader) and the test bench both read: a flame a small tongue seen through from both its faces, deep at its foot and yellow at its tip, no brighter than the screen can hold with its colour kept (ToneCurve), since what is far past white is drawn white whatever its hue; and how strong and wide the real light of the few posts nearest the eye is.
public static class PostFlame
{
    public const float Bright = 0.4f, Wide = 0.075f, High = 0.16f, Foot = 0.35f, Tip = 0.85f, LightReach = 11f, LightBright = 2.2f, LightWithin = 45f, ComesOnOver = 0.25f, PaneBright = 0.45f;
    public const int Lights = 4;

    public static KitSolid Shape(Vector3 head) => new(SolidShape.Cone, CityLooks.Window, -1, head, new Vector3(Wide, High, Wide), Quaternion.identity, 0, 0f, BoneForm.Plain);

    public static Color At(Color flame, float up)
    {
        float k = Mathf.Lerp(Foot, Tip, Mathf.Clamp01(up));
        return new Color(flame.r * Mathf.Lerp(0.95f, 1f, up), flame.g * k, flame.b * k * k, 1f);
    }

    public static float Up(Vector3 head, Vector3 at) => Mathf.Clamp01((at.y - head.y) / High + 0.5f);
}
