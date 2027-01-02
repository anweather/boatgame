using UnityEngine;

// The great wheel in the gatehouse as a pair of hands finds it (702): one looks at its rim and holds it, and the side one has hold of comes down. The right side brings the gate up, the left lets it down. While it turns the hand goes with the rim, from high to low, then takes hold higher up again. In the wheel's own metres: x to the right of whoever stands before it, y up, both from its middle.
public static class DamWheel
{
    public const float Turns = 5f, Reaches = 2.6f, Rim = DamGatehouse.WheelRound, Beside = 0.22f, HighGrip = 48f, LowGrip = -38f, Apart = 24f, Past = 0.45f;

    public static float Angle(float opened) => -opened * Turns * 360f;

    public static Vector2? Met(Vector3 eye, Vector3 look)
    {
        if (eye.z >= -0.05f || look.z <= 0.05f) return null;
        float far = -eye.z / look.z;
        var at = new Vector2(eye.x + look.x * far, eye.y + look.y * far);
        return far <= Reaches && at.magnitude < Rim + Past ? at : null;
    }

    public static int Way(Vector2 at) => at.x > Beside ? 1 : at.x < -Beside ? -1 : 0;

    public static Vector2 Grip(int way, int hand, float opened)
    {
        float turned = Mathf.Repeat(opened * Turns * 360f * way, HighGrip - LowGrip), high = HighGrip - turned - (hand == 0 == way > 0 ? Apart : 0f);
        float a = high * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(a) * way, Mathf.Sin(a)) * Rim;
    }
}
