using UnityEngine;

// The overview's and the autopilot's plain sums (out of BoatCamera and Autopilot, R47): the heading held off the wind and the rudder put over toward it with a little damping, how many bail, the sheet eased toward its best, and the camera that follows the boat at the helm (looking round it, coming closer or standing off, following its heading slowly and staying above the sea); BoatCamera and Autopilot read the devices and the boat and set these.
public static class HelmSums
{
    public const float LooksBy = 0.15f, PadTurns = 120f, PadTilts = 80f, LowestLook = -5f, HighestLook = 80f, Closer = 0.88f, Further = 1.14f, Follows = 8f, Turns = 1.5f, AboveSea = 0.8f, TrimsBy = 40f;

    public static Vector3 HeadingWanted(Vector3 wind, float offWind)
    {
        var from = -new Vector3(wind.x, 0f, wind.z).normalized;
        return Quaternion.Euler(0f, offWind, 0f) * from;
    }

    public static float Steered(bool steers, Vector3 fwd, Vector3 want, float yawRate) =>
        steers ? Mathf.Clamp(Vector3.SignedAngle(fwd, want, Vector3.up) / 25f - yawRate / 40f, -1f, 1f) : 0f;

    public static int Bailers(bool bail, float fill, int rowers) => bail && fill > 0.01f ? (rowers > 4 ? 2 : 1) : 0;

    public static float Trimmed(float sheet, float best, float dt) => Mathf.MoveTowards(sheet, best, TrimsBy * dt);

    public static void Looked(Vector2 d, ref float yaw, ref float pitch)
    {
        yaw += d.x * LooksBy;
        pitch = Mathf.Clamp(pitch - d.y * LooksBy, LowestLook, HighestLook);
    }

    public static void Stick(Vector2 r, float dt, ref float yaw, ref float pitch)
    {
        yaw += r.x * PadTurns * dt;
        pitch = Mathf.Clamp(pitch - r.y * PadTilts * dt, LowestLook, HighestLook);
    }

    public static float Scrolled(float distance, float scroll, float least, float most) => scroll != 0f ? Mathf.Clamp(distance * (scroll > 0f ? Closer : Further), least, most) : distance;

    public static float Size(float length) => Mathf.Max(length, 4f);

    public static Vector3 Focus(Vector3 focus, Vector3 boatAt, float height, float size, float dt)
    {
        var target = boatAt + Vector3.up * (height * size / 10f);
        return Vector3.Lerp(focus == Vector3.zero ? target : focus, target, 1f - Mathf.Exp(-Follows * dt));
    }

    public static float Heading(float headingYaw, Vector3 forward, float dt)
    {
        var fwd = Vector3.ProjectOnPlane(forward, Vector3.up);
        if (fwd.sqrMagnitude > 1e-4f)
            headingYaw = Mathf.LerpAngle(headingYaw, Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg, 1f - Mathf.Exp(-Turns * dt));
        return headingYaw;
    }

    public static Vector3 Placed(Vector3 focus, Quaternion turn, float distance, float size) => focus - turn * Vector3.forward * (distance * size / 8f);

    public static float OverTheSea(float y, float sea) => Mathf.Max(y, sea + AboveSea);
}
